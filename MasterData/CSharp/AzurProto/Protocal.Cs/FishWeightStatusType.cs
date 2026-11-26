using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum FishWeightStatusType
{
	[ProtoEnum(Name = "FWST_NORMAL")]
	FwstNormal,
	[ProtoEnum(Name = "FWST_MAX")]
	FwstMax,
	[ProtoEnum(Name = "FWST_MIN")]
	FwstMin,
	[ProtoEnum(Name = "FWST_NEW")]
	FwstNew
}
