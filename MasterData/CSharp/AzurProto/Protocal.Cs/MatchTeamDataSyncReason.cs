using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum MatchTeamDataSyncReason
{
	[ProtoEnum(Name = "MTDSR_NONE")]
	MtdsrNone,
	[ProtoEnum(Name = "MTDSR_LOGIN")]
	MtdsrLogin
}
