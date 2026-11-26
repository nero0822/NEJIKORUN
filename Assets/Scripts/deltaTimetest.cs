using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    private float totalTime = 0f;
    //経過時間
    private int frameCount = 0;
    //経過フレーム(Update関数が呼ばれた回数)
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    public float jumppower = 1f;
    //1f間に進む力
    // Update is called once per frame
    void Update()
    {
        if (totalTime > 1f) return;
        //Time.deltaTime の値を totaltimeに加算
        // Time.deltatime = 1fの経過時間
        totalTime += Time.deltaTime;
        frameCount++;
        //自分の位置情報のYの値を経過時間と同じ分、上にあげる
        //totalTime*上げた高さ
        // 1f = totaltime分進む(0.01)
        //1f = totaltime*10 分進む(0.1)
        this.transform.localPosition = this.transform.localPosition + new Vector3(0,3f - totalTime * jumppower, 0);
        Debug.Log($"経過時間{totalTime}/経過フレーム数{frameCount}");
    }
}