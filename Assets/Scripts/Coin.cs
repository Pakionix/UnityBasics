using UnityEngine;

public class Coin : MonoBehaviour
{

    [SerializeField] float spinningSpeed = 25f;
    AudioSource coinSound;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

        coinSound = GetComponent<AudioSource>();
    }

    // Update is called once per frame
    void Update()
    {
        // Spin the coin
        transform.Rotate(new Vector3(0f, spinningSpeed * Time.deltaTime, 0f));
    }

    // detect collision
    // destroy coin
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Try to get acces to the inventrory on the player
           Inventory playerInventory = collision.gameObject.GetComponent<Inventory>();

            // Add a coind to the inventory
            playerInventory.AddCoin();

            coinSound.Play();
            Destroy(this.gameObject, 0.25f);
        }

        

       
    }
}
