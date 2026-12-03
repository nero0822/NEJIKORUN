using UnityEngine;

public class Nejikodeta : MonoBehaviour
{
    private int nejikoLife = 3;
    public void ejikoDamage()
    {
        nejikoLife--;
        Debug.Log("1ダメージ!残りのライフ;{nejikoLife}");
    }
    private float hitstopSec = 1f;
    public float GetHitStopSec()
    {
        return hitstopSec;
    }

    //--------やりこみ要素(加点point)
    //Nejikomoveの処理にNejikoDataの値を渡して処理させる
    public float moveSpeed = 1f;
    public float jumpPower = 3f;
    public float jumpDuration = 2f;
}
