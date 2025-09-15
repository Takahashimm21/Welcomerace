using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class MainToResult : MonoBehaviour
{
    private float time;
    private float setime;

    void Start()
    {
        time = 70.0f;
        setime = 0.0f;
    }

    void Update()
    {
        
        time -= Time.deltaTime;
        setime+= Time.deltaTime;

        if (setime >= 65.0f)
        {
            GetComponent<AudioSource>().Play();
            setime = 0.0f;
        }

        if (time <= 0.0f)
        {

            UnityEngine.SceneManagement.SceneManager.LoadScene("Resultscene");

        }

        
        if (Input.GetKeyDown(KeyCode.Escape)){
            Invoke("esc", 1f);

        }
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
