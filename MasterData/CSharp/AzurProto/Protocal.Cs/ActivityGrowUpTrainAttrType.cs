using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum ActivityGrowUpTrainAttrType
{
	[ProtoEnum(Name = "ATTR_STRENGTH")]
	AttrStrength = 101,
	[ProtoEnum(Name = "ATTR_BODY")]
	AttrBody = 102,
	[ProtoEnum(Name = "ATTR_REALIZE")]
	AttrRealize = 103,
	[ProtoEnum(Name = "ATTR_WAKAN")]
	AttrWakan = 104,
	[ProtoEnum(Name = "ATTR_STRENGTH_Q")]
	AttrStrengthQ = 201,
	[ProtoEnum(Name = "ATTR_BODY_Q")]
	AttrBodyQ = 202,
	[ProtoEnum(Name = "ATTR_REALIZE_Q")]
	AttrRealizeQ = 203,
	[ProtoEnum(Name = "ATTR_WAKAN_Q")]
	AttrWakanQ = 204
}
