using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MultiCampaignStatus
{
	[ProtoEnum(Name = "MCST_NONE")]
	McstNone,
	[ProtoEnum(Name = "MCST_QUIT")]
	McstQuit,
	[ProtoEnum(Name = "MCST_READY")]
	McstReady,
	[ProtoEnum(Name = "MCST_START")]
	McstStart,
	[ProtoEnum(Name = "MCST_WIN")]
	McstWin,
	[ProtoEnum(Name = "MCST_LOSE")]
	McstLose,
	[ProtoEnum(Name = "MCST_FINISH_QUIT")]
	McstFinishQuit
}
