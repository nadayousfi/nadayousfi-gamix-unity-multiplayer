using UnityEngine;

namespace Gamix.Gameplay
{
    /// <summary>
    /// Contrôleur de joueur aux normes de l'industrie pour Unity (Clean Code, Serializable, optimisé).
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public class PlayerController : MonoBehaviour
    {
        [Header("Movement Settings")]
        [SerializeField] private float moveSpeed = 6.0f;
        [SerializeField] private float jumpHeight = 2.0f;
        [SerializeField] private float gravity = -9.81f;

        [Header("References")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController _controller;
        private Vector3 _velocity;
        private bool _isGrounded;

        private void Awake()
        {
            _controller = GetComponent<CharacterController>();
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            HandleGroundCheck();
            HandleMovement();
        }

        private void HandleGroundCheck()
        {
            // Vérifie si le joueur touche le sol
            _isGrounded = _controller.isGrounded;
            if (_isGrounded && _velocity.y < 0)
            {
                _velocity.y = -2f; // Petite force constante pour maintenir collé au sol
            }
        }

        private void HandleMovement()
        {
            float moveX = Input.GetAxis("Horizontal");
            float moveZ = Input.GetAxis("Vertical");

            Vector3 move = new Vector3(moveX, 0, moveZ);

            if (cameraTransform != null)
            {
                // Orienter le mouvement par rapport à la caméra
                move = cameraTransform.forward * move.z + cameraTransform.right * move.x;
                move.y = 0f;
            }

            _controller.Move(move.time * moveSpeed * Time.deltaTime);

            // Gestion du saut
            if (Input.GetButtonDown("Jump") && _isGrounded)
            {
                _velocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }

            // Application de la gravité
            _velocity.y += gravity * Time.deltaTime;
            _controller.Move(_velocity * Time.deltaTime);
        }
    }
}
