using UnityEngine;

public class Tile : MonoBehaviour
{

    public int x; //izgaradaki sutun
    public int y;//izgaradaki satir
    public int type;// tür: 0, 1, 2, 3, 4 (eþleþme kontrolünde bu karþýlaþtýrýlacak) taþýn oyundaki kimlik numarasý

    private Board board;

    private SpriteRenderer spriteRenderer;
    // Start is called once before the first execution of Update after the MonoBehaviour is created

    void Awake()//obje oluþturulduðu anda.Bir objenin kendi hazýrlýðýný Awake'e yaz, baþka objelerle ilgili iþleri Start'a.
    {
        spriteRenderer = GetComponent<SpriteRenderer>(); //Bu script'in baðlý olduðu objede bir SpriteRenderer component'i bul ve bana ver.
    }

    public void Setup(int x, int y, int type, Sprite sprite, Board board)
    {
        this.x = x; // gelen x'i taþýn kendi x'ine kaydet
        this.y = y; // gelen y'yi taþýn kendi y'sine kaydet
        this.type = type; // gelen type'ý taþýn kendi type'ýna kaydet
        spriteRenderer.sprite = sprite; // taþýn rengini gelen renk yap
        this.board = board;
    }

    void OnMouseDown()
    {
        board.SelectTile(this);
    }

    public void SetSelected(bool selected)
    {
        float scale = selected ? 1.1f : 0.9f;
        transform.localScale = Vector3.one * scale;
    }
}
