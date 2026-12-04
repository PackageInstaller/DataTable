using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamLeaveLevel : BaseServiceExecConfig, ISerializeByteBuf
{
	public int outRegionCid;

	public int outPortalMcid;

	public override ServiceExecutionType execType => ServiceExecutionType.LeaveLevel;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(outRegionCid);
		_buf.WriteInt(outPortalMcid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		outRegionCid = _buf.ReadInt();
		outPortalMcid = _buf.ReadInt();
	}
}
