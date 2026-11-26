using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum BreakableDropType
{
	[ProtoEnum(Name = "BREAKABLE_NONE")]
	BreakableNone,
	[ProtoEnum(Name = "BREAKABLE_GOOD")]
	BreakableGood,
	[ProtoEnum(Name = "BREAKABLE_BAD")]
	BreakableBad
}
