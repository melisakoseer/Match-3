using System.Collections;
using System.Collections.Generic;
using Unity.Burst.Intrinsics;
using UnityEngine;

public class Board : MonoBehaviour
{
    public int width = 8;
    public int height = 8;
    public Tile tilePrefab; // GameObject değil, doğrudan Tile
    public Sprite[] tileSprites;

    private Tile[,] grid; // iki boyutlu dizi: bütün taşlar
    private Tile selectedTile; // şu an seçili olan taş (yoksa null)
    float offsetX; 
    float offsetY;
    public int pointsPerTile = 10;
    public float swapDuration = 0.2f;
    private bool isBusy;
    public float fallDuration = 0.25f;
    public float clearDuration = 0.15f;

    public SpriteRenderer cellPrefab;
    public Sprite cellDark;
    public Sprite cellLight;
    public Transform cellParent;

    public GameManager gameManager;
    public GameObject[] popEffects;
    public SoundManager soundManager;
    void Start()
    {
        grid = new Tile[width, height];// width x height boyutunda boş tablo
        offsetX = (width - 1) / 2f; //izgarayi ortalamak icin formul= son değerin yarısı, yani "width'ten 1 çıkar, sonra 2'ye böl." Ortalama icin konumlarin ortasini bulmamiz gerek. 
        offsetY = (height - 1) / 2f;//Ama koda konumları tek tek yazamayacağımız için bu ortayı genişlikten hesaplıyoruz . sayilarin konumlari onemlie 0,1,2...
                                    // Her taşın konumundan bu orta noktayı çıkarırsan, ızgaranın ortası (0, 0)'a, yani Board'un ortasina gelir.

        FillBoardWithMoves();
        CreateCells();
    }

    private bool CreatesMatch(int x, int y, int type)
    {
        if (x >= 2 && grid[x - 2, y].type == type && grid[x - 1, y].type == type)
        {
            return true;
            // 1) yatay kontrol: solda en az iki taş var mı?
            //    varsa, ikisinin de türü 'type' ile aynı mı?  true
        }
        if (y >= 2 && grid[x, y - 2].type == type && grid[x, y - 1].type == type)
        {
            return true;
            // 2) dikey kontrol: altta en az iki taş var mı?
            //    varsa, ikisinin de türü 'type' ile aynı mı?  true
        }
        return false;
        

    }
    public void SelectTile(Tile tile)
    {
        if (!gameManager.isGameActive || isBusy)
        {
            return;
        }
        if (selectedTile == null)
        {
            selectedTile = tile;
            tile.SetSelected(true);
        }
        else if (selectedTile == tile)
        {
            tile.SetSelected(false);
            selectedTile = null;
        }
        else if(IsAdjacent(selectedTile,tile))//taslar komsu mu komsuysa yerlerini degistir ve tasi kucult
        {

            selectedTile.SetSelected(false);
            StartCoroutine(SwapRoutine(selectedTile, tile));
            selectedTile = null;

        }
        else
        {
            selectedTile.SetSelected(false);
            selectedTile = tile;
            tile.SetSelected(true);
        }
    }

    private bool IsAdjacent(Tile a, Tile b)
    {
        int dx = Mathf.Abs(a.x - b.x);     // iki taşın x farkının mutlak değeri
        int dy = Mathf.Abs(a.y - b.y);     // iki taşın y farkının mutlak değeri
        return dy+dx==1;       // komşuysa true, değilse false,x farkı ile y farkının toplamı 1 olacak
    }


    private void SwapTiles(Tile a, Tile b)
    {
        // Tabloda a'nın yerine b, b'nin yerine a
        grid[a.x, a.y] = b; // a nin masasinin yanina b yi yaz
        grid[b.x, b.y] = a;


        // Kimlikte x ve y'yi takas et
        int tempX = a.x; 
        a.x = b.x; 
        b.x = tempX;

        int tempY = a.y;
        a.y = b.y;
        b.y = tempY;

    }

    private HashSet<Tile> FindMatches()
    {
        HashSet<Tile> matches = new HashSet<Tile>();

        // Yatay: her satırda soldan sağa
        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                Tile t1 = grid[x, y];
                Tile t2 = grid[x + 1, y];
                Tile t3 = grid[x + 2, y];

                if (t1.type == t2.type && t1.type == t3.type)      // üçü aynı tür mü?
                {
                    matches.Add(t1);
                    matches.Add(t2);
                    matches.Add(t3);
                }
            }
        }

        // Dikey: her sütunda aşağıdan yukarı
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                Tile t1 = grid[x, y];
                Tile t2 = grid[x, y + 1];
                Tile t3 = grid[x, y + 2];

                if (t1.type == t2.type && t1.type == t3.type)      // üçü aynı tür mü?
                {
                    matches.Add(t1);
                    matches.Add(t2);
                    matches.Add(t3);
                }
            }
        }

        return matches;
    }
    private void ClearMatches(HashSet<Tile> matches)
    {
        foreach (Tile tile in matches)
        {
            grid[tile.x,tile.y]= null;// tablodan sil
            Destroy(tile.gameObject);// ekrandan yok et
        }
    }

    private void CollapseColumns() //Her taş, altındaki boşluk sayısı kadar düşer.
    {
        for(int x = 0; x < width; x++) //aşağıdan yukarı çık, boşlukları say
        {
            int counter = 0; 
            for (int y = 0; y < height; y++)
            {

                if (grid[x, y] == null)
                {
                    counter++;
                   
                } else if(counter > 0)
                {
                    Tile tile = grid[x, y];
                    int newY = y - counter;

                    grid[x, newY] = tile;// 1) yeni yerine taşı yaz
                    grid[x, y] = null;// 2) eski yerini boşalt
                    tile.y = newY;// 3) taşın kendi y'sini güncelle
                   
                }
            }
        }
    }
    private void RefillBoard()
    {

        for (int x = 0; x < width; x++)// her sütun. x sutunlari geziyor o yuzden width e kadar gitmeli
        {
            // 1) Bu sütunda kaç boşluk var? Önce tamamını say, sayı sabit kalsın, sonra 2. dongude doldur.
            int emptyCount = 0;
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    emptyCount++;
                }
            }

            // 2) Boşlukları doldur, her yeni taşı yukarıdan başlat
            for (int y = 0; y < height; y++)// her satır.
            {

                if (grid[x, y] == null)
                {
                    int type = Random.Range(0, tileSprites.Length);
                    CreateTile(x, y, type);
                    grid[x, y].transform.position = GetWorldPosition(x, y+emptyCount);
                }
                
            }
        }
    }
    private void CreateTile(int x, int y, int type)
    {
        Vector3 position = GetWorldPosition(x,y);// taşın konumu,ızgaradaki (x, y) kutusu dünyada nerede?
        Tile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);//Quaternion.identity hic donus yok taslar duz duracak. transform tasin ebeveyni olacak obje yani board
                                                                                      //awake tam bu  instantiate adinda calisir.
                                                                                      //prefebi kopyala ve ekranda bu konuma koy
        tile.Setup(x, y, type, tileSprites[type], this);// taşı hazırla x,y,tur,tur rengi
        grid[x, y] = tile;// tabloya kaydet
    }
    private Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x - offsetX, y - offsetY, 0);// taşın konumu,ızgaradaki (x, y) kutusu dünyada nerede?
                                                        // animasyonda da aynı soruyu soracağız,taşın yeni x, y'si dünyada nereye denk geliyor?
    }

    private IEnumerator MoveTile(Tile tile, Vector3 target, float duration)
    {
        Vector3 start = tile.transform.position;// taşın şu anki konumu
        float elapsed = 0f;//gecen sure

        while (elapsed < duration)//gecensure < toplamsure
        {
            if (tile == null) yield break;
            float t = elapsed / duration;
            tile.transform.position = Vector3.Lerp(start, target, t);//baslangic,hedef,başlangıçtan hedefe doğru yolun ne kadarı?(yolun yuzde kacindayim)
            elapsed += Time.deltaTime; // her karede x saniye ekle
            yield return null;           // bu kareyi burada bitir, ekran çizilsin, bir sonraki karede kaldığın yerden devam et
        }
        if (tile != null)
        {
            tile.transform.position = target;   // döngü nerede bıraktıysa bıraksın, taşı tam hedefe koy
        }
    }

  
    private IEnumerator SwapRoutine(Tile a, Tile b)
    {
        isBusy = true;

        // 1) Mantıkta yer değiştir (tablo + kimlik)
        SwapTiles(a, b);
        soundManager.PlaySwap();
        // 2) Ekranda kaydır: her taş, YENİ x, y'sinin dünyadaki yerine gitsin
        StartCoroutine(MoveTile(a, GetWorldPosition(a.x, a.y), swapDuration)); //MoveTilei başlat, beklemeden alt satıra geç
        yield return StartCoroutine(MoveTile(b, GetWorldPosition(b.x, b.y), swapDuration));//MoveTilei baslat bitene kadar bekle, sonra alt satıra geç

        // 3) Eşleşmeye bak
        HashSet<Tile> matches = FindMatches();

        if (matches.Count == 0)
        {
            // Geçersiz: mantıkta geri al, ekranda geri kaydır
            SwapTiles(a, b);
            soundManager.PlayInvalid();
            StartCoroutine(MoveTile(a, GetWorldPosition(a.x, a.y), swapDuration));
            yield return StartCoroutine(MoveTile(b, GetWorldPosition(b.x, b.y), swapDuration));
        }
        else
        {

            int combo = 1;//Puan = patlayan taş sayısı x taş başına puan x kombo.
            while (matches.Count > 0) //matches'te hala taş var mı?
            {
                gameManager.AddScore(matches.Count * pointsPerTile * combo);
                yield return StartCoroutine(AnimateClear(matches, combo));
                combo++;
                ClearMatches(matches);
                CollapseColumns();
                RefillBoard();
                yield return StartCoroutine(AnimateFalling());
                matches = FindMatches();//matches'i yeniden hesapla
            }

            gameManager.UseMove();//HAMLE VE OYUN SONU (zincirleme bittikten sonra)

            if (!gameManager.HasMovesLeft())
            {
                gameManager.GameOver();
            }

            if (gameManager.isGameActive && !HasPossibleMoves())
            {
                yield return StartCoroutine(ShuffleRoutine());
            }
        }

        isBusy = false;
    }
  

    private IEnumerator AnimateFalling()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Tile tile = grid[x,y];//CollapseColumns tabloyu zaten güncellediği için bu, taşın olması gereken yer.

                Vector3 target = GetWorldPosition(x, y);//(x, y) kutusu ekranda nerede?konum hesaplıyor

                if (tile.transform.position != target)//Taş ekranda şu an nerede duruyor? Taş ekranda nerede olmalı?
                {
                    StartCoroutine(MoveTile(tile, target, fallDuration));
                }
            }
        }

        yield return new WaitForSeconds(fallDuration);
    }

    private IEnumerator ScaleTile(Tile tile, Vector3 targetScale, float duration)
    {
        Vector3 startScale = tile.transform.localScale;// taşın şu anki boyutu
        float elapsed = 0f;//gecen sure

        while (elapsed < duration)//gecensure < toplamsure
        {
            if (tile == null) yield break;     // şeker silindiyse burada dur
            float t = elapsed / duration;
            tile.transform.localScale = Vector3.Lerp(startScale, targetScale, t);//baslangic,hedef,başlangıçtan hedefe doğru yolun ne kadarı?(yolun yuzde kacindayim)
            
            elapsed += Time.deltaTime; // her karede x saniye ekle
            yield return null;           // bu kareyi burada bitir, ekran çizilsin, bir sonraki karede kaldığın yerden devam et
        }
        if (tile != null)
        {
            tile.transform.localScale = targetScale;   // döngü nerede bıraktıysa bıraksın, taşı tam hedefe koy
        }
            
    }



    private IEnumerator AnimateClear(HashSet<Tile> matches, int combo)
    {
        soundManager.PlayPop(combo);
        foreach (Tile tile in matches)
        {
            Instantiate(popEffects[tile.type], tile.transform.position, Quaternion.identity);// bu şekerin rengindeki patlamayı, şekerin olduğu yerde oluştur.
            StartCoroutine(ScaleTile(tile, Vector3.zero, clearDuration));    // küçülme

        }

        yield return new WaitForSeconds(clearDuration);
    }
    private void CreateCells()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                SpriteRenderer cell = Instantiate(cellPrefab, GetWorldPosition(x,y), Quaternion.identity, cellParent);

                if ((x + y) % 2 == 0)//koyu
                {
                    cell.sprite = cellDark;
                }
                else
                {
                    cell.sprite = cellLight;
                }
            }
        }
    }
    private bool HasPossibleMoves()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                // sağdaki komşuyla dene (sağında taş varsa)
                if (x < width - 1)
                {
                    Tile a = grid[x, y];
                    Tile b = grid[x+1, y];

                    SwapTiles(a, b);
                    bool hasMatch = FindMatches().Count > 0;
                    SwapTiles(a, b); // geri al

                    if (hasMatch)
                    {
                        return true;
                    }
                }

                // üstteki komşuyla dene (üstünde taş varsa)
                if (y < height - 1)
                {
                    Tile a = grid[x, y];
                    Tile b = grid[x ,y+1];

                    SwapTiles(a, b);
                    bool hasMatch = FindMatches().Count > 0;
                    SwapTiles(a, b); // geri al

                    if (hasMatch)
                    {
                        return true;
                    }
                }
            }
        }

        return false;
    }
    private void FillBoard()
    {

        for (int x = 0; x < width; x++)// her sütun. x satirlari geziyor o yuzden wugth e kadar gitmeli
        {
            for (int y = 0; y < height; y++)// her satır.
            {
                int type;
                do
                {
                    type = Random.Range(0, tileSprites.Length);
                }
                while (CreatesMatch(x, y, type));// rastgele bir tür(1,2,3,4) eşleşme oluşturmayan bir tür bulunana kadar tekrar dene

                CreateTile(x, y, type);
            }
        }
    }
    private void ClearBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (grid[x,y] != null)
                {
                    Tile tile = grid[x, y];
                    grid[x, y] = null;// tablodan sil
                    Destroy(tile.gameObject);// ekrandan yok et  
                }
            }
        }
    }
    private void FillBoardWithMoves()
    {
        FillBoard();
        while (!HasPossibleMoves())
        {
            ClearBoard();
            FillBoard();
        }
    }
    private IEnumerator ShuffleRoutine()
    {
        gameManager.ShowNoMoves(true);
        yield return new WaitForSeconds(1f);

        // 1) Hepsi küçülsün
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                StartCoroutine(ScaleTile(grid[x, y], Vector3.zero, clearDuration));
            }
        }
        yield return new WaitForSeconds(clearDuration);

        gameManager.ShowNoMoves(false);

        // 2) ve 3)
        ClearBoard();
        FillBoardWithMoves();

        // 4) Yeni şekerleri tahtanın üstüne taşı, sonra düşür
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                grid[x, y].transform.position = GetWorldPosition(x, y + height);
            }
        }
        yield return StartCoroutine(AnimateFalling());
    }
}