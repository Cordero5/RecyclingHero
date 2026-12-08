using UnityEngine;

namespace RecyclingHero
{
    /// <summary>
    /// Third-person movement with a mouse-orbit camera.
    /// Uses the legacy Input Manager (WASD + mouse) so it works without extra setup.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        public float moveSpeed = 6f;
        public float turnSpeed = 12f;
        public float gravity = -20f;
        public float mouseSensitivity = 2f;
        public float cameraDistance = 6f;
        public float cameraHeight = 2.2f;
        public Transform cameraTransform;

        private CharacterController controller;
        private float verticalVelocity = 0f;
        private float yaw = 0f;
        private float pitch = 14f;
        private bool isPaused = false;

        private void Start()
        {
            controller = GetComponent<CharacterController>();
            yaw = transform.eulerAngles.y;
            SetPaused(false);
            if (cameraTransform != null) UpdateCamera();
        }

        private void Update()
        {
            if (isPaused) return;

            float mx = Input.GetAxis("Mouse X") * mouseSensitivity;
            float my = Input.GetAxis("Mouse Y") * mouseSensitivity;
            yaw += mx;
            pitch = Mathf.Clamp(pitch - my, -20f, 60f);

            Vector3 moveInput = new Vector3(Input.GetAxisRaw("Horizontal"), 0f, Input.GetAxisRaw("Vertical"));
            if (moveInput.sqrMagnitude > 1f) moveInput.Normalize();

            Vector3 forward = Quaternion.Euler(0f, yaw, 0f) * Vector3.forward;
            Vector3 right = Quaternion.Euler(0f, yaw, 0f) * Vector3.right;
            Vector3 move = (forward * moveInput.z + right * moveInput.x) * moveSpeed;

            if (controller.isGrounded) verticalVelocity = -1f;
            else verticalVelocity += gravity * Time.deltaTime;
            move.y = verticalVelocity;

            controller.Move(move * Time.deltaTime);

            if (moveInput.sqrMagnitude > 0.01f)
            {
                Vector3 flat = new Vector3(move.x, 0f, move.z);
                Quaternion target = Quaternion.LookRotation(flat, Vector3.up);
                transform.rotation = Quaternion.Slerp(transform.rotation, target, turnSpeed * Time.deltaTime);
            }

            UpdateCamera();
        }

        private void UpdateCamera()
        {
            if (cameraTransform == null) return;
            Quaternion rot = Quaternion.Euler(pitch, yaw, 0f);
            Vector3 desired = transform.position + rot * new Vector3(0f, cameraHeight, -cameraDistance);
            cameraTransform.position = desired;
            Vector3 lookTarget = transform.position + Vector3.up * 1.4f;
            cameraTransform.rotation = Quaternion.LookRotation(lookTarget - cameraTransform.position, Vector3.up);
        }

        public void SetPaused(bool paused)
        {
            isPaused = paused;
            Cursor.lockState = paused ? CursorLockMode.None : CursorLockMode.Locked;
            Cursor.visible = paused;
        }
    }
}
