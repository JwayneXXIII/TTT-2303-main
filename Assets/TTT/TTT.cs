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

        for(int i = 0; i < Rows; i++)
        {
            for(int j = 0; j < Columns; j++)
            {
                cells[j, i] = new Cell();
                cells[j, i].current = PlayerOption.NONE;
            }
        }
    }

    public void MakeOptimalMove()
    {
        PlayerOption ai = currentPlayer;
        PlayerOption opponent = ai == PlayerOption.X ? PlayerOption.O : PlayerOption.X;

        for (int i = 0; i < Rows; i++)
        {
            if (CheckLine(ai, i, true)) return;
            if (CheckLine(opponent, i, true)) return;
        }

        for (int j = 0; j < Columns; j++)
        {
            if (CheckLine(ai, j, false)) return;
            if (CheckLine(opponent, j, false)) return;
        }

        if (CheckDiagonal(ai, true)) return;
        if (CheckDiagonal(opponent, true)) return;
        if (CheckDiagonal(ai, false)) return;
        if (CheckDiagonal(opponent, false)) return;

        bool empty = true;
        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Columns; j++)
                if (cells[j, i].current != PlayerOption.NONE)
                    empty = false;

        if (empty)
        {
            ChooseSpace(0, 0);
            return;
        }

        for (int i = 0; i < Rows; i++)
            for (int j = 0; j < Columns; j++)
                if (cells[j, i].current == PlayerOption.NONE)
                {
                    ChooseSpace(j, i);
                    return;
                }
    }

    bool CheckLine(PlayerOption target, int index, bool row)
    {
        int count = 0, emptyCol = -1, emptyRow = -1;
        for (int k = 0; k < (row ? Columns : Rows); k++)
        {
            PlayerOption cell = row ? cells[k, index].current : cells[index, k].current;
            if (cell == target) count++;
            else if (cell == PlayerOption.NONE)
            {
                emptyCol = row ? k : index;
                emptyRow = row ? index : k;
            }
        }
        if (count == 2 && emptyCol != -1)
        {
            ChooseSpace(emptyCol, emptyRow);
            return true;
        }
        return false;
    }

    bool CheckDiagonal(PlayerOption target, bool leftToRight)
    {
        int count = 0, emptyCol = -1, emptyRow = -1;
        for (int i = 0; i < Rows; i++)
        {
            int col = leftToRight ? i : Columns - 1 - i;
            PlayerOption cell = cells[col, i].current;
            if (cell == target) count++;
            else if (cell == PlayerOption.NONE)
            {
                emptyCol = col;
                emptyRow = i;
            }
        }
        if (count == 2 && emptyCol != -1)
        {
            ChooseSpace(emptyCol, emptyRow);
            return true;
        }
        return false;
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
