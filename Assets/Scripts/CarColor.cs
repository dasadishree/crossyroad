using UnityEngine;

public class CarColor : MonoBehaviour
{
    public Color[] colors;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>();
        foreach(Renderer carRenderer in renderers){
            Material[] materials = carRenderer.materials;

            for(int i=0; i<materials.Length; i++)
            {
                if (materials[i].name.Contains("CarPaint"))
                {
                    materials[i].color = colors[Random.Range(0, colors.Length)];
                }
            }
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
