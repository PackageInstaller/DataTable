using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum TeamV2MatchState
{
	[ProtoEnum(Name = "T2MS_NONE")]
	T2msNone,
	[ProtoEnum(Name = "T2MS_MATCHING")]
	T2msMatching,
	[ProtoEnum(Name = "T2MS_SUCCESS")]
	T2msSuccess
}
