using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamEnableServiceUnit : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public bool enable;

	public int service;

	public int serviceUnitIndex;

	public override ServiceExecutionType execType => ServiceExecutionType.EnableServiceUnit;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteBool(enable);
		_buf.WriteInt(service);
		_buf.WriteInt(serviceUnitIndex);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		enable = _buf.ReadBool();
		service = _buf.ReadInt();
		serviceUnitIndex = _buf.ReadInt();
	}
}
