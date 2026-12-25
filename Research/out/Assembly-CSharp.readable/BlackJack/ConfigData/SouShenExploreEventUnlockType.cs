using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum SouShenExploreEventUnlockType
{
	[OriginalName("SouShenExploreEventUnlockType_Unknow")]
	SouShenExploreEventUnlockType_Unknow,
	[OriginalName("SouShenExploreEventUnlockType_PreEvent")]
	SouShenExploreEventUnlockType_PreEvent,
	[OriginalName("SouShenExploreEventUnlockType_HaveCard")]
	SouShenExploreEventUnlockType_HaveCard,
	[OriginalName("SouShenExploreEventUnlockType_CompleteMission")]
	SouShenExploreEventUnlockType_CompleteMission,
	[OriginalName("SouShenExploreEventUnlockType_FixedTime")]
	SouShenExploreEventUnlockType_FixedTime,
	[OriginalName("SouShenExploreEventUnlockType_DayPeriod")]
	SouShenExploreEventUnlockType_DayPeriod
}
