using UnityEngine;


public class CameraMove : MonoBehaviour
{
    //ねじこのTransform情報
    [SerializeField]
    //Cameraの画角の保存
    private Transform playerTransform;
    private Vector3 cameraSetposition;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //自身のカメラの位置情報を代入
     cameraSetposition = this.transform.localPosition;
    }

    // Update is called once per frame
    void Update()
    {
        //ねじこのz情報を自分の座標に加える
        // Vector3(X = ねじこのxと同じ,Y =　自分のカメラの高さ,Z =ねじこのZ座標　+ camerasetposition.z)
        this.transform.localPosition = new Vector3(playerTransform.localPosition.x, this.transform.localPosition.y, playerTransform.localPosition.z + cameraSetposition.z);
    }
}
