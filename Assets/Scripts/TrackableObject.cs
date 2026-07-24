using UnityEngine;

public class TrackableObject : MonoBehaviour
{
    [Tooltip("Multiplier for how much this object contributes to score when moved")]
    [SerializeField] private float scoreWeight = 1f;
    
    [Tooltip("Minimum distance moved to count for scoring")]
    [SerializeField] private float minimumDisplacement = 0.1f;
    
    public float ScoreWeight => scoreWeight;
    public float MinimumDisplacement => minimumDisplacement;
    
    private Vector3 startPosition;
    private bool isTracking = false;
    private Rigidbody trackedRigidbody;
    
    public void StartTracking()
    {
        // Find the Rigidbody - either on this object or in children
        trackedRigidbody = GetComponent<Rigidbody>();
        if (trackedRigidbody == null)
            trackedRigidbody = GetComponentInChildren<Rigidbody>();
        
        // Get position from the object that actually moves (Rigidbody) or this transform
        Transform trackedTransform = trackedRigidbody != null ? trackedRigidbody.transform : transform;
        startPosition = trackedTransform.position;
        
        isTracking = true;
        Debug.Log($"[Trackable] Started tracking {gameObject.name} (RB: {trackedRigidbody != null}) at {startPosition}");
    }
    
    public float GetDisplacement()
    {
        if (!isTracking) return 0f;
        
        // Get current position from the moving object
        Transform trackedTransform = trackedRigidbody != null ? trackedRigidbody.transform : transform;
        Vector3 currentPosition = trackedTransform.position;
        
        float displacement = Vector3.Distance(startPosition, currentPosition);
        Debug.Log($"[Trackable] {gameObject.name} displacement: {displacement:F2}m (min: {minimumDisplacement})");
        return displacement >= minimumDisplacement ? displacement : 0f;
    }
    
    public void StopTracking()
    {
        isTracking = false;
        trackedRigidbody = null;
    }
}
