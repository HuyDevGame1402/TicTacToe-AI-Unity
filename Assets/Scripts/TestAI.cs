using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TestAI : MonoBehaviour
{
    public double count;

    private void Update()
    {
        if (Input.GetKey(KeyCode.M) && GameManager.Instance.currentPlayerType == PlayerType.Cricle){
            // minimax
            count = 0;
            Vector2Int move = GetBestMove(GameManager.Instance.GetBoard());
            Debug.Log($"[Minimax] AI chọn ô ({move.x}, {move.y})");

            Instantiate(GameManager.Instance.criclePrefab,
                GameManager.Instance.GetTileInBoard(move.x, move.y).GetComponent<GridPosition>().position,
                Quaternion.identity, GameManager.Instance.SymbolsParent);

            GameManager.Instance.SetBoard(move.x, move.y, PlayerType.Cricle);
            GameManager.Instance.EvaluateGame(PlayerType.Cricle);
            GameManager.Instance.ChangePlayerType(PlayerType.Cross);
            Debug.Log("Số lần duyệt qua các nút của thuật toán minimax: " + count.ToString());
        } 
        else if (Input.GetKey(KeyCode.A) && GameManager.Instance.currentPlayerType == PlayerType.Cricle)
        {
            // alphabeta
            count = 0;
            Vector2Int move = GetBestMoveAlphaBeta(GameManager.Instance.GetBoard());
            Debug.Log($"[Alpha-Beta Vp/Vq] AI chọn ô ({move.x}, {move.y})");

            Instantiate(GameManager.Instance.criclePrefab,
                GameManager.Instance.GetTileInBoard(move.x, move.y).GetComponent<GridPosition>().position,
                Quaternion.identity, GameManager.Instance.SymbolsParent);

            GameManager.Instance.SetBoard(move.x, move.y, PlayerType.Cricle);
            GameManager.Instance.EvaluateGame(PlayerType.Cricle);
            GameManager.Instance.ChangePlayerType(PlayerType.Cross);
            Debug.Log("Số lần duyệt qua các nút của thuật toán alpha beta: " + count.ToString());
        }
    }

    // Minimax
    public Vector2Int GetBestMove(PlayerType[,] board)
    {
        int bestScore = int.MinValue;
        Vector2Int bestMove = new Vector2Int(-1, -1);

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    board[x, y] = PlayerType.Cricle; // Máy chọn (O)
                    int score = Minimax(GameManager.Instance.GetBoard(), false);
                    board[x, y] = PlayerType.None;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = new Vector2Int(x, y);
                    }
                }
            }
        }

        return bestMove;
    }

    private int Minimax(PlayerType[,] board, bool isMaximizing)
    {
        count++;
        GameResult resultO = GameManager.Instance.EvaluateGame(PlayerType.Cricle);
        GameResult resultX = GameManager.Instance.EvaluateGame(PlayerType.Cross);

        if (resultO == GameResult.Win)
        {
            return 1; // AI thắng
        }
        if (resultX == GameResult.Win)
        {
            return -1; // Người chơi thắng
        }
        if (GameManager.Instance.EvaluateGame(PlayerType.Cricle) == GameResult.Draw)
        {
            return 0; // Hòa
        }

        int bestScore = isMaximizing ? int.MinValue : int.MaxValue;

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    board[x, y] = isMaximizing ? PlayerType.Cricle : PlayerType.Cross;
                    int score = Minimax(GameManager.Instance.GetBoard(), !isMaximizing);
                    board[x, y] = PlayerType.None;

                    bestScore = isMaximizing ? Mathf.Max(score, bestScore) : Mathf.Min(score, bestScore);
                }
            }
        }

        return bestScore;
    }


    public Vector2Int GetBestMoveAlphaBeta(PlayerType[,] board)
    {
        int bestScore = int.MinValue;
        Vector2Int bestMove = new Vector2Int(-1, -1);

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    board[x, y] = PlayerType.Cricle;
                    int score = Evaluate(board, 0, false, bestScore); // AI là MAX, gọi MIN tiếp theo
                    board[x, y] = PlayerType.None;

                    if (score > bestScore)
                    {
                        bestScore = score;
                        bestMove = new Vector2Int(x, y);
                    }
                }
            }
        }

        return bestMove;
    }

    private int Evaluate(PlayerType[,] board, int depth, bool isMax, int Vp)
    {
        
        count++;
        GameResult resultO = GameManager.Instance.EvaluateGame(PlayerType.Cricle);
        GameResult resultX = GameManager.Instance.EvaluateGame(PlayerType.Cross);
        GameResult resultDraw = GameManager.Instance.EvaluateGame(PlayerType.None);

        if (resultO == GameResult.Win) return 1;
        if (resultX == GameResult.Win) return -1;
        if (resultDraw == GameResult.Draw) return 0;

        int bestValue = isMax ? int.MinValue : int.MaxValue;

        for (int x = 0; x < 3; x++)
        {
            for (int y = 0; y < 3; y++)
            {
                if (board[x, y] == PlayerType.None)
                {
                    board[x, y] = isMax ? PlayerType.Cricle : PlayerType.Cross;

                    int Vq = Evaluate(board, depth + 1, !isMax, bestValue);

                    board[x, y] = PlayerType.None;

                    if (isMax)
                    {
                        if (Vq >= Vp) return Vq; // Cắt tỉa α
                        bestValue = Mathf.Max(bestValue, Vq);
                    }
                    else
                    {
                        if (Vq <= Vp) return Vq; // Cắt tỉa β
                        bestValue = Mathf.Min(bestValue, Vq);
                    }
                }
            }
        }

        return bestValue;
    }
}
