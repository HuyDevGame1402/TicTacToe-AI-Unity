using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class Music : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Transform musicTransform;
    [SerializeField] private Sprite musicOn;
    [SerializeField] private Sprite musicOff;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (musicTransform.gameObject.activeSelf)
        {
            musicTransform.gameObject.SetActive(false);
            transform.GetComponent<Image>().sprite = musicOff;
        }
        else
        {
            musicTransform.gameObject.SetActive(true);
            transform.GetComponent<Image>().sprite = musicOn;
        }
    }
}
