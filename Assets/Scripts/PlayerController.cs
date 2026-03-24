using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public class PlayerController : MonoBehaviour{
    
private Rigidbody rb; 

private int count;

private float movementX;
private float movementY;

public float speed = 0;

public TextMeshProUGUI countText;


public GameObject winTextObject;

public AudioClip sonidoMoneda;
private AudioSource audioSource;
public AudioClip sonidoGameOver;
public AudioClip sonidoTerreno;


void Start(){

    rb = GetComponent<Rigidbody>();
    audioSource = GetComponent<AudioSource>();

    count = 0;
    SetCountText();
    winTextObject.SetActive(false);
}

void OnMove(InputValue movementValue){

    Vector2 movementVector = movementValue.Get<Vector2>();

    movementX = movementVector.x; 
}

private void FixedUpdate(){

    Vector3 movement = new Vector3 (movementX, 0.0f, movementY);

    rb.AddForce(movement * speed); 
}
 
void OnTriggerEnter(Collider other){

    if (other.gameObject.CompareTag("PickUp")){

        other.gameObject.SetActive(false);

        audioSource.PlayOneShot(sonidoMoneda);

        count = count + 1;

        SetCountText();
    }
    
}

void SetCountText(){

    countText.text = "Count: " + count.ToString();

    if (count >= 14){

        winTextObject.SetActive(true);
    }
}
private void OnCollisionEnter(Collision collision)
{
   if (collision.gameObject.CompareTag("Ground"))
   {

        AudioSource.PlayClipAtPoint(sonidoGameOver, transform.position);

        winTextObject.gameObject.SetActive(true);
        winTextObject.GetComponent<TextMeshProUGUI>().text = "You Lose!";

        Time.timeScale = 0f;
   }

    if (collision.gameObject.CompareTag("Terreno")){

        audioSource.PlayOneShot(sonidoTerreno);
    }
}
}