using System.Net;
using System.Net.Sockets;
using FlyingWormConsole3.LiteNetLib.Utils;

namespace FlyingWormConsole3.LiteNetLib;

public class EventBasedNetListener : INetEventListener, IDeliveryEventListener, INtpEventListener
{
	public delegate void OnPeerConnected(NetPeer _1);

	public delegate void OnPeerDisconnected(NetPeer _1, DisconnectInfo _1);

	public delegate void OnNetworkError(IPEndPoint _1, SocketError _1);

	public delegate void OnNetworkReceive(NetPeer _1, NetPacketReader _1, DeliveryMethod _1);

	public delegate void OnNetworkReceiveUnconnected(IPEndPoint _1, NetPacketReader _1, UnconnectedMessageType _1);

	public delegate void OnNetworkLatencyUpdate(NetPeer _1, int _1);

	public delegate void OnConnectionRequest(ConnectionRequest _1);

	public delegate void OnDeliveryEvent(NetPeer _1, object _1);

	public delegate void OnNtpResponseEvent(NtpPacket _1);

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

	void INetEventListener.OnPeerConnected(NetPeer _1)
	{
		if (PeerConnectedEvent != null)
		{
			PeerConnectedEvent(_1);
		}
	}

	void INetEventListener.OnPeerDisconnected(NetPeer _1, DisconnectInfo _1)
	{
		if (PeerDisconnectedEvent != null)
		{
			PeerDisconnectedEvent(_1, _1);
		}
	}

	void INetEventListener.OnNetworkError(IPEndPoint _1, SocketError _1)
	{
		if (NetworkErrorEvent != null)
		{
			NetworkErrorEvent(_1, _1);
		}
	}

	void INetEventListener.OnNetworkReceive(NetPeer _1, NetPacketReader _1, DeliveryMethod _1)
	{
		if (NetworkReceiveEvent != null)
		{
			NetworkReceiveEvent(_1, _1, _1);
		}
	}

	void INetEventListener.OnNetworkReceiveUnconnected(IPEndPoint _1, NetPacketReader _1, UnconnectedMessageType _1)
	{
		if (NetworkReceiveUnconnectedEvent != null)
		{
			NetworkReceiveUnconnectedEvent(_1, _1, _1);
		}
	}

	void INetEventListener.OnNetworkLatencyUpdate(NetPeer _1, int _1)
	{
		if (NetworkLatencyUpdateEvent != null)
		{
			NetworkLatencyUpdateEvent(_1, _1);
		}
	}

	void INetEventListener.OnConnectionRequest(ConnectionRequest _1)
	{
		if (ConnectionRequestEvent != null)
		{
			ConnectionRequestEvent(_1);
		}
	}

	void IDeliveryEventListener.OnMessageDelivered(NetPeer _1, object _1)
	{
		if (DeliveryEvent != null)
		{
			DeliveryEvent(_1, _1);
		}
	}

	void INtpEventListener.OnNtpResponse(NtpPacket _1)
	{
		if (NtpResponseEvent != null)
		{
			NtpResponseEvent(_1);
		}
	}
}
