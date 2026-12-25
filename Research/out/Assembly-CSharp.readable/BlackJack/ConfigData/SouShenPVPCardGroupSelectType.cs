using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenPVPCardGroupSelectType
{
	[OriginalName("SouShenPVPCardGroupSelectType_Unknow")]
	SouShenPVPCardGroupSelectType_Unknow,
	[OriginalName("SouShenPVPCardGroupSelectType_ServerSelectPreCardGroup")]
	SouShenPVPCardGroupSelectType_ServerSelectPreCardGroup,
	[OriginalName("SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup")]
	SouShenPVPCardGroupSelectType_ClientSelectPVECardGroup,
	[OriginalName("SouShenPVPCardGroupSelectType_ClientSelectPreCardGroup")]
	SouShenPVPCardGroupSelectType_ClientSelectPreCardGroup
}
