using System.Collections.Generic;
using UnityEngine;

public class Wall : MonoBehaviour
{

    public float Value = 0.01f;
    public Color Color = Color.white;
    private float time;

    // Start is called before the first frame update
    void Start()
    {
        time = 0.0f;

    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        transform.position += new Vector3(0, 0, Time.deltaTime*Value);
    }

    public string Name1 = "";
    public string Name2 = "";
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.name == Name1)
        {
            Object.Destroy(this.gameObject);

        }

        if (collision.gameObject.name == Name2)
        {
            Object.Destroy(this.gameObject);
        }
    }

}