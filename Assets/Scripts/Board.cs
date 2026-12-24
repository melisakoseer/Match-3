using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Owns the grid and the game flow: input, swapping, matching, falling, refilling and shuffling.
// Game logic updates the grid instantly; coroutines then animate the tiles to their new positions.
public class Board : MonoBehaviour
{
    public int width = 8;
    public int height = 8;
    public Tile tilePrefab;
    public Sprite[] tileSprites;

    private Tile[,] grid;
    private Tile selectedTile;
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
        grid = new Tile[width, height];
        // Offset so the middle of the grid sits at the Board's origin
        offsetX = (width - 1) / 2f;
        offsetY = (height - 1) / 2f;

        FillBoardWithMoves();
        CreateCells();
    }

    // Would placing this type at (x, y) complete a row of three to the left or below?
    // Used while filling the board, when only those neighbours exist.
    private bool CreatesMatch(int x, int y, int type)
    {
        if (x >= 2 && grid[x - 2, y].type == type && grid[x - 1, y].type == type)
        {
            return true;
        }
        if (y >= 2 && grid[x, y - 2].type == type && grid[x, y - 1].type == type)
        {
            return true;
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
        else if(IsAdjacent(selectedTile,tile))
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

    // Neighbours differ by exactly one step on one axis
    private bool IsAdjacent(Tile a, Tile b)
    {
        int dx = Mathf.Abs(a.x - b.x);
        int dy = Mathf.Abs(a.y - b.y);
        return dy+dx==1;
    }

    // Swaps two tiles in the grid and in their own x, y. Logic only, no animation.
    private void SwapTiles(Tile a, Tile b)
    {
        grid[a.x, a.y] = b;
        grid[b.x, b.y] = a;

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

        for (int y = 0; y < height; y++)
        {
            for (int x = 0; x < width - 2; x++)
            {
                Tile t1 = grid[x, y];
                Tile t2 = grid[x + 1, y];
                Tile t3 = grid[x + 2, y];

                if (t1.type == t2.type && t1.type == t3.type)
                {
                    matches.Add(t1);
                    matches.Add(t2);
                    matches.Add(t3);
                }
            }
        }

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height - 2; y++)
            {
                Tile t1 = grid[x, y];
                Tile t2 = grid[x, y + 1];
                Tile t3 = grid[x, y + 2];

                if (t1.type == t2.type && t1.type == t3.type)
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
            grid[tile.x,tile.y]= null;
            Destroy(tile.gameObject);
        }
    }

    // Each tile drops by the number of empty cells below it (logic only)
    private void CollapseColumns()
    {
        for(int x = 0; x < width; x++)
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

                    grid[x, newY] = tile;
                    grid[x, y] = null;
                    tile.y = newY;
                }
            }
        }
    }
    // Fills empty cells with new tiles, placed above the board so they can fall in
    private void RefillBoard()
    {
        for (int x = 0; x < width; x++)
        {
            int emptyCount = 0;
            for (int y = 0; y < height; y++)
            {
                if (grid[x, y] == null)
                {
                    emptyCount++;
                }
            }

            for (int y = 0; y < height; y++)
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
        Vector3 position = GetWorldPosition(x,y);
        Tile tile = Instantiate(tilePrefab, position, Quaternion.identity, transform);
        tile.Setup(x, y, type, tileSprites[type], this);
        grid[x, y] = tile;
    }
    private Vector3 GetWorldPosition(int x, int y)
    {
        return new Vector3(x - offsetX, y - offsetY, 0);
    }

    private IEnumerator MoveTile(Tile tile, Vector3 target, float duration)
    {
        Vector3 start = tile.transform.position;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (tile == null) yield break;   // tile may be destroyed mid-animation
            float t = elapsed / duration;
            tile.transform.position = Vector3.Lerp(start, target, t);
            elapsed += Time.deltaTime;
            yield return null;
        }
        if (tile != null)
        {
            tile.transform.position = target;
        }
    }

    // Full flow of one move: swap, check, clear and cascade, then check for game over and possible moves.
    // isBusy blocks input until the whole sequence has finished.
    private IEnumerator SwapRoutine(Tile a, Tile b)
    {
        isBusy = true;

        SwapTiles(a, b);
        soundManager.PlaySwap();
        StartCoroutine(MoveTile(a, GetWorldPosition(a.x, a.y), swapDuration));
        yield return StartCoroutine(MoveTile(b, GetWorldPosition(b.x, b.y), swapDuration));

        HashSet<Tile> matches = FindMatches();

        if (matches.Count == 0)
        {
            // Invalid move: swap back
            SwapTiles(a, b);
            soundManager.PlayInvalid();
            StartCoroutine(MoveTile(a, GetWorldPosition(a.x, a.y), swapDuration));
            yield return StartCoroutine(MoveTile(b, GetWorldPosition(b.x, b.y), swapDuration));
        }
        else
        {
            int combo = 1;
            // Cascade: keep clearing while new matches appear
            while (matches.Count > 0)
            {
                gameManager.AddScore(matches.Count * pointsPerTile * combo);
                yield return StartCoroutine(AnimateClear(matches, combo));
                combo++;
                ClearMatches(matches);
                CollapseColumns();
                RefillBoard();
                yield return StartCoroutine(AnimateFalling());
                matches = FindMatches();
            }

            gameManager.UseMove();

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

    // Moves every tile that is not at its grid position to where it belongs
    private IEnumerator AnimateFalling()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                Tile tile = grid[x,y];

                Vector3 target = GetWorldPosition(x, y);

                if (tile.transform.position != target)
                {
                    StartCoroutine(MoveTile(tile, target, fallDuration));
                }
            }
        }

        yield return new WaitForSeconds(fallDuration);
    }

    private IEnumerator ScaleTile(Tile tile, Vector3 targetScale, float duration)
    {
        Vector3 startScale = tile.transform.localScale;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            if (tile == null) yield break;
            float t = elapsed / duration;
            tile.transform.localScale = Vector3.Lerp(startScale, targetScale, t);

            elapsed += Time.deltaTime;
            yield return null;
        }
        if (tile != null)
        {
            tile.transform.localScale = targetScale;
        }
    }

    private IEnumerator AnimateClear(HashSet<Tile> matches, int combo)
    {
        soundManager.PlayPop(combo);
        foreach (Tile tile in matches)
        {
            Instantiate(popEffects[tile.type], tile.transform.position, Quaternion.identity);
            StartCoroutine(ScaleTile(tile, Vector3.zero, clearDuration));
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

                cell.sprite = (x + y) % 2 == 0 ? cellDark : cellLight;   // checkerboard
            }
        }
    }
    // Tries every swap with the right and upper neighbour and undoes it
    private bool HasPossibleMoves()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                if (x < width - 1 && SwapMakesMatch(grid[x, y], grid[x + 1, y]))
                {
                    return true;
                }
                if (y < height - 1 && SwapMakesMatch(grid[x, y], grid[x, y + 1]))
                {
                    return true;
                }
            }
        }
        return false;
    }

    private bool SwapMakesMatch(Tile a, Tile b)
    {
        SwapTiles(a, b);
        bool hasMatch = FindMatches().Count > 0;
        SwapTiles(a, b);
        return hasMatch;
    }

    // Fills the board with random tiles that do not form a match on the start
    private void FillBoard()
    {
        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                int type;
                do
                {
                    type = Random.Range(0, tileSprites.Length);
                }
                while (CreatesMatch(x, y, type));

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
                    grid[x, y] = null;
                    Destroy(tile.gameObject);
                }
            }
        }
    }
    // Refills until the new board has at least one possible move
    private void FillBoardWithMoves()
    {
        FillBoard();
        while (!HasPossibleMoves())
        {
            ClearBoard();
            FillBoard();
        }
    }
    // No moves left: show the message, shrink the old tiles, build a new board and drop it in from above
    private IEnumerator ShuffleRoutine()
    {
        gameManager.ShowNoMoves(true);
        yield return new WaitForSeconds(1f);

        for (int x = 0; x < width; x++)
        {
            for (int y = 0; y < height; y++)
            {
                StartCoroutine(ScaleTile(grid[x, y], Vector3.zero, clearDuration));
            }
        }
        yield return new WaitForSeconds(clearDuration);

        gameManager.ShowNoMoves(false);

        ClearBoard();
        FillBoardWithMoves();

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
