using UnityEngine;

// WASD flight for the pterodactyl. Needs a trigger collider and a kinematic Rigidbody.
[RequireComponent(typeof(Rigidbody))]
public class PterodactylController : MonoBehaviour
{
    [Header("Movement")]
    public float moveSpeed = 6f;
    [Tooltip("Constant downward pull when you're not pressing W. Set to 0 for pure free flight.")]
    public float gravityDrift = 1.0f;
    public Vector2 xRange = new Vector2(-6f, 4f);
    public Vector2 yRange = new Vector2(-3.8f, 5.8f);

    [Header("Visual tilt")]
    public float tiltAmount = 25f;
    public float tiltSmoothing = 8f;
    [SerializeField] private Animator animator;

    Rigidbody rb;
    Quaternion baseRotation;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
        rb.isKinematic = true;
        animator = GetComponent<Animator>();
        rb.useGravity = false;
        baseRotation = transform.rotation;
    }

    void Update()
    {
        if (GameManager.Instance != null && GameManager.Instance.IsGameOver) return;

        Vector2 input = GameInput.Move;
        Vector3 pos = transform.position;
        pos.x += input.x * moveSpeed * Time.deltaTime;
        pos.y += (input.y * moveSpeed - gravityDrift) * Time.deltaTime;
        pos.x = Mathf.Clamp(pos.x, xRange.x, xRange.y);
        pos.y = Mathf.Clamp(pos.y, yRange.x, yRange.y);
        transform.position = pos;

        Quaternion target = Quaternion.Euler(0f, 0f, input.y * tiltAmount) * baseRotation;
        transform.rotation = Quaternion.Slerp(transform.rotation, target, tiltSmoothing * Time.deltaTime);
    }

    void OnTriggerEnter(Collider other)
    {
        if (GameManager.Instance == null) return;

        ScoreZone zone = other.GetComponent<ScoreZone>();
        if (zone != null)
        {
            zone.Collect();
            return;
        }

        if (other.GetComponentInParent<Pipe>() != null)
        {
            animator.Play("Defeated");
            rb.isKinematic = false;
            rb.useGravity = true;
            GameManager.Instance.GameOver();
        }
    }
}
