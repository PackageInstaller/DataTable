using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamMarkAsTheLatestCheckPoint : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public override ServiceExecutionType execType => ServiceExecutionType.MarkAsTheLatestCheckPoint;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
	}
}
