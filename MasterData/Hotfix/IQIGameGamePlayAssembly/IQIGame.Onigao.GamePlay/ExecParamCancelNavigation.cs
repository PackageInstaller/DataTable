using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamCancelNavigation : BaseServiceExecConfig, ISerializeByteBuf
{
	public DynCfgKey tagOrMcid;

	public bool isTriggerService;

	public bool isTeleportToFinalDestination;

	public override ServiceExecutionType execType => ServiceExecutionType.CancelNavigation;

	public void Serialize(ByteBuf _buf)
	{
		tagOrMcid.Serialize(_buf);
		_buf.WriteBool(isTriggerService);
		_buf.WriteBool(isTeleportToFinalDestination);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		tagOrMcid = default;
		tagOrMcid = tagOrMcid.Deserialize(_buf);
		isTriggerService = _buf.ReadBool();
		isTeleportToFinalDestination = _buf.ReadBool();
	}
}
