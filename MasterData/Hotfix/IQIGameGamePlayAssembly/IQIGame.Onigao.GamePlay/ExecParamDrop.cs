using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamDrop : BaseServiceExecConfig, ISerializeByteBuf
{
	public int cid;

	public bool isOneTime;

	public DynCfgKey tagOrMcid;

	public override ServiceExecutionType execType => ServiceExecutionType.Drop;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(cid);
		_buf.WriteBool(isOneTime);
		tagOrMcid.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		cid = _buf.ReadInt();
		isOneTime = _buf.ReadBool();
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
	}
}
