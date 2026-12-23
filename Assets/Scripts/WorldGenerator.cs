using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public GameObject grassTilePrefab;
    public GameObject roadTilePrefab;
    public GameObject roadMarkingPrefab;
    public GameObject carPrefab;
    public int width = 8;
    public int depth = 15;
    public Transform player;
    private int lastGeneratedZ = 14;
    private int lastRoadZ = 3;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int z=-10; z<0; z++)
        {
            for(int x=-10; x<width+10;x++){
                Instantiate(
                    grassTilePrefab,
                    new Vector3(x,0,z),
                    Quaternion.identity
                );
            }
        }

        for(int z=0; z<depth; z++)
        {
            GenerateRow(z);
        }

        for(int i=0; i<3; i++){
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(-3 - (i*3), 0.5f, 2),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().movingRight = true;
        }

        for(int i=0; i<3; i++)
        {
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(9+(i*3), 0.5f, 3),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().movingRight=false;
        }

         for(int i=0; i<3; i++)
        {
            GameObject car = Instantiate(
                carPrefab,
                new Vector3(-3+(i*3), 0.5f, 8),
                Quaternion.identity
            );

            car.GetComponent<CarMovement>().movingRight=true;
        }

    }

    // Update is called once per frame
    void Update()
    {
        // infinite
        int playerZ = Mathf.FloorToInt(player.position.z);
        if(playerZ > lastGeneratedZ - 10)
        {
            GenerateRow(lastGeneratedZ + 1);
            lastGeneratedZ++;
        }
    }

    void GenerateRow(int z)
    {
        bool isRoad = z ==2 || z==3 || z==8 || (z>14 &&UnityEngine.Random.Range(0,4)==0);
        GenerateSideTiles(z, isRoad);

        int playerX = Mathf.FloorToInt(player.position.x);
        for(int x = playerX - 15; x<=playerX+15; x++)
        {
            GameObject tileToCreate;
            if (isRoad)
            {
                tileToCreate=roadTilePrefab;
            }
            else
            {
                tileToCreate = grassTilePrefab;
            }
            Instantiate(
                tileToCreate,
                new Vector3(x,0,z),
                Quaternion.identity
            );
        }
    }

    void GenerateSideTiles(int z, bool isRoad)
    {
        for(int x=-10; x<0; x++)
        {
            Instantiate(
                isRoad ? roadTilePrefab : grassTilePrefab,
                new Vector3(x,0,z),
                Quaternion.identity
            );
        }
        
        for(int x = width; x< width+10; x++)
        {
            Instantiate(
                isRoad ? roadTilePrefab : grassTilePrefab,
                new Vector3(x, 0, z),
                Quaternion.identity
            );
        }
    }
}
