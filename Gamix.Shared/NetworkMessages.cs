namespace Gamix.Shared.Network
{
    public enum MessageType
    {
        Login,
        JoinLobby,
        PlayerMove,
        ScoreUpdate,
        Chat
    }

    public class NetworkMessage
    {
        public MessageType Type { get; set; }
        public string SenderId { get; set; } = string.Empty;
        public string Payload { get; set; } = string.Empty;
        public long Timestamp { get; set; } = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds();
    }
}
