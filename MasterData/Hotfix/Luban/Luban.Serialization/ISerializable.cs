namespace Luban.Serialization;

public interface ISerializable
{
	void Serialize(ByteBuf os);

	void Deserialize(ByteBuf os);
}
