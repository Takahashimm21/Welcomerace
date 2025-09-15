using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BallDrop : MonoBehaviour
{
    [SerializeField] GameObject[] spawnPoint;
    [SerializeField] GameObject ball;

    private float spanTimer=0;
    const int MAXCNT = 500;

    void Start()
    {

    }

    void Update()
    {
        spanTimer++;
        spanTimer %= MAXCNT;

        if(spanTimer==0)
        {
            GameObject randomPoint = spawnPoint[Random.Range(0, spawnPoint.Length)];
            Instantiate(ball, randomPoint.transform.position, Quaternion.identity);
        }
    }
}