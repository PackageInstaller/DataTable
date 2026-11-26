using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum DynamicObjSourceType
{
	[ProtoEnum(Name = "DOST_UNKNOWN")]
	DostUnknown,
	[ProtoEnum(Name = "DOST_WORLD")]
	DostWorld,
	[ProtoEnum(Name = "DOST_MASS_KIBO")]
	DostMassKibo,
	[ProtoEnum(Name = "DOST_WORLD_REFRESH")]
	DostWorldRefresh,
	[ProtoEnum(Name = "DOST_MASS_KIBO_CIRCLE")]
	DostMassKiboCircle
}
