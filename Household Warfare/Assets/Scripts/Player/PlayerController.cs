using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [SerializeField] Rigidbody rigidbody;

    [Header("Movement")]
    [SerializeField] int speed = 100;
    private Vector3 direction = Vector3.zero;
    private bool moving = false;

    [Header("Looking")]
    [SerializeField] GameObject camera;
    [SerializeField] int lookSpeed = 200;
    private Vector2 lookDirection = Vector2.zero;
    private bool looking = false;

    [Header("Jumping")]
    [SerializeField] int jumpForce = 10;
    [SerializeField] float rayLength = 0.5f;
    private bool jumping = false;

    [Header("Bouncing from walls")]
    [SerializeField] int bounceSpeed = 10;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if(moving)
            move();
        else
            rigidbody.linearVelocity = new Vector3(0.0f,rigidbody.linearVelocity.y,0.0f);

        if (looking)
            look();

        if (jumping && Physics.Raycast(transform.position, Vector3.down, rayLength))
            rigidbody.AddForce(0, jumpForce, 0, ForceMode.Force);

    }

    private void move()
    {
        Vector3 vel = transform.right * direction.x + transform.forward * direction.z;
        rigidbody.linearVelocity = new Vector3(vel.x * speed, rigidbody.linearVelocity.y, vel.z * speed);
    }
    private void look()
    {
        Vector2 pos = lookDirection * Time.deltaTime * lookSpeed;
        gameObject.transform.Rotate(Vector3.up, pos.x);
        camera.transform.Rotate(Vector3.right, -pos.y);
    }


    public void OnMove(InputValue input)
    {
        Vector2 dir = input.Get<Vector2>();
        direction = new Vector3(dir.x, 0.0f, dir.y);
        moving = direction.magnitude > 0.0f;
    }

    public void OnLook(InputValue input)
    {
        lookDirection = input.Get<Vector2>().normalized;
        looking = lookDirection.magnitude > 0.0f;
    }

    public void OnJump()
    {
        jumping = !jumping;
    }

    public void OnDrawGizmos()
    {
        Debug.DrawRay(transform.position, Vector3.down * rayLength, Color.blue, -1, true);
    }
}
