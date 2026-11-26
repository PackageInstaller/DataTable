using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract(Name = "KIBO_DUEL_ARENA_PVP_ENTER_TYPE")]
public enum KiboDuelArenaPvpEnterType
{
	[ProtoEnum(Name = "NORMAL")]
	Normal,
	[ProtoEnum(Name = "INVITE")]
	Invite,
	[ProtoEnum(Name = "MATCH")]
	Match,
	[ProtoEnum(Name = "COMPETITION")]
	Competition
}
