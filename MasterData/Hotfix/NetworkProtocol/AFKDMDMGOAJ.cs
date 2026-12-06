using Google.Protobuf.Reflection;

public enum AFKDMDMGOAJ
{
	[OriginalName("MSG_NONE")]
	MsgNone = 0,
	[OriginalName("MSG_MIN")]
	MsgMin = 9999,
	[OriginalName("MSG_MAX")]
	MsgMax = 30000,
	[OriginalName("MSG_CS_DevLogin")]
	MsgCsDevLogin = 10000,
	[OriginalName("MSG_CS_Login")]
	MsgCsLogin = 10001,
	[OriginalName("MSG_SC_Login")]
	MsgScLogin = 10002,
	[OriginalName("MSG_SC_Logout")]
	MsgScLogout = 10003,
	[OriginalName("MSG_CS_HeartBeat")]
	MsgCsHeartBeat = 10004,
	[OriginalName("MSG_SC_HeartBeat")]
	MsgScHeartBeat = 10005,
	[OriginalName("MSG_CS_Test")]
	MsgCsTest = 10006,
	[OriginalName("MSG_SC_Test")]
	MsgScTest = 10007,
	[OriginalName("MSG_CS_DevIsLogin")]
	MsgCsDevIsLogin = 10008,
	[OriginalName("MSG_SC_DevIsLogin")]
	MsgScDevIsLogin = 10009,
	[OriginalName("MSG_SC_Sign")]
	MsgScSign = 10010,
	[OriginalName("MSG_CS_TestProtocol")]
	MsgCsTestProtocol = 10050,
	[OriginalName("MSG_SC_TestProtocol")]
	MsgScTestProtocol = 10051,
	[OriginalName("MSG_SC_ServerTimeForceChange")]
	MsgScServerTimeForceChange = 10052,
	[OriginalName("MSG_CS_GmOperation")]
	MsgCsGmOperation = 10054,
	[OriginalName("MSG_CS_DarkZoneGmOperation")]
	MsgCsDarkZoneGmOperation = 10055,
	[OriginalName("MSG_SC_DarkZoneGmOperation")]
	MsgScDarkZoneGmOperation = 10056,
	[OriginalName("MSG_SC_ReLogin")]
	MsgScReLogin = 10100,
	[OriginalName("MSG_SC_LevelUp")]
	MsgScLevelUp = 10101,
	[OriginalName("MSG_SC_Record")]
	MsgScRecord = 10102,
	[OriginalName("MSG_SC_RecordFlagUpdate")]
	MsgScRecordFlagUpdate = 10103,
	[OriginalName("MSG_CS_Sync")]
	MsgCsSync = 10105,
	[OriginalName("MSG_SC_Sync")]
	MsgScSync = 10106,
	[OriginalName("MSG_SC_UserCreated")]
	MsgScUserCreated = 10107,
	[OriginalName("MSG_CS_ModPortraitFrame")]
	MsgCsModPortraitFrame = 10108,
	[OriginalName("MSG_SC_ModPortraitFrame")]
	MsgScModPortraitFrame = 10109,
	[OriginalName("MSG_CS_InitUser")]
	MsgCsInitUser = 10110,
	[OriginalName("MSG_SC_InitUser")]
	MsgScInitUser = 10111,
	[OriginalName("MSG_CS_ModPlayerMotto")]
	MsgCsModPlayerMotto = 10112,
	[OriginalName("MSG_SC_ModPlayerMotto")]
	MsgScModPlayerMotto = 10113,
	[OriginalName("MSG_CS_ModPortrait")]
	MsgCsModPortrait = 10114,
	[OriginalName("MSG_SC_ModPortrait")]
	MsgScModPortrait = 10115,
	[OriginalName("MSG_CS_ModName")]
	MsgCsModName = 10116,
	[OriginalName("MSG_SC_ModName")]
	MsgScModName = 10117,
	[OriginalName("MSG_CS_ModSex")]
	MsgCsModSex = 10118,
	[OriginalName("MSG_SC_ModSex")]
	MsgScModSex = 10119,
	[OriginalName("MSG_CS_ModBirthday")]
	MsgCsModBirthday = 10120,
	[OriginalName("MSG_SC_ModBirthday")]
	MsgScModBirthday = 10121,
	[OriginalName("MSG_CS_ModMetal")]
	MsgCsModMetal = 10122,
	[OriginalName("MSG_SC_ModMetal")]
	MsgScModMetal = 10123,
	[OriginalName("MSG_CS_ModTitle")]
	MsgCsModTitle = 10125,
	[OriginalName("MSG_SC_ModTitle")]
	MsgScModTitle = 10126,
	[OriginalName("MSG_SC_ModAchievementLvs")]
	MsgScModAchievementLvs = 10127,
	[OriginalName("MSG_SC_ModCurrentStage")]
	MsgScModCurrentStage = 10128,
	[OriginalName("MSG_SC_RecordStatisticUpdate")]
	MsgScRecordStatisticUpdate = 10129,
	[OriginalName("MSG_CS_Index")]
	MsgCsIndex = 10130,
	[OriginalName("MSG_SC_Index")]
	MsgScIndex = 10131,
	[OriginalName("MSG_CS_ReadIndex")]
	MsgCsReadIndex = 10132,
	[OriginalName("MSG_SC_AddIndex")]
	MsgScAddIndex = 10133,
	[OriginalName("MSG_SC_ReadIndex")]
	MsgScReadIndex = 10134,
	[OriginalName("MSG_CS_ModBackgroundCard")]
	MsgCsModBackgroundCard = 10135,
	[OriginalName("MSG_SC_ModBackgroundCard")]
	MsgScModBackgroundCard = 10136,
	[OriginalName("MSG_CS_CampFiles")]
	MsgCsCampFiles = 10140,
	[OriginalName("MSG_SC_CampFiles")]
	MsgScCampFiles = 10141,
	[OriginalName("MSG_CS_UnlockCampFile")]
	MsgCsUnlockCampFile = 10142,
	[OriginalName("MSG_SC_UnlockCampFile")]
	MsgScUnlockCampFile = 10143,
	[OriginalName("MSG_CS_CampFileTakeRewards")]
	MsgCsCampFileTakeRewards = 10144,
	[OriginalName("MSG_SC_CampFileTakeRewards")]
	MsgScCampFileTakeRewards = 10145,
	[OriginalName("MSG_CS_CdkRedeem")]
	MsgCsCdkRedeem = 10146,
	[OriginalName("MSG_SC_CdkRedeem")]
	MsgScCdkRedeem = 10147,
	[OriginalName("MSG_SC_MonthCardsUpdate")]
	MsgScMonthCardsUpdate = 10150,
	[OriginalName("MSG_CS_GetPrefaceRecord")]
	MsgCsGetPrefaceRecord = 10151,
	[OriginalName("MSG_SC_GetPrefaceRecord")]
	MsgScGetPrefaceRecord = 10152,
	[OriginalName("MSG_CS_PrefacePass")]
	MsgCsPrefacePass = 10153,
	[OriginalName("MSG_SC_PrefacePass")]
	MsgScPrefacePass = 10154,
	[OriginalName("MSG_CS_ModBirthdayHide")]
	MsgCsModBirthdayHide = 10155,
	[OriginalName("MSG_SC_ModBirthdayHide")]
	MsgScModBirthdayHide = 10156,
	[OriginalName("MSG_CS_CareInfo")]
	MsgCsCareInfo = 10157,
	[OriginalName("MSG_SC_CareInfo")]
	MsgScCareInfo = 10158,
	[OriginalName("MSG_CS_GetCareRewards")]
	MsgCsGetCareRewards = 10159,
	[OriginalName("MSG_SC_GetCareRewards")]
	MsgScGetCareRewards = 10160,
	[OriginalName("MSG_CS_Mails")]
	MsgCsMails = 10200,
	[OriginalName("MSG_SC_Mails")]
	MsgScMails = 10201,
	[OriginalName("MSG_SC_MailAdd")]
	MsgScMailAdd = 10202,
	[OriginalName("MSG_SC_MailUpdate")]
	MsgScMailUpdate = 10203,
	[OriginalName("MSG_CS_MailGetAttachment")]
	MsgCsMailGetAttachment = 10204,
	[OriginalName("MSG_SC_MailGetAttachment")]
	MsgScMailGetAttachment = 10205,
	[OriginalName("MSG_CS_MailGetAttachments")]
	MsgCsMailGetAttachments = 10206,
	[OriginalName("MSG_SC_MailGetAttachments")]
	MsgScMailGetAttachments = 10207,
	[OriginalName("MSG_CS_MailDel")]
	MsgCsMailDel = 10208,
	[OriginalName("MSG_SC_MailDel")]
	MsgScMailDel = 10209,
	[OriginalName("MSG_CS_GroupMailReceive")]
	MsgCsGroupMailReceive = 10210,
	[OriginalName("MSG_SC_GroupMailReceive")]
	MsgScGroupMailReceive = 10211,
	[OriginalName("MSG_CS_MailDetail")]
	MsgCsMailDetail = 10212,
	[OriginalName("MSG_SC_MailDetail")]
	MsgScMailDetail = 10213,
	[OriginalName("MSG_CS_MailFavorite")]
	MsgCsMailFavorite = 10214,
	[OriginalName("MSG_SC_MailFavorite")]
	MsgScMailFavorite = 10215,
	[OriginalName("MSG_CS_StageStart")]
	MsgCsStageStart = 10304,
	[OriginalName("MSG_SC_StageStart")]
	MsgScStageStart = 10305,
	[OriginalName("MSG_CS_StageInto")]
	MsgCsStageInto = 10306,
	[OriginalName("MSG_SC_StageInto")]
	MsgScStageInto = 10307,
	[OriginalName("MSG_CS_StageExit")]
	MsgCsStageExit = 10308,
	[OriginalName("MSG_SC_StageExit")]
	MsgScStageExit = 10309,
	[OriginalName("MSG_CS_StageResult")]
	MsgCsStageResult = 10310,
	[OriginalName("MSG_SC_StageResult")]
	MsgScStageResult = 10311,
	[OriginalName("MSG_CS_StageResultNext")]
	MsgCsStageResultNext = 10312,
	[OriginalName("MSG_SC_StageResultNext")]
	MsgScStageResultNext = 10313,
	[OriginalName("MSG_SC_StageReady")]
	MsgScStageReady = 10316,
	[OriginalName("MSG_CS_StageOp")]
	MsgCsStageOp = 10317,
	[OriginalName("MSG_SC_StageOp")]
	MsgScStageOp = 10318,
	[OriginalName("MSG_SC_StageForceExit")]
	MsgScStageForceExit = 10319,
	[OriginalName("MSG_CS_StageResultConfirm")]
	MsgCsStageResultConfirm = 10323,
	[OriginalName("MSG_SC_StageResultConfirm")]
	MsgScStageResultConfirm = 10324,
	[OriginalName("MSG_CS_GetCurrStage")]
	MsgCsGetCurrStage = 10326,
	[OriginalName("MSG_SC_GetCurrStage")]
	MsgScGetCurrStage = 10327,
	[OriginalName("MSG_CS_StageUsableGuns")]
	MsgCsStageUsableGuns = 10300,
	[OriginalName("MSG_SC_StageUsableGuns")]
	MsgScStageUsableGuns = 10301,
	[OriginalName("MSG_CS_StageAssistantRandom")]
	MsgCsStageAssistantRandom = 10314,
	[OriginalName("MSG_SC_StageAssistantRandom")]
	MsgScStageAssistantRandom = 10315,
	[OriginalName("MSG_CS_StageRecord")]
	MsgCsStageRecord = 10320,
	[OriginalName("MSG_SC_StageRecord")]
	MsgScStageRecord = 10321,
	[OriginalName("MSG_SC_StageRecordUpdate")]
	MsgScStageRecordUpdate = 10322,
	[OriginalName("MSG_CS_ChapterHeroMode")]
	MsgCsChapterHeroMode = 10328,
	[OriginalName("MSG_SC_ChapterHeroMode")]
	MsgScChapterHeroMode = 10329,
	[OriginalName("MSG_CS_Chapters")]
	MsgCsChapters = 10330,
	[OriginalName("MSG_SC_Chapters")]
	MsgScChapters = 10331,
	[OriginalName("MSG_CS_ChapterTakeReward")]
	MsgCsChapterTakeReward = 10334,
	[OriginalName("MSG_SC_ChapterTakeReward")]
	MsgScChapterTakeReward = 10335,
	[OriginalName("MSG_SC_ChapterUpdate")]
	MsgScChapterUpdate = 10336,
	[OriginalName("MSG_CS_Raid")]
	MsgCsRaid = 10337,
	[OriginalName("MSG_SC_Raid")]
	MsgScRaid = 10338,
	[OriginalName("MSG_SC_ChapterRefreshed")]
	MsgScChapterRefreshed = 10341,
	[OriginalName("MSG_SC_ChapterStoryTimesUpdate")]
	MsgScChapterStoryTimesUpdate = 10342,
	[OriginalName("MSG_CS_HeroModeMark")]
	MsgCsHeroModeMark = 10343,
	[OriginalName("MSG_SC_HeroModeMark")]
	MsgScHeroModeMark = 10344,
	[OriginalName("MSG_SC_DifficultStoryRaidDailyRefresh")]
	MsgScDifficultStoryRaidDailyRefresh = 10347,
	[OriginalName("MSG_CS_DifficultStoryRaid")]
	MsgCsDifficultStoryRaid = 10348,
	[OriginalName("MSG_SC_DifficultStoryRaid")]
	MsgScDifficultStoryRaid = 10349,
	[OriginalName("MSG_CS_DifficultStoryTakeReward")]
	MsgCsDifficultStoryTakeReward = 10350,
	[OriginalName("MSG_SC_DifficultStoryTakeReward")]
	MsgScDifficultStoryTakeReward = 10351,
	[OriginalName("MSG_CS_DifficultUnlockStory")]
	MsgCsDifficultUnlockStory = 10352,
	[OriginalName("MSG_SC_DifficultUnlockStory")]
	MsgScDifficultUnlockStory = 10353,
	[OriginalName("MSG_CS_DifficultChapterRaid")]
	MsgCsDifficultChapterRaid = 10354,
	[OriginalName("MSG_SC_DifficultChapterRaid")]
	MsgScDifficultChapterRaid = 10355,
	[OriginalName("MSG_CS_DifficultChapterTakeReward")]
	MsgCsDifficultChapterTakeReward = 10356,
	[OriginalName("MSG_SC_DifficultChapterTakeReward")]
	MsgScDifficultChapterTakeReward = 10357,
	[OriginalName("MSG_CS_DifficultInfo")]
	MsgCsDifficultInfo = 10358,
	[OriginalName("MSG_SC_DifficultInfo")]
	MsgScDifficultInfo = 10359,
	[OriginalName("MSG_CS_DarkZoneExploreRaid")]
	MsgCsDarkZoneExploreRaid = 10360,
	[OriginalName("MSG_SC_DarkZoneExploreRaid")]
	MsgScDarkZoneExploreRaid = 10361,
	[OriginalName("MSG_CS_DarkZoneEndlessRaid")]
	MsgCsDarkZoneEndlessRaid = 10362,
	[OriginalName("MSG_SC_DarkZoneEndlessRaid")]
	MsgScDarkZoneEndlessRaid = 10363,
	[OriginalName("MSG_SC_DarkZoneEndlessModeFinish")]
	MsgScDarkZoneEndlessModeFinish = 10364,
	[OriginalName("MSG_CS_DarkZoneManufacture")]
	MsgCsDarkZoneManufacture = 10365,
	[OriginalName("MSG_SC_DarkZoneManufacture")]
	MsgScDarkZoneManufacture = 10366,
	[OriginalName("MSG_CS_DarkZoneWishDismantle")]
	MsgCsDarkZoneWishDismantle = 10367,
	[OriginalName("MSG_SC_DarkZoneWishDismantle")]
	MsgScDarkZoneWishDismantle = 10368,
	[OriginalName("MSG_CS_DarkZoneWishExp")]
	MsgCsDarkZoneWishExp = 10369,
	[OriginalName("MSG_SC_DarkZoneWishExp")]
	MsgScDarkZoneWishExp = 10370,
	[OriginalName("MSG_CS_DarkZoneLogin")]
	MsgCsDarkZoneLogin = 10371,
	[OriginalName("MSG_SC_DarkZoneLogin")]
	MsgScDarkZoneLogin = 10372,
	[OriginalName("MSG_CS_DarkovItemExchange")]
	MsgCsDarkovItemExchange = 10373,
	[OriginalName("MSG_SC_DarkovItemExchange")]
	MsgScDarkovItemExchange = 10374,
	[OriginalName("MSG_CS_DarkovSortBag")]
	MsgCsDarkovSortBag = 10375,
	[OriginalName("MSG_SC_DarkovSortBag")]
	MsgScDarkovSortBag = 10376,
	[OriginalName("MSG_SC_DarkovItemUpdate")]
	MsgScDarkovItemUpdate = 10377,
	[OriginalName("MSG_CS_DarkovGetQuests")]
	MsgCsDarkovGetQuests = 10378,
	[OriginalName("MSG_SC_DarkovGetQuests")]
	MsgScDarkovGetQuests = 10379,
	[OriginalName("MSG_CS_DarkovReceiveQuest")]
	MsgCsDarkovReceiveQuest = 10380,
	[OriginalName("MSG_SC_DarkovReceiveQuest")]
	MsgScDarkovReceiveQuest = 10381,
	[OriginalName("MSG_CS_DarkovUpdateQuest")]
	MsgCsDarkovUpdateQuest = 10382,
	[OriginalName("MSG_SC_DarkovUpdateQuest")]
	MsgScDarkovUpdateQuest = 10383,
	[OriginalName("MSG_CS_DarkovFinishQuest")]
	MsgCsDarkovFinishQuest = 10384,
	[OriginalName("MSG_SC_DarkovFinishQuest")]
	MsgScDarkovFinishQuest = 10385,
	[OriginalName("MSG_CS_DarkovSetShowTime")]
	MsgCsDarkovSetShowTime = 10386,
	[OriginalName("MSG_SC_DarkovSetShowTime")]
	MsgScDarkovSetShowTime = 10387,
	[OriginalName("MSG_SC_DarkovBagUpdate")]
	MsgScDarkovBagUpdate = 10388,
	[OriginalName("MSG_CS_GachaOnetime")]
	MsgCsGachaOnetime = 10400,
	[OriginalName("MSG_CS_GachaTentimes")]
	MsgCsGachaTentimes = 10401,
	[OriginalName("MSG_SC_GachaAcquirement")]
	MsgScGachaAcquirement = 10402,
	[OriginalName("MSG_SC_GachaRecordReset")]
	MsgScGachaRecordReset = 10407,
	[OriginalName("MSG_CS_Broadcast")]
	MsgCsBroadcast = 10403,
	[OriginalName("MSG_SC_Broadcast")]
	MsgScBroadcast = 10404,
	[OriginalName("MSG_CS_ActivityAllList")]
	MsgCsActivityAllList = 10405,
	[OriginalName("MSG_SC_ActivityAllList")]
	MsgScActivityAllList = 10406,
	[OriginalName("MSG_CS_GachaSelectUp")]
	MsgCsGachaSelectUp = 10408,
	[OriginalName("MSG_SC_GachaSelectUp")]
	MsgScGachaSelectUp = 10409,
	[OriginalName("MSG_CS_SystemUnlocks")]
	MsgCsSystemUnlocks = 10410,
	[OriginalName("MSG_SC_SystemUnlocks")]
	MsgScSystemUnlocks = 10411,
	[OriginalName("MSG_SC_SystemUnlock")]
	MsgScSystemUnlock = 10412,
	[OriginalName("MSG_CS_SystemUnlockRead")]
	MsgCsSystemUnlockRead = 10413,
	[OriginalName("MSG_SC_SystemUnlockRead")]
	MsgScSystemUnlockRead = 10414,
	[OriginalName("MSG_CS_ClientDataUpload")]
	MsgCsClientDataUpload = 10415,
	[OriginalName("MSG_SC_ClientDataUpload")]
	MsgScClientDataUpload = 10416,
	[OriginalName("MSG_CS_ClientDataGet")]
	MsgCsClientDataGet = 10417,
	[OriginalName("MSG_SC_ClientDataGet")]
	MsgScClientDataGet = 10418,
	[OriginalName("MSG_SC_SystemTimeUpdate")]
	MsgScSystemTimeUpdate = 10419,
	[OriginalName("MSG_CS_Assistant")]
	MsgCsAssistant = 10420,
	[OriginalName("MSG_SC_Assistant")]
	MsgScAssistant = 10421,
	[OriginalName("MSG_CS_AssistantSet")]
	MsgCsAssistantSet = 10422,
	[OriginalName("MSG_SC_AssistantSet")]
	MsgScAssistantSet = 10423,
	[OriginalName("MSG_CS_AssistantRewardPick")]
	MsgCsAssistantRewardPick = 10424,
	[OriginalName("MSG_SC_AssistantRewardPick")]
	MsgScAssistantRewardPick = 10425,
	[OriginalName("MSG_CS_DisplaySetting")]
	MsgCsDisplaySetting = 10426,
	[OriginalName("MSG_SC_DisplaySetting")]
	MsgScDisplaySetting = 10427,
	[OriginalName("MSG_CS_AssistantDetail")]
	MsgCsAssistantDetail = 10428,
	[OriginalName("MSG_SC_AssistantDetail")]
	MsgScAssistantDetail = 10429,
	[OriginalName("MSG_CS_GachaGetPhaseReward")]
	MsgCsGachaGetPhaseReward = 10430,
	[OriginalName("MSG_SC_GachaGetPhaseReward")]
	MsgScGachaGetPhaseReward = 10431,
	[OriginalName("MSG_SC_GachaDailyRefresh")]
	MsgScGachaDailyRefresh = 10432,
	[OriginalName("MSG_CS_LeaderBoard")]
	MsgCsLeaderBoard = 10433,
	[OriginalName("MSG_SC_LeaderBoard")]
	MsgScLeaderBoard = 10434,
	[OriginalName("MSG_CS_LeaderBoardDetail")]
	MsgCsLeaderBoardDetail = 10435,
	[OriginalName("MSG_SC_LeaderBoardDetail")]
	MsgScLeaderBoardDetail = 10436,
	[OriginalName("MSG_CS_RealRanking")]
	MsgCsRealRanking = 10437,
	[OriginalName("MSG_SC_RealRanking")]
	MsgScRealRanking = 10438,
	[OriginalName("MSG_CS_GetGachaCumulativeInfo")]
	MsgCsGetGachaCumulativeInfo = 10439,
	[OriginalName("MSG_SC_GetGachaCumulativeInfo")]
	MsgScGetGachaCumulativeInfo = 10440,
	[OriginalName("MSG_CS_GachaCumulativeGetReward")]
	MsgCsGachaCumulativeGetReward = 10441,
	[OriginalName("MSG_SC_GachaCumulativeGetReward")]
	MsgScGachaCumulativeGetReward = 10442,
	[OriginalName("MSG_SC_GachaCumulativeGroupStart")]
	MsgScGachaCumulativeGroupStart = 10443,
	[OriginalName("MSG_SC_GachaCumulativeGroupSettle")]
	MsgScGachaCumulativeGroupSettle = 10444,
	[OriginalName("MSG_CS_SetPersonalInformationSetting")]
	MsgCsSetPersonalInformationSetting = 10445,
	[OriginalName("MSG_SC_SetPersonalInformationSetting")]
	MsgScSetPersonalInformationSetting = 10446,
	[OriginalName("MSG_CS_SetNameCardGameplaySlots")]
	MsgCsSetNameCardGameplaySlots = 10447,
	[OriginalName("MSG_SC_SetNameCardGameplaySlots")]
	MsgScSetNameCardGameplaySlots = 10448,
	[OriginalName("MSG_CS_Plan")]
	MsgCsPlan = 10450,
	[OriginalName("MSG_SC_Plan")]
	MsgScPlan = 10451,
	[OriginalName("MSG_CS_UseGiftPick")]
	MsgCsUseGiftPick = 10452,
	[OriginalName("MSG_SC_UseGiftPick")]
	MsgScUseGiftPick = 10453,
	[OriginalName("MSG_CS_DeleteTimeLimitItems")]
	MsgCsDeleteTimeLimitItems = 10454,
	[OriginalName("MSG_SC_DeleteTimeLimitItems")]
	MsgScDeleteTimeLimitItems = 10455,
	[OriginalName("MSG_CS_PlanActivity")]
	MsgCsPlanActivity = 10456,
	[OriginalName("MSG_SC_PlanActivity")]
	MsgScPlanActivity = 10457,
	[OriginalName("MSG_CS_CyclePlan")]
	MsgCsCyclePlan = 10458,
	[OriginalName("MSG_SC_CyclePlan")]
	MsgScCyclePlan = 10459,
	[OriginalName("MSG_SC_CyclePlanUpdate")]
	MsgScCyclePlanUpdate = 10460,
	[OriginalName("MSG_CS_GachaList")]
	MsgCsGachaList = 10462,
	[OriginalName("MSG_SC_GachaList")]
	MsgScGachaList = 10463,
	[OriginalName("MSG_SC_OperationActivityRefresh")]
	MsgScOperationActivityRefresh = 10464,
	[OriginalName("MSG_CS_GetGachaCounter")]
	MsgCsGetGachaCounter = 10465,
	[OriginalName("MSG_SC_GetGachaCounter")]
	MsgScGetGachaCounter = 10466,
	[OriginalName("MSG_CS_ClientReachCount")]
	MsgCsClientReachCount = 10467,
	[OriginalName("MSG_SC_ClientReachCount")]
	MsgScClientReachCount = 10468,
	[OriginalName("MSG_CS_SetNameCardCollectionSlots")]
	MsgCsSetNameCardCollectionSlots = 10469,
	[OriginalName("MSG_SC_SetNameCardCollectionSlots")]
	MsgScSetNameCardCollectionSlots = 10470,
	[OriginalName("MSG_CS_QueryNameCardCollectionOptions")]
	MsgCsQueryNameCardCollectionOptions = 10471,
	[OriginalName("MSG_SC_QueryNameCardCollectionOptions")]
	MsgScQueryNameCardCollectionOptions = 10472,
	[OriginalName("MSG_CS_QueryNameCardGameplayOptions")]
	MsgCsQueryNameCardGameplayOptions = 10473,
	[OriginalName("MSG_SC_QueryNameCardGameplayOptions")]
	MsgScQueryNameCardGameplayOptions = 10474,
	[OriginalName("MSG_CS_SetNameCardTheme")]
	MsgCsSetNameCardTheme = 10475,
	[OriginalName("MSG_SC_SetNameCardTheme")]
	MsgScSetNameCardTheme = 10476,
	[OriginalName("MSG_CS_AccountCustomize")]
	MsgCsAccountCustomize = 10480,
	[OriginalName("MSG_SC_AccountCustomize")]
	MsgScAccountCustomize = 10481,
	[OriginalName("MSG_CS_UseItems")]
	MsgCsUseItems = 10482,
	[OriginalName("MSG_SC_UseItems")]
	MsgScUseItems = 10483,
	[OriginalName("MSG_SC_UserSendLog")]
	MsgScUserSendLog = 10484,
	[OriginalName("MSG_CS_GetGachaOptionalReward")]
	MsgCsGetGachaOptionalReward = 10485,
	[OriginalName("MSG_SC_GetGachaOptionalReward")]
	MsgScGetGachaOptionalReward = 10486,
	[OriginalName("MSG_CS_UpdateSettingGacheAutoShare")]
	MsgCsUpdateSettingGacheAutoShare = 10489,
	[OriginalName("MSG_SC_UpdateSettingGacheAutoShare")]
	MsgScUpdateSettingGacheAutoShare = 10490,
	[OriginalName("MSG_CS_GetGmConfig")]
	MsgCsGetGmConfig = 10491,
	[OriginalName("MSG_SC_GetGmConfig")]
	MsgScGetGmConfig = 10492,
	[OriginalName("MSG_SC_RefreshGmConfig")]
	MsgScRefreshGmConfig = 10493,
	[OriginalName("MSG_CS_UpdateSettingEndlessTowerShare")]
	MsgCsUpdateSettingEndlessTowerShare = 10494,
	[OriginalName("MSG_SC_UpdateSettingEndlessTowerShare")]
	MsgScUpdateSettingEndlessTowerShare = 10495,
	[OriginalName("MSG_CS_UseRandomItems")]
	MsgCsUseRandomItems = 10496,
	[OriginalName("MSG_SC_UseRandomItems")]
	MsgScUseRandomItems = 10497,
	[OriginalName("MSG_CS_Store")]
	MsgCsStore = 10500,
	[OriginalName("MSG_SC_Store")]
	MsgScStore = 10501,
	[OriginalName("MSG_CS_StoreBuy")]
	MsgCsStoreBuy = 10502,
	[OriginalName("MSG_SC_StoreBuy")]
	MsgScStoreBuy = 10503,
	[OriginalName("MSG_SC_StoreHistoryUp")]
	MsgScStoreHistoryUp = 10504,
	[OriginalName("MSG_SC_StoreRefreshUp")]
	MsgScStoreRefreshUp = 10505,
	[OriginalName("MSG_CS_StoreTagRefresh")]
	MsgCsStoreTagRefresh = 10506,
	[OriginalName("MSG_SC_StoreTagRefresh")]
	MsgScStoreTagRefresh = 10507,
	[OriginalName("MSG_SC_StoreManualReset")]
	MsgScStoreManualReset = 10508,
	[OriginalName("MSG_SC_StoreBatchHistoryUp")]
	MsgScStoreBatchHistoryUp = 10509,
	[OriginalName("MSG_CS_StoreBlackBuy")]
	MsgCsStoreBlackBuy = 10510,
	[OriginalName("MSG_SC_StoreBlackBuy")]
	MsgScStoreBlackBuy = 10511,
	[OriginalName("MSG_CS_StoreGetRechargeReward")]
	MsgCsStoreGetRechargeReward = 10512,
	[OriginalName("MSG_SC_StoreGetRechargeReward")]
	MsgScStoreGetRechargeReward = 10513,
	[OriginalName("MSG_SC_StoreLimitGoodUnlock")]
	MsgScStoreLimitGoodUnlock = 10514,
	[OriginalName("MSG_SC_StoreGuarantee")]
	MsgScStoreGuarantee = 10515,
	[OriginalName("MSG_SC_StorePushCondition")]
	MsgScStorePushCondition = 10516,
	[OriginalName("MSG_SC_StoreFirstBuyRefresh")]
	MsgScStoreFirstBuyRefresh = 10517,
	[OriginalName("MSG_SC_MaylingUpdate")]
	MsgScMaylingUpdate = 10520,
	[OriginalName("MSG_SC_PresaleRecordUpdate")]
	MsgScPresaleRecordUpdate = 10521,
	[OriginalName("MSG_CS_StoreBatchBuy")]
	MsgCsStoreBatchBuy = 10522,
	[OriginalName("MSG_SC_StoreBatchBuy")]
	MsgScStoreBatchBuy = 10523,
	[OriginalName("MSG_CS_StoreCartGoodChange")]
	MsgCsStoreCartGoodChange = 10524,
	[OriginalName("MSG_SC_StoreCartGoodChange")]
	MsgScStoreCartGoodChange = 10525,
	[OriginalName("MSG_CS_StoreCartGoodSelected")]
	MsgCsStoreCartGoodSelected = 10526,
	[OriginalName("MSG_SC_StoreCartGoodSelected")]
	MsgScStoreCartGoodSelected = 10527,
	[OriginalName("MSG_CS_StoreCartBatchGoodSelected")]
	MsgCsStoreCartBatchGoodSelected = 10528,
	[OriginalName("MSG_SC_StoreCartBatchGoodSelected")]
	MsgScStoreCartBatchGoodSelected = 10529,
	[OriginalName("MSG_SC_StoreCartGoodBatchDel")]
	MsgScStoreCartGoodBatchDel = 10530,
	[OriginalName("MSG_CS_OtherUserBriefList")]
	MsgCsOtherUserBriefList = 10594,
	[OriginalName("MSG_SC_OtherUserBriefList")]
	MsgScOtherUserBriefList = 10595,
	[OriginalName("MSG_CS_OtherUserDisplayBoard")]
	MsgCsOtherUserDisplayBoard = 10596,
	[OriginalName("MSG_SC_OtherUserDisplayBoard")]
	MsgScOtherUserDisplayBoard = 10597,
	[OriginalName("MSG_CS_OtherUserBrief")]
	MsgCsOtherUserBrief = 10598,
	[OriginalName("MSG_SC_OtherUserBrief")]
	MsgScOtherUserBrief = 10599,
	[OriginalName("MSG_CS_Friends")]
	MsgCsFriends = 10600,
	[OriginalName("MSG_SC_Friends")]
	MsgScFriends = 10601,
	[OriginalName("MSG_CS_FriendSearch")]
	MsgCsFriendSearch = 10602,
	[OriginalName("MSG_SC_FriendSearch")]
	MsgScFriendSearch = 10603,
	[OriginalName("MSG_CS_FriendRecommend")]
	MsgCsFriendRecommend = 10604,
	[OriginalName("MSG_SC_FriendRecommend")]
	MsgScFriendRecommend = 10605,
	[OriginalName("MSG_CS_FriendApplyList")]
	MsgCsFriendApplyList = 10606,
	[OriginalName("MSG_SC_FriendApplyList")]
	MsgScFriendApplyList = 10607,
	[OriginalName("MSG_CS_FriendApply")]
	MsgCsFriendApply = 10608,
	[OriginalName("MSG_SC_FriendApply")]
	MsgScFriendApply = 10609,
	[OriginalName("MSG_SC_FriendApplicationAdd")]
	MsgScFriendApplicationAdd = 10610,
	[OriginalName("MSG_CS_FriendApproveApplication")]
	MsgCsFriendApproveApplication = 10611,
	[OriginalName("MSG_SC_FriendApproveApplication")]
	MsgScFriendApproveApplication = 10612,
	[OriginalName("MSG_SC_FriendApplicationDel")]
	MsgScFriendApplicationDel = 10613,
	[OriginalName("MSG_SC_FriendAdd")]
	MsgScFriendAdd = 10614,
	[OriginalName("MSG_CS_FriendDelete")]
	MsgCsFriendDelete = 10615,
	[OriginalName("MSG_SC_FriendDelete")]
	MsgScFriendDelete = 10616,
	[OriginalName("MSG_CS_FriendSetMark")]
	MsgCsFriendSetMark = 10617,
	[OriginalName("MSG_SC_FriendSetMark")]
	MsgScFriendSetMark = 10618,
	[OriginalName("MSG_CS_RefreshFriends")]
	MsgCsRefreshFriends = 10625,
	[OriginalName("MSG_SC_RefreshFriends")]
	MsgScRefreshFriends = 10626,
	[OriginalName("MSG_CS_FriendSubscribe")]
	MsgCsFriendSubscribe = 10627,
	[OriginalName("MSG_SC_FriendSubscribe")]
	MsgScFriendSubscribe = 10628,
	[OriginalName("MSG_SC_FriendBinaryAdditional")]
	MsgScFriendBinaryAdditional = 10629,
	[OriginalName("MSG_CS_FriendGuildInvite")]
	MsgCsFriendGuildInvite = 10630,
	[OriginalName("MSG_SC_FriendGuildInvite")]
	MsgScFriendGuildInvite = 10631,
	[OriginalName("MSG_SC_FriendGuildInviteSync")]
	MsgScFriendGuildInviteSync = 10632,
	[OriginalName("MSG_CS_FriendGuildInviteOperation")]
	MsgCsFriendGuildInviteOperation = 10634,
	[OriginalName("MSG_SC_FriendGuildInviteOperation")]
	MsgScFriendGuildInviteOperation = 10635,
	[OriginalName("MSG_CS_FriendGuildInviteList")]
	MsgCsFriendGuildInviteList = 10636,
	[OriginalName("MSG_SC_FriendGuildInviteList")]
	MsgScFriendGuildInviteList = 10637,
	[OriginalName("MSG_CS_SocialBlackList")]
	MsgCsSocialBlackList = 10638,
	[OriginalName("MSG_SC_SocialBlackList")]
	MsgScSocialBlackList = 10639,
	[OriginalName("MSG_CS_SocialBlackSet")]
	MsgCsSocialBlackSet = 10640,
	[OriginalName("MSG_SC_SocialBlackSet")]
	MsgScSocialBlackSet = 10641,
	[OriginalName("MSG_CS_SocialBlackRemove")]
	MsgCsSocialBlackRemove = 10642,
	[OriginalName("MSG_SC_SocialBlackRemove")]
	MsgScSocialBlackRemove = 10643,
	[OriginalName("MSG_CS_ThirdPartSocialBlackSync")]
	MsgCsThirdPartSocialBlackSync = 10644,
	[OriginalName("MSG_SC_ThirdPartSocialBlackSync")]
	MsgScThirdPartSocialBlackSync = 10645,
	[OriginalName("MSG_CS_SocialSetFriendLimit")]
	MsgCsSocialSetFriendLimit = 10646,
	[OriginalName("MSG_SC_SocialSetFriendLimit")]
	MsgScSocialSetFriendLimit = 10647,
	[OriginalName("MSG_CS_SocialSetMaxFriendLimit")]
	MsgCsSocialSetMaxFriendLimit = 10648,
	[OriginalName("MSG_SC_SocialSetMaxFriendLimit")]
	MsgScSocialSetMaxFriendLimit = 10649,
	[OriginalName("MSG_CS_FriendSettingInfo")]
	MsgCsFriendSettingInfo = 10650,
	[OriginalName("MSG_SC_FriendSettingInfo")]
	MsgScFriendSettingInfo = 10651,
	[OriginalName("MSG_SC_SocialDailyInviteTimesRefresh")]
	MsgScSocialDailyInviteTimesRefresh = 10652,
	[OriginalName("MSG_CS_QuestCount")]
	MsgCsQuestCount = 10800,
	[OriginalName("MSG_SC_QuestCount")]
	MsgScQuestCount = 10801,
	[OriginalName("MSG_SC_QuestCountUpdate")]
	MsgScQuestCountUpdate = 10802,
	[OriginalName("MSG_SC_QuestCountClear")]
	MsgScQuestCountClear = 10803,
	[OriginalName("MSG_CS_QuestTakeReward")]
	MsgCsQuestTakeReward = 10804,
	[OriginalName("MSG_SC_QuestTakeReward")]
	MsgScQuestTakeReward = 10805,
	[OriginalName("MSG_CS_GetDailyCheckIn")]
	MsgCsGetDailyCheckIn = 10808,
	[OriginalName("MSG_SC_GetDailyCheckIn")]
	MsgScGetDailyCheckIn = 10809,
	[OriginalName("MSG_CS_DailyCheckIn")]
	MsgCsDailyCheckIn = 10810,
	[OriginalName("MSG_SC_DailyCheckIn")]
	MsgScDailyCheckIn = 10811,
	[OriginalName("MSG_SC_CommonQuestCountUpdate")]
	MsgScCommonQuestCountUpdate = 10820,
	[OriginalName("MSG_CS_CommonQuestTakeReward")]
	MsgCsCommonQuestTakeReward = 10821,
	[OriginalName("MSG_SC_CommonQuestTakeReward")]
	MsgScCommonQuestTakeReward = 10822,
	[OriginalName("MSG_CS_CommonQuestTakePhaseReward")]
	MsgCsCommonQuestTakePhaseReward = 10823,
	[OriginalName("MSG_SC_CommonQuestTakePhaseReward")]
	MsgScCommonQuestTakePhaseReward = 10824,
	[OriginalName("MSG_SC_CommonQuestCountReset")]
	MsgScCommonQuestCountReset = 10825,
	[OriginalName("MSG_CS_ReadNewDailyQuest")]
	MsgCsReadNewDailyQuest = 10828,
	[OriginalName("MSG_SC_ReadNewDailyQuest")]
	MsgScReadNewDailyQuest = 10829,
	[OriginalName("MSG_SC_ResetDailyRewardsGroup")]
	MsgScResetDailyRewardsGroup = 10830,
	[OriginalName("MSG_CS_MultiQuestTypeTakeReward")]
	MsgCsMultiQuestTypeTakeReward = 10831,
	[OriginalName("MSG_SC_MultiQuestTypeTakeReward")]
	MsgScMultiQuestTypeTakeReward = 10832,
	[OriginalName("MSG_SC_CountSection")]
	MsgScCountSection = 10833,
	[OriginalName("MSG_SC_QuestStatusReset")]
	MsgScQuestStatusReset = 10834,
	[OriginalName("MSG_CS_GetActivityCheckIn")]
	MsgCsGetActivityCheckIn = 10837,
	[OriginalName("MSG_SC_GetActivityCheckIn")]
	MsgScGetActivityCheckIn = 10838,
	[OriginalName("MSG_CS_ActivityCheckIn")]
	MsgCsActivityCheckIn = 10839,
	[OriginalName("MSG_SC_ActivityCheckIn")]
	MsgScActivityCheckIn = 10840,
	[OriginalName("MSG_CS_GetActivityCheckInAnniversary")]
	MsgCsGetActivityCheckInAnniversary = 10841,
	[OriginalName("MSG_SC_GetActivityCheckInAnniversary")]
	MsgScGetActivityCheckInAnniversary = 10842,
	[OriginalName("MSG_CS_ActivityCheckInAnniversary")]
	MsgCsActivityCheckInAnniversary = 10843,
	[OriginalName("MSG_SC_ActivityCheckInAnniversary")]
	MsgScActivityCheckInAnniversary = 10844,
	[OriginalName("MSG_CS_ActivityCheckInMessageOver")]
	MsgCsActivityCheckInMessageOver = 10845,
	[OriginalName("MSG_SC_ActivityCheckInMessageOver")]
	MsgScActivityCheckInMessageOver = 10846,
	[OriginalName("MSG_CS_ActivityAnniversaryClaimBonus")]
	MsgCsActivityAnniversaryClaimBonus = 10847,
	[OriginalName("MSG_SC_ActivityAnniversaryClaimBonus")]
	MsgScActivityAnniversaryClaimBonus = 10848,
	[OriginalName("MSG_CS_ActivityDelaySignInGetInfo")]
	MsgCsActivityDelaySignInGetInfo = 10849,
	[OriginalName("MSG_SC_ActivityDelaySignInGetInfo")]
	MsgScActivityDelaySignInGetInfo = 10850,
	[OriginalName("MSG_CS_ActivityDelaySignIn")]
	MsgCsActivityDelaySignIn = 10851,
	[OriginalName("MSG_SC_ActivityDelaySignIn")]
	MsgScActivityDelaySignIn = 10852,
	[OriginalName("MSG_CS_ActivityCakeGetInfo")]
	MsgCsActivityCakeGetInfo = 10853,
	[OriginalName("MSG_SC_ActivityCakeGetInfo")]
	MsgScActivityCakeGetInfo = 10854,
	[OriginalName("MSG_CS_ActivityCakeClaimReward")]
	MsgCsActivityCakeClaimReward = 10855,
	[OriginalName("MSG_SC_ActivityCakeClaimReward")]
	MsgScActivityCakeClaimReward = 10856,
	[OriginalName("MSG_CS_ActivityCakeGacha")]
	MsgCsActivityCakeGacha = 10857,
	[OriginalName("MSG_SC_ActivityCakeGacha")]
	MsgScActivityCakeGacha = 10858,
	[OriginalName("MSG_SC_ActicityResetStart")]
	MsgScActicityResetStart = 10861,
	[OriginalName("MSG_CS_ActicityResetWeaponOrGun")]
	MsgCsActicityResetWeaponOrGun = 10862,
	[OriginalName("MSG_SC_ActicityResetWeaponOrGun")]
	MsgScActicityResetWeaponOrGun = 10863,
	[OriginalName("MSG_CS_SetBgm")]
	MsgCsSetBgm = 10896,
	[OriginalName("MSG_SC_SetBgm")]
	MsgScSetBgm = 10897,
	[OriginalName("MSG_CS_GetBgm")]
	MsgCsGetBgm = 10898,
	[OriginalName("MSG_SC_GetBgm")]
	MsgScGetBgm = 10899,
	[OriginalName("MSG_CS_AdjutantInfo")]
	MsgCsAdjutantInfo = 10900,
	[OriginalName("MSG_CS_AdjutantSet")]
	MsgCsAdjutantSet = 10901,
	[OriginalName("MSG_SC_AdjutantInfo")]
	MsgScAdjutantInfo = 10902,
	[OriginalName("MSG_CS_BackgroundChange")]
	MsgCsBackgroundChange = 10903,
	[OriginalName("MSG_SC_BackgroundChange")]
	MsgScBackgroundChange = 10904,
	[OriginalName("MSG_CS_BackAdjutantSet")]
	MsgCsBackAdjutantSet = 10905,
	[OriginalName("MSG_SC_BackAdjutantSet")]
	MsgScBackAdjutantSet = 10906,
	[OriginalName("MSG_CS_BackgroundInfo")]
	MsgCsBackgroundInfo = 10907,
	[OriginalName("MSG_SC_BackgroundInfo")]
	MsgScBackgroundInfo = 10908,
	[OriginalName("MSG_CS_Timers")]
	MsgCsTimers = 10910,
	[OriginalName("MSG_CS_TimerRefresh")]
	MsgCsTimerRefresh = 10911,
	[OriginalName("MSG_SC_Timers")]
	MsgScTimers = 10912,
	[OriginalName("MSG_SC_TimerRefresh")]
	MsgScTimerRefresh = 10913,
	[OriginalName("MSG_CS_Npcs")]
	MsgCsNpcs = 10920,
	[OriginalName("MSG_SC_Npcs")]
	MsgScNpcs = 10921,
	[OriginalName("MSG_CS_NpcChangeCostume")]
	MsgCsNpcChangeCostume = 10922,
	[OriginalName("MSG_SC_NpcMod")]
	MsgScNpcMod = 10923,
	[OriginalName("MSG_CS_StoreTouchGelinna")]
	MsgCsStoreTouchGelinna = 10924,
	[OriginalName("MSG_CS_GetAvgInfo")]
	MsgCsGetAvgInfo = 10925,
	[OriginalName("MSG_SC_GetAvgInfo")]
	MsgScGetAvgInfo = 10926,
	[OriginalName("MSG_CS_GetAvgRewards")]
	MsgCsGetAvgRewards = 10927,
	[OriginalName("MSG_SC_GetAvgRewards")]
	MsgScGetAvgRewards = 10928,
	[OriginalName("MSG_CS_GetCharacterDailyInfo")]
	MsgCsGetCharacterDailyInfo = 10929,
	[OriginalName("MSG_SC_GetCharacterDailyInfo")]
	MsgScGetCharacterDailyInfo = 10930,
	[OriginalName("MSG_CS_GetDormFormationInfo")]
	MsgCsGetDormFormationInfo = 10931,
	[OriginalName("MSG_SC_GetDormFormationInfo")]
	MsgScGetDormFormationInfo = 10932,
	[OriginalName("MSG_CS_GunWeapons")]
	MsgCsGunWeapons = 11020,
	[OriginalName("MSG_SC_GunWeapons")]
	MsgScGunWeapons = 11021,
	[OriginalName("MSG_SC_NewGunWeapon")]
	MsgScNewGunWeapon = 11022,
	[OriginalName("MSG_SC_RemoveGunWeapon")]
	MsgScRemoveGunWeapon = 11023,
	[OriginalName("MSG_CS_GunWeaponLockUnlock")]
	MsgCsGunWeaponLockUnlock = 11024,
	[OriginalName("MSG_SC_GunWeaponLockUnlock")]
	MsgScGunWeaponLockUnlock = 11025,
	[OriginalName("MSG_CS_GunWeaponLvUp")]
	MsgCsGunWeaponLvUp = 11026,
	[OriginalName("MSG_SC_GunWeaponUp")]
	MsgScGunWeaponUp = 11027,
	[OriginalName("MSG_SC_GunWeaponBreak")]
	MsgScGunWeaponBreak = 11028,
	[OriginalName("MSG_CS_GunWeaponDismantle")]
	MsgCsGunWeaponDismantle = 11029,
	[OriginalName("MSG_SC_GunWeaponDismantle")]
	MsgScGunWeaponDismantle = 11030,
	[OriginalName("MSG_CS_GunWeaponBelong")]
	MsgCsGunWeaponBelong = 11031,
	[OriginalName("MSG_SC_GunWeaponBelong")]
	MsgScGunWeaponBelong = 11032,
	[OriginalName("MSG_CS_GunWeaponBreak")]
	MsgCsGunWeaponBreak = 11033,
	[OriginalName("MSG_CS_GunWeaponEvolution")]
	MsgCsGunWeaponEvolution = 11034,
	[OriginalName("MSG_SC_GunWeaponEvolution")]
	MsgScGunWeaponEvolution = 11035,
	[OriginalName("MSG_CS_WeaponGetPolarization")]
	MsgCsWeaponGetPolarization = 11036,
	[OriginalName("MSG_SC_WeaponNeedSelect")]
	MsgScWeaponNeedSelect = 11037,
	[OriginalName("MSG_CS_WeaponSelectPolarization")]
	MsgCsWeaponSelectPolarization = 11038,
	[OriginalName("MSG_SC_WeaponSetPolarization")]
	MsgScWeaponSetPolarization = 11039,
	[OriginalName("MSG_CS_WeaponCompose")]
	MsgCsWeaponCompose = 11040,
	[OriginalName("MSG_SC_WeaponCompose")]
	MsgScWeaponCompose = 11041,
	[OriginalName("MSG_CS_GunWeaponRedDotClear")]
	MsgCsGunWeaponRedDotClear = 11042,
	[OriginalName("MSG_SC_GunWeaponRedDotClear")]
	MsgScGunWeaponRedDotClear = 11043,
	[OriginalName("MSG_CS_GunWeaponModRedDotClear")]
	MsgCsGunWeaponModRedDotClear = 11056,
	[OriginalName("MSG_SC_GunWeaponModRedDotClear")]
	MsgScGunWeaponModRedDotClear = 11057,
	[OriginalName("MSG_CS_WeaponModAdvanceEnhance")]
	MsgCsWeaponModAdvanceEnhance = 11058,
	[OriginalName("MSG_SC_WeaponModAdvanceEnhance")]
	MsgScWeaponModAdvanceEnhance = 11059,
	[OriginalName("MSG_CS_GunWeaponMods")]
	MsgCsGunWeaponMods = 11060,
	[OriginalName("MSG_SC_GunWeaponMods")]
	MsgScGunWeaponMods = 11061,
	[OriginalName("MSG_SC_NewGunWeaponMod")]
	MsgScNewGunWeaponMod = 11062,
	[OriginalName("MSG_SC_RemoveGunWeaponMod")]
	MsgScRemoveGunWeaponMod = 11063,
	[OriginalName("MSG_CS_GunWeaponModLockUnlock")]
	MsgCsGunWeaponModLockUnlock = 11064,
	[OriginalName("MSG_SC_GunWeaponModLockUnlock")]
	MsgScGunWeaponModLockUnlock = 11065,
	[OriginalName("MSG_CS_GunWeaponModDismantle")]
	MsgCsGunWeaponModDismantle = 11066,
	[OriginalName("MSG_SC_GunWeaponModDismantle")]
	MsgScGunWeaponModDismantle = 11067,
	[OriginalName("MSG_CS_GunWeaponModBelong")]
	MsgCsGunWeaponModBelong = 11068,
	[OriginalName("MSG_SC_GunWeaponModBelong")]
	MsgScGunWeaponModBelong = 11069,
	[OriginalName("MSG_CS_GunWeaponModLvUp")]
	MsgCsGunWeaponModLvUp = 11070,
	[OriginalName("MSG_SC_GunWeaponModLvUp")]
	MsgScGunWeaponModLvUp = 11071,
	[OriginalName("MSG_SC_GunWeaponModAffix")]
	MsgScGunWeaponModAffix = 11072,
	[OriginalName("MSG_CS_GunWeaponModPolarization")]
	MsgCsGunWeaponModPolarization = 11073,
	[OriginalName("MSG_SC_GunWeaponModPolarization")]
	MsgScGunWeaponModPolarization = 11074,
	[OriginalName("MSG_CS_GunWeaponModCalibration")]
	MsgCsGunWeaponModCalibration = 11075,
	[OriginalName("MSG_SC_GunWeaponModCalibration")]
	MsgScGunWeaponModCalibration = 11076,
	[OriginalName("MSG_CS_WeaponModPolarityRollBack")]
	MsgCsWeaponModPolarityRollBack = 11077,
	[OriginalName("MSG_SC_WeaponModPolarityRollBack")]
	MsgScWeaponModPolarityRollBack = 11078,
	[OriginalName("MSG_CS_UnlockGunWeaponSkin")]
	MsgCsUnlockGunWeaponSkin = 11082,
	[OriginalName("MSG_SC_UnlockGunWeaponSkin")]
	MsgScUnlockGunWeaponSkin = 11083,
	[OriginalName("MSG_CS_UnlockGunWeaponModSkin")]
	MsgCsUnlockGunWeaponModSkin = 11084,
	[OriginalName("MSG_SC_UnlockGunWeaponModSkin")]
	MsgScUnlockGunWeaponModSkin = 11085,
	[OriginalName("MSG_CS_ReplaceGunWeaponSkin")]
	MsgCsReplaceGunWeaponSkin = 11086,
	[OriginalName("MSG_SC_ReplaceGunWeaponSkin")]
	MsgScReplaceGunWeaponSkin = 11087,
	[OriginalName("MSG_CS_ReplaceGunWeaponModSkin")]
	MsgCsReplaceGunWeaponModSkin = 11088,
	[OriginalName("MSG_SC_ReplaceGunWeaponModSkin")]
	MsgScReplaceGunWeaponModSkin = 11089,
	[OriginalName("MSG_CS_UseGunWeaponSkin")]
	MsgCsUseGunWeaponSkin = 11090,
	[OriginalName("MSG_SC_UseGunWeaponSkin")]
	MsgScUseGunWeaponSkin = 11091,
	[OriginalName("MSG_CS_BuyGunWeaponSkin")]
	MsgCsBuyGunWeaponSkin = 11092,
	[OriginalName("MSG_SC_BuyGunWeaponSkin")]
	MsgScBuyGunWeaponSkin = 11093,
	[OriginalName("MSG_CS_BuyGunWeaponModSkin")]
	MsgCsBuyGunWeaponModSkin = 11094,
	[OriginalName("MSG_SC_BuyGunWeaponModSkin")]
	MsgScBuyGunWeaponModSkin = 11095,
	[OriginalName("MSG_CS_GunWeaponSkinItems")]
	MsgCsGunWeaponSkinItems = 11096,
	[OriginalName("MSG_SC_GunWeaponSkinItems")]
	MsgScGunWeaponSkinItems = 11097,
	[OriginalName("MSG_SC_UpdateGunWeaponSkinItem")]
	MsgScUpdateGunWeaponSkinItem = 11098,
	[OriginalName("MSG_CS_UnlockAllWeaponAndModSkin")]
	MsgCsUnlockAllWeaponAndModSkin = 11079,
	[OriginalName("MSG_SC_UnlockAllWeaponAndModSkin")]
	MsgScUnlockAllWeaponAndModSkin = 11099,
	[OriginalName("MSG_CS_GunAddBullet")]
	MsgCsGunAddBullet = 11080,
	[OriginalName("MSG_SC_GunAddBullet")]
	MsgScGunAddBullet = 11081,
	[OriginalName("MSG_CS_Guns")]
	MsgCsGuns = 11100,
	[OriginalName("MSG_SC_Guns")]
	MsgScGuns = 11101,
	[OriginalName("MSG_SC_NewGun")]
	MsgScNewGun = 11102,
	[OriginalName("MSG_CS_GunUpgrade")]
	MsgCsGunUpgrade = 11103,
	[OriginalName("MSG_SC_GunUpgrade")]
	MsgScGunUpgrade = 11104,
	[OriginalName("MSG_CS_GunCostume")]
	MsgCsGunCostume = 11105,
	[OriginalName("MSG_SC_GunCostume")]
	MsgScGunCostume = 11106,
	[OriginalName("MSG_CS_GunClassUpdate")]
	MsgCsGunClassUpdate = 11109,
	[OriginalName("MSG_SC_GunClassUpdate")]
	MsgScGunClassUpdate = 11110,
	[OriginalName("MSG_CS_GunLevelUp")]
	MsgCsGunLevelUp = 11111,
	[OriginalName("MSG_SC_GunLevelUp")]
	MsgScGunLevelUp = 11112,
	[OriginalName("MSG_SC_GunEnergyUpdate")]
	MsgScGunEnergyUpdate = 11113,
	[OriginalName("MSG_SC_NewPublicTalentSkillItem")]
	MsgScNewPublicTalentSkillItem = 11114,
	[OriginalName("MSG_SC_RemovePublicSkillItem")]
	MsgScRemovePublicSkillItem = 11115,
	[OriginalName("MSG_CS_GunTalentLvUp")]
	MsgCsGunTalentLvUp = 11116,
	[OriginalName("MSG_SC_GunTalentLvUp")]
	MsgScGunTalentLvUp = 11117,
	[OriginalName("MSG_CS_GunTalentReset")]
	MsgCsGunTalentReset = 11118,
	[OriginalName("MSG_SC_GunTalentReset")]
	MsgScGunTalentReset = 11119,
	[OriginalName("MSG_CS_PublicSkillItemDismantle")]
	MsgCsPublicSkillItemDismantle = 11120,
	[OriginalName("MSG_SC_PublicSkillItemDismantle")]
	MsgScPublicSkillItemDismantle = 11121,
	[OriginalName("MSG_CS_GunLevelUpFinish")]
	MsgCsGunLevelUpFinish = 11122,
	[OriginalName("MSG_SC_GunLevelUpFinish")]
	MsgScGunLevelUpFinish = 11123,
	[OriginalName("MSG_CS_GunLevelUpReduceCd")]
	MsgCsGunLevelUpReduceCd = 11124,
	[OriginalName("MSG_SC_GunLevelUpReduceCd")]
	MsgScGunLevelUpReduceCd = 11125,
	[OriginalName("MSG_CS_GunLevelUpExit")]
	MsgCsGunLevelUpExit = 11126,
	[OriginalName("MSG_SC_GunLevelUpExit")]
	MsgScGunLevelUpExit = 11127,
	[OriginalName("MSG_CS_GetGunPublicSkillItem")]
	MsgCsGetGunPublicSkillItem = 11135,
	[OriginalName("MSG_SC_GetGunPublicSkillItem")]
	MsgScGetGunPublicSkillItem = 11136,
	[OriginalName("MSG_CS_PublicTalentSkillItems")]
	MsgCsPublicTalentSkillItems = 11137,
	[OriginalName("MSG_SC_PublicTalentSkillItems")]
	MsgScPublicTalentSkillItems = 11138,
	[OriginalName("MSG_CS_GunPrivateTalentSkillItemBelong2")]
	MsgCsGunPrivateTalentSkillItemBelong2 = 11139,
	[OriginalName("MSG_SC_GunPrivateTalentSkillItemBelong2")]
	MsgScGunPrivateTalentSkillItemBelong2 = 11140,
	[OriginalName("MSG_CS_GunPublicTalentSkillItemBelong2")]
	MsgCsGunPublicTalentSkillItemBelong2 = 11141,
	[OriginalName("MSG_SC_GunPublicTalentSkillItemBelong2")]
	MsgScGunPublicTalentSkillItemBelong2 = 11142,
	[OriginalName("MSG_SC_GunTalnetAllUnlock")]
	MsgScGunTalnetAllUnlock = 11143,
	[OriginalName("MSG_CS_GunWeaponModLockPlan")]
	MsgCsGunWeaponModLockPlan = 11144,
	[OriginalName("MSG_SC_GunWeaponModLockPlan")]
	MsgScGunWeaponModLockPlan = 11145,
	[OriginalName("MSG_CS_GetGunWeaponModLockPlan")]
	MsgCsGetGunWeaponModLockPlan = 11146,
	[OriginalName("MSG_SC_GetGunWeaponModLockPlan")]
	MsgScGetGunWeaponModLockPlan = 11147,
	[OriginalName("MSG_CS_SetGunWeaponModLockPlan")]
	MsgCsSetGunWeaponModLockPlan = 11148,
	[OriginalName("MSG_SC_SetGunWeaponModLockPlan")]
	MsgScSetGunWeaponModLockPlan = 11149,
	[OriginalName("MSG_CS_DelGunWeaponModLockPlan")]
	MsgCsDelGunWeaponModLockPlan = 11150,
	[OriginalName("MSG_SC_DelGunWeaponModLockPlan")]
	MsgScDelGunWeaponModLockPlan = 11151,
	[OriginalName("MSG_CS_LockGunWeaponModLockPlan")]
	MsgCsLockGunWeaponModLockPlan = 11152,
	[OriginalName("MSG_SC_LockGunWeaponModLockPlan")]
	MsgScLockGunWeaponModLockPlan = 11153,
	[OriginalName("MSG_CS_UnlockGunWeaponModLockPlan")]
	MsgCsUnlockGunWeaponModLockPlan = 11154,
	[OriginalName("MSG_SC_UnlockGunWeaponModLockPlan")]
	MsgScUnlockGunWeaponModLockPlan = 11155,
	[OriginalName("MSG_CS_GunCostumeParts")]
	MsgCsGunCostumeParts = 11156,
	[OriginalName("MSG_SC_GunCostumeParts")]
	MsgScGunCostumeParts = 11157,
	[OriginalName("MSG_CS_GunRemouldingCoreLvUp")]
	MsgCsGunRemouldingCoreLvUp = 11158,
	[OriginalName("MSG_SC_GunRemouldingCoreLvUp")]
	MsgScGunRemouldingCoreLvUp = 11159,
	[OriginalName("MSG_CS_GunRemouldingCoreBelong")]
	MsgCsGunRemouldingCoreBelong = 11160,
	[OriginalName("MSG_SC_GunRemouldingCoreBelong")]
	MsgScGunRemouldingCoreBelong = 11161,
	[OriginalName("MSG_CS_GunRemouldingPlugins")]
	MsgCsGunRemouldingPlugins = 11162,
	[OriginalName("MSG_SC_GunRemouldingPlugins")]
	MsgScGunRemouldingPlugins = 11163,
	[OriginalName("MSG_CS_GunRemouldingPluginBelong")]
	MsgCsGunRemouldingPluginBelong = 11164,
	[OriginalName("MSG_SC_GunRemouldingPluginBelong")]
	MsgScGunRemouldingPluginBelong = 11165,
	[OriginalName("MSG_SC_AddGunRemouldingPlugin")]
	MsgScAddGunRemouldingPlugin = 11166,
	[OriginalName("MSG_CS_GunRemouldingPluginDecompose")]
	MsgCsGunRemouldingPluginDecompose = 11167,
	[OriginalName("MSG_SC_GunRemouldingPluginDecompose")]
	MsgScGunRemouldingPluginDecompose = 11168,
	[OriginalName("MSG_CS_GunRemouldingPluginLockUnlock")]
	MsgCsGunRemouldingPluginLockUnlock = 11169,
	[OriginalName("MSG_SC_GunRemouldingPluginLockUnlock")]
	MsgScGunRemouldingPluginLockUnlock = 11170,
	[OriginalName("MSG_CS_GetGunRemouldingPluginLockPlan")]
	MsgCsGetGunRemouldingPluginLockPlan = 11171,
	[OriginalName("MSG_SC_GetGunRemouldingPluginLockPlan")]
	MsgScGetGunRemouldingPluginLockPlan = 11172,
	[OriginalName("MSG_CS_GunRemouldingPluginBatchLockUnlock")]
	MsgCsGunRemouldingPluginBatchLockUnlock = 11173,
	[OriginalName("MSG_SC_GunRemouldingPluginBatchLockUnlock")]
	MsgScGunRemouldingPluginBatchLockUnlock = 11174,
	[OriginalName("MSG_CS_GunRemouldingPluginLockPlan")]
	MsgCsGunRemouldingPluginLockPlan = 11175,
	[OriginalName("MSG_SC_GunRemouldingPluginLockPlan")]
	MsgScGunRemouldingPluginLockPlan = 11176,
	[OriginalName("MSG_CS_GunRemouldingPluginSetLockPlan")]
	MsgCsGunRemouldingPluginSetLockPlan = 11177,
	[OriginalName("MSG_SC_GunRemouldingPluginSetLockPlan")]
	MsgScGunRemouldingPluginSetLockPlan = 11178,
	[OriginalName("MSG_CS_GunRemouldingPluginDelLockPlan")]
	MsgCsGunRemouldingPluginDelLockPlan = 11179,
	[OriginalName("MSG_SC_GunRemouldingPluginDelLockPlan")]
	MsgScGunRemouldingPluginDelLockPlan = 11180,
	[OriginalName("MSG_CS_GunRemouldingPluginBatchBelong")]
	MsgCsGunRemouldingPluginBatchBelong = 11181,
	[OriginalName("MSG_SC_GunRemouldingPluginBatchBelong")]
	MsgScGunRemouldingPluginBatchBelong = 11182,
	[OriginalName("MSG_CS_GetAutoDismantleRulesInfo")]
	MsgCsGetAutoDismantleRulesInfo = 11183,
	[OriginalName("MSG_SC_GetAutoDismantleRulesInfo")]
	MsgScGetAutoDismantleRulesInfo = 11184,
	[OriginalName("MSG_CS_SetAutoDismantleModRule")]
	MsgCsSetAutoDismantleModRule = 11185,
	[OriginalName("MSG_SC_SetAutoDismantleModRule")]
	MsgScSetAutoDismantleModRule = 11186,
	[OriginalName("MSG_CS_GunSpTalentLvUp")]
	MsgCsGunSpTalentLvUp = 11187,
	[OriginalName("MSG_SC_GunSpTalentLvUp")]
	MsgScGunSpTalentLvUp = 11188,
	[OriginalName("MSG_CS_LockGunPublicTalentItem")]
	MsgCsLockGunPublicTalentItem = 11189,
	[OriginalName("MSG_SC_LockGunPublicTalentItem")]
	MsgScLockGunPublicTalentItem = 11190,
	[OriginalName("MSG_CS_PublicTalentItemLevelUp")]
	MsgCsPublicTalentItemLevelUp = 11191,
	[OriginalName("MSG_SC_PublicTalentItemLevelUp")]
	MsgScPublicTalentItemLevelUp = 11192,
	[OriginalName("MSG_CS_GunLoveTalentSkillItemBelong")]
	MsgCsGunLoveTalentSkillItemBelong = 11193,
	[OriginalName("MSG_SC_GunLoveTalentSkillItemBelong")]
	MsgScGunLoveTalentSkillItemBelong = 11194,
	[OriginalName("MSG_CS_GetDelTalentSkillItems")]
	MsgCsGetDelTalentSkillItems = 11195,
	[OriginalName("MSG_SC_GetDelTalentSkillItems")]
	MsgScGetDelTalentSkillItems = 11196,
	[OriginalName("MSG_CS_GunTransform")]
	MsgCsGunTransform = 11197,
	[OriginalName("MSG_SC_GunTransform")]
	MsgScGunTransform = 11198,
	[OriginalName("MSG_CS_GunSelected")]
	MsgCsGunSelected = 11128,
	[OriginalName("MSG_SC_GunSelected")]
	MsgScGunSelected = 11129,
	[OriginalName("MSG_CS_PublicTalentSkillItemCopy")]
	MsgCsPublicTalentSkillItemCopy = 11130,
	[OriginalName("MSG_SC_PublicTalentSkillItemCopy")]
	MsgScPublicTalentSkillItemCopy = 11131,
	[OriginalName("MSG_CS_Resource")]
	MsgCsResource = 11200,
	[OriginalName("MSG_SC_Resource")]
	MsgScResource = 11201,
	[OriginalName("MSG_SC_ResourceUpdate")]
	MsgScResourceUpdate = 11202,
	[OriginalName("MSG_SC_StaminaTypeResourceUpdate")]
	MsgScStaminaTypeResourceUpdate = 11203,
	[OriginalName("MSG_SC_MonthCardUpdate")]
	MsgScMonthCardUpdate = 11204,
	[OriginalName("MSG_CS_Items")]
	MsgCsItems = 11210,
	[OriginalName("MSG_SC_Items")]
	MsgScItems = 11211,
	[OriginalName("MSG_SC_UpdateItem")]
	MsgScUpdateItem = 11212,
	[OriginalName("MSG_CS_ComposeItems")]
	MsgCsComposeItems = 11213,
	[OriginalName("MSG_SC_ComposeItems")]
	MsgScComposeItems = 11214,
	[OriginalName("MSG_SC_DropCollect")]
	MsgScDropCollect = 11216,
	[OriginalName("MSG_CS_ItemDismantle")]
	MsgCsItemDismantle = 11217,
	[OriginalName("MSG_SC_ItemDismantle")]
	MsgScItemDismantle = 11218,
	[OriginalName("MSG_CS_UseCustomizedGift")]
	MsgCsUseCustomizedGift = 11219,
	[OriginalName("MSG_SC_UseCustomizedGift")]
	MsgScUseCustomizedGift = 11220,
	[OriginalName("MSG_SC_LimitItemUpdate")]
	MsgScLimitItemUpdate = 11232,
	[OriginalName("MSG_CS_Achievement")]
	MsgCsAchievement = 11300,
	[OriginalName("MSG_SC_Achievement")]
	MsgScAchievement = 11301,
	[OriginalName("MSG_CS_TakeAchieveRewards")]
	MsgCsTakeAchieveRewards = 11302,
	[OriginalName("MSG_SC_TakeAchieveRewards")]
	MsgScTakeAchieveRewards = 11303,
	[OriginalName("MSG_SC_InformAchievement")]
	MsgScInformAchievement = 11305,
	[OriginalName("MSG_CS_TakeAchieveTagReward")]
	MsgCsTakeAchieveTagReward = 11306,
	[OriginalName("MSG_SC_TakeAchieveTagReward")]
	MsgScTakeAchieveTagReward = 11307,
	[OriginalName("MSG_CS_TutorialInfo")]
	MsgCsTutorialInfo = 11400,
	[OriginalName("MSG_SC_TutorialInfo")]
	MsgScTutorialInfo = 11401,
	[OriginalName("MSG_CS_TutorialFinish")]
	MsgCsTutorialFinish = 11402,
	[OriginalName("MSG_SC_TutorialFinish")]
	MsgScTutorialFinish = 11403,
	[OriginalName("MSG_CS_TutorialSend")]
	MsgCsTutorialSend = 11404,
	[OriginalName("MSG_SC_TutorialSend")]
	MsgScTutorialSend = 11405,
	[OriginalName("MSG_CS_TutorialOssClick")]
	MsgCsTutorialOssClick = 11406,
	[OriginalName("MSG_SC_TutorialOssClick")]
	MsgScTutorialOssClick = 11407,
	[OriginalName("MSG_CS_PptInfo")]
	MsgCsPptInfo = 11408,
	[OriginalName("MSG_SC_PptInfo")]
	MsgScPptInfo = 11409,
	[OriginalName("MSG_CS_PptFinish")]
	MsgCsPptFinish = 11410,
	[OriginalName("MSG_SC_PptFinish")]
	MsgScPptFinish = 11411,
	[OriginalName("MSG_CS_PptGetReward")]
	MsgCsPptGetReward = 11412,
	[OriginalName("MSG_SC_PptGetReward")]
	MsgScPptGetReward = 11413,
	[OriginalName("MSG_CS_NrtPvpMatch")]
	MsgCsNrtPvpMatch = 11500,
	[OriginalName("MSG_SC_NrtPvpMatch")]
	MsgScNrtPvpMatch = 11501,
	[OriginalName("MSG_SC_NrtPvpRank")]
	MsgScNrtPvpRank = 11502,
	[OriginalName("MSG_CS_NrtPvpDefend")]
	MsgCsNrtPvpDefend = 11503,
	[OriginalName("MSG_SC_NrtPvpDefend")]
	MsgScNrtPvpDefend = 11504,
	[OriginalName("MSG_CS_NrtPvpInfo")]
	MsgCsNrtPvpInfo = 11505,
	[OriginalName("MSG_SC_NrtPvpInfo")]
	MsgScNrtPvpInfo = 11506,
	[OriginalName("MSG_CS_NrtPvpStart")]
	MsgCsNrtPvpStart = 11507,
	[OriginalName("MSG_CS_NrtPvpGetUpgradeReward")]
	MsgCsNrtPvpGetUpgradeReward = 11508,
	[OriginalName("MSG_SC_NrtPvpGetUpgradeReward")]
	MsgScNrtPvpGetUpgradeReward = 11509,
	[OriginalName("MSG_SC_NrtPvpOnceDataUpdate")]
	MsgScNrtPvpOnceDataUpdate = 11510,
	[OriginalName("MSG_CS_NrtPvpHistory")]
	MsgCsNrtPvpHistory = 11511,
	[OriginalName("MSG_SC_NrtPvpHistory")]
	MsgScNrtPvpHistory = 11512,
	[OriginalName("MSG_SC_NrtPvpWeeklySettleUpdate")]
	MsgScNrtPvpWeeklySettleUpdate = 11514,
	[OriginalName("MSG_CS_NrtPvpWeeklySettleAcquire")]
	MsgCsNrtPvpWeeklySettleAcquire = 11515,
	[OriginalName("MSG_SC_NrtPvpWeeklySettleAcquire")]
	MsgScNrtPvpWeeklySettleAcquire = 11516,
	[OriginalName("MSG_CS_NrtPvpTakeBonusReward")]
	MsgCsNrtPvpTakeBonusReward = 11517,
	[OriginalName("MSG_SC_NrtPvpTakeBonusReward")]
	MsgScNrtPvpTakeBonusReward = 11518,
	[OriginalName("MSG_SC_NrtPvpSeasonUpdate")]
	MsgScNrtPvpSeasonUpdate = 11519,
	[OriginalName("MSG_CS_NrtPvpSeasonSettleUpdate")]
	MsgCsNrtPvpSeasonSettleUpdate = 11520,
	[OriginalName("MSG_SC_NrtPvpSeasonSettleUpdate")]
	MsgScNrtPvpSeasonSettleUpdate = 11521,
	[OriginalName("MSG_CS_NrtPvpTicketExchange")]
	MsgCsNrtPvpTicketExchange = 11522,
	[OriginalName("MSG_SC_NrtPvpTicketExchange")]
	MsgScNrtPvpTicketExchange = 11523,
	[OriginalName("MSG_CS_NrtPvpUseCurrMap")]
	MsgCsNrtPvpUseCurrMap = 11524,
	[OriginalName("MSG_SC_NrtPvpUseCurrMap")]
	MsgScNrtPvpUseCurrMap = 11525,
	[OriginalName("MSG_SC_NrtPvpMapUpgrade")]
	MsgScNrtPvpMapUpgrade = 11526,
	[OriginalName("MSG_CS_NrtPvpRandDefend")]
	MsgCsNrtPvpRandDefend = 11527,
	[OriginalName("MSG_SC_NrtPvpRandDefend")]
	MsgScNrtPvpRandDefend = 11528,
	[OriginalName("MSG_CS_NrtPvpRobots")]
	MsgCsNrtPvpRobots = 11529,
	[OriginalName("MSG_SC_NrtPvpRobots")]
	MsgScNrtPvpRobots = 11530,
	[OriginalName("MSG_SC_NrtPvpRobotsUpdate")]
	MsgScNrtPvpRobotsUpdate = 11531,
	[OriginalName("MSG_CS_NrtPvpTakeWeekReward")]
	MsgCsNrtPvpTakeWeekReward = 11532,
	[OriginalName("MSG_SC_NrtPvpTakeWeekReward")]
	MsgScNrtPvpTakeWeekReward = 11533,
	[OriginalName("MSG_CS_NrtPvpDefendSequence")]
	MsgCsNrtPvpDefendSequence = 11534,
	[OriginalName("MSG_SC_NrtPvpDefendSequence")]
	MsgScNrtPvpDefendSequence = 11535,
	[OriginalName("MSG_CS_NrtPvpOpponentDailyRefresh")]
	MsgCsNrtPvpOpponentDailyRefresh = 11536,
	[OriginalName("MSG_SC_NrtPvpOpponentDailyRefresh")]
	MsgScNrtPvpOpponentDailyRefresh = 11537,
	[OriginalName("MSG_CS_PvpCycleReward")]
	MsgCsPvpCycleReward = 11538,
	[OriginalName("MSG_SC_PvpCycleReward")]
	MsgScPvpCycleReward = 11539,
	[OriginalName("MSG_SC_NrtPvpCycleTaskUpdate")]
	MsgScNrtPvpCycleTaskUpdate = 11540,
	[OriginalName("MSG_CS_Dorm")]
	MsgCsDorm = 11600,
	[OriginalName("MSG_SC_Dorm")]
	MsgScDorm = 11601,
	[OriginalName("MSG_CS_DormBindCharacter")]
	MsgCsDormBindCharacter = 11602,
	[OriginalName("MSG_SC_DormBindCharacter")]
	MsgScDormBindCharacter = 11603,
	[OriginalName("MSG_CS_DormUnlock")]
	MsgCsDormUnlock = 11604,
	[OriginalName("MSG_SC_DormUnlock")]
	MsgScDormUnlock = 11605,
	[OriginalName("MSG_CS_DormUpgrade")]
	MsgCsDormUpgrade = 11606,
	[OriginalName("MSG_SC_DormUpgrade")]
	MsgScDormUpgrade = 11607,
	[OriginalName("MSG_CS_DormSendGift")]
	MsgCsDormSendGift = 11608,
	[OriginalName("MSG_SC_DormSendGift")]
	MsgScDormSendGift = 11609,
	[OriginalName("MSG_CS_DormDialogue")]
	MsgCsDormDialogue = 11610,
	[OriginalName("MSG_SC_DormDialogue")]
	MsgScDormDialogue = 11611,
	[OriginalName("MSG_CS_DormCostume")]
	MsgCsDormCostume = 11612,
	[OriginalName("MSG_SC_DormCostume")]
	MsgScDormCostume = 11613,
	[OriginalName("MSG_CS_DormPlotRecord")]
	MsgCsDormPlotRecord = 11614,
	[OriginalName("MSG_SC_DormPlotRecord")]
	MsgScDormPlotRecord = 11615,
	[OriginalName("MSG_CS_DormDecoration")]
	MsgCsDormDecoration = 11616,
	[OriginalName("MSG_SC_DormDecoration")]
	MsgScDormDecoration = 11617,
	[OriginalName("MSG_SC_CharacterAffection")]
	MsgScCharacterAffection = 11619,
	[OriginalName("MSG_CS_DormSkinChange")]
	MsgCsDormSkinChange = 11620,
	[OriginalName("MSG_SC_DormSkinChange")]
	MsgScDormSkinChange = 11621,
	[OriginalName("MSG_CS_BuyGunPerformance")]
	MsgCsBuyGunPerformance = 11622,
	[OriginalName("MSG_SC_BuyGunPerformance")]
	MsgScBuyGunPerformance = 11623,
	[OriginalName("MSG_CS_DormGetCharacterReward")]
	MsgCsDormGetCharacterReward = 11624,
	[OriginalName("MSG_SC_DormGetCharacterReward")]
	MsgScDormGetCharacterReward = 11625,
	[OriginalName("MSG_CS_DormInfo")]
	MsgCsDormInfo = 11626,
	[OriginalName("MSG_SC_DormInfo")]
	MsgScDormInfo = 11627,
	[OriginalName("MSG_CS_DormSetLove")]
	MsgCsDormSetLove = 11628,
	[OriginalName("MSG_SC_DormSetLove")]
	MsgScDormSetLove = 11629,
	[OriginalName("MSG_CS_EnterDorm")]
	MsgCsEnterDorm = 11630,
	[OriginalName("MSG_SC_EnterDorm")]
	MsgScEnterDorm = 11631,
	[OriginalName("MSG_CS_Chat")]
	MsgCsChat = 11700,
	[OriginalName("MSG_SC_Chat")]
	MsgScChat = 11701,
	[OriginalName("MSG_CS_ChatDetail")]
	MsgCsChatDetail = 11702,
	[OriginalName("MSG_SC_ChatDetail")]
	MsgScChatDetail = 11703,
	[OriginalName("MSG_CS_ChatRead")]
	MsgCsChatRead = 11704,
	[OriginalName("MSG_SC_ChatRead")]
	MsgScChatRead = 11705,
	[OriginalName("MSG_CS_ChatFriendList")]
	MsgCsChatFriendList = 11708,
	[OriginalName("MSG_SC_ChatFriendList")]
	MsgScChatFriendList = 11709,
	[OriginalName("MSG_CS_ChatChannel")]
	MsgCsChatChannel = 11710,
	[OriginalName("MSG_SC_ChatChannel")]
	MsgScChatChannel = 11711,
	[OriginalName("MSG_CS_ChatDeleteMessage")]
	MsgCsChatDeleteMessage = 11713,
	[OriginalName("MSG_SC_ChatDeleteMessage")]
	MsgScChatDeleteMessage = 11714,
	[OriginalName("MSG_CS_GetRobotChat")]
	MsgCsGetRobotChat = 11715,
	[OriginalName("MSG_SC_GetRobotChat")]
	MsgScGetRobotChat = 11716,
	[OriginalName("MSG_CS_AddRobotChat")]
	MsgCsAddRobotChat = 11717,
	[OriginalName("MSG_SC_AddRobotChat")]
	MsgScAddRobotChat = 11718,
	[OriginalName("MSG_SC_ChatNodeNotifyAddr")]
	MsgScChatNodeNotifyAddr = 11719,
	[OriginalName("MSG_CS_ChatNodeFetchAddr")]
	MsgCsChatNodeFetchAddr = 11720,
	[OriginalName("MSG_SC_ChatNodeFetchAddr")]
	MsgScChatNodeFetchAddr = 11721,
	[OriginalName("MSG_SC_ChatNodeDisconnect")]
	MsgScChatNodeDisconnect = 11722,
	[OriginalName("MSG_CS_ChatNodeChat")]
	MsgCsChatNodeChat = 11723,
	[OriginalName("MSG_SC_ChatNodeChat")]
	MsgScChatNodeChat = 11724,
	[OriginalName("MSG_CS_ChatNodeGuildShare")]
	MsgCsChatNodeGuildShare = 11725,
	[OriginalName("MSG_SC_ChatNodeGuildShare")]
	MsgScChatNodeGuildShare = 11726,
	[OriginalName("MSG_CS_MomentFetch")]
	MsgCsMomentFetch = 11727,
	[OriginalName("MSG_SC_MomentFetch")]
	MsgScMomentFetch = 11728,
	[OriginalName("MSG_SC_MomentNotify")]
	MsgScMomentNotify = 11729,
	[OriginalName("MSG_CS_MomentBless")]
	MsgCsMomentBless = 11730,
	[OriginalName("MSG_SC_MomentBless")]
	MsgScMomentBless = 11731,
	[OriginalName("MSG_CS_MomentBlessAll")]
	MsgCsMomentBlessAll = 11732,
	[OriginalName("MSG_SC_MomentBlessAll")]
	MsgScMomentBlessAll = 11733,
	[OriginalName("MSG_CS_ChatFriendShare")]
	MsgCsChatFriendShare = 11734,
	[OriginalName("MSG_SC_ChatFriendShare")]
	MsgScChatFriendShare = 11735,
	[OriginalName("MSG_CS_ChatFriendShareDetail")]
	MsgCsChatFriendShareDetail = 11736,
	[OriginalName("MSG_SC_ChatFriendShareDetail")]
	MsgScChatFriendShareDetail = 11737,
	[OriginalName("MSG_CS_SimCombatInfo")]
	MsgCsSimCombatInfo = 11800,
	[OriginalName("MSG_SC_SimCombatInfo")]
	MsgScSimCombatInfo = 11801,
	[OriginalName("MSG_SC_SimCombatAdvancedTraining")]
	MsgScSimCombatAdvancedTraining = 11803,
	[OriginalName("MSG_CS_SimCombatTutorialTakeChapterReward")]
	MsgCsSimCombatTutorialTakeChapterReward = 11815,
	[OriginalName("MSG_SC_SimCombatTutorialTakeChapterReward")]
	MsgScSimCombatTutorialTakeChapterReward = 11816,
	[OriginalName("MSG_CS_SimCombatWeeklyInfo")]
	MsgCsSimCombatWeeklyInfo = 11840,
	[OriginalName("MSG_SC_SimCombatWeeklyInfo")]
	MsgScSimCombatWeeklyInfo = 11841,
	[OriginalName("MSG_CS_SimCombatWeeklyStart")]
	MsgCsSimCombatWeeklyStart = 11842,
	[OriginalName("MSG_SC_SimCombatWeeklyStart")]
	MsgScSimCombatWeeklyStart = 11843,
	[OriginalName("MSG_CS_SimCombatWeeklyFinish")]
	MsgCsSimCombatWeeklyFinish = 11844,
	[OriginalName("MSG_SC_SimCombatWeeklyFinish")]
	MsgScSimCombatWeeklyFinish = 11845,
	[OriginalName("MSG_SC_SimCombatWeeklyUpdateA")]
	MsgScSimCombatWeeklyUpdateA = 11846,
	[OriginalName("MSG_SC_SimCombatWeeklyUpdateB")]
	MsgScSimCombatWeeklyUpdateB = 11847,
	[OriginalName("MSG_SC_SimCombatWeeklyIpUpdate")]
	MsgScSimCombatWeeklyIpUpdate = 11848,
	[OriginalName("MSG_CS_SimCombatRogue")]
	MsgCsSimCombatRogue = 11850,
	[OriginalName("MSG_SC_SimCombatRogue")]
	MsgScSimCombatRogue = 11851,
	[OriginalName("MSG_SC_SimCombatRogueExStage")]
	MsgScSimCombatRogueExStage = 11852,
	[OriginalName("MSG_SC_SimCombatRogueShop")]
	MsgScSimCombatRogueShop = 11853,
	[OriginalName("MSG_SC_SimCombatRogueExEnd")]
	MsgScSimCombatRogueExEnd = 11854,
	[OriginalName("MSG_CS_SimCombatRogueSelectBuff")]
	MsgCsSimCombatRogueSelectBuff = 11856,
	[OriginalName("MSG_SC_SimCombatRogueSelectBuff")]
	MsgScSimCombatRogueSelectBuff = 11857,
	[OriginalName("MSG_CS_SimCombatRogueReset")]
	MsgCsSimCombatRogueReset = 11858,
	[OriginalName("MSG_SC_SimCombatRogueReset")]
	MsgScSimCombatRogueReset = 11859,
	[OriginalName("MSG_SC_SimCombatRogueRate")]
	MsgScSimCombatRogueRate = 11860,
	[OriginalName("MSG_CS_SimCombatRogueSell")]
	MsgCsSimCombatRogueSell = 11861,
	[OriginalName("MSG_SC_SimCombatRogueSell")]
	MsgScSimCombatRogueSell = 11862,
	[OriginalName("MSG_SC_SimCombatRogueAddBuffItem")]
	MsgScSimCombatRogueAddBuffItem = 11863,
	[OriginalName("MSG_SC_SimCombatRogueCurrProp")]
	MsgScSimCombatRogueCurrProp = 11864,
	[OriginalName("MSG_CS_SimCombatRogueSelectGroupId")]
	MsgCsSimCombatRogueSelectGroupId = 11865,
	[OriginalName("MSG_SC_SimCombatRogueSelectGroupId")]
	MsgScSimCombatRogueSelectGroupId = 11866,
	[OriginalName("MSG_CS_SimCombatTutorialInfo")]
	MsgCsSimCombatTutorialInfo = 11870,
	[OriginalName("MSG_SC_SimCombatTutorialInfo")]
	MsgScSimCombatTutorialInfo = 11871,
	[OriginalName("MSG_CS_SimCombatTutorialChapterGetReward")]
	MsgCsSimCombatTutorialChapterGetReward = 11872,
	[OriginalName("MSG_SC_SimCombatTutorialChapterGetReward")]
	MsgScSimCombatTutorialChapterGetReward = 11873,
	[OriginalName("MSG_CS_SimCombatTutorialMarkGetReward")]
	MsgCsSimCombatTutorialMarkGetReward = 11874,
	[OriginalName("MSG_SC_SimCombatTutorialMarkGetReward")]
	MsgScSimCombatTutorialMarkGetReward = 11875,
	[OriginalName("MSG_CS_SimCombatTutorialInfoV2")]
	MsgCsSimCombatTutorialInfoV2 = 11876,
	[OriginalName("MSG_SC_SimCombatTutorialInfoV2")]
	MsgScSimCombatTutorialInfoV2 = 11877,
	[OriginalName("MSG_CS_SimCombatTutorialChapterGetRewardV2")]
	MsgCsSimCombatTutorialChapterGetRewardV2 = 11878,
	[OriginalName("MSG_SC_SimCombatTutorialChapterGetRewardV2")]
	MsgScSimCombatTutorialChapterGetRewardV2 = 11879,
	[OriginalName("MSG_CS_SimCombatTutorialSectionGetRewardV2")]
	MsgCsSimCombatTutorialSectionGetRewardV2 = 11880,
	[OriginalName("MSG_SC_SimCombatTutorialSectionGetRewardV2")]
	MsgScSimCombatTutorialSectionGetRewardV2 = 11881,
	[OriginalName("MSG_SC_SimCombatTutorialSectionChange")]
	MsgScSimCombatTutorialSectionChange = 11882,
	[OriginalName("MSG_CS_SimCombatMythicConfirmNewPass")]
	MsgCsSimCombatMythicConfirmNewPass = 11885,
	[OriginalName("MSG_SC_SimCombatMythicConfirmNewPass")]
	MsgScSimCombatMythicConfirmNewPass = 11886,
	[OriginalName("MSG_CS_SimCombatMythicClaimLevelReward")]
	MsgCsSimCombatMythicClaimLevelReward = 11887,
	[OriginalName("MSG_SC_SimCombatMythicClaimLevelReward")]
	MsgScSimCombatMythicClaimLevelReward = 11888,
	[OriginalName("MSG_SC_SimCombatMythicWeekRefresh")]
	MsgScSimCombatMythicWeekRefresh = 11889,
	[OriginalName("MSG_CS_SimCombatMythicInfo")]
	MsgCsSimCombatMythicInfo = 11890,
	[OriginalName("MSG_SC_SimCombatMythicInfo")]
	MsgScSimCombatMythicInfo = 11891,
	[OriginalName("MSG_CS_SimCombatMythicFinish")]
	MsgCsSimCombatMythicFinish = 11892,
	[OriginalName("MSG_SC_SimCombatMythicFinish")]
	MsgScSimCombatMythicFinish = 11893,
	[OriginalName("MSG_SC_SimCombatMythicUpdate")]
	MsgScSimCombatMythicUpdate = 11894,
	[OriginalName("MSG_CS_SimCombatResourceInfo")]
	MsgCsSimCombatResourceInfo = 11895,
	[OriginalName("MSG_SC_SimCombatResourceInfo")]
	MsgScSimCombatResourceInfo = 11896,
	[OriginalName("MSG_SC_SimCombatResourceUpdate")]
	MsgScSimCombatResourceUpdate = 11897,
	[OriginalName("MSG_CS_UavRevelant")]
	MsgCsUavRevelant = 11900,
	[OriginalName("MSG_SC_UavRevelant")]
	MsgScUavRevelant = 11901,
	[OriginalName("MSG_CS_UavArmLevelUp")]
	MsgCsUavArmLevelUp = 11904,
	[OriginalName("MSG_SC_UavArmLevelUp")]
	MsgScUavArmLevelUp = 11905,
	[OriginalName("MSG_CS_UavArmInstall")]
	MsgCsUavArmInstall = 11906,
	[OriginalName("MSG_SC_UavArmInstall")]
	MsgScUavArmInstall = 11907,
	[OriginalName("MSG_CS_UnlockUavArm")]
	MsgCsUnlockUavArm = 11908,
	[OriginalName("MSG_SC_UnlockUavArm")]
	MsgScUnlockUavArm = 11909,
	[OriginalName("MSG_CS_UavUpGrade")]
	MsgCsUavUpGrade = 11910,
	[OriginalName("MSG_SC_UavUpGrade")]
	MsgScUavUpGrade = 11911,
	[OriginalName("MSG_CS_SimCombatWeekInfo")]
	MsgCsSimCombatWeekInfo = 11920,
	[OriginalName("MSG_SC_SimCombatWeekInfo")]
	MsgScSimCombatWeekInfo = 11921,
	[OriginalName("MSG_CS_SimCombatWeekStart")]
	MsgCsSimCombatWeekStart = 11922,
	[OriginalName("MSG_SC_SimCombatWeekStart")]
	MsgScSimCombatWeekStart = 11923,
	[OriginalName("MSG_SC_SimCombatWeekStepBscore")]
	MsgScSimCombatWeekStepBscore = 11924,
	[OriginalName("MSG_CS_SimCombatWeekRetreat")]
	MsgCsSimCombatWeekRetreat = 11925,
	[OriginalName("MSG_SC_SimCombatWeekRetreat")]
	MsgScSimCombatWeekRetreat = 11926,
	[OriginalName("MSG_SC_SimCombatWeekUpdateA")]
	MsgScSimCombatWeekUpdateA = 11927,
	[OriginalName("MSG_CS_SimCombatWeekStartstep")]
	MsgCsSimCombatWeekStartstep = 11928,
	[OriginalName("MSG_SC_SimCombatWeekStartstep")]
	MsgScSimCombatWeekStartstep = 11929,
	[OriginalName("MSG_CS_SimCombatWeekStartNextStorey")]
	MsgCsSimCombatWeekStartNextStorey = 11931,
	[OriginalName("MSG_SC_SimCombatWeekStartNextStorey")]
	MsgScSimCombatWeekStartNextStorey = 11932,
	[OriginalName("MSG_CS_SimCombatWeekQuit")]
	MsgCsSimCombatWeekQuit = 11933,
	[OriginalName("MSG_SC_SimCombatWeekQuit")]
	MsgScSimCombatWeekQuit = 11934,
	[OriginalName("MSG_CS_SimCombatWeekRaid")]
	MsgCsSimCombatWeekRaid = 11935,
	[OriginalName("MSG_SC_SimCombatWeekRaid")]
	MsgScSimCombatWeekRaid = 11936,
	[OriginalName("MSG_SC_SimCombatWeekSwitchBoss")]
	MsgScSimCombatWeekSwitchBoss = 11937,
	[OriginalName("MSG_CS_UnlockFinalMode")]
	MsgCsUnlockFinalMode = 11938,
	[OriginalName("MSG_SC_UnlockFinalMode")]
	MsgScUnlockFinalMode = 11939,
	[OriginalName("MSG_SC_SimCombatWeekRefreshNtf")]
	MsgScSimCombatWeekRefreshNtf = 11940,
	[OriginalName("MSG_CS_Lounge")]
	MsgCsLounge = 12000,
	[OriginalName("MSG_SC_Lounge")]
	MsgScLounge = 12001,
	[OriginalName("MSG_SC_LoungeNewCharacter")]
	MsgScLoungeNewCharacter = 12003,
	[OriginalName("MSG_SC_LoungeAddFavor")]
	MsgScLoungeAddFavor = 12004,
	[OriginalName("MSG_SC_LoungeDating")]
	MsgScLoungeDating = 12007,
	[OriginalName("MSG_CS_LoungeDatingAction")]
	MsgCsLoungeDatingAction = 12008,
	[OriginalName("MSG_SC_LoungeDatingAction")]
	MsgScLoungeDatingAction = 12009,
	[OriginalName("MSG_CS_LoungeSendLetter")]
	MsgCsLoungeSendLetter = 12010,
	[OriginalName("MSG_SC_LoungeSendLetter")]
	MsgScLoungeSendLetter = 12011,
	[OriginalName("MSG_SC_LoungeRefreshLetter")]
	MsgScLoungeRefreshLetter = 12012,
	[OriginalName("MSG_CS_LoungeTouch")]
	MsgCsLoungeTouch = 12013,
	[OriginalName("MSG_SC_LoungeTouch")]
	MsgScLoungeTouch = 12014,
	[OriginalName("MSG_CS_LoungeStartAction")]
	MsgCsLoungeStartAction = 12015,
	[OriginalName("MSG_SC_LoungeStartAction")]
	MsgScLoungeStartAction = 12016,
	[OriginalName("MSG_CS_LoungePlaceFurniture")]
	MsgCsLoungePlaceFurniture = 12017,
	[OriginalName("MSG_SC_LoungePlaceFurniture")]
	MsgScLoungePlaceFurniture = 12018,
	[OriginalName("MSG_SC_LoungeNewFurniture")]
	MsgScLoungeNewFurniture = 12019,
	[OriginalName("MSG_CS_LoungeGetFurnitures")]
	MsgCsLoungeGetFurnitures = 12020,
	[OriginalName("MSG_SC_LoungeGetFurnitures")]
	MsgScLoungeGetFurnitures = 12021,
	[OriginalName("MSG_CS_LoungeInviteLeave")]
	MsgCsLoungeInviteLeave = 12022,
	[OriginalName("MSG_SC_LoungeInviteLeave")]
	MsgScLoungeInviteLeave = 12023,
	[OriginalName("MSG_CS_LoungeMark")]
	MsgCsLoungeMark = 12024,
	[OriginalName("MSG_SC_LoungeMark")]
	MsgScLoungeMark = 12025,
	[OriginalName("MSG_SC_LoungeNewScence")]
	MsgScLoungeNewScence = 12028,
	[OriginalName("MSG_CS_LoungeGetGiftTask")]
	MsgCsLoungeGetGiftTask = 12029,
	[OriginalName("MSG_SC_LoungeGetGiftTask")]
	MsgScLoungeGetGiftTask = 12030,
	[OriginalName("MSG_CS_LoungeDatingGift")]
	MsgCsLoungeDatingGift = 12031,
	[OriginalName("MSG_SC_LoungeDatingGift")]
	MsgScLoungeDatingGift = 12032,
	[OriginalName("MSG_CS_LoungeInviteState")]
	MsgCsLoungeInviteState = 12033,
	[OriginalName("MSG_SC_LoungeInviteState")]
	MsgScLoungeInviteState = 12034,
	[OriginalName("MSG_SC_LoungeInvite")]
	MsgScLoungeInvite = 12035,
	[OriginalName("MSG_CS_LoungeChangeClothes")]
	MsgCsLoungeChangeClothes = 12036,
	[OriginalName("MSG_SC_LoungeChangeClothes")]
	MsgScLoungeChangeClothes = 12037,
	[OriginalName("MSG_CS_LoungeInteraction")]
	MsgCsLoungeInteraction = 12038,
	[OriginalName("MSG_SC_LoungeInteraction")]
	MsgScLoungeInteraction = 12039,
	[OriginalName("MSG_CS_LoungeUnlockRoom")]
	MsgCsLoungeUnlockRoom = 12040,
	[OriginalName("MSG_CS_DarkZoneLineUps")]
	MsgCsDarkZoneLineUps = 12100,
	[OriginalName("MSG_SC_DarkZoneLineUps")]
	MsgScDarkZoneLineUps = 12101,
	[OriginalName("MSG_CS_DarkZoneLineUp")]
	MsgCsDarkZoneLineUp = 12102,
	[OriginalName("MSG_SC_DarkZoneLineUp")]
	MsgScDarkZoneLineUp = 12103,
	[OriginalName("MSG_CS_DarkZoneLineUpMark")]
	MsgCsDarkZoneLineUpMark = 12104,
	[OriginalName("MSG_SC_DarkZoneLineUpMark")]
	MsgScDarkZoneLineUpMark = 12105,
	[OriginalName("MSG_CS_DarkZoneStorage")]
	MsgCsDarkZoneStorage = 12106,
	[OriginalName("MSG_SC_DarkZoneStorage")]
	MsgScDarkZoneStorage = 12107,
	[OriginalName("MSG_SC_DarkZoneNewEquip")]
	MsgScDarkZoneNewEquip = 12108,
	[OriginalName("MSG_SC_DarkZoneUpdateOther")]
	MsgScDarkZoneUpdateOther = 12109,
	[OriginalName("MSG_CS_DarkZoneStorageMove")]
	MsgCsDarkZoneStorageMove = 12110,
	[OriginalName("MSG_SC_DarkZoneStorageMove")]
	MsgScDarkZoneStorageMove = 12111,
	[OriginalName("MSG_CS_DarkZoneEquip")]
	MsgCsDarkZoneEquip = 12112,
	[OriginalName("MSG_SC_DarkZoneEquip")]
	MsgScDarkZoneEquip = 12113,
	[OriginalName("MSG_CS_DarkZoneSystem")]
	MsgCsDarkZoneSystem = 12114,
	[OriginalName("MSG_SC_DarkZoneSystem")]
	MsgScDarkZoneSystem = 12115,
	[OriginalName("MSG_CS_DarkZoneSell")]
	MsgCsDarkZoneSell = 12116,
	[OriginalName("MSG_SC_DarkZoneSell")]
	MsgScDarkZoneSell = 12117,
	[OriginalName("MSG_SC_DarkZoneNpcFavorUpdate")]
	MsgScDarkZoneNpcFavorUpdate = 12120,
	[OriginalName("MSG_CS_DarkZoneAcceptQuestGroup")]
	MsgCsDarkZoneAcceptQuestGroup = 12121,
	[OriginalName("MSG_SC_DarkZoneAcceptQuestGroup")]
	MsgScDarkZoneAcceptQuestGroup = 12122,
	[OriginalName("MSG_CS_DarkZoneGiveUpQuestGroup")]
	MsgCsDarkZoneGiveUpQuestGroup = 12123,
	[OriginalName("MSG_SC_DarkZoneGiveUpQuestGroup")]
	MsgScDarkZoneGiveUpQuestGroup = 12124,
	[OriginalName("MSG_CS_DarkZoneTakeQuestReward")]
	MsgCsDarkZoneTakeQuestReward = 12125,
	[OriginalName("MSG_SC_DarkZoneTakeQuestReward")]
	MsgScDarkZoneTakeQuestReward = 12126,
	[OriginalName("MSG_CS_DarkZoneRefreshDailyQuest")]
	MsgCsDarkZoneRefreshDailyQuest = 12127,
	[OriginalName("MSG_SC_DarkZoneRefreshDailyQuest")]
	MsgScDarkZoneRefreshDailyQuest = 12128,
	[OriginalName("MSG_SC_DarkZoneQuestGroupsUpdate")]
	MsgScDarkZoneQuestGroupsUpdate = 12129,
	[OriginalName("MSG_SC_DarkZoneQuestCounterUpdate")]
	MsgScDarkZoneQuestCounterUpdate = 12132,
	[OriginalName("MSG_CS_DarkZoneProductMod")]
	MsgCsDarkZoneProductMod = 12133,
	[OriginalName("MSG_SC_DarkZoneProductMod")]
	MsgScDarkZoneProductMod = 12134,
	[OriginalName("MSG_SC_DarkZoneSeriesQuestRefresh")]
	MsgScDarkZoneSeriesQuestRefresh = 12135,
	[OriginalName("MSG_SC_DarkZoneDropGoodsRefresh")]
	MsgScDarkZoneDropGoodsRefresh = 12136,
	[OriginalName("MSG_CS_DarkZoneBuyStorage")]
	MsgCsDarkZoneBuyStorage = 12130,
	[OriginalName("MSG_SC_DarkZoneBuyStorage")]
	MsgScDarkZoneBuyStorage = 12131,
	[OriginalName("MSG_CS_DarkZoneExploreInfo")]
	MsgCsDarkZoneExploreInfo = 12137,
	[OriginalName("MSG_SC_DarkZoneExploreInfo")]
	MsgScDarkZoneExploreInfo = 12138,
	[OriginalName("MSG_CS_DarkZoneSettleInfo")]
	MsgCsDarkZoneSettleInfo = 12139,
	[OriginalName("MSG_SC_DarkZoneSettleInfo")]
	MsgScDarkZoneSettleInfo = 12140,
	[OriginalName("MSG_CS_DarkZoneEndlessQuest")]
	MsgCsDarkZoneEndlessQuest = 12141,
	[OriginalName("MSG_SC_DarkZoneEndlessQuest")]
	MsgScDarkZoneEndlessQuest = 12142,
	[OriginalName("MSG_CS_DarkZoneEndlessWish")]
	MsgCsDarkZoneEndlessWish = 12143,
	[OriginalName("MSG_SC_DarkZoneEndlessWish")]
	MsgScDarkZoneEndlessWish = 12144,
	[OriginalName("MSG_CS_DarkZoneQuestModeInfo")]
	MsgCsDarkZoneQuestModeInfo = 12145,
	[OriginalName("MSG_SC_DarkZoneQuestModeInfo")]
	MsgScDarkZoneQuestModeInfo = 12146,
	[OriginalName("MSG_CS_DarkZoneGetUnlockEggStage")]
	MsgCsDarkZoneGetUnlockEggStage = 12147,
	[OriginalName("MSG_SC_DarkZoneGetUnlockEggStage")]
	MsgScDarkZoneGetUnlockEggStage = 12148,
	[OriginalName("MSG_CS_DarkZoneUnlockEggStage")]
	MsgCsDarkZoneUnlockEggStage = 12149,
	[OriginalName("MSG_SC_DarkZoneUnlockEggStage")]
	MsgScDarkZoneUnlockEggStage = 12150,
	[OriginalName("MSG_CS_DarkZoneSetLineUp")]
	MsgCsDarkZoneSetLineUp = 12151,
	[OriginalName("MSG_SC_DarkZoneSetLineUp")]
	MsgScDarkZoneSetLineUp = 12152,
	[OriginalName("MSG_CS_DarkZoneEthnicRaid")]
	MsgCsDarkZoneEthnicRaid = 12153,
	[OriginalName("MSG_SC_DarkZoneEthnicRaid")]
	MsgScDarkZoneEthnicRaid = 12154,
	[OriginalName("MSG_CS_DarkZoneMarch")]
	MsgCsDarkZoneMarch = 12190,
	[OriginalName("MSG_SC_DarkZoneMarch")]
	MsgScDarkZoneMarch = 12191,
	[OriginalName("MSG_SC_DarkZoneFinished")]
	MsgScDarkZoneFinished = 12194,
	[OriginalName("MSG_CS_DarkZoneSeriesQuestAccept")]
	MsgCsDarkZoneSeriesQuestAccept = 12195,
	[OriginalName("MSG_SC_DarkZoneSeriesQuestAccept")]
	MsgScDarkZoneSeriesQuestAccept = 12196,
	[OriginalName("MSG_SC_DarkZoneSeasonQuestUpdate")]
	MsgScDarkZoneSeasonQuestUpdate = 12197,
	[OriginalName("MSG_SC_DarkZoneSeasonSettle")]
	MsgScDarkZoneSeasonSettle = 12198,
	[OriginalName("MSG_SC_DarkZoneTeleport")]
	MsgScDarkZoneTeleport = 12199,
	[OriginalName("MSG_CS_DarkZoneSeasonQuests")]
	MsgCsDarkZoneSeasonQuests = 12180,
	[OriginalName("MSG_SC_DarkZoneSeasonQuests")]
	MsgScDarkZoneSeasonQuests = 12181,
	[OriginalName("MSG_CS_DarkZoneSeasonSettleDone")]
	MsgCsDarkZoneSeasonSettleDone = 12182,
	[OriginalName("MSG_SC_DarkZoneSeasonSettleDone")]
	MsgScDarkZoneSeasonSettleDone = 12183,
	[OriginalName("MSG_CS_DarkZoneSeasonSettle")]
	MsgCsDarkZoneSeasonSettle = 12184,
	[OriginalName("MSG_CS_DarkZoneMonthly")]
	MsgCsDarkZoneMonthly = 12185,
	[OriginalName("MSG_SC_DarkZoneMonthly")]
	MsgScDarkZoneMonthly = 12186,
	[OriginalName("MSG_SC_DarkZoneInternalEnd")]
	MsgScDarkZoneInternalEnd = 12187,
	[OriginalName("MSG_CS_DarkZoneStageUsableGuns")]
	MsgCsDarkZoneStageUsableGuns = 12188,
	[OriginalName("MSG_SC_DarkZoneStageUsableGuns")]
	MsgScDarkZoneStageUsableGuns = 12189,
	[OriginalName("MSG_CS_RecordRoom")]
	MsgCsRecordRoom = 12200,
	[OriginalName("MSG_SC_RecordRoom")]
	MsgScRecordRoom = 12201,
	[OriginalName("MSG_CS_RecordRoomUnLockDetail")]
	MsgCsRecordRoomUnLockDetail = 12202,
	[OriginalName("MSG_SC_RecordRoomUnLockDetail")]
	MsgScRecordRoomUnLockDetail = 12203,
	[OriginalName("MSG_CS_RecordRoomGetDetailReward")]
	MsgCsRecordRoomGetDetailReward = 12204,
	[OriginalName("MSG_SC_RecordRoomGetDetailReward")]
	MsgScRecordRoomGetDetailReward = 12205,
	[OriginalName("MSG_CS_GetBattlepassInfo")]
	MsgCsGetBattlepassInfo = 12300,
	[OriginalName("MSG_SC_GetBattlepassInfo")]
	MsgScGetBattlepassInfo = 12301,
	[OriginalName("MSG_CS_GetBattlepassReward")]
	MsgCsGetBattlepassReward = 12302,
	[OriginalName("MSG_SC_GetBattlepassReward")]
	MsgScGetBattlepassReward = 12303,
	[OriginalName("MSG_CS_BattlepassAcquire")]
	MsgCsBattlepassAcquire = 12304,
	[OriginalName("MSG_SC_BattlepassAcquire")]
	MsgScBattlepassAcquire = 12305,
	[OriginalName("MSG_CS_BattlepassFirstIn")]
	MsgCsBattlepassFirstIn = 12306,
	[OriginalName("MSG_SC_BattlepassFirstIn")]
	MsgScBattlepassFirstIn = 12307,
	[OriginalName("MSG_SC_BattlepassLvUp")]
	MsgScBattlepassLvUp = 12308,
	[OriginalName("MSG_CS_BattlepassGetExtraReward")]
	MsgCsBattlepassGetExtraReward = 12309,
	[OriginalName("MSG_SC_BattlepassGetExtraReward")]
	MsgScBattlepassGetExtraReward = 12310,
	[OriginalName("MSG_SC_BattlepassStatusChange")]
	MsgScBattlepassStatusChange = 12311,
	[OriginalName("MSG_CS_BattlepassGetDailyTask")]
	MsgCsBattlepassGetDailyTask = 12312,
	[OriginalName("MSG_SC_BattlepassGetDailyTask")]
	MsgScBattlepassGetDailyTask = 12313,
	[OriginalName("MSG_CS_BattlepassReleaseTask")]
	MsgCsBattlepassReleaseTask = 12314,
	[OriginalName("MSG_SC_BattlepassReleaseTask")]
	MsgScBattlepassReleaseTask = 12315,
	[OriginalName("MSG_CS_BattlepassAcceptTask")]
	MsgCsBattlepassAcceptTask = 12316,
	[OriginalName("MSG_SC_BattlepassAcceptTask")]
	MsgScBattlepassAcceptTask = 12317,
	[OriginalName("MSG_CS_BattlepassTaskDetail")]
	MsgCsBattlepassTaskDetail = 12318,
	[OriginalName("MSG_SC_BattlepassTaskDetail")]
	MsgScBattlepassTaskDetail = 12319,
	[OriginalName("MSG_SC_BattlepassTaskRewardGetNotice")]
	MsgScBattlepassTaskRewardGetNotice = 12320,
	[OriginalName("MSG_CS_BattlepassGetShareTaskReward")]
	MsgCsBattlepassGetShareTaskReward = 12321,
	[OriginalName("MSG_SC_BattlepassGetShareTaskReward")]
	MsgScBattlepassGetShareTaskReward = 12322,
	[OriginalName("MSG_SC_BattlepassBroadcastTask")]
	MsgScBattlepassBroadcastTask = 12323,
	[OriginalName("MSG_CS_BattlepassRefreshTask")]
	MsgCsBattlepassRefreshTask = 12327,
	[OriginalName("MSG_SC_BattlepassRefreshTask")]
	MsgScBattlepassRefreshTask = 12328,
	[OriginalName("MSG_SC_BattlepassShareJoin")]
	MsgScBattlepassShareJoin = 12329,
	[OriginalName("MSG_SC_BattlepassWeeklyTaskRefresh")]
	MsgScBattlepassWeeklyTaskRefresh = 12330,
	[OriginalName("MSG_CS_GetBattlepassInfoTimeLimit")]
	MsgCsGetBattlepassInfoTimeLimit = 12331,
	[OriginalName("MSG_SC_GetBattlepassInfoTimeLimit")]
	MsgScGetBattlepassInfoTimeLimit = 12332,
	[OriginalName("MSG_CS_GetBattlepassRewardTimeLimit")]
	MsgCsGetBattlepassRewardTimeLimit = 12333,
	[OriginalName("MSG_SC_GetBattlepassRewardTimeLimit")]
	MsgScGetBattlepassRewardTimeLimit = 12334,
	[OriginalName("MSG_SC_BattlepassLvUpTimeLimit")]
	MsgScBattlepassLvUpTimeLimit = 12335,
	[OriginalName("MSG_SC_BattlepassStatusChangeTimeLimit")]
	MsgScBattlepassStatusChangeTimeLimit = 12336,
	[OriginalName("MSG_SC_BattlepassWeeklyTaskRefreshTimeLimit")]
	MsgScBattlepassWeeklyTaskRefreshTimeLimit = 12337,
	[OriginalName("MSG_SC_BattlepassTimeLimitAcquire")]
	MsgScBattlepassTimeLimitAcquire = 12338,
	[OriginalName("MSG_CS_BattlepassFirstInTimeLimit")]
	MsgCsBattlepassFirstInTimeLimit = 12339,
	[OriginalName("MSG_SC_BattlepassFirstInTimeLimit")]
	MsgScBattlepassFirstInTimeLimit = 12340,
	[OriginalName("MSG_SC_BattlepassGetExtraRewardTimeLimit")]
	MsgScBattlepassGetExtraRewardTimeLimit = 12341,
	[OriginalName("MSG_CS_GetBattlepassInfoCommon")]
	MsgCsGetBattlepassInfoCommon = 12350,
	[OriginalName("MSG_SC_GetBattlepassInfoCommon")]
	MsgScGetBattlepassInfoCommon = 12351,
	[OriginalName("MSG_CS_GetBattlepassRewardCommon")]
	MsgCsGetBattlepassRewardCommon = 12352,
	[OriginalName("MSG_SC_GetBattlepassRewardCommon")]
	MsgScGetBattlepassRewardCommon = 12353,
	[OriginalName("MSG_SC_BattlepassLvUpCommon")]
	MsgScBattlepassLvUpCommon = 12354,
	[OriginalName("MSG_SC_BattlepassStatusChangeCommon")]
	MsgScBattlepassStatusChangeCommon = 12355,
	[OriginalName("MSG_SC_BattlepassWeeklyTaskRefreshCommon")]
	MsgScBattlepassWeeklyTaskRefreshCommon = 12356,
	[OriginalName("MSG_SC_BattlepassCommonAcquire")]
	MsgScBattlepassCommonAcquire = 12357,
	[OriginalName("MSG_CS_BattlepassFirstInCommon")]
	MsgCsBattlepassFirstInCommon = 12358,
	[OriginalName("MSG_SC_BattlepassFirstInCommon")]
	MsgScBattlepassFirstInCommon = 12359,
	[OriginalName("MSG_SC_BattlepassGetExtraRewardCommon")]
	MsgScBattlepassGetExtraRewardCommon = 12360,
	[OriginalName("MSG_CS_ThemeInspirationCollectionInfo")]
	MsgCsThemeInspirationCollectionInfo = 12396,
	[OriginalName("MSG_SC_ThemeInspirationCollectionInfo")]
	MsgScThemeInspirationCollectionInfo = 12397,
	[OriginalName("MSG_CS_ThemeCheckInQuestionInfo")]
	MsgCsThemeCheckInQuestionInfo = 12398,
	[OriginalName("MSG_SC_ThemeCheckInQuestionInfo")]
	MsgScThemeCheckInQuestionInfo = 12399,
	[OriginalName("MSG_CS_ThemeActivityInfo")]
	MsgCsThemeActivityInfo = 12400,
	[OriginalName("MSG_SC_ThemeActivityInfo")]
	MsgScThemeActivityInfo = 12401,
	[OriginalName("MSG_CS_ThemeAnswerQuestion")]
	MsgCsThemeAnswerQuestion = 12402,
	[OriginalName("MSG_SC_ThemeAnswerQuestion")]
	MsgScThemeAnswerQuestion = 12403,
	[OriginalName("MSG_CS_TakeWarmUpPhaseReward")]
	MsgCsTakeWarmUpPhaseReward = 12404,
	[OriginalName("MSG_SC_TakeWarmUpPhaseReward")]
	MsgScTakeWarmUpPhaseReward = 12405,
	[OriginalName("MSG_SC_ThemeWarmUpPhaseUpdate")]
	MsgScThemeWarmUpPhaseUpdate = 12406,
	[OriginalName("MSG_SC_ThemeWarmUpPointUpdate")]
	MsgScThemeWarmUpPointUpdate = 12407,
	[OriginalName("MSG_CS_MonopolyInfo")]
	MsgCsMonopolyInfo = 12408,
	[OriginalName("MSG_SC_MonopolyInfo")]
	MsgScMonopolyInfo = 12409,
	[OriginalName("MSG_CS_ActiveInspiration")]
	MsgCsActiveInspiration = 12410,
	[OriginalName("MSG_SC_ActiveInspiration")]
	MsgScActiveInspiration = 12411,
	[OriginalName("MSG_CS_InspirationOrders")]
	MsgCsInspirationOrders = 12412,
	[OriginalName("MSG_SC_InspirationOrders")]
	MsgScInspirationOrders = 12413,
	[OriginalName("MSG_CS_AddInspirationOrder")]
	MsgCsAddInspirationOrder = 12414,
	[OriginalName("MSG_SC_AddInspirationOrder")]
	MsgScAddInspirationOrder = 12415,
	[OriginalName("MSG_CS_CancelInspirationOrder")]
	MsgCsCancelInspirationOrder = 12416,
	[OriginalName("MSG_SC_CancelInspirationOrder")]
	MsgScCancelInspirationOrder = 12417,
	[OriginalName("MSG_CS_ExchangeInspiration")]
	MsgCsExchangeInspiration = 12418,
	[OriginalName("MSG_SC_ExchangeInspiration")]
	MsgScExchangeInspiration = 12419,
	[OriginalName("MSG_CS_RefreshInspirationOrder")]
	MsgCsRefreshInspirationOrder = 12420,
	[OriginalName("MSG_SC_RefreshInspirationOrder")]
	MsgScRefreshInspirationOrder = 12421,
	[OriginalName("MSG_CS_ConfirmExchange")]
	MsgCsConfirmExchange = 12422,
	[OriginalName("MSG_SC_ConfirmExchange")]
	MsgScConfirmExchange = 12423,
	[OriginalName("MSG_CS_MonopolyStart")]
	MsgCsMonopolyStart = 12424,
	[OriginalName("MSG_SC_MonopolyStart")]
	MsgScMonopolyStart = 12425,
	[OriginalName("MSG_CS_MonopolyOp")]
	MsgCsMonopolyOp = 12426,
	[OriginalName("MSG_SC_MonopolyOp")]
	MsgScMonopolyOp = 12427,
	[OriginalName("MSG_SC_MonopolyPlayerUpdate")]
	MsgScMonopolyPlayerUpdate = 12428,
	[OriginalName("MSG_SC_MonopolyRoomUpdate")]
	MsgScMonopolyRoomUpdate = 12429,
	[OriginalName("MSG_SC_MonopolyFinish")]
	MsgScMonopolyFinish = 12430,
	[OriginalName("MSG_CS_MonopolyRestore")]
	MsgCsMonopolyRestore = 12431,
	[OriginalName("MSG_SC_MonopolyRestore")]
	MsgScMonopolyRestore = 12432,
	[OriginalName("MSG_CS_MonopolyClose")]
	MsgCsMonopolyClose = 12433,
	[OriginalName("MSG_SC_MonopolyClose")]
	MsgScMonopolyClose = 12434,
	[OriginalName("MSG_SC_MonopolyGunsStatusData")]
	MsgScMonopolyGunsStatusData = 12435,
	[OriginalName("MSG_SC_MonopolySettle")]
	MsgScMonopolySettle = 12436,
	[OriginalName("MSG_CS_MonopolySettle")]
	MsgCsMonopolySettle = 12437,
	[OriginalName("MSG_CS_MonopolyRaid")]
	MsgCsMonopolyRaid = 12438,
	[OriginalName("MSG_SC_MonopolyRaid")]
	MsgScMonopolyRaid = 12439,
	[OriginalName("MSG_CS_InspirationInfo")]
	MsgCsInspirationInfo = 12440,
	[OriginalName("MSG_SC_InspirationInfo")]
	MsgScInspirationInfo = 12441,
	[OriginalName("MSG_SC_MonopolyEvent")]
	MsgScMonopolyEvent = 12442,
	[OriginalName("MSG_CS_BingoInfo")]
	MsgCsBingoInfo = 12443,
	[OriginalName("MSG_SC_BingoInfo")]
	MsgScBingoInfo = 12444,
	[OriginalName("MSG_CS_BingoScratch")]
	MsgCsBingoScratch = 12445,
	[OriginalName("MSG_SC_BingoScratch")]
	MsgScBingoScratch = 12446,
	[OriginalName("MSG_CS_SimCafeOrder")]
	MsgCsSimCafeOrder = 12450,
	[OriginalName("MSG_SC_SimCafeOrder")]
	MsgScSimCafeOrder = 12451,
	[OriginalName("MSG_CS_SimCafeDropTimeout")]
	MsgCsSimCafeDropTimeout = 12452,
	[OriginalName("MSG_SC_SimCafeDropTimeout")]
	MsgScSimCafeDropTimeout = 12453,
	[OriginalName("MSG_CS_SimCafeSynthesisCollectOne")]
	MsgCsSimCafeSynthesisCollectOne = 12454,
	[OriginalName("MSG_SC_SimCafeSynthesisCollectOne")]
	MsgScSimCafeSynthesisCollectOne = 12455,
	[OriginalName("MSG_CS_SimCafeComposeResult")]
	MsgCsSimCafeComposeResult = 12456,
	[OriginalName("MSG_SC_SimCafeComposeResult")]
	MsgScSimCafeComposeResult = 12457,
	[OriginalName("MSG_CS_SimCafeMenuUp")]
	MsgCsSimCafeMenuUp = 12458,
	[OriginalName("MSG_SC_SimCafeMenuUp")]
	MsgScSimCafeMenuUp = 12459,
	[OriginalName("MSG_CS_SimCafeStoreUp")]
	MsgCsSimCafeStoreUp = 12460,
	[OriginalName("MSG_SC_SimCafeStoreUp")]
	MsgScSimCafeStoreUp = 12461,
	[OriginalName("MSG_CS_SimCafeExhangeCoin")]
	MsgCsSimCafeExhangeCoin = 12464,
	[OriginalName("MSG_SC_SimCafeExhangeCoin")]
	MsgScSimCafeExhangeCoin = 12465,
	[OriginalName("MSG_SC_SimCafeSaleRecipeUpdate")]
	MsgScSimCafeSaleRecipeUpdate = 12466,
	[OriginalName("MSG_CS_GetSimCafeWarmUpInfo")]
	MsgCsGetSimCafeWarmUpInfo = 12467,
	[OriginalName("MSG_SC_GetSimCafeWarmUpInfo")]
	MsgScGetSimCafeWarmUpInfo = 12468,
	[OriginalName("MSG_CS_SimCafeTakeWarmUpReward")]
	MsgCsSimCafeTakeWarmUpReward = 12469,
	[OriginalName("MSG_SC_SimCafeTakeWarmUpReward")]
	MsgScSimCafeTakeWarmUpReward = 12470,
	[OriginalName("MSG_SC_SimCafeDailyWarmUpRefresh")]
	MsgScSimCafeDailyWarmUpRefresh = 12471,
	[OriginalName("MSG_CS_SimCafeUpgrade")]
	MsgCsSimCafeUpgrade = 12472,
	[OriginalName("MSG_SC_SimCafeUpgrade")]
	MsgScSimCafeUpgrade = 12473,
	[OriginalName("MSG_CS_SimCafeInfo")]
	MsgCsSimCafeInfo = 12474,
	[OriginalName("MSG_SC_SimCafeInfo")]
	MsgScSimCafeInfo = 12475,
	[OriginalName("MSG_CS_SimCafeSynthesisCollectAll")]
	MsgCsSimCafeSynthesisCollectAll = 12476,
	[OriginalName("MSG_SC_SimCafeSynthesisCollectAll")]
	MsgScSimCafeSynthesisCollectAll = 12477,
	[OriginalName("MSG_CS_SimCafeGetComposeData")]
	MsgCsSimCafeGetComposeData = 12478,
	[OriginalName("MSG_SC_SimCafeGetComposeData")]
	MsgScSimCafeGetComposeData = 12479,
	[OriginalName("MSG_SC_SimCafeRecipeProductUpdate")]
	MsgScSimCafeRecipeProductUpdate = 12480,
	[OriginalName("MSG_CS_SimCafeNpcTimeOut")]
	MsgCsSimCafeNpcTimeOut = 12481,
	[OriginalName("MSG_SC_SimCafeNpcTimeOut")]
	MsgScSimCafeNpcTimeOut = 12482,
	[OriginalName("MSG_CS_SimCafeClaimNpcGift")]
	MsgCsSimCafeClaimNpcGift = 12483,
	[OriginalName("MSG_SC_SimCafeClaimNpcGift")]
	MsgScSimCafeClaimNpcGift = 12484,
	[OriginalName("MSG_CS_SimCafeRecipeTimeOut")]
	MsgCsSimCafeRecipeTimeOut = 12485,
	[OriginalName("MSG_SC_SimCafeRecipeTimeOut")]
	MsgScSimCafeRecipeTimeOut = 12486,
	[OriginalName("MSG_SC_SimCafeDailyFormalRefresh")]
	MsgScSimCafeDailyFormalRefresh = 12487,
	[OriginalName("MSG_SC_SimCafeScoreCustomerUpdate")]
	MsgScSimCafeScoreCustomerUpdate = 12488,
	[OriginalName("MSG_SC_SimCafeWarmUpScoreUpdate")]
	MsgScSimCafeWarmUpScoreUpdate = 12491,
	[OriginalName("MSG_CS_SimCafeGetProductDuringLogOut")]
	MsgCsSimCafeGetProductDuringLogOut = 12492,
	[OriginalName("MSG_SC_SimCafeGetProductDuringLogOut")]
	MsgScSimCafeGetProductDuringLogOut = 12493,
	[OriginalName("MSG_SC_SimCafeBeginProduce")]
	MsgScSimCafeBeginProduce = 12495,
	[OriginalName("MSG_CS_SimCafeProduceDrink")]
	MsgCsSimCafeProduceDrink = 12496,
	[OriginalName("MSG_SC_SimCafeProduceDrink")]
	MsgScSimCafeProduceDrink = 12497,
	[OriginalName("MSG_CS_ActivityBackPaidCheckIn")]
	MsgCsActivityBackPaidCheckIn = 12498,
	[OriginalName("MSG_SC_ActivityBackPaidCheckIn")]
	MsgScActivityBackPaidCheckIn = 12499,
	[OriginalName("MSG_CS_GetActivityGacha")]
	MsgCsGetActivityGacha = 12500,
	[OriginalName("MSG_SC_GetActivityGacha")]
	MsgScGetActivityGacha = 12501,
	[OriginalName("MSG_CS_ActivityGacha")]
	MsgCsActivityGacha = 12502,
	[OriginalName("MSG_SC_ActivityGacha")]
	MsgScActivityGacha = 12503,
	[OriginalName("MSG_CS_ActivityGachaSettle")]
	MsgCsActivityGachaSettle = 12504,
	[OriginalName("MSG_SC_ActivityGachaSettle")]
	MsgScActivityGachaSettle = 12505,
	[OriginalName("MSG_CS_GetActivityAmo")]
	MsgCsGetActivityAmo = 12508,
	[OriginalName("MSG_SC_GetActivityAmo")]
	MsgScGetActivityAmo = 12509,
	[OriginalName("MSG_CS_ActivityAmoSettle")]
	MsgCsActivityAmoSettle = 12510,
	[OriginalName("MSG_SC_ActivityAmoSettle")]
	MsgScActivityAmoSettle = 12511,
	[OriginalName("MSG_CS_GetNewbeeQuest")]
	MsgCsGetNewbeeQuest = 12512,
	[OriginalName("MSG_SC_GetNewbeeQuest")]
	MsgScGetNewbeeQuest = 12513,
	[OriginalName("MSG_CS_ActivityAmoStart")]
	MsgCsActivityAmoStart = 12514,
	[OriginalName("MSG_SC_ActivityAmoStart")]
	MsgScActivityAmoStart = 12515,
	[OriginalName("MSG_SC_NewbeeQuestUnlocked")]
	MsgScNewbeeQuestUnlocked = 12516,
	[OriginalName("MSG_SC_ActivityCheckInUnlock")]
	MsgScActivityCheckInUnlock = 12517,
	[OriginalName("MSG_CS_ActivityGetMedium")]
	MsgCsActivityGetMedium = 12518,
	[OriginalName("MSG_SC_ActivityGetMedium")]
	MsgScActivityGetMedium = 12519,
	[OriginalName("MSG_CS_ActivityGetMediumReward")]
	MsgCsActivityGetMediumReward = 12520,
	[OriginalName("MSG_SC_ActivityGetMediumReward")]
	MsgScActivityGetMediumReward = 12521,
	[OriginalName("MSG_SC_ActivityMediumRewardCanGet")]
	MsgScActivityMediumRewardCanGet = 12522,
	[OriginalName("MSG_SC_ActivityGachaGroupChange")]
	MsgScActivityGachaGroupChange = 12523,
	[OriginalName("MSG_SC_GachaGetSsr")]
	MsgScGachaGetSsr = 12524,
	[OriginalName("MSG_CS_ActivityBackCheckIn")]
	MsgCsActivityBackCheckIn = 12525,
	[OriginalName("MSG_SC_ActivityBackCheckIn")]
	MsgScActivityBackCheckIn = 12526,
	[OriginalName("MSG_CS_ActivityBackOneTimeReward")]
	MsgCsActivityBackOneTimeReward = 12527,
	[OriginalName("MSG_SC_ActivityBackOneTimeReward")]
	MsgScActivityBackOneTimeReward = 12528,
	[OriginalName("MSG_CS_ActivityBackInfo")]
	MsgCsActivityBackInfo = 12529,
	[OriginalName("MSG_SC_ActivityBackInfo")]
	MsgScActivityBackInfo = 12530,
	[OriginalName("MSG_SC_ActivityBackDailyRefresh")]
	MsgScActivityBackDailyRefresh = 12531,
	[OriginalName("MSG_CS_TreasureInfo")]
	MsgCsTreasureInfo = 12532,
	[OriginalName("MSG_SC_TreasureInfo")]
	MsgScTreasureInfo = 12533,
	[OriginalName("MSG_CS_TreasureLvUp")]
	MsgCsTreasureLvUp = 12534,
	[OriginalName("MSG_SC_TreasureLvUp")]
	MsgScTreasureLvUp = 12535,
	[OriginalName("MSG_CS_TreasureTakeReward")]
	MsgCsTreasureTakeReward = 12536,
	[OriginalName("MSG_SC_TreasureTakeReward")]
	MsgScTreasureTakeReward = 12537,
	[OriginalName("MSG_CS_OpenBingoCard")]
	MsgCsOpenBingoCard = 12538,
	[OriginalName("MSG_SC_OpenBingoCard")]
	MsgScOpenBingoCard = 12539,
	[OriginalName("MSG_CS_UnlockAdvancedReward")]
	MsgCsUnlockAdvancedReward = 12540,
	[OriginalName("MSG_SC_UnlockAdvancedReward")]
	MsgScUnlockAdvancedReward = 12541,
	[OriginalName("MSG_SC_UpdateTreasureReward")]
	MsgScUpdateTreasureReward = 12542,
	[OriginalName("MSG_CS_TakeBingoExtraReward")]
	MsgCsTakeBingoExtraReward = 12543,
	[OriginalName("MSG_SC_TakeBingoExtraReward")]
	MsgScTakeBingoExtraReward = 12544,
	[OriginalName("MSG_CS_GetCollectionInfo")]
	MsgCsGetCollectionInfo = 12545,
	[OriginalName("MSG_SC_GetCollectionInfo")]
	MsgScGetCollectionInfo = 12546,
	[OriginalName("MSG_CS_CollectionSettle")]
	MsgCsCollectionSettle = 12547,
	[OriginalName("MSG_SC_CollectionSettle")]
	MsgScCollectionSettle = 12548,
	[OriginalName("MSG_CS_CollectionGetReward")]
	MsgCsCollectionGetReward = 12549,
	[OriginalName("MSG_SC_CollectionGetReward")]
	MsgScCollectionGetReward = 12550,
	[OriginalName("MSG_CS_TakeActivityDailyFood")]
	MsgCsTakeActivityDailyFood = 12551,
	[OriginalName("MSG_SC_TakeActivityDailyFood")]
	MsgScTakeActivityDailyFood = 12552,
	[OriginalName("MSG_SC_RefreshActivityDailyFood")]
	MsgScRefreshActivityDailyFood = 12553,
	[OriginalName("MSG_CS_GetActivityDailyFood")]
	MsgCsGetActivityDailyFood = 12554,
	[OriginalName("MSG_SC_GetActivityDailyFood")]
	MsgScGetActivityDailyFood = 12555,
	[OriginalName("MSG_CS_GetMiniGameInfo")]
	MsgCsGetMiniGameInfo = 12556,
	[OriginalName("MSG_SC_GetMiniGameInfo")]
	MsgScGetMiniGameInfo = 12557,
	[OriginalName("MSG_CS_MiniGameStart")]
	MsgCsMiniGameStart = 12558,
	[OriginalName("MSG_SC_MiniGameStart")]
	MsgScMiniGameStart = 12559,
	[OriginalName("MSG_CS_MiniGameFinish")]
	MsgCsMiniGameFinish = 12560,
	[OriginalName("MSG_SC_MiniGameFinish")]
	MsgScMiniGameFinish = 12561,
	[OriginalName("MSG_CS_MiniGameStageFinish")]
	MsgCsMiniGameStageFinish = 12562,
	[OriginalName("MSG_SC_MiniGameStageFinish")]
	MsgScMiniGameStageFinish = 12563,
	[OriginalName("MSG_CS_TreasureData")]
	MsgCsTreasureData = 12564,
	[OriginalName("MSG_SC_TreasureData")]
	MsgScTreasureData = 12565,
	[OriginalName("MSG_CS_GetDispatchInfo")]
	MsgCsGetDispatchInfo = 12566,
	[OriginalName("MSG_SC_GetDispatchInfo")]
	MsgScGetDispatchInfo = 12567,
	[OriginalName("MSG_CS_DispatchStart")]
	MsgCsDispatchStart = 12568,
	[OriginalName("MSG_SC_DispatchStart")]
	MsgScDispatchStart = 12569,
	[OriginalName("MSG_CS_DispatchRemove")]
	MsgCsDispatchRemove = 12570,
	[OriginalName("MSG_SC_DispatchRemove")]
	MsgScDispatchRemove = 12571,
	[OriginalName("MSG_CS_GetDispatchReward")]
	MsgCsGetDispatchReward = 12572,
	[OriginalName("MSG_SC_GetDispatchReward")]
	MsgScGetDispatchReward = 12573,
	[OriginalName("MSG_SC_BeginnerLvTsChange")]
	MsgScBeginnerLvTsChange = 12574,
	[OriginalName("MSG_CS_ActivityBackAvgRead")]
	MsgCsActivityBackAvgRead = 12575,
	[OriginalName("MSG_SC_ActivityBackAvgRead")]
	MsgScActivityBackAvgRead = 12576,
	[OriginalName("MSG_CS_ActivityBackClaimBattlePassReward")]
	MsgCsActivityBackClaimBattlePassReward = 12580,
	[OriginalName("MSG_SC_ActivityBackClaimBattlePassReward")]
	MsgScActivityBackClaimBattlePassReward = 12581,
	[OriginalName("MSG_SC_ActivityBackBattlePassLvUp")]
	MsgScActivityBackBattlePassLvUp = 12582,
	[OriginalName("MSG_SC_ActivityBackStatusUpgrade")]
	MsgScActivityBackStatusUpgrade = 12583,
	[OriginalName("MSG_SC_ActivityBackBattlePassRewardUpdate")]
	MsgScActivityBackBattlePassRewardUpdate = 12584,
	[OriginalName("MSG_CS_ActivitySkinBargainBuy")]
	MsgCsActivitySkinBargainBuy = 12585,
	[OriginalName("MSG_SC_ActivitySkinBargainBuy")]
	MsgScActivitySkinBargainBuy = 12586,
	[OriginalName("MSG_SC_ActivitySkinBargainUpdate")]
	MsgScActivitySkinBargainUpdate = 12587,
	[OriginalName("MSG_CS_ActivitySkinBargainInfo")]
	MsgCsActivitySkinBargainInfo = 12588,
	[OriginalName("MSG_SC_ActivitySkinBargainInfo")]
	MsgScActivitySkinBargainInfo = 12589,
	[OriginalName("MSG_CS_ActivityWorldBossInfo")]
	MsgCsActivityWorldBossInfo = 12590,
	[OriginalName("MSG_SC_ActivityWorldBossInfo")]
	MsgScActivityWorldBossInfo = 12591,
	[OriginalName("MSG_CS_ActivityWorldBossSelectGun")]
	MsgCsActivityWorldBossSelectGun = 12592,
	[OriginalName("MSG_SC_ActivityWorldBossSelectGun")]
	MsgScActivityWorldBossSelectGun = 12593,
	[OriginalName("MSG_CS_ActivityWorldBossGetReward")]
	MsgCsActivityWorldBossGetReward = 12594,
	[OriginalName("MSG_SC_ActivityWorldBossGetReward")]
	MsgScActivityWorldBossGetReward = 12595,
	[OriginalName("MSG_CS_ActivityWorldBossVoucher")]
	MsgCsActivityWorldBossVoucher = 12596,
	[OriginalName("MSG_SC_ActivityWorldBossVoucher")]
	MsgScActivityWorldBossVoucher = 12597,
	[OriginalName("MSG_CS_ActivityWorldBossCampRank")]
	MsgCsActivityWorldBossCampRank = 12598,
	[OriginalName("MSG_SC_ActivityWorldBossCampRank")]
	MsgScActivityWorldBossCampRank = 12599,
	[OriginalName("MSG_CS_ActivityWorldBossPayTickets")]
	MsgCsActivityWorldBossPayTickets = 12600,
	[OriginalName("MSG_SC_ActivityWorldBossPayTickets")]
	MsgScActivityWorldBossPayTickets = 12601,
	[OriginalName("MSG_SC_ActivityWorldBossCheatWarning")]
	MsgScActivityWorldBossCheatWarning = 12602,
	[OriginalName("MSG_CS_ActivityWorldBossRaid")]
	MsgCsActivityWorldBossRaid = 12603,
	[OriginalName("MSG_SC_ActivityWorldBossRaid")]
	MsgScActivityWorldBossRaid = 12604,
	[OriginalName("MSG_CS_ActivityPaidSigninGetInfo")]
	MsgCsActivityPaidSigninGetInfo = 12605,
	[OriginalName("MSG_SC_ActivityPaidSigninGetInfo")]
	MsgScActivityPaidSigninGetInfo = 12606,
	[OriginalName("MSG_CS_ActivityPaidSigninCheckin")]
	MsgCsActivityPaidSigninCheckin = 12607,
	[OriginalName("MSG_SC_ActivityPaidSigninCheckin")]
	MsgScActivityPaidSigninCheckin = 12608,
	[OriginalName("MSG_CS_ActivityPaidSigninClaimReward")]
	MsgCsActivityPaidSigninClaimReward = 12609,
	[OriginalName("MSG_SC_ActivityPaidSigninClaimReward")]
	MsgScActivityPaidSigninClaimReward = 12610,
	[OriginalName("MSG_CS_ActivityPaidSigninClaimAllRewards")]
	MsgCsActivityPaidSigninClaimAllRewards = 12611,
	[OriginalName("MSG_SC_ActivityPaidSigninClaimAllRewards")]
	MsgScActivityPaidSigninClaimAllRewards = 12612,
	[OriginalName("MSG_SC_WorldBossBattlePreResult")]
	MsgScWorldBossBattlePreResult = 12613,
	[OriginalName("MSG_CS_ActivityWorldBossRemainHp")]
	MsgCsActivityWorldBossRemainHp = 12614,
	[OriginalName("MSG_SC_ActivityWorldBossRemainHp")]
	MsgScActivityWorldBossRemainHp = 12615,
	[OriginalName("MSG_CS_ActivityWorldBossVoucherBackup")]
	MsgCsActivityWorldBossVoucherBackup = 12616,
	[OriginalName("MSG_SC_ActivityWorldBossVoucherBackup")]
	MsgScActivityWorldBossVoucherBackup = 12617,
	[OriginalName("MSG_CS_ActivityThreeDimensionsAmoGetInfo")]
	MsgCsActivityThreeDimensionsAmoGetInfo = 12618,
	[OriginalName("MSG_SC_ActivityThreeDimensionsAmoGetInfo")]
	MsgScActivityThreeDimensionsAmoGetInfo = 12619,
	[OriginalName("MSG_CS_ActivityThreeDimensionsAmoGetReward")]
	MsgCsActivityThreeDimensionsAmoGetReward = 12620,
	[OriginalName("MSG_SC_ActivityThreeDimensionsAmoGetReward")]
	MsgScActivityThreeDimensionsAmoGetReward = 12621,
	[OriginalName("MSG_CS_ActivityThreeDimensionsAmoGetSpecialReward")]
	MsgCsActivityThreeDimensionsAmoGetSpecialReward = 12622,
	[OriginalName("MSG_SC_ActivityThreeDimensionsAmoGetSpecialReward")]
	MsgScActivityThreeDimensionsAmoGetSpecialReward = 12623,
	[OriginalName("MSG_CS_ActivityThreeDimensionsAmoNodeCommit")]
	MsgCsActivityThreeDimensionsAmoNodeCommit = 12624,
	[OriginalName("MSG_SC_ActivityThreeDimensionsAmoNodeCommit")]
	MsgScActivityThreeDimensionsAmoNodeCommit = 12625,
	[OriginalName("MSG_SC_ActivityGuidingEnd")]
	MsgScActivityGuidingEnd = 12626,
	[OriginalName("MSG_CS_EventGetEventSigninBpInfo")]
	MsgCsEventGetEventSigninBpInfo = 12627,
	[OriginalName("MSG_SC_EventGetEventSigninBpInfo")]
	MsgScEventGetEventSigninBpInfo = 12628,
	[OriginalName("MSG_CS_EventSigninBpGetReward")]
	MsgCsEventSigninBpGetReward = 12629,
	[OriginalName("MSG_SC_EventSigninBpGetReward")]
	MsgScEventSigninBpGetReward = 12630,
	[OriginalName("MSG_SC_EventSigninBpStart")]
	MsgScEventSigninBpStart = 12631,
	[OriginalName("MSG_SC_EventSigninBpEnd")]
	MsgScEventSigninBpEnd = 12632,
	[OriginalName("MSG_SC_EventSigninBpUnlock")]
	MsgScEventSigninBpUnlock = 12633,
	[OriginalName("MSG_CS_ActivityAmoTescoGetInfo")]
	MsgCsActivityAmoTescoGetInfo = 12634,
	[OriginalName("MSG_SC_ActivityAmoTescoGetInfo")]
	MsgScActivityAmoTescoGetInfo = 12635,
	[OriginalName("MSG_CS_ActivityAmoTescoStoreRefresh")]
	MsgCsActivityAmoTescoStoreRefresh = 12636,
	[OriginalName("MSG_SC_ActivityAmoTescoStoreRefresh")]
	MsgScActivityAmoTescoStoreRefresh = 12637,
	[OriginalName("MSG_CS_ActivityAmoTescoConfirmEvent")]
	MsgCsActivityAmoTescoConfirmEvent = 12638,
	[OriginalName("MSG_SC_ActivityAmoTescoConfirmEvent")]
	MsgScActivityAmoTescoConfirmEvent = 12639,
	[OriginalName("MSG_CS_ActivityAmoTescoPurchase")]
	MsgCsActivityAmoTescoPurchase = 12640,
	[OriginalName("MSG_SC_ActivityAmoTescoPurchase")]
	MsgScActivityAmoTescoPurchase = 12641,
	[OriginalName("MSG_CS_ActivityAmoTescoUpdateHistoryText")]
	MsgCsActivityAmoTescoUpdateHistoryText = 12642,
	[OriginalName("MSG_SC_ActivityAmoTescoUpdateHistoryText")]
	MsgScActivityAmoTescoUpdateHistoryText = 12643,
	[OriginalName("MSG_CS_ActivityAmoTescoExchangeToken")]
	MsgCsActivityAmoTescoExchangeToken = 12644,
	[OriginalName("MSG_SC_ActivityAmoTescoExchangeToken")]
	MsgScActivityAmoTescoExchangeToken = 12645,
	[OriginalName("MSG_CS_ActivityGetCharacterRerunInfo")]
	MsgCsActivityGetCharacterRerunInfo = 12646,
	[OriginalName("MSG_SC_ActivityGetCharacterRerunInfo")]
	MsgScActivityGetCharacterRerunInfo = 12647,
	[OriginalName("MSG_CS_ActivityCharacterRerunGetReward")]
	MsgCsActivityCharacterRerunGetReward = 12648,
	[OriginalName("MSG_SC_ActivityCharacterRerunGetReward")]
	MsgScActivityCharacterRerunGetReward = 12649,
	[OriginalName("MSG_CS_OpActivityRedDotInfo")]
	MsgCsOpActivityRedDotInfo = 12655,
	[OriginalName("MSG_SC_OpActivityRedDotInfo")]
	MsgScOpActivityRedDotInfo = 12656,
	[OriginalName("MSG_CS_OpActivityRedDotClick")]
	MsgCsOpActivityRedDotClick = 12657,
	[OriginalName("MSG_SC_OpActivityRedDotClick")]
	MsgScOpActivityRedDotClick = 12658,
	[OriginalName("MSG_CS_ActivityBpTeamInfo")]
	MsgCsActivityBpTeamInfo = 12660,
	[OriginalName("MSG_SC_ActivityBpTeamInfo")]
	MsgScActivityBpTeamInfo = 12661,
	[OriginalName("MSG_CS_ActivityBpTeamPickReward")]
	MsgCsActivityBpTeamPickReward = 12662,
	[OriginalName("MSG_SC_ActivityBpTeamPickReward")]
	MsgScActivityBpTeamPickReward = 12663,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeGetInfo")]
	MsgCsActivityAnniversaryCakeGetInfo = 12664,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeGetInfo")]
	MsgScActivityAnniversaryCakeGetInfo = 12665,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeGiveCake")]
	MsgCsActivityAnniversaryCakeGiveCake = 12666,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeGiveCake")]
	MsgScActivityAnniversaryCakeGiveCake = 12667,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeLobbyNormalFinish")]
	MsgCsActivityAnniversaryCakeLobbyNormalFinish = 12668,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeLobbyNormalFinish")]
	MsgScActivityAnniversaryCakeLobbyNormalFinish = 12669,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeRefresh")]
	MsgScActivityAnniversaryCakeRefresh = 12670,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeGetGunLvReward")]
	MsgCsActivityAnniversaryCakeGetGunLvReward = 12671,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeGetGunLvReward")]
	MsgScActivityAnniversaryCakeGetGunLvReward = 12672,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeGetRank")]
	MsgCsActivityAnniversaryCakeGetRank = 12673,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeGetRank")]
	MsgScActivityAnniversaryCakeGetRank = 12674,
	[OriginalName("MSG_CS_ActivityAnniversaryCakeMyRank")]
	MsgCsActivityAnniversaryCakeMyRank = 12675,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeMyRank")]
	MsgScActivityAnniversaryCakeMyRank = 12676,
	[OriginalName("MSG_SC_ActivityAnniversaryCakeGachaNum")]
	MsgScActivityAnniversaryCakeGachaNum = 12677,
	[OriginalName("MSG_CS_GunWeaponModGetContinuouslyPolarization")]
	MsgCsGunWeaponModGetContinuouslyPolarization = 12700,
	[OriginalName("MSG_SC_GunWeaponModGetContinuouslyPolarization")]
	MsgScGunWeaponModGetContinuouslyPolarization = 12701,
	[OriginalName("MSG_CS_GunWeaponModContinuouslyPolarization")]
	MsgCsGunWeaponModContinuouslyPolarization = 12702,
	[OriginalName("MSG_SC_GunWeaponModContinuouslyPolarization")]
	MsgScGunWeaponModContinuouslyPolarization = 12703,
	[OriginalName("MSG_CS_GunWeaponModContinuouslyPolarizationSelect")]
	MsgCsGunWeaponModContinuouslyPolarizationSelect = 12704,
	[OriginalName("MSG_SC_GunWeaponModContinuouslyPolarizationSelect")]
	MsgScGunWeaponModContinuouslyPolarizationSelect = 12705,
	[OriginalName("MSG_SC_GunWeaponModContinuouslyPolarizationReset")]
	MsgScGunWeaponModContinuouslyPolarizationReset = 12706,
	[OriginalName("MSG_SC_ReportError")]
	MsgScReportError = 19900,
	[OriginalName("MSG_SC_ReportWarning")]
	MsgScReportWarning = 19901,
	[OriginalName("MSG_SC_ReportSuccess")]
	MsgScReportSuccess = 19902,
	[OriginalName("MSG_SC_DarkZonePrepared")]
	MsgScDarkZonePrepared = 20001,
	[OriginalName("MSG_CS_DarkZonePlayerUpdate")]
	MsgCsDarkZonePlayerUpdate = 20002,
	[OriginalName("MSG_SC_DarkZonePlayerUpdate")]
	MsgScDarkZonePlayerUpdate = 20003,
	[OriginalName("MSG_SC_DarkZoneBroadCast")]
	MsgScDarkZoneBroadCast = 20004,
	[OriginalName("MSG_CS_DarkZoneStart")]
	MsgCsDarkZoneStart = 20005,
	[OriginalName("MSG_SC_DarkZoneStart")]
	MsgScDarkZoneStart = 20006,
	[OriginalName("MSG_CS_DarkZoneLoaded")]
	MsgCsDarkZoneLoaded = 20011,
	[OriginalName("MSG_SC_DarkZoneLoaded")]
	MsgScDarkZoneLoaded = 20012,
	[OriginalName("MSG_SC_DarkZoneRunning")]
	MsgScDarkZoneRunning = 20013,
	[OriginalName("MSG_CS_DarkZoneOp")]
	MsgCsDarkZoneOp = 20007,
	[OriginalName("MSG_SC_DarkZoneOp")]
	MsgScDarkZoneOp = 20008,
	[OriginalName("MSG_CS_DarkZoneExit")]
	MsgCsDarkZoneExit = 20009,
	[OriginalName("MSG_SC_DarkZoneExit")]
	MsgScDarkZoneExit = 20010,
	[OriginalName("MSG_CS_DarkZoneStageInfo")]
	MsgCsDarkZoneStageInfo = 20014,
	[OriginalName("MSG_SC_DarkZoneStageInfo")]
	MsgScDarkZoneStageInfo = 20015,
	[OriginalName("MSG_CS_DarkZoneRaid")]
	MsgCsDarkZoneRaid = 20016,
	[OriginalName("MSG_SC_DarkZoneRaid")]
	MsgScDarkZoneRaid = 20017,
	[OriginalName("MSG_SC_DarkZoneStageResult")]
	MsgScDarkZoneStageResult = 20018,
	[OriginalName("MSG_CS_DarkZonePerformInfo")]
	MsgCsDarkZonePerformInfo = 20019,
	[OriginalName("MSG_SC_DarkZonePerformInfo")]
	MsgScDarkZonePerformInfo = 20020,
	[OriginalName("MSG_CS_DarkZoneFire")]
	MsgCsDarkZoneFire = 20021,
	[OriginalName("MSG_SC_DarkZoneFire")]
	MsgScDarkZoneFire = 20022,
	[OriginalName("MSG_CS_DarkZoneInteractionPerform")]
	MsgCsDarkZoneInteractionPerform = 20023,
	[OriginalName("MSG_SC_DarkZoneInteractionPerform")]
	MsgScDarkZoneInteractionPerform = 20024,
	[OriginalName("MSG_CS_DismantleEntities")]
	MsgCsDismantleEntities = 20026,
	[OriginalName("MSG_SC_DismantleEntities")]
	MsgScDismantleEntities = 20027,
	[OriginalName("MSG_CS_DarkZoneStep1RoomBasicInfo")]
	MsgCsDarkZoneStep1RoomBasicInfo = 20028,
	[OriginalName("MSG_SC_DarkZoneStep1RoomBasicInfo")]
	MsgScDarkZoneStep1RoomBasicInfo = 20029,
	[OriginalName("MSG_CS_DarkZoneStep2MapInfo")]
	MsgCsDarkZoneStep2MapInfo = 20030,
	[OriginalName("MSG_SC_DarkZoneStep2MapInfo")]
	MsgScDarkZoneStep2MapInfo = 20031,
	[OriginalName("MSG_CS_DarkZoneStep3MapDynInfo")]
	MsgCsDarkZoneStep3MapDynInfo = 20032,
	[OriginalName("MSG_SC_DarkZoneStep3MapDynInfo")]
	MsgScDarkZoneStep3MapDynInfo = 20033,
	[OriginalName("MSG_CS_DarkZoneStep3SlgInfo")]
	MsgCsDarkZoneStep3SlgInfo = 20034,
	[OriginalName("MSG_SC_DarkZoneStep3SlgInfo")]
	MsgScDarkZoneStep3SlgInfo = 20035,
	[OriginalName("MSG_CS_DarkZoneHeartBeat")]
	MsgCsDarkZoneHeartBeat = 20036,
	[OriginalName("MSG_SC_DarkZoneHeartBeat")]
	MsgScDarkZoneHeartBeat = 20037,
	[OriginalName("MSG_SC_PlayerCounterSync")]
	MsgScPlayerCounterSync = 20038,
	[OriginalName("MSG_SC_PlayerCounterDel")]
	MsgScPlayerCounterDel = 20040,
	[OriginalName("MSG_CS_DarkZoneInfraOp")]
	MsgCsDarkZoneInfraOp = 20041,
	[OriginalName("MSG_SC_DarkZoneInfraOp")]
	MsgScDarkZoneInfraOp = 20042,
	[OriginalName("MSG_CS_DarkZoneClose")]
	MsgCsDarkZoneClose = 20043,
	[OriginalName("MSG_SC_DarkZoneClose")]
	MsgScDarkZoneClose = 20044,
	[OriginalName("MSG_CS_DarkZoneForceExit")]
	MsgCsDarkZoneForceExit = 20045,
	[OriginalName("MSG_SC_DarkZoneForceExit")]
	MsgScDarkZoneForceExit = 20046,
	[OriginalName("MSG_CS_DarkZoneCarInfo")]
	MsgCsDarkZoneCarInfo = 20047,
	[OriginalName("MSG_SC_DarkZoneCarInfo")]
	MsgScDarkZoneCarInfo = 20048,
	[OriginalName("MSG_CS_DarkZoneCarLevelUp")]
	MsgCsDarkZoneCarLevelUp = 20049,
	[OriginalName("MSG_SC_DarkZoneCarLevelUp")]
	MsgScDarkZoneCarLevelUp = 20050,
	[OriginalName("MSG_CS_DarkZoneOpenAoi")]
	MsgCsDarkZoneOpenAoi = 20051,
	[OriginalName("MSG_SC_DarkZoneOpenAoi")]
	MsgScDarkZoneOpenAoi = 20052,
	[OriginalName("MSG_CS_DarkZoneChooseLeader")]
	MsgCsDarkZoneChooseLeader = 20053,
	[OriginalName("MSG_SC_DarkZoneChooseLeader")]
	MsgScDarkZoneChooseLeader = 20054,
	[OriginalName("MSG_CS_DarkZoneGetChooseGuns")]
	MsgCsDarkZoneGetChooseGuns = 20055,
	[OriginalName("MSG_SC_DarkZoneGetChooseGuns")]
	MsgScDarkZoneGetChooseGuns = 20056,
	[OriginalName("MSG_SC_DarkZoneGameStart")]
	MsgScDarkZoneGameStart = 20058,
	[OriginalName("MSG_CS_DarkZoneChooseConfirm")]
	MsgCsDarkZoneChooseConfirm = 20059,
	[OriginalName("MSG_SC_DarkZoneChooseConfirm")]
	MsgScDarkZoneChooseConfirm = 20060,
	[OriginalName("MSG_SC_PlayerStatusCounterSync")]
	MsgScPlayerStatusCounterSync = 20063,
	[OriginalName("MSG_SC_PlayerStatusCounterDel")]
	MsgScPlayerStatusCounterDel = 20064,
	[OriginalName("MSG_CS_PlayerCounterSync")]
	MsgCsPlayerCounterSync = 20065,
	[OriginalName("MSG_CS_SimCombatWeaponModAssignedDrop")]
	MsgCsSimCombatWeaponModAssignedDrop = 20066,
	[OriginalName("MSG_SC_SimCombatWeaponModAssignedDrop")]
	MsgScSimCombatWeaponModAssignedDrop = 20067,
	[OriginalName("MSG_SC_PlayerCounterReset")]
	MsgScPlayerCounterReset = 20068,
	[OriginalName("MSG_SC_GetGamePlayStatus")]
	MsgScGetGamePlayStatus = 20071,
	[OriginalName("MSG_CS_SimCombatUniteInfo")]
	MsgCsSimCombatUniteInfo = 20080,
	[OriginalName("MSG_SC_SimCombatUniteInfo")]
	MsgScSimCombatUniteInfo = 20081,
	[OriginalName("MSG_SC_SimCombatUniteUpdate")]
	MsgScSimCombatUniteUpdate = 20082,
	[OriginalName("MSG_CS_SimCombatUniteClaimReward")]
	MsgCsSimCombatUniteClaimReward = 20083,
	[OriginalName("MSG_SC_SimCombatUniteClaimReward")]
	MsgScSimCombatUniteClaimReward = 20084,
	[OriginalName("MSG_SC_StageRecordUpdateBatch")]
	MsgScStageRecordUpdateBatch = 20085,
	[OriginalName("MSG_CS_SimCombatUniteEnter")]
	MsgCsSimCombatUniteEnter = 20086,
	[OriginalName("MSG_SC_SimCombatUniteEnter")]
	MsgScSimCombatUniteEnter = 20087,
	[OriginalName("MSG_CS_SimCombatUniteGetHistory")]
	MsgCsSimCombatUniteGetHistory = 20088,
	[OriginalName("MSG_SC_SimCombatUniteGetHistory")]
	MsgScSimCombatUniteGetHistory = 20089,
	[OriginalName("MSG_SC_SimCombatUniteExpandStarUpdate")]
	MsgScSimCombatUniteExpandStarUpdate = 20090,
	[OriginalName("MSG_CS_SimCombatUniteClaimAllReward")]
	MsgCsSimCombatUniteClaimAllReward = 20091,
	[OriginalName("MSG_SC_SimCombatUniteClaimAllReward")]
	MsgScSimCombatUniteClaimAllReward = 20092,
	[OriginalName("MSG_CS_SimCombatUniteExpandExit")]
	MsgCsSimCombatUniteExpandExit = 20093,
	[OriginalName("MSG_SC_SimCombatUniteExpandExit")]
	MsgScSimCombatUniteExpandExit = 20094,
	[OriginalName("MSG_CS_SimCombatUniteExpandTreat")]
	MsgCsSimCombatUniteExpandTreat = 20095,
	[OriginalName("MSG_SC_SimCombatUniteExpandTreat")]
	MsgScSimCombatUniteExpandTreat = 20096,
	[OriginalName("MSG_CS_HighPvpInfo")]
	MsgCsHighPvpInfo = 20101,
	[OriginalName("MSG_SC_HighPvpInfo")]
	MsgScHighPvpInfo = 20102,
	[OriginalName("MSG_CS_HighPvpMatch")]
	MsgCsHighPvpMatch = 20103,
	[OriginalName("MSG_SC_HighPvpMatch")]
	MsgScHighPvpMatch = 20104,
	[OriginalName("MSG_SC_HighPvpRank")]
	MsgScHighPvpRank = 20105,
	[OriginalName("MSG_CS_HighPvpStart")]
	MsgCsHighPvpStart = 20106,
	[OriginalName("MSG_CS_HighPvpDefend")]
	MsgCsHighPvpDefend = 20107,
	[OriginalName("MSG_SC_HighPvpDefend")]
	MsgScHighPvpDefend = 20108,
	[OriginalName("MSG_CS_HighPvpHistory")]
	MsgCsHighPvpHistory = 20109,
	[OriginalName("MSG_SC_HighPvpHistory")]
	MsgScHighPvpHistory = 20110,
	[OriginalName("MSG_SC_HighPvpSeasonSettleUpdate")]
	MsgScHighPvpSeasonSettleUpdate = 20111,
	[OriginalName("MSG_SC_HighPvpSeasonUpdate")]
	MsgScHighPvpSeasonUpdate = 20112,
	[OriginalName("MSG_CS_HighPvpUseCurrMap")]
	MsgCsHighPvpUseCurrMap = 20113,
	[OriginalName("MSG_SC_HighPvpUseCurrMap")]
	MsgScHighPvpUseCurrMap = 20114,
	[OriginalName("MSG_SC_HighPvpMapUpgrade")]
	MsgScHighPvpMapUpgrade = 20115,
	[OriginalName("MSG_CS_HighPvpDefendSequence")]
	MsgCsHighPvpDefendSequence = 20116,
	[OriginalName("MSG_SC_HighPvpDefendSequence")]
	MsgScHighPvpDefendSequence = 20117,
	[OriginalName("MSG_CS_HighPvpRank")]
	MsgCsHighPvpRank = 20118,
	[OriginalName("MSG_SC_HighPvpRankRsp")]
	MsgScHighPvpRankRsp = 20119,
	[OriginalName("MSG_CS_HighPvpRankGunDetail")]
	MsgCsHighPvpRankGunDetail = 20120,
	[OriginalName("MSG_SC_HighPvpRankGunDetail")]
	MsgScHighPvpRankGunDetail = 20121,
	[OriginalName("MSG_CS_HighPvpSeasonAcquire")]
	MsgCsHighPvpSeasonAcquire = 20122,
	[OriginalName("MSG_SC_HighPvpSeasonAcquire")]
	MsgScHighPvpSeasonAcquire = 20123,
	[OriginalName("MSG_CS_HighPvpAtkReward")]
	MsgCsHighPvpAtkReward = 20124,
	[OriginalName("MSG_SC_HighPvpAtkReward")]
	MsgScHighPvpAtkReward = 20125,
	[OriginalName("MSG_CS_ClientCreateRoom")]
	MsgCsClientCreateRoom = 20201,
	[OriginalName("MSG_SC_ClientCreateRoom")]
	MsgScClientCreateRoom = 20202,
	[OriginalName("MSG_CS_ClientJoinRoom")]
	MsgCsClientJoinRoom = 20203,
	[OriginalName("MSG_SC_ClientJoinRoom")]
	MsgScClientJoinRoom = 20204,
	[OriginalName("MSG_CS_ClientLeaveRoom")]
	MsgCsClientLeaveRoom = 20205,
	[OriginalName("MSG_SC_ClientLeaveRoom")]
	MsgScClientLeaveRoom = 20206,
	[OriginalName("MSG_CS_ClientMemberReady")]
	MsgCsClientMemberReady = 20207,
	[OriginalName("MSG_SC_ClientMemberReady")]
	MsgScClientMemberReady = 20208,
	[OriginalName("MSG_CS_ClientMemberKick")]
	MsgCsClientMemberKick = 20209,
	[OriginalName("MSG_SC_ClientMemberKick")]
	MsgScClientMemberKick = 20210,
	[OriginalName("MSG_CS_ClientStartBattle")]
	MsgCsClientStartBattle = 20211,
	[OriginalName("MSG_SC_ClientStartBattle")]
	MsgScClientStartBattle = 20212,
	[OriginalName("MSG_CS_ClientRoomList")]
	MsgCsClientRoomList = 20213,
	[OriginalName("MSG_SC_ClientRoomList")]
	MsgScClientRoomList = 20214,
	[OriginalName("MSG_CS_ClientRoomInfo")]
	MsgCsClientRoomInfo = 20215,
	[OriginalName("MSG_SC_ClientRoomInfo")]
	MsgScClientRoomInfo = 20216,
	[OriginalName("MSG_SC_ClientRoomBasicInfo")]
	MsgScClientRoomBasicInfo = 20217,
	[OriginalName("MSG_SC_ClientRoomInfoUpdate")]
	MsgScClientRoomInfoUpdate = 20218,
	[OriginalName("MSG_CS_ClientChooseGun")]
	MsgCsClientChooseGun = 20219,
	[OriginalName("MSG_SC_ClientChooseGun")]
	MsgScClientChooseGun = 20220,
	[OriginalName("MSG_CS_GeopoliticStart")]
	MsgCsGeopoliticStart = 20501,
	[OriginalName("MSG_SC_GeopoliticStart")]
	MsgScGeopoliticStart = 20502,
	[OriginalName("MSG_CS_GeopoliticRestore")]
	MsgCsGeopoliticRestore = 20503,
	[OriginalName("MSG_SC_GeopoliticRestore")]
	MsgScGeopoliticRestore = 20504,
	[OriginalName("MSG_CS_GeopoliticalOp")]
	MsgCsGeopoliticalOp = 20505,
	[OriginalName("MSG_SC_GeopoliticalOp")]
	MsgScGeopoliticalOp = 20506,
	[OriginalName("MSG_SC_GeopoliticalEvent")]
	MsgScGeopoliticalEvent = 20507,
	[OriginalName("MSG_CS_GeopoliticalQuit")]
	MsgCsGeopoliticalQuit = 20508,
	[OriginalName("MSG_SC_GeopoliticalQuit")]
	MsgScGeopoliticalQuit = 20509,
	[OriginalName("MSG_CS_GeopoliticalSettle")]
	MsgCsGeopoliticalSettle = 20510,
	[OriginalName("MSG_SC_GeopoliticalSettle")]
	MsgScGeopoliticalSettle = 20511,
	[OriginalName("MSG_CS_GeoWarmUpInfo")]
	MsgCsGeoWarmUpInfo = 20512,
	[OriginalName("MSG_SC_GeoWarmUpInfo")]
	MsgScGeoWarmUpInfo = 20513,
	[OriginalName("MSG_CS_GeoFormalInfo")]
	MsgCsGeoFormalInfo = 20514,
	[OriginalName("MSG_SC_GeoFormalInfo")]
	MsgScGeoFormalInfo = 20515,
	[OriginalName("MSG_CS_GeopoliticalCardPreset")]
	MsgCsGeopoliticalCardPreset = 20516,
	[OriginalName("MSG_SC_GeopoliticalCardPreset")]
	MsgScGeopoliticalCardPreset = 20517,
	[OriginalName("MSG_CS_GeopoliticalStageRaid")]
	MsgCsGeopoliticalStageRaid = 20518,
	[OriginalName("MSG_SC_GeopoliticalStageRaid")]
	MsgScGeopoliticalStageRaid = 20519,
	[OriginalName("MSG_CS_NamingCardGroup")]
	MsgCsNamingCardGroup = 20520,
	[OriginalName("MSG_SC_NamingCardGroup")]
	MsgScNamingCardGroup = 20521,
	[OriginalName("MSG_CS_GunBattleAiPresetUpdate")]
	MsgCsGunBattleAiPresetUpdate = 20530,
	[OriginalName("MSG_SC_GunBattleAiPresetUpdate")]
	MsgScGunBattleAiPresetUpdate = 20531,
	[OriginalName("MSG_CS_BattleLogin")]
	MsgCsBattleLogin = 20701,
	[OriginalName("MSG_SC_BattleLogin")]
	MsgScBattleLogin = 20702,
	[OriginalName("MSG_CS_BattleLoading")]
	MsgCsBattleLoading = 20703,
	[OriginalName("MSG_SC_BattleLoading")]
	MsgScBattleLoading = 20704,
	[OriginalName("MSG_CS_OnlineGameStageInfo")]
	MsgCsOnlineGameStageInfo = 20705,
	[OriginalName("MSG_SC_OnlineGameStageInfo")]
	MsgScOnlineGameStageInfo = 20706,
	[OriginalName("MSG_CS_BattleHeartBeat")]
	MsgCsBattleHeartBeat = 20707,
	[OriginalName("MSG_SC_BattleHeartBeat")]
	MsgScBattleHeartBeat = 20708,
	[OriginalName("MSG_CS_BattleDeploymentModification")]
	MsgCsBattleDeploymentModification = 20709,
	[OriginalName("MSG_SC_BattleResult")]
	MsgScBattleResult = 20711,
	[OriginalName("MSG_CS_BattlePlayerReadyForAction")]
	MsgCsBattlePlayerReadyForAction = 20712,
	[OriginalName("MSG_CS_BattlePlayerAction")]
	MsgCsBattlePlayerAction = 20713,
	[OriginalName("MSG_SC_BattlePresentationEvent")]
	MsgScBattlePresentationEvent = 20714,
	[OriginalName("MSG_CS_DarkZoneGunLvUp")]
	MsgCsDarkZoneGunLvUp = 21001,
	[OriginalName("MSG_SC_DarkZoneGunLvUp")]
	MsgScDarkZoneGunLvUp = 21002,
	[OriginalName("MSG_CS_DarkZoneGetChips")]
	MsgCsDarkZoneGetChips = 21003,
	[OriginalName("MSG_SC_DarkZoneGetChips")]
	MsgScDarkZoneGetChips = 21004,
	[OriginalName("MSG_CS_DarkZoneBuyChip")]
	MsgCsDarkZoneBuyChip = 21005,
	[OriginalName("MSG_SC_DarkZoneBuyChip")]
	MsgScDarkZoneBuyChip = 21006,
	[OriginalName("MSG_CS_DarkZoneChipLvUp")]
	MsgCsDarkZoneChipLvUp = 21007,
	[OriginalName("MSG_SC_DarkZoneChipLvUp")]
	MsgScDarkZoneChipLvUp = 21008,
	[OriginalName("MSG_CS_DarkZoneChipDecompose")]
	MsgCsDarkZoneChipDecompose = 21009,
	[OriginalName("MSG_SC_DarkZoneChipDecompose")]
	MsgScDarkZoneChipDecompose = 21010,
	[OriginalName("MSG_CS_DarkZoneChipBelong")]
	MsgCsDarkZoneChipBelong = 21011,
	[OriginalName("MSG_SC_DarkZoneChipBelong")]
	MsgScDarkZoneChipBelong = 21012,
	[OriginalName("MSG_SC_DarkZoneChipRemove")]
	MsgScDarkZoneChipRemove = 21013,
	[OriginalName("MSG_SC_DarkZoneChipAdd")]
	MsgScDarkZoneChipAdd = 21014,
	[OriginalName("MSG_CS_DarkZoneGuns")]
	MsgCsDarkZoneGuns = 21015,
	[OriginalName("MSG_SC_DarkZoneGuns")]
	MsgScDarkZoneGuns = 21016,
	[OriginalName("MSG_CS_DarkZoneGetWeapons")]
	MsgCsDarkZoneGetWeapons = 21017,
	[OriginalName("MSG_SC_DarkZoneGetWeapons")]
	MsgScDarkZoneGetWeapons = 21018,
	[OriginalName("MSG_CS_DarkZoneGetWeaponMods")]
	MsgCsDarkZoneGetWeaponMods = 21019,
	[OriginalName("MSG_SC_DarkZoneGetWeaponMods")]
	MsgScDarkZoneGetWeaponMods = 21020,
	[OriginalName("MSG_CS_DarkZoneGunWeaponBelong")]
	MsgCsDarkZoneGunWeaponBelong = 21021,
	[OriginalName("MSG_SC_DarkZoneGunWeaponBelong")]
	MsgScDarkZoneGunWeaponBelong = 21022,
	[OriginalName("MSG_CS_DarkZoneGunWeaponModBelong")]
	MsgCsDarkZoneGunWeaponModBelong = 21023,
	[OriginalName("MSG_SC_DarkZoneGunWeaponModBelong")]
	MsgScDarkZoneGunWeaponModBelong = 21024,
	[OriginalName("MSG_CS_GetControlFightInfo")]
	MsgCsGetControlFightInfo = 21200,
	[OriginalName("MSG_SC_GetControlFightInfo")]
	MsgScGetControlFightInfo = 21201,
	[OriginalName("MSG_SC_ControlFightUnlockNewStage")]
	MsgScControlFightUnlockNewStage = 21202,
	[OriginalName("MSG_CS_ControlFightSettleStage")]
	MsgCsControlFightSettleStage = 21203,
	[OriginalName("MSG_SC_ControlFightSettleStage")]
	MsgScControlFightSettleStage = 21204,
	[OriginalName("MSG_CS_ControlFightRaidIndex")]
	MsgCsControlFightRaidIndex = 21205,
	[OriginalName("MSG_SC_ControlFightRaidIndex")]
	MsgScControlFightRaidIndex = 21206,
	[OriginalName("MSG_SC_ControlFightPointChange")]
	MsgScControlFightPointChange = 21209,
	[OriginalName("MSG_SC_ControlFightSettle")]
	MsgScControlFightSettle = 21210,
	[OriginalName("MSG_CS_ControlFightReattack")]
	MsgCsControlFightReattack = 21211,
	[OriginalName("MSG_SC_ControlFightReattack")]
	MsgScControlFightReattack = 21212,
	[OriginalName("MSG_SC_ControlFightTaskPoint")]
	MsgScControlFightTaskPoint = 21213,
	[OriginalName("MSG_CS_MultiWaveInfo")]
	MsgCsMultiWaveInfo = 21301,
	[OriginalName("MSG_SC_MultiWaveInfo")]
	MsgScMultiWaveInfo = 21302,
	[OriginalName("MSG_SC_MultiWaveInfoUpdate")]
	MsgScMultiWaveInfoUpdate = 21303,
	[OriginalName("MSG_SC_SandBoxBossScore")]
	MsgScSandBoxBossScore = 21350,
	[OriginalName("MSG_CS_SandBoxInfo")]
	MsgCsSandBoxInfo = 21400,
	[OriginalName("MSG_SC_SandBoxInfo")]
	MsgScSandBoxInfo = 21401,
	[OriginalName("MSG_CS_SandBoxSetContract")]
	MsgCsSandBoxSetContract = 21402,
	[OriginalName("MSG_SC_SandBoxSetContract")]
	MsgScSandBoxSetContract = 21403,
	[OriginalName("MSG_CS_SandBoxOccupyGrid")]
	MsgCsSandBoxOccupyGrid = 21404,
	[OriginalName("MSG_SC_SandBoxOccupyGrid")]
	MsgScSandBoxOccupyGrid = 21405,
	[OriginalName("MSG_CS_SandBoxTicketMove")]
	MsgCsSandBoxTicketMove = 21406,
	[OriginalName("MSG_SC_SandBoxTicketMove")]
	MsgScSandBoxTicketMove = 21407,
	[OriginalName("MSG_CS_SandBoxRaid")]
	MsgCsSandBoxRaid = 21408,
	[OriginalName("MSG_SC_SandBoxRaid")]
	MsgScSandBoxRaid = 21409,
	[OriginalName("MSG_CS_SandBoxContractSettle")]
	MsgCsSandBoxContractSettle = 21410,
	[OriginalName("MSG_SC_SandBoxContractSettle")]
	MsgScSandBoxContractSettle = 21411,
	[OriginalName("MSG_SC_SandBoxStageStartInfo")]
	MsgScSandBoxStageStartInfo = 21412,
	[OriginalName("MSG_CS_SandBoxTicketStart")]
	MsgCsSandBoxTicketStart = 21413,
	[OriginalName("MSG_SC_SandBoxTicketStart")]
	MsgScSandBoxTicketStart = 21414,
	[OriginalName("MSG_CS_SandBoxTicketReset")]
	MsgCsSandBoxTicketReset = 21415,
	[OriginalName("MSG_SC_SandBoxTicketReset")]
	MsgScSandBoxTicketReset = 21416,
	[OriginalName("MSG_SC_SandBoxTicketSettle")]
	MsgScSandBoxTicketSettle = 21417,
	[OriginalName("MSG_CS_SandBoxTakeChallengeReward")]
	MsgCsSandBoxTakeChallengeReward = 21418,
	[OriginalName("MSG_SC_SandBoxTakeChallengeReward")]
	MsgScSandBoxTakeChallengeReward = 21419,
	[OriginalName("MSG_CS_GetRubyShopInfo")]
	MsgCsGetRubyShopInfo = 21420,
	[OriginalName("MSG_SC_GetRubyShopInfo")]
	MsgScGetRubyShopInfo = 21421,
	[OriginalName("MSG_CS_RubyShopBuy")]
	MsgCsRubyShopBuy = 21422,
	[OriginalName("MSG_SC_RubyShopBuy")]
	MsgScRubyShopBuy = 21423,
	[OriginalName("MSG_CS_RubyShopClaimFavorReward")]
	MsgCsRubyShopClaimFavorReward = 21424,
	[OriginalName("MSG_SC_RubyShopClaimFavorReward")]
	MsgScRubyShopClaimFavorReward = 21425,
	[OriginalName("MSG_CS_SandBoxGetRank")]
	MsgCsSandBoxGetRank = 21426,
	[OriginalName("MSG_SC_SandBoxGetRank")]
	MsgScSandBoxGetRank = 21427,
	[OriginalName("MSG_CS_SandBoxTakeRankReward")]
	MsgCsSandBoxTakeRankReward = 21428,
	[OriginalName("MSG_SC_SandBoxTakeRankReward")]
	MsgScSandBoxTakeRankReward = 21429,
	[OriginalName("MSG_CS_GetStageFight")]
	MsgCsGetStageFight = 21430,
	[OriginalName("MSG_SC_GetStageFight")]
	MsgScGetStageFight = 21431,
	[OriginalName("MSG_SC_StageFightSettle")]
	MsgScStageFightSettle = 21432,
	[OriginalName("MSG_CS_RubyShopClaimAllFavorReward")]
	MsgCsRubyShopClaimAllFavorReward = 21433,
	[OriginalName("MSG_SC_RubyShopClaimAllFavorReward")]
	MsgScRubyShopClaimAllFavorReward = 21434,
	[OriginalName("MSG_CS_GetNewbeeQuestV2")]
	MsgCsGetNewbeeQuestV2 = 21501,
	[OriginalName("MSG_SC_GetNewbeeQuestV2")]
	MsgScGetNewbeeQuestV2 = 21502,
	[OriginalName("MSG_CS_NewbeeTakeFirstRewardV2")]
	MsgCsNewbeeTakeFirstRewardV2 = 21503,
	[OriginalName("MSG_SC_NewbeeTakeFirstRewardV2")]
	MsgScNewbeeTakeFirstRewardV2 = 21504,
	[OriginalName("MSG_CS_NewbeeTakeStepRewardV2")]
	MsgCsNewbeeTakeStepRewardV2 = 21505,
	[OriginalName("MSG_SC_NewbeeTakeStepRewardV2")]
	MsgScNewbeeTakeStepRewardV2 = 21506,
	[OriginalName("MSG_SC_NewbeeStepUpdateV2")]
	MsgScNewbeeStepUpdateV2 = 21507,
	[OriginalName("MSG_CS_PazzleStageInfo")]
	MsgCsPazzleStageInfo = 21601,
	[OriginalName("MSG_SC_PazzleStageInfo")]
	MsgScPazzleStageInfo = 21602,
	[OriginalName("MSG_CS_PazzleStageGetReward")]
	MsgCsPazzleStageGetReward = 21603,
	[OriginalName("MSG_SC_PazzleStageGetReward")]
	MsgScPazzleStageGetReward = 21604,
	[OriginalName("MSG_CS_JigsawInfo")]
	MsgCsJigsawInfo = 21651,
	[OriginalName("MSG_SC_JigsawInfo")]
	MsgScJigsawInfo = 21652,
	[OriginalName("MSG_CS_JigsawCompleteOnePic")]
	MsgCsJigsawCompleteOnePic = 21653,
	[OriginalName("MSG_SC_JigsawCompleteOnePic")]
	MsgScJigsawCompleteOnePic = 21654,
	[OriginalName("MSG_CS_JigsawClaimReward")]
	MsgCsJigsawClaimReward = 21655,
	[OriginalName("MSG_SC_JigsawClaimReward")]
	MsgScJigsawClaimReward = 21656,
	[OriginalName("MSG_CS_GetGradeInfo")]
	MsgCsGetGradeInfo = 21701,
	[OriginalName("MSG_SC_GetGradeInfo")]
	MsgScGetGradeInfo = 21702,
	[OriginalName("MSG_CS_TakeGradeReward")]
	MsgCsTakeGradeReward = 21703,
	[OriginalName("MSG_SC_TakeGradeReward")]
	MsgScTakeGradeReward = 21704,
	[OriginalName("MSG_CS_UnlockTalent")]
	MsgCsUnlockTalent = 21705,
	[OriginalName("MSG_SC_UnlockTalent")]
	MsgScUnlockTalent = 21706,
	[OriginalName("MSG_CS_RougeMapSync")]
	MsgCsRougeMapSync = 21720,
	[OriginalName("MSG_SC_RougeMapSync")]
	MsgScRougeMapSync = 21721,
	[OriginalName("MSG_SC_RougeShopNodeSync")]
	MsgScRougeShopNodeSync = 21722,
	[OriginalName("MSG_SC_RougeSelectNodeSync")]
	MsgScRougeSelectNodeSync = 21723,
	[OriginalName("MSG_SC_RougeSupplyNodeSync")]
	MsgScRougeSupplyNodeSync = 21724,
	[OriginalName("MSG_CS_RougeSelectNodeChoose")]
	MsgCsRougeSelectNodeChoose = 21725,
	[OriginalName("MSG_SC_RougeSelectNodeChoose")]
	MsgScRougeSelectNodeChoose = 21726,
	[OriginalName("MSG_CS_RougeSupplyNodeChoose")]
	MsgCsRougeSupplyNodeChoose = 21727,
	[OriginalName("MSG_SC_RougeSupplyNodeChoose")]
	MsgScRougeSupplyNodeChoose = 21728,
	[OriginalName("MSG_CS_RougeBattleNodeChoose")]
	MsgCsRougeBattleNodeChoose = 21729,
	[OriginalName("MSG_SC_RougeBattleNodeChoose")]
	MsgScRougeBattleNodeChoose = 21730,
	[OriginalName("MSG_CS_RougeShopNodeChoose")]
	MsgCsRougeShopNodeChoose = 21731,
	[OriginalName("MSG_SC_RougeShopNodeChoose")]
	MsgScRougeShopNodeChoose = 21732,
	[OriginalName("MSG_CS_RougeGetReward")]
	MsgCsRougeGetReward = 21733,
	[OriginalName("MSG_SC_RougeRewardPush")]
	MsgScRougeRewardPush = 21734,
	[OriginalName("MSG_SC_RougeGetReward")]
	MsgScRougeGetReward = 21735,
	[OriginalName("MSG_CS_RougeChooseChipReward")]
	MsgCsRougeChooseChipReward = 21736,
	[OriginalName("MSG_SC_RougeChooseChipReward")]
	MsgScRougeChooseChipReward = 21737,
	[OriginalName("MSG_CS_RougeEnterNode")]
	MsgCsRougeEnterNode = 21739,
	[OriginalName("MSG_SC_RougeEnterNode")]
	MsgScRougeEnterNode = 21740,
	[OriginalName("MSG_CS_RougeExitNode")]
	MsgCsRougeExitNode = 21741,
	[OriginalName("MSG_SC_RougeExitNode")]
	MsgScRougeExitNode = 21742,
	[OriginalName("MSG_CS_RougeGameReward")]
	MsgCsRougeGameReward = 21743,
	[OriginalName("MSG_CS_RougeStartMap")]
	MsgCsRougeStartMap = 21744,
	[OriginalName("MSG_SC_RougeStartMap")]
	MsgScRougeStartMap = 21745,
	[OriginalName("MSG_CS_TpsShootInfo")]
	MsgCsTpsShootInfo = 21751,
	[OriginalName("MSG_SC_TpsShootInfo")]
	MsgScTpsShootInfo = 21752,
	[OriginalName("MSG_CS_TpsShootStart")]
	MsgCsTpsShootStart = 21753,
	[OriginalName("MSG_SC_TpsShootStart")]
	MsgScTpsShootStart = 21754,
	[OriginalName("MSG_CS_TpsShootFinish")]
	MsgCsTpsShootFinish = 21755,
	[OriginalName("MSG_SC_TpsShootFinish")]
	MsgScTpsShootFinish = 21756,
	[OriginalName("MSG_CS_TpsShootRank")]
	MsgCsTpsShootRank = 21757,
	[OriginalName("MSG_SC_TpsShootRank")]
	MsgScTpsShootRank = 21758,
	[OriginalName("MSG_CS_ShootspaceInfo")]
	MsgCsShootspaceInfo = 21761,
	[OriginalName("MSG_SC_ShootspaceInfo")]
	MsgScShootspaceInfo = 21762,
	[OriginalName("MSG_CS_ShootspaceStart")]
	MsgCsShootspaceStart = 21763,
	[OriginalName("MSG_SC_ShootspaceStart")]
	MsgScShootspaceStart = 21764,
	[OriginalName("MSG_CS_ShootspaceFinish")]
	MsgCsShootspaceFinish = 21765,
	[OriginalName("MSG_SC_ShootspaceFinish")]
	MsgScShootspaceFinish = 21766,
	[OriginalName("MSG_CS_ShootspaceGetTalent")]
	MsgCsShootspaceGetTalent = 21767,
	[OriginalName("MSG_SC_ShootspaceGetTalent")]
	MsgScShootspaceGetTalent = 21768,
	[OriginalName("MSG_CS_LoveSendGift")]
	MsgCsLoveSendGift = 21801,
	[OriginalName("MSG_SC_LoveSendGift")]
	MsgScLoveSendGift = 21802,
	[OriginalName("MSG_CS_LoveSendEventGift")]
	MsgCsLoveSendEventGift = 21803,
	[OriginalName("MSG_SC_LoveSendEventGift")]
	MsgScLoveSendEventGift = 21804,
	[OriginalName("MSG_SC_LoveLevelUpdate")]
	MsgScLoveLevelUpdate = 21805,
	[OriginalName("MSG_CS_LoveVow")]
	MsgCsLoveVow = 21806,
	[OriginalName("MSG_SC_LoveVow")]
	MsgScLoveVow = 21807,
	[OriginalName("MSG_CS_LoveUpgradeDirectly")]
	MsgCsLoveUpgradeDirectly = 21808,
	[OriginalName("MSG_SC_LoveUpgradeDirectly")]
	MsgScLoveUpgradeDirectly = 21809,
	[OriginalName("MSG_CS_GuildList")]
	MsgCsGuildList = 21900,
	[OriginalName("MSG_SC_GuildList")]
	MsgScGuildList = 21901,
	[OriginalName("MSG_CS_SearchGuild")]
	MsgCsSearchGuild = 21902,
	[OriginalName("MSG_SC_SearchGuild")]
	MsgScSearchGuild = 21903,
	[OriginalName("MSG_CS_GuildInfo")]
	MsgCsGuildInfo = 21904,
	[OriginalName("MSG_SC_GuildInfo")]
	MsgScGuildInfo = 21905,
	[OriginalName("MSG_CS_CreateGuild")]
	MsgCsCreateGuild = 21906,
	[OriginalName("MSG_SC_CreateGuild")]
	MsgScCreateGuild = 21907,
	[OriginalName("MSG_CS_JoinGuild")]
	MsgCsJoinGuild = 21908,
	[OriginalName("MSG_SC_JoinGuild")]
	MsgScJoinGuild = 21909,
	[OriginalName("MSG_CS_LeaveGuild")]
	MsgCsLeaveGuild = 21910,
	[OriginalName("MSG_SC_LeaveGuild")]
	MsgScLeaveGuild = 21911,
	[OriginalName("MSG_CS_GuildApplyList")]
	MsgCsGuildApplyList = 21912,
	[OriginalName("MSG_SC_GuildApplyList")]
	MsgScGuildApplyList = 21913,
	[OriginalName("MSG_CS_HandleGuildApply")]
	MsgCsHandleGuildApply = 21914,
	[OriginalName("MSG_SC_HandleGuildApply")]
	MsgScHandleGuildApply = 21915,
	[OriginalName("MSG_CS_GuildMemberList")]
	MsgCsGuildMemberList = 21916,
	[OriginalName("MSG_SC_GuildMemberList")]
	MsgScGuildMemberList = 21917,
	[OriginalName("MSG_CS_SetGuildJob")]
	MsgCsSetGuildJob = 21918,
	[OriginalName("MSG_SC_SetGuildJob")]
	MsgScSetGuildJob = 21919,
	[OriginalName("MSG_CS_KickGuildMember")]
	MsgCsKickGuildMember = 21920,
	[OriginalName("MSG_SC_KickGuildMember")]
	MsgScKickGuildMember = 21921,
	[OriginalName("MSG_CS_ChangeGuildName")]
	MsgCsChangeGuildName = 21922,
	[OriginalName("MSG_SC_ChangeGuildName")]
	MsgScChangeGuildName = 21923,
	[OriginalName("MSG_CS_ChangeGuildAnnouncement")]
	MsgCsChangeGuildAnnouncement = 21924,
	[OriginalName("MSG_SC_ChangeGuildAnnouncement")]
	MsgScChangeGuildAnnouncement = 21925,
	[OriginalName("MSG_CS_ChangeGuildDeclaration")]
	MsgCsChangeGuildDeclaration = 21926,
	[OriginalName("MSG_SC_ChangeGuildDeclaration")]
	MsgScChangeGuildDeclaration = 21927,
	[OriginalName("MSG_CS_SetGuildAutoApprove")]
	MsgCsSetGuildAutoApprove = 21928,
	[OriginalName("MSG_SC_SetGuildAutoApprove")]
	MsgScSetGuildAutoApprove = 21929,
	[OriginalName("MSG_CS_ChangeGuildFlag")]
	MsgCsChangeGuildFlag = 21930,
	[OriginalName("MSG_SC_ChangeGuildFlag")]
	MsgScChangeGuildFlag = 21931,
	[OriginalName("MSG_CS_ChangeGuildSign")]
	MsgCsChangeGuildSign = 21932,
	[OriginalName("MSG_SC_ChangeGuildSign")]
	MsgScChangeGuildSign = 21933,
	[OriginalName("MSG_CS_GetGuildSupplyList")]
	MsgCsGetGuildSupplyList = 21934,
	[OriginalName("MSG_SC_GetGuildSupplyList")]
	MsgScGetGuildSupplyList = 21935,
	[OriginalName("MSG_CS_GetGuildSupplyDetail")]
	MsgCsGetGuildSupplyDetail = 21936,
	[OriginalName("MSG_SC_GetGuildSupplyDetail")]
	MsgScGetGuildSupplyDetail = 21937,
	[OriginalName("MSG_CS_GainSupply")]
	MsgCsGainSupply = 21938,
	[OriginalName("MSG_SC_GainSupply")]
	MsgScGainSupply = 21939,
	[OriginalName("MSG_CS_ChangeLeader")]
	MsgCsChangeLeader = 21940,
	[OriginalName("MSG_SC_ChangeLeader")]
	MsgScChangeLeader = 21941,
	[OriginalName("MSG_CS_DisbandGuild")]
	MsgCsDisbandGuild = 21942,
	[OriginalName("MSG_SC_DisbandGuild")]
	MsgScDisbandGuild = 21943,
	[OriginalName("MSG_CS_GuildSelfApplyList")]
	MsgCsGuildSelfApplyList = 21944,
	[OriginalName("MSG_SC_GuildSelfApplyList")]
	MsgScGuildSelfApplyList = 21945,
	[OriginalName("MSG_CS_GetGuildScoreRank")]
	MsgCsGetGuildScoreRank = 21946,
	[OriginalName("MSG_SC_GetGuildScoreRank")]
	MsgScGetGuildScoreRank = 21947,
	[OriginalName("MSG_CS_GainIndividualScoreReward")]
	MsgCsGainIndividualScoreReward = 21948,
	[OriginalName("MSG_SC_GainIndividualScoreReward")]
	MsgScGainIndividualScoreReward = 21949,
	[OriginalName("MSG_CS_GainGuildScoreReward")]
	MsgCsGainGuildScoreReward = 21950,
	[OriginalName("MSG_SC_GainGuildScoreReward")]
	MsgScGainGuildScoreReward = 21951,
	[OriginalName("MSG_CS_GetGuildBattleMissionInfo")]
	MsgCsGetGuildBattleMissionInfo = 21952,
	[OriginalName("MSG_SC_GetGuildBattleMissionInfo")]
	MsgScGetGuildBattleMissionInfo = 21953,
	[OriginalName("MSG_CS_GuildCancelSelfApply")]
	MsgCsGuildCancelSelfApply = 21954,
	[OriginalName("MSG_SC_GuildCancelSelfApply")]
	MsgScGuildCancelSelfApply = 21955,
	[OriginalName("MSG_SC_GuildKick")]
	MsgScGuildKick = 21956,
	[OriginalName("MSG_CS_GetGuildBattleRecord")]
	MsgCsGetGuildBattleRecord = 21957,
	[OriginalName("MSG_SC_GetGuildBattleRecord")]
	MsgScGetGuildBattleRecord = 21958,
	[OriginalName("MSG_CS_GetGuildTrends")]
	MsgCsGetGuildTrends = 21959,
	[OriginalName("MSG_SC_GetGuildTrends")]
	MsgScGetGuildTrends = 21960,
	[OriginalName("MSG_CS_BuyGuildBattleTicket")]
	MsgCsBuyGuildBattleTicket = 21961,
	[OriginalName("MSG_SC_BuyGuildBattleTicket")]
	MsgScBuyGuildBattleTicket = 21962,
	[OriginalName("MSG_SC_GuildSync")]
	MsgScGuildSync = 21963,
	[OriginalName("MSG_SC_GuildBattlePreResult")]
	MsgScGuildBattlePreResult = 21964,
	[OriginalName("MSG_CS_GetGuildRankGunDetailList")]
	MsgCsGetGuildRankGunDetailList = 21965,
	[OriginalName("MSG_SC_GetGuildRankGunDetailList")]
	MsgScGetGuildRankGunDetailList = 21966,
	[OriginalName("MSG_CS_GetGuildRecommendRankList")]
	MsgCsGetGuildRecommendRankList = 21967,
	[OriginalName("MSG_SC_GetGuildRecommendRankList")]
	MsgScGetGuildRecommendRankList = 21968,
	[OriginalName("MSG_SC_GuildWarPhaseUpdate")]
	MsgScGuildWarPhaseUpdate = 21969,
	[OriginalName("MSG_CS_GuildWarChooseInfo")]
	MsgCsGuildWarChooseInfo = 21970,
	[OriginalName("MSG_SC_GuildWarChooseInfo")]
	MsgScGuildWarChooseInfo = 21971,
	[OriginalName("MSG_CS_GuildWarChooseUpdate")]
	MsgCsGuildWarChooseUpdate = 21972,
	[OriginalName("MSG_SC_GuildWarChooseUpdate")]
	MsgScGuildWarChooseUpdate = 21973,
	[OriginalName("MSG_CS_GuildWarStory")]
	MsgCsGuildWarStory = 21974,
	[OriginalName("MSG_SC_GuildWarStory")]
	MsgScGuildWarStory = 21975,
	[OriginalName("MSG_CS_GuildWarInformation")]
	MsgCsGuildWarInformation = 21976,
	[OriginalName("MSG_SC_GuildWarInformation")]
	MsgScGuildWarInformation = 21977,
	[OriginalName("MSG_CS_GuildWarWorldQuest")]
	MsgCsGuildWarWorldQuest = 21978,
	[OriginalName("MSG_SC_GuildWarWorldQuest")]
	MsgScGuildWarWorldQuest = 21979,
	[OriginalName("MSG_CS_GuildWarExploreInfo")]
	MsgCsGuildWarExploreInfo = 21980,
	[OriginalName("MSG_SC_GuildWarExploreInfo")]
	MsgScGuildWarExploreInfo = 21981,
	[OriginalName("MSG_CS_GuildWarExploreStart")]
	MsgCsGuildWarExploreStart = 21982,
	[OriginalName("MSG_SC_GuildWarExploreStart")]
	MsgScGuildWarExploreStart = 21983,
	[OriginalName("MSG_CS_GuildWarExploreOp")]
	MsgCsGuildWarExploreOp = 21984,
	[OriginalName("MSG_SC_GuildWarExploreOp")]
	MsgScGuildWarExploreOp = 21985,
	[OriginalName("MSG_CS_GuildWarExploreSettle")]
	MsgCsGuildWarExploreSettle = 21986,
	[OriginalName("MSG_SC_GuildWarExploreSettle")]
	MsgScGuildWarExploreSettle = 21987,
	[OriginalName("MSG_CS_GuildWarIndividualRewards")]
	MsgCsGuildWarIndividualRewards = 21988,
	[OriginalName("MSG_SC_GuildWarIndividualRewards")]
	MsgScGuildWarIndividualRewards = 21989,
	[OriginalName("MSG_CS_GuildWarGetIndividualRewards")]
	MsgCsGuildWarGetIndividualRewards = 21990,
	[OriginalName("MSG_SC_GuildWarGetIndividualRewards")]
	MsgScGuildWarGetIndividualRewards = 21991,
	[OriginalName("MSG_CS_GuildWarReadStory")]
	MsgCsGuildWarReadStory = 21992,
	[OriginalName("MSG_SC_GuildWarReadStory")]
	MsgScGuildWarReadStory = 21993,
	[OriginalName("MSG_CS_GetGuildWarExploreRecord")]
	MsgCsGetGuildWarExploreRecord = 21994,
	[OriginalName("MSG_SC_GetGuildWarExploreRecord")]
	MsgScGetGuildWarExploreRecord = 21995,
	[OriginalName("MSG_CS_GetGuildWarPointRank")]
	MsgCsGetGuildWarPointRank = 21996,
	[OriginalName("MSG_SC_GetGuildWarPointRank")]
	MsgScGetGuildWarPointRank = 21997,
	[OriginalName("MSG_CS_ControlRoomScheme")]
	MsgCsControlRoomScheme = 21999,
	[OriginalName("MSG_SC_ControlRoomScheme")]
	MsgScControlRoomScheme = 21998,
	[OriginalName("MSG_CS_ControlRoomInfo")]
	MsgCsControlRoomInfo = 22000,
	[OriginalName("MSG_SC_ControlRoomInfo")]
	MsgScControlRoomInfo = 22001,
	[OriginalName("MSG_CS_ControlRoomUpgrade")]
	MsgCsControlRoomUpgrade = 22002,
	[OriginalName("MSG_SC_ControlRoomUpgrade")]
	MsgScControlRoomUpgrade = 22003,
	[OriginalName("MSG_CS_ControlRoomWithdrawStamina")]
	MsgCsControlRoomWithdrawStamina = 22004,
	[OriginalName("MSG_SC_ControlRoomWithdrawStamina")]
	MsgScControlRoomWithdrawStamina = 22005,
	[OriginalName("MSG_CS_ControlRoomSetGainItem")]
	MsgCsControlRoomSetGainItem = 22006,
	[OriginalName("MSG_SC_ControlRoomSetGainItem")]
	MsgScControlRoomSetGainItem = 22007,
	[OriginalName("MSG_CS_ControlRoomDispatchSettle")]
	MsgCsControlRoomDispatchSettle = 22008,
	[OriginalName("MSG_SC_ControlRoomDispatchSettle")]
	MsgScControlRoomDispatchSettle = 22009,
	[OriginalName("MSG_CS_ControlRoomRecycle")]
	MsgCsControlRoomRecycle = 22010,
	[OriginalName("MSG_SC_ControlRoomRecycle")]
	MsgScControlRoomRecycle = 22011,
	[OriginalName("MSG_CS_ControlRoomDispatch")]
	MsgCsControlRoomDispatch = 22012,
	[OriginalName("MSG_SC_ControlRoomDispatch")]
	MsgScControlRoomDispatch = 22013,
	[OriginalName("MSG_CS_ControlRoomAbortDispatch")]
	MsgCsControlRoomAbortDispatch = 22014,
	[OriginalName("MSG_SC_ControlRoomAbortDispatch")]
	MsgScControlRoomAbortDispatch = 22015,
	[OriginalName("MSG_CS_ControlRoomWithdrawGainItem")]
	MsgCsControlRoomWithdrawGainItem = 22016,
	[OriginalName("MSG_SC_ControlRoomWithdrawGainItem")]
	MsgScControlRoomWithdrawGainItem = 22017,
	[OriginalName("MSG_CS_ControlRoomSetWeaponExhibition")]
	MsgCsControlRoomSetWeaponExhibition = 22018,
	[OriginalName("MSG_SC_ControlRoomSetWeaponExhibition")]
	MsgScControlRoomSetWeaponExhibition = 22019,
	[OriginalName("MSG_SC_ControlRoomItemProductUpdate")]
	MsgScControlRoomItemProductUpdate = 22020,
	[OriginalName("MSG_CS_ControlRoomDispatchReward")]
	MsgCsControlRoomDispatchReward = 22021,
	[OriginalName("MSG_SC_ControlRoomDispatchReward")]
	MsgScControlRoomDispatchReward = 22022,
	[OriginalName("MSG_SC_ControlRoomWeekRefresh")]
	MsgScControlRoomWeekRefresh = 22023,
	[OriginalName("MSG_CS_HandmadeData")]
	MsgCsHandmadeData = 22024,
	[OriginalName("MSG_SC_HandmadeData")]
	MsgScHandmadeData = 22025,
	[OriginalName("MSG_CS_SetHandmadeData")]
	MsgCsSetHandmadeData = 22026,
	[OriginalName("MSG_SC_SetHandmadeData")]
	MsgScSetHandmadeData = 22027,
	[OriginalName("MSG_CS_SetHandmadeWallPaper")]
	MsgCsSetHandmadeWallPaper = 22028,
	[OriginalName("MSG_SC_SetHandmadeWallPaper")]
	MsgScSetHandmadeWallPaper = 22029,
	[OriginalName("MSG_CS_SetHandmadeCompart")]
	MsgCsSetHandmadeCompart = 22030,
	[OriginalName("MSG_SC_SetHandmadeCompart")]
	MsgScSetHandmadeCompart = 22031,
	[OriginalName("MSG_CS_HandmadeClaimReward")]
	MsgCsHandmadeClaimReward = 22032,
	[OriginalName("MSG_SC_HandmadeClaimReward")]
	MsgScHandmadeClaimReward = 22033,
	[OriginalName("MSG_SC_HandmadeScoreUpdate")]
	MsgScHandmadeScoreUpdate = 22034,
	[OriginalName("MSG_CS_GetAllOldScheme")]
	MsgCsGetAllOldScheme = 22035,
	[OriginalName("MSG_SC_GetAllOldScheme")]
	MsgScGetAllOldScheme = 22036,
	[OriginalName("MSG_CS_GuildWarGuildQuest")]
	MsgCsGuildWarGuildQuest = 22037,
	[OriginalName("MSG_SC_GuildWarGuildQuest")]
	MsgScGuildWarGuildQuest = 22038,
	[OriginalName("MSG_CS_GuildWarGetQuestRewards")]
	MsgCsGuildWarGetQuestRewards = 22039,
	[OriginalName("MSG_SC_GuildWarGetQuestRewards")]
	MsgScGuildWarGetQuestRewards = 22040,
	[OriginalName("MSG_CS_GetGuildWarBossrushRecord")]
	MsgCsGetGuildWarBossrushRecord = 22041,
	[OriginalName("MSG_SC_GetGuildWarBossrushRecord")]
	MsgScGetGuildWarBossrushRecord = 22042,
	[OriginalName("MSG_CS_SupportRoomInfo")]
	MsgCsSupportRoomInfo = 22043,
	[OriginalName("MSG_SC_SupportRoomInfo")]
	MsgScSupportRoomInfo = 22044,
	[OriginalName("MSG_CS_SupportRoomUpgrade")]
	MsgCsSupportRoomUpgrade = 22045,
	[OriginalName("MSG_SC_SupportRoomUpgrade")]
	MsgScSupportRoomUpgrade = 22046,
	[OriginalName("MSG_CS_SupportFormationModify")]
	MsgCsSupportFormationModify = 22047,
	[OriginalName("MSG_SC_SupportFormationModify")]
	MsgScSupportFormationModify = 22048,
	[OriginalName("MSG_CS_SupportFormationModifyName")]
	MsgCsSupportFormationModifyName = 22049,
	[OriginalName("MSG_SC_SupportFormationModifyName")]
	MsgScSupportFormationModifyName = 22050,
	[OriginalName("MSG_CS_SupportFormationAmmunitionSequence")]
	MsgCsSupportFormationAmmunitionSequence = 22051,
	[OriginalName("MSG_SC_SupportFormationAmmunitionSequence")]
	MsgScSupportFormationAmmunitionSequence = 22052,
	[OriginalName("MSG_CS_SupportFormationModifyBaseChip")]
	MsgCsSupportFormationModifyBaseChip = 22053,
	[OriginalName("MSG_SC_SupportFormationModifyBaseChip")]
	MsgScSupportFormationModifyBaseChip = 22054,
	[OriginalName("MSG_CS_SupportFormationModifyCoreChip")]
	MsgCsSupportFormationModifyCoreChip = 22055,
	[OriginalName("MSG_SC_SupportFormationModifyCoreChip")]
	MsgScSupportFormationModifyCoreChip = 22056,
	[OriginalName("MSG_CS_SupportTeams")]
	MsgCsSupportTeams = 22057,
	[OriginalName("MSG_SC_SupportTeams")]
	MsgScSupportTeams = 22058,
	[OriginalName("MSG_CS_SupportAmmunitionAuto")]
	MsgCsSupportAmmunitionAuto = 22059,
	[OriginalName("MSG_SC_SupportAmmunitionAuto")]
	MsgScSupportAmmunitionAuto = 22060,
	[OriginalName("MSG_CS_SupportChip")]
	MsgCsSupportChip = 22061,
	[OriginalName("MSG_SC_SupportChip")]
	MsgScSupportChip = 22062,
	[OriginalName("MSG_SC_AddSupportChip")]
	MsgScAddSupportChip = 22063,
	[OriginalName("MSG_CS_SupportChipBreak")]
	MsgCsSupportChipBreak = 22064,
	[OriginalName("MSG_SC_SupportChipBreak")]
	MsgScSupportChipBreak = 22065,
	[OriginalName("MSG_CS_SupportChipDecompose")]
	MsgCsSupportChipDecompose = 22066,
	[OriginalName("MSG_SC_SupportChipDecompose")]
	MsgScSupportChipDecompose = 22067,
	[OriginalName("MSG_CS_SupportChipLockUnlock")]
	MsgCsSupportChipLockUnlock = 22068,
	[OriginalName("MSG_SC_SupportChipLockUnlock")]
	MsgScSupportChipLockUnlock = 22069,
	[OriginalName("MSG_CS_GetSupportChipLockPlan")]
	MsgCsGetSupportChipLockPlan = 22070,
	[OriginalName("MSG_SC_GetSupportChipLockPlan")]
	MsgScGetSupportChipLockPlan = 22071,
	[OriginalName("MSG_CS_SupportChipBatchLockUnlock")]
	MsgCsSupportChipBatchLockUnlock = 22072,
	[OriginalName("MSG_SC_SupportChipBatchLockUnlock")]
	MsgScSupportChipBatchLockUnlock = 22073,
	[OriginalName("MSG_CS_SupportChipLockPlan")]
	MsgCsSupportChipLockPlan = 22074,
	[OriginalName("MSG_SC_SupportChipLockPlan")]
	MsgScSupportChipLockPlan = 22075,
	[OriginalName("MSG_CS_SupportChipSetLockPlan")]
	MsgCsSupportChipSetLockPlan = 22076,
	[OriginalName("MSG_SC_SupportChipSetLockPlan")]
	MsgScSupportChipSetLockPlan = 22077,
	[OriginalName("MSG_CS_SupportChipDelLockPlan")]
	MsgCsSupportChipDelLockPlan = 22078,
	[OriginalName("MSG_SC_SupportChipDelLockPlan")]
	MsgScSupportChipDelLockPlan = 22079,
	[OriginalName("MSG_SC_NewSupportTeam")]
	MsgScNewSupportTeam = 22080,
	[OriginalName("MSG_CS_SupportFormationSetBattleFormationId")]
	MsgCsSupportFormationSetBattleFormationId = 22081,
	[OriginalName("MSG_SC_SupportFormationSetBattleFormationId")]
	MsgScSupportFormationSetBattleFormationId = 22082,
	[OriginalName("MSG_CS_SupportAmmunitionCompose")]
	MsgCsSupportAmmunitionCompose = 22083,
	[OriginalName("MSG_SC_SupportAmmunitionCompose")]
	MsgScSupportAmmunitionCompose = 22084,
	[OriginalName("MSG_CS_SupportClaimSlotDefaultTeam")]
	MsgCsSupportClaimSlotDefaultTeam = 22085,
	[OriginalName("MSG_SC_SupportClaimSlotDefaultTeam")]
	MsgScSupportClaimSlotDefaultTeam = 22086,
	[OriginalName("MSG_CS_GuildWarBaseList")]
	MsgCsGuildWarBaseList = 22087,
	[OriginalName("MSG_SC_GuildWarBaseList")]
	MsgScGuildWarBaseList = 22088,
	[OriginalName("MSG_CS_GuildWarExploreStartV2")]
	MsgCsGuildWarExploreStartV2 = 22089,
	[OriginalName("MSG_SC_GuildWarExploreStartV2")]
	MsgScGuildWarExploreStartV2 = 22090,
	[OriginalName("MSG_CS_GuildWarExploreOpV2")]
	MsgCsGuildWarExploreOpV2 = 22091,
	[OriginalName("MSG_SC_GuildWarExploreOpV2")]
	MsgScGuildWarExploreOpV2 = 22092,
	[OriginalName("MSG_CS_GuildWarExploreSettleV2")]
	MsgCsGuildWarExploreSettleV2 = 22093,
	[OriginalName("MSG_SC_GuildWarExploreSettleV2")]
	MsgScGuildWarExploreSettleV2 = 22094,
	[OriginalName("MSG_CS_GuildWarBaseListV2")]
	MsgCsGuildWarBaseListV2 = 22095,
	[OriginalName("MSG_SC_GuildWarBaseListV2")]
	MsgScGuildWarBaseListV2 = 22096,
	[OriginalName("MSG_SC_GuildWarPhaseUpdateV2")]
	MsgScGuildWarPhaseUpdateV2 = 22120,
	[OriginalName("MSG_CS_GuildWarChooseInfoV2")]
	MsgCsGuildWarChooseInfoV2 = 22121,
	[OriginalName("MSG_SC_GuildWarChooseInfoV2")]
	MsgScGuildWarChooseInfoV2 = 22122,
	[OriginalName("MSG_CS_GuildWarChooseUpdateV2")]
	MsgCsGuildWarChooseUpdateV2 = 22123,
	[OriginalName("MSG_SC_GuildWarChooseUpdateV2")]
	MsgScGuildWarChooseUpdateV2 = 22124,
	[OriginalName("MSG_CS_GuildWarStoryV2")]
	MsgCsGuildWarStoryV2 = 22125,
	[OriginalName("MSG_SC_GuildWarStoryV2")]
	MsgScGuildWarStoryV2 = 22126,
	[OriginalName("MSG_CS_GuildWarInformationV2")]
	MsgCsGuildWarInformationV2 = 22127,
	[OriginalName("MSG_SC_GuildWarInformationV2")]
	MsgScGuildWarInformationV2 = 22128,
	[OriginalName("MSG_CS_GuildWarWorldQuestV2")]
	MsgCsGuildWarWorldQuestV2 = 22129,
	[OriginalName("MSG_SC_GuildWarWorldQuestV2")]
	MsgScGuildWarWorldQuestV2 = 22130,
	[OriginalName("MSG_CS_GuildWarExploreInfoV2")]
	MsgCsGuildWarExploreInfoV2 = 22131,
	[OriginalName("MSG_SC_GuildWarExploreInfoV2")]
	MsgScGuildWarExploreInfoV2 = 22132,
	[OriginalName("MSG_CS_GuildWarGetQuestRewardsV2")]
	MsgCsGuildWarGetQuestRewardsV2 = 22133,
	[OriginalName("MSG_SC_GuildWarGetQuestRewardsV2")]
	MsgScGuildWarGetQuestRewardsV2 = 22134,
	[OriginalName("MSG_CS_GetGuildWarBossrushRecordV2")]
	MsgCsGetGuildWarBossrushRecordV2 = 22135,
	[OriginalName("MSG_SC_GetGuildWarBossrushRecordV2")]
	MsgScGetGuildWarBossrushRecordV2 = 22136,
	[OriginalName("MSG_CS_GuildWarIndividualRewardsV2")]
	MsgCsGuildWarIndividualRewardsV2 = 22139,
	[OriginalName("MSG_SC_GuildWarIndividualRewardsV2")]
	MsgScGuildWarIndividualRewardsV2 = 22140,
	[OriginalName("MSG_CS_GuildWarGetIndividualRewardsV2")]
	MsgCsGuildWarGetIndividualRewardsV2 = 22141,
	[OriginalName("MSG_SC_GuildWarGetIndividualRewardsV2")]
	MsgScGuildWarGetIndividualRewardsV2 = 22142,
	[OriginalName("MSG_CS_GuildWarReadStoryV2")]
	MsgCsGuildWarReadStoryV2 = 22143,
	[OriginalName("MSG_SC_GuildWarReadStoryV2")]
	MsgScGuildWarReadStoryV2 = 22144,
	[OriginalName("MSG_CS_GetGuildWarExploreRecordV2")]
	MsgCsGetGuildWarExploreRecordV2 = 22145,
	[OriginalName("MSG_SC_GetGuildWarExploreRecordV2")]
	MsgScGetGuildWarExploreRecordV2 = 22146,
	[OriginalName("MSG_CS_GetGuildWarPointRankV2")]
	MsgCsGetGuildWarPointRankV2 = 22147,
	[OriginalName("MSG_SC_GetGuildWarPointRankV2")]
	MsgScGetGuildWarPointRankV2 = 22148,
	[OriginalName("MSG_CS_ChangeLanguage")]
	MsgCsChangeLanguage = 22100,
	[OriginalName("MSG_SC_ChangeLanguage")]
	MsgScChangeLanguage = 22101,
	[OriginalName("MSG_CS_DungeonActivityInfo")]
	MsgCsDungeonActivityInfo = 22200,
	[OriginalName("MSG_SC_DungeonActivityInfo")]
	MsgScDungeonActivityInfo = 22201,
	[OriginalName("MSG_CS_EnterDungeon")]
	MsgCsEnterDungeon = 22202,
	[OriginalName("MSG_SC_EnterDungeon")]
	MsgScEnterDungeon = 22203,
	[OriginalName("MSG_CS_OpenGrid")]
	MsgCsOpenGrid = 22204,
	[OriginalName("MSG_SC_OpenGrid")]
	MsgScOpenGrid = 22205,
	[OriginalName("MSG_CS_InteractWithGrid")]
	MsgCsInteractWithGrid = 22206,
	[OriginalName("MSG_SC_InteractWithGrid")]
	MsgScInteractWithGrid = 22207,
	[OriginalName("MSG_CS_LeaveDungeon")]
	MsgCsLeaveDungeon = 22208,
	[OriginalName("MSG_SC_LeaveDungeon")]
	MsgScLeaveDungeon = 22209,
	[OriginalName("MSG_CS_GetDungeonInfo")]
	MsgCsGetDungeonInfo = 22210,
	[OriginalName("MSG_SC_GetDungeonInfo")]
	MsgScGetDungeonInfo = 22211,
	[OriginalName("MSG_CS_FreeSkinInfo")]
	MsgCsFreeSkinInfo = 22300,
	[OriginalName("MSG_SC_FreeSkinInfo")]
	MsgScFreeSkinInfo = 22301,
	[OriginalName("MSG_CS_FreeSkinGetReward")]
	MsgCsFreeSkinGetReward = 22302,
	[OriginalName("MSG_SC_FreeSkinGetReward")]
	MsgScFreeSkinGetReward = 22303,
	[OriginalName("MSG_CS_GetActivityConversion")]
	MsgCsGetActivityConversion = 22310,
	[OriginalName("MSG_SC_GetActivityConversion")]
	MsgScGetActivityConversion = 22311,
	[OriginalName("MSG_CS_ActivityConversionGetReward")]
	MsgCsActivityConversionGetReward = 22312,
	[OriginalName("MSG_SC_ActivityConversionGetReward")]
	MsgScActivityConversionGetReward = 22313,
	[OriginalName("MSG_CS_ActivityNewSystemReward")]
	MsgCsActivityNewSystemReward = 22314,
	[OriginalName("MSG_SC_ActivityNewSystemReward")]
	MsgScActivityNewSystemReward = 22315,
	[OriginalName("MSG_CS_ActivityLotteryInfo")]
	MsgCsActivityLotteryInfo = 22320,
	[OriginalName("MSG_SC_ActivityLotteryInfo")]
	MsgScActivityLotteryInfo = 22321,
	[OriginalName("MSG_CS_OperationMiniGameInfo")]
	MsgCsOperationMiniGameInfo = 22322,
	[OriginalName("MSG_SC_OperationMiniGameInfo")]
	MsgScOperationMiniGameInfo = 22323,
	[OriginalName("MSG_CS_OperationMiniGameStart")]
	MsgCsOperationMiniGameStart = 22324,
	[OriginalName("MSG_SC_OperationMiniGameStart")]
	MsgScOperationMiniGameStart = 22325,
	[OriginalName("MSG_CS_OperationMiniGameFinish")]
	MsgCsOperationMiniGameFinish = 22326,
	[OriginalName("MSG_SC_OperationMiniGameFinish")]
	MsgScOperationMiniGameFinish = 22327,
	[OriginalName("MSG_CS_JoinBattleGroup")]
	MsgCsJoinBattleGroup = 22950,
	[OriginalName("MSG_SC_JoinBattleGroup")]
	MsgScJoinBattleGroup = 22951,
	[OriginalName("MSG_SC_AsyncPvpSeasonUpdate")]
	MsgScAsyncPvpSeasonUpdate = 22952,
	[OriginalName("MSG_CS_AsyncPvpRefreshMatch")]
	MsgCsAsyncPvpRefreshMatch = 22953,
	[OriginalName("MSG_SC_AsyncPvpRefreshMatch")]
	MsgScAsyncPvpRefreshMatch = 22954,
	[OriginalName("MSG_CS_AsyncPvpStartBattle")]
	MsgCsAsyncPvpStartBattle = 22955,
	[OriginalName("MSG_CS_AsyncPvpOpponentDailyRefresh")]
	MsgCsAsyncPvpOpponentDailyRefresh = 22957,
	[OriginalName("MSG_SC_AsyncPvpOpponentDailyRefresh")]
	MsgScAsyncPvpOpponentDailyRefresh = 22958,
	[OriginalName("MSG_CS_AsyncPvpProgressReward")]
	MsgCsAsyncPvpProgressReward = 22959,
	[OriginalName("MSG_SC_AsyncPvpProgressReward")]
	MsgScAsyncPvpProgressReward = 22960,
	[OriginalName("MSG_SC_AsyncPvpPointInfo")]
	MsgScAsyncPvpPointInfo = 22961,
	[OriginalName("MSG_CS_AsyncPvpDanReward")]
	MsgCsAsyncPvpDanReward = 22962,
	[OriginalName("MSG_SC_AsyncPvpDanReward")]
	MsgScAsyncPvpDanReward = 22963,
	[OriginalName("MSG_CS_AsyncPvpRank")]
	MsgCsAsyncPvpRank = 22964,
	[OriginalName("MSG_SC_AsyncPvpRankRsp")]
	MsgScAsyncPvpRankRsp = 22965,
	[OriginalName("MSG_CS_AsyncPvpHistory")]
	MsgCsAsyncPvpHistory = 22966,
	[OriginalName("MSG_SC_AsyncPvpHistory")]
	MsgScAsyncPvpHistory = 22967,
	[OriginalName("MSG_CS_AsyncDefendSequence")]
	MsgCsAsyncDefendSequence = 22968,
	[OriginalName("MSG_SC_AsyncPvpDefendSequence")]
	MsgScAsyncPvpDefendSequence = 22969,
	[OriginalName("MSG_CS_AsyncModifyDefend")]
	MsgCsAsyncModifyDefend = 22970,
	[OriginalName("MSG_SC_AsyncModifyDefend")]
	MsgScAsyncModifyDefend = 22971,
	[OriginalName("MSG_CS_RichManData")]
	MsgCsRichManData = 23000,
	[OriginalName("MSG_SC_RichManData")]
	MsgScRichManData = 23001,
	[OriginalName("MSG_CS_RichManStartGame")]
	MsgCsRichManStartGame = 23002,
	[OriginalName("MSG_SC_RichManStartGame")]
	MsgScRichManStartGame = 23003,
	[OriginalName("MSG_CS_RichManResume")]
	MsgCsRichManResume = 23004,
	[OriginalName("MSG_SC_RichManResume")]
	MsgScRichManResume = 23005,
	[OriginalName("MSG_CS_RichManSettleGame")]
	MsgCsRichManSettleGame = 23006,
	[OriginalName("MSG_SC_RichManSettleGame")]
	MsgScRichManSettleGame = 23007,
	[OriginalName("MSG_CS_RichManCmd")]
	MsgCsRichManCmd = 23008,
	[OriginalName("MSG_SC_RichManCmd")]
	MsgScRichManCmd = 23009,
	[OriginalName("MSG_SC_RichManEventNotify")]
	MsgScRichManEventNotify = 23010,
	[OriginalName("MSG_SC_RichManUpdate")]
	MsgScRichManUpdate = 23011,
	[OriginalName("MSG_CS_RichManRank")]
	MsgCsRichManRank = 23012,
	[OriginalName("MSG_SC_RichManRank")]
	MsgScRichManRank = 23013,
	[OriginalName("MSG_CS_TimeZone")]
	MsgCsTimeZone = 23014,
	[OriginalName("MSG_SC_TimeZone")]
	MsgScTimeZone = 23015,
	[OriginalName("MSG_SC_HotfixNotice")]
	MsgScHotfixNotice = 23016,
	[OriginalName("MSG_SC_HotfixNoticeSync")]
	MsgScHotfixNoticeSync = 23017,
	[OriginalName("MSG_CS_ExGetThemesInfo")]
	MsgCsExGetThemesInfo = 23021,
	[OriginalName("MSG_SC_ExGetThemesInfo")]
	MsgScExGetThemesInfo = 23022,
	[OriginalName("MSG_CS_ExPickThemeReward")]
	MsgCsExPickThemeReward = 23023,
	[OriginalName("MSG_SC_ExPickThemeReward")]
	MsgScExPickThemeReward = 23024,
	[OriginalName("MSG_CS_RougeAllPlans")]
	MsgCsRougeAllPlans = 23095,
	[OriginalName("MSG_SC_RougeAllPlans")]
	MsgScRougeAllPlans = 23096,
	[OriginalName("MSG_SC_RougeMapGunModify")]
	MsgScRougeMapGunModify = 23097,
	[OriginalName("MSG_SC_RougeMapChipList")]
	MsgScRougeMapChipList = 23098,
	[OriginalName("MSG_CS_RougePackOp")]
	MsgCsRougePackOp = 23099,
	[OriginalName("MSG_SC_RougePackOp")]
	MsgScRougePackOp = 23100,
	[OriginalName("MSG_CS_GetRougeInfo")]
	MsgCsGetRougeInfo = 23101,
	[OriginalName("MSG_SC_GetRougeInfo")]
	MsgScGetRougeInfo = 23102,
	[OriginalName("MSG_CS_RougeStart")]
	MsgCsRougeStart = 23103,
	[OriginalName("MSG_SC_RougeStart")]
	MsgScRougeStart = 23104,
	[OriginalName("MSG_CS_GetRougeMapInfo")]
	MsgCsGetRougeMapInfo = 23105,
	[OriginalName("MSG_SC_GetRougeMapInfo")]
	MsgScGetRougeMapInfo = 23106,
	[OriginalName("MSG_CS_RougeNodeOpen")]
	MsgCsRougeNodeOpen = 23107,
	[OriginalName("MSG_SC_RougeNodeOpen")]
	MsgScRougeNodeOpen = 23108,
	[OriginalName("MSG_CS_RougeNodeInteract")]
	MsgCsRougeNodeInteract = 23109,
	[OriginalName("MSG_SC_RougeNodeInteract")]
	MsgScRougeNodeInteract = 23110,
	[OriginalName("MSG_CS_RougeTakeGradeReward")]
	MsgCsRougeTakeGradeReward = 23111,
	[OriginalName("MSG_SC_RougeTakeGradeReward")]
	MsgScRougeTakeGradeReward = 23112,
	[OriginalName("MSG_CS_RougeUnlockTalent")]
	MsgCsRougeUnlockTalent = 23113,
	[OriginalName("MSG_SC_RougeUnlockTalent")]
	MsgScRougeUnlockTalent = 23114,
	[OriginalName("MSG_CS_RougeChooseChip")]
	MsgCsRougeChooseChip = 23115,
	[OriginalName("MSG_SC_RougeChooseChip")]
	MsgScRougeChooseChip = 23116,
	[OriginalName("MSG_CS_RougeFinish")]
	MsgCsRougeFinish = 23117,
	[OriginalName("MSG_SC_RougeFinish")]
	MsgScRougeFinish = 23118,
	[OriginalName("MSG_CS_RougePrepare")]
	MsgCsRougePrepare = 23119,
	[OriginalName("MSG_SC_RougePrepare")]
	MsgScRougePrepare = 23120,
	[OriginalName("MSG_CS_RougeCancelPrepare")]
	MsgCsRougeCancelPrepare = 23121,
	[OriginalName("MSG_SC_RougeCancelPrepare")]
	MsgScRougeCancelPrepare = 23122,
	[OriginalName("MSG_CS_RougeNodePreview")]
	MsgCsRougeNodePreview = 23123,
	[OriginalName("MSG_SC_RougeNodePreview")]
	MsgScRougeNodePreview = 23124,
	[OriginalName("MSG_SC_RougeEmptyPackageExchange")]
	MsgScRougeEmptyPackageExchange = 23125,
	[OriginalName("MSG_CS_KittyCafeInfo")]
	MsgCsKittyCafeInfo = 23130,
	[OriginalName("MSG_SC_KittyCafeInfo")]
	MsgScKittyCafeInfo = 23131,
	[OriginalName("MSG_CS_KittyCafeMakeCoffee")]
	MsgCsKittyCafeMakeCoffee = 23132,
	[OriginalName("MSG_SC_KittyCafeMakeCoffee")]
	MsgScKittyCafeMakeCoffee = 23133,
	[OriginalName("MSG_CS_KittyCafeUnlockCat")]
	MsgCsKittyCafeUnlockCat = 23134,
	[OriginalName("MSG_SC_KittyCafeUnlockCat")]
	MsgScKittyCafeUnlockCat = 23135,
	[OriginalName("MSG_CS_KittyCafeSetStaff")]
	MsgCsKittyCafeSetStaff = 23136,
	[OriginalName("MSG_SC_KittyCafeSetStaff")]
	MsgScKittyCafeSetStaff = 23137,
	[OriginalName("MSG_SC_KittyCafeUpgrade")]
	MsgScKittyCafeUpgrade = 23138,
	[OriginalName("MSG_CS_KittyCafe2Info")]
	MsgCsKittyCafe2Info = 23140,
	[OriginalName("MSG_SC_KittyCafe2Info")]
	MsgScKittyCafe2Info = 23141,
	[OriginalName("MSG_CS_KittyCafe2UnlockCat")]
	MsgCsKittyCafe2UnlockCat = 23142,
	[OriginalName("MSG_SC_KittyCafe2UnlockCat")]
	MsgScKittyCafe2UnlockCat = 23143,
	[OriginalName("MSG_CS_KittyCafe2SetStaff")]
	MsgCsKittyCafe2SetStaff = 23144,
	[OriginalName("MSG_SC_KittyCafe2SetStaff")]
	MsgScKittyCafe2SetStaff = 23145,
	[OriginalName("MSG_SC_KittyCafe2Upgrade")]
	MsgScKittyCafe2Upgrade = 23146,
	[OriginalName("MSG_CS_KittyCafe2SettleLevel")]
	MsgCsKittyCafe2SettleLevel = 23147,
	[OriginalName("MSG_SC_KittyCafe2SettleLevel")]
	MsgScKittyCafe2SettleLevel = 23148,
	[OriginalName("MSG_CS_KittyCafe2CollectionReward")]
	MsgCsKittyCafe2CollectionReward = 23149,
	[OriginalName("MSG_SC_KittyCafe2CollectionReward")]
	MsgScKittyCafe2CollectionReward = 23150,
	[OriginalName("MSG_SC_KittyCafe2DailyEarningsUpdate")]
	MsgScKittyCafe2DailyEarningsUpdate = 23151,
	[OriginalName("MSG_CS_KittyCafe2SettleDailyLevel")]
	MsgCsKittyCafe2SettleDailyLevel = 23152,
	[OriginalName("MSG_SC_KittyCafe2SettleDailyLevel")]
	MsgScKittyCafe2SettleDailyLevel = 23153,
	[OriginalName("MSG_CS_KittyCafe2AllCollectionReward")]
	MsgCsKittyCafe2AllCollectionReward = 23154,
	[OriginalName("MSG_SC_KittyCafe2AllCollectionReward")]
	MsgScKittyCafe2AllCollectionReward = 23155,
	[OriginalName("MSG_CS_OutfitCollectionInfo")]
	MsgCsOutfitCollectionInfo = 23156,
	[OriginalName("MSG_SC_OutfitCollectionInfo")]
	MsgScOutfitCollectionInfo = 23157,
	[OriginalName("MSG_CS_OutfitCollectionLevelReward")]
	MsgCsOutfitCollectionLevelReward = 23158,
	[OriginalName("MSG_SC_OutfitCollectionLevelReward")]
	MsgScOutfitCollectionLevelReward = 23159,
	[OriginalName("MSG_CS_OutfitCollectionConfirmScore")]
	MsgCsOutfitCollectionConfirmScore = 23160,
	[OriginalName("MSG_SC_OutfitCollectionConfirmScore")]
	MsgScOutfitCollectionConfirmScore = 23161,
	[OriginalName("MSG_SC_OutfitCollectionScoreUpdate")]
	MsgScOutfitCollectionScoreUpdate = 23162,
	[OriginalName("MSG_CS_KittyCafe2InterfaceWithCat")]
	MsgCsKittyCafe2InterfaceWithCat = 23163,
	[OriginalName("MSG_SC_KittyCafe2InterfaceWithCat")]
	MsgScKittyCafe2InterfaceWithCat = 23164,
	[OriginalName("MSG_CS_GetCustomFormation")]
	MsgCsGetCustomFormation = 23200,
	[OriginalName("MSG_SC_GetCustomFormation")]
	MsgScGetCustomFormation = 23201,
	[OriginalName("MSG_CS_CustomFormationModifyName")]
	MsgCsCustomFormationModifyName = 23202,
	[OriginalName("MSG_SC_CustomFormationModifyName")]
	MsgScCustomFormationModifyName = 23203,
	[OriginalName("MSG_CS_CustomFormationModify")]
	MsgCsCustomFormationModify = 23204,
	[OriginalName("MSG_SC_CustomFormationModify")]
	MsgScCustomFormationModify = 23205,
	[OriginalName("MSG_CS_CustomFormationCopy")]
	MsgCsCustomFormationCopy = 23206,
	[OriginalName("MSG_SC_CustomFormationCopy")]
	MsgScCustomFormationCopy = 23207,
	[OriginalName("MSG_CS_FormationAiPresetModify")]
	MsgCsFormationAiPresetModify = 23208,
	[OriginalName("MSG_SC_FormationAiPresetModify")]
	MsgScFormationAiPresetModify = 23209,
	[OriginalName("MSG_CS_ThemeMiniGameInfo")]
	MsgCsThemeMiniGameInfo = 23250,
	[OriginalName("MSG_SC_ThemeMiniGameInfo")]
	MsgScThemeMiniGameInfo = 23251,
	[OriginalName("MSG_CS_ThemeMiniGameStart")]
	MsgCsThemeMiniGameStart = 23252,
	[OriginalName("MSG_SC_ThemeMiniGameStart")]
	MsgScThemeMiniGameStart = 23253,
	[OriginalName("MSG_CS_ThemeMiniGameFinish")]
	MsgCsThemeMiniGameFinish = 23254,
	[OriginalName("MSG_SC_ThemeMiniGameFinish")]
	MsgScThemeMiniGameFinish = 23255,
	[OriginalName("MSG_CS_ThemeMiniGameGetSkill")]
	MsgCsThemeMiniGameGetSkill = 23256,
	[OriginalName("MSG_SC_ThemeMiniGameGetSkill")]
	MsgScThemeMiniGameGetSkill = 23257,
	[OriginalName("MSG_CS_ThemeMiniGameRank")]
	MsgCsThemeMiniGameRank = 23258,
	[OriginalName("MSG_SC_ThemeMiniGameRank")]
	MsgScThemeMiniGameRank = 23259,
	[OriginalName("MSG_CS_ThemeMiniGameClaimUltimateRewards")]
	MsgCsThemeMiniGameClaimUltimateRewards = 23260,
	[OriginalName("MSG_SC_ThemeMiniGameClaimUltimateRewards")]
	MsgScThemeMiniGameClaimUltimateRewards = 23261,
	[OriginalName("MSG_CS_ThemeMiniGameRecordRedPoint")]
	MsgCsThemeMiniGameRecordRedPoint = 23262,
	[OriginalName("MSG_SC_ThemeMiniGameRecordRedPoint")]
	MsgScThemeMiniGameRecordRedPoint = 23263,
	[OriginalName("MSG_CS_TargetBossGetRank")]
	MsgCsTargetBossGetRank = 23300,
	[OriginalName("MSG_SC_TargetBossGetRank")]
	MsgScTargetBossGetRank = 23301,
	[OriginalName("MSG_CS_TargetBossGunDetail")]
	MsgCsTargetBossGunDetail = 23302,
	[OriginalName("MSG_SC_TargetBossGunDetail")]
	MsgScTargetBossGunDetail = 23303,
	[OriginalName("MSG_CS_TargetBossGetInfo")]
	MsgCsTargetBossGetInfo = 23304,
	[OriginalName("MSG_SC_TargetBossGetInfo")]
	MsgScTargetBossGetInfo = 23305,
	[OriginalName("MSG_CS_TargetBossGunDetailList")]
	MsgCsTargetBossGunDetailList = 23306,
	[OriginalName("MSG_SC_TargetBossGunDetailList")]
	MsgScTargetBossGunDetailList = 23307,
	[OriginalName("MSG_CS_DarkZoneTalentReset")]
	MsgCsDarkZoneTalentReset = 24000,
	[OriginalName("MSG_SC_DarkZoneTalentReset")]
	MsgScDarkZoneTalentReset = 24001,
	[OriginalName("MSG_CS_DarkZoneTalentUnlock")]
	MsgCsDarkZoneTalentUnlock = 24002,
	[OriginalName("MSG_SC_DarkZoneTalentUnlock")]
	MsgScDarkZoneTalentUnlock = 24003,
	[OriginalName("MSG_CS_DarkZoneGetWeeklyInfo")]
	MsgCsDarkZoneGetWeeklyInfo = 24004,
	[OriginalName("MSG_SC_DarkZoneGetWeeklyInfo")]
	MsgScDarkZoneGetWeeklyInfo = 24005,
	[OriginalName("MSG_CS_DarkZoneSetWeeklyDifficulty")]
	MsgCsDarkZoneSetWeeklyDifficulty = 24006,
	[OriginalName("MSG_SC_DarkZoneSetWeeklyDifficulty")]
	MsgScDarkZoneSetWeeklyDifficulty = 24007,
	[OriginalName("MSG_CS_DarkZoneSetContract")]
	MsgCsDarkZoneSetContract = 24008,
	[OriginalName("MSG_SC_DarkZoneSetContract")]
	MsgScDarkZoneSetContract = 24009,
	[OriginalName("MSG_CS_DarkZoneGetContract")]
	MsgCsDarkZoneGetContract = 24010,
	[OriginalName("MSG_SC_DarkZoneGetContract")]
	MsgScDarkZoneGetContract = 24011,
	[OriginalName("MSG_CS_DarkZoneEndContract")]
	MsgCsDarkZoneEndContract = 24012,
	[OriginalName("MSG_SC_DarkZoneEndContract")]
	MsgScDarkZoneEndContract = 24013,
	[OriginalName("MSG_CS_DarkZoneGetEthnicInfo")]
	MsgCsDarkZoneGetEthnicInfo = 24014,
	[OriginalName("MSG_SC_DarkZoneGetEthnicInfo")]
	MsgScDarkZoneGetEthnicInfo = 24015,
	[OriginalName("MSG_CS_DarkZoneGetEthnicReward")]
	MsgCsDarkZoneGetEthnicReward = 24016,
	[OriginalName("MSG_SC_DarkZoneGetEthnicReward")]
	MsgScDarkZoneGetEthnicReward = 24017,
	[OriginalName("MSG_CS_RougeSeasonInfo")]
	MsgCsRougeSeasonInfo = 24100,
	[OriginalName("MSG_SC_RougeSeasonInfo")]
	MsgScRougeSeasonInfo = 24101,
	[OriginalName("MSG_CS_RougeGameInfo")]
	MsgCsRougeGameInfo = 24102,
	[OriginalName("MSG_SC_RougeGameInfo")]
	MsgScRougeGameInfo = 24103,
	[OriginalName("MSG_CS_RougeGameCollectionReward")]
	MsgCsRougeGameCollectionReward = 24104,
	[OriginalName("MSG_SC_RougeGameCollectionReward")]
	MsgScRougeGameCollectionReward = 24105,
	[OriginalName("MSG_CS_RougeGameOpening")]
	MsgCsRougeGameOpening = 24106,
	[OriginalName("MSG_SC_RougeGameOpening")]
	MsgScRougeGameOpening = 24107,
	[OriginalName("MSG_CS_RougeGameOption")]
	MsgCsRougeGameOption = 24108,
	[OriginalName("MSG_SC_RougeGameOption")]
	MsgScRougeGameOption = 24109,
	[OriginalName("MSG_CS_RougeGameNode")]
	MsgCsRougeGameNode = 24110,
	[OriginalName("MSG_SC_RougeGameNode")]
	MsgScRougeGameNode = 24111,
	[OriginalName("MSG_SC_RougeGameUpdate")]
	MsgScRougeGameUpdate = 24112,
	[OriginalName("MSG_SC_RougeGameEffectResult")]
	MsgScRougeGameEffectResult = 24113,
	[OriginalName("MSG_SC_RougeGameBattleGacha")]
	MsgScRougeGameBattleGacha = 24114,
	[OriginalName("MSG_CS_RougeGameMapLayer")]
	MsgCsRougeGameMapLayer = 24115,
	[OriginalName("MSG_SC_RougeGameMapLayer")]
	MsgScRougeGameMapLayer = 24116,
	[OriginalName("MSG_CS_RougeGameNextLayer")]
	MsgCsRougeGameNextLayer = 24117,
	[OriginalName("MSG_SC_RougeGameNextLayer")]
	MsgScRougeGameNextLayer = 24118,
	[OriginalName("MSG_SC_RougeGameFailed")]
	MsgScRougeGameFailed = 24119,
	[OriginalName("MSG_SC_SimCombatMythicHardWeeklyRefresh")]
	MsgScSimCombatMythicHardWeeklyRefresh = 25001,
	[OriginalName("MSG_CS_SimCombatMythicHardInfo")]
	MsgCsSimCombatMythicHardInfo = 25002,
	[OriginalName("MSG_SC_SimCombatMythicHardInfo")]
	MsgScSimCombatMythicHardInfo = 25003,
	[OriginalName("MSG_SC_SimCombatMythicHardUpdate")]
	MsgScSimCombatMythicHardUpdate = 25004,
	[OriginalName("MSG_CS_SimCombatMythicHardHistory")]
	MsgCsSimCombatMythicHardHistory = 25005,
	[OriginalName("MSG_SC_SimCombatMythicHardHistory")]
	MsgScSimCombatMythicHardHistory = 25006,
	[OriginalName("MSG_CS_GetDarkovInfo")]
	MsgCsGetDarkovInfo = 26000,
	[OriginalName("MSG_SC_GetDarkovInfo")]
	MsgScGetDarkovInfo = 26001,
	[OriginalName("MSG_CS_DarkovMarch")]
	MsgCsDarkovMarch = 26002,
	[OriginalName("MSG_SC_DarkovMarch")]
	MsgScDarkovMarch = 26003,
	[OriginalName("MSG_CS_DarkovExit")]
	MsgCsDarkovExit = 26004,
	[OriginalName("MSG_SC_DarkovExit")]
	MsgScDarkovExit = 26005,
	[OriginalName("MSG_CS_DarkovStart")]
	MsgCsDarkovStart = 26006,
	[OriginalName("MSG_SC_DarkovStart")]
	MsgScDarkovStart = 26007,
	[OriginalName("MSG_CS_DarkovLoaded")]
	MsgCsDarkovLoaded = 26008,
	[OriginalName("MSG_SC_DarkovLoaded")]
	MsgScDarkovLoaded = 26009,
	[OriginalName("MSG_CS_DarkovHeartBeat")]
	MsgCsDarkovHeartBeat = 26010,
	[OriginalName("MSG_SC_DarkovHeartBeat")]
	MsgScDarkovHeartBeat = 26011,
	[OriginalName("MSG_CS_DarkovOp")]
	MsgCsDarkovOp = 26012,
	[OriginalName("MSG_SC_DarkovOp")]
	MsgScDarkovOp = 26013,
	[OriginalName("MSG_SC_DarkovFinished")]
	MsgScDarkovFinished = 26014,
	[OriginalName("MSG_SC_DarkovRoomUpdate")]
	MsgScDarkovRoomUpdate = 26015,
	[OriginalName("MSG_CS_GetDarkovStoreInfo")]
	MsgCsGetDarkovStoreInfo = 26016,
	[OriginalName("MSG_SC_GetDarkovStoreInfo")]
	MsgScGetDarkovStoreInfo = 26017,
	[OriginalName("MSG_CS_DarkovStoreSell")]
	MsgCsDarkovStoreSell = 26018,
	[OriginalName("MSG_SC_DarkovStoreSell")]
	MsgScDarkovStoreSell = 26019,
	[OriginalName("MSG_CS_DarkovUnlockRepositorySlot")]
	MsgCsDarkovUnlockRepositorySlot = 26020,
	[OriginalName("MSG_SC_DarkovUnlockRepositorySlot")]
	MsgScDarkovUnlockRepositorySlot = 26021,
	[OriginalName("MSG_CS_DarkovCraftItem")]
	MsgCsDarkovCraftItem = 26022,
	[OriginalName("MSG_SC_DarkovCraftItem")]
	MsgScDarkovCraftItem = 26023,
	[OriginalName("MSG_CS_DarkovGunWeaponUpgrade")]
	MsgCsDarkovGunWeaponUpgrade = 26024,
	[OriginalName("MSG_SC_DarkovGunWeaponUpgrade")]
	MsgScDarkovGunWeaponUpgrade = 26025,
	[OriginalName("MSG_CS_DarkovRepairItem")]
	MsgCsDarkovRepairItem = 26026,
	[OriginalName("MSG_SC_DarkovRepairItem")]
	MsgScDarkovRepairItem = 26027,
	[OriginalName("MSG_CS_DarkovLevelReward")]
	MsgCsDarkovLevelReward = 26028,
	[OriginalName("MSG_SC_DarkovLevelReward")]
	MsgScDarkovLevelReward = 26029,
	[OriginalName("MSG_SC_DarkovLevelExpUp")]
	MsgScDarkovLevelExpUp = 26030,
	[OriginalName("MSG_CS_DarkovGeneralTalentEnable")]
	MsgCsDarkovGeneralTalentEnable = 26031,
	[OriginalName("MSG_SC_DarkovGeneralTalentEnable")]
	MsgScDarkovGeneralTalentEnable = 26032,
	[OriginalName("MSG_CS_DarkovGeneralTalentReset")]
	MsgCsDarkovGeneralTalentReset = 26033,
	[OriginalName("MSG_SC_DarkovGeneralTalentReset")]
	MsgScDarkovGeneralTalentReset = 26034,
	[OriginalName("MSG_CS_DarkovSeasonTalentEnable")]
	MsgCsDarkovSeasonTalentEnable = 26035,
	[OriginalName("MSG_SC_DarkovSeasonTalentEnable")]
	MsgScDarkovSeasonTalentEnable = 26036,
	[OriginalName("MSG_CS_DarkovSeasonTalentReset")]
	MsgCsDarkovSeasonTalentReset = 26037,
	[OriginalName("MSG_SC_DarkovSeasonTalentReset")]
	MsgScDarkovSeasonTalentReset = 26038,
	[OriginalName("MSG_CS_DarkovGetTalentInfo")]
	MsgCsDarkovGetTalentInfo = 26039,
	[OriginalName("MSG_SC_DarkovGetTalentInfo")]
	MsgScDarkovGetTalentInfo = 26040,
	[OriginalName("MSG_CS_DarkovGmOperation")]
	MsgCsDarkovGmOperation = 26041,
	[OriginalName("MSG_CS_DarkovStoreBuy")]
	MsgCsDarkovStoreBuy = 26042,
	[OriginalName("MSG_SC_DarkovStoreBuy")]
	MsgScDarkovStoreBuy = 26043,
	[OriginalName("MSG_CS_DarkovBagSetLock")]
	MsgCsDarkovBagSetLock = 26044,
	[OriginalName("MSG_SC_DarkovBagSetLock")]
	MsgScDarkovBagSetLock = 26045,
	[OriginalName("MSG_CS_DarkovAutoFillStorage")]
	MsgCsDarkovAutoFillStorage = 26046,
	[OriginalName("MSG_SC_DarkovAutoFillStorage")]
	MsgScDarkovAutoFillStorage = 26047,
	[OriginalName("MSG_CS_SetDarkovFormation")]
	MsgCsSetDarkovFormation = 26048,
	[OriginalName("MSG_SC_SetDarkovFormation")]
	MsgScSetDarkovFormation = 26049,
	[OriginalName("MSG_CS_DarkovGunSetWeapon")]
	MsgCsDarkovGunSetWeapon = 26050,
	[OriginalName("MSG_SC_DarkovGunSetWeapon")]
	MsgScDarkovGunSetWeapon = 26051,
	[OriginalName("MSG_CS_DarkovGunSetCostume")]
	MsgCsDarkovGunSetCostume = 26052,
	[OriginalName("MSG_SC_DarkovGunSetCostume")]
	MsgScDarkovGunSetCostume = 26053,
	[OriginalName("MSG_CS_DarkovGetExploration")]
	MsgCsDarkovGetExploration = 26054,
	[OriginalName("MSG_SC_DarkovGetExploration")]
	MsgScDarkovGetExploration = 26055,
	[OriginalName("MSG_CS_DarkovExplorationReward")]
	MsgCsDarkovExplorationReward = 26056,
	[OriginalName("MSG_SC_DarkovExplorationReward")]
	MsgScDarkovExplorationReward = 26057,
	[OriginalName("MSG_CS_DarkovGetGallery")]
	MsgCsDarkovGetGallery = 26058,
	[OriginalName("MSG_SC_DarkovGetGallery")]
	MsgScDarkovGetGallery = 26059,
	[OriginalName("MSG_CS_DarkovGetReconnectInfo")]
	MsgCsDarkovGetReconnectInfo = 26060,
	[OriginalName("MSG_SC_DarkovGetReconnectInfo")]
	MsgScDarkovGetReconnectInfo = 26061,
	[OriginalName("MSG_CS_DarkovDismantleItem")]
	MsgCsDarkovDismantleItem = 26062,
	[OriginalName("MSG_SC_DarkovDismantleItem")]
	MsgScDarkovDismantleItem = 26063,
	[OriginalName("MSG_CS_DarkovGetTechInfo")]
	MsgCsDarkovGetTechInfo = 26064,
	[OriginalName("MSG_SC_DarkovGetTechInfo")]
	MsgScDarkovGetTechInfo = 26065,
	[OriginalName("MSG_CS_DarkovTechUpgrade")]
	MsgCsDarkovTechUpgrade = 26066,
	[OriginalName("MSG_SC_DarkovTechUpgrade")]
	MsgScDarkovTechUpgrade = 26067,
	[OriginalName("MSG_CS_DarkovCraftItemPick")]
	MsgCsDarkovCraftItemPick = 26068,
	[OriginalName("MSG_SC_DarkovCraftItemPick")]
	MsgScDarkovCraftItemPick = 26069,
	[OriginalName("MSG_CS_DarkovCraftItemCancel")]
	MsgCsDarkovCraftItemCancel = 26070,
	[OriginalName("MSG_SC_DarkovCraftItemCancel")]
	MsgScDarkovCraftItemCancel = 26071,
	[OriginalName("MSG_CS_DarkovCraftItemSpeed")]
	MsgCsDarkovCraftItemSpeed = 26072,
	[OriginalName("MSG_SC_DarkovCraftItemSpeed")]
	MsgScDarkovCraftItemSpeed = 26073,
	[OriginalName("MSG_CS_DarkovGetWeekQuest")]
	MsgCsDarkovGetWeekQuest = 26074,
	[OriginalName("MSG_SC_DarkovGetWeekQuest")]
	MsgScDarkovGetWeekQuest = 26075,
	[OriginalName("MSG_CS_DarkovRefreshWeekQuest")]
	MsgCsDarkovRefreshWeekQuest = 26076,
	[OriginalName("MSG_SC_DarkovRefreshWeekQuest")]
	MsgScDarkovRefreshWeekQuest = 26077,
	[OriginalName("MSG_CS_DarkovReceiveWeekQuestPointReward")]
	MsgCsDarkovReceiveWeekQuestPointReward = 26078,
	[OriginalName("MSG_SC_DarkovReceiveWeekQuestPointReward")]
	MsgScDarkovReceiveWeekQuestPointReward = 26079,
	[OriginalName("MSG_CS_DarkovFinishQuests")]
	MsgCsDarkovFinishQuests = 26080,
	[OriginalName("MSG_SC_DarkovFinishQuests")]
	MsgScDarkovFinishQuests = 26081,
	[OriginalName("MSG_CS_DarkovGetLastSeasonItems")]
	MsgCsDarkovGetLastSeasonItems = 26082,
	[OriginalName("MSG_SC_DarkovGetLastSeasonItems")]
	MsgScDarkovGetLastSeasonItems = 26083,
	[OriginalName("MSG_CS_DarkovGetSetting")]
	MsgCsDarkovGetSetting = 26084,
	[OriginalName("MSG_SC_DarkovGetSetting")]
	MsgScDarkovGetSetting = 26085,
	[OriginalName("MSG_CS_DarkovSetSetting")]
	MsgCsDarkovSetSetting = 26086,
	[OriginalName("MSG_SC_DarkovSetSetting")]
	MsgScDarkovSetSetting = 26087,
	[OriginalName("MSG_CS_DarkovTrainReward")]
	MsgCsDarkovTrainReward = 26088,
	[OriginalName("MSG_SC_DarkovTrainReward")]
	MsgScDarkovTrainReward = 26089,
	[OriginalName("MSG_SC_DarkovSeasonClose")]
	MsgScDarkovSeasonClose = 26090,
	[OriginalName("MSG_CS_DarkovWorldLevelUp")]
	MsgCsDarkovWorldLevelUp = 26091,
	[OriginalName("MSG_SC_DarkovWorldLevelUp")]
	MsgScDarkovWorldLevelUp = 26092,
	[OriginalName("MSG_CS_DarkovGunWeaponLevelUp")]
	MsgCsDarkovGunWeaponLevelUp = 26093,
	[OriginalName("MSG_SC_DarkovGunWeaponLevelUp")]
	MsgScDarkovGunWeaponLevelUp = 26094,
	[OriginalName("MSG_CS_DarkovGunWeaponSelectSkill")]
	MsgCsDarkovGunWeaponSelectSkill = 26095,
	[OriginalName("MSG_SC_DarkovGunWeaponSelectSkill")]
	MsgScDarkovGunWeaponSelectSkill = 26096,
	[OriginalName("MSG_CS_DarkovShareReward")]
	MsgCsDarkovShareReward = 26097,
	[OriginalName("MSG_SC_DarkovShareReward")]
	MsgScDarkovShareReward = 26098,
	[OriginalName("MSG_CS_DarkovSkipSeasonQuest")]
	MsgCsDarkovSkipSeasonQuest = 26099,
	[OriginalName("MSG_SC_DarkovSkipSeasonQuest")]
	MsgScDarkovSkipSeasonQuest = 26100,
	[OriginalName("MSG_CS_DarkovCheckBlockWord")]
	MsgCsDarkovCheckBlockWord = 26101,
	[OriginalName("MSG_SC_DarkovCheckBlockWord")]
	MsgScDarkovCheckBlockWord = 26102,
	[OriginalName("MSG_CS_DarkovGunSetWeaponSkin")]
	MsgCsDarkovGunSetWeaponSkin = 26103,
	[OriginalName("MSG_SC_DarkovGunSetWeaponSkin")]
	MsgScDarkovGunSetWeaponSkin = 26104,
	[OriginalName("MSG_CS_DarkovGunSetKillEffect")]
	MsgCsDarkovGunSetKillEffect = 26105,
	[OriginalName("MSG_SC_DarkovGunSetKillEffect")]
	MsgScDarkovGunSetKillEffect = 26106,
	[OriginalName("MSG_CS_DarkovReadAvg")]
	MsgCsDarkovReadAvg = 26107,
	[OriginalName("MSG_SC_DarkovReadAvg")]
	MsgScDarkovReadAvg = 26108,
	[OriginalName("MSG_CS_DarkovFinishStage")]
	MsgCsDarkovFinishStage = 26114,
	[OriginalName("MSG_SC_DarkovFinishStage")]
	MsgScDarkovFinishStage = 26115,
	[OriginalName("MSG_CS_LobbyGetScheme")]
	MsgCsLobbyGetScheme = 29000,
	[OriginalName("MSG_SC_LobbyGetScheme")]
	MsgScLobbyGetScheme = 29001,
	[OriginalName("MSG_CS_LobbySetScheme")]
	MsgCsLobbySetScheme = 29002,
	[OriginalName("MSG_SC_LobbySetScheme")]
	MsgScLobbySetScheme = 29003,
	[OriginalName("MSG_CS_LobbyGetEventInfo")]
	MsgCsLobbyGetEventInfo = 29004,
	[OriginalName("MSG_SC_LobbyGetEventInfo")]
	MsgScLobbyGetEventInfo = 29005,
	[OriginalName("MSG_CS_LobbyTriggerEvent")]
	MsgCsLobbyTriggerEvent = 29006,
	[OriginalName("MSG_SC_LobbyTriggerEvent")]
	MsgScLobbyTriggerEvent = 29007,
	[OriginalName("MSG_CS_LobbyFinishEvent")]
	MsgCsLobbyFinishEvent = 29008,
	[OriginalName("MSG_SC_LobbyFinishEvent")]
	MsgScLobbyFinishEvent = 29009,
	[OriginalName("MSG_SC_LobbyRandomEventRefresh")]
	MsgScLobbyRandomEventRefresh = 29010,
	[OriginalName("MSG_CS_LobbyReadNewEvents")]
	MsgCsLobbyReadNewEvents = 29270,
	[OriginalName("MSG_SC_LobbyReadNewEvents")]
	MsgScLobbyReadNewEvents = 29271,
	[OriginalName("MSG_CS_LobbyUseScheme")]
	MsgCsLobbyUseScheme = 29011,
	[OriginalName("MSG_SC_LobbyUseScheme")]
	MsgScLobbyUseScheme = 29012,
	[OriginalName("MSG_CS_LobbyCancelEvent")]
	MsgCsLobbyCancelEvent = 29013,
	[OriginalName("MSG_SC_LobbyCancelEvent")]
	MsgScLobbyCancelEvent = 29014,
	[OriginalName("MSG_CS_LobbyGetBuildInfo")]
	MsgCsLobbyGetBuildInfo = 29015,
	[OriginalName("MSG_SC_LobbyGetBuildInfo")]
	MsgScLobbyGetBuildInfo = 29016,
	[OriginalName("MSG_SC_LobbyUpGrade")]
	MsgScLobbyUpGrade = 29017,
	[OriginalName("MSG_CS_LobbyClaimLevelReward")]
	MsgCsLobbyClaimLevelReward = 29018,
	[OriginalName("MSG_SC_LobbyClaimLevelReward")]
	MsgScLobbyClaimLevelReward = 29019,
	[OriginalName("MSG_CS_LobbyUnlockRoom")]
	MsgCsLobbyUnlockRoom = 29020,
	[OriginalName("MSG_SC_LobbyUnlockRoom")]
	MsgScLobbyUnlockRoom = 29021,
	[OriginalName("MSG_CS_LobbyUnlockPart")]
	MsgCsLobbyUnlockPart = 29022,
	[OriginalName("MSG_SC_LobbyUnlockPart")]
	MsgScLobbyUnlockPart = 29023,
	[OriginalName("MSG_CS_LobbyGetQuestInfo")]
	MsgCsLobbyGetQuestInfo = 29024,
	[OriginalName("MSG_SC_LobbyGetQuestInfo")]
	MsgScLobbyGetQuestInfo = 29025,
	[OriginalName("MSG_SC_LobbyQuestDailyUpdate")]
	MsgScLobbyQuestDailyUpdate = 29026,
	[OriginalName("MSG_CS_LobbyGetWeeklyQuestReward")]
	MsgCsLobbyGetWeeklyQuestReward = 29027,
	[OriginalName("MSG_SC_LobbyGetWeeklyQuestReward")]
	MsgScLobbyGetWeeklyQuestReward = 29028,
	[OriginalName("MSG_SC_LobbyQuestWeeklyUpdate")]
	MsgScLobbyQuestWeeklyUpdate = 29029,
	[OriginalName("MSG_CS_LobbyInteract")]
	MsgCsLobbyInteract = 29030,
	[OriginalName("MSG_SC_LobbyInteract")]
	MsgScLobbyInteract = 29031,
	[OriginalName("MSG_SC_LobbyQuestHeatUpdate")]
	MsgScLobbyQuestHeatUpdate = 29032,
	[OriginalName("MSG_CS_LobbySchemeModifyName")]
	MsgCsLobbySchemeModifyName = 29033,
	[OriginalName("MSG_SC_LobbySchemeModifyName")]
	MsgScLobbySchemeModifyName = 29034,
	[OriginalName("MSG_CS_LobbyOverwriteScheme")]
	MsgCsLobbyOverwriteScheme = 29035,
	[OriginalName("MSG_SC_LobbyOverwriteScheme")]
	MsgScLobbyOverwriteScheme = 29036,
	[OriginalName("MSG_CS_LobbySwitchScheme")]
	MsgCsLobbySwitchScheme = 29037,
	[OriginalName("MSG_SC_LobbySwitchScheme")]
	MsgScLobbySwitchScheme = 29038,
	[OriginalName("MSG_CS_LobbyMiniGameInfo")]
	MsgCsLobbyMiniGameInfo = 29040,
	[OriginalName("MSG_SC_LobbyMiniGameInfo")]
	MsgScLobbyMiniGameInfo = 29041,
	[OriginalName("MSG_CS_LobbyMiniGameStart")]
	MsgCsLobbyMiniGameStart = 29042,
	[OriginalName("MSG_SC_LobbyMiniGameStart")]
	MsgScLobbyMiniGameStart = 29043,
	[OriginalName("MSG_CS_LobbyMiniGameFinish")]
	MsgCsLobbyMiniGameFinish = 29044,
	[OriginalName("MSG_SC_LobbyMiniGameFinish")]
	MsgScLobbyMiniGameFinish = 29045,
	[OriginalName("MSG_CS_LobbyMiniGameGetSkill")]
	MsgCsLobbyMiniGameGetSkill = 29046,
	[OriginalName("MSG_SC_LobbyMiniGameGetSkill")]
	MsgScLobbyMiniGameGetSkill = 29047,
	[OriginalName("MSG_CS_LobbyMiniGameRank")]
	MsgCsLobbyMiniGameRank = 29048,
	[OriginalName("MSG_SC_LobbyMiniGameRank")]
	MsgScLobbyMiniGameRank = 29049,
	[OriginalName("MSG_CS_LobbyMiniGamePay")]
	MsgCsLobbyMiniGamePay = 29050,
	[OriginalName("MSG_SC_LobbyMiniGamePay")]
	MsgScLobbyMiniGamePay = 29051,
	[OriginalName("MSG_CS_LobbyClaimAllLove")]
	MsgCsLobbyClaimAllLove = 29052,
	[OriginalName("MSG_SC_LobbyClaimAllLove")]
	MsgScLobbyClaimAllLove = 29053,
	[OriginalName("MSG_CS_GetLobbyCustomwallInfo")]
	MsgCsGetLobbyCustomwallInfo = 29054,
	[OriginalName("MSG_SC_GetLobbyCustomwallInfo")]
	MsgScGetLobbyCustomwallInfo = 29055,
	[OriginalName("MSG_CS_LobbySetCustomwall")]
	MsgCsLobbySetCustomwall = 29056,
	[OriginalName("MSG_SC_LobbySetCustomwall")]
	MsgScLobbySetCustomwall = 29057,
	[OriginalName("MSG_CS_LobbySaveEvent")]
	MsgCsLobbySaveEvent = 29100,
	[OriginalName("MSG_SC_LobbySaveEvent")]
	MsgScLobbySaveEvent = 29101,
	[OriginalName("MSG_CS_LobbyBuffInfo")]
	MsgCsLobbyBuffInfo = 29102,
	[OriginalName("MSG_SC_LobbyBuffInfo")]
	MsgScLobbyBuffInfo = 29103,
	[OriginalName("MSG_CS_LobbyCookBuffUpgrade")]
	MsgCsLobbyCookBuffUpgrade = 29104,
	[OriginalName("MSG_SC_LobbyCookBuffUpgrade")]
	MsgScLobbyCookBuffUpgrade = 29105,
	[OriginalName("MSG_CS_LobbyStartCook")]
	MsgCsLobbyStartCook = 29106,
	[OriginalName("MSG_SC_LobbyStartCook")]
	MsgScLobbyStartCook = 29107,
	[OriginalName("MSG_SC_LobbyCookBuffRefresh")]
	MsgScLobbyCookBuffRefresh = 29108,
	[OriginalName("MSG_CS_LobbyAsmrInfo")]
	MsgCsLobbyAsmrInfo = 29109,
	[OriginalName("MSG_SC_LobbyAsmrInfo")]
	MsgScLobbyAsmrInfo = 29110,
	[OriginalName("MSG_CS_LobbyAsmrUnlockScene")]
	MsgCsLobbyAsmrUnlockScene = 29111,
	[OriginalName("MSG_SC_LobbyAsmrUnlockScene")]
	MsgScLobbyAsmrUnlockScene = 29112,
	[OriginalName("MSG_CS_LobbyAsmrUnlockGun")]
	MsgCsLobbyAsmrUnlockGun = 29113,
	[OriginalName("MSG_SC_LobbyAsmrUnlockGun")]
	MsgScLobbyAsmrUnlockGun = 29114,
	[OriginalName("MSG_CS_LobbyCharacterInfo")]
	MsgCsLobbyCharacterInfo = 29115,
	[OriginalName("MSG_SC_LobbyCharacterInfo")]
	MsgScLobbyCharacterInfo = 29116,
	[OriginalName("MSG_CS_LobbyCharacterUnlockStory")]
	MsgCsLobbyCharacterUnlockStory = 29117,
	[OriginalName("MSG_SC_LobbyCharacterUnlockStory")]
	MsgScLobbyCharacterUnlockStory = 29118,
	[OriginalName("MSG_CS_LobbyCharacterFavouriteGun")]
	MsgCsLobbyCharacterFavouriteGun = 29119,
	[OriginalName("MSG_SC_LobbyCharacterFavouriteGun")]
	MsgScLobbyCharacterFavouriteGun = 29120,
	[OriginalName("MSG_CS_LobbyCharacterClaimReward")]
	MsgCsLobbyCharacterClaimReward = 29121,
	[OriginalName("MSG_SC_LobbyCharacterClaimReward")]
	MsgScLobbyCharacterClaimReward = 29122,
	[OriginalName("MSG_CS_LobbyGetAllWeeklyQuestReward")]
	MsgCsLobbyGetAllWeeklyQuestReward = 29123,
	[OriginalName("MSG_SC_LobbyGetAllWeeklyQuestReward")]
	MsgScLobbyGetAllWeeklyQuestReward = 29124,
	[OriginalName("MSG_CS_LobbyGetCafeInfo")]
	MsgCsLobbyGetCafeInfo = 29125,
	[OriginalName("MSG_SC_LobbyGetCafeInfo")]
	MsgScLobbyGetCafeInfo = 29126,
	[OriginalName("MSG_CS_LobbyCafeUpgrade")]
	MsgCsLobbyCafeUpgrade = 29127,
	[OriginalName("MSG_SC_LobbyCafeUpgrade")]
	MsgScLobbyCafeUpgrade = 29128,
	[OriginalName("MSG_CS_LobbyCafeCoffeeUpgrade")]
	MsgCsLobbyCafeCoffeeUpgrade = 29129,
	[OriginalName("MSG_SC_LobbyCafeCoffeeUpgrade")]
	MsgScLobbyCafeCoffeeUpgrade = 29130,
	[OriginalName("MSG_CS_LobbyCafeMakeCoffee")]
	MsgCsLobbyCafeMakeCoffee = 29131,
	[OriginalName("MSG_SC_LobbyCafeMakeCoffee")]
	MsgScLobbyCafeMakeCoffee = 29132,
	[OriginalName("MSG_SC_LobbyCoffeeBuffRefresh")]
	MsgScLobbyCoffeeBuffRefresh = 29133,
	[OriginalName("MSG_CS_LobbyCoffeetalkChoice")]
	MsgCsLobbyCoffeetalkChoice = 29134,
	[OriginalName("MSG_SC_LobbyCoffeetalkChoice")]
	MsgScLobbyCoffeetalkChoice = 29135,
	[OriginalName("MSG_CS_LobbyCafeUnlockSpCoffee")]
	MsgCsLobbyCafeUnlockSpCoffee = 29136,
	[OriginalName("MSG_SC_LobbyCafeUnlockSpCoffee")]
	MsgScLobbyCafeUnlockSpCoffee = 29137,
	[OriginalName("MSG_CS_LobbyGunCostumeParts")]
	MsgCsLobbyGunCostumeParts = 29138,
	[OriginalName("MSG_SC_LobbyGunCostumeParts")]
	MsgScLobbyGunCostumeParts = 29139,
	[OriginalName("MSG_CS_GetLobbyBgm")]
	MsgCsGetLobbyBgm = 29140,
	[OriginalName("MSG_SC_GetLobbyBgm")]
	MsgScGetLobbyBgm = 29141,
	[OriginalName("MSG_CS_SetLobbyBgm")]
	MsgCsSetLobbyBgm = 29142,
	[OriginalName("MSG_SC_SetLobbyBgm")]
	MsgScSetLobbyBgm = 29143,
	[OriginalName("MSG_CS_GetLobbyPhotoCut")]
	MsgCsGetLobbyPhotoCut = 29144,
	[OriginalName("MSG_SC_GetLobbyPhotoCut")]
	MsgScGetLobbyPhotoCut = 29145,
	[OriginalName("MSG_CS_SetLobbyPhotoCut")]
	MsgCsSetLobbyPhotoCut = 29146,
	[OriginalName("MSG_SC_SetLobbyPhotoCut")]
	MsgScSetLobbyPhotoCut = 29147,
	[OriginalName("MSG_CS_LobbyChoosePhoto")]
	MsgCsLobbyChoosePhoto = 29148,
	[OriginalName("MSG_SC_LobbyChoosePhoto")]
	MsgScLobbyChoosePhoto = 29149,
	[OriginalName("MSG_CS_LobbyTutorialInfo")]
	MsgCsLobbyTutorialInfo = 29150,
	[OriginalName("MSG_SC_LobbyTutorialInfo")]
	MsgScLobbyTutorialInfo = 29151,
	[OriginalName("MSG_CS_LobbyTutorialFinish")]
	MsgCsLobbyTutorialFinish = 29152,
	[OriginalName("MSG_SC_LobbyTutorialFinish")]
	MsgScLobbyTutorialFinish = 29153,
	[OriginalName("MSG_CS_LobbyTutorialSend")]
	MsgCsLobbyTutorialSend = 29154,
	[OriginalName("MSG_SC_LobbyTutorialSend")]
	MsgScLobbyTutorialSend = 29155,
	[OriginalName("MSG_CS_LobbyCafeFavourite")]
	MsgCsLobbyCafeFavourite = 29156,
	[OriginalName("MSG_SC_LobbyCafeFavourite")]
	MsgScLobbyCafeFavourite = 29157,
	[OriginalName("MSG_CS_LobbyGetSchemeV2")]
	MsgCsLobbyGetSchemeV2 = 29158,
	[OriginalName("MSG_SC_LobbyGetSchemeV2")]
	MsgScLobbyGetSchemeV2 = 29159,
	[OriginalName("MSG_CS_LobbySetSchemeV2")]
	MsgCsLobbySetSchemeV2 = 29160,
	[OriginalName("MSG_SC_LobbySetSchemeV2")]
	MsgScLobbySetSchemeV2 = 29161,
	[OriginalName("MSG_CS_LobbyGetGunSetting")]
	MsgCsLobbyGetGunSetting = 29162,
	[OriginalName("MSG_SC_LobbyGetGunSetting")]
	MsgScLobbyGetGunSetting = 29163,
	[OriginalName("MSG_CS_LobbySetGun")]
	MsgCsLobbySetGun = 29164,
	[OriginalName("MSG_SC_LobbySetGun")]
	MsgScLobbySetGun = 29165,
	[OriginalName("MSG_CS_LobbySetGunFavourite")]
	MsgCsLobbySetGunFavourite = 29166,
	[OriginalName("MSG_SC_LobbySetGunFavourite")]
	MsgScLobbySetGunFavourite = 29167,
	[OriginalName("MSG_SC_LobbyEventUnlockOneCondition")]
	MsgScLobbyEventUnlockOneCondition = 29168,
	[OriginalName("MSG_CS_GetLobbbyAvgDuoInfo")]
	MsgCsGetLobbbyAvgDuoInfo = 29169,
	[OriginalName("MSG_SC_GetLobbbyAvgDuoInfo")]
	MsgScGetLobbbyAvgDuoInfo = 29170,
	[OriginalName("MSG_CS_LobbyWatchAvgDuo")]
	MsgCsLobbyWatchAvgDuo = 29171,
	[OriginalName("MSG_SC_LobbyWatchAvgDuo")]
	MsgScLobbyWatchAvgDuo = 29172,
	[OriginalName("MSG_CS_LobbyAsmrEnd")]
	MsgCsLobbyAsmrEnd = 29173,
	[OriginalName("MSG_SC_LobbyAsmrEnd")]
	MsgScLobbyAsmrEnd = 29174,
	[OriginalName("MSG_CS_LobbyAsmrBegin")]
	MsgCsLobbyAsmrBegin = 29175,
	[OriginalName("MSG_SC_LobbyAsmrBegin")]
	MsgScLobbyAsmrBegin = 29176,
	[OriginalName("MSG_CS_LobbyClaimSingleLove")]
	MsgCsLobbyClaimSingleLove = 29177,
	[OriginalName("MSG_SC_LobbyClaimSingleLove")]
	MsgScLobbyClaimSingleLove = 29178,
	[OriginalName("MSG_CS_LobbyCharacterWatchStory")]
	MsgCsLobbyCharacterWatchStory = 29179,
	[OriginalName("MSG_SC_LobbyCharacterWatchStory")]
	MsgScLobbyCharacterWatchStory = 29180,
	[OriginalName("MSG_CS_GetLobbyMeilingConfig")]
	MsgCsGetLobbyMeilingConfig = 29181,
	[OriginalName("MSG_SC_GetLobbyMeilingConfig")]
	MsgScGetLobbyMeilingConfig = 29182,
	[OriginalName("MSG_CS_SetLobbyMeilingConfig")]
	MsgCsSetLobbyMeilingConfig = 29183,
	[OriginalName("MSG_SC_SetLobbyMeilingConfig")]
	MsgScSetLobbyMeilingConfig = 29184,
	[OriginalName("MSG_CS_LobbyAvatarInfo")]
	MsgCsLobbyAvatarInfo = 29185,
	[OriginalName("MSG_SC_LobbyAvatarInfo")]
	MsgScLobbyAvatarInfo = 29186,
	[OriginalName("MSG_CS_LobbyAvatarSwitch")]
	MsgCsLobbyAvatarSwitch = 29187,
	[OriginalName("MSG_SC_LobbyAvatarSwitch")]
	MsgScLobbyAvatarSwitch = 29188,
	[OriginalName("MSG_CS_LobbyAvatarClotheChange")]
	MsgCsLobbyAvatarClotheChange = 29260,
	[OriginalName("MSG_SC_LobbyAvatarClotheChange")]
	MsgScLobbyAvatarClotheChange = 29261,
	[OriginalName("MSG_CS_LobbyMessageBoardInfo")]
	MsgCsLobbyMessageBoardInfo = 29189,
	[OriginalName("MSG_SC_LobbyMessageBoardInfo")]
	MsgScLobbyMessageBoardInfo = 29190,
	[OriginalName("MSG_CS_LobbyMessageBoardCreate")]
	MsgCsLobbyMessageBoardCreate = 29191,
	[OriginalName("MSG_SC_LobbyMessageBoardCreate")]
	MsgScLobbyMessageBoardCreate = 29192,
	[OriginalName("MSG_CS_LobbyMessageBoardLike")]
	MsgCsLobbyMessageBoardLike = 29193,
	[OriginalName("MSG_SC_LobbyMessageBoardLike")]
	MsgScLobbyMessageBoardLike = 29194,
	[OriginalName("MSG_SC_LobbyMessageBoardReset")]
	MsgScLobbyMessageBoardReset = 29195,
	[OriginalName("MSG_CS_LobbyWelcomeSettingInfo")]
	MsgCsLobbyWelcomeSettingInfo = 29196,
	[OriginalName("MSG_SC_LobbyWelcomeSettingInfo")]
	MsgScLobbyWelcomeSettingInfo = 29197,
	[OriginalName("MSG_CS_LobbyWelcomeSettingUpdate")]
	MsgCsLobbyWelcomeSettingUpdate = 29198,
	[OriginalName("MSG_SC_LobbyWelcomeSettingUpdate")]
	MsgScLobbyWelcomeSettingUpdate = 29199,
	[OriginalName("MSG_CS_LobbyWelcomeSettingPlayed")]
	MsgCsLobbyWelcomeSettingPlayed = 29280,
	[OriginalName("MSG_SC_LobbyWelcomeSettingPlayed")]
	MsgScLobbyWelcomeSettingPlayed = 29281,
	[OriginalName("MSG_CS_LobbyBirthdayCareInfo")]
	MsgCsLobbyBirthdayCareInfo = 29282,
	[OriginalName("MSG_SC_LobbyBirthdayCareInfo")]
	MsgScLobbyBirthdayCareInfo = 29283,
	[OriginalName("MSG_CS_LobbyBirthdayCarePlayedNtf")]
	MsgCsLobbyBirthdayCarePlayedNtf = 29284,
	[OriginalName("MSG_SC_LobbyBirthdayCarePlayedNtf")]
	MsgScLobbyBirthdayCarePlayedNtf = 29285,
	[OriginalName("MSG_CS_LobbyPartyInfo")]
	MsgCsLobbyPartyInfo = 29300,
	[OriginalName("MSG_SC_LobbyPartyInfo")]
	MsgScLobbyPartyInfo = 29301,
	[OriginalName("MSG_CS_LobbyPartyJoin")]
	MsgCsLobbyPartyJoin = 29302,
	[OriginalName("MSG_SC_LobbyPartyJoin")]
	MsgScLobbyPartyJoin = 29303,
	[OriginalName("MSG_CS_LobbyPartyNodeCommit")]
	MsgCsLobbyPartyNodeCommit = 29304,
	[OriginalName("MSG_SC_LobbyPartyNodeCommit")]
	MsgScLobbyPartyNodeCommit = 29305,
	[OriginalName("MSG_SC_LobbyPartyUpdate")]
	MsgScLobbyPartyUpdate = 29306,
	[OriginalName("MSG_CS_LobbyPartyLeave")]
	MsgCsLobbyPartyLeave = 29307,
	[OriginalName("MSG_SC_LobbyPartyLeave")]
	MsgScLobbyPartyLeave = 29308,
	[OriginalName("MSG_CS_LobbyPartyAvgSelect")]
	MsgCsLobbyPartyAvgSelect = 29309,
	[OriginalName("MSG_SC_LobbyPartyAvgSelect")]
	MsgScLobbyPartyAvgSelect = 29310,
	[OriginalName("MSG_CS_LobbyPartyGetAvgSelectionRate")]
	MsgCsLobbyPartyGetAvgSelectionRate = 29311,
	[OriginalName("MSG_SC_LobbyPartyGetAvgSelectionRate")]
	MsgScLobbyPartyGetAvgSelectionRate = 29312,
	[OriginalName("MSG_CS_LobbyApplyShareCode")]
	MsgCsLobbyApplyShareCode = 29400,
	[OriginalName("MSG_SC_LobbyApplyShareCode")]
	MsgScLobbyApplyShareCode = 29401,
	[OriginalName("MSG_CS_GetLobbyShareCodeIdx")]
	MsgCsGetLobbyShareCodeIdx = 29402,
	[OriginalName("MSG_SC_GetLobbyShareCodeIdx")]
	MsgScGetLobbyShareCodeIdx = 29403,
	[OriginalName("MSG_CS_GetLobbyShareCodeByIdx")]
	MsgCsGetLobbyShareCodeByIdx = 29404,
	[OriginalName("MSG_SC_GetLobbyShareCodeByIdx")]
	MsgScGetLobbyShareCodeByIdx = 29405,
	[OriginalName("MSG_CS_LobbySaveShareCode")]
	MsgCsLobbySaveShareCode = 29406,
	[OriginalName("MSG_SC_LobbySaveShareCode")]
	MsgScLobbySaveShareCode = 29407,
	[OriginalName("MSG_CS_LobbyShareCodeModifyName")]
	MsgCsLobbyShareCodeModifyName = 29408,
	[OriginalName("MSG_SC_LobbyShareCodeModifyName")]
	MsgScLobbyShareCodeModifyName = 29409,
	[OriginalName("MSG_CS_LobbyOldSchemeTransformShareCode")]
	MsgCsLobbyOldSchemeTransformShareCode = 29410,
	[OriginalName("MSG_SC_LobbyOldSchemeTransformShareCode")]
	MsgScLobbyOldSchemeTransformShareCode = 29411,
	[OriginalName("MSG_CS_LobbyHandmadeGiftInfo")]
	MsgCsLobbyHandmadeGiftInfo = 29412,
	[OriginalName("MSG_SC_LobbyHandmadeGiftInfo")]
	MsgScLobbyHandmadeGiftInfo = 29413,
	[OriginalName("MSG_CS_LobbyHandmadeGiftUse")]
	MsgCsLobbyHandmadeGiftUse = 29414,
	[OriginalName("MSG_SC_LobbyHandwrittenGiftAdd")]
	MsgScLobbyHandwrittenGiftAdd = 29415,
	[OriginalName("MSG_CS_LobbyHandmadeGiftWordsCheck")]
	MsgCsLobbyHandmadeGiftWordsCheck = 29416,
	[OriginalName("MSG_SC_LobbyHandmadeGiftWordsCheck")]
	MsgScLobbyHandmadeGiftWordsCheck = 29417,
	[OriginalName("MSG_CS_LobbyHandwrittenGiftGetWords")]
	MsgCsLobbyHandwrittenGiftGetWords = 29418,
	[OriginalName("MSG_SC_LobbyHandwrittenGiftGetWords")]
	MsgScLobbyHandwrittenGiftGetWords = 29419,
	[OriginalName("MSG_SC_LobbyHandmadeDelete")]
	MsgScLobbyHandmadeDelete = 29420,
	[OriginalName("MSG_CS_LobbyHandmadeGiftMayUse")]
	MsgCsLobbyHandmadeGiftMayUse = 29421,
	[OriginalName("MSG_SC_LobbyHandmadeGiftMayUse")]
	MsgScLobbyHandmadeGiftMayUse = 29422,
	[OriginalName("MSG_SC_LobbyHandGiftUsedMayAdd")]
	MsgScLobbyHandGiftUsedMayAdd = 29423,
	[OriginalName("MSG_CS_GetLobbyHandmadeGiftMay")]
	MsgCsGetLobbyHandmadeGiftMay = 29424,
	[OriginalName("MSG_SC_GetLobbyHandmadeGiftMay")]
	MsgScGetLobbyHandmadeGiftMay = 29425,
	[OriginalName("MSG_CS_LobbyPlantNew")]
	MsgCsLobbyPlantNew = 29430,
	[OriginalName("MSG_SC_LobbyPlantNew")]
	MsgScLobbyPlantNew = 29431,
	[OriginalName("MSG_CS_LobbyPlantWater")]
	MsgCsLobbyPlantWater = 29432,
	[OriginalName("MSG_SC_LobbyPlantWater")]
	MsgScLobbyPlantWater = 29433,
	[OriginalName("MSG_CS_LobbyPlantAcce")]
	MsgCsLobbyPlantAcce = 29434,
	[OriginalName("MSG_SC_LobbyPlantAcce")]
	MsgScLobbyPlantAcce = 29435,
	[OriginalName("MSG_CS_LobbyPlantPick")]
	MsgCsLobbyPlantPick = 29436,
	[OriginalName("MSG_SC_LobbyPlantPick")]
	MsgScLobbyPlantPick = 29437,
	[OriginalName("MSG_CS_LobbyPlantDig")]
	MsgCsLobbyPlantDig = 29438,
	[OriginalName("MSG_SC_LobbyPlantDig")]
	MsgScLobbyPlantDig = 29439,
	[OriginalName("MSG_CS_LobbyPlantRescue")]
	MsgCsLobbyPlantRescue = 29440,
	[OriginalName("MSG_SC_LobbyPlantRescue")]
	MsgScLobbyPlantRescue = 29441,
	[OriginalName("MSG_CS_LobbyPlantInvite")]
	MsgCsLobbyPlantInvite = 29442,
	[OriginalName("MSG_SC_LobbyPlantInvite")]
	MsgScLobbyPlantInvite = 29443,
	[OriginalName("MSG_CS_LobbyPlantInfo")]
	MsgCsLobbyPlantInfo = 29444,
	[OriginalName("MSG_SC_LobbyPlantInfo")]
	MsgScLobbyPlantInfo = 29445,
	[OriginalName("MSG_CS_LobbyPlantSetPoint")]
	MsgCsLobbyPlantSetPoint = 29446,
	[OriginalName("MSG_SC_LobbyPlantSetPoint")]
	MsgScLobbyPlantSetPoint = 29447,
	[OriginalName("MSG_CS_LobbyPlantDress")]
	MsgCsLobbyPlantDress = 29448,
	[OriginalName("MSG_SC_LobbyPlantDress")]
	MsgScLobbyPlantDress = 29449,
	[OriginalName("MSG_CS_GetLobbyHandmadeCommonGift")]
	MsgCsGetLobbyHandmadeCommonGift = 29460,
	[OriginalName("MSG_SC_GetLobbyHandmadeCommonGift")]
	MsgScGetLobbyHandmadeCommonGift = 29461,
	[OriginalName("MSG_CS_LobbyHandmadeGiftCommonUse")]
	MsgCsLobbyHandmadeGiftCommonUse = 29462,
	[OriginalName("MSG_SC_LobbyHandmadeGiftCommonUse")]
	MsgScLobbyHandmadeGiftCommonUse = 29463,
	[OriginalName("MSG_SC_LobbyHandGiftUsedCommonAdd")]
	MsgScLobbyHandGiftUsedCommonAdd = 29464,
	[OriginalName("MSG_CS_LobbyApplySchemeV3")]
	MsgCsLobbyApplySchemeV3 = 29465,
	[OriginalName("MSG_SC_LobbyApplySchemeV3")]
	MsgScLobbyApplySchemeV3 = 29466,
	[OriginalName("MSG_CS_LobbySaveSchemeV3")]
	MsgCsLobbySaveSchemeV3 = 29467,
	[OriginalName("MSG_SC_LobbySaveSchemeV3")]
	MsgScLobbySaveSchemeV3 = 29468,
	[OriginalName("MSG_CS_LobbyShareCodeV2TransformV3")]
	MsgCsLobbyShareCodeV2TransformV3 = 29469,
	[OriginalName("MSG_SC_LobbyShareCodeV2TransformV3")]
	MsgScLobbyShareCodeV2TransformV3 = 29470,
	[OriginalName("MSG_CS_GetLobbySchemeBriefV3")]
	MsgCsGetLobbySchemeBriefV3 = 29471,
	[OriginalName("MSG_SC_GetLobbySchemeBriefV3")]
	MsgScGetLobbySchemeBriefV3 = 29472,
	[OriginalName("MSG_CS_GetLobbySchemeV3")]
	MsgCsGetLobbySchemeV3 = 29473,
	[OriginalName("MSG_SC_GetLobbySchemeV3")]
	MsgScGetLobbySchemeV3 = 29474,
	[OriginalName("MSG_CS_LobbyDurabilityInfo")]
	MsgCsLobbyDurabilityInfo = 29480,
	[OriginalName("MSG_SC_LobbyDurabilityInfo")]
	MsgScLobbyDurabilityInfo = 29481,
	[OriginalName("MSG_SC_LobbyDurabilityEventFresh")]
	MsgScLobbyDurabilityEventFresh = 29482,
	[OriginalName("MSG_CS_LobbyDurabilityFinishNode")]
	MsgCsLobbyDurabilityFinishNode = 29483,
	[OriginalName("MSG_SC_LobbyDurabilityFinishNode")]
	MsgScLobbyDurabilityFinishNode = 29484,
	[OriginalName("MSG_CS_LobbyDurabilityFinishEvent")]
	MsgCsLobbyDurabilityFinishEvent = 29485,
	[OriginalName("MSG_SC_LobbyDurabilityFinishEvent")]
	MsgScLobbyDurabilityFinishEvent = 29486,
	[OriginalName("MSG_CS_LobbyDurabilityReadFreshEvent")]
	MsgCsLobbyDurabilityReadFreshEvent = 29487,
	[OriginalName("MSG_SC_LobbyDurabilityReadFreshEvent")]
	MsgScLobbyDurabilityReadFreshEvent = 29488,
	[OriginalName("MSG_CS_LobbyWeeklyFresh")]
	MsgCsLobbyWeeklyFresh = 29489,
	[OriginalName("MSG_SC_LobbyWeeklyFresh")]
	MsgScLobbyWeeklyFresh = 29490,
	[OriginalName("MSG_CS_DishBagInfo")]
	MsgCsDishBagInfo = 29500,
	[OriginalName("MSG_SC_DishBagInfo")]
	MsgScDishBagInfo = 29501,
	[OriginalName("MSG_SC_UpdateDishNum")]
	MsgScUpdateDishNum = 29502,
	[OriginalName("MSG_SC_DishBagRefresh")]
	MsgScDishBagRefresh = 29503,
	[OriginalName("MSG_CS_LobbyCookingInfo")]
	MsgCsLobbyCookingInfo = 29504,
	[OriginalName("MSG_SC_LobbyCookingInfo")]
	MsgScLobbyCookingInfo = 29505,
	[OriginalName("MSG_CS_LobbyDishIndexClaim")]
	MsgCsLobbyDishIndexClaim = 29506,
	[OriginalName("MSG_SC_LobbyDishIndexClaim")]
	MsgScLobbyDishIndexClaim = 29507,
	[OriginalName("MSG_CS_LobbyDishIndexMilestoneClaim")]
	MsgCsLobbyDishIndexMilestoneClaim = 29508,
	[OriginalName("MSG_SC_LobbyDishIndexMilestoneClaim")]
	MsgScLobbyDishIndexMilestoneClaim = 29509,
	[OriginalName("MSG_CS_LobbyDishIndexFavorite")]
	MsgCsLobbyDishIndexFavorite = 29510,
	[OriginalName("MSG_SC_LobbyDishIndexFavorite")]
	MsgScLobbyDishIndexFavorite = 29511,
	[OriginalName("MSG_CS_LobbyDishCook")]
	MsgCsLobbyDishCook = 29512,
	[OriginalName("MSG_SC_LobbyDishCook")]
	MsgScLobbyDishCook = 29513,
	[OriginalName("MSG_CS_LobbyDishGift")]
	MsgCsLobbyDishGift = 29514,
	[OriginalName("MSG_SC_GunDishPropertyExpUp")]
	MsgScGunDishPropertyExpUp = 29515,
	[OriginalName("MSG_SC_LobbyDishBuffUpdate")]
	MsgScLobbyDishBuffUpdate = 29516,
	[OriginalName("MSG_SC_LobbyCookingProficiency")]
	MsgScLobbyCookingProficiency = 29517,
	[OriginalName("MSG_CS_LobbyCustomizeRoomInfo")]
	MsgCsLobbyCustomizeRoomInfo = 29518,
	[OriginalName("MSG_SC_LobbyCustomizeRoomInfo")]
	MsgScLobbyCustomizeRoomInfo = 29519,
	[OriginalName("MSG_CS_LobbySetCustomizeRoom")]
	MsgCsLobbySetCustomizeRoom = 29520,
	[OriginalName("MSG_SC_LobbySetCustomizeRoom")]
	MsgScLobbySetCustomizeRoom = 29521,
	[OriginalName("MSG_CS_LobbyCustomizeRoomSetTheme")]
	MsgCsLobbyCustomizeRoomSetTheme = 29522,
	[OriginalName("MSG_SC_LobbyCustomizeRoomSetTheme")]
	MsgScLobbyCustomizeRoomSetTheme = 29523,
	[OriginalName("MSG_CS_LobbyBedRoomRebuildUnlock")]
	MsgCsLobbyBedRoomRebuildUnlock = 29524,
	[OriginalName("MSG_SC_LobbyBedRoomRebuildUnlock")]
	MsgScLobbyBedRoomRebuildUnlock = 29525,
	[OriginalName("MSG_CS_LobbyBedRoomRebuildTaskRedPoint")]
	MsgCsLobbyBedRoomRebuildTaskRedPoint = 29526,
	[OriginalName("MSG_SC_LobbyBedroomTaskItemUpdate")]
	MsgScLobbyBedroomTaskItemUpdate = 29527,
	[OriginalName("MSG_SC_LobbyBedRoomRebuildTaskRedPoint")]
	MsgScLobbyBedRoomRebuildTaskRedPoint = 29528,
	[OriginalName("MSG_CS_ThemeYunTuInfo")]
	MsgCsThemeYunTuInfo = 29200,
	[OriginalName("MSG_SC_ThemeYunTuInfo")]
	MsgScThemeYunTuInfo = 29201,
	[OriginalName("MSG_CS_ThemeYunTuSkillLvUp")]
	MsgCsThemeYunTuSkillLvUp = 29202,
	[OriginalName("MSG_SC_ThemeYunTuSkillLvUp")]
	MsgScThemeYunTuSkillLvUp = 29203,
	[OriginalName("MSG_CS_ThemeYunTuStageFinish")]
	MsgCsThemeYunTuStageFinish = 29204,
	[OriginalName("MSG_SC_ThemeYunTuStageFinish")]
	MsgScThemeYunTuStageFinish = 29205,
	[OriginalName("MSG_CS_ThemeYunTuStageStart")]
	MsgCsThemeYunTuStageStart = 29206,
	[OriginalName("MSG_SC_ThemeYunTuStageStart")]
	MsgScThemeYunTuStageStart = 29207,
	[OriginalName("MSG_CS_ThemeYunTuSelectSkill")]
	MsgCsThemeYunTuSelectSkill = 29208,
	[OriginalName("MSG_SC_ThemeYunTuSelectSkill")]
	MsgScThemeYunTuSelectSkill = 29209,
	[OriginalName("MSG_CS_ThemeYunTuStageRoomSettle")]
	MsgCsThemeYunTuStageRoomSettle = 29210,
	[OriginalName("MSG_SC_ThemeYunTuStageRoomSettle")]
	MsgScThemeYunTuStageRoomSettle = 29211,
	[OriginalName("MSG_CS_ThemeYunTuStageRoomRestart")]
	MsgCsThemeYunTuStageRoomRestart = 29212,
	[OriginalName("MSG_SC_ThemeYunTuStageRoomRestart")]
	MsgScThemeYunTuStageRoomRestart = 29213,
	[OriginalName("MSG_CS_ThemeYunTuStageFunctionRefresh")]
	MsgCsThemeYunTuStageFunctionRefresh = 29214,
	[OriginalName("MSG_SC_ThemeYunTuStageFunctionRefresh")]
	MsgScThemeYunTuStageFunctionRefresh = 29215,
	[OriginalName("MSG_CS_ThemeYunTuStageSelectAth")]
	MsgCsThemeYunTuStageSelectAth = 29216,
	[OriginalName("MSG_SC_ThemeYunTuStageSelectAth")]
	MsgScThemeYunTuStageSelectAth = 29217,
	[OriginalName("MSG_CS_ThemeYunTuStageLeave")]
	MsgCsThemeYunTuStageLeave = 29218,
	[OriginalName("MSG_SC_ThemeYunTuStageLeave")]
	MsgScThemeYunTuStageLeave = 29219,
	[OriginalName("MSG_CS_ThemeYunTuStageRoomBattleStart")]
	MsgCsThemeYunTuStageRoomBattleStart = 29220,
	[OriginalName("MSG_SC_ThemeYunTuStageRoomBattleStart")]
	MsgScThemeYunTuStageRoomBattleStart = 29221,
	[OriginalName("MSG_CS_ThemeYunTuRefreshStoreBuy")]
	MsgCsThemeYunTuRefreshStoreBuy = 29222,
	[OriginalName("MSG_SC_ThemeYunTuRefreshStoreBuy")]
	MsgScThemeYunTuRefreshStoreBuy = 29223,
	[OriginalName("MSG_CS_ThemeYunTuStoreBuy")]
	MsgCsThemeYunTuStoreBuy = 29224,
	[OriginalName("MSG_SC_ThemeYunTuStoreBuy")]
	MsgScThemeYunTuStoreBuy = 29225,
	[OriginalName("MSG_CS_ThemeYunTuLineUp")]
	MsgCsThemeYunTuLineUp = 29226,
	[OriginalName("MSG_SC_ThemeYunTuLineUp")]
	MsgScThemeYunTuLineUp = 29227,
	[OriginalName("MSG_CS_ThemeYunTuCardOperation")]
	MsgCsThemeYunTuCardOperation = 29228,
	[OriginalName("MSG_SC_ThemeYunTuCardOperation")]
	MsgScThemeYunTuCardOperation = 29229,
	[OriginalName("MSG_SC_RatingPopup")]
	MsgScRatingPopup = 29240,
	[OriginalName("MSG_CS_AfkAssistantStart")]
	MsgCsAfkAssistantStart = 29241,
	[OriginalName("MSG_SC_AfkAssistantStart")]
	MsgScAfkAssistantStart = 29242,
	[OriginalName("MSG_CS_AfkAssistantEnd")]
	MsgCsAfkAssistantEnd = 29243,
	[OriginalName("MSG_SC_AfkAssistantEnd")]
	MsgScAfkAssistantEnd = 29244,
	[OriginalName("MSG_CS_AfkAssistantInfo")]
	MsgCsAfkAssistantInfo = 29245,
	[OriginalName("MSG_SC_AfkAssistantInfo")]
	MsgScAfkAssistantInfo = 29246,
	[OriginalName("MSG_CS_AfkAssistantSetInfo")]
	MsgCsAfkAssistantSetInfo = 29247,
	[OriginalName("MSG_SC_AfkAssistantSetInfo")]
	MsgScAfkAssistantSetInfo = 29248,
	[OriginalName("MSG_CS_AfkAssistantSetSeq")]
	MsgCsAfkAssistantSetSeq = 29249,
	[OriginalName("MSG_SC_AfkAssistantSetSeq")]
	MsgScAfkAssistantSetSeq = 29250,
	[OriginalName("MSG_CS_EventEndlessTowerInfo")]
	MsgCsEventEndlessTowerInfo = 29290,
	[OriginalName("MSG_SC_EventEndlessTowerInfo")]
	MsgScEventEndlessTowerInfo = 29291,
	[OriginalName("MSG_CS_EventEndlessTowerHistoryInfo")]
	MsgCsEventEndlessTowerHistoryInfo = 29292,
	[OriginalName("MSG_SC_EventEndlessTowerHistoryInfo")]
	MsgScEventEndlessTowerHistoryInfo = 29293,
	[OriginalName("MSG_SC_EventEndlessTowerBattlePreResult")]
	MsgScEventEndlessTowerBattlePreResult = 29294,
	[OriginalName("MSG_CS_EventEndlessTowerBuyGunChallengeCount")]
	MsgCsEventEndlessTowerBuyGunChallengeCount = 29295,
	[OriginalName("MSG_SC_EventEndlessTowerBuyGunChallengeCount")]
	MsgScEventEndlessTowerBuyGunChallengeCount = 29296,
	[OriginalName("MSG_CS_EventEndlessTowerTaskTargetClaim")]
	MsgCsEventEndlessTowerTaskTargetClaim = 29297,
	[OriginalName("MSG_SC_EventEndlessTowerTaskTargetClaim")]
	MsgScEventEndlessTowerTaskTargetClaim = 29298,
	[OriginalName("MSG_SC_EventEndlessTowerRefresh")]
	MsgScEventEndlessTowerRefresh = 29299,
	[OriginalName("MSG_CS_EventEndlessTowerRank")]
	MsgCsEventEndlessTowerRank = 29600,
	[OriginalName("MSG_SC_EventEndlessTowerRank")]
	MsgScEventEndlessTowerRank = 29601,
	[OriginalName("MSG_CS_EventEndlessTowerBatchBuyChallengeCount")]
	MsgCsEventEndlessTowerBatchBuyChallengeCount = 29602,
	[OriginalName("MSG_SC_EventEndlessTowerBatchBuyChallengeCount")]
	MsgScEventEndlessTowerBatchBuyChallengeCount = 29603,
	[OriginalName("MSG_SC_EventEndlessTowerDailyRefresh")]
	MsgScEventEndlessTowerDailyRefresh = 29604,
	[OriginalName("MSG_CS_EventEndlessTowerMyRank")]
	MsgCsEventEndlessTowerMyRank = 29605,
	[OriginalName("MSG_SC_EventEndlessTowerMyRank")]
	MsgScEventEndlessTowerMyRank = 29606,
	[OriginalName("MSG_CS_EventEndlessTowerRankGlobal")]
	MsgCsEventEndlessTowerRankGlobal = 29607,
	[OriginalName("MSG_SC_EventEndlessTowerRankGlobal")]
	MsgScEventEndlessTowerRankGlobal = 29608,
	[OriginalName("MSG_SC_EventEndlessTowerBriefRefresh")]
	MsgScEventEndlessTowerBriefRefresh = 29609,
	[OriginalName("MSG_CS_EventEndlessTowerLayerFirstPassInfo")]
	MsgCsEventEndlessTowerLayerFirstPassInfo = 29610,
	[OriginalName("MSG_SC_EventEndlessTowerLayerFirstPassInfo")]
	MsgScEventEndlessTowerLayerFirstPassInfo = 29611,
	[OriginalName("MSG_CS_EventEndlessTowerQuestLayerFirstPassInfo")]
	MsgCsEventEndlessTowerQuestLayerFirstPassInfo = 29612,
	[OriginalName("MSG_SC_EventEndlessTowerQuestLayerFirstPassInfo")]
	MsgScEventEndlessTowerQuestLayerFirstPassInfo = 29613,
	[OriginalName("MSG_CS_LobbyGameInfo")]
	MsgCsLobbyGameInfo = 29700,
	[OriginalName("MSG_SC_LobbyGameInfo")]
	MsgScLobbyGameInfo = 29701,
	[OriginalName("MSG_CS_LobbyGameStart")]
	MsgCsLobbyGameStart = 29702,
	[OriginalName("MSG_SC_LobbyGameStart")]
	MsgScLobbyGameStart = 29703,
	[OriginalName("MSG_CS_LobbyGameFinish")]
	MsgCsLobbyGameFinish = 29704,
	[OriginalName("MSG_SC_LobbyGameFinish")]
	MsgScLobbyGameFinish = 29705,
	[OriginalName("MSG_CS_LobbyGameClaimUltimateRewards")]
	MsgCsLobbyGameClaimUltimateRewards = 29706,
	[OriginalName("MSG_SC_LobbyGameClaimUltimateRewards")]
	MsgScLobbyGameClaimUltimateRewards = 29707,
	[OriginalName("MSG_CS_LobbyGameClientDataUpload")]
	MsgCsLobbyGameClientDataUpload = 29708,
	[OriginalName("MSG_SC_LobbyGameClientDataUpload")]
	MsgScLobbyGameClientDataUpload = 29709,
	[OriginalName("MSG_CS_LobbyWeddingAsmrWatched")]
	MsgCsLobbyWeddingAsmrWatched = 29751,
	[OriginalName("MSG_SC_LobbyWeddingAsmrWatched")]
	MsgScLobbyWeddingAsmrWatched = 29752,
	[OriginalName("MSG_CS_LobbyWeddingAsmrClaimReward")]
	MsgCsLobbyWeddingAsmrClaimReward = 29753,
	[OriginalName("MSG_SC_LobbyWeddingAsmrClaimReward")]
	MsgScLobbyWeddingAsmrClaimReward = 29754,
	[OriginalName("MSG_CS_LobbyDarkShowcase")]
	MsgCsLobbyDarkShowcase = 29760,
	[OriginalName("MSG_SC_LobbyDarkShowcase")]
	MsgScLobbyDarkShowcase = 29761,
	[OriginalName("MSG_CS_LobbyDarkShowcaseChangeSeason")]
	MsgCsLobbyDarkShowcaseChangeSeason = 29762,
	[OriginalName("MSG_SC_LobbyDarkShowcaseChangeSeason")]
	MsgScLobbyDarkShowcaseChangeSeason = 29763,
	[OriginalName("MSG_CS_LobbyDarkShowcaseChangeSeasonWall")]
	MsgCsLobbyDarkShowcaseChangeSeasonWall = 29764,
	[OriginalName("MSG_SC_LobbyDarkShowcaseChangeSeasonWall")]
	MsgScLobbyDarkShowcaseChangeSeasonWall = 29765,
	[OriginalName("MSG_CS_LobbyDarkShowcaseLootUnlock")]
	MsgCsLobbyDarkShowcaseLootUnlock = 29766,
	[OriginalName("MSG_SC_LobbyDarkShowcaseLootUnlock")]
	MsgScLobbyDarkShowcaseLootUnlock = 29767,
	[OriginalName("MSG_CS_LobbyBadgeUniform")]
	MsgCsLobbyBadgeUniform = 29780,
	[OriginalName("MSG_SC_LobbyBadgeUniform")]
	MsgScLobbyBadgeUniform = 29781,
	[OriginalName("MSG_CS_LobbyBadgeUniformPinning")]
	MsgCsLobbyBadgeUniformPinning = 29782,
	[OriginalName("MSG_SC_LobbyBadgeUniformPinning")]
	MsgScLobbyBadgeUniformPinning = 29783,
	[OriginalName("MSG_CS_RedDotInfo")]
	MsgCsRedDotInfo = 29900,
	[OriginalName("MSG_SC_RedDotInfo")]
	MsgScRedDotInfo = 29901,
	[OriginalName("MSG_CS_RedDotRead")]
	MsgCsRedDotRead = 29902,
	[OriginalName("MSG_SC_RedDotRead")]
	MsgScRedDotRead = 29903
}
