using UnityEngine;

// A single tile on the board. Knows its grid position and type, and forwards clicks to the Board.
public class Tile : MonoBehaviour
{
    public int x;
    public int y;
    public int type;   // tiles with the same type match

    private Board board;
    private SpriteRenderer spriteRenderer;

    void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
    }

    public void Setup(int x, int y, int type, Sprite sprite, Board board)
    {
        this.x = x;
        this.y = y;
        this.type = type;
        spriteRenderer.sprite = sprite;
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
