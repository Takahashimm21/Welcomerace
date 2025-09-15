using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public enum GameState
{
    Start,
    Prepare,
    Playing,
    End
}

public class SceneManager : MonoBehaviour
{


    public Text ScoreText;
    public Text ScoreText2;
    public static int _currentScore = 0;

    //�J�E���g�_�E��
    public float countdown = 60.0f;
    public float time = 0.0f;

    //���Ԃ�\������Text�^�̕ϐ�
    public Text timeText;
    public Text timeText2;

    void Start()
    {
        _currentScore = 0;
        ScoreText.text = _currentScore.ToString();
        ScoreText2.text = _currentScore.ToString();
    }

    
    void Update()
    {
        time+= Time.deltaTime;
        if (time >= 4.0) 
        {
            countdown -= Time.deltaTime;
            //���Ԃ�\������
            if (countdown >= 0)
            {
                timeText.text = "制限時間：" + countdown.ToString("f1") + "秒";
                timeText2.text = "制限時間：" + countdown.ToString("f1") + "秒";
            }
            else
            {
                countdown = 0.0f;
                timeText.text = "制限時間：" + countdown.ToString("f1") + "秒";
                timeText2.text = "制限時間：" + countdown.ToString("f1") + "秒";
            }
        }
    }

    public void AddScore(int score)
    {
        GetComponent<AudioSource>().Play();

        _currentScore += score;
        ScoreText.text = _currentScore.ToString();
        ScoreText2.text = _currentScore.ToString();
    }

    public static int getscore()
    {
        return _currentScore;
    }

}
