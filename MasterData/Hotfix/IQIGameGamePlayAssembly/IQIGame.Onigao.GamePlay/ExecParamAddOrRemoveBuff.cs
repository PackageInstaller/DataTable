using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamAddOrRemoveBuff : BaseServiceExecConfig, ISerializeByteBuf
{
	public int hostType;

	public int opType;

	public DynCfgKey tagOrMcid;

	public List<int> buffs;

	public override ServiceExecutionType execType => ServiceExecutionType.AddOrRemoveBuff;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(hostType);
		_buf.WriteInt(opType);
		tagOrMcid.Serialize(_buf);
		_buf.SerializeListInt(buffs);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		hostType = _buf.ReadInt();
		opType = _buf.ReadInt();
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		buffs = _buf.DeSerializeListInt();
	}
}
