using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum XiyouFacultyType
{
	[OriginalName("XiyouFacultyType_None")]
	XiyouFacultyType_None,
	[OriginalName("XiyouFacultyType_UnlockXiyouMonsterRefiner")]
	XiyouFacultyType_UnlockXiyouMonsterRefiner,
	[OriginalName("XiyouFacultyType_UnlockStoreBuyPermissionForCardPack")]
	XiyouFacultyType_UnlockStoreBuyPermissionForCardPack,
	[OriginalName("XiyouFacultyType_GetCurrency")]
	XiyouFacultyType_GetCurrency,
	[OriginalName("XiyouFacultyType_UnlockInitRelic")]
	XiyouFacultyType_UnlockInitRelic,
	[OriginalName("XiyouFacultyType_AddStoreBuyCountForSpecialCard")]
	XiyouFacultyType_AddStoreBuyCountForSpecialCard,
	[OriginalName("XiyouFacultyType_GetPackCoin")]
	XiyouFacultyType_GetPackCoin
}
