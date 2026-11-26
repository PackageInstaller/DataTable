using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum GMMaskType
{
	[ProtoEnum(Name = "GMMaskType_NoCD")]
	GMMaskTypeNoCD,
	[ProtoEnum(Name = "GMMaskType_NoDmg")]
	GMMaskTypeNoDmg,
	[ProtoEnum(Name = "GMMaskType_DebugInfo")]
	GMMaskTypeDebugInfo,
	[ProtoEnum(Name = "GMMaskType_Wudi")]
	GMMaskTypeWudi,
	[ProtoEnum(Name = "GMMaskType_Dali")]
	GMMaskTypeDali,
	[ProtoEnum(Name = "GMMaskType_NoSPCost")]
	GMMaskTypeNoSPCost,
	[ProtoEnum(Name = "GMMaskType_Xueren")]
	GMMaskTypeXueren
}
