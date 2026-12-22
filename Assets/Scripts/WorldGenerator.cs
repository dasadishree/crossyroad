using UnityEngine;

public class WorldGenerator : MonoBehaviour
{
    public GameObject grassTilePrefab;
    public GameObject roadTilePrefab;
    public GameObject roadMarkingPrefab;
    public int width = 5;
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
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
