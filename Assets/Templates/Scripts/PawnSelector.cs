using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PawnSelector : MonoBehaviour
{
    Camera cam;
    public GameObject selectedPawn;
   
        void Start()
    {
        cam = Camera.main;
        
    }

  
    void Update()
    {   
        
        
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            if (Physics.Raycast(ray, out hit,100))
            { 
               Transform t = hit.collider.transform;
                while (t != null && !t.CompareTag("Pawn"))
                {
                    t = t.parent;
                }
                if (t != null)
                {
                    selectedPawn = t.gameObject;
                }
                else
                {
                    selectedPawn = null;
                }
                
               
            }
            if(hit.collider != null)
                Debug.Log(hit.collider.gameObject.name);

        }
    }

}
