using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using TMPro;
public class StartGame : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Transform lines;
    [SerializeField] private Transform grid;
    [SerializeField] private Transform startGameButton;
    [SerializeField] private Transform ai_MiniMax;
    public void OnPointerClick(PointerEventData eventData)
    {
        Debug.Log("Ảnh đã được click!");
        
        if(transform.GetComponent<TextMeshProUGUI>().text == "Start Game")
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.SetGameMode(GameMode.PlayerVsPlayer);
            }
            else
            {
                Debug.LogError("GameManager.Instance is null");
            }
        }
        else
        {
            GameManager.Instance.SetGameMode(GameMode.PlayerVsAI);
            ai_MiniMax.gameObject.SetActive(true);
        }
        lines.gameObject.SetActive(true);
        grid.gameObject.SetActive(true);
        for(int i = 0; i < startGameButton.childCount - 1; i++)
        {
            startGameButton.GetChild(i).gameObject.SetActive(false);
        }
        GameManager.Instance.SetCurrentPlayerType();
        GameUI.Instance.SetUiArrow(GameManager.Instance.currentPlayerType);
        GameManager.Instance.SetUIActive(true);
    }
}
