
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{

    [SerializeField][Range(0.1f, 10f)] float movementSpeed = 5f;

    [SerializeField][Range(0f, 20f)] float jumpForce = 10f;

    // Components
    Rigidbody2D rigidBody;

    Vector3 movement; // remember player's movement
    [SerializeField] bool isGrounded;

    [SerializeField] List<Collider2D> sensedColliders;

    private void Awake()
    {
        // Initialize the list 
        sensedColliders = new List<Collider2D>();

        // Fetch rigidbody from component list
        rigidBody = GetComponent<Rigidbody2D>();

    }



    private void Update()
    {
        // find current keybord
        Keyboard keyboard = Keyboard.current;

        // Read inputs
        if (keyboard.rightArrowKey.isPressed)
        {
            // Update current position 
            // transform.position = transform.position + new Vector3(1f, 0f, 0f) * Time.deltaTime;

            movement = new Vector3(1, 0f, 0f);
        }

        if (keyboard.leftArrowKey.isPressed)
        {
            movement = new Vector3(-1, 0f, 0f);
        }

        // This doesn't work because it has to fight gravity ----
        // if(keyboard.upArrowKey.isPressed)
        //{
        //    transform.position += new Vector3(0f, 5f, 0f) * Time.deltaTime;
        //}

        if (keyboard.spaceKey.wasPressedThisFrame && isGrounded == true)
        {
            rigidBody.AddForce(new Vector2(0f, jumpForce), ForceMode2D.Impulse);
        }
    }
        private void FixedUpdate()
    {
        // apply the movement
        transform.position += movement * movementSpeed * Time.fixedDeltaTime;

        // Reset movement
        movement = Vector3.zero;
    }


    // sense collisions at the bottom of the character
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            // Is the piece of ground on the list already?
            // If not, add it to the list of colliders
            if (!sensedColliders.Contains(collision))
            {
                sensedColliders.Add(collision);
                
            }
            isGrounded = true;
            
        }

    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.CompareTag("Ground"))
        {
            if(sensedColliders.Contains(collision))
            {
                sensedColliders.Remove(collision);
            }

            // Is the list empty
            if(sensedColliders.Count == 0)
            {
                 isGrounded = false;
            }
           
        }
        
       
    }
}

