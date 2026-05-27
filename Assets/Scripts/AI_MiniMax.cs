using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AI_MiniMax : Singleton<AI_MiniMax>
{
    protected override void Awake()
    {
        base.Awake();
    }
    public IEnumerator AIMakeMove()
    {
        yield return new WaitForSeconds(1f); // Đợi 1 giây
        PlayerType currentPlayerType = GameManager.Instance.currentPlayerType;
        Vector2Int move = GetBestMove(GameManager.Instance.GetBoard());
        Debug.Log($"AI chọn ô ({move.x}, {move.y})");

        Instantiate(GameManager.Instance.criclePrefab,
            GameManager.Instance.GetTileInBoard(move.x, move.y).GetComponent<GridPosition>().position
            , Quaternion.identity, GameManager.Instance.SymbolsParent);

        SoundManager.Instance.PlayerPlaceMark();
        GameManager.Instance.GetTileInBoard(move.x, move.y).GetComponent<BoxCollider2D>().enabled = false;
        GameManager.Instance.SetBoard(move.x, move.y, PlayerType.Cricle);
        //GameManager.Instance.EvaluateGame(PlayerType.Cricle);  // Đánh giá game sau khi AI di chuyển
        GameManager.Instance.ChangePlayerType(PlayerType.Cross); // Chuyển lượt
        GameUI.Instance.SetUiArrow(GameManager.Instance.currentPlayerType);
        GameResult result = GameManager.Instance.EvaluateGame(currentPlayerType);
        if (result == GameResult.Win)
        {
            Debug.Log("Winer!");

            SoundManager.Instance.PlayLoseMusic();
            GameManager.Instance.EndGame(result);
            GameManager.Instance.SetScore(currentPlayerType);
            GameUI.Instance.SetUIScore(GameManager.Instance.crossScore, GameManager.Instance.cricleScore);
        }
        if(result == GameResult.Draw)
        {
            GameManager.Instance.EndGame(result);
        }
        
    }

    // Phương thức Minimax để tìm nước đi tốt nhất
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

    public Vector2Int TestGetBestMove(PlayerType[,] board)
    {
        int bestScore = int.MinValue;
        Vector2Int bestMove = new Vector2Int(-1,-1);

        // duyệt for sử dụng thuật toán 

        for(int x = 0; x < 3; x++)
        {
            for(int y = 0; y < 3; y++)
            {
                // gán nc đi đầu tiên cho máy mặc định máy sẽ đánh Cricle

                // kt xem ô trong board có rỗng k
                if (board[x, y] != PlayerType.None)
                {
                    board[x, y] = PlayerType.Cricle;
                    // gọi hàm tính điểm của thuật toán Minimax
                    int score = TestMinimax(GameManager.Instance.GetBoard(), false);
                    board[x, y] = PlayerType.None;

                    if(score > bestScore)
                    {
                        bestScore = score;
                        bestMove = new Vector2Int(x, y);
                    }
                }
            }
        }

        return bestMove;
    }
    
    // thuật toán Minimax gọi đệ quy
    public int TestMinimax(PlayerType[,] board, bool isMaximizing)
    {
        // tính điểm trả về nếu đã đánh full ô hoặc win hay thua
        if(GameManager.Instance.EvaluateGame(PlayerType.Cricle) == GameResult.Win)
        {
            return 1;
        }
        if(GameManager.Instance.EvaluateGame(PlayerType.Cross) == GameResult.Win)
        {
            return -1;
        }
        if(GameManager.Instance.EvaluateGame(PlayerType.None) == GameResult.Draw)
        {
            return 0;
        }

        // tính điểm của thuật toán dựa vào biến bool để bt máy hay người đánh
        int bestScore = isMaximizing ? int.MinValue : int.MaxValue;

        // duyệt for đệ quy


        for(int x = 0; x < 3; x++)
        {
            for (int y = 0;y < 3; y++)
            {
                if (board[x, y] != PlayerType.None)
                {
                    // máy hoặc ng đánh dựa vào biến bool máy là max ng là min
                    board[x, y] = isMaximizing ? PlayerType.Cricle : PlayerType.Cross;
                    // đệ quy tính điểm
                    int score = TestMinimax(GameManager.Instance.GetBoard(), !isMaximizing);
                    // gán lại none sau khi đã có điểm
                    board[x, y] = PlayerType.None;

                    // tính điểm
                    bestScore = isMaximizing ? Mathf.Max(bestScore, score) : Mathf.Min(bestScore, score);
                }
            }
        }
        return bestScore;
    }

}
