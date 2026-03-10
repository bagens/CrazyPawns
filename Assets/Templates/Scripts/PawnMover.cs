using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawnMover : MonoBehaviour
{
    public PawnSelector pawnSelector;
    public LayerMask pawnLayer;
    private bool isOut = true;
    Camera cam;
    

    void Start()
    {
         cam = Camera.main;
        
    }

    
    void Update()
    {
        if (pawnSelector.selectedPawn != null && Input.GetMouseButton(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit,100, pawnLayer))
            {
                if (hit.collider.gameObject.layer == LayerMask.NameToLayer("Board"))
                {
                    pawnSelector.selectedPawn.transform.position = hit.point;
                }
            }


            
        }
        if (Input.GetMouseButtonUp(0))
        {
            pawnSelector.selectedPawn = null;
        }
        
    }
}
