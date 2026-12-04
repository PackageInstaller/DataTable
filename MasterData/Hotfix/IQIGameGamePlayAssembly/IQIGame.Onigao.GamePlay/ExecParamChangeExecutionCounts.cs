using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamChangeExecutionCounts : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public int type;

	public int index;

	public int value;

	public override ServiceExecutionType execType => ServiceExecutionType.ChangeExecutionCounts;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
		_buf.WriteInt(type);
		_buf.WriteInt(index);
		_buf.WriteInt(value);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
		type = _buf.ReadInt();
		index = _buf.ReadInt();
		value = _buf.ReadInt();
	}
}
