using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.HomeLandBTConfig)]
public class NpcStateConditionConfig : NodeCustomConfig, ISerializeByteBuf
{
	public HomeLandNpcState state;

	public new void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt((int)state);
	}

	public new void DeSerialize(ByteBuf _buf)
	{
		state = (HomeLandNpcState)_buf.ReadInt();
	}
}
