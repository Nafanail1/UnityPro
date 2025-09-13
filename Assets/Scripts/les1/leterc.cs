using DG.Tweening;
using System.Collections;
using System.Collections.Generic;

using UnityEngine;

public class leterc : MonoBehaviour, Iclicable
{
   private MeshRenderer meshRenderer;
private  Material material;
    private Color colortrans;
    private Color opauqe;


    void Awake()
    {
       meshRenderer = GetComponent<MeshRenderer>();
        material = meshRenderer.material;
        colortrans= material.color;
        opauqe = material.color;
        colortrans.a = 0.9f;
    }

   
     public void OnClick()
    {
        Sequence sequense = DOTween.Sequence();
        sequense.Append(material.DOColor(colortrans, 2.0f));
        sequense.AppendInterval(1.0f);
        sequense.Append(material.DOColor(opauqe, 2.0f));
        sequense.Play();
    }
   
}

