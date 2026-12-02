using UnityEngine;

public class slime : MonoBehaviour
{
    Rigidbody2D slimeRb;
    [SerializeField] float enemyMoveSpeed;
    [SerializeField] Transform ledgeCheckTransform;
    [SerializeField] bool ledgeCheck;
    [SerializeField] LayerMask groundLayer;

    void Start()
    {
        slimeRb = GetComponent<Rigidbody2D>();
    }

    private void FixedUpdate()
    {
        slimeRb.linearVelocityX = transform.right.x * enemyMoveSpeed;

        ledgeCheck = Physics2D.OverlapCircle(ledgeCheckTransform.position, 0.2f, groundLayer);

        if (ledgeCheck == false)
        {
            transform.rotation *= Quaternion.Euler(0, 180, 0);
        }

    }
}
