using UnityEngine;
using UnityEngine.UI;

public class GameManager : MonoBehaviour{
    public PuzzleGrid gameGrid;
    public Text levelDisplay;

    public string[][] levelLayouts = new string[][]{
        // level 1 - 5x5 empty grid
        new string[]{
            ".....",
            ".....",
            ".....",
            ".....",
            "....."
        },
        // level 2 - 5x5 with some blocks
        new string[]{
            ".....",
            ".....",
            "O....",
            "OO...",
            "OOOO."
        },
        // level 3 - 3x3 with blocks and fills
        new string[]{
            ".OO",
            "..O",
            "..."
        },
        // level 4 - 4x6 grid
        new string[]{
            "......",
            "......",
            "..O...",
            "OOOO.."
        },

        // level 5 - diamond
        new string[]{
            "  O  ",
            " O.O ",
            "O..OO",
            " ... ",
            "  .  "
        },

        // level 6 - rhombus
        new string[]{
            "   OOO",
            "  .OX ",
            " ...  ",
            "...   "
        },

        // level 7 - cross
        new string[]{
            "O   O",
            ".. ..",
            " ... ",
            ".. ..",
            "X   X"
        },

    };

    // set the current level layout
    public void SetLevel(string[] level, int levelNumber){
        gameGrid.ClearGrid();
        gameGrid.CreateGrid(level);
        if (levelDisplay != null)
            levelDisplay.text = "Current Level: " + levelNumber;
    }

    public void Start(){
        if (levelDisplay != null)
            levelDisplay.text = "Current Level: None";
        gameGrid.ClearGrid();
    }

    // Update is called once per frame
    public void Update(){
        // when number keys pressed 1-7, load corresponding level
        for(int i = 0; i < levelLayouts.Length; i++){
            if(Input.GetKeyDown((i + 1).ToString())){
                SetLevel(levelLayouts[i], i + 1);
            }
        }

        // if 0 pressed, clear grid
        if(Input.GetKeyDown("0")){
            gameGrid.ClearGrid();
            if (levelDisplay != null)
                levelDisplay.text = "Current Level: None";
        }
    }


}
