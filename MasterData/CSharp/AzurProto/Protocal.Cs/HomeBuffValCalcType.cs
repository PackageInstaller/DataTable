using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeBuffValCalcType
{
	[ProtoEnum(Name = "HBVCT_Uncalc")]
	HBVCTUncalc = 0,
	[ProtoEnum(Name = "HBVCT_OUTVAL")]
	HbvctOutval = 2,
	[ProtoEnum(Name = "HBVCT_ADD")]
	HbvctAdd = 3,
	[ProtoEnum(Name = "HBVCT_MAX")]
	HbvctMax = 4,
	[ProtoEnum(Name = "HBVCT_ADDMUL")]
	HbvctAddmul = 5,
	[ProtoEnum(Name = "HBVCT_SUBMUL")]
	HbvctSubmul = 6,
	[ProtoEnum(Name = "HBVCT_MIN")]
	HbvctMin = 7,
	[ProtoEnum(Name = "HBVCT_UNION")]
	HbvctUnion = 8,
	[ProtoEnum(Name = "HBVCT_PRIORITY")]
	HbvctPriority = 9
}
