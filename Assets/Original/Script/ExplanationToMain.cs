using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class ExplanationToMain : MonoBehaviour
{

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.Space))

        {
            GetComponent<AudioSource>().Play();

            Invoke("scene", 1);  //�P�b���scene���Ăяo��

        }

        if (Input.GetKeyDown(KeyCode.Escape)){
            #if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;//ゲームプレイ終了
            #else
            Application.Quit();//ゲームプレイ終了
            #endif
        }

    }

    void scene()
    {

        UnityEngine.SceneManagement.SceneManager.LoadScene("Banana Man");  //sceneName�����[�h����

    }


}