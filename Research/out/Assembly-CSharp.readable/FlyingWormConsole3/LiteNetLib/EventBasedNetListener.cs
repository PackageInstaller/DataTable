using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public class EventBasedNetListener : INetEventListener, IDeliveryEventListener, INtpEventListener
{
	public delegate void OnPeerConnected(NetPeer p1);

	public delegate void OnPeerDisconnected(NetPeer p1, DisconnectInfo p2);

	public delegate void OnNetworkError(IPEndPoint p1, SocketError p2);

	public delegate void OnNetworkReceive(NetPeer p1, NetPacketReader p2, DeliveryMethod p3);

	public delegate void OnNetworkReceiveUnconnected(IPEndPoint p1, NetPacketReader p2, UnconnectedMessageType p3);

	public delegate void OnNetworkLatencyUpdate(NetPeer p1, int p2);

	public delegate void OnConnectionRequest(ConnectionRequest p1);

	public delegate void OnDeliveryEvent(NetPeer p1, object p2);

	public delegate void OnNtpResponseEvent(NtpPacket p1);

	public event OnPeerConnected PeerConnectedEvent;

	public event OnPeerDisconnected PeerDisconnectedEvent;

	public event OnNetworkError NetworkErrorEvent;

	public event OnNetworkReceive NetworkReceiveEvent;

	public event OnNetworkReceiveUnconnected NetworkReceiveUnconnectedEvent;

	public event OnNetworkLatencyUpdate NetworkLatencyUpdateEvent;

	public event OnConnectionRequest ConnectionRequestEvent;

	public event OnDeliveryEvent DeliveryEvent;

	public event OnNtpResponseEvent NtpResponseEvent;

	public void ClearPeerConnectedEvent()
	{
		PeerConnectedEvent = null;
	}

	public void ClearPeerDisconnectedEvent()
	{
		PeerDisconnectedEvent = null;
	}

	public void ClearNetworkErrorEvent()
	{
		NetworkErrorEvent = null;
	}

	public void ClearNetworkReceiveEvent()
	{
		NetworkReceiveEvent = null;
	}

	public void ClearNetworkReceiveUnconnectedEvent()
	{
		NetworkReceiveUnconnectedEvent = null;
	}

	public void ClearNetworkLatencyUpdateEvent()
	{
		NetworkLatencyUpdateEvent = null;
	}

	public void ClearConnectionRequestEvent()
	{
		ConnectionRequestEvent = null;
	}

	public void ClearDeliveryEvent()
	{
		DeliveryEvent = null;
	}

	public void ClearNtpResponseEvent()
	{
		NtpResponseEvent = null;
	}

	void INetEventListener.OnPeerConnected(NetPeer p1)
	{
		if (PeerConnectedEvent != null)
		{
			PeerConnectedEvent(p1);
		}
	}

	void INetEventListener.OnPeerDisconnected(NetPeer p1, DisconnectInfo p2)
	{
		if (PeerDisconnectedEvent != null)
		{
			PeerDisconnectedEvent(p1, p2);
		}
	}

	void INetEventListener.OnNetworkError(IPEndPoint p1, SocketError p2)
	{
		if (NetworkErrorEvent != null)
		{
			NetworkErrorEvent(p1, p2);
		}
	}

	void INetEventListener.OnNetworkReceive(NetPeer p1, NetPacketReader p2, DeliveryMethod p3)
	{
		if (NetworkReceiveEvent != null)
		{
			NetworkReceiveEvent(p1, p2, p3);
		}
	}

	void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint p1, NetPacketReader p2, UnconnectedMessageType p3)
	{
		if (NetworkReceiveUnconnectedEvent != null)
		{
			NetworkReceiveUnconnectedEvent(p1, p2, p3);
		}
	}

	void INetEventListener.OnNetworkLatencyUpdate(NetPeer p1, int p2)
	{
		if (NetworkLatencyUpdateEvent != null)
		{
			NetworkLatencyUpdateEvent(p1, p2);
		}
	}

	void INetEventListener.OnConnectionRequest(ConnectionRequest p1)
	{
		if (ConnectionRequestEvent != null)
		{
			ConnectionRequestEvent(p1);
		}
	}

	void IDeliveryEventListener.OnMessageDelivered(NetPeer p1, object p2)
	{
		if (DeliveryEvent != null)
		{
			DeliveryEvent(p1, p2);
		}
	}

	void INtpEventListener.OnNtpResponse(NtpPacket p1)
	{
		if (NtpResponseEvent != null)
		{
			NtpResponseEvent(p1);
		}
	}
}
