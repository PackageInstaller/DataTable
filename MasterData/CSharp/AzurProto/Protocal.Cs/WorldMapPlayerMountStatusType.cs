using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapPlayerMountStatusType
{
	[ProtoEnum(Name = "WMPMST_DEFAULT")]
	WmpmstDefault,
	[ProtoEnum(Name = "WMPMST_GROUND")]
	WmpmstGround,
	[ProtoEnum(Name = "WMPMST_FLY")]
	WmpmstFly,
	[ProtoEnum(Name = "WMPMST_WATER_SURFACE")]
	WmpmstWaterSurface,
	[ProtoEnum(Name = "WMPMST_WATER_UNDER")]
	WmpmstWaterUnder,
	[ProtoEnum(Name = "WMPMST_GLIDE")]
	WmpmstGlide,
	[ProtoEnum(Name = "WMPMST_HOOKFLY")]
	WmpmstHookfly,
	[ProtoEnum(Name = "WMPMST_COUNT")]
	WmpmstCount
}
