using UnityEngine;
using System.Collections.Generic;

public class SocketManager : MonoBehaviour
{
    public static SocketManager Instance;

    private Socket firstSelected = null; 
    private Dictionary<Socket, Color> originalColors = new Dictionary<Socket, Color>();

    private LineRenderer tempLine; // временная линия для drag
    private Camera cam;
    public bool isDraggingSocket = false;
    private Vector3 mouseDownPos;
    private bool dragInProgress = false;
    private const float DragStartPixels = 6f;

    void Awake()
    {
        if (Instance == null)
            Instance = this;
        else
            Destroy(gameObject);

        cam = Camera.main;
    }

    public void SelectSocket(Socket s)
    {
        if (s == null) return;

        // если кликнули на уже выбранный сокет — снимаем выделение
        if (firstSelected == s)
        {
            HighlightSocket(s, false);
            DestroyTempLine();
            firstSelected = null;
            return;
        }

        HighlightSocket(s, true);

        if (firstSelected == null)
        {
            // первый выбранный сокет
            firstSelected = s;
            CreateTempLine(firstSelected.transform.position);
            isDraggingSocket = true;
            mouseDownPos = Input.mousePosition;
            dragInProgress = false;
        }
        else
        {
            // второй выбранный сокет
            if (s.parentPawn != firstSelected.parentPawn)
            {
                Connection.CreateConnection(firstSelected, s);
            }

            HighlightSocket(firstSelected, false);
            HighlightSocket(s, false);
            DestroyTempLine();
            firstSelected = null;
            dragInProgress = false;
        }
    }

    void Update()
    {
        // Drag-to-connect логика
        if (firstSelected != null && Input.GetMouseButton(0))
        {
            if (!dragInProgress)
            {
                float sqrDist = (Input.mousePosition - mouseDownPos).sqrMagnitude;
                if (sqrDist >= DragStartPixels * DragStartPixels)
                {
                    dragInProgress = true;
                }
            }
        }

        if (dragInProgress && tempLine != null )
        {
            Ray ray = cam.ScreenPointToRay(Input.mousePosition);
            Plane plane = new Plane(Vector3.up, Vector3.zero);
            if (plane.Raycast(ray, out float enter))
            {
                Vector3 mousePos = ray.GetPoint(enter);
                mousePos.y += 0.02f;
                Vector3 start = firstSelected.transform.position;
                start.y += 0.02f;
                tempLine.SetPosition(0, firstSelected.transform.position);//начало
                tempLine.SetPosition(1, mousePos); // конец временной линии под мышью
            }
        }

        // Отпускание мыши вне сокета
        if (firstSelected != null && Input.GetMouseButtonUp(0))
        {
            if (dragInProgress)
            {
                Ray ray = cam.ScreenPointToRay(Input.mousePosition);
                if (Physics.Raycast(ray, out RaycastHit hit, 100))
                {
                    Socket hitSocket = hit.collider.GetComponent<Socket>();
                    if (hitSocket != null && hitSocket.parentPawn != firstSelected.parentPawn)
                    {
                        Connection.CreateConnection(firstSelected, hitSocket);
                    }
                }
                HighlightSocket(firstSelected, false);
                DestroyTempLine();
                firstSelected = null;
                isDraggingSocket = false;
                dragInProgress = false;
            }
        }
    }

    void HighlightSocket(Socket s, bool highlight)
    {
        Renderer r = s.GetComponent<Renderer>();
        if (r == null) return;

        if (highlight)
        {
            if (!originalColors.ContainsKey(s))
                originalColors[s] = r.material.color;

            r.material.color = Color.yellow;
        }
        else
        {
            if (originalColors.ContainsKey(s))
                r.material.color = originalColors[s];
        }
    }

    void CreateTempLine(Vector3 start)
    {
        GameObject go = new GameObject("TempLine");
        tempLine = go.AddComponent<LineRenderer>();
        tempLine.startWidth = 0.07f;
        tempLine.endWidth = 0.07f;
        tempLine.material = new Material(Shader.Find("Unlit/Color"));
        tempLine.material.color = Color.white;
        tempLine.positionCount = 2;
        tempLine.SetPosition(0, start);
        tempLine.SetPosition(1, start);
        tempLine.useWorldSpace = true;
        
    }

    void DestroyTempLine()
    {
        if (tempLine != null)
        {
            Destroy(tempLine.gameObject);
            tempLine = null;
        }
    }
}
