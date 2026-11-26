using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapItemState
{
	[ProtoEnum(Name = "WMIS_SHOW")]
	WmisShow = 0,
	[ProtoEnum(Name = "WMIS_HIDE")]
	WmisHide = 1,
	[ProtoEnum(Name = "WMIS_HOME_BUILD_LVUP")]
	WmisHomeBuildLvup = 110
}
