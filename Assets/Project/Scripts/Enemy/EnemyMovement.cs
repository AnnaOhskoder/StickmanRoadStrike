using UnityEngine;
using VContainer; // Для DI

[RequireComponent(typeof(Animator))]
public class EnemyMovement : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private float moveSpeed = 3f;
    [SerializeField] private float stoppingDistance = 1.2f;
    [SerializeField] private float detectionRange = 10f;

    private Animator animator;
    private Transform playerTransform;
    private bool isChasing;

    // Кешуємо квадратні значення для швидкого порівняння
    private float sqrStoppingDistance;
    private float sqrDetectionRange;

    private static readonly int SpeedHash = Animator.StringToHash("Speed");

    [Inject]
    private GameManager gameManager;


    [Inject]
    public void Construct(PlayerController player)
    {
        this.playerTransform = player.transform;
    }

    private void Awake()
    {
        this.animator = GetComponent<Animator>();

        this.sqrStoppingDistance = this.stoppingDistance * this.stoppingDistance;
        this.sqrDetectionRange = this.detectionRange * this.detectionRange;
    }


    private void Update()
    {
        if (this.playerTransform == null) return;

        if (this.gameManager.CurrentState != GameState.Playing)
        {
            this.StopMovement();
            return;
        }

        if (this.playerTransform == null) return;

        Vector3 direction = this.playerTransform.position - this.transform.position;
        direction.y = 0; 

        float sqrDistance = direction.sqrMagnitude;

        if (!isChasing)
        {
            // Перевіряю, чи пора прокидатися
            if (sqrDistance <= this.sqrDetectionRange)
            {
                this.isChasing = true;
            }
            return; 
        }

        if (sqrDistance <= this.sqrStoppingDistance)
        {
            this.StopMovement();
            return;
        }

        this.MoveTowards(direction);
    }

    private void MoveTowards(Vector3 direction)
    {
        if (direction != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(direction);
            this.transform.rotation = Quaternion.Slerp(this.transform.rotation, targetRotation, Time.deltaTime * 10f);
        }

        this.transform.position += direction.normalized * moveSpeed * Time.deltaTime;

        this.animator.SetFloat(SpeedHash, 1f);
    }

    public void StopMovement()
    {
        this.animator.SetFloat(SpeedHash, 0f);
    }
}