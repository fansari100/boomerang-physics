using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CharacterController : MonoBehaviour
{
    public Vector2 CurrentMovement { get; set; }

    private Rigidbody2D myRigidbody2D;

    private BoxCollider2D bc;

    // Start is called before the first frame update
    void Start()
    {
        myRigidbody2D = GetComponent<Rigidbody2D>();
        bc = GetComponent<BoxCollider2D>();
    }

    private void FixedUpdate()
    {
        MoveCharacter();
    }

    private void MoveCharacter()
    {
        Vector2 currentMovePosition = myRigidbody2D.position + CurrentMovement * Time.fixedDeltaTime;
        myRigidbody2D.MovePosition(currentMovePosition);
    }
    
    public void SetMovement(Vector2 newPosition)
    {
        CurrentMovement = newPosition;
    }

    void OnTriggerEnter2D (Collider2D other)
    {
        Debug.Log("boomerang returned");
    }

}