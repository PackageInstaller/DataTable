using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamCustom : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int triggerKey;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(triggerKey);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		triggerKey = _buf.ReadInt();
	}
}
