using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum ConditionType
{
	[OriginalName("ConditionType_Unknow")]
	ConditionType_Unknow = 0,
	[OriginalName("ConditionType_Mession")]
	ConditionType_Mession = 1,
	[OriginalName("ConditionType_Scenario")]
	ConditionType_Scenario = 2,
	[OriginalName("ConditionType_Rift")]
	ConditionType_Rift = 3,
	[OriginalName("ConditionType_OwnCharacter")]
	ConditionType_OwnCharacter = 4,
	[OriginalName("ConditionType_CampDialog")]
	ConditionType_CampDialog = 5,
	[OriginalName("ConditionType_PlayerLevel")]
	ConditionType_PlayerLevel = 6,
	[OriginalName("ConditionType_CharacterLevel")]
	ConditionType_CharacterLevel = 7,
	[OriginalName("ConditionType_Complete")]
	ConditionType_Complete = 8,
	[OriginalName("ConditionType_DurationTime")]
	ConditionType_DurationTime = 9,
	[OriginalName("ConditionType_Achievement")]
	ConditionType_Achievement = 10,
	[OriginalName("ConditionType_TimeDaily")]
	ConditionType_TimeDaily = 11,
	[OriginalName("ConditionType_CliqueMission")]
	ConditionType_CliqueMission = 12,
	[OriginalName("ConditionType_EventWithLastSelectIndex")]
	ConditionType_EventWithLastSelectIndex = 13,
	[OriginalName("ConditionType_EventCompleteSequence")]
	ConditionType_EventCompleteSequence = 101,
	[OriginalName("ConditionType_RiftChapterGotStarCount")]
	ConditionType_RiftChapterGotStarCount = 151,
	[OriginalName("ConditionType_ChasmGlobalEvent")]
	ConditionType_ChasmGlobalEvent = 152,
	[OriginalName("ConditionType_UnrealSeaLevelComplete")]
	ConditionType_UnrealSeaLevelComplete = 153,
	[OriginalName("ConditionType_Skin")]
	ConditionType_Skin = 154,
	[OriginalName("ConditionType_BuildingLevel")]
	ConditionType_BuildingLevel = 155,
	[OriginalName("ConditionType_FlowerPoolPreNode")]
	ConditionType_FlowerPoolPreNode = 156,
	[OriginalName("ConditionType_HomeTravelCityLevel")]
	ConditionType_HomeTravelCityLevel = 157,
	[OriginalName("ConditionType_BaoQingTianCaseCompleted")]
	ConditionType_BaoQingTianCaseCompleted = 159,
	[OriginalName("ConditionType_AbysslChallengeDamageStage")]
	ConditionType_AbysslChallengeDamageStage = 160,
	[OriginalName("ConditionType_SwordCompetitionPointCompleted")]
	ConditionType_SwordCompetitionPointCompleted = 161,
	[OriginalName("ConditionType_IsUserGuideStepComplete")]
	ConditionType_IsUserGuideStepComplete = 162,
	[OriginalName("ConditionType_SBSectOrganSurgeryGrasp")]
	ConditionType_SBSectOrganSurgeryGrasp = 163,
	[OriginalName("ConditionType_OperationalActivity")]
	ConditionType_OperationalActivity = 164,
	[OriginalName("ConditionType_SBSectReputationLevel")]
	ConditionType_SBSectReputationLevel = 165,
	[OriginalName("ConditionType_SouShenExploreEventCompleted")]
	ConditionType_SouShenExploreEventCompleted = 166,
	[OriginalName("ConditionType_CharacterStar")]
	ConditionType_CharacterStar = 167,
	[OriginalName("ConditionType_UnrealSeaLineSectionCompleted")]
	ConditionType_UnrealSeaLineSectionCompleted = 168,
	[OriginalName("ConditionType_JiuruTownBattleInLevel")]
	ConditionType_JiuruTownBattleInLevel = 169,
	[OriginalName("ConditionType_CliqueChallengeNormalBattleInLevel")]
	ConditionType_CliqueChallengeNormalBattleInLevel = 170,
	[OriginalName("ConditionType_FaBaoChallengeLevelComplete")]
	ConditionType_FaBaoChallengeLevelComplete = 171,
	[OriginalName("ConditionType_CliqueChallengeNormalLevelFinish")]
	ConditionType_CliqueChallengeNormalLevelFinish = 172,
	[OriginalName("ConditionType_FaBaoReachLevel")]
	ConditionType_FaBaoReachLevel = 173,
	[OriginalName("ConditionType_OperationalActivityOpenDays")]
	ConditionType_OperationalActivityOpenDays = 174,
	[OriginalName("ConditionType_CliqueChallengeChallengeLevelFinish")]
	ConditionType_CliqueChallengeChallengeLevelFinish = 175,
	[OriginalName("ConditionType_AbysslChallengeNormalDamage")]
	ConditionType_AbysslChallengeNormalDamage = 176,
	[OriginalName("ConditionType_BuddaUnlock")]
	ConditionType_BuddaUnlock = 177,
	[OriginalName("ConditionType_GDTribulationTimeUnlock")]
	ConditionType_GDTribulationTimeUnlock = 178,
	[OriginalName("ConditionType_GDTribulationLevelCompleted")]
	ConditionType_GDTribulationLevelCompleted = 179,
	[OriginalName("ConditionType_AddNewItem")]
	ConditionType_AddNewItem = 180,
	[OriginalName("ConditionType_MonthCardValid")]
	ConditionType_MonthCardValid = 181,
	[OriginalName("ConditionType_CondOrCombine")]
	ConditionType_CondOrCombine = 999,
	[OriginalName("ConditionType_UnrealSeaAnniseraryActionCompleted")]
	ConditionType_UnrealSeaAnniseraryActionCompleted = 182,
	[OriginalName("ConditionType_URLBoxVersionUnlock")]
	ConditionType_URLBoxVersionUnlock = 183,
	[OriginalName("ConditionType_HomeBGMUnlock")]
	ConditionType_HomeBGMUnlock = 184,
	[OriginalName("ConditionType_BagHaveItem")]
	ConditionType_BagHaveItem = 185,
	[OriginalName("ConditionType_TaiWuXiShuaiMasterNodePass")]
	ConditionType_TaiWuXiShuaiMasterNodePass = 186,
	[OriginalName("ConditionType_TaiWuXiShuaiGetHandbook")]
	ConditionType_TaiWuXiShuaiGetHandbook = 187
}
