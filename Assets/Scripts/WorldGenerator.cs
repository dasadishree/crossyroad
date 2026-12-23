using UnityEngine;
using System.Collections.Generic;
using System;

public class WorldGenerator : MonoBehaviour
{
    public GameObject grassTilePrefab;
    public GameObject roadTilePrefab;
    public GameObject carPrefab;
    public int width = 8;
    public int depth = 15;
    public Transform player;
    private int lastGeneratedZ = 14;
    private HashSet<Vector2Int> generatedTiles = new HashSet<Vector2Int>();
    private Dictionary<int, bool> roadRows = new Dictionary<int, bool>();
    private int lastGeneratedPlayerX;
    private HashSet<Vector2Int> generatedCars = new HashSet<Vector2Int>();

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        lastGeneratedPlayerX = Mathf.FloorToInt(player.position.x);
        for(int z=-10; z<depth; z++)
        {
            GenerateRow(z);
        }

        for(int i=0; i<3; i++){
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(-3 - (i*3), 0.5f, 2),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().player=player;
            car.GetComponent<CarMovement>().movingRight = true;
        }

        for(int i=0; i<3; i++)
        {
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(9+(i*3), 0.5f, 3),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().player=player;
            car.GetComponent<CarMovement>().movingRight=false;
        }

         for(int i=0; i<3; i++)
        {
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(-3+(i*3), 0.5f, 8),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().player=player;
            car.GetComponent<CarMovement>().movingRight=true;
        }

    }

    // Update is called once per frame
    void Update()
    {
        // infinite
        int playerZ = Mathf.FloorToInt(player.position.z);
        int playerX = Mathf.FloorToInt(player.position.x);
        if(playerX != lastGeneratedPlayerX)
        {
            for(int z=-10; z<=lastGeneratedZ; z++)
            {
                GenerateRow(z);
            }
            lastGeneratedPlayerX = playerX;
        }

        if(playerZ > lastGeneratedZ - 10)
        {
            GenerateRow(lastGeneratedZ + 1);
            lastGeneratedZ++;
        }
    }

    void GenerateRow(int z)
    {
        bool isRoad;

        if(!roadRows.TryGetValue(z, out isRoad))
        {
            isRoad = z ==2 || z==3 || z==8 || (z>14 && UnityEngine.Random.Range(0,4) == 0);
            roadRows[z]=isRoad;
        }

        int playerX = Mathf.FloorToInt(player.position.x);
        for(int x = playerX - 15; x<=playerX+15; x++)
        {
            Vector2Int position = new Vector2Int(x,z);
            if (generatedTiles.Contains(position))
            {
                continue;
            }
            GameObject tile = isRoad ? roadTilePrefab : grassTilePrefab;
            Instantiate(tile, new Vector3(x,0,z), Quaternion.identity);
            generatedTiles.Add(position);

            if(isRoad && x % 8 == 0)
            {
                Vector2Int carPosition = new Vector2Int(x, z);
                if (!generatedCars.Contains(carPosition))
                {
                    GameObject car = Instantiate(
                        carPrefab,
                        new Vector3(x, 0.5f, z),
                        Quaternion.identity
                    );
                    car.GetComponent<CarMovement>().player = player;
                    car.GetComponent<CarMovement>().movingRight = z % 2==0;
                    generatedCars.Add(carPosition);
                }
            }
        }
    }
}
