using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenPVPCardGroupType
{
	[OriginalName("SouShenPVPCardGroupType_Unknow")]
	SouShenPVPCardGroupType_Unknow,
	[OriginalName("SouShenPVPCardGroupType_PreDefined")]
	SouShenPVPCardGroupType_PreDefined,
	[OriginalName("SouShenPVPCardGroupType_PVECardGroup")]
	SouShenPVPCardGroupType_PVECardGroup
}
