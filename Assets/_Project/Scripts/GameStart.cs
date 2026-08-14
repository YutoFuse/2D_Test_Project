using UnityEngine;
using UnityEngine.InputSystem;

public class GameStart : MonoBehaviour
{
    [SerializeField]private float _power;
    private Rigidbody2D _rb;
    private bool _isStart = false;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.simulated = false;
    }

    void Update()
    {
        // 一定下に落ちたら自動的に削除
        if(transform.position.y < -10)
        {
            Destroy(gameObject);
        }
        if(!_isStart)
        {
            StartAddForce();
        }
    }

    private void StartAddForce()
    {
        if(Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            _isStart = true;
            _rb.simulated = true;

            Vector2 forceDirection = new Vector2(1f, 1f).normalized;
            _rb.AddForce(forceDirection * _power, ForceMode2D.Impulse);
        }
    }
}
