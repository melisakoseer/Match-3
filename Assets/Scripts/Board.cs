using UnityEngine;

public class Board : MonoBehaviour
{
    public int width = 8;
    public int height = 8;
    public Tile tilePrefab; // GameObject değil, doğrudan Tile
    public Color[] tileColors; // Inspector'dan 5 renk

    private Tile[,] grid; // iki boyutlu dizi: bütün taşlar
    private Tile selectedTile; // şu an seçili olan taş (yoksa null)

    void Start()
    {
        grid = new Tile[width, height];// width x height boyutunda boş tablo
        float offsetX = (width - 1) / 2f; //izgarayi ortalamak icin formul= son değerin yarısı, yani "width'ten 1 çıkar, sonra 2'ye böl." Ortalama icin konumlarin ortasini bulmamiz gerek. 
        float offsetY = (height - 1) / 2f;//Ama koda konumları tek tek yazamayacağımız için bu ortayı genişlikten hesaplıyoruz . sayilarin konumlari onemlie 0,1,2...
        // Her taşın konumundan bu orta noktayı çıkarırsan, ızgaranın ortası (0, 0)'a, yani Board'un ortasina gelir.

        for (int x = 0; x < width; x++)// her sütun. x satirlari geziyor o yuzden wugth e kadar gitmeli
        {
            for (int y = 0; y < height; y++)// her satır.
            {
                Vector3 position = new Vector3(x - offsetX, y- offsetY, 0);// taşın konumu
                Tile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);//Quaternion.identity hic donus yok taslar duz duracak. transform tasin ebeveyni olacak obje yani board
                //awake tam bu  instantiate adinda calisir.

                int type;
                do
                {
                    type = Random.Range(0, tileColors.Length);
                }
                while (CreatesMatch(x, y, type));// rastgele bir tür(1,2,3,4) eşleşme oluşturmayan bir tür bulunana kadar tekrar dene

                tile.Setup(x, y, type,tileColors[type],this);// taşı hazırla x,y,tur,tur rengi
                grid[x, y] = tile;// tabloya kaydet
            }
        }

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
        }
        return false;
        // 2) dikey kontrol: altta en az iki taş var mı?
        //    varsa, ikisinin de türü 'type' ile aynı mı?  true

    }

    public void SelectTile(Tile tile)
    {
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
        else
        {
            selectedTile.SetSelected(false);
            selectedTile = tile;
            tile.SetSelected(true);
        }
    }
}