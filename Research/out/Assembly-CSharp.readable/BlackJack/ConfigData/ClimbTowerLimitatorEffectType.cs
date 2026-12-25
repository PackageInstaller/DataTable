using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ClimbTowerLimitatorEffectType
{
	[OriginalName("ClimbTowerLimitatorEffectType_Unknow")]
	ClimbTowerLimitatorEffectType_Unknow,
	[OriginalName("ClimbTowerLimitatorEffectType_Enemy")]
	ClimbTowerLimitatorEffectType_Enemy,
	[OriginalName("ClimbTowerLimitatorEffectType_Our")]
	ClimbTowerLimitatorEffectType_Our,
	[OriginalName("ClimbTowerLimitatorEffectType_Both")]
	ClimbTowerLimitatorEffectType_Both
}
