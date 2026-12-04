using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamRelationalCalcLevelParams : BaseServiceExecConfig, ISerializeByteBuf
{
	public int type;

	public int writeParamId;

	public int readParamId;

	public override ServiceExecutionType execType => ServiceExecutionType.RelationalCalcLevelParams;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(type);
		_buf.WriteInt(writeParamId);
		_buf.WriteInt(readParamId);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		type = _buf.ReadInt();
		writeParamId = _buf.ReadInt();
		readParamId = _buf.ReadInt();
	}
}
