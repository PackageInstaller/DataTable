using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamUpdateTimeEnvShow : BaseServiceExecConfig, ISerializeByteBuf
{
	public int timeHour;

	public override ServiceExecutionType execType => ServiceExecutionType.UpdateTimeEnvShow;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(timeHour);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		timeHour = _buf.ReadInt();
	}
}
