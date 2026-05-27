using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Exit : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        if(GameManager.Instance.lineWinerSpawn.childCount != 0)
        {
            Destroy(GameManager.Instance.lineWinerSpawn.GetChild(0).gameObject);
        }
        for (int i = 0; i < GameManager.Instance.SymbolsParent.childCount; i++)
        {
            Destroy(GameManager.Instance.SymbolsParent.GetChild(i).gameObject);
        }
        GameManager.Instance.SetPlayerTypeNone();
        GameUI.Instance.grid.gameObject.SetActive(false);
        GameUI.Instance.lines.gameObject.SetActive(false);
        GameUI.Instance.buttonStartGame.gameObject.SetActive(true);
        GameUI.Instance.buttonPlayVsAi.gameObject.SetActive(true);
        Settings.Instance.SetAnimationUi(false);
        Settings.Instance.isShow = false;
        GameUI.Instance.SetUiArrow(PlayerType.None);

        if (GameUI.Instance.buttonNewGame.gameObject.activeSelf)
        {
            GameUI.Instance.buttonNewGame.gameObject.SetActive(false);
        }
        GameManager.Instance.crossScore = 0;
        GameManager.Instance.cricleScore = 0;
        GameUI.Instance.SetUIScore(GameManager.Instance.crossScore, GameManager.Instance.cricleScore);
    }
}
