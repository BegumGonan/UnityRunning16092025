using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private PlayerControl player;
    [SerializeField] private float decal = -5.5f;
    [SerializeField] private float speed = 1f;

    void Start()
    {
        if (player == null)
        {
            player = FindFirstObjectByType<PlayerControl>();
        }
    }

    void Update()
    {
        Vector3 goalPosition = transform.position;
        goalPosition.z = player.transform.position.z + decal;

        Vector3 direction = (goalPosition - transform.position).normalized;
        transform.position += Time.deltaTime * speed * direction;
    }
}
