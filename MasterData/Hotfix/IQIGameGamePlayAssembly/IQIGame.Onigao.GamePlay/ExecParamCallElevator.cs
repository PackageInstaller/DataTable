using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCallElevator : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int type;

	public int param;

	public override ServiceExecutionType execType => ServiceExecutionType.CallElevator;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(type);
		_buf.WriteInt(param);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		type = _buf.ReadInt();
		param = _buf.ReadInt();
	}
}
