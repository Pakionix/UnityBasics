using System.Runtime.CompilerServices;
using UnityEditor.PackageManager.Requests;
using UnityEngine;

public class Sensor : MonoBehaviour
{


    AudioSource blipSound;
    SpriteRenderer sprite;

    Color originalColor;

    private void Start()
    {
        blipSound = GetComponent<AudioSource>();

        sprite = GetComponent<SpriteRenderer>();

        // store original color
        originalColor = sprite.color;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // who entered?
        Debug.Log($"Sensor: {collision.gameObject.name} just entered the zone!");

        // play sound
        blipSound.Play();

        // color change
        sprite.color = Color.blueViolet;

        


    }

    private void OnTriggerExit2D(Collider2D collison)
    {
        // change color back to original color
        sprite.color = originalColor;
    }


}
