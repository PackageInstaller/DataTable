using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamSwitchPhysicalArea : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public int type;

	public bool isOut;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteBool(isOut);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		isOut = _buf.ReadBool();
	}
}
