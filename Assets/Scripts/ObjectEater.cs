using UnityEngine;

public class NewMonoBehaviourScript : MonoBehaviour
{
    public ObjectScript objectScript;
    public Rigidbody2D RB;

    // Update is called once per frame
    void Update()
    {

    }
    private void OnCollisionEnter2D(Collision2D other)
    {
        if (other.gameObject.CompareTag("Hazard"))
        {
            ObjectScript objectScript = other.gameObject.GetComponent<ObjectScript>();
            objectScript.GetBumped();
        }
        if (other.gameObject.CompareTag("Coin"))
        {
            ObjectScript objectScript = other.gameObject.GetComponent<ObjectScript>();
            objectScript.GetBumped();
        }

    }
    }
