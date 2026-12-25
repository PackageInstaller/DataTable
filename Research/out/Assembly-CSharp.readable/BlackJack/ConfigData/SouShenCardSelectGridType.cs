using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenCardSelectGridType
{
	[OriginalName("SouShenCardSelectGridType_NoTarget")]
	SouShenCardSelectGridType_NoTarget,
	[OriginalName("SouShenCardSelectGridType_NotFriendly")]
	SouShenCardSelectGridType_NotFriendly,
	[OriginalName("SouShenCardSelectGridType_Friendly")]
	SouShenCardSelectGridType_Friendly,
	[OriginalName("SouShenCardSelectGridType_OpenSpace")]
	SouShenCardSelectGridType_OpenSpace
}
