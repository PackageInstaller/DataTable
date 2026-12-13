using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerTreasureCardType
{
	[OriginalName("ClimbTowerTreasureCardType_Unknow")]
	ClimbTowerTreasureCardType_Unknow,
	[OriginalName("ClimbTowerTreasureCardType_Buff")]
	ClimbTowerTreasureCardType_Buff,
	[OriginalName("ClimbTowerTreasureCardType_AddSkill")]
	ClimbTowerTreasureCardType_AddSkill,
	[OriginalName("ClimbTowerTreasureCardType_StarUp")]
	ClimbTowerTreasureCardType_StarUp,
	[OriginalName("ClimbTowerTreasureCardType_ReplaceSkill")]
	ClimbTowerTreasureCardType_ReplaceSkill,
	[OriginalName("ClimbTowerTreasureCardType_AddPassiveSkill")]
	ClimbTowerTreasureCardType_AddPassiveSkill,
	[OriginalName("ClimbTowerTreasureCardType_ReplacePassiveSkill")]
	ClimbTowerTreasureCardType_ReplacePassiveSkill
}
