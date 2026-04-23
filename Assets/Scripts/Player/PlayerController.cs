using UnityEngine;

public class PlayerController : LivingEntity
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float jumpForce = 5f;

    private Rigidbody rb;
    private float mouseX;
    private bool isGrounded;

    protected override void Start()
    {
        base.Start();
        rb = GetComponent<Rigidbody>();
        Cursor.lockState = CursorLockMode.Locked;
    }

    void Update()
    {
        HandleRotation();
        HandleJump();
    }

    void FixedUpdate()
    {
        HandleMovement();
    }

    private void HandleMovement()
    {
        float moveX = Input.GetAxis("Horizontal"); // A/D keys
        float moveZ = Input.GetAxis("Vertical");   // W/S keys

        Vector3 move = transform.right * moveX + transform.forward * moveZ;
        rb.MovePosition(rb.position + move * speed * Time.fixedDeltaTime);
    }

    private void HandleRotation()
    {
        float sensitivity = PlayerPrefs.GetFloat("MouseSensitivity", 2f);
        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        transform.rotation = Quaternion.Euler(0f, mouseX, 0f);
    }

    private void HandleJump()
    {
        if (Input.GetKeyDown(KeyCode.Space) && isGrounded)
        {
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
            isGrounded = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }
    protected override void Die()
    {
        base.Die();
        Debug.Log("PlayerController Die called!");
        GameManager.Instance?.PlayerDied();
    }

}