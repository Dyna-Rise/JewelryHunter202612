using UnityEngine;

public class PlayerController : MonoBehaviour
{
    Rigidbody2D rbody;          //Rigidbody2D型の変数
    float axisH = 0.0f;         //入力

    [Header("プレイヤーのスピード")]
    [SerializeField]
    float speed = 3.0f; //移動スピード

    void Start()
    {
        //Rigibody2Dをとってくる
        rbody = this.GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        //水平方向の入力をチェックする
        axisH = Input.GetAxisRaw("Horizontal");
    }

    void FixedUpdate()
    {
        //速度を更新する
        rbody.linearVelocity = new Vector2(axisH * speed, rbody.linearVelocity.y);
    }
}
