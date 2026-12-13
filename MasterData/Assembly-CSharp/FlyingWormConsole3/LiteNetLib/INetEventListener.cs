using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib;

public interface INetEventListener
{
	void OnPeerConnected(NetPeer _1);

	void OnPeerDisconnected(NetPeer _1, DisconnectInfo _1);

	void OnNetworkError(IPEndPoint _1, SocketError _1);

	void OnNetworkReceive(NetPeer _1, NetPacketReader _1, DeliveryMethod _1);

	void OnNetworkReceiveUnconnected(IPEndPoint _1, NetPacketReader _1, UnconnectedMessageType _1);

	void OnNetworkLatencyUpdate(NetPeer _1, int _1);

	void OnConnectionRequest(ConnectionRequest _1);
}
