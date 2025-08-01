using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour
{
    private Rigidbody rb;
    // The Rigidbody component is used to apply physics to the player 

    private float movementX;
    private float movementY;
    // These variables will store the player's movement input
    // The movementX and movementY variables will be used to store the player's input for movement
    public float speed = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private int score;
    // The score variable will keep track of the player's score
    public TextMeshProUGUI scoreText;
    // The ScoreText variable will be used to display the score in the UI
    // The countText variable will be used to display the score in the UI
    void Start()
    {
        // Get the Rigidbody component attached to the player GameObject
        rb = GetComponent<Rigidbody>();
        // Initialize the score to 0
        score = 0;
        SetCountText();
        // Set the initial score text to display "Score: 0"

    }
    private void FixedUpdate()
    {
        // FixedUpdate is called at a fixed interval and is used for physics calculations
        Vector3 movement = new Vector3(movementX, 0.0f, movementY);
        // Create a new Vector3 to represent the movement direction
        rb.AddForce(movement * speed);
    }
    void OnMove(InputValue movementValue)
    {
        // This method is called when the player moves
        Vector2 movementVector = movementValue.Get<Vector2>();
        // Get the movement input from the InputValue parameter
        movementX = movementVector.x;
        // Set the movementX variable to the x component of the movement vector
        movementY = movementVector.y;

    }
    void OnTriggerEnter(Collider other)
    {
        // Check if the object the player collided with has the "PickUp" tag.
        if (other.gameObject.CompareTag("PickUp"))
        {
            // Deactivate the collided object (making it disappear)
            other.gameObject.SetActive(false);
            // Increment the score by 1
            score += 1;
            // Print the current score to the console
            SetCountText();
            // Update the score text in the UI
            Debug.Log("Score: " + score);

        }

    }
    void SetCountText() 
   {
       scoreText.text =  "Score: " + score.ToString();
   }

}
