using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum EscBgTabType
{
	[ProtoEnum(Name = "EscBgTabType_Invalid")]
	EscBgTabTypeInvalid,
	[ProtoEnum(Name = "EscBgTabType_Default")]
	EscBgTabTypeDefault,
	[ProtoEnum(Name = "EscBgTabType_Role")]
	EscBgTabTypeRole,
	[ProtoEnum(Name = "EscBgTabType_Plot")]
	EscBgTabTypePlot,
	[ProtoEnum(Name = "EscBgTabType_Max")]
	EscBgTabTypeMax
}
