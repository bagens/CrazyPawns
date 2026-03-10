using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CrazyPawn;

public class PawnMover : MonoBehaviour
{
    public PawnSelector pawnSelector;
    public CrazyPawnSettings settings;
    
    public float cellSize = 1.5f;
    private float minX, maxX, minZ, maxZ;
    private Renderer[] pawnRenderers;
    private Material[] originalMats;


    
    private bool isOut = false;
    Camera cam;
    

    void Start()
    {
         cam = Camera.main;
            float boardSize = cellSize * settings.CheckerboardSize;
            minX = -boardSize / 2f;
            maxX =  boardSize / 2f;
            minZ = -boardSize / 2f;
            maxZ =  boardSize / 2f;
    }

    
    void Update()
    {
        if (pawnSelector.selectedPawn != null && Input.GetMouseButton(0))
        {
            if (pawnRenderers == null)
                {
                    pawnRenderers = pawnSelector.selectedPawn.GetComponentsInChildren<Renderer>();
                    originalMats = new Material[pawnRenderers.Length];
                    for (int i = 0; i < pawnRenderers.Length; i++)
                    {
                        originalMats[i] = pawnRenderers[i].material;
                        
                        
                        
                    }
                }
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            float enter;


                if (plane.Raycast(ray, out enter))
                {
                    Vector3 pos = ray.GetPoint(enter);
                    pawnSelector.selectedPawn.transform.position = pos;
                    isOut = (pos.x < minX || pos.x > maxX || pos.z < minZ || pos.z > maxZ);
                    if (isOut)
                        {
                            for (int i = 0; i < pawnRenderers.Length; i++)
                                pawnRenderers[i].material = settings.DeleteMaterial;
                        }
                        else
                        {
                            for (int i = 0; i < pawnRenderers.Length; i++)
                                pawnRenderers[i].material = originalMats[i];
                        }
                }



            
        }
        if (Input.GetMouseButtonUp(0))
        {
            if (isOut)
            {
                Destroy(pawnSelector.selectedPawn);
            }
            pawnSelector.selectedPawn = null;
            pawnRenderers = null;
            originalMats = null;
            
        }
        
    }
}
