using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Boomerang : MonoBehaviour
{
    public float thrust = 1000000.0f;
    public Rigidbody2D rb;
    public Rigidbody2D character;

    private float objectSpeed = 1f;
    private float maxSpeed = 10f;
    private float acceleration = .001f;

    private BoxCollider2D bc;
    private float isOut = 0;
    private float isClick = 0;

    // Start is called before the first frame update
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        character = GetComponent<Rigidbody2D>();

        bc = GetComponent<BoxCollider2D>();
    }

    void FixedUpdate()
    {
        if (isOut == 1)
        {
            Vector3 diff = GameObject.Find("Player").transform.position - transform.position;
            diff.Normalize();
    
            float rot_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, rot_z - 90);


            // transform.right = (character.transform.position - transform.position);
            rb.AddForce(transform.up * thrust * thrust * isClick);
        }

        if (Input.GetMouseButton(0))
        {
            isClick = 0;

            Vector3 target = Camera.main.ScreenToWorldPoint(Input.mousePosition);

            Vector3 diff = target - transform.position;
            diff.Normalize();
    
            float rot_z = Mathf.Atan2(diff.y, diff.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, rot_z - 90);

            rb.AddForce(transform.up * thrust * thrust * thrust * thrust);
        }
        else
        {
            isClick = 1;
        }
    }

    void OnTriggerEnter2D (Collider2D other)
    {
        rb.velocity = Vector3.zero;
        isOut = 0;
        Debug.Log("boomerang returned");
    }

    void OnTriggerExit2D (Collider2D other)
    {
        isOut = 1;
        Debug.Log("boomerang out");
    }
}
