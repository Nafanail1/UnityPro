using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class leterr : MonoBehaviour,Iclicable
{
    private MeshRenderer meshRenderer;
    private Material material;
    
    private void Awake()
    {

        meshRenderer = GetComponent<MeshRenderer>();
        material=meshRenderer.material;
    }
    // Start is called before the first frame update
     void Iclicable.OnClick()
    {
        Sequence sequence = DOTween.Sequence();
        sequence.Append(material.DOColor(Color.red,2.0f));
        sequence.AppendInterval(1.0f);
        sequence.Append(material.DOColor(Color.white, 2.0f));
        sequence.Play();

    }
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
