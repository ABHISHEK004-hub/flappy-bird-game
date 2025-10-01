using UnityEngine;
using static UnityEngine.RuleTile.TilingRuleOutput;

public class pipespawnerscript : MonoBehaviour
{
    public GameObject pipe;
    public float spawnRate = 2;
    public float timer = 0;
    public float heightoffset = 10;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        spwanpipe();
    }

    // Update is called once per frame
    void Update()
    {
        if (timer < spawnRate)
        {
            timer = timer + Time.deltaTime;
        }
        else
        {
            spwanpipe();
            timer = 0;
        }

    }
    void spwanpipe()
    {
        float lowestpoint = transform.position.y - heightoffset;
        float highestpoint = transform.position.y + heightoffset;

        Instantiate(pipe,new Vector3 (transform.position.x, Random.Range(lowestpoint, highestpoint), 0), transform.rotation);
    }
       

}
