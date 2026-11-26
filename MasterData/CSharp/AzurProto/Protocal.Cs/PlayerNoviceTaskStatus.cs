using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum PlayerNoviceTaskStatus
{
	[ProtoEnum(Name = "PNTS_ACCEPTED")]
	PntsAccepted,
	[ProtoEnum(Name = "PNTS_FINISHED")]
	PntsFinished,
	[ProtoEnum(Name = "PNTS_REWARD_SENT")]
	PntsRewardSent
}
