using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Knifechase : MonoBehaviour
{
    [Header("拖入Player")]
    public Transform player;
    [Header("飞行速度")]
    public float speed = 7f;
    [Header("触发距离：人物靠近到该范围飞镖发射")]
    public float triggerRadius = 4f;
    [Header("最大飞行距离")]
    public float maxFlyDistance = 8f;

    private bool isFlying;
    private Vector2 flyDir;
    private Vector2 bornPos;

    void Start()
    {
        bornPos = transform.position;
        isFlying = false;
    }

    void Update()
    {
        if (player == null) return;

        //还没起飞：检测人物是否进入范围
        if (!isFlying)
        {
            float dist = Vector2.Distance(transform.position, player.position);
            if (dist <= triggerRadius)
            {
                //只在触发那一刻记录一次方向，之后不再改变
                flyDir = (player.position - transform.position).normalized;
                isFlying = true;

                //设置飞刀初始朝向
                transform.localScale = flyDir.x > 0 ? new Vector3(-1, 1, 1) : new Vector3(1, 1, 1);
            }
            return;
        }

        //起飞之后：固定方向直线飞，不会追踪人
        transform.Translate(flyDir * speed * Time.deltaTime);

        //超过最大飞行距离销毁
        float flyLength = Vector2.Distance(bornPos, transform.position);
        if (flyLength >= maxFlyDistance)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}
