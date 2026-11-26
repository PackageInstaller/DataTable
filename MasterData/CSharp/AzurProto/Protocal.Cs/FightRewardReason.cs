using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FightRewardReason
{
	[ProtoEnum(Name = "FRR_Kill")]
	FRRKill,
	[ProtoEnum(Name = "FRR_Catch")]
	FRRCatch
}
