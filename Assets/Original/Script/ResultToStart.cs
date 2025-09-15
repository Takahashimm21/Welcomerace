using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ResultToStart : MonoBehaviour
{
    private float time;
    private GameObject randomObj;
    private int number;

    // Start is called before the first frame update
    void Start()
    {
        time = 4.0f;
    }

    void Update()
    {
        time -= Time.deltaTime;

        if ((Input.GetKeyDown(KeyCode.Space))&&(time<=0))

        {         
            Invoke("esc", 1f);
        }

        if (Input.GetKeyDown(KeyCode.Escape)){
            Invoke("esc", 1f);
        }

    }

    void scene()
    {

        UnityEngine.SceneManagement.SceneManager.LoadScene("StartScene");  //sceneName�����[�h����

    }

    void esc()
    {
        #if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
        #else
        Application.Quit();//ゲームプレイ終了
        #endif

    }


}