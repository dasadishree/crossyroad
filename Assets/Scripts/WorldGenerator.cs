using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public GameObject grassTilePrefab;
    public GameObject roadTilePrefab;
    public GameObject roadMarkingPrefab;
    public GameObject carPrefab;
    public int width = 8;
    public int depth = 5;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        for(int x=0; x< width; x++)
        {
            for(int z=0; z<depth; z++)
            {
                GameObject tileToCreate;
                if(z==2 || z==3)
                {
                    tileToCreate = roadTilePrefab;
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
                if((z==2 || z == 3) && x%2 == 0)
                {
                    Instantiate(
                        roadMarkingPrefab,
                        new Vector3(x, 0.12f, z),
                        Quaternion.identity
                    );
                }
            }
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
