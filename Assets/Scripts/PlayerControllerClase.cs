using System;
using UnityEngine;
using UnityEngine.SceneManagement;


[RequireComponent(typeof(Rigidbody))]
public class PlayerControllerClase : MonoBehaviour
{
    [SerializeField] private Rigidbody m_rigidbody;
    [SerializeField] private float moveSpeed = 5.0f;
    [SerializeField] private float RotationSpeed = 1.5f;
    [SerializeField] private Transform cameraTransform;
    [SerializeField] private float JumpForce = 4.0f;
    private Health health;
    private bool isGrounded = false;
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            
        }
    }
    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
        }
    }
    private void Jump()
    {
        m_rigidbody.AddForce(Vector3.up * JumpForce, ForceMode.Impulse);
    }
    void Awake()
    {
        m_rigidbody = GetComponent<Rigidbody>();
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
        health = GetComponent<Health>();
    }
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");

        // Rotación horizontal del jugador
        transform.Rotate(0f, mouseX * RotationSpeed, 0f);

        // Rotación vertical de la cámara
        float rotationCamera = cameraTransform.localEulerAngles.x;

        if (rotationCamera > 180f)
            rotationCamera -= 360f;

        rotationCamera -= mouseY * RotationSpeed;

        float maxRotation = 90.0f;
        rotationCamera = Mathf.Clamp(rotationCamera, -maxRotation, maxRotation);

        cameraTransform.localRotation = Quaternion.Euler(rotationCamera, 0f, 0f);

        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded)
            {
                Jump();
            }
        }

        if (health != null && health.IsDead())
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
        
    }

    

    void FixedUpdate()
    {
        float h = Input.GetAxisRaw("Horizontal");
        float v = Input.GetAxisRaw("Vertical");

        Vector3 moveDir = transform.right * h + transform.forward * v;
        moveDir = moveDir.normalized;

        Vector3 velocity = moveDir * moveSpeed;
        velocity.y = m_rigidbody.linearVelocity.y;

        m_rigidbody.linearVelocity = velocity;
    }
}