using UnityEngine;
using System.Collections;
using System.Collections.Generic;
public class EnemyMovement : MonoBehaviour
{
    private Rigidbody2D myRigidbody;
    private Vector2 speed;
    private SpriteRenderer sr;
 

    void Start()
    {
        sr = GetComponent<SpriteRenderer>();
        myRigidbody = GetComponent<Rigidbody2D>();
        speed = new Vector2(5, 0);
        StartCoroutine(Walk());
    }

    IEnumerator Walk()
    {
        while (true)
        {
            // เดินไปทางขวา
            myRigidbody.velocity = speed;
            sr.flipX = false;
            yield return new WaitForSeconds(1);

            // เดินกลับทางซ้าย
            myRigidbody.velocity = -speed;
            sr.flipX = true;
            yield return new WaitForSeconds(1);
        }
    }
}
