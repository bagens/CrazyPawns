using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMover : MonoBehaviour
{
    
    private Camera cam;
    private Plane boardPlane;
    public PawnSelector pawnSelector;
    private Vector3 lastPoint;
    public float zoomSpeed = 10f;
    public float minZoom = 5f;
    public float maxZoom = 25f;
    private bool isDragging = false;
    
    void Start()
    {
     cam = Camera.main;   
     boardPlane = new Plane(Vector3.up, Vector3.zero * 0);
    }

        void Update()
    {
        if (Input.GetMouseButtonDown(0) && pawnSelector.selectedPawn == null)
            {
                isDragging = true;
            }
        if (pawnSelector.selectedPawn == null)
        {
             HandleDrag();
        }
        HandleZoom();
        
    }
   void HandleDrag()
    {
        if (Input.GetMouseButtonDown(0) && pawnSelector.selectedPawn == null)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (boardPlane.Raycast(ray, out float enter))
            {
                lastPoint = ray.GetPoint(enter);
                isDragging = true;
            }
        }

        if (Input.GetMouseButton(0) && isDragging)
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            if (boardPlane.Raycast(ray, out float enter))
            {
                Vector3 currentPoint = ray.GetPoint(enter);
                Vector3 delta = lastPoint - currentPoint ;
                delta.y = 0;

                cam.transform.position += delta * 0.8f; // или cam.transform.position += delta * 0.9f для сглаживания

                lastPoint = currentPoint;
            }
        }

        if (Input.GetMouseButtonUp(0))
            isDragging = false;
    }
    void HandleZoom()
    {
        float scroll = Input.mouseScrollDelta.y;
        if (scroll != 0)
        {
                Vector3 newPos = cam.transform.position + cam.transform.forward * scroll * zoomSpeed;

                if (newPos.y >= minZoom && newPos.y <= maxZoom)
                {
                    cam.transform.position = newPos;
                }
        } 
        if (isDragging) return;
    }
    

}
