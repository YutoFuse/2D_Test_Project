using UnityEngine;

public class GameClear : MonoBehaviour
{
    private float _firstAngle;
    private float _currentAngle;
    private bool _isCleared;

    void Start()
    {
        _firstAngle = transform.eulerAngles.z;
    }

    void FixedUpdate()
    {
        _currentAngle = transform.eulerAngles.z;

        if (Mathf.Abs(Mathf.DeltaAngle(_firstAngle, _currentAngle)) > 60f
            && !_isCleared)
        {
            _isCleared = true;
            Debug.Log("Clear!");
        }
    }
}