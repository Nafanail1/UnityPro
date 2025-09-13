using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class POrtalButon : MonoBehaviour, Iclicable
{
    [SerializeField] private GameObject prefab;
    public void OnClick()
    {
       prefab.SetActive(true);
    }
}
