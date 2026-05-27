using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class SoundEffects : MonoBehaviour, IPointerClickHandler
{
    [SerializeField] private Transform soundEffectsMusicTransform;
    [SerializeField] private Sprite soundOn;
    [SerializeField] private Sprite soundOff;

    public void OnPointerClick(PointerEventData eventData)
    {
        if(soundEffectsMusicTransform.gameObject.activeSelf)
        {
            soundEffectsMusicTransform.gameObject.SetActive(false);
            transform.GetComponent<Image>().sprite = soundOff;
        }
        else
        {
            soundEffectsMusicTransform.gameObject.SetActive(true);
            transform.GetComponent<Image>().sprite = soundOn;
        }
    }
}
