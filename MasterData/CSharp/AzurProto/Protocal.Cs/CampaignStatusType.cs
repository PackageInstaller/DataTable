using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum CampaignStatusType
{
	[ProtoEnum(Name = "CST_NONE")]
	CstNone,
	[ProtoEnum(Name = "CST_QUIT")]
	CstQuit,
	[ProtoEnum(Name = "CST_START")]
	CstStart,
	[ProtoEnum(Name = "CST_WIN")]
	CstWin,
	[ProtoEnum(Name = "CST_LOSE")]
	CstLose,
	[ProtoEnum(Name = "CST_FINISH_QUIT")]
	CstFinishQuit,
	[ProtoEnum(Name = "CST_LOSE_QUIT")]
	CstLoseQuit,
	[ProtoEnum(Name = "CST_PAUSE_QUIT")]
	CstPauseQuit
}
