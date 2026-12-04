using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamPlayOrStopEntityEffect : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public int effectCid;

	public int bindPointCid;

	public bool isAdd;

	public override ServiceExecutionType execType => ServiceExecutionType.PlayOrStopEntityEffect;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteInt(effectCid);
		_buf.WriteInt(bindPointCid);
		_buf.WriteBool(isAdd);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		effectCid = _buf.ReadInt();
		bindPointCid = _buf.ReadInt();
		isAdd = _buf.ReadBool();
	}
}
