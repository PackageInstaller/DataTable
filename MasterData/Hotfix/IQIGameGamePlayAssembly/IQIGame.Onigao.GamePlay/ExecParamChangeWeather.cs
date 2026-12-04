using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeWeather : BaseServiceExecConfig, ISerializeByteBuf
{
	public int id;

	public int type;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeWeather;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(id);
		_buf.WriteInt(type);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		id = _buf.ReadInt();
		type = _buf.ReadInt();
	}
}
