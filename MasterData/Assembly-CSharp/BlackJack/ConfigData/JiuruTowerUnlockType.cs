using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum JiuruTowerUnlockType
{
	[OriginalName("JiuruTowerUnlockType_None")]
	JiuruTowerUnlockType_None,
	[OriginalName("JiuruTowerUnlockType_MainTowerPass")]
	JiuruTowerUnlockType_MainTowerPass,
	[OriginalName("JiuruTowerUnlockType_PropertyTowerTotalPass")]
	JiuruTowerUnlockType_PropertyTowerTotalPass
}
