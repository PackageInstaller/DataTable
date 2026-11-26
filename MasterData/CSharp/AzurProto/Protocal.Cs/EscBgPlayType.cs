using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EscBgPlayType
{
	[ProtoEnum(Name = "EscBgPlayType_Invalid")]
	EscBgPlayTypeInvalid,
	[ProtoEnum(Name = "EscBgPlayType_Cycle")]
	EscBgPlayTypeCycle,
	[ProtoEnum(Name = "EscBgPlayType_Random")]
	EscBgPlayTypeRandom,
	[ProtoEnum(Name = "EscBgPlayType_Max")]
	EscBgPlayTypeMax
}
