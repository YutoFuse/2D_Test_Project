using UnityEngine;
using UnityEngine.InputSystem;

public class GameStart : MonoBehaviour
{
    [SerializeField] private float _power;
    [SerializeField] private LayoutDomino[] _layoutDominos;

    private Rigidbody2D _rb;
    private bool _isStart = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();

        _rb.simulated = true;
        _rb.bodyType = RigidbodyType2D.Kinematic;
    }

    void Update()
    {
        if (transform.position.y < -10)
        {
            Destroy(gameObject);
        }

        if (!_isStart)
        {
            StartAddForce();
        }
    }

    private void StartAddForce()
    {
        if (Mouse.current != null &&
            Mouse.current.rightButton.wasPressedThisFrame)
        {
            _isStart = true;

            foreach (LayoutDomino domino in _layoutDominos)
            {
                domino.StartSimulation();
            }

            _rb.bodyType = RigidbodyType2D.Dynamic;

            Vector2 forceDirection =
                new Vector2(1f, 1f).normalized;

            _rb.AddForce(
                forceDirection * _power,
                ForceMode2D.Impulse
            );
        }
    }
}