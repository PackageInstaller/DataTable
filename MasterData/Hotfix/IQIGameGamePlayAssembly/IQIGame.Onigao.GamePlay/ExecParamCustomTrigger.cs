using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCustomTrigger : BaseServiceExecConfig, ISerializeByteBuf
{
	public int triggerKey;

	public override ServiceExecutionType execType => ServiceExecutionType.CustomTrigger;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(triggerKey);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		triggerKey = _buf.ReadInt();
	}
}
