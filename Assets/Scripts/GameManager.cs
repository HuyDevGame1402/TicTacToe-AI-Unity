using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI.Table;

public enum PlayerType
{
    None,
    Cross,
    Cricle
}
public enum GameResult
{
    None,
    Win,
    Draw
}

public enum GameMode
{
    PlayerVsPlayer,
    PlayerVsAI
}

public class GameManager : Singleton<GameManager>
{
    public Transform crossPrefab;
    public Transform criclePrefab;
    public Transform gridManager;
    public PlayerType currentPlayerType;
    public GameMode gameMode;
    public int crossScore;
    public int cricleScore;

    public Transform lineWiner;
    public int rotationLineWiner;
    public int x;
    public int y;

    public Transform SymbolsParent;
    public Transform lineWinerSpawn;
    public Transform newGameButton;

    private PlayerType[,] board = new PlayerType[3, 3];
    private Transform[,] grid = new Transform[3, 3];
    

    protected override void Awake()
    {
        base.Awake();
        int count = 0;
        for(int i = 0; i < 3; i++)
        {
            for(int j = 0; j < 3; j++)
            {
                grid[i, j] = gridManager.GetChild(count);
                count++;
            }
        }

    }
    public void SetCurrentPlayerType()
    {
        currentPlayerType = PlayerType.Cross;
    }
    public void SetGameMode(GameMode gameMode)
    {
        this.gameMode = gameMode;
    }
    public Transform GetTileInBoard(int x, int y)
    {
        return grid[x, y];
    }
    public void ChangePlayerType(PlayerType currentPlayerType)
    {
        this.currentPlayerType = currentPlayerType;
    }
    public void SetBoard(int x, int y, PlayerType playerType)
    {
        board[x, y] = playerType;
    }
    public PlayerType[,] GetBoard()
    {
        return board;
    }
    public void SetScore(PlayerType playerType)
    {
        if(playerType == PlayerType.Cross)
        {
            crossScore += 1;
        }
        else if(playerType == PlayerType.Cricle)
        {
            cricleScore += 1;
        }
    }
    public GameResult EvaluateGame(PlayerType player)
    {
        // Check hàng ngang
        for (int row = 0; row < 3; row++)
        {
            if (board[row, 0] == player && board[row, 1] == player && board[row, 2] == player)
            {
                //SpawnLineWiner(lineWiner, 0, row, 1);
                //EndGame();
                SetRotationLineWiner(0);
                SetPositionLineWiner(row, 1);
                return GameResult.Win;
            }    

        }

        // Check cột dọc
        for (int col = 0; col < 3; col++)
        {
            if (board[0, col] == player && board[1, col] == player && board[2, col] == player)
            {
                //SpawnLineWiner(lineWiner, 90, 1, col);
                //EndGame();
                SetRotationLineWiner(90);
                SetPositionLineWiner(1, col);
                return GameResult.Win;
            }    
                
        }

        // Check đường chéo
        if (board[0, 0] == player && board[1, 1] == player && board[2, 2] == player)
        {
            //SpawnLineWiner(lineWiner, -45, 1, 1);
            //EndGame();
            SetRotationLineWiner(-45);
            SetPositionLineWiner(1, 1);
            return GameResult.Win;
        }    
            
        if (board[0, 2] == player && board[1, 1] == player && board[2, 0] == player)
        {
            //SpawnLineWiner(lineWiner, 45, 1, 1);
            //EndGame();
            SetRotationLineWiner(45);
            SetPositionLineWiner(1, 1);
            return GameResult.Win;
        }    

        // Check hòa
        bool isBoardFull = true;
        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    isBoardFull = false;
                    break;
                }
            }
        }

        if (isBoardFull)
        {
            //EndGame();
            return GameResult.Draw;
        }
        return GameResult.None;
    }
    public void SetRotationLineWiner(int rotation)
    {
        rotationLineWiner = rotation;
    }
    public void SetPositionLineWiner(int x, int y)
    {
        this.x = x;
        this.y = y;
    }
    public void EndGame(GameResult result)
    {
        SetUIActive(false);
        newGameButton.gameObject.SetActive(true);
        SetPlayerTypeNone();
        if(result == GameResult.Win)
        {
            SpawnLineWiner(lineWiner, x, y);
        }
    }
    public void SetPlayerTypeNone()
    {
        for (int i = 0; i < 3; i++)
        {
            for (int j = 0; j < 3; j++)
            {
                board[i, j] = PlayerType.None;
            }
        }
    }
    public void SetUIActive(bool active)
    {
        for (int i = 0; i < gridManager.childCount; i++)
        {
            gridManager.GetChild(i).GetComponent<BoxCollider2D>().enabled = active;
        }
    }
    private void SpawnLineWiner(Transform lineWiner, int x, int y)
    {
        if(lineWinerSpawn.childCount == 0)
        {
            Quaternion rot = Quaternion.Euler(0, 0, rotationLineWiner);
            Vector2 position = GetTileInBoard(x, y).GetComponent<GridPosition>().position;

            Instantiate(lineWiner, position, rot, lineWinerSpawn);
        }
    }
    public bool IsFullBoard()
    {
        for(int x = 0; x < 3; x++)
        {
            for(int  y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    return false;
                }
            }
        }

        return true;
    }
}
