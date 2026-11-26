using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapCropStatusType
{
	[ProtoEnum(Name = "WMCST_SEED")]
	WmcstSeed,
	[ProtoEnum(Name = "WMCST_GROW")]
	WmcstGrow,
	[ProtoEnum(Name = "WMCST_PRE_HARVEST")]
	WmcstPreHarvest,
	[ProtoEnum(Name = "WMCST_HARVEST")]
	WmcstHarvest
}
