namespace FlyingWormConsole3.LiteNetLib.Utils;

public interface INetSerializable
{
	void Serialize(NetDataWriter _1);

	void Deserialize(NetDataReader _1);
}
