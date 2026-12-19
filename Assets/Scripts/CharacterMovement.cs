using UnityEngine;

public class CharacterMovement : MonoBehaviour
{
    [SerializeField] private float speed = 5f;
    [SerializeField] private float dashSpeed = 15f;
    [SerializeField] private float dashDuration = 0.15f;
    [SerializeField] private float dashCooldown = 0.6f;

    private Vector3 _lastDirection = Vector3.right;
    private Vector3 _dashDirection;
    private bool _isDashing;
    private float _dashTimer;
    private float _cooldownTimer;
    public Vector3 LastDirection => _lastDirection;

    void Update()
    {
        _cooldownTimer -= Time.deltaTime;

        float x = Input.GetAxisRaw("Horizontal");
        float y = Input.GetAxisRaw("Vertical");
        Vector3 direction = new Vector3(x, y, 0f).normalized;

        // On mémorise la dernière direction pour dasher même à l'arrêt
        if (direction != Vector3.zero)
        {
            _lastDirection = direction;
        }

        // Pendant le dash : mouvement rapide, pas de contrôle
        if (_isDashing)
        {
            transform.position += _dashDirection * (dashSpeed * Time.deltaTime);
            _dashTimer -= Time.deltaTime;

            if (_dashTimer <= 0f)
            {
                _isDashing = false;
            }
            return;
        }

        // Déclenchement du dash
        if (Input.GetButtonDown("Jump") && _cooldownTimer <= 0f)
        {
            _isDashing = true;
            _dashTimer = dashDuration;
            _cooldownTimer = dashCooldown;
            _dashDirection = _lastDirection;
        }

        // Déplacement normal
        transform.position += direction * (speed * Time.deltaTime);
    }
}