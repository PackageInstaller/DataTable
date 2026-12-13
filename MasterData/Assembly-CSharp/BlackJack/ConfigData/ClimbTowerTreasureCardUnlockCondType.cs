using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerTreasureCardUnlockCondType
{
	[OriginalName("ClimbTowerTreasureCardUnlockCondType_None")]
	ClimbTowerTreasureCardUnlockCondType_None,
	[OriginalName("ClimbTowerTreasureCardUnlockCondType_ClimbTowerCompleted")]
	ClimbTowerTreasureCardUnlockCondType_ClimbTowerCompleted,
	[OriginalName("ClimbTowerTreasureCardUnlockCondType_TalentUnlocked")]
	ClimbTowerTreasureCardUnlockCondType_TalentUnlocked
}
