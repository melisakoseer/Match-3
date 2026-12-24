# Sweet Swap

A Candy Crush–style match-3 puzzle game made in Unity with C#. It is my first solo Unity project.

**▶ Play in the browser:** [Sweet Swap on Unity Play](https://play.unity.com/en/games/892a6b0c-a982-4c50-a2fc-3ee7c272e924/match3v1)

## How to play

Click a candy, then click a neighbouring candy to swap them. Line up three or more of the same type in a row or column to clear them. You have 20 moves to score as many points as you can.

## Features

- 8×8 board that always starts with no ready-made matches and at least one possible move
- Swapping with an animation, and a swap back when the move makes no match
- Horizontal and vertical match detection
- Clearing, gravity-based collapse and refilling from above
- Chain reactions (cascades) with combo scoring
- Score, move limit, game over and restart
- Detection of "no moves left" with an animated reshuffle
- Sound effects, with the pop sound rising in pitch on each combo step
- Portrait WebGL build

## How it works

**Logic first, visuals second.** Every tile exists in three layers: its place in the `Tile[,]` grid, its own `x`, `y` values, and its position on screen. A move changes the first two instantly. Coroutines then animate each tile to the screen position that matches its new grid position. An `isBusy` lock blocks input until the whole sequence has finished.

**One move, step by step** (`Board.SwapRoutine`):

1. Swap the two tiles in the grid and animate the swap.
2. Look for matches. If there are none, swap back.
3. While there are matches: add the score, shrink and clear the matched tiles, collapse the columns, refill from above and animate the fall, then look for matches again. Each loop raises the combo.
4. Use a move and check for game over.
5. If no move is possible, reshuffle the board.

**Checking for possible moves** (`HasPossibleMoves`): the board tries every swap with the right and the upper neighbour, checks for a match and always undoes the swap.

## Scripts

| Script | What it does |
| --- | --- |
| `Board.cs` | Grid, input, swapping, matching, falling, refilling, shuffling and animations |
| `Tile.cs` | A single tile: grid position, type and click handling |
| `GameManager.cs` | Score, moves, game over, restart and UI |
| `SoundManager.cs` | Sound effects and combo pitch |
| `DestroyAfter.cs` | Removes pop effects after they finish |

## Built with

Unity 6, C#, TextMeshPro, WebGL

## Credits

- Art: [Match-3 Kit Lite](https://sendudev.itch.io/) by sendudev. The art is not included in this repository because of its license, so sprites will be missing if you open the project.
- Sounds: [Interface Sounds](https://kenney.nl/assets/interface-sounds) by Kenney (CC0)

## License

The code is under the MIT license. The license does not cover the third-party art and sounds.
