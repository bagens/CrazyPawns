using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Socket : MonoBehaviour
{
    public GameObject parentPawn;
    public List<Connection> connection = new List<Connection>();
    
    
    void Start()
    {
        
    }

    
    void Update()
    {

        
    }
    void   OnMouseDown() 
    {
        SocketManager.Instance.isDraggingSocket = true;
        SocketManager.Instance.SelectSocket(this);
        
        
    }
    public bool TryConnect(Socket other)
    {
        if (other == null || other.parentPawn == this.parentPawn)
        return false;
        
         Connection.CreateConnection(this, other);
        return true;
    }
    void OnMouseUp()
    {
        SocketManager.Instance.isDraggingSocket = false;
    }
}
