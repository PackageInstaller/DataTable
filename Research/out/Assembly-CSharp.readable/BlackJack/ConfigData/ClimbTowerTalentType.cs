using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerTalentType
{
	[OriginalName("ClimbTowerTalentType_Unknow")]
	ClimbTowerTalentType_Unknow,
	[OriginalName("ClimbTowerTalentType_InitCurrency")]
	ClimbTowerTalentType_InitCurrency,
	[OriginalName("ClimbTowerTalentType_Trigger")]
	ClimbTowerTalentType_Trigger,
	[OriginalName("ClimbTowerTalentType_UnlockTreasureCard")]
	ClimbTowerTalentType_UnlockTreasureCard,
	[OriginalName("ClimbTowerTalentType_AddTreasureCardDropRefreshCount")]
	ClimbTowerTalentType_AddTreasureCardDropRefreshCount
}
