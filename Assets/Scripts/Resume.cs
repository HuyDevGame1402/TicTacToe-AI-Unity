using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Resume : MonoBehaviour, IPointerClickHandler
{
    public void OnPointerClick(PointerEventData eventData)
    {
        GameManager.Instance.SetUIActive(true);

        Settings.Instance.SetAnimationUi(false);
        Settings.Instance.isShow = false;
    }
}
