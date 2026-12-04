namespace IQIGame.Onigao.Framework.Serialization;

public interface ISerializeByteBuf
{
	void Serialize(ByteBuf _buf);

	void DeSerialize(ByteBuf _buf);
}
