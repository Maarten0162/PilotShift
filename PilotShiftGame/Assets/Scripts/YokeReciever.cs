using UnityEngine;
using WebSocketSharp;
using WebSocketSharp.Server;
using System;
using System.Data;
using System.Net.Sockets;

public class YokeReceiver : MonoBehaviour
{
    public static YokeReceiver Instance { get; private set; }
    private WebSocketServer server;
    public float RollValue = 0f;
    public float PitchValue = 0f;
    private YokeSocket yokeSocket;

    public enum ConnectionStatus
    {
        Connected,
        Disconnected
    }

    public ConnectionStatus status = ConnectionStatus.Disconnected;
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

    void Start()
    {
        server = new WebSocketServer(8080);
        server.AddWebSocketService<YokeSocket>(
            "/yoke",
            (socket) =>
            {
                socket.receiver = this;
                yokeSocket = socket;
            }
        );
        server.Start();

        Debug.Log("WebSocket server started on port 8080");
    }

    void OnDestroy()
    {
        server?.Stop();
    }

}
