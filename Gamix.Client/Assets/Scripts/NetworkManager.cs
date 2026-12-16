using System;
using UnityEngine;

namespace Gamix.Networking
{
    /// <summary>
    /// Gestionnaire de connexion client pour la synchronisation multijoueur.
    /// </summary>
    public class NetworkManager : MonoBehaviour
    {
        public static NetworkManager Instance { get; private set; }

        [Header("Server Configuration")]
        [SerializeField] private string serverIp = "127.0.0.1";
        [SerializeField] private int serverPort = 7777;

        public bool IsConnected { get; private set; } = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void ConnectToServer(string username)
        {
            Debug.Log($"[Gamix Client] Connecting to {serverIp}:{serverPort} as {username}...");
            // Simulation de connexion réussie
            IsConnected = true;
            OnConnectedSuccess();
        }

        private void OnConnectedSuccess()
        {
            Debug.Log("[Gamix Client] Successfully connected to Gamix Backend!");
        }

        public void SendPlayerPosition(Vector3 position, Quaternion rotation)
        {
            if (!IsConnected) return;

            // Logique d'envoi de la position au serveur (ex: WebSocket / TCP / Netcode for GameObjects)
            // Debug.Log($"Sending Position: {position}");
        }
    }
}
