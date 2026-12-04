using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeLevelParams : BaseServiceExecConfig, ISerializeByteBuf
{
	public int type;

	public int key;

	public int value;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeLevelParams;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteInt(key);
		_buf.WriteInt(value);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		key = _buf.ReadInt();
		value = _buf.ReadInt();
	}
}
