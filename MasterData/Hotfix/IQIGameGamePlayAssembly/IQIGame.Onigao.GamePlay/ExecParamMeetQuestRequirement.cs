using IQIGame.Onigao.Framework.Serialization;
using IQIGame.Onigao.Logic;

namespace IQIGame.Onigao.GamePlay;

[SerializableGroup(SerializableGroup.LevelModuleConfig)]
public class ExecParamMeetQuestRequirement : BaseServiceExecConfig, ISerializeByteBuf
{
	public int questCid;

	public override ServiceExecutionType execType => ServiceExecutionType.MeetQuestRequirement;

	public void Serialize(ByteBuf _buf)
	{
		_buf.WriteInt(questCid);
	}

	public void DeSerialize(ByteBuf _buf)
	{
		questCid = _buf.ReadInt();
	}
}
