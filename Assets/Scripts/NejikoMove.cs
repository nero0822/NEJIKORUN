using UnityEngine;

public class NejikoMove : MonoBehaviour
{
    // 目的：ねじ子の移動を制御するスクリプト
    // ねじ子の移動
    // -> 1mをmoveSpeed秒で移動する
    [SerializeField]
    private float moveSpeed = 1.0f;

    // プレイヤーのキー入力を取得
    [SerializeField]
    private PlayerInput playerInput;

    // 右の移動が処理されているか判断する変数
    private bool isRightMove = false;
    // bool : 0か1 trueかfalseか 2種類の状態のどちらを持つ変数
    private bool isLeftMove = false;

    // ジャンプの力
    [SerializeField]
    private float jumpPower = 5.0f;
    // ジャンプ開始からの経過時間
    private float elapsedTime = 0.0f;
    // ジャンプの持続時間
    [SerializeField]
    private float jumpDuration = 1.0f;
    // ジャンプ中かどうかの判定
    private bool isJumping = false;

    // ねじ子の移動は毎フレーム必ず行われる

    // データ型 = void(戻り値が無い時のメソッドのデータ型)
    void Update()
    {
        // 1mをmoveSpeed秒で移動するための移動量を計算
        float movePower = Time.deltaTime * moveSpeed;
        /*
        // 1秒間に60fps -> 10fps
        // 1fps -> 1m
        // 1秒間に60fps -> 1m*60fps = 60m
        // 1秒間に10fps -> 1m*10fps = 10m
        // Time.deltaTimeは前フレームからの経過時間を返す
        // 1秒間に60fps -> 1/60 
        // 1秒間に10fps -> 1/10
        // moveSpeed = 10;
        // 1秒間に60fps -> 1/60秒 / 10 = 1/600
        // 1秒間に10fps -> 0.1 / 10 = 1/100
        // Time.deltaTimeを使うとスペックに関係なく移動量を一定に出来る
        // Vector3 ( X, Y, Z)*/

        // Translate->Vector3で指定の方向に移動させる
        transform.Translate(0, 0, movePower);

        // アニメーションの遷移
        if (movePower > 0)
        {
            // コード上から走るアニメーションに遷移させる条件を満たす
            GetComponent<Animator>().SetBool("run", true);
        }
        else
        {
            GetComponent<Animator>().SetBool("run", false);
        }
        // WASD -> vector2(X,Y)
        // W -> vector2(0,1)
        // A -> vector2(-1,0)
        // S -> vector2(0,-1)
        // D -> vector2(1,0)

        // if(条件A && 条件B) ->条件Aと条件B 両方の条件を満たした場合のみそれ以降の処理を行う
        // isRightMoveがfalseの時だけ移動処理を呼びたい
        // playerInput.MoveKeyVector2.x(移動用の入力の右の値(D)) >= 0.3f
        // isRightMove == false 変数isRightMoveの中身がfalseだったら
        if (playerInput.MoveKeyVector2.x >= 0.3f && isRightMove == false)
        {
            isRightMove = true;
            Debug.Log("右に移動");
            this.transform.position = this.transform.position + new Vector3(1, 0, 0);
        }
        else if (playerInput.MoveKeyVector2.x < 0.3f)
        {
            isRightMove = false;
        }

        // isLeftMoveを作成して左キー入力を1fだけにする
        // if(条件A) 条件Aを満たしていた場合、処理を行う
        // if(条件A && 条件B)条件Aと条件Bを両方満たしていた場合、処理を行う
        if (playerInput.MoveKeyVector2.x <= -0.3f && isLeftMove == false)
        {
            isLeftMove = true;
            Debug.Log("左に移動");
            this.transform.position += new Vector3(-1, 0, 0);
        }
        else if (playerInput.MoveKeyVector2.x > -0.3f)
        {
            isLeftMove = false;
        }

        if (playerInput.IsJumpActionTriggered)
        {
            Debug.Log("ジャンプしたよ");
            // 経過時間を測定
            isJumping = true;
        }
        //ジャンプ中であればジャンプの挙動を処理する
        if (isJumping == true)
        {
            // ジャンプ中の時間測定
            elapsedTime += Time.deltaTime;

            // 経過時間 / ジャンプ時間 を0~1の値に丸めている 1f毎の移動量
            float f = Mathf.Clamp01(elapsedTime / jumpDuration);
            
            // jumpPower * 1f毎の移動量 * 1-1f毎の移動量
            float offsetY = jumpPower * f * (1f - f);
            
            //移動処理をNejikoのObjectに返す
            Vector3 position = transform.localPosition;
            position.y = offsetY;

            // offsetY（ジャンプの軌道をねじこに渡す）
            this.transform.localPosition = position;
        }
        //ねじこが地面についたかどうかの判定
        //1.ねじこのたかさが0(ゲーム開始時と同じ高さ)での判定<-
        if(this.transform.localPosition.y == 0) 
        {
            isJumping = false;
            elapsedTime = 0f;
        }
        //2.ねじこの真下にあるオブジェクトから自分の距離がどれくらい離れているか？(理想 raycast)
    }
}