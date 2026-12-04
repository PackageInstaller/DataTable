using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamMoveInRange : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int range;

	public int rangeTriggerType;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(range);
		_buf.WriteInt(rangeTriggerType);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		range = _buf.ReadInt();
		rangeTriggerType = _buf.ReadInt();
	}
}
