using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ZocType
{
	[OriginalName("ZocType_None")]
	ZocType_None,
	[OriginalName("ZocType_CostMoreMovePoint")]
	ZocType_CostMoreMovePoint,
	[OriginalName("ZocType_CostNoMovePoint")]
	ZocType_CostNoMovePoint,
	[OriginalName("ZocType_BanCreateFacilityAndGround")]
	ZocType_BanCreateFacilityAndGround
}
