using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class TotalScore : MonoBehaviour
{
    public TextMeshProUGUI ScoreText;

    //コルーチン管理用。リザルトをキャンセルする事は無いと思われるが一応。
    Coroutine result;

    //経過時間。
    float resultElapsedTime;

    //現在の獲得金カウント。
    int battleRewardCount;

    //最終結果となる獲得金カウント。
    int targetBattleRewardCount;

    //カウントアップ演出の長さ。任意の値。
    float resultDuration = 2.0f;


    // Start is called before the first frame update
    void Start()
    {
        targetBattleRewardCount = SceneManager.getscore();

        result = StartCoroutine("Result");
    }

    IEnumerator Result()
    {
        resultElapsedTime = 0;
        battleRewardCount = 0;

        while (true)
        {
            resultElapsedTime += Time.deltaTime;

            //切り捨て版。(int)とやるキャストと同じ。
            battleRewardCount = Random.Range(0, 1000);
            //四捨五入版。Mathf.RoundToIntでやると偶数丸めになる。
            //            battleRewardCount = (int)System.Math.Round(Mathf.Lerp(0, targetBattleRewardCount, resultElapsedTime / resultDuration), 0, System.MidpointRounding.AwayFromZero);

            //コンマ区切りで、テキスト更新。SetTextではコンマ区切り出来ない為、String.Formatを使用。
            ScoreText.text = System.String.Format("{0:#,0}", battleRewardCount);

            //画面タップ(クリック)で最終結果までスキップ。
            if (resultDuration <= resultElapsedTime || Input.GetMouseButtonDown(0))
            {
                //コンマ区切りで、テキスト更新。スキップされた場合用。
                ScoreText.text = System.String.Format("{0:#,0}", targetBattleRewardCount);

                //カウントアップ終了。ここらへんでディレイを入れて、Canvasの切り替え等をする。

                yield break;
            }

            yield return null;
        }

    }
}
