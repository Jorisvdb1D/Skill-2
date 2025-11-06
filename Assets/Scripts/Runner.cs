using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Runner : MonoBehaviour
{
    [SerializeField] float gravity = -2;
    [SerializeField]  float vbegin = 3;
    Animator animator;
    enum State { running, jumping};
    State mystate = State.running;
    Vector3 velocity = Vector3.zero;
    Vector3 acceleration = Vector3.zero;
    float t = 0;
    float tmax = 0.867f;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (mystate == State.running)
        {
            if (Input.GetKeyDown(KeyCode.Space))
            {
                mystate = State.jumping;
                velocity = new Vector3(0, vbegin, 0);
                gravity = -2 * vbegin / tmax;
                acceleration = new Vector3 (0, gravity, 0);
                animator.Play("Jump");
                t = 0;
            }
        }
        if (mystate == State.jumping)
        {
            t += Time.deltaTime;
            if (t > tmax)
            {
                mystate = State.running;
                velocity = Vector3.zero;
                acceleration = Vector3.zero;
            }

        }
        velocity += acceleration * Time.deltaTime;
        transform.position += velocity * Time.deltaTime;
    }
}
