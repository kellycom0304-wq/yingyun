using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class KnifeProjectile : MonoBehaviour
{
    private float speed;
    private Vector2 startPos;
    private float maxFlyDist;
    private Vector2 dir;

    public void Setup(bool faceRight, float spd, float maxDist)
    {
        speed = spd;
        maxFlyDist = maxDist;
        startPos = transform.position;
        dir = faceRight ? Vector2.right : Vector2.left;

        Vector3 scale = transform.localScale;
        scale.x = faceRight ? Mathf.Abs(scale.x) : -Mathf.Abs(scale.x);
        transform.localScale = scale;
    }

    void Update()
    {
        transform.Translate(dir * speed * Time.deltaTime);

        float dist = Vector2.Distance(startPos, transform.position);
        if (dist >= maxFlyDist)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        Destroy(gameObject);
    }
}