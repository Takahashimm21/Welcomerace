using System.Collections.Generic;
using UnityEngine;

public class move : MonoBehaviour
{

    public float Value = 0.01f;
    public float trans;

    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        transform.position += new Vector3(Value, 0, 0);
        trans += Value;
        if (trans == 1000)
        {
            Destroy(gameObject);
        }
    }

}