using System.Collections.Generic;
using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamSetObstacleActivation : BaseServiceExecConfig, ISerializeByteBuf
{
	public IReadOnlyList<DynCfgKey> tagOrMcid;

	public bool isObstacleActive;

	public override ServiceExecutionType execType => ServiceExecutionType.SetObstacleActivation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.SerializeList(_buf);
		_buf.WriteBool(isObstacleActive);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = null;
		tagOrMcid = tagOrMcid.DeserializeList(_buf);
		isObstacleActive = _buf.ReadBool();
	}
}
