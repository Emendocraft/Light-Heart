using UnityEngine;

public class CameraCollision : MonoBehaviour
{

    [SerializeField] private Transform pivot;
    [SerializeField] private float maxDistance = 4f;
    [SerializeField] private float cameraRadius = 0.3f;
    [SerializeField] private LayerMask collisionMask;
    [SerializeField] private float zoomOutSpeed = 4f;

    private float currentDistance;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        currentDistance = maxDistance;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // LateUpdate runs after all Update calls, so the pivot has already been rotated this frame
    void LateUpdate()
    {
        // Direction from the pivot to where the camera would like to be
        Vector3 direction = -pivot.forward;

        float targetDistance = maxDistance;

        // Fly a sphere from the pivot towards the camera and see if it hits something
        if (Physics.SphereCast(pivot.position, cameraRadius, direction, out RaycastHit hit, maxDistance, collisionMask, QueryTriggerInteraction.Ignore))
        {
            targetDistance = hit.distance;
        }

        if (targetDistance < currentDistance)
        {
            // Something is in the way: move in immediately so we never see through the wall
            currentDistance = targetDistance;
        }
        else
        {
            // The way is free again: move back out smoothly
            currentDistance = Mathf.MoveTowards(currentDistance, targetDistance, zoomOutSpeed);
        }

        transform.position = pivot.position + direction * currentDistance;
    }
}
