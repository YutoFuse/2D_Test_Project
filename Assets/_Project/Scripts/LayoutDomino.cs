using UnityEngine;

public class LayoutDomino : MonoBehaviour
{
    [SerializeField] private LayerMask _groundLayer;

    private Rigidbody2D _rb;
    private Collider2D _collider;

    private Vector3 _beforeDragPosition;
    private bool _canMove = true;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _collider = GetComponent<Collider2D>();

        // 配置フェーズ
        _rb.simulated = true;
        _rb.bodyType = RigidbodyType2D.Kinematic;

        // 他のドミノ等と物理衝突しない
        _collider.isTrigger = true;
    }

    private void OnMouseDown()
    {
        if (!_canMove)
            return;

        _beforeDragPosition = transform.position;
    }

    private void OnMouseDrag()
    {
        if (!_canMove)
            return;

        Vector3 mousePosition = Input.mousePosition;
        Vector3 worldPosition =
            Camera.main.ScreenToWorldPoint(mousePosition);

        worldPosition.z = transform.position.z;

        // ドラッグ中は完全に自由移動
        transform.position = worldPosition;
    }

    private void OnMouseUp()
    {
        if (!_canMove)
            return;

        // 離した瞬間だけGroundを探す
        RaycastHit2D hit = Physics2D.Raycast(
            transform.position,
            Vector2.down,
            100f,
            _groundLayer
        );

        if (hit.collider != null)
        {
            float halfHeight = _collider.bounds.extents.y;

            // Ground上へ設置
            transform.position = new Vector3(
                transform.position.x,
                hit.point.y + halfHeight,
                transform.position.z
            );
        }
        else
        {
            // Groundがなければ元の位置
            transform.position = _beforeDragPosition;
        }
    }

    public void StartSimulation()
    {
        _canMove = false;

        // 通常のColliderに戻す
        _collider.isTrigger = false;

        // 普通の物理演算へ
        _rb.bodyType = RigidbodyType2D.Dynamic;
    }
}