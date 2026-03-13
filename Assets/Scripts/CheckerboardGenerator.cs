using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CrazyPawn;

public class CheckerboardGenerator : MonoBehaviour
{
    public GameObject cellPrefab;//префаб клетки
    public CrazyPawnSettings crazyPawnSettings;// ссылка на сеттинги
    
    void Start()
    {
        int size = crazyPawnSettings.CheckerboardSize;//получаем размер доски от ссетингов
        int x = 0;//обявляем переменые для цикалов
        int z = 0;
        float cellSize = 1.5f;//размер одной клетки(префаб клетки не меняется)
        float boardSize = cellSize * size;//это общая ширина и длина доски (если она квадратная)
        float offset= boardSize / 2 - cellSize / 2 ;
        float minX = - boardSize/ 2;
        float maxX =  boardSize/ 2;
        float minZ = - boardSize/ 2;
        float maxZ =  boardSize/ 2;
        

        for (x= 0; x < size; x++)
        {
            for (z= 0; z < size; z++)
            {
                Vector3 position = new Vector3 (x * cellSize, 0, z * cellSize) -  new Vector3(offset, 0 , offset);//из за этой штуки идем и по х координатом и по z
                GameObject cell = Instantiate(cellPrefab, position, Quaternion.identity);//клонируем префаб клетки
                if ((x + z) % 2 == 1 )
                {
                    cell.GetComponentInChildren<Renderer>().material.color = crazyPawnSettings.BlackCellColor;
                    
                }
                else
                {
                    
                    cell.GetComponentInChildren<Renderer>().material.color = crazyPawnSettings.WhiteCellColor;
                }
                
            }
            
        }
    }

    
    void Update()
    {
        
    }
}
