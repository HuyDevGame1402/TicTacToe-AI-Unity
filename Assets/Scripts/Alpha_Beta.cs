using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Alpha_Beta : MonoBehaviour
{
    private void Update()
    {
        if (Input.GetKey(KeyCode.T) && GameManager.Instance.currentPlayerType == PlayerType.Cricle)
        {
            Vector2Int move = GetBestMove(GameManager.Instance.GetBoard());

            Instantiate(GameManager.Instance.criclePrefab,
                GameManager.Instance.GetTileInBoard(move.x, move.y).GetComponent<GridPosition>().position,
                Quaternion.identity);

            GameManager.Instance.SetBoard(move.x, move.y, PlayerType.Cricle);
            GameManager.Instance.EvaluateGame(PlayerType.Cricle);
            GameManager.Instance.ChangePlayerType(PlayerType.Cross);
        }
    }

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

    // code thuật toán alpha beta

    public Vector2Int TestGetBestMove(PlayerType[,] board)
    {
        int bestScore = int.MinValue;
        Vector2Int bestMove = new Vector2Int(-1, -1);

        // duyệt for
        for(int x = 0; x < 3; x++)
        {
            for(int y = 0;y < 3; y++)
            {
                if (board[x, y] != PlayerType.None)
                {
                    board[x, y] = PlayerType.Cricle;
                    int score = TestAlphaBeta(GameManager.Instance.GetBoard(),0, false, bestScore);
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
    // Vp là điểm của nút cha
    // Vq là điểm của nút con của nút P

    // Có 2 th xảy ra nếu nút cha là lấy Max => đk cắt alpha là Vp >= Vq
    // nếu nút cha lấy Min => đk cắt beta là Vp <= Vq
    public int TestAlphaBeta(PlayerType[,] board, int depth, bool isMax, int Vp)
    {
        // tính điểm trả về nếu đã đánh full ô hoặc win hay thua
        if (GameManager.Instance.EvaluateGame(PlayerType.Cricle) == GameResult.Win)
        {
            return 1;
        }
        if (GameManager.Instance.EvaluateGame(PlayerType.Cross) == GameResult.Win)
        {
            return -1;
        }
        if (GameManager.Instance.EvaluateGame(PlayerType.None) == GameResult.Draw)
        {
            return 0;
        }

        // tính điểm của thuật toán dựa vào biến bool để bt máy hay người đánh
        int bestScore = isMax ? int.MinValue : int.MaxValue;


        for(int x = 0; x < 3; x++)
        {
            for(int y = 0; y < 3; y++)
            {
                if (board[x, y] != PlayerType.None)
                {
                    board[x, y] = isMax ? PlayerType.Cricle : PlayerType.Cross;
                    int Vq = TestAlphaBeta(GameManager.Instance.GetBoard(), depth + 1, !isMax, bestScore);
                    board[x,y] = PlayerType.None;

                    if (isMax)
                    {
                        if(Vq >= Vp)
                        {
                            return Vq;
                        }
                        bestScore = Mathf.Max(bestScore, Vq);
                    }
                    else
                    {
                        if(Vq <= Vp)
                        {
                            return Vq;
                        }
                        bestScore = Mathf.Min(bestScore, Vq);   
                    }
                }
            }
        }
        return bestScore;
    }
}
