using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamAddBuffStack : BaseServiceExecConfig, ISerializeByteBuf
{
	public int hostType;

	public int buffCid;

	public int addStack;

	public DynCfgKey tagOrMcid;

	public override ServiceExecutionType execType => ServiceExecutionType.AddBuffStack;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(hostType);
		_buf.WriteInt(buffCid);
		_buf.WriteInt(addStack);
		tagOrMcid.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		hostType = _buf.ReadInt();
		buffCid = _buf.ReadInt();
		addStack = _buf.ReadInt();
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
	}
}
