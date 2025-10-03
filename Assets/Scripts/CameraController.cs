using UnityEngine;

public class CameraController : MonoBehaviour
{

    Vector3 diff;
    GameObject player;


    public float followSpeed = 8;

    public Vector3 defaultPos = new Vector3 (0, 6, -6);
    public Vector3 defaultRotate = new Vector3(12, 0, 0);


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        transform.position = defaultPos;
        transform.rotation = Quaternion.Euler(defaultRotate);

        player = GameObject.FindGameObjectWithTag("Player");

        diff = player.transform.position - transform.position;
        
    }

    void LateUpdate()　//Updateより後に働くもの
    {
        //プレイヤーが見つからない場合は何もしない
        if (player == null) return;
        //線形補間を使って、カメラを目的の場所に動かす
        //Lerpメソッド(今の位置、ゴールとすべき位置、割合）
        transform.position = Vector3.Lerp(transform.position, player.transform.position - diff, followSpeed * Time.deltaTime);
    }
}
