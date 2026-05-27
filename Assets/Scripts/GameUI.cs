using UnityEngine;
using TMPro;


public class GameUI : Singleton<GameUI>
{
    public Transform grid;
    public Transform lines;
    public Transform buttonStartGame;
    public Transform buttonPlayVsAi;
    public Transform crossArrow;
    public Transform cricleArrow;
    public Transform buttonNewGame;
    public TextMeshProUGUI textCrossScore;
    public TextMeshProUGUI textCricleScore;

    protected override void Awake()
    {
        base.Awake();
        crossArrow.gameObject.SetActive(false);
        cricleArrow.gameObject.SetActive(false);
    }
    public void SetUiArrow(PlayerType playerType)
    {
        if(playerType == PlayerType.Cross)
        {
            crossArrow.gameObject.SetActive(true);
            cricleArrow.gameObject.SetActive(false);
        }
        else if(playerType == PlayerType.Cricle)
        {
            crossArrow.gameObject.SetActive(false);
            cricleArrow.gameObject.SetActive(true);
        }
        else
        {
            crossArrow.gameObject.SetActive(false);
            cricleArrow.gameObject.SetActive(false);
        }
    }

    public void SetUIScore(int crossScore, int cricleScore)
    {
        textCrossScore.text = crossScore.ToString();
        textCricleScore.text = cricleScore.ToString();
    }

}
