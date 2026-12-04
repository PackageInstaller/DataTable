using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamAddHp : BaseServiceExecConfig, ISerializeByteBuf
{
	public int targetType;

	public int addType;

	public int addValue;

	public bool isPlayHit;

	public override ServiceExecutionType execType => ServiceExecutionType.AddHp;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(targetType);
		_buf.WriteInt(addType);
		_buf.WriteInt(addValue);
		_buf.WriteBool(isPlayHit);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		targetType = _buf.ReadInt();
		addType = _buf.ReadInt();
		addValue = _buf.ReadInt();
		isPlayHit = _buf.ReadBool();
	}
}
