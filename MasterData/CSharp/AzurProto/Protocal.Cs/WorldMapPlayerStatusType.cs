using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapPlayerStatusType
{
	[ProtoEnum(Name = "WMPST_NORMAL")]
	WmpstNormal,
	[ProtoEnum(Name = "WMPST_MOUNT")]
	WmpstMount,
	[ProtoEnum(Name = "WMPST_FISH")]
	WmpstFish,
	[ProtoEnum(Name = "WMPST_ACTION")]
	WmpstAction,
	[ProtoEnum(Name = "WMPST_HOME")]
	WmpstHome,
	[ProtoEnum(Name = "WMPST_SIGHTSEE")]
	WmpstSightsee,
	[ProtoEnum(Name = "WMPST_COUNT")]
	WmpstCount
}
