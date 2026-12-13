using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenSelectCardPoolType
{
	[OriginalName("SouShenSelectCardPoolType_Unknow")]
	SouShenSelectCardPoolType_Unknow,
	[OriginalName("SouShenSelectCardPoolType_Normal")]
	SouShenSelectCardPoolType_Normal,
	[OriginalName("SouShenSelectCardPoolType_Activity")]
	SouShenSelectCardPoolType_Activity
}
