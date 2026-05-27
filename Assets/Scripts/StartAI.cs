using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartAI : MonoBehaviour
{
    public void StartAIMiniMax()
    {
        StartCoroutine(AI_MiniMax.Instance.AIMakeMove());
    }
}
