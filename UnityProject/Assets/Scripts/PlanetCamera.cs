using UnityEngine;

namespace WorldOrogen
{
    /// <summary>
    /// Camera controller for viewing the planet.
    /// Supports orbit controls, zoom, and auto-rotation.
    /// </summary>
    public class PlanetCamera : MonoBehaviour
    {
        [Header("Target")]
        public Transform target;
        
        [Header("Orbit Settings")]
        [Range(0.1f, 10f)]
        public float minDistance = 1.4f;
        
        [Range(2f, 20f)]
        public float maxDistance = 8f;
        
        [Range(0.01f, 0.2f)]
        public float dampingFactor = 0.06f;
        
        [Header("Zoom Settings")]
        [Range(0.5f, 0.99f)]
        public float zoomSmoothing = 0.12f;
        
        [Range(0.8f, 0.95f)]
        public float zoomStep = 0.92f;
        
        [Header("Auto Rotation")]
        public bool autoRotate = false;
        
        [Range(0.1f, 10f)]
        public float rotationSpeed = 1f;
        
        private Vector3 currentTarget;
        private float currentDistance;
        private float targetDistance;
        private Vector3 velocity = Vector3.zero;
        
        void Start()
        {
            if (target == null)
            {
                // Look for a PlanetGenerator in the scene
                var generator = FindObjectOfType<PlanetGenerator>();
                if (generator != null)
                {
                    target = generator.transform;
                }
            }
            
            if (target != null)
            {
                currentTarget = target.position;
                currentDistance = Vector3.Distance(transform.position, currentTarget);
                targetDistance = currentDistance;
            }
        }
        
        void LateUpdate()
        {
            if (target == null)
                return;
            
            // Handle auto-rotation
            if (autoRotate)
            {
                RotateAroundTarget();
            }
            
            // Smooth zoom
            SmoothZoom();
            
            // Update camera position
            UpdatePosition();
        }
        
        void OnMouseDrag()
        {
            if (target == null)
                return;
            
            float horizontal = Input.GetAxis("Mouse X") * 2f;
            float vertical = Input.GetAxis("Mouse Y") * 2f;
            
            // Rotate around target
            transform.RotateAround(currentTarget, Vector3.up, horizontal);
            transform.RotateAround(currentTarget, transform.right, -vertical);
            
            // Keep looking at target
            transform.LookAt(currentTarget);
        }
        
        void OnMouseScrollWheel()
        {
            if (target == null)
                return;
            
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            
            if (scroll > 0)
            {
                targetDistance *= zoomStep;
            }
            else if (scroll < 0)
            {
                targetDistance /= zoomStep;
            }
            
            targetDistance = Mathf.Clamp(targetDistance, minDistance, maxDistance);
        }
        
        private void RotateAroundTarget()
        {
            transform.RotateAround(currentTarget, Vector3.up, rotationSpeed * Time.deltaTime);
        }
        
        private void SmoothZoom()
        {
            if (Mathf.Abs(targetDistance - currentDistance) > 0.0001f)
            {
                currentDistance = Mathf.Lerp(currentDistance, targetDistance, zoomSmoothing);
            }
        }
        
        private void UpdatePosition()
        {
            Vector3 direction = transform.position - currentTarget;
            direction.Normalize();
            
            Vector3 newPosition = currentTarget + direction * currentDistance;
            transform.position = newPosition;
            transform.LookAt(currentTarget);
        }
        
        /// <summary>
        /// Set the target to orbit around.
        /// </summary>
        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                currentTarget = target.position;
                Vector3 dir = transform.position - currentTarget;
                targetDistance = dir.magnitude;
                currentDistance = targetDistance;
            }
        }
        
        /// <summary>
        /// Toggle auto-rotation.
        /// </summary>
        public void ToggleAutoRotate()
        {
            autoRotate = !autoRotate;
        }
        
        /// <summary>
        /// Reset camera to default position.
        /// </summary>
        public void ResetCamera()
        {
            if (target != null)
            {
                transform.position = target.position + Vector3.forward * 2.8f;
                targetDistance = 2.8f;
                currentDistance = 2.8f;
                transform.LookAt(target.position);
            }
        }
    }
}
