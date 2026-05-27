using UnityEngine;
using UnityEngine.EventSystems;

public class NewGame : MonoBehaviour, IPointerClickHandler
{
    public StartAI startAI;
    public void OnPointerClick(PointerEventData eventData)
    {
        if (GameManager.Instance.lineWinerSpawn.childCount != 0)
        {
            Debug.Log("Destroy!");
            Destroy(GameManager.Instance.lineWinerSpawn.GetChild(0).gameObject);
        }
        for (int i = 0; i < GameManager.Instance.SymbolsParent.childCount; i++)
        {
            Destroy(GameManager.Instance.SymbolsParent.GetChild(i).gameObject);
        }
        for (int i = 0; i < GameManager.Instance.gridManager.childCount; i++)
        {
            GameManager.Instance.gridManager.GetChild(i).GetComponent<BoxCollider2D>().enabled = true;
        }
        GameManager.Instance.newGameButton.gameObject.SetActive(false);
        GameUI.Instance.SetUiArrow(GameManager.Instance.currentPlayerType);
        if (GameManager.Instance.gameMode == GameMode.PlayerVsAI)
        {
            if (GameManager.Instance.currentPlayerType == PlayerType.Cricle)
            {
                startAI.StartAIMiniMax();
            }
        }
    }
}
