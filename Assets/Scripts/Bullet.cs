using System.Linq;
using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] private float speed = 12f;
    [SerializeField] private float lifetime = 2f;
    [SerializeField] private LayerMask enemyLayer;
    [SerializeField] private LayerMask wallLayer;
    private Vector2 _direction;
    
    public void Init(Vector2 direction)
    {
        _direction = direction;
        Destroy(gameObject, lifetime); // évite que les balles perdues s'accumulent
    }

    void Update()
    {
        transform.position += (Vector3)(_direction * (speed * Time.deltaTime));
        Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, 0.2f, enemyLayer | wallLayer);
        foreach (Collider2D hit in hits)
        {
            // Rebond : on calcule la normale du mur au point le plus proche
            Vector2 closest = hit.ClosestPoint(transform.position);
            Vector2 normal = ((Vector2)transform.position - closest).normalized;
            if (normal == Vector2.zero) normal = -_direction;

            _direction = Vector2.Reflect(_direction, normal);
            transform.position = closest + normal * 0.2f; // on sort du mur
        }
    }
}