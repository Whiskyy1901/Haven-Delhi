using System;
using UnityEngine;

public class MoveForward : MonoBehaviour
{
    [SerializeField] private LayerMask _bounceLayers;
    [SerializeField] private float _radius = 0.25f;
    [SerializeField] private float _bounceCooldown = 0.1f;

    [Header("Homing")]
    [SerializeField] private LayerMask _enemyLayer;
    [SerializeField] private float _homingRadius = 5f;
    [SerializeField] private float _turnSpeed = 180f;

    private GameObject entityToHomeTo;
    private GameObject player;


    private float _speed;

    

    private float _nextBounceTime;
    private bool _hasBouncedOnce;
    public bool _playerTouched;
    private SpriteRenderer _renderer;
    [SerializeField] private Color _touchedColour;

    public void Initialization(float speed)
    {
        _speed = speed;
    }

    private void Start()
    {
        _renderer = GetComponent<SpriteRenderer>();
        player = GameObject.FindGameObjectWithTag("Player");

        entityToHomeTo = player;
    }

    private void FixedUpdate()
    {
        CheckTarget();

        if(entityToHomeTo != null )
        {
            HomeTowardsTarget();
        }
        Vector2 direction = transform.right;
        float distance = _speed * Time.fixedDeltaTime;

        if (Time.time < _nextBounceTime)
        {
            transform.position += (Vector3)(direction * distance);
            return;
        }

        RaycastHit2D hit = Physics2D.CircleCast(
            transform.position, _radius, direction, distance, _bounceLayers);

        if (hit.collider != null && hit.collider.CompareTag("Shield"))
        {
            CameraShake.Shake(5); //adjust accordingly
            _playerTouched = true;
            ChangeColour();
        }

        if (hit.collider == null || Vector2.Dot(direction, hit.normal) >= 0f)
        {
            transform.position += (Vector3)(direction * distance);
            return;
        }

        transform.position = hit.centroid + hit.normal * 0.01f;
        transform.right = Vector2.Reflect(direction, hit.normal);
        _hasBouncedOnce = true;
        entityToHomeTo = null;


        _nextBounceTime = Time.time + _bounceCooldown;
    }

    private void ChangeColour()
    {
        _renderer.color = _touchedColour;
    }

    private void FindTarget()
    {
        entityToHomeTo = null;
        Collider2D[] enemies = Physics2D.OverlapCircleAll(
            transform.position, 
            _homingRadius,
            _enemyLayer
        );

        float closestDistance = Mathf.Infinity;

        foreach (Collider2D enemy in enemies)
        {
            float distance = Vector2.Distance(transform.position, enemy.transform.position);

            if(distance < closestDistance)
            {
                closestDistance = distance;
                entityToHomeTo = enemy.gameObject;
            }
        }
    }
    private void CheckTarget()
    {
        if(!_hasBouncedOnce)
        {
            entityToHomeTo = player;
            return;

        }
        if(entityToHomeTo != null )
        {
            float distance = Vector2.Distance(transform.position, entityToHomeTo.transform.position);
            if(distance > _homingRadius)
                entityToHomeTo = null;

        }

        if(entityToHomeTo == null)
        {
            FindTarget();
        }
        
                
    }

    private void HomeTowardsTarget()
    {
        Vector2 currentDirection = transform.right;

        Vector2 targetDirection = (entityToHomeTo.transform.position - transform.position).normalized;

        Vector3 newDirection = Vector3.RotateTowards(currentDirection, targetDirection, _turnSpeed * Mathf.Deg2Rad * Time.fixedDeltaTime, 0);

        transform.right = newDirection;

    }

}