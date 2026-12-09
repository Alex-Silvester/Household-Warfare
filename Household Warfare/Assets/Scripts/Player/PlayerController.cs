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
    [SerializeField] int lookSpeed;
    private Vector2 lookDirection = Vector2.zero;
    private bool looking = false;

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
            rigidbody.linearVelocity = Vector3.zero;

        if(looking)
            look();
    }

    private void move()
    {
        Vector3 vel = transform.right * direction.x + transform.forward * direction.z;
        rigidbody.linearVelocity = vel * speed;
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
}
