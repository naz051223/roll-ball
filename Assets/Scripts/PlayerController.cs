using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public class PlayerController : MonoBehaviour
{
    public float speed = 0;
    public Rigidbody rb;
    float xInput;
    float yInput;

    int score = 0;  // Player Current Score
    public int winScore;  // Level Max Score
    public GameObject winText;  // Reference to Win Text
    int count = 0;  // Number of coins collected in the level
    public GameObject GM;  // Reference from Game Manager gane object
    GameManager gm;  // Object from GameManager Script
    public GameObject loseText;  // Reference to Lose Text

    private void Start()
    {
        gm = GM.GetComponent<GameManager>();
        score = gm.Score;
    }

    private void FixedUpdate()
    {
        xInput = Input.GetAxis("Horizontal");
        yInput = Input.GetAxis("Vertical");

        rb.AddForce(xInput*speed,0.0f,yInput*speed);

        if(transform.position.y < -5f)
        {
            Lose();
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "coin")
        {
            score++;
            gm.Score = score;
            count++;
            other.gameObject.SetActive(false);
            // Destroy(other.gameObject);
            gm.saveHighScore();
        }
        if (count >= winScore)  // Level completed
        {
            winText.SetActive(true);
            gameObject.SetActive(false);
            GameObject.FindGameObjectWithTag("enemy").SetActive(false);
            gm.LevelWon();
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.tag == "enemy")
        {
            score--;

            if (score < 0)
            {
                Lose();
            }
            else
            {
                gm.Score = score;
            }
        }
    }

    private void Lose()
    {
        GameObject.FindGameObjectWithTag("enemy").SetActive(false);
        gameObject.SetActive(false);
        loseText.SetActive(true);
        gm.GameOver();
    }
}

