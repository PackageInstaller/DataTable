using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class RepeatConfig : NodeCustomConfig, ISerializeByteBuf
{
	public int repeatCount = -1;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(repeatCount);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		repeatCount = _buf.ReadInt();
	}
}
