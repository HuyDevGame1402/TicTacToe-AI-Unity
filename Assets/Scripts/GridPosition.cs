using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GridPosition : MonoBehaviour
{
    public int x, y;
    public Vector2 position;

    private void OnMouseDown()
    {
        if(GameManager.Instance.currentPlayerType == PlayerType.Cross || GameManager.Instance.gameMode == GameMode.PlayerVsPlayer)
        {
            SpawnSymbol();
        }
    }

    private void SpawnSymbol()
    {
        Transform prefab;
        PlayerType currentPlayerType = GameManager.Instance.currentPlayerType;

        if (currentPlayerType == PlayerType.Cross)
            prefab = GameManager.Instance.crossPrefab;
        else
            prefab = GameManager.Instance.criclePrefab;
        Instantiate(prefab, position, Quaternion.identity, GameManager.Instance.SymbolsParent);
        GameManager.Instance.SetBoard(x, y, currentPlayerType);

        SoundManager.Instance.PlayerPlaceMark();

        GameResult result = GameManager.Instance.EvaluateGame(currentPlayerType);
        PlayerType nextPlayerType = (currentPlayerType == PlayerType.Cross) ? PlayerType.Cricle : PlayerType.Cross;
        if (result == GameResult.Win || result == GameResult.Draw)
        {
            GameUI.Instance.SetUiArrow(PlayerType.None);
        }
        else
        {
            GameUI.Instance.SetUiArrow(nextPlayerType);
        }

        // sound win

        if(result == GameResult.Win)
        {
            SoundManager.Instance.PlayWinMusic();
            GameManager.Instance.EndGame(result);
            GameManager.Instance.SetScore(currentPlayerType);
            GameUI.Instance.SetUIScore(GameManager.Instance.crossScore, GameManager.Instance.cricleScore);
        }
        if(result == GameResult.Draw)
        {
            GameManager.Instance.EndGame(result);
        }
        GameManager.Instance.ChangePlayerType(nextPlayerType);
        GetComponent<BoxCollider2D>().enabled = false;
        if(result != GameResult.Win && result != GameResult.Draw)
        {
            if (GameManager.Instance.gameMode == GameMode.PlayerVsAI && !GameManager.Instance.IsFullBoard()

                && GameManager.Instance.currentPlayerType == PlayerType.Cricle)
            {
                //Vector2Int aiMove = AI_MiniMax.Instance.GetBestMove(GameManager.Instance.GetBoard());
                //Debug.Log($"Máy (O) nên đánh tại: {aiMove.x}, {aiMove.y}");

                StartCoroutine(AI_MiniMax.Instance.AIMakeMove());
            }
        }
    }

}
