using UnityEngine;

public class PuzzleGrid : MonoBehaviour{

    // the cells here are prefabs assigned in the Unity Editor
    // for now they are just simple colored squares sprites but this can be replaced with more complex game objects
    [Header("Cell Types")]
    public GameObject emptyCell;        // empty space    - squares can move here
    public GameObject fillCell;        // filled space    - squares are occupying this space
    public GameObject blockCell;        // blocked space  - squares are blocked from moving here

    [Header("Grid Settings")]
    public float cellSize = 1.0f;                   // size of each cell in the grid
    public Vector2 gridOrigin = Vector2.zero;       // origin point of the grid in world
    public float padding = 0.2f;                    // padding between cells

    private char[,] currentLayout;               // current layout of the grid


    // Method to create the grid based on a 2D char array layout
    public void CreateGrid(char[,] layout){
        currentLayout = layout;     // store the current layout

        int rows = layout.GetLength(0);
        int cols = layout.GetLength(1);

        for(int r = 0; r < rows; r++){
            GameObject rowParent = new GameObject("Row_" + r);
            rowParent.transform.parent = this.transform;

            for(int c = 0; c < cols; c++){

                // Calculate the position for each cell (offset by padding and center the grid)
                float startX = gridOrigin.x - (cols / 2.0f) * (cellSize + padding) + (cellSize + padding) / 2.0f;
                float startY = gridOrigin.y + (rows / 2.0f) * (cellSize + padding) - (cellSize + padding) / 2.0f;

                // place cells row by row from top-left to bottom-right
                Vector2 cellPosition = new Vector2(
                    startX + c * (cellSize + padding),
                    startY - r * (cellSize + padding)
                );

                GameObject cellToInstantiate = emptyCell;

                // Determine which cell to instantiate based on the layout character
                switch(layout[r, c]){
                    case '.':       // empty cell
                        cellToInstantiate = emptyCell;
                        break;
                    case 'O':       // filled cell
                        cellToInstantiate = fillCell;
                        break;
                    case 'X':       // blocked cell
                        cellToInstantiate = blockCell;
                        break;
                    case ' ':    // invalid space
                        // skip instantiating a cell for invalid spaces
                        continue;
                }

                // Instantiate the cell GameObject at the calculated position
                GameObject newCell = GameObject.Instantiate(cellToInstantiate, cellPosition, Quaternion.identity);

                // Parent the cell to the row for better organization
                newCell.transform.parent = rowParent.transform;

                // scale the cell to the specified cell size
                newCell.transform.localScale = new Vector3(cellSize, cellSize, 1);
            }
        }
        
    }

    // create a grid based on string array
    public void CreateGrid(string[] layoutStrings){
        int rows = layoutStrings.Length;
        int cols = layoutStrings[0].Length;
        char[,] layout = new char[rows, cols];

        for(int r = 0; r < rows; r++){
            for(int c = 0; c < cols; c++){
                layout[r, c] = layoutStrings[r][c];
            }
        }

        CreateGrid(layout);
    }

    // create a grid based on a single string with newlines
    public void CreateGrid(string layoutString){
        string[] layoutStrings = layoutString.Split('\n');
        CreateGrid(layoutStrings);
    }

    
    public void ClearGrid(){
        // Find all row parent objects and destroy them to clear the grid
        foreach(Transform child in transform){
            GameObject.Destroy(child.gameObject);
        }
    }

    public void Start(){
        // ensure cell prefabs are assigned
        if(emptyCell == null || fillCell == null || blockCell == null){
            Debug.LogError("Cell prefabs not assigned in PuzzleGrid!");
        }

        ClearGrid();
    }

    public void OnValidate(){

        // ensure cell size and padding are positive
        if(cellSize <= 0){
            cellSize = 1.0f;
        }
        if(padding < 0){
            padding = 0.0f;
        }

        // when properties change in editor, refresh the grid
        ClearGrid();
        if(currentLayout != null){
            CreateGrid(currentLayout);
        }
    }

}
