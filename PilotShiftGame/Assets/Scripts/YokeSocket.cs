using System;
using System.Linq;
using UnityEngine;
using WebSocketSharp;
using WebSocketSharp.Server;


public class YokeSocket : WebSocketBehavior
{
    public YokeReceiver receiver;

    public enum ConnectionStatus
    {
        Connected,
        Disconnected
    }

    public ConnectionStatus status {get; private set; } = ConnectionStatus.Disconnected;

    protected override void OnOpen()
    {
        base.OnOpen();
        status = ConnectionStatus.Connected;
    }

    protected override void OnClose(CloseEventArgs e)
    {
        base.OnClose(e);
        status = ConnectionStatus.Disconnected;
    }
    protected override void OnMessage(MessageEventArgs e)
    {
        websocketClass data = JsonUtility.FromJson<websocketClass>(e.Data);
        // double delay = DateTimeOffset.UtcNow.ToUnixTimeMilliseconds() - data.time;
        // Debug.Log("delay: " + delay + " Rollvalue: " + data.roll + " PitchValue: " + data.pitch + "YawValue:" + "NaN");
        receiver.RollValue = data.roll;
        receiver.PitchValue = data.pitch;
    }
}