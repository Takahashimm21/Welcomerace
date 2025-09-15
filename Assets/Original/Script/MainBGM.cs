using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MainBGM : MonoBehaviour
{
    public float countdown = 60.0f;
    public float time = 0.0f;
    private int x = 0;


    void Start()
    {
        
    }


    void Update()
    {
        time += Time.deltaTime;

        if (time >= 4.0)
        {
            countdown -= Time.deltaTime;
            //ŽžŠÔ‚ð•\Ž¦‚·‚é
            if (x == 0)
            {
                GetComponent<AudioSource>().Play();
                x = 1;
            }
            if (countdown <= 0)
            {
                GetComponent<AudioSource>().Stop();
            }
        }
    }
}
