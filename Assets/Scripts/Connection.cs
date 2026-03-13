using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Connection : MonoBehaviour
{
    public Socket socketA;
    public Socket socketB;
    private LineRenderer line;

    public static void CreateConnection (Socket a, Socket b)
    {
        GameObject connObj = new GameObject("Connection");
        Connection conn = connObj.AddComponent<Connection>();
        conn.socketA = a;
        conn.socketB = b;
        conn.line = connObj.AddComponent<LineRenderer>();
        conn.line.startWidth = 0.07f;
        conn.line.endWidth = 0.07f;
        conn.line.material = new Material(Shader.Find("Unlit/Color"));
        conn.line.material.color = Color.white;
        conn.line.positionCount = 2;
    }
    public bool ContainsSoket(Socket s)
    {
        return s == socketA || s == socketB;
    }
    void Update()
    {
        if (socketA != null && socketB !=null)
        {
            line.SetPosition(0, socketA.transform.position);
            line.SetPosition(1, socketB.transform.position);
        }
        else
        {
            Destroy(this.gameObject);
        }
    }
    
    
}
