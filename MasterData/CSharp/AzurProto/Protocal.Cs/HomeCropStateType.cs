using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum HomeCropStateType
{
	[ProtoEnum(Name = "HCST_NONE")]
	HcstNone,
	[ProtoEnum(Name = "HCST_SEED")]
	HcstSeed,
	[ProtoEnum(Name = "HCST_GROW1")]
	HcstGrow1,
	[ProtoEnum(Name = "HCST_GROW2")]
	HcstGrow2,
	[ProtoEnum(Name = "HCST_HARVEST")]
	HcstHarvest
}
