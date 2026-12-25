namespace FlyingWormConsole3.LiteNetLib.Utils;

public interface INetSerializable
{
	void Serialize(NetDataWriter p1);

	void Deserialize(NetDataReader p1);
}
