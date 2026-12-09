using UnityEngine;

public class Board : MonoBehaviour
{
    public int width = 8;
    public int height = 8;
    public Tile tilePrefab;          // GameObject deðil, doðrudan Tile
    public Color[] tileColors;       // Inspector'dan 5 renk

    private Tile[,] grid;            // iki boyutlu dizi: bütün taþlar

    void Start()
    {
        grid = new Tile[width, height];// 1) width x height boyutunda boþ tablo
        float offsetX = (width - 1) / 2f; //izgarayi ortalamak icin formul= son deðerin yarýsý, yani "width'ten 1 çýkar, sonra 2'ye böl." Ortalama icin konumlarin ortasini bulmamiz gerek. 
        float offsetY = (height - 1) / 2f;//Ama koda konumlarý tek tek yazamayacaðýmýz için bu ortayý geniþlikten hesaplýyoruz . sayilarin konumlari onemlie 0,1,2...
        // Her taþýn konumundan bu orta noktayý çýkarýrsan, ýzgaranýn ortasý (0, 0)'a, yani Board'un ortasina gelir.

        for (int x = 0; x < width; x++)// 2) her sütun. x satirlari geziyor o yuzden wugth e kadar gitmeli
        {
            for (int y = 0; y < height; y++)// 3) her satýr.
            {
                Vector3 position = new Vector3(x - offsetX, y- offsetY, 0);// 4) taþýn konumu
                Tile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);//Quaternion.identity hic donus yok taslar duz duracak. transform tasin ebeveyni olacak obje yani board
                //awake tam bu  instantiate adinda calisir.

                int type = Random.Range(0,tileColors.Length);// 5) rastgele bir tür(1,2,3,4)
                tile.Setup(x, y, type,tileColors[type]);// 6) taþý hazýrla x,y,tur,tur rengi
                grid[x, y] = tile;// 7) tabloya kaydet
            }
        }
    }
}