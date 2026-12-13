using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum LockedGameFunction
{
	[OriginalName("LockedGameFunction_Unknow")]
	LockedGameFunction_Unknow,
	[OriginalName("LockedGameFunction_SectionLock")]
	LockedGameFunction_SectionLock,
	[OriginalName("LockedGameFunction_ItemLock")]
	LockedGameFunction_ItemLock,
	[OriginalName("LockedGameFunction_CharacterListStarLock")]
	LockedGameFunction_CharacterListStarLock,
	[OriginalName("LockedGameFunction_CharacterLock")]
	LockedGameFunction_CharacterLock,
	[OriginalName("LockedGameFunction_MountainRiverMission")]
	LockedGameFunction_MountainRiverMission,
	[OriginalName("LockedGameFunction_Shop")]
	LockedGameFunction_Shop,
	[OriginalName("LockedGameFunction_SelectCard")]
	LockedGameFunction_SelectCard,
	[OriginalName("LockedGameFunction_MissionLock")]
	LockedGameFunction_MissionLock,
	[OriginalName("LockedGameFunction_OperationalActivity")]
	LockedGameFunction_OperationalActivity,
	[OriginalName("LockedGameFunction_BattleSceneVerify")]
	LockedGameFunction_BattleSceneVerify,
	[OriginalName("LockedGameFunction_OldRegion")]
	LockedGameFunction_OldRegion,
	[OriginalName("LockedGameFunction_TeamQuitVote")]
	LockedGameFunction_TeamQuitVote,
	[OriginalName("LockedGameFunction_NoviceSpeed")]
	LockedGameFunction_NoviceSpeed
}
