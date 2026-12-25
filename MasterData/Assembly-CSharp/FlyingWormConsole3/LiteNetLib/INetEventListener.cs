using System.Net;
using System.Net.Sockets;

namespace FlyingWormConsole3.LiteNetLib;

public interface INetEventListener
{
	void OnPeerConnected(NetPeer p1);

	void OnPeerDisconnected(NetPeer p1, DisconnectInfo p2);

	void OnNetworkError(IPEndPoint p1, SocketError p2);

	void OnNetworkReceive(NetPeer p1, NetPacketReader p2, DeliveryMethod p3);

	void OnNetworkReceiveUnconnected(IPEndPoint p1, NetPacketReader p2, UnconnectedMessageType p3);

	void OnNetworkLatencyUpdate(NetPeer p1, int p2);

	void OnConnectionRequest(ConnectionRequest p1);
}
