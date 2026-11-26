using ProtoBuf;

namespace Protocal.Cs;

[ProtoContract]
public enum WorldMapBuildStatusType
{
	[ProtoEnum(Name = "WMBST_NORMAL")]
	WmbstNormal = 1,
	[ProtoEnum(Name = "WMBST_BUILDING")]
	WmbstBuilding,
	[ProtoEnum(Name = "WMBST_UPGRADING")]
	WmbstUpgrading,
	[ProtoEnum(Name = "WMBST_PRODUCT")]
	WmbstProduct
}
