using UnityEngine;

public class CharacterJump : MonoBehaviour
{
    private Animator animator;
    float VelocityX = 0.0f;
    float VelocityZ = 0.0f;
    public float acceleration = 2f;
    public float decleration = 2f;
    public float walkvelocity = 0.5f;
    public float runvelocity = 2f;


    void Start()
    {
        animator = GetComponent<Animator>();
    }

    void Update()
    {
        bool forwardkey = Input.GetKey(KeyCode.W);
        bool backkey = Input.GetKey(KeyCode.S);
        bool Rightkey = Input.GetKey(KeyCode.D);
        bool leftkey = Input.GetKey(KeyCode.A);
        bool runkey = Input.GetKey(KeyCode.LeftShift);

        float currentmaxvelocity = runkey ? runvelocity : walkvelocity;

        if (forwardkey && VelocityZ < currentmaxvelocity && !runkey)
        {
            VelocityZ += Time.deltaTime * acceleration;
        }
        // if (backkey && VelocityZ < -0.5f && !runkey)
        // {
        //     VelocityZ += Time.deltaTime * acceleration;
        // }
        if (leftkey && VelocityX > -currentmaxvelocity && !runkey)
        {
            VelocityX -= Time.deltaTime * acceleration;

        }
        if (Rightkey && VelocityX < currentmaxvelocity && !runkey)
        {
            VelocityX += Time.deltaTime * acceleration;

        }
        if (!forwardkey && VelocityZ > 0.0f)
        {
            VelocityZ -= Time.deltaTime * decleration;

        }
        if (!forwardkey && VelocityZ < 0.0f)
        {
            VelocityZ = 0.0f;
        }
        // if (!backkey && VelocityX < 0.0f)
        // {
        //     VelocityZ += decleration * Time.deltaTime;
        // }
        if (!Rightkey && VelocityX > 0.0f)
        {
            VelocityX -= Time.deltaTime * decleration;
        }
        if (!leftkey && VelocityX < 0.0f)
        {
            VelocityX += Time.deltaTime * decleration;

        }
        if (!leftkey && !Rightkey && VelocityX != 0.0f && (VelocityX > -0.5f && VelocityX < 0.5f))
        {
            VelocityX = 0.0f;
        }

        if (forwardkey && runkey && VelocityZ > currentmaxvelocity)
        {
            VelocityZ  = currentmaxvelocity;
            
        }
        else if (forwardkey && VelocityZ > currentmaxvelocity)
        {
            VelocityZ -= Time.deltaTime * decleration;
            if (VelocityZ > currentmaxvelocity && VelocityZ < (currentmaxvelocity + 0.05f))
            {
                VelocityZ = currentmaxvelocity;
            }
        }
        else if(forwardkey && VelocityZ < currentmaxvelocity && VelocityZ > (currentmaxvelocity -0.05f))
        {
            VelocityZ = currentmaxvelocity;
        }







        animator.SetFloat("VelocityX", VelocityX);
        animator.SetFloat("VelocityZ", VelocityZ);

    }
}
