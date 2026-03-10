using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using CrazyPawn;


public class PawnSpawnRandom : MonoBehaviour
{
    public CrazyPawnSettings crazyPawnSettings;// ссылка на сеттинги
    public GameObject pawn;
   
    void Start()
    {
        
        SpawnObj();
    }

    
    private void SpawnObj()
    {
        float radiusSpawn = crazyPawnSettings.InitialZoneRadius;
        int count = crazyPawnSettings.InitialPawnCount;



        for (int i = 0; i < count; i++)
        {
            float angle = Random.Range(0f, 2 * Mathf.PI);
            float r = Random.value * radiusSpawn;
            float x = r * Mathf.Cos(angle);
            float z = r * Mathf.Sin(angle);
            
            Vector3 position = new Vector3 (x, 0, z);
             GameObject pawnInst = Instantiate(pawn, position, Quaternion.identity);//клонируем префаб 
        }
    }

}
