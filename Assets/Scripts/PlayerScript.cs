using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerScript : MonoBehaviour

{
    public ObjectScript objectScript;
    //These are the player's Variables, the raw info that defines them
    public Rigidbody2D RB;
    //TextMeshPro is a component that draws text on the screen.
    //We use this one to show our score.
    public TextMeshPro ScoreText;

    //Health Text
    public TextMeshPro HealthText;

    
    //This is how many points we currently have
    public int Score = 0;

    //HP

    public int Health = 3;

    public List<Vector2> PlayerPosition;
    public int PlayerLocation = 1;


    //Start automatically gets triggered once when the objects turns on/the game starts
    void Start()
    {
        //Movement positions
        PlayerPosition.Add(new Vector2(-11, 3));
        PlayerPosition.Add(new Vector2(-11, 0));
        PlayerPosition.Add(new Vector2(-11, -3));

        transform.position = PlayerPosition[1];

        //During setup we call UpdateScore to make sure our score text looks correct
        UpdateScore();
        //Health reset
        UpdateHealth();
    }

    //Update is a lot like Start, but it automatically gets triggered once per frame
    //Most of an object's code will be called from Update--it controls things that happen in real time
    void Update()
    {
        //The code below controls the character's movement

        //If I hold the up arrow, the player should move up. . .
        if (Keyboard.current.upArrowKey.wasPressedThisFrame)
        {
            PlayerLocation = (PlayerLocation - 1 + PlayerPosition.Count) % PlayerPosition.Count;
            transform.position = PlayerPosition[PlayerLocation];
        }
        //If I hold the down arrow, the player should move down. . .
        if (Keyboard.current.downArrowKey.wasPressedThisFrame)
        {
            PlayerLocation = (PlayerLocation + 1) % PlayerPosition.Count;
            transform.position = PlayerPosition[PlayerLocation];
        }

    }

    //This gets called whenever you bump into another object, like a wall or coin.
    private void OnCollisionEnter2D(Collision2D other)
    {
        //This checks to see if the thing you bumped into had the Hazard tag
        //If it does...
        if (other.gameObject.CompareTag("Hazard"))
        {
            //Check if Health is 0
            if (Health != 0)
            {
                ObjectScript objectScript = other.gameObject.GetComponent<ObjectScript>();
                objectScript.GetBumped();
                Health--;
                UpdateHealth();
            }
            //If 0. Die.
            if (Health == 0)
            {//Run your 'you lose' function!
                Die();
            }

        }

        //This checks to see if the thing you bumped into is a Coin 
        if (other.gameObject.CompareTag("Coin"))
        //If it does, run the code block below runs
        {
            ObjectScript objectScript = other.gameObject.GetComponent<ObjectScript>();
            objectScript.GetBumped();
            //Make your score variable go up by one. . .
            Score++;
            //And then update the game's score text
            UpdateScore();
        }

    }

    //This function updates the game's score text to show how many points you have
    //Even if your 'score' variable goes up, if you don't update the text the player doesn't know
    public void UpdateScore()
    {
        ScoreText.text = "Score: " + Score;
    }
    //Health Text
    public void UpdateHealth()
    {
        HealthText.text = "Health: " + Health;
    }

    //If this function is called, the player character dies. The game goes to a 'Game Over' screen.
    public void Die()
    {
        SceneManager.LoadScene("Game Over");
    }
}
