using IQIGame.Onigao.Framework.Serialization;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class TrigParamEnterOrLeaveArea : BaseServiceTriggerConfig, ISerializeByteBuf
{
	public bool isRequireEnter;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteBool(isRequireEnter);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		isRequireEnter = _buf.ReadBool();
	}
}
