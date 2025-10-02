using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerOption
{
    NONE, //0
    X, // 1
    O // 2
}

public class TTT : MonoBehaviour
{
    public int Rows;
    public int Columns;
    [SerializeField] BoardView board;

    PlayerOption currentPlayer = PlayerOption.X;
    Cell[,] cells;

    // Start is called before the first frame update
    void Start()
    {
        cells = new Cell[Columns, Rows];

        board.InitializeBoard(Columns, Rows);

        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                cells[j, i] = new Cell();
                cells[j, i].current = PlayerOption.NONE;
            }
        }
    }

    public void MakeOptimalMove()
    { 
        
        int sum = 0;
        int emptyRow = 0;
        int emptyColumn = 0;
       
        
        
        
        //Starting Move
        
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (cells[j, i].current != PlayerOption.NONE)
                {
                    sum++;
                }
            }
        }
        if (sum == 0 && cells[0, 0].current == PlayerOption.NONE)
        {
            Debug.Log("Corner 0,0");
            ChooseSpace(0 ,0);
            return;
        }
        else if (sum == 0 && cells[0, 2].current == PlayerOption.NONE)
        {
            Debug.Log("Corner 0,2");
            ChooseSpace(0,2);
            return;
        }
        else if (sum == 0 && cells[2, 0].current == PlayerOption.NONE)
        {
            Debug.Log("Corner 2,0");
            ChooseSpace(2,0);
            return;
        }
        else if (sum == 0 && cells[2, 2].current == PlayerOption.NONE)
        {
            Debug.Log("Corner 2,2");
            ChooseSpace(2,2);
            return;
        }

        if (sum == 1)
        {
            if (cells[1, 1].current == PlayerOption.NONE)
            {
                Debug.Log("Center");
                ChooseSpace(1,1);
                return;
            }
        }
        
        
        for (int i = 0; i < Rows; i++)
        {
            if (sum == -2 && currentPlayer == PlayerOption.O)
            {
                Debug.Log("Win in Row");
                ChooseSpace(emptyColumn, emptyRow);
                return;
            }
            else if (sum == 2 && currentPlayer == PlayerOption.X)
            {
                Debug.Log("Win in Row");
                ChooseSpace(emptyColumn, emptyRow);
                return;
            }

            sum = 0;
            for (int j = 0; j < Columns; j++)
            {
                var value = 0;

                if (cells[j, i].current == PlayerOption.NONE)
                {
                    emptyRow = i;
                    emptyColumn = i;
                }

                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;

                sum += value;

            }
        }

        // check columns
        sum = 0;
        for (int j = 0; j < Columns; j++)
        {
            if (sum == -2 && currentPlayer == PlayerOption.O)
            {
                Debug.Log("Win in Row");
                ChooseSpace(emptyColumn, emptyRow);
                return;
            }
            else if (sum == 2 && currentPlayer == PlayerOption.X)
            {
                Debug.Log("Win in Row");
                ChooseSpace(emptyColumn, emptyRow);
                return;
            }

            sum = 0;
            for (int i = 0; i < Rows; i++)
            {
                if (cells[j, i].current == PlayerOption.NONE)
                {
                    emptyRow = i;
                    emptyColumn = i;
                }

                var value = 0;
                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;
                sum += value;

            }
        }

        // check diagonals
        // top left to bottom right
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            if (cells[i, i].current == PlayerOption.NONE)
            {
                emptyRow = i;
                emptyColumn = i;
            }

            int value = 0;
            if (cells[i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if ((sum == -2 && currentPlayer == PlayerOption.O))
        {
            Debug.Log("Win diagonal TLFT - BRGHT");
            if (cells[0, 0].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(0, 0);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 2].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(2, 2);
                return;
            }
        }
        else if (sum == -2 && currentPlayer == PlayerOption.X)
        {
            Debug.Log("Win diagonal TLFT - BRGHT");;
            if (cells[0, 0].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(0, 0);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 2].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(2, 2);
                return;
            }
        }

        // top right to bottom left
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            if (cells[Columns - 1 - i, i].current == PlayerOption.NONE)
            {
                emptyRow = i;
                emptyColumn = i;
            }

            int value = 0;

            if (cells[Columns - 1 - i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[Columns - 1 - i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if ((sum == -2 && currentPlayer == PlayerOption.O))
        {
            Debug.Log("Win diagonal TRGHT -BLFT");
            if (cells[0, 2].current == PlayerOption.NONE)
            {
                ChooseSpace(0, 2);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 0].current == PlayerOption.NONE)
            {
                ChooseSpace(2, 0);
                return;
            }
        }
        else if ((sum == 2 && currentPlayer == PlayerOption.X))
        {
            Debug.Log("Win diagonal TRGHT - BLFT");
            if (cells[0, 2].current == PlayerOption.NONE)
            {
                ChooseSpace(0, 2);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 0].current == PlayerOption.NONE)
            {
                ChooseSpace(2, 0);
                return;
            }
        }
        
        Debug.Log("Complete Check for Win");
        
        
        //Check to block
        //check rows
        for (int i = 0; i < Rows; i++)
        {
            if (sum == 2 || sum == -2)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(emptyRow, emptyColumn);
                return;
            }

            sum = 0;
            for (int j = 0; j < Columns; j++)
            {
                if (cells[j, i].current == PlayerOption.NONE)
                {
                    emptyRow = i;
                    emptyColumn = j;
                }

                var value = 0;
                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;

                sum += value;
            }
        }

        // check columns
        sum = 0;
        for (int j = 0; j < Columns; j++)
        {
            if (sum == 2 || sum == -2)
            {
                Debug.Log("Block Column");
                ChooseSpace(emptyColumn,emptyRow);
                return;

            }

            sum = 0;
            for (int i = 0; i < Rows; i++)
            {
                if (cells[j, i].current == PlayerOption.NONE)
                {
                    emptyRow = i;
                    emptyColumn = j;
                }

                var value = 0;
                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;
                sum += value;
            }
        }

        // check diagonals
        // top left to bottom right
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            if (cells[i, i].current == PlayerOption.NONE)
            {
                emptyRow = i;
                emptyColumn = i;
            }

            int value = 0;
            if (cells[i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if (sum == -2 || sum == 2)
        {
            Debug.Log("Blocked diagonal TLFT - BRGHT");
            if (cells[0, 0].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(0, 0);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 2].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(2, 2);
                return;
            }

        }

        // top right to bottom left
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {


            if (cells[Columns - 1 - i, i].current == PlayerOption.NONE)
            {
                emptyRow = i;
                emptyColumn = i;
            }

            int value = 0;
            if (cells[Columns - 1 - i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[Columns - 1 - i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if (sum == -2 || sum == 2)
        {
            Debug.Log("Blocked diagonal TRGHT - BLFT");
            if (cells[0, 2].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(0, 2);
                return;
            }
            else if (cells[1, 1].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(1, 1);
                return;
            }
            else if (cells[2, 0].current == PlayerOption.NONE)
            {
                Debug.Log("Block Row  Row: " + emptyRow +", Col: " + emptyColumn);
                ChooseSpace(2, 0);
                return;
            }
        }

        
        //Choose Opposite 
        sum = 0;
       // if (currentPlayer == PlayerOption.X || currentPlayer == PlayerOption.O)
        {
            if (cells[0, 0].current == currentPlayer)
            {
                if (cells[2, 0].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 1");
                    ChooseSpace(2, 0);
                    return;
                }
                else if (cells[0, 2].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 1.5");
                    ChooseSpace(0, 2);
                    return;
                }
            }
            else if (cells[0, 2].current == currentPlayer)
            {
                if (cells[0, 0].current == PlayerOption.NONE)
                {
                    Debug.Log("A gainst corner 2");
                    ChooseSpace(0, 0);
                    return;
                }
                else if (cells[2, 2].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 2.5");
                    ChooseSpace(2, 2);
                    return;
                }
            }
            else if (cells[2, 0].current == currentPlayer)
            {
                if (cells[0, 0].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 3");
                    ChooseSpace(0, 0);
                    return;
                }
                else if (cells[2, 2].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 3.5");
                    ChooseSpace(2, 2);
                    return;
                }
            }
            else if (cells[2, 2].current == currentPlayer)
            {
                if (cells[0, 2].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 4");
                    ChooseSpace(0, 2);
                    return;
                }
                else if (cells[2, 0].current == PlayerOption.NONE)
                {
                    Debug.Log("Against corner 4.5");
                    ChooseSpace(2, 0);
                    return;
                }
            }
        }



        //Checking for Random
        Debug.Log("Checking for Random??");
        for (int i = 0; i < Rows; i++)
        {
            for (int j = 0; j < Columns; j++)
            {
                if (cells[j, i].current == PlayerOption.NONE)
                {
                    Debug.Log("Found Random Row: " + i + " Col: " + j);
                    return;
                }
            }
        }
        
    }
    




    public void ChooseSpace(int column, int row)
    {
        // can't choose space if game is over
        if (GetWinner() != PlayerOption.NONE)
            return;

        // can't choose a space that's already taken
        if (cells[column, row].current != PlayerOption.NONE)
            return;

        // set the cell to the player's mark
        cells[column, row].current = currentPlayer;

        // update the visual to display X or O
        board.UpdateCellVisual(column, row, currentPlayer);

        // if there's no winner, keep playing, otherwise end the game
        if(GetWinner() == PlayerOption.NONE)
            EndTurn();
        else
        {
            Debug.Log("GAME OVER!");
        }
    }

    public void EndTurn()
    {
        // increment player, if it goes over player 2, loop back to player 1
        currentPlayer += 1;
        if ((int)currentPlayer > 2)
            currentPlayer = PlayerOption.X;
    }

    public PlayerOption GetWinner()
    {
        // sum each row/column based on what's in each cell X = 1, O = -1, blank = 0
        // we have a winner if the sum = 3 (X) or -3 (O)
        int sum = 0;

        // check rows
        for (int i = 0; i < Rows; i++)
        {
            sum = 0;
            for (int j = 0; j < Columns; j++)
            {
                var value = 0;
                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;

                sum += value;
            }

            if (sum == 3)
                return PlayerOption.X;
            else if (sum == -3)
                return PlayerOption.O;

        }

        // check columns
        for (int j = 0; j < Columns; j++)
        {
            sum = 0;
            for (int i = 0; i < Rows; i++)
            {
                var value = 0;
                if (cells[j, i].current == PlayerOption.X)
                    value = 1;
                else if (cells[j, i].current == PlayerOption.O)
                    value = -1;

                sum += value;
            }

            if (sum == 3)
                return PlayerOption.X;
            else if (sum == -3)
                return PlayerOption.O;

        }

        // check diagonals
        // top left to bottom right
        sum = 0;
        for(int i = 0; i < Rows; i++)
        {
            int value = 0;
            if (cells[i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if (sum == 3)
            return PlayerOption.X;
        else if (sum == -3)
            return PlayerOption.O;

        // top right to bottom left
        sum = 0;
        for (int i = 0; i < Rows; i++)
        {
            int value = 0;

            if (cells[Columns - 1 - i, i].current == PlayerOption.X)
                value = 1;
            else if (cells[Columns - 1 - i, i].current == PlayerOption.O)
                value = -1;

            sum += value;
        }

        if (sum == 3)
            return PlayerOption.X;
        else if (sum == -3)
            return PlayerOption.O;

        return PlayerOption.NONE;
    }
}
