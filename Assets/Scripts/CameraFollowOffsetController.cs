using UnityEngine;
using Unity.Cinemachine;

public class CameraFollowOffsetController : MonoBehaviour
{
    [Header("Referencias")]
    [SerializeField] private Transform player;
    [SerializeField] private PlayerController playerController;
    [SerializeField] private CinemachineFollow cinemachineFollow;

    [Header("Offset")]
    [SerializeField] private float forwardOffsetX = 2.5f;
    [SerializeField] private float crouchYOffset = 0.5f;
    [SerializeField] private float normalYOffset = 1f;
    [SerializeField] private float smoothSpeed = 5f;

    private Vector3 currentOffset;

    void Start()
    {
        if (cinemachineFollow != null)
        {
            currentOffset = cinemachineFollow.FollowOffset;
        }
    }

    void Update()
    {
        if (player == null || cinemachineFollow == null) return;

        float targetX = player.localScale.x > 0 ? forwardOffsetX : -forwardOffsetX;
        float targetY = normalYOffset;

        if (playerController != null && playerController.IsCrouching)
        {
            targetY = crouchYOffset;
        }

        Vector3 targetOffset = new Vector3(targetX, targetY, -10f);

        currentOffset = Vector3.Lerp(currentOffset, targetOffset, smoothSpeed * Time.deltaTime);
        cinemachineFollow.FollowOffset = currentOffset;
    }
}