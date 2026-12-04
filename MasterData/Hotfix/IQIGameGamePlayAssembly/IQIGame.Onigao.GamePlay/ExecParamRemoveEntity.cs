using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamRemoveEntity : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public override ServiceExecutionType execType => ServiceExecutionType.RemoveEntity;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
	}
}
