using UnityEngine;

public class PipeSpawner : MonoBehaviour
{
    public GameObject pipe;
    public float SpawRate = 2;
    private float timer = 0;
    public float heigthOffset = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        SpawPipe();
    }

    // Update is called once per frame
    void Update()
    {
        if(timer < SpawRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            SpawPipe();
            timer = 0;
        }

    }
    void SpawPipe()
    {
        float lowestPoint = transform.position.y - heigthOffset;
        float highestPoint = transform.position.y + heigthOffset;
        Instantiate(pipe, new Vector3(transform.position.x, Random.Range(lowestPoint,highestPoint),0), transform.rotation);
    }
}
