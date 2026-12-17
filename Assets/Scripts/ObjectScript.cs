using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ObjectScript : MonoBehaviour
{
    //You can change its contents if you want something different to happen on collection
    //For example, what if the coin teleported to a new location instead of being destroyed?
    public void GetBumped()
    {
        //This destroys the object
        Destroy(gameObject);
    }
    public Rigidbody2D RB;


    public float Speed;

    void Start()
    {
        Speed = Random.Range(1f, 2.5f);
    }
    void Update()
    {
        Vector2 vel = new Vector2(0, 0);
        vel.x = -Speed;
        RB.linearVelocity = vel;
    }
}
