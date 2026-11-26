using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum StaminaBoxCountType
{
	[ProtoEnum(Name = "SBCT_INFINITE")]
	SbctInfinite = 1,
	[ProtoEnum(Name = "SBCT_DAILY")]
	SbctDaily,
	[ProtoEnum(Name = "SBCT_WEEKLY")]
	SbctWeekly
}
