using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class WallGenerator : MonoBehaviour
{
    public List<GameObject> Wall;

    public List<GameObject> UseWall;
    private float time;
    private GameObject randomObj;
    private int number;

    // Start is called before the first frame update
    void Start()
    {
        time = 4.0f;
    }

    // Update is called once per frame
    void Update()
    {
        time -= Time.deltaTime;
        if (time <= 0.0f)
        {
            time = 10.0f;
            number = Random.Range(0, Wall.Count); // �v���t�@�u�z�񂩂烉���_���ɃC���f�b�N�X��I��
            UseWall.Add(Wall[number]);
            Instantiate(Wall[number], transform.position, transform.rotation); // �I�΂ꂽ�v���t�@�u�𐶐�
            Wall.RemoveAt(number);
            

        }
    }
}
