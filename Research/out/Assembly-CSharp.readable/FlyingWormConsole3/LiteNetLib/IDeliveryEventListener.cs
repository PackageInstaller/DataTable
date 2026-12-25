namespace FlyingWormConsole3.LiteNetLib;

public interface IDeliveryEventListener
{
	void OnMessageDelivered(NetPeer p1, object p2);
}
