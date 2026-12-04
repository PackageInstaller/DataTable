using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamEntityState : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int requireState;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(requireState);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		requireState = _buf.ReadInt();
	}
}
