using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class Settings : Singleton<Settings>, IPointerClickHandler
{
    [SerializeField] private Transform uiSetting;
    [SerializeField] private Animator animator;

    public bool isShow = false;

    protected override void Awake()
    {
        base.Awake();
    }
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isShow) return;
        isShow = true;
        uiSetting.gameObject.SetActive(isShow);
        GameManager.Instance.SetUIActive(false);
        SetAnimationUi(true);
    }

    public void SetAnimationUi(bool isShow)
    {
        animator.SetBool("isShow", isShow);
    }
    
}
