using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum DelegateUnlockType
{
	[OriginalName("DelegateUnlockType_None")]
	DelegateUnlockType_None,
	[OriginalName("DelegateUnlockType_PlayerLevel")]
	DelegateUnlockType_PlayerLevel,
	[OriginalName("DelegateUnlockType_PrestigeLevel")]
	DelegateUnlockType_PrestigeLevel,
	[OriginalName("DelegateUnlockType_DailyRiftSection")]
	DelegateUnlockType_DailyRiftSection,
	[OriginalName("DelegateUnlockType_DailySecretSection")]
	DelegateUnlockType_DailySecretSection,
	[OriginalName("DelegateUnlockType_DailyWayPointEventFortuitous")]
	DelegateUnlockType_DailyWayPointEventFortuitous,
	[OriginalName("DelegateUnlockType_DailyDeletegate")]
	DelegateUnlockType_DailyDeletegate,
	[OriginalName("DelegateUnlockType_DailyArena")]
	DelegateUnlockType_DailyArena,
	[OriginalName("DelegateUnlockType_DailyEnergy")]
	DelegateUnlockType_DailyEnergy,
	[OriginalName("DelegateUnlockType_MissionComplete")]
	DelegateUnlockType_MissionComplete,
	[OriginalName("DelegateUnlockType_PlayerLevelPeriod")]
	DelegateUnlockType_PlayerLevelPeriod,
	[OriginalName("DelegateUnlockType_BattleAchievementComplete")]
	DelegateUnlockType_BattleAchievementComplete,
	[OriginalName("DelegateUnlockType_CompleteWayPointEvent")]
	DelegateUnlockType_CompleteWayPointEvent,
	[OriginalName("DelegateUnlockType_CompleteRiftSection")]
	DelegateUnlockType_CompleteRiftSection,
	[OriginalName("DelegateUnlockType_ChasmInfoOpenClose")]
	DelegateUnlockType_ChasmInfoOpenClose,
	[OriginalName("DelegateUnlockType_ChasmInfoOpenOnly")]
	DelegateUnlockType_ChasmInfoOpenOnly,
	[OriginalName("DelegateUnlockType_JiuRuTowerComplete")]
	DelegateUnlockType_JiuRuTowerComplete,
	[OriginalName("DelegateUnlockType_OperationalActivityOpen")]
	DelegateUnlockType_OperationalActivityOpen,
	[OriginalName("DelegateUnlockType_UseItem")]
	DelegateUnlockType_UseItem
}
