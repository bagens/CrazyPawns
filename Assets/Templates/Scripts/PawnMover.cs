using UnityEngine;
using CrazyPawn;

public class PawnMover : MonoBehaviour
{
    public PawnSelector pawnSelector;
    public GameObject currentPawn;
    public CrazyPawnSettings settings;

    public float cellSize = 1.5f;

    private float minX, maxX, minZ, maxZ;

    private Renderer[] pawnRenderers;
    private Material[] originalMats;

    private bool isOut = false;

    private Camera cam;
    private Plane boardPlane;

    void Start()
    {
        cam = Camera.main;

        float boardSize = cellSize * settings.CheckerboardSize;

        minX = -boardSize / 2f;
        maxX =  boardSize / 2f;
        minZ = -boardSize / 2f;
        maxZ =  boardSize / 2f;

        boardPlane = new Plane(Vector3.up, Vector3.zero);
    }

    void Update()
    {

        if (SocketManager.Instance.isDraggingSocket) return;
        if (pawnSelector.selectedPawn != null &&  Input.GetMouseButton(0))
        {
              MovePawn();
        }


        if (Input.GetMouseButtonUp(0))
        {
            ReleasePawn();
        }

    }

    void MovePawn()
    {
        if (pawnSelector.selectedPawn != currentPawn)
            {
                currentPawn = pawnSelector.selectedPawn;
                InitPawn();
            }
        if (pawnRenderers == null)
            InitPawn();

        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        float enter;

        if (boardPlane.Raycast(ray, out enter))
        {
            Vector3 pos = ray.GetPoint(enter);
            pawnSelector.selectedPawn.transform.position = pos;

            bool nowOut = (pos.x < minX || pos.x > maxX || pos.z < minZ || pos.z > maxZ);

            if (nowOut != isOut)
            {
                isOut = nowOut;

                if (isOut)
                    SetMaterial(settings.DeleteMaterial);
                else
                    RestoreMaterial();
            }
        }
    }

    void InitPawn()
    {
        pawnRenderers = pawnSelector.selectedPawn.GetComponentsInChildren<Renderer>();

        originalMats = new Material[pawnRenderers.Length];

        for (int i = 0; i < pawnRenderers.Length; i++)
        {
            originalMats[i] = pawnRenderers[i].material;
        }
    }

    void SetMaterial(Material mat)
    {
        for (int i = 0; i < pawnRenderers.Length; i++)
        {
            pawnRenderers[i].material = mat;
        }
    }

    void RestoreMaterial()
    {
        for (int i = 0; i < pawnRenderers.Length; i++)
        {
            pawnRenderers[i].material = originalMats[i];
        }
    }

    void ReleasePawn()
    {
        if (isOut)
        {
            Destroy(pawnSelector.selectedPawn);
        }

        pawnSelector.selectedPawn = null;
        pawnRenderers = null;
        originalMats = null;
        isOut = false;
    }
    bool IsPointerOverSocket()
    {
        Ray ray = cam.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit, 100))
        {
            return hit.collider.GetComponent<Socket>() != null;
        }
        return false;
    }

}