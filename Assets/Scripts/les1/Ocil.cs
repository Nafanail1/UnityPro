using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Camera))]
public class Ocil : MonoBehaviour
{
   private Camera cam;
    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    void Start()
    {
        
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0) == true)

        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);

            if(Physics.Raycast(ray, out RaycastHit hitInfo))
            {
                if (hitInfo.collider.TryGetComponent(out Iclicable clicable))
                {
                    clicable.OnClick();
                } 
            }
        }
    }
}
