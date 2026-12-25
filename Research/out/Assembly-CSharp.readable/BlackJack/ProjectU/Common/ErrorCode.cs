namespace BlackJack.ProjectU.Common;

public static class ErrorCode
{
	public const int Ok = 0;

	public const int ErrCodeZiLongLoin_999999 = 999999;

	public const int ErrCodeZiLongLoin_1001 = 1001001;

	public const int ErrCodeZiLongLoin_1002 = 1001002;

	public const int ErrCodeZiLongLoin_1099 = 1001099;

	public const int ErrCodeZiLongLoin_1101 = 1001101;

	public const int ErrCodeZiLongLoin_1102 = 1001102;

	public const int ErrCodeZiLongLoin_1103 = 1001103;

	public const int ErrCodeZiLongLoin_1104 = 1001104;

	public const int ErrCodeZiLongLoin_1105 = 1001105;

	public const int ErrCodeZiLongLoin_1106 = 1001106;

	public const int ErrCodeZiLongLoin_1107 = 1001107;

	public const int ErrCodeUnknow = int.MinValue;

	public const int ErrorCodeNeedCreateCharacter = -1;

	public const int ErrCodePlayerNameInvalid = -2;

	public const int ErrCodePlayerNameRepeated = -3;

	public const int ErrCodePlayerNameLengthAboveMax = -4;

	public const int ErrCodePlayerNameIsIllegal = -5;

	public const int ErrCodePlayerSave2DBOperationFail = -6;

	public const int ErrCodeNameIllegal = -7;

	public const int ErrCodePlayerNotExist = -8;

	public const int ErrCodeNameEmptyNotAllowed = -9;

	public const int ErrCodeOrderHasDelivered = -10;

	public const int ErrCodeWriteOrder2DBFail = -11;

	public const int ErrCodeRMBStoreTypeNotExist = -12;

	public const int ErrCodeNotHasThisHeadFrame = -13;

	public const int ErrCodeIsSameHeadFrame = -14;

	public const int ErrCodeWritePlayerData2DBFail = -15;

	public const int ErrCodeErrorOrder = -16;

	public const int ErrCodeOrderduplicate = -17;

	public const int ErrCodeHasOwnedThisHeadFrame = -18;

	public const int ErrCodeDownloadAnnouncement = -19;

	public const int ErrCodeInValidServer = -20;

	public const int ErrCodeDownloadServerList = -21;

	public const int ErrCodeServerMaintain = -23;

	public const int ErrCodeVersionNoMatch = -24;

	public const int ErrCodeAuthTokenFail = -25;

	public const int ErrCodeBanPlayer = -26;

	public const int ErrCodePlayerCountMax = -27;

	public const int ErrCodeNotHasThisPet = -28;

	public const int ErrCodeHasThisPet = -29;

	public const int ErrCodeUploadLogSuccess = -30;

	public const int ErrCodeUploadLogFail = -31;

	public const int ErrCodeAssetBundleServerError = -32;

	public const int ErrCodeInvalidClientParam = -33;

	public const int ErrCodeBundleDataMisMatch = -34;

	public const int ErrCodeOperateTooFast = -35;

	public const int ErrCodeAgreementApply = -36;

	public const int ErrCodeFetchRoleList = -37;

	public const int ErrCodeSDKInit = -38;

	public const int ErrCodeQRLoginFail = -39;

	public const int ErrCodeAccountConflict = -40;

	public const int ErrCodeCheat = -41;

	public const int ErrCodeServerDisconnect = -42;

	public const int ErrCodeAccountNotMatch = -43;

	public const int ErrCodeNetworkError = -99;

	public const int ErrCodeLoginQueueModeModifyFailed = -100;

	public const int ErrCodeBattleSceneNotFound = -101;

	public const int ErrCodeBattleServerBusy = -102;

	public const int ErrCodeTeamBusy = -103;

	public const int ErrCodeTeamNotFindSuitableBattleServer = -104;

	public const int ErrCodeServerProtocolClose = -105;

	public const int ErrCodeNameContainWhiteSpaceNotAllowed = -106;

	public const int InvalidCountAddHeadFrame = -107;

	public const int ErrCodeRpcSendError = -108;

	public const int ErrCodeInvalidGameServer = -109;

	public const int ErrCodeDBException = -110;

	public const int ErrCodeConfigNotFound = -111;

	public const int ErrHybridHotNetError = -112;

	public const int ErrHybridDllLoadError = -113;

	public const int BattleTeamNotMatch = 1001;

	public const int BattleTeamFull = 1002;

	public const int BattleTeamCanMakeSetupOperate = 1003;

	public const int BattleTeamNotExist = 1004;

	public const int BattleTeamMemberNotExist = 1005;

	public const int BattleSetupGridDontMatchTheTeam = 1006;

	public const int BattlePoseInvalidByTeamTypeAndLocation = 1007;

	public const int BattleSetupPoseCantChange = 1008;

	public const int BattleStateCantOpActionCtx = 1009;

	public const int BattleStateOpActionCtxBindTeamIndexInvalid = 1010;

	public const int BattleTeamMemberAlreadyExist = 1011;

	public const int BattleFormationErrorCharConfNotExist = 1012;

	public const int BattleFormationErrorCharMoveTypeNotMatchGrid = 1013;

	public const int BattleFormationErrorGridTypeInvalid = 1014;

	public const int OugiNotTriggerAttachBufOrCastSkill = 1015;

	public const int OugiConfigDataNotExists = 1016;

	public const int OugiTalentConfigDataNotExists = 1017;

	public const int OugiTalentConfigDataErrorAttachBufTalentLevelNotExist = 1018;

	public const int OugiTalentConfigDataErrorCastSkillTalentLevelNotExist = 1019;

	public const int BattleSetupPoseCantRemove = 1020;

	public const int ActorHasNotActionChance = 1021;

	public const int ActorHasExtraMoveChance_NonExtraActionChance = 1022;

	public const int ActorCastSkillDisableByBuf = 1023;

	public const int OugiSkillCastCondNotMet = 1024;

	public const int ActorSkillDontExist = 1025;

	public const int ActorDontExist = 1026;

	public const int ActorSkillInCD = 1027;

	public const int BattleTeamMemberNotEnough = 1028;

	public const int BattleVerifyFail = 1029;

	public const int BattleCreateActorFail = 1030;

	public const int ActorSkillSelectGrid1Error = 1031;

	public const int ActorSkillSelectGrid2Error = 1032;

	public const int ActorSkillIsLocked = 1033;

	public const int UnknownBattle = 1034;

	public const int BattleIdNotExist = 1035;

	public const int BattleCharactersNumsOutOfRange = 1036;

	public const int BattleRecordVerifyFail = 1037;

	public const int BattleRecordVersionNotMatch = 1038;

	public const int BattleRecordRandomSeedNotMatch = 1039;

	public const int BattleRecordBattleSceneIdNotMatch = 1040;

	public const int BattleProcessBattleTypeNotMatch = 1041;

	public const int BattleProcessParamsNotMatch = 1042;

	public const int BattleFormationActorNotMatch = 1043;

	public const int BattleControllerIdNotMatch = 1044;

	public const int GameSessionNotExist = 1045;

	public const int BattleTeamHasFormationEnd = 1046;

	public const int BattleTeamTypeInvalidOfGiveUp = 1047;

	public const int FormationCharInstanceInfoNotMatch = 1048;

	public const int ActorCastSkillDisableByHpLess = 1049;

	public const int SetBattleAssistAuthorityLess = 1050;

	public const int SetBattleAssistFailedUnlock = 1051;

	public const int SetBattleAssistFailedNotPlayerAssist = 1052;

	public const int SetBattleAssistFailedNotExistTeam = 1053;

	public const int SetBattleFightSeqInvalid = 1054;

	public const int BattleExistCommandPending = 1056;

	public const int GameSessionInAlready = 1057;

	public const int BattleServerShutdown = 1058;

	public const int TeamServerShutdown = 1059;

	public const int AngerNotEnough = 1060;

	public const int BattleVerifyTimeout = 1061;

	public const int BattleVerifyNotAvailable = 1062;

	public const int BattleRecordBattleAttackAssistNotMatch = 1063;

	public const int BattleRecordBattleDefendAssistNotMatch = 1064;

	public const int BattleRecordBattleEnvBuffNotMatch = 1065;

	public const int BattleRecordBattleAttackParticularBufNotMatch = 1066;

	public const int BattleRecordBattleDefendParticularBufNotMatch = 1067;

	public const int BattleAssistNotContainByTeam = 1068;

	public const int BattleTeamHasNotFormationConfirm = 1069;

	public const int BattleNotSupportFormationConfirm = 1070;

	public const int BattleAllFormationConfirmAlready = 1071;

	public const int BattleRecordEventTriggerNotMatch = 1072;

	public const int HomologySkillParentCannotUse = 1073;

	public const int BattleTeamVoteAlreadyHaveOne = 1074;

	public const int BattleTeamVoteFailedNotExisted = 1075;

	public const int BattleTeamVoteFailedAlreadyVote = 1076;

	public const int BattleTeamVoteFailedNotFormationEnd = 1077;

	public const int BattleTeamVoteFailedInCD = 1078;

	public const int CannotUseDeathChar = 1079;

	public const int CannotSetFirstAction = 1080;

	public const int CannotUpdatePrepareTeam = 1081;

	public const int HasUpdatedPrepareTeam = 1082;

	public const int BattleRecordHXSkinsNotMatch = 1083;

	public const int AddBattleAssistFailedByPlayerAssist = 1084;

	public const int BattleRecordHpInheritInfoNotMatch = 1085;

	public const int BattleRecordFormationInvalid = 1086;

	public const int BattleRecordBattleCampInvalid = 1087;

	public const int ErrCodeBattleFormationCharacterDuplicate = 1088;

	public const int ErrCodeIsFaBao = 1089;

	public const int ErrCodeNotFaBao = 1090;

	public const int ErrCodeBattleTypeNotSupportFaBao = 1091;

	public const int ErrCodeBattleTeamFaBaoAlreadyExist = 1092;

	public const int ErrCodeFaBaoSlotLocked = 1093;

	public const int ErrCodeBattleFormationFaBaoDuplicate = 1094;

	public const int ErrCodeFormationFaBaoNotMatch = 1095;

	public const int ErrCodeFaBaoSkillDontExist = 1096;

	public const int ErrCodeFaBaoSkillInPublicCD = 1097;

	public const int ErrCodeFaBaoSkillEnergyNotEnough = 1098;

	public const int ErrCodeBattleFormationFaBaoSlotDuplicate = 1099;

	public const int ErrCodeBattleTeamInvalidFaBaoSlot = 1100;

	public const int ErrCodeBattleTeamHasFaBaoInSlot = 1101;

	public const int ErrCodeBattleNotSupportFaBao = 1102;

	public const int ErrCodeBattleHaveFaBaoAndFriendAid = 1103;

	public const int ErrCodeBattleCancel = 1104;

	public const int ErrCodeStaticPoolNotExist = 1105;

	public const int ErrCodeBattleStateError = 1106;

	public const int ErrCodeBattleManualActionCancel = 1107;

	public const int ErrCodeBattleNeedForceAction = 1108;

	public const int CommonBattleRecordNotExist = 1109;

	public const int ErrCodeBattleManualActionCmd = 1110;

	public const int ErrCodeBattleTypeNotSupportFaBaoAndFaboChallenge = 1111;

	public const int ErrCodeBattleStoreNotSupport = 1112;

	public const int ErrCodeBattleStoreNoItem = 1113;

	public const int ErrCodeBattleStoreBuyMaxCount = 1114;

	public const int ErrCodeTempSkillNoUseCount = 1115;

	public const int ErrCodeBlockGiveUp = 1116;

	public const int BattleRecordBattleEnvExtParamNotMatch = 1117;

	public const int ErrCodeBattleStoreItemLocked = 1118;

	public const int ErrCodeBattleNotSupportReInforce = 1119;

	public const int ErrCodeBattleReInforceAndMemberConflict = 1120;

	public const int ErrCodeBattleCharacterNotSupportReInforce = 1121;

	public const int ErrCodeBattleCharacterReInforceSkillError = 1122;

	public const int ErrCodeBattleReInforceSkillNumMax = 1123;

	public const int ErrCodeBattleReInforceCarrerDump = 1124;

	public const int ErrCodeBattleReInforceSkillDuplicated = 1125;

	public const int ErrCodeBattleReinforceSkillNotFormation = 1126;

	public const int ErrCodeReinforceSkillInPublicCD = 1127;

	public const int ErrCodeReinforceSkillIsUsed = 1128;

	public const int ErrCodeBattleCharacterReinforceSkinError = 1129;

	public const int ErrCodeBattleNotSupportReinforceFormation = 1130;

	public const int ErrCodeNoPlayerCanNotUseReinforceSkill = 1131;

	public const int ErrCodeBattleCharacterReinforceStarError = 1132;

	public const int PlayerNameInvalid = 2001;

	public const int ChangePlayerNameItemNotEnough = 2002;

	public const int NewPlayerNameSomeAsOld = 2004;

	public const int EnergyNotEnough = 2005;

	public const int PlayerLevelNotEnough = 2006;

	public const int GoldNotEnough = 2007;

	public const int CurrencyNotEnough = 2008;

	public const int CurrencyTypeNotExist = 2009;

	public const int BuyEnergyIsMax = 2010;

	public const int EnergyIsFull = 2011;

	public const int ErrCodeLowerLimitOfPlayerNameLength = 2012;

	public const int ErrCodeUpperLimitOfPlayerNameLength = 2013;

	public const int NoTime = 2014;

	public const int OutOfTime = 2015;

	public const int ErrCodeExchangeGiftCDKeyGoodsNotExist = 2016;

	public const int ErrCodeExchangeGiftCDKeyGoodsParamError = 2017;

	public const int HeavenDustNotEnough = 2018;

	public const int ErrCodeGameFunctionNotOpen = 2019;

	public const int ErrCodeTooManyItemInList = 2020;

	public const int ErrCodeUserGuideStepCompleteStateError = 2021;

	public const int ErrCodeUserNameBanChanged = 2022;

	public const int ErrCodeHeadIconNotExist = 2023;

	public const int ErrCodeHeadIconNotOwned = 2024;

	public const int ErrCodeEnergyBoxNotEnough = 2025;

	public const int ErrCodeEnergyBoxMoveReachLimited = 2026;

	public const int ErrCodeAppointEnergyBoxNotEnough = 2027;

	public const int BagIsFull = 3001;

	public const int ErrCodeItemNotEnough = 3002;

	public const int ErrCodeCantExistItem = 3003;

	public const int ErrCodeItemFunParamError = 3004;

	public const int ItemIsNotExist = 3005;

	public const int ItemNotChracterType = 3006;

	public const int ItemTypeNotMatch = 3007;

	public const int ErrCodeSelfSelectedBoxNotExist = 3008;

	public const int ErrCodeSelfSelectedBoxItemIndexNotExist = 3009;

	public const int InstaneItemIsLocked = 3010;

	public const int ErrorBagType = 3011;

	public const int ProductItemFailed = 3012;

	public const int TreasureSelectCountMismatchCanSelectCount = 3013;

	public const int TreasureSelectIndexOutOfRange = 3014;

	public const int SoulBagIsFull = 3015;

	public const int NotSelectCharacterForRecycle = 3016;

	public const int CharacterStarNotFull = 3017;

	public const int EnchantmentScrollBagFull = 3018;

	public const int ComposeRecipeUseCountError = 3019;

	public const int ItemBagIsFull = 3020;

	public const int CharacterFragmentBagIsFull = 3021;

	public const int ErrCodeItemIdInvalid = 3022;

	public const int ErrCodeUseItemCountInvalid = 3023;

	public const int ErrCodeUseItemPlayerLevelLess = 3024;

	public const int ErrCodeUseItemShenlinjindanAllConditionSatisfied = 3025;

	public const int ErrCodeUseItemShenlinjindanSpecialCharacter = 3026;

	public const int ErrCodeUseItemShenlinjindanExistSpecialCharacter = 3027;

	public const int ErrCodeUseItemShenlinjindanSpecialActorSign = 3028;

	public const int ErrCodeTreasureItemBoxAutoNot = 3029;

	public const int ErrCodeFragmentIsLocked = 3030;

	public const int ErrCodeFragmentNotLocked = 3031;

	public const int ErrCodeCharacterFragmentIsEnoughToUpStarMax = 3032;

	public const int ErrCodeWayPointIsLock = 3100;

	public const int ErrCodeCantFindConfigData = 3101;

	public const int ErrCodeScenarioIsLock = 3102;

	public const int ErrCodeDontExistThisWayPoint = 3103;

	public const int ErrCodeMissEventTableParam = 3104;

	public const int ErrCodeMissScenarioTableParam = 3105;

	public const int CurBattleProcessIsntWayPointScenario = 3106;

	public const int CurBattleProcessIsntWayPointEvent = 3107;

	public const int ScenarioIsNotCompleted = 3108;

	public const int NoCanGenerateRandomEventWayPoint = 3109;

	public const int RandomEventExisted = 3110;

	public const int NoCaredSpecialEvent = 3111;

	public const int RandomEventIsMaxToday = 3112;

	public const int EventNotExist = 3113;

	public const int EventIsCompleted = 3114;

	public const int LevelZoneNoEvent = 3115;

	public const int TargetWorldNoExist = 3116;

	public const int WayPointEventClose = 3117;

	public const int WayPointCanNotStay = 3118;

	public const int WayPointCantStayButCanStartEvent = 3119;

	public const int DependWayPointEventTimesUseUp = 3120;

	public const int WayPointEventTimesUseUp = 3121;

	public const int WayPointEventDailyTimesUseUp = 3122;

	public const int WayPointEventCoolingDown = 3123;

	public const int WayPointEventUnCompleted = 3124;

	public const int WayPointUnStrangeMaze = 3125;

	public const int WayPointEventSweepItemNotEnough = 3126;

	public const int WayPointEventCannotSweep = 3127;

	public const int WorldGroupNotWorldMap = 3128;

	public const int WayPointDialogEventSelectIndexOutOfRange = 3129;

	public const int DontOwnThisCharacter = 3200;

	public const int CharStarMax = 3201;

	public const int CharStarLessOne = 3202;

	public const int StarUpMaterialNotEnough = 3203;

	public const int ComposeMaterialNotEnough = 3204;

	public const int AlreadyOwnedCharacter = 3205;

	public const int ThisSkillIsSelected = 3206;

	public const int DontSeletedThisSkill = 3207;

	public const int SelectSkillPointNotEnough = 3208;

	public const int GainCharacterFailed = 3209;

	public const int SelectedSkillCountIsFull = 3210;

	public const int DontFindFromSkillConfig = 3211;

	public const int CharacterLevelNotEnough = 3212;

	public const int InnerPowerGradeIsMax = 3213;

	public const int SkillIsLearned = 3214;

	public const int SkillIsLocked = 3215;

	public const int SkillPointNotEnough = 3216;

	public const int DontLeardAnySkill = 3217;

	public const int CharDontContainThisSkill = 3218;

	public const int CharUpStarLessCurStar = 3219;

	public const int CharLevelMoreThanPlayerLevel = 3220;

	public const int LevelZoneEventAllDead = 3221;

	public const int CareerNoMatch = 3222;

	public const int CharIsFullLevel = 3223;

	public const int InnerPowerPointNotEnough = 3224;

	public const int InnerPowerTypeError = 3225;

	public const int InnerPowerBranchEnumError = 3226;

	public const int DontOwnThisSkin = 3227;

	public const int SkinNoMatchCharacter = 3228;

	public const int InnerPowerAwakenNeedAllBranchMax = 3229;

	public const int DontHasThisSkin = 3230;

	public const int BattlePowerNotEnough = 3231;

	public const int InnerPowerDependUnitNoLearn = 3232;

	public const int CharacterExpMaterialIsNull = 3233;

	public const int CharacterLevelLimit = 3234;

	public const int ErrCodeInnerPowerPointNotExists = 3235;

	public const int ErrCodeInnerPowerLevelNotEnough = 3236;

	public const int ErrCodeAlreadyOwnThisSkin = 3237;

	public const int ErrCodeSkinCannotUnlock = 3238;

	public const int ErrCodeUnlockItemNotCurSeason = 3239;

	public const int ErrCodeUnlockMainSkinFirst = 3240;

	public const int ErrCodeReInforceNotExist = 3241;

	public const int ErrCodeReInforceAlreadyUnlock = 3242;

	public const int ErrCodeInnerForceRefinedAllPropertiesNotMax = 3243;

	public const int ErrCodeSkillEffectNotExist = 3244;

	public const int ErrCodeSkillEffectNotOwned = 3245;

	public const int ErrCodeSkillEffectNotMatchCharacter = 3246;

	public const int ErrCodeAlreadyOwnThisSkillEffect = 3247;

	public const int RiftSectionDontUnlocked = 3300;

	public const int RewardIndexOutRange = 3301;

	public const int RiftChapterStarCountNotEnough = 3302;

	public const int ChallengeNumsNotEnough = 3303;

	public const int CantFindRiftLevelMemoryData = 3304;

	public const int ChapterRewardIsGained = 3305;

	public const int RiftLevelDontComplete = 3306;

	public const int RiftLevelGradeUnderS = 3307;

	public const int CurBattleProcessIsntRift = 3308;

	public const int RiftLevelGradeCountNotEnough = 3309;

	public const int RiftSectionIsntBattleType = 3310;

	public const int PreSectionIsntCompleted = 3311;

	public const int ErrorGuideChangeNameUsed = 3312;

	public const int RiftFuncProgressIsLessThan = 3313;

	public const int CharacterStarNotEnough = 3314;

	public const int ErrCodeWorldRiftTicketCantUse = 3315;

	public const int ErrCodeWorldRiftTicketNotEnough = 3316;

	public const int ErrCodeWorldRiftTicketRewardGotAll = 3317;

	public const int RiftSectionNotReachStartDay = 3318;

	public const int AchievementIsntGain = 3400;

	public const int EquipSectionIsMax = 3500;

	public const int EquipEnhanceMaterialNotEnough = 3501;

	public const int EnchantmentScrollCountNotEnough = 3502;

	public const int DontSavedEnchantmentResult = 3503;

	public const int EnchantmentScrollDontExist = 3504;

	public const int EnchantmentScrollMismatchEquip = 3505;

	public const int CharacterDoNotExistEquip = 3506;

	public const int EquipDoNotEquipJewelry = 3507;

	public const int EnchantmentScrollAlreadyEquip = 3508;

	public const int SelectCardTicketNotEnough = 3601;

	public const int SelectCardTickAndCrystalAllNotEnough = 3602;

	public const int SelectCardTicketNotEnoughButCrystalEnough = 3603;

	public const int SelectCardPoolClosed = 3604;

	public const int SelectCardAccumulateNoEnough4Exchange = 3605;

	public const int CardPoolSingleSelectedTimesFull = 3606;

	public const int CardPoolTenSelectedTimesFull = 3607;

	public const int SelectCardExchangeTimesFull = 3608;

	public const int CardPoolExchangeTimesFull = 3609;

	public const int CardPoolOmenGmtLocked = 3610;

	public const int CardPoolOmenNotFindActivityInfo = 3611;

	public const int CardPoolOmenNotOpen = 3612;

	public const int CardPoolCustomNotSet = 3613;

	public const int CardPoolCustomResetTimesMax = 3614;

	public const int CardPoolTypeInvalid = 3615;

	public const int CardPoolCustomSetParamInvalid = 3616;

	public const int CardPoolCustomAlreadySet = 3617;

	public const int CardPoolCustomResetTimesLimit = 3618;

	public const int InvalidSkinId = 3619;

	public const int UpdateHXSkinFail = 3620;

	public const int DontHasHXSkin = 3621;

	public const int HasHXSkin = 3622;

	public const int SelectCardCannotDrawByBackFlowGiftFree = 3623;

	public const int CardPoolCannotManualUnlock = 3624;

	public const int ConditionCardPoolAlreadyUnlock = 3625;

	public const int SelectCardByMonthCardDailyFreeNotSupportCurrentPool = 3626;

	public const int CanNotSelectCardByMonthCardDailyFree = 3627;

	public const int SelectCardExchangeFragmentNotExist = 3628;

	public const int WeaponEnhanceLevelIsFull = 3701;

	public const int WeaponGradeIsFull = 3702;

	public const int SoulIsFullLevel = 3703;

	public const int WeaponEquipedThisTypeSoul = 3704;

	public const int WeaponDontInlayThisSoul = 3705;

	public const int CostSoulTypeDifferent = 3706;

	public const int SlotIsLocked = 3707;

	public const int DontOwnThisSoul = 3708;

	public const int NoCanInlaySlot = 3709;

	public const int WeaponLevelUpperLimitNoEnough = 3710;

	public const int SoulIdDontExist = 3711;

	public const int SoulTypeMismatch = 3712;

	public const int SoulIsLocked = 3713;

	public const int SoulIsUnlock = 3714;

	public const int SoulIsInlay = 3715;

	public const int RaritySoulCanNotCompose = 3716;

	public const int NoCanDecomposeSoul = 3717;

	public const int SelectedSoulRarityInvalid = 3718;

	public const int SoulIsPreDiscard = 3719;

	public const int SoulCantEatSelf = 3720;

	public const int SoulSetPreDiscardPart = 3721;

	public const int SoulSetNoPreDiscardPart = 3722;

	public const int SoulLockItemPart = 3723;

	public const int SoulUnlockItemPart = 3724;

	public const int SoulIsPreDiscardCancel = 3725;

	public const int ErrorCodeWeaponLevelNotEnough = 3726;

	public const int MailIsExpired = 3801;

	public const int MailNotExist = 3802;

	public const int MailNotHaveAttachment = 3804;

	public const int MailAttachmentHadGot = 3805;

	public const int NotHaveMailExistAttachment = 3806;

	public const int MailHadRead = 3807;

	public const int MailTemplateIdError = 3808;

	public const int MailIdRepeated = 3809;

	public const int MailPlayerCreateTimeMismatch = 3810;

	public const int MailNoCanDelete = 3811;

	public const int ErrCodeChatBanned = 3900;

	public const int ErrCodeChatTooFast = 3901;

	public const int ErrCodeChatPrivateChannelSrcPlayerBlockDestPlayer = 3902;

	public const int ErrCodeChatPrivateChannelDestPlayerBlockSrcPlayer = 3903;

	public const int ErrCodePlayerOffline = 3904;

	public const int ErrCodeInvalidUserId = 3905;

	public const int ErrCodeInvalidBanType = 3906;

	public const int ErrCodePostLocalMsgFailed = 3907;

	public const int ErrCodeChatParamInvalid = 3908;

	public const int ErrCodeChatWorldLevelLess = 3909;

	public const int ErrCodeChatVoiceContentExpired = 3910;

	public const int WorldChapterNoComplete = 3911;

	public const int WorldChapterRewardReceived = 3912;

	public const int WorldChapterIdWrong = 3913;

	public const int WorldNoExplore = 3914;

	public const int WorldEventCompleteSequenceMismatch = 3915;

	public const int ChatReportUserRepeatOnOneDay = 3916;

	public const int ChatReportTooFast = 3917;

	public const int ErrCodeGetChatMsgListTooFast = 3918;

	public const int ErrCodeGetChatMarqueeMsgTooFast = 3919;

	public const int ErrCodeChatWisperLevelLess = 3920;

	public const int ErrCodeChatOfflineNotFriend = 3921;

	public const int ErrCodeChatOfflineNotText = 3922;

	public const int GmStrError = 4000;

	public const int GMCmdExecError = 4001;

	public const int GMParamError = 4002;

	public const int GmDecreaseItemNumsError = 4003;

	public const int GmPlayerNotExist = 4004;

	public const int GMPlaceInputEventId = 4005;

	public const int GMCmdSurveyTimeConflict = 4007;

	public const int GMCmdSurveyAlreadyExists = 4008;

	public const int GMCmdSurveyNonExists = 4009;

	public const int GMCmdSurveyAlreadyExpired = 4010;

	public const int GMOptionDataNotDigit = 4011;

	public const int GMMailNotExist = 4012;

	public const int ErrCodeGMOperationDataNotDateTime = 4013;

	public const int GMSaveDBError = 4014;

	public const int GMDeleteHeroFailedNotOwnHero = 4015;

	public const int GMDeleteHeroFailedPlayerCtxExists = 4016;

	public const int GMUserOnline = 4017;

	public const int ErrCodeFriendServerError = 4100;

	public const int ErrCodeFriendCannotBlockMyself = 4101;

	public const int ErrCodeFriendBlackListFull = 4102;

	public const int ErrCodeFriendCannotBlockFriend = 4103;

	public const int ErrCodeFriendFriendsFullError = 4104;

	public const int ErrCodeFriendTargetFriendsFullError = 4105;

	public const int ErrCodeFriendSendInvitationFull = 4106;

	public const int ErrCodeFriendCannotBecomeFriendsWhenBlocked = 4107;

	public const int ErrCodeFriendCannotInviteBlockedPlayer = 4108;

	public const int ErrCodeFriendCannotInviteWhenBlocked = 4109;

	public const int ErrCodeFriendCannotAcceptBlockedInvitation = 4110;

	public const int ErrCodeFriendTargetFriendsFullErrorBatch = 4111;

	public const int ErrCodeFriendInvitationFullErrorBatch = 4112;

	public const int ErrCodeFriendAlreadyFriendErrorBatch = 4113;

	public const int ErrCodeFriendCannotInviteBlockedPlayerBatch = 4114;

	public const int ErrCodeFriendCannotInviteWhenBlockedBatch = 4115;

	public const int ErrCodeFriendCannotInviteYourselfBatch = 4116;

	public const int ErrCodeFriendInviteSameUserBatch = 4117;

	public const int ErrCodeFriendAlreadyInvitedBatch = 4118;

	public const int ErrCodeFriendFriendsFullErrorBatch = 4119;

	public const int ErrCodeFriendCannotBecomeFriendsWhenBlockedBatch = 4120;

	public const int ErrCodeFriendBusinessCardDescBanned = 4121;

	public const int ErrCodeRepeatelyAddHeroicMoment = 4122;

	public const int ErrCodeNotExistHeroicMoment = 4123;

	public const int ErrCodeHeroicMomentNumsReachMax = 4124;

	public const int ErrCodeFriendAlreadyFriendError = 4125;

	public const int ErrCodeFriendCannotInviteYourself = 4126;

	public const int ErrCodeFriendInviteSameUser = 4127;

	public const int ErrCodeFriendAlreadyInvited = 4128;

	public const int ErrCodeFriendInvalidUserId = 4129;

	public const int ErrCodeSelectPlayerNotExist = 4130;

	public const int ErrCodeFriendNotYourFriend = 4131;

	public const int ErrCodeFriendPracticeTargetNotOnline = 4132;

	public const int ErrCodeFriendPracticeInviterOverdue = 4133;

	public const int ErrCodeAlreadyInPVPFighting = 4134;

	public const int ErrCodeFriendInvitedFull = 4135;

	public const int ErrCodeFriendLikeAlready = 4136;

	public const int ErrCodeFriendLikeTooMany = 4137;

	public const int ErrCodeBusinessCardDescTooLong = 4138;

	public const int ErrCodeFriendBlockAlready = 4139;

	public const int ErrCodeFriendBlockNotBlock = 4140;

	public const int ErrCodeSuggestFriendServerError = 4141;

	public const int ErrCodeDisplayCharacterSiteCountError = 4142;

	public const int ErrCodeDisplayCharacterSiteNumError = 4143;

	public const int ErrCodeDisplayCharacterRepeat = 4144;

	public const int ErrCodeDisplayCharacterNotExist = 4145;

	public const int ErrCodeFriendNotSameServer = 4150;

	public const int ErrCodeFriendAlreadyGiveReputation = 4151;

	public const int ErrCodeFriendNotInRecvRepUsers = 4152;

	public const int ErrCodeFriendAllGiveReputationToday = 4153;

	public const int ErrCodeFriendListEmpty = 4154;

	public const int ErrCodeFriendReceiveRepLimit = 4156;

	public const int ErrCodeFriendRecvRepUsersEmpty = 4160;

	public const int ErrCodeWordsAuspiciousFillWordIdErr = 4162;

	public const int ErrCodeWordsAuspiciousWordNotEnough = 4163;

	public const int ErrCodeWordsAuspiciousWordIndexIsFill = 4164;

	public const int ErrCodeWordsAuspiciousHasWordNotFill = 4165;

	public const int ErrCodeWordsAuspiciousAlreadySetAskWord = 4166;

	public const int ErrCodeWordsAuspiciousNotReceiveWord = 4167;

	public const int ErrCodeWordsAuspiciousAlreadyGiveWord = 4168;

	public const int ErrCodeWordsAuspiciousFriendNotAskWord = 4169;

	public const int ErrCodeWordsAuspiciousIsNotFriendAskWord = 4170;

	public const int ErrCodeWordsAuspiciousFriendReceiveWordLimit = 4171;

	public const int ErrCodeWordsAuspiciousGiveWordLimit = 4172;

	public const int ErrCodeWordsAuspiciousCoupletsRewardReceived = 4173;

	public const int ErrCodeFriendAidTooManyChar = 4174;

	public const int ErrCodeFriendAidDupChar = 4175;

	public const int ErrCodeFriendAidCharNotExist = 4176;

	public const int ErrCodeFriendAidCannotUseSelfChar = 4177;

	public const int ErrCodeFriendAidAlreadyConfirmChar = 4178;

	public const int ErrCodeFriendAidNotSelectChar = 4179;

	public const int ErrCodeFriendAidConfirmNotSelectChar = 4180;

	public const int ErrCodeFriendAidNotSupportBattleType = 4181;

	public const int ErrCodeFriendAidNotSupportGodDemon = 4182;

	public const int ErrCodeFriendAndBotGameAidNotSupportSameTime = 4183;

	public const int ErrCodeDelegateMissionInstanceIdNotExist = 4200;

	public const int ErrCodeDelegateMissionCompleted = 4201;

	public const int ErrCodeDelegateMissionIsUnlock = 4202;

	public const int ErrCodeDelegateMissionInvalidParam = 4203;

	public const int ErrCodeDelegateMissionAlreadyProcessing = 4204;

	public const int ErrCodeDelegateMissionDailyLimit = 4205;

	public const int ErrCodeDelegateMissionCharAcceptCond = 4206;

	public const int ErrCodeDelegateMissionNotCompleted = 4207;

	public const int ErrCodeDelegateMissionSlotLimited = 4208;

	public const int ErrCodeDelegateMissionDistrictNotOpen = 4209;

	public const int ErrCodeDelegateMissionSharedAssistFailedChanceLess = 4210;

	public const int ErrCodeDelegateMissionCooperateFailedAlreadyOne = 4211;

	public const int ErrCodeDelegateMissionCooperateFailedChanceLess = 4212;

	public const int ErrCodeDelegateMissionAcceptFailedCharUseAlready = 4213;

	public const int ErrCodeDelegateMissionAcceptFailedTimeShort = 4214;

	public const int ErrCodeDelegateMissionCharacterRarityLimit = 4215;

	public const int ErrCodeDelegateMissionCharacterCountLimit = 4216;

	public const int ErrCodeDelegateMissionCancelFailedWaitCooperate = 4217;

	public const int ErrCodeDelegateMissionAcceptFailedFregementAlready = 4218;

	public const int ErrCodeDelegateMissionAcceptFailedFregementMainActors = 4219;

	public const int ErrCodeDelegateMissionAskSharedFailedNotShared = 4220;

	public const int ErrCodeDelegateMissionAskSharedFailedMax = 4221;

	public const int ErrCodeDelegateMissionAskSharedFailedTimeLess = 4222;

	public const int ErrCodeDelegateMissionAskCooperateFailedAlready = 4223;

	public const int ErrCodeDelegateMissionBuyFailedTimesLess = 4224;

	public const int ErrCodeAssistOneClickAllFailed = 4225;

	public const int ErrCodePendingDelegateMissionIsFirst = 4226;

	public const int ErrCodePendingDelegateMissionInvalidIndex = 4227;

	public const int ErrCodeDelegateMissionRewardLimited = 4228;

	public const int ErrCodeDelegateMissionAlreadyPending = 4229;

	public const int ErrCodeDelegateMissionNotActivity = 4230;

	public const int ErrCodeDelegateMissionAlreadyUnlocked = 4231;

	public const int ErrCodeDelegateMissionNotMeetUnlockCondition = 4232;

	public const int ErrCodeDelegateMissionRandomEmpty = 4233;

	public const int ErrCodeRepeatSign = 4300;

	public const int ConfigRewardCountError = 4301;

	public const int ErrCodeCharacterStargazingInvalidParam = 4400;

	public const int ErrCodeCharacterStargazingStepUnlock = 4401;

	public const int ErrCodeCharacterStargazingStepMaxLevel = 4402;

	public const int ErrCodeCharacterAchievementNotReached = 4403;

	public const int ErrCodeCharacterAchievementReceivedAlready = 4404;

	public const int ErrCodeCharacterAchievementIdInvalid = 4405;

	public const int ErrCodeCharacterCollectionFailedLeading = 4406;

	public const int ErrCodeCharacterCollectionFailedAlready = 4407;

	public const int ErrCodeCharacterCollectionFailedRarity = 4408;

	public const int ErrCodeCharacterStargazingStepFootprintLess = 4409;

	public const int ErrCodeCharacterGetStargazingLevelRewradFailedAlready = 4410;

	public const int ErrCodeCharacterGetStargazingLevelRewradFailedLv = 4411;

	public const int ErrCodeCharacterGetStargazingLevelRewradFailedFootPrint = 4412;

	public const int ErrCodeCharacterBigStarStepMaxLevel = 4413;

	public const int ErrCodeCharacterFootprintNotEnough = 4414;

	public const int ErrCodeCharacterNotAllStargazingStepMaxLevel = 4415;

	public const int ErrCodeCharacterAchievementAlreadyComplete = 4416;

	public const int ErrCodeCharacterAchievementDontSupportTicket = 4417;

	public const int ErrCodeCharacterAchievementTicketNotEnough = 4418;

	public const int ArenaNotOpen = 4501;

	public const int ArenaVictoryRewardIndexError = 4502;

	public const int ArenaVictoryPointsRewardRepeatedlyGot = 4503;

	public const int ArenaVictoryPointsNotEnough = 4504;

	public const int BattleAttackIsFighting = 4505;

	public const int ArenaInSettleTime = 4506;

	public const int ArenaOpponentIndexOutOfRange = 4507;

	public const int ArenaAttackOpponentGetDefensiveTeamInfoFail = 4508;

	public const int ArenaRevengeCheat = 4509;

	public const int ArenaNotEnoughTicket = 4510;

	public const int ArenaBattleReportNotExist = 4511;

	public const int ArenaNotExistHostility = 4512;

	public const int ArenaRevengedOpponent = 4513;

	public const int ArenaIsNotFighting = 4514;

	public const int ArenaException = 4515;

	public const int BattleActionPositionIndexOutOfRange = 4516;

	public const int NoTimeNextFlush = 4517;

	public const int OpponentManualFlushNumsMax = 4518;

	public const int TicketBoughtTimesMax = 4519;

	public const int ArenaOpponentNoExist = 4520;

	public const int ArenaDontOwnBattleMap = 4521;

	public const int ArenaDefensiveCanNotNull = 4522;

	public const int ArenaCantSelectBattleMap = 4526;

	public const int ArenaDefendAchievementRewardIsReceived = 4527;

	public const int ArenaDefendAchievementIdNotExist = 4528;

	public const int ArenaDefendSuccessTimesNoEnough = 4529;

	public const int ArenaLevelError = 4530;

	public const int ArenaLevelNotEnough = 4531;

	public const int ArenaOwnedBattleMapId = 4532;

	public const int ArenaAttackerFlee = 4533;

	public const int ShareBattleRecordTimesUseUp = 4534;

	public const int ArenaNoDefendExp = 4535;

	public const int ArenaInSettleTimeNoRecord = 4536;

	public const int ArenaFlushOpponentFailed = 4537;

	public const int ArenaLevelRewardReceived = 4538;

	public const int ArenaSystemFindPlayerFailed = 4539;

	public const int ErrCodeArenaBattleInvalidMode = 4540;

	public const int ErrCodeArenaBattleTargetCannotSelf = 4541;

	public const int ErrCodeArenaBattleTargetNotInGuild = 4542;

	public const int ErrCodeArenaBattleInBusy = 4543;

	public const int ErrCodeArenaBattleAlreadyInTeam = 4544;

	public const int ErrCodeArenaBattleTargetNotAcceptInvitation = 4545;

	public const int ErrCodeArenaBattleTargetInBusy = 4546;

	public const int ErrCodeArenaBattleTargetNotOnline = 4547;

	public const int ErrCodeArenaBattleInviteOverdue = 4548;

	public const int ErrCodeArenaBattleAlreadyAccepted = 4549;

	public const int ErrCodeArenaBattleInBattle = 4550;

	public const int ErrCodeArenaInSeasonSettleTime = 4551;

	public const int ErrCodeArenaOpponentAlreadyRefreshed = 4552;

	public const int ErrCodeArenaDefendFormationCheckError = 4553;

	public const int ErrCodeDisablePeakArenaPractice = 4554;

	public const int ArenaSweepBattleReportNotToday = 4555;

	public const int ArenaSweepBattleReportInvalid = 4556;

	public const int ArenaSweepBattleReportNotWin = 4557;

	public const int ArenaSweepCountNotEnough = 4558;

	public const int ErrCodeArenaBattleArenaSceneIdNotExist = 4559;

	public const int ErrCodeMissionAcceptFailedCompletedAlready = 4600;

	public const int ErrCodeMissionAcceptFailedProcessing = 4601;

	public const int ErrCodeMissionConfigIdInvalid = 4603;

	public const int ErrCodeMissionAcceptCondUnSatisfied = 4604;

	public const int ErrCodeMissionNotCompleted = 4605;

	public const int ErrCodeNoviceMissionReceiveRewardFailedUnReached = 4606;

	public const int ErrCodeNoviceMissionReceiveRewardFailedReceived = 4607;

	public const int ErrCodeNoviceMissionEnd = 4608;

	public const int ErrCodeMissionNotFound = 4609;

	public const int ErrCodeNovicePtsNotEnough = 4610;

	public const int ErrCodeMissionAllConfirmNotSupport = 4611;

	public const int ErrCodeMissionLock = 4612;

	public const int ErrCodeMissionTimeLimit = 4613;

	public const int ErrCodeNoviceLevelMissionNotOpen = 4614;

	public const int ErrCodeNoviceLevelMissionNotCharged = 4615;

	public const int ErrCodeNoviceLevelMissionScoreNotEnough = 4616;

	public const int ErrCodeNoviceLevelMissionAlreadyGotScoreReward = 4617;

	public const int ErrCodeDailyMissionScoreNotEnough = 4618;

	public const int ErrCodeAlreadyGotDailyMissionScoreReward = 4619;

	public const int ErrCodeMissionInRewardLockTime = 4620;

	public const int ErrCodeStoreNotExist = 5000;

	public const int ErrCodeStoreItemNotExist = 5001;

	public const int ErrCodeStoreNotEnoughToPay = 5002;

	public const int ErrCodeStoreItemSellOut = 5003;

	public const int ErrCodeStoreManualRefreshNumLimit = 5004;

	public const int ErrCodeStoreItemIsLock = 5005;

	public const int ErrCodeStoreBuyItemCountInvalid = 5006;

	public const int ErrCodeStoreItemNotEnough = 5007;

	public const int ErrCodeStoreAutoOpenSelfSelectedBoxGoods = 5008;

	public const int ErrCodeStoreBuyPlayerMinLevel = 5009;

	public const int ErrCodeStoreNotOpen = 5010;

	public const int ErrCodeStoreClosed = 5011;

	public const int ErrCodeStoreSweepNotExist = 5012;

	public const int ErrCodeStoreActivityNotExist = 5013;

	public const int ErrCodeStoreDisable = 5014;

	public const int ErrCodeSecretsDailyCopyParamError = 5100;

	public const int ErrCodeSecretsDailyCopySweepTimesLess = 5101;

	public const int ErrCodeSecretsDailyCopySweepFailUnCompleted = 5102;

	public const int ErrCodeSecretsDailyCopyStartFailSectionNotOpen = 5103;

	public const int ErrCodeSecretsDailyCopyFinishBattleInvalid = 5104;

	public const int ErrCodeSecretsDailyCopyStartFailedEnergyLess = 5105;

	public const int ErrCodeSecretsDailyCopySweepFailNotSupport = 5106;

	public const int ErrCodeSecretsDailyCopyStartFailDayLimit = 5107;

	public const int ErrCodeSecretsDailyCopyStartFailedTicketLess = 5108;

	public const int ErrCodeSecretsDailyCopySweepFailNotSupportUseItem = 5109;

	public const int DontOwnRecipe = 5201;

	public const int WakanNotEnough = 5202;

	public const int DontSelectRecipe = 5203;

	public const int CantDecomposeZeroItems = 5204;

	public const int ItemCantDecompose = 5205;

	public const int SoulMaterialLessThanNeed = 5206;

	public const int SoulMaterialMoreThanNeed = 5207;

	public const int SoulMaterialTypeInvalid = 5208;

	public const int SoulMaterialLvInvalid = 5209;

	public const int SoulMaterialStatusInvalid = 5210;

	public const int SoulMaterialDuplicated = 5211;

	public const int SoulMaterialItemNotExist = 5212;

	public const int SoulStoneConfInfoNotExist = 5213;

	public const int SoulMaterialConfInfoInvalid = 5214;

	public const int SoulMaterialNotExist = 5215;

	public const int SoulMaterialInvalid = 5216;

	public const int SoulMaterialLockPropertyInvalid = 5217;

	public const int SoulRemakeResultNotExist = 5218;

	public const int WaitToSelectedSoulStoneNotExist = 5219;

	public const int SoulRedefineAlreadyLockedProperty = 5220;

	public const int SoulRedefineLockPropertyNotExist = 5221;

	public const int SoulRedefineLockPropertyAlreadyReachMaxValue = 5222;

	public const int SoulRedefineSoulStoneNotLockProperty = 52223;

	public const int SoulSuhunConsumeSoulCountInvalid = 5224;

	public const int SoulSuhunSelectedDuplicateSoul = 5225;

	public const int SoulSuhunLockedPropertyCountInvalid = 5226;

	public const int SoulSuhunLockedDuplicateProperty = 5227;

	public const int SoulSuhunSelectedSoulNotExist = 5228;

	public const int SoulSuhunSelectedSoulIsLocked = 5229;

	public const int SoulSuhunSelectedSoulLevelInvalid = 5230;

	public const int SoulSuhunSelectedSoulConfigNotFound = 5231;

	public const int SoulSuhunSelectedSoulTypeNotMatch = 5232;

	public const int SoulSuhunSelectedSoulRarityInvalid = 5233;

	public const int SoulSuhunLockedPropertyInvalid = 5234;

	public const int SoulSuhunMaterialsNotEnough = 5235;

	public const int ErrCodeTeamAlreadyNotExisted = 6000;

	public const int ErrCodeTeamNotMember = 6001;

	public const int ErrCodeTeamAlreadyInTeam = 6002;

	public const int ErrCodeTeamAlreadyFull = 6003;

	public const int ErrCodeTeamKickFailedLeader = 6004;

	public const int ErrCodeTeamKickFailedUserLeave = 6005;

	public const int ErrCodeTeamCreateFailedAlreadyCreate = 6008;

	public const int ErrCodeTeamInviteFailedNotTeam = 6009;

	public const int ErrCodeTeamInviteFailedNotLeader = 6010;

	public const int ErrCodeTeamInviteFailedFull = 6011;

	public const int ErrCodeTeamNonPublic = 6012;

	public const int ErrCodeTeamOperationLeaderOnly = 6013;

	public const int ErrCodeTeamInvalidParam = 6014;

	public const int ErrCodeTeamPositionNotMatch = 6015;

	public const int ErrCodeTeamSectionIdUnOpen = 6016;

	public const int ErrCodeTeamServerError = 6017;

	public const int ErrCodeNotInTeam = 6018;

	public const int ErrCodeInAutoMatchQueue = 6019;

	public const int ErrCodeNotInAutoMatchQueue = 6020;

	public const int ErrCodeTeamAuthoritySame = 6021;

	public const int ErrCodeTeamJoinFailedSettingLess = 6022;

	public const int ErrCodeTeamBattleMemberLess = 6024;

	public const int ErrCodeTeamInBattleReady = 6025;

	public const int ErrCodeTeamMemberNotReady = 6026;

	public const int ErrCodeTeamAlreadyInArenBattle = 6027;

	public const int ErrCodeTeamNotSupportPeakArenaPlus = 6028;

	public const int SurveyNonExists = 5301;

	public const int SurveyRepeatedOpen = 5302;

	public const int SurveyRepeatedGetReward = 5303;

	public const int SurveyNonOpen = 5304;

	public const int SurveyIsLocked = 5305;

	public const int CampStageIsPlayed = 5401;

	public const int CampDialogDontComplete = 5402;

	public const int CampCharDisappear = 5403;

	public const int CampDialogIsCompleted = 5404;

	public const int CampPlayerLevelMax = 5405;

	public const int ExpNotEnough = 5406;

	public const int CampDialogSelectIndexOutOfRange = 5407;

	public const int CampCharShowGroupInteractive = 5408;

	public const int CampGroupNoExist = 5409;

	public const int CampGroupNoComplete = 5410;

	public const int CampGroupRewardReceived = 5411;

	public const int CharInCampIdNoExist = 5412;

	public const int OperationInCampIdNoExist = 5413;

	public const int ActivityCampCollectionItemNotExist = 5414;

	public const int ActivityCampCollectionRewardReceived = 5415;

	public const int CampSelectIdInvalid = 5416;

	public const int CampMusicSelectInvalid = 5417;

	public const int ChangePlayerNameFail = 5500;

	public const int SetPlayerCompleteUserGuideFail = 5501;

	public const int SetGameFuncOpenFail = 5502;

	public const int KickPlayerFail = 5503;

	public const int AuthIdInvalid = 5504;

	public const int UserGuideStepIdInvalid = 5505;

	public const int GMSkinDeleteFailedPlayerCtxExists = 5506;

	public const int GMSkinDeleteFailedHeroOrSkinNotExist = 5507;

	public const int GMSkinDeleteFailedPlayerSummaryInfoNotExist = 5508;

	public const int GMPeakArenaUnbanFailedPlayerCtxExists = 5509;

	public const int GMPeakArenaUnbanFailedPlayerNotBan = 5510;

	public const int PlayerContextExist = 5511;

	public const int GMTCommandNotFound = 5512;

	public const int GMTCommandParamError = 5513;

	public const int GMDecreaseMoneyFailedCantModifyToMinus = 5516;

	public const int GMTPeakArenaSetPlayerScorePlayerNotExist = 5517;

	public const int BattleTypeInvalid = 5600;

	public const int BattleSceneInvalid = 5601;

	public const int ErrCodeDanmakuBattleTurnOutOfRange = 5602;

	public const int ErrCodeExchangeStoreItemNotEnough = 5603;

	public const int ErrorGuildNameDuplicate = 6101;

	public const int ErrorSaveGuild2DBFailed = 6102;

	public const int ErrorGuildParamInvalid = 6103;

	public const int ErrorGuildJoinGuildAlready = 6104;

	public const int ErrorGuildPlayerNotJoin = 6105;

	public const int ErrorGuildNotExisted = 6106;

	public const int ErrorGuildNameSensitive = 6107;

	public const int ErrorGuildCooperateDelegateMissionFailedNotExisted = 6108;

	public const int ErrorGuildCooperateDelegateMissionFailedCondLess = 6109;

	public const int ErrorGuildNotMember = 6110;

	public const int ErrorGuildAuthorityLess = 6111;

	public const int ErrorGuildApplyAlready = 6112;

	public const int ErrorGuildMembersFull = 6113;

	public const int ErrorGuildApplyFull = 6114;

	public const int ErrorGuildApplyExpired = 6115;

	public const int ErrorGuildApplyJoinAlready = 6116;

	public const int ErrorGuildApplyJoinCD = 6117;

	public const int ErrorGuildQuitFailedChairman = 6118;

	public const int ErrorGuildUnableKickOut = 6119;

	public const int ErrorGuildAlreadyViceChairman = 6120;

	public const int ErrorGuildNotViceChairman = 6121;

	public const int ErrorGuildViceChairmanCountLimit = 6122;

	public const int ErrorGuildAlreadyInDemiseProcess = 6123;

	public const int ErrorGuildNotInDemiseProcess = 6124;

	public const int ErrorGuildDemiseCD = 6125;

	public const int ErrorGuildAlreadyInImpeachProcess = 6126;

	public const int ErrorGuildImpeachCD = 6127;

	public const int ErrorGuildChairmanLogoutTime = 6128;

	public const int ErrorGuildOptionalMissionAlready = 6129;

	public const int ErrorGuildConfigError = 6130;

	public const int ErrorGuildMissionEffectiveTimeEnd = 6131;

	public const int ErrorGuildMissionEnd = 6132;

	public const int ErrorGuildExpeditionFightLess = 6133;

	public const int ErrorGuildExpeditionBossFailedAlreadyFight = 6134;

	public const int ErrorGuildAssistSharedMissionFailedOverdue = 6135;

	public const int ErrorGuildAssistSharedMissionFailedTimeLess = 6136;

	public const int ErrorGuildAssistCooperateMissionFailedTimeLess = 6137;

	public const int ErrorGuildAssistSharedMissionFailedSelfMission = 6138;

	public const int ErrorGuildMissionAcceptAlready = 6139;

	public const int ErrorGuildMissionAcceptTimeNotStart = 6140;

	public const int ErrorGuildOptionalMissionPickFailStarting = 6141;

	public const int ErrorGuildOptionalMissionPickFailPickAlready = 6142;

	public const int ErrorGuildAssistSharedMissionFailedAlready = 6143;

	public const int ErrorGuildAssistSharedMissionFailedFull = 6144;

	public const int ErrorGuildCooperateDelegateMissionFailedSelf = 6145;

	public const int ErrorGuildMissionNotCompleted = 6146;

	public const int ErrorGuildMissionGetRewardAlready = 6147;

	public const int ErrorGuildExpeditionFailedLevelLess = 6148;

	public const int ErrorGuildExpeditionFailedCountNotMatch = 6149;

	public const int ErrorGuildActivityEnd = 6150;

	public const int ErrorGuildExpeditionBossFailedNotStart = 6151;

	public const int ErrorGuildExpeditionBossFailedCompleted = 6152;

	public const int ErrorCrystalNotEnough = 6153;

	public const int ErrorGuildExpeditionBossRewardFailedNotStart = 6154;

	public const int ErrorGuildExpeditionBossRewardFailedNotJoin = 6155;

	public const int ErrorGuildExpeditionBossRewardFailedEnd = 6156;

	public const int ErrorGuildExpeditionBossRewardFailedAlready = 6157;

	public const int ErrorGuildMissionNotExisted = 6158;

	public const int ErrorGuildMissionExistedAlready = 6159;

	public const int ErrorGuildNameEmpty = 6160;

	public const int ErrorGuildNameLengthTooLong = 6161;

	public const int ErrorGuildAnnounceLengthTooLong = 6162;

	public const int ErrorGuildCancelCooperateMissionFailedAlreadyCooperate = 6163;

	public const int ErrorGuildCooperateDelegateMissionFailedSelfCooperate = 6164;

	public const int ErrorGuildNameSomeAsOld = 6165;

	public const int ErrorGuildIdInvalid = 6166;

	public const int ErrorAnnouncementSensitive = 6167;

	public const int ErrorAnnouncementEmpty = 6168;

	public const int ErrorGuildMissionGetRewardFailedJoinTooShort = 6169;

	public const int GuildCreateItemNotEnough = 6170;

	public const int ErrorGuildRecruitCountNotEnough = 6171;

	public const int ErrorGuildRecruitInCD = 6172;

	public const int ErrorGuildInviteExpired = 6173;

	public const int ErrorGuildInviteTargetAlreadyIn = 6174;

	public const int ErrorGuildInviteTargetFunctionNotOpen = 6175;

	public const int ErrorGuildInviteTargetHaveSameInvite = 6176;

	public const int ErrorGuildInviteTargetInGuildAlready = 6177;

	public const int ErrorGuildInviteTargetInGuildQuitCD = 6178;

	public const int ErrorGuildChangeNameNotOpen = 6179;

	public const int ErrorGuildDonateLeftTimesNotEnough = 6181;

	public const int ErrorGuildDonateParamError = 6182;

	public const int ErrorGuildDonateLevelFull = 6183;

	public const int ErrorGuildDonatePrequrestNotFilled = 6184;

	public const int ErrorGuildSetRecommendationNotManager = 6185;

	public const int ErrorGuildTalentRecommendationNotSet = 6186;

	public const int ErrorGuildTalentNewJoin = 6187;

	public const int ErrCodeRankingListQueryPeriodLimit = 6201;

	public const int ErrCodeRankingListQueryLevelLimit = 6202;

	public const int ErrCodeRankingListTypeError = 6203;

	public const int ErrCodeRankingListQueryUnknown = 6204;

	public const int ErrCodeRankingListQueryCharIdInvalid = 6205;

	public const int ErrCodeRankingListNotQuery = 6206;

	public const int ErrCodeCommentCharNumsMax = 6301;

	public const int ErrCodeCommentEntryHasLiked = 6302;

	public const int ErrCodeCommentBanned = 6303;

	public const int ErrCodeLikeCharCommentEntryNotExist = 6304;

	public const int ErrCodeCommentTypeInvalid = 6305;

	public const int ErrCodeHasNotCharacterSimpleInfo = 6306;

	public const int MountainIdNotExist = 6401;

	public const int MountainDifficultySelected = 6402;

	public const int MountainNodeTypeMismatch = 6403;

	public const int MountainShopItemIsBought = 6404;

	public const int SelectIndexNotExist = 6405;

	public const int MountainCharIsPrayed = 6406;

	public const int MountainCharIsDead = 6407;

	public const int MountainNodeSelected = 6408;

	public const int MountainCharIsNotDead = 6409;

	public const int MountainBossCanNotExtort = 6410;

	public const int MountainSeasonFinished = 6411;

	public const int MountainFunTypeNoImplement = 6412;

	public const int ErrCodeMountainBeforeSelectError = 6413;

	public const int MountainDifficultyNotSelected = 6414;

	public const int ErrCodeMountainCannotSweep = 6415;

	public const int ErrCodeCliqueMissionNotCompleted = 6500;

	public const int ErrCodeCliqueMissionNotAccept = 6501;

	public const int ErrCodeCliqueManualInvalid = 6502;

	public const int ErrCodeCliqueCharacterInvalid = 6503;

	public const int ErrCodeCliqueMissionInvalid = 6504;

	public const int ErrCodeTributeTimesMax = 6601;

	public const int ShrineStateNoReward = 6606;

	public const int ShrineStateNoDemand = 6607;

	public const int HalloweenGroupNotComplete = 6702;

	public const int HalloweenGroupRewardReceived = 6703;

	public const int HalloweenLevelIdNotExist = 6704;

	public const int ErrCodeInvalidPushType = 6802;

	public const int ErrCodeInvalidPushInfoInitParams = 6803;

	public const int ErrCodePushRepeatedGotReward = 6804;

	public const int ErrCodeOperationalActivityGainRewardFailedNotCompleted = 6900;

	public const int ErrCodeOperationalActivityGainRewardFailedAlready = 6901;

	public const int ErrCodeOperationalActivityInvalidActivityId = 6902;

	public const int ErrCodeOperationalActivityInvalidTimePeriond = 6903;

	public const int ErrCodeOperactionalActivityEndTimeOut = 6904;

	public const int ErrCodeOperactionalActivityExisted = 6905;

	public const int ErrCodeOperactionalActivityNotExisted = 6906;

	public const int ErrCodeOperationalActivityIsNotInOperation = 6907;

	public const int ErrCodeOperationalActivityIsAllDone = 6908;

	public const int ErrCodeOperationalActivityWeChatOfficialAccountsNotFollow = 6909;

	public const int ErrCodeOperationalActivityGiftCDKeyCheckError = 6910;

	public const int ErrCodeOperationalActivityGiftCDKeyExchangeError = 6911;

	public const int ErrCodeOperationalActivityMissionNotExists = 6912;

	public const int ErrCodeOperationalActivityMissionOpenCondCheckFail = 6913;

	public const int ErrCodeOperationalActivityPlatformLimit = 6914;

	public const int ErrCodeOperationalActivityNotStart = 6915;

	public const int ErrCodeOperationalActivityEnd = 6916;

	public const int ErrCodeOperationActivityLotteryTimesMax = 6917;

	public const int ErrCodeOperationActivityInitFailed = 6918;

	public const int ErrCodeShareOperationalActivityNotExists = 6919;

	public const int ErrCodeOperationalActivityNoSelf = 6920;

	public const int ErrCodeOperationalActivitySystemOperateFailedSelf = 6921;

	public const int ErrCodeRepeatRemoveSelfOperationalActivity = 6922;

	public const int ErrCodeBackFlowActivityDailyRewardError = 6923;

	public const int ErrCodeBackFlowActivityNotEnabled = 6924;

	public const int ErrCodeBackFlowActivityMissionRewardDissatisfied = 6925;

	public const int ErrCodeBackFlowActivityMissionRewardError = 6926;

	public const int ErrCodeOperactionalActivityTypeExisted = 6927;

	public const int ErrCodeOperationalActivityLockByGmt = 6928;

	public const int ErrCodeOmenSelectCardOperationalActivityAlreadyOpen = 6929;

	public const int ErrCodeOperationalActivityNotLockByGmt = 6930;

	public const int ErrCodeOperationalActivityAlreadyUnLock = 6931;

	public const int ErrCodeSpringFestivalAllRewardHasBeenCollection = 6932;

	public const int ErrCodeSpringFestivalFestiveValueNotEnough = 6933;

	public const int ErrCodeSpringFestivalFestiveLevelNotReachLimit = 6934;

	public const int ErrCodeSpringFestivalPrayerBoxWasRewarded = 6935;

	public const int ErrCodeSpringFestivalPrayerBoxMissionNumberNotEnough = 6936;

	public const int ErrCodeSpringFestivalLionDancePlayTimeReachLimit = 6937;

	public const int ErrCodeSpringFestivalLionDanceSongNotExist = 6938;

	public const int ErrCodeSpringFestivalLionDanceScoreInvalid = 6939;

	public const int ErrCodeSpringFestivalLionDanceSongNotUnlock = 6940;

	public const int ErrCodeSpringFestivalMakeMoneyPlayTimeReachLimit = 6941;

	public const int ErrCodeSpringFestivalMakeMoneyPlayMonsterConfNotExist = 6942;

	public const int ErrCodeSpringFestivalMakeMoneyPlayKillMonsterCountInvalid = 6943;

	public const int ErrCodeSpringFestivalMakeMoneyScoreInvalid = 6944;

	public const int ErrCodeSpringFestivalMakeMoneyKillMonsterCannotBeNegative = 6945;

	public const int ErrCodeEnchantmentScrollSelectTimesRewardReceived = 6946;

	public const int ErrCodeEnchantmentScrollSelectTimesNotEnough = 6947;

	public const int ErrCodeGuildConveneContributionRewardReceived = 6948;

	public const int ErrCodeGuildConveneGuildContributionNotEnough = 6949;

	public const int ErrCodeOperationalActivityNotInOpenTimeRange = 6950;

	public const int ErrCodeFreeTenSelectTimesMax = 6951;

	public const int ErrCodeFreeTenSelectActivityNotContainsCurPool = 6952;

	public const int ErrCodeFreeTenSelectAlreadyDrawed = 6953;

	public const int ErrCodeResidentOperationalActivityAlreadyOpen = 6954;

	public const int ErrCodeOperationalActivityNotOpen = 6955;

	public const int ErrCodeOperationalActivityIsNotResident = 6956;

	public const int ErrCodeOperationalActivityMissionRewardError = 6957;

	public const int ErrCodeOperationalActivityOpenDayNotReached = 6958;

	public const int ErrCodeOperationalActivityCharacterSkinReClaimGot = 6959;

	public const int ErrCodeOperationalActivityCharacterSkinInMail = 6960;

	public const int ErrCodeOperationalActivityCharacterSkinReClaimInBag = 6961;

	public const int ErrCodePictureAlbumInvalid = 7001;

	public const int ErrCodePictureAlbumLocked = 7002;

	public const int ErrCodeGiftStoreOrderRewardIdInvalid = 7101;

	public const int ErrCodeGiftStoreItemNotExist = 7102;

	public const int ErrCodeNotReachGoodsBuyingMinLevel = 7103;

	public const int ErrCodeGiftStoreItemIsSellOut = 7104;

	public const int ErrCodeGiftStoreItemIsOnBanBuyingPeriod = 7105;

	public const int ErrCodeGiftStoreRepeatedBuySevenDay = 7106;

	public const int ErrCodeGiftStoreItemNotOnSaleTime = 7107;

	public const int ErrCodeGiftStoreMonthCardDayOverflow = 7108;

	public const int ErrCodeGiftStoreAlreadyBuyOneDay = 7109;

	public const int ErrCodeGiftStoreAlreadyBuySevenDay = 7110;

	public const int ErrCodeGiftStoreBattlePassNotOpen = 7111;

	public const int ErrCodeGiftStoreNotBuyPreItem = 7112;

	public const int ErrCodeGiftStoreBoughtMutexItem = 7113;

	public const int ErrCodeGiftStoreFundNotOpen = 7114;

	public const int ErrCodeGiftStoreItemLocked = 7115;

	public const int ErrCodeGiftStoreCollectionParamInfoNotFound = 7116;

	public const int ErrCodeGiftStoreCollectionItemCustomParamsJsonInvalid = 7117;

	public const int ErrCodeGiftStoreCollectionItemCustomParamsValueInvalid = 7118;

	public const int ErrCodeGiftStoreCollectionItemCustomParamsCountInvalid = 7119;

	public const int ErrCodeGiftStoreAlreadyBuyRechargeSignGift = 7120;

	public const int ErrCodeGiftStoreNoviceLevelMissionNotOpen = 7121;

	public const int ErrCodeGiftStoreNoviceLevelMissionAlreadyBought = 7122;

	public const int ErrCodeGiftStoreItemCannotExchange = 7123;

	public const int ErrCodeGiftStoreItemRegisterIdNotMatch = 7124;

	public const int ErrCodeRechargeStoreItemNotExists = 7201;

	public const int ErrCodeRechargeStoreZiLongItemIdFormatError = 7202;

	public const int ErrCodeRechargeBenefitNotExists = 7203;

	public const int ErrCodeRechargeBenefitAlreadyGot = 7204;

	public const int UnrealSeaLevelNoExist = 7301;

	public const int UnrealSeaPreLevelNoCompleted = 7302;

	public const int UnrealSeaPreSectionNoCompleted = 7303;

	public const int UnrealSeaDialogSectionNoExist = 7304;

	public const int UnrealSeaStarRewardNoExist = 7305;

	public const int UnrealSeaStarCountNoEnough = 7306;

	public const int UnrealSeaRewardReceived = 7307;

	public const int UnrealSeaSectionNoExist = 7308;

	public const int UnrealSeaActivityNoExist = 7309;

	public const int ActivitySectionNotStart = 7310;

	public const int UnrealSeaFinished = 7311;

	public const int UnrealSeaLevelNotCompleted = 7312;

	public const int UnrealSeaLevelCannotSweep = 7313;

	public const int UnrealSeaSweepItemNotEnough = 7314;

	public const int UnrealSeaTreasureBoxSectionNoExist = 7315;

	public const int UnrealSeaNotSupportSectionType = 7316;

	public const int UnrealSeaLineSectonNotComplete = 7317;

	public const int UnrealSeaULRBoxNotValid = 7318;

	public const int UnrealSeaBattleULRBoxNotSupport = 7319;

	public const int UnrealSeaBattleTianDiCollectNotSupport = 7320;

	public const int UnrealSeaULRBoxStoryNotStart = 7321;

	public const int UnrealSeaAnniversaryNewsNotExist = 7322;

	public const int UnrealSeaAnniversaryNewsCompleted = 7323;

	public const int UnrealSeaAnniversaryNewsNotCompleted = 7324;

	public const int UnrealSeaAnniversaryActionNotExist = 7325;

	public const int UnrealSeaAnniversaryActionCompleted = 7326;

	public const int UnrealSeaAnniversaryNewsRewardGot = 7327;

	public const int ErrCodeResourceMonthCardNotExists = 7401;

	public const int ErrCodeResourceMonthCardTimeLimit = 7402;

	public const int ErrCodeVoucherNotExists = 7501;

	public const int ErrCodeVoucherListEmpty = 7502;

	public const int ErrCodeVoucherStoryTypeError = 7503;

	public const int ErrCodeVoucherApplyFailed = 7504;

	public const int MotseStoryBattleIsLocked = 7601;

	public const int MotseCoreUnitLocked = 7602;

	public const int MotseSkillUnitLocked = 7603;

	public const int MotseBossDailyChallengeTimesFull = 7604;

	public const int MotseScoreRewardIsReceived = 7605;

	public const int MotseScoreNotEnough4Reward = 7606;

	public const int MotseBossLocked = 7607;

	public const int ErrCodeChasmRewardIsReceivedAlready = 7800;

	public const int ErrCodeChasmNotBegin = 7801;

	public const int ErrCodeChasmEnd = 7802;

	public const int ErrCodeChasmRewardConditionNotSatisfy = 7803;

	public const int ErrCodeChasmGlobalEventNotComplete = 7804;

	public const int ErrCodeChasmInvalidId = 7805;

	public const int ErrCodeGmtStartChasmFailedInvalidTime = 7806;

	public const int ErrCodeGmtStartChasmFailedAlreadyRunning = 7807;

	public const int ErrCodeGmtChasmException = 7808;

	public const int ErrCodeGmtChasmNotSupport = 7809;

	public const int ErrCodeGmtDeleteChasmScheduleFailedNotExist = 7810;

	public const int ErrCodeGmtDeleteChasmScheduleFailedNotMatch = 7811;

	public const int ErrCodeGmtModifyChasmEndTimeFailedNotMatch = 7812;

	public const int ErrCodeOldRegionLevelIdNotExists = 7900;

	public const int ErrCodeOldRegionPreLevelNotPassed = 7901;

	public const int ErrCodeOldRegionLevelIdNonCopy = 7902;

	public const int ErrCodeOldRegionCopyIdNotExists = 7903;

	public const int ErrCodeOldRegionCopyTypeErr = 7904;

	public const int ErrCodeOldRegionCopyNotOpen = 7905;

	public const int ErrCodeOldRegionCopyNotInOpenTimeRange = 7906;

	public const int ErrCodeOldRegionSweepCopyBattleTypeInvalid = 7907;

	public const int ErrCodeOldRegionSweepHighestInfoNotExist = 7908;

	public const int ErrCodeOldRegionSweepHighestInfoSweepRewardNotExit = 7909;

	public const int BuddhaNoInOpenPeriod = 8001;

	public const int BuddhaSupportPointNoEnough = 8002;

	public const int BuddhaAffixNoNeedBuy = 8003;

	public const int BuddhaAffixIsBought = 8004;

	public const int BuddhaLevelNotOpen = 8005;

	public const int BuddhaIsEnd = 8006;

	public const int BuddhaMismatchWithCurDailyLevel = 8007;

	public const int BuddhaCanNotSelectThisAffix = 8008;

	public const int BuddhaAffixNoExist = 8009;

	public const int BuddhaDoNotOwnThisAffix = 8010;

	public const int BuddhaAffixNoUnlock = 8011;

	public const int BuddhaAffixIsNeedBuy = 8012;

	public const int BuddhaExistMutexAffix = 8013;

	public const int BuddhaCityIdNoExist = 8014;

	public const int BuddhaOurAffixCountIsMax = 8015;

	public const int BuddhaScoreNoEnough = 8016;

	public const int BuddhaLevelNotUnlock = 8017;

	public const int BuddhaLevelGroupNoExist = 8018;

	public const int BuddhaQuickChallengeCopyBattleTypeInvalid = 8019;

	public const int BuddhaQuickChallengeHighestInfoNotExist = 8020;

	public const int BuddhaQuickChallengeUpToDate = 8021;

	public const int BuddhaQuickChallengeLevelNotMatch = 8022;

	public const int BuddhaAffixDependNotMatch = 8023;

	public const int BuddhaLevelScoreNotReach = 8024;

	public const int ErrGuildBattleDuplicateCharacter = 8101;

	public const int ErrGuildBattleTooManyMercenary = 8102;

	public const int ErrGuildBattleTooManyMercenaryTeam = 8103;

	public const int ErrGuildBattleTeamColdState = 8104;

	public const int ErrorGuildBattleTeamNotExists = 8105;

	public const int ErrCodeCrossServiceServerError = 8111;

	public const int ErrorGuildBattleNotApplyTime = 8112;

	public const int ErrorGuildBattleNotApply = 8113;

	public const int ErrorGuildBattleAlreadyApply = 8114;

	public const int ErrorGuildBattleParamError = 8115;

	public const int ErrorGuildBattleAutoApplyAlreadySet = 8116;

	public const int ErrorGuildBattleGuildNotFind = 8117;

	public const int ErrorGuildBattleNotInBattle = 8118;

	public const int ErrorGuildBattleDataOutdated = 8119;

	public const int ErrorGuildBattleNotOpen = 8120;

	public const int ErrorGuildBattleNotStageDeploy = 8121;

	public const int ErrorGuildBattleInvalidDefFormation = 8122;

	public const int ErrorGuildBattleDefFormationIndexAlreadySet = 8123;

	public const int ErrorGuildBattleDefFormationInvalidIndex = 8124;

	public const int ErrorGuildBattleDefFormationNotSet = 8125;

	public const int ErrorGuildBattleDefFormationUserAlreadySet = 8126;

	public const int ErrorGuildBattleSetDefFormationIsNull = 8127;

	public const int ErrorGuildBattleDefFormationNotSetByMyself = 8128;

	public const int ErrorGuildBattleDefFormationActorCountNotMatch = 8129;

	public const int ErrorGuildBattleDefFormationInvalidActor = 8130;

	public const int ErrorGuildBattleNotStageBattle = 8131;

	public const int ErrorGuildBattleIndexAlreadyInBattle = 8132;

	public const int ErrorGuildBattleAttackDataNotMatch = 8133;

	public const int ErrorGuildBattleNullAttackBattleInfo = 8134;

	public const int ErrorGuildBattleInvalidAttackBattleInfo = 8135;

	public const int ErrorGuildBattleStageChangedSoon = 8136;

	public const int ErrorGuildBattleInvalidBattleInfo = 8137;

	public const int ErrorGuildBattleNullBattleRecord = 8138;

	public const int ErrorGuildBattleTeamInColdState = 8139;

	public const int ErrorGuildBattleAttackIdxMismatch = 8140;

	public const int ErrorGuildBattleGetRewardGuildNotApply = 8141;

	public const int ErrorGuildBattleGetRewardNotMeetCondition = 8142;

	public const int ErrorGuildBattleGetRewardConfigNotFind = 8143;

	public const int ErrorGuildBattleGetRewardGradeInvalid = 8144;

	public const int ErrorGuildBattleGetRewardGradeScoreInvalid = 8145;

	public const int ErrorGuildBattleNoLevel = 8151;

	public const int ErrorGuildBattleFormationWrong = 8152;

	public const int ErrorGuildBattleNullPveBattleInfo = 8153;

	public const int ErrorGuildBattleInvalidPveBattleInfo = 8154;

	public const int ErrorGuildBattleInvalidPveGlobalInfo = 8155;

	public const int ErrorGuildBattlePveLevelGroupIdError = 8156;

	public const int ErrorGuildBattlePveCannotFindUserLevel = 8157;

	public const int ErrorGuildBattlePveGeneratingHeroInfo = 8158;

	public const int ErrorGuildBattleNotOpenInCurrentStage = 8159;

	public const int ErrorGuildBattleReportNotFound = 8161;

	public const int ErrorGuildBattleReportTypeError = 8162;

	public const int ErrorGuildBattleReportIsOtherGuild = 8163;

	public const int ErrCodeGuildBattleAttackInstructionCannotSetSelfGuild = 8164;

	public const int ErrCodeGuildBattleAttackInstructionTargetGuildNotFound = 8165;

	public const int ErrCodeGuildBattlePveSweepLevelNotFinished = 8166;

	public const int ErrCodeGuildBattleSweepCountNotEnough = 8167;

	public const int ErrorGuildBattleCannotUrgeAttack = 8170;

	public const int ErrorGuildBattleAlreadyUrgeAttack = 8171;

	public const int ErrPeakFailToFindSeasonById = 8900;

	public const int ErrPeakWrongSeasonStartTime = 8901;

	public const int ErrPeakArenaFailToGetRelatedSetting = 8902;

	public const int ErrPeakArenaDissatisfyWeekFirstWinReward = 8903;

	public const int ErrPeakArenaDissatisfyGradeReward = 8904;

	public const int ErrPeakWrongPVPPlayerNumbers = 8905;

	public const int ErrPeakMatchingServerError = 8906;

	public const int ErrPeakMatchingTimeOut = 8907;

	public const int ErrPeakMatchingNotWaitingStatus = 8908;

	public const int ErrPeakMatchingAlreadyInMatchQueue = 8909;

	public const int ErrPeakMatchingUnknownBattleType = 8910;

	public const int ErrPeakGlobalSwitchClosed = 8911;

	public const int ErrPeakGlobalMatchingClosed = 8912;

	public const int ErrPeakPersonalMatchingBanned = 8913;

	public const int ErrPeakGlobalGradeRewardClaimClosed = 8914;

	public const int ErrPeakGlobalWeekFirstWinClosed = 8915;

	public const int ErrPeakGlobalLeaderBoardClosed = 8916;

	public const int ErrPeakGlobalBattleReportClosed = 8917;

	public const int ErrPeakNotInBattle = 8918;

	public const int ErrPeakTargetNotOnline = 8919;

	public const int ErrPeakExpressionNotExist = 8920;

	public const int ErrPeakPersonalNotInMatchingTimeSpan = 8921;

	public const int ErrPeakShareReportTargetNotExist = 8922;

	public const int ErrPreakArenaSeasonNotSarted = 8923;

	public const int ErrPeakArenaCannotSelectBox = 8924;

	public const int ErrPeakArenaDuplicateCharacter = 8925;

	public const int ErrPeakArenaTooManyMercenary = 8926;

	public const int ErrPeakArenaErrorTeamMemberCount = 8927;

	public const int ErrPeakArenaNoCharInPublicBox = 8928;

	public const int ErrPeakArenaNotFinishPlayerBox = 8929;

	public const int ErrPeakArenaNoBanPick = 8930;

	public const int ErrPeakArenaNoBanPickStage = 8931;

	public const int ErrPeakArenaBanPickIndex = 8932;

	public const int ErrPeakArenaBanPickOperator = 8933;

	public const int ErrPeakArenaBanPickType = 8934;

	public const int ErrPeakArenaBanPickCount = 8935;

	public const int ErrPeakArenaBanPickChar = 8936;

	public const int ErrPeakArenaAlreadyBan = 8937;

	public const int ErrPeakArenaAlreadyPick = 8938;

	public const int ErrPeakArenaBanPickSetFormation = 8939;

	public const int ErrPeakArenaBanPickRemoveFormation = 8940;

	public const int ErrPeakArenaPlayOffMatchupNotFound = 8941;

	public const int ErrPeakArenaPlayOffMatchupBattleNotFound = 8942;

	public const int ErrPeakArenaPlayOffBattleAlreadyStarted = 8943;

	public const int ErrPeakArenaPlayOffNotInitialized = 8944;

	public const int ErrPeakArenaPlayOffCannotCancelReady = 8945;

	public const int ErrPeakArenaInPlayOffFighting = 8946;

	public const int ErrPeakArenaLiveRoomNotExist = 8947;

	public const int ErrPeakArenaTargetNotFinishPlayerBox = 8948;

	public const int ErrPeakArenaLiveRoomNotStart = 8949;

	public const int ErrPeakArenaBattlePlayerBanned = 8950;

	public const int ErrPeakArenaHasWinner = 8951;

	public const int ErrPeakArenaHasNullPlayer = 8952;

	public const int ErrPeakArenaPlayerNotExistInMatch = 8953;

	public const int ErrPeakArenaNotBetTime = 8954;

	public const int ErrPeakArenaParticipantCannotBet = 8955;

	public const int ErrPeakArenaPlayOffNetworkError = 8956;

	public const int ErrPeakArenaJettonNumsInvalid = 8957;

	public const int ErrPeakArenaCannotBetOneMorePerson = 8958;

	public const int ErrPeakArenaDailyMaxBetNum = 8959;

	public const int ErrPeakArenaJettonNotEnough = 8960;

	public const int ErrPeakArenaJettonBoughtMax = 8961;

	public const int ErrPeakArenaNotBuyJettonTime = 8962;

	public const int PeakArenaIndexOutOfRange = 8963;

	public const int PeakArenaFlagNotSet = 8964;

	public const int ErrPeakArenaInPlayOffCannotUpdatePlayer = 8965;

	public const int ErrCodePeakArenaFlagInvalid = 8966;

	public const int ErrCodePeakArenaUseMaxProtectItem = 8967;

	public const int ErrCodePeakArenaCannotUseProtectItem = 8968;

	public const int ErrCodeExpressionNotSupport = 8969;

	public const int ErrCodePeakArenaInPlayOffPreMatch = 8970;

	public const int ErrCodePeakArenaPlusGradeNotReach = 8971;

	public const int ErrPeakArenaPlusNotFinishPlayerBox = 8972;

	public const int ErrArenaNotSupportPlus = 8973;

	public const int ErrCodePeakArenaBoxCharOrReInforceCantUse = 8974;

	public const int ErrCodePeakArenaTooManyPublicBoxPlayer = 8975;

	public const int ErrCodePeakArenaMultiplePoolNotOpen = 8976;

	public const int ErrCodePeakArenaMultipleGradeNotReach = 8977;

	public const int ErrCodePeakArenaNotFindCharEliteInfo = 8978;

	public const int ErrCodeGMTPeakArenaSetCharElitePointPlayerNotExist = 8979;

	public const int ErrCodePeakArenaBloodTitleUnlocked = 8980;

	public const int ErrCodePeakArenaElitePointNotEnough = 8981;

	public const int ErrCodePeakArenaAchieveTagNotUnlock = 8982;

	public const int ErrCodePeakArenaPlusNotOpen = 8983;

	public const int ErrCodePeakArenaOldWorldNotOpen = 8984;

	public const int ErrCodePeakArenaOldWorldGradeNotReach = 8985;

	public const int ErrPeakArenaOldWorldNotFinishPlayerBox = 8986;

	public const int ErrPeakArenaOldWorldInvalidHero = 8987;

	public const int ErrCodeTeamNotSupportPeakArenaOldWorld = 8988;

	public const int ErrCodePeakArenaOldWorldMustHaveMiniChars = 8989;

	public const int SoulPlanNotExist = 9001;

	public const int SoulPlanCountIsMax = 9002;

	public const int SoulPlanTopStateNoChange = 9003;

	public const int SoulPlanInfoNoChange = 9004;

	public const int SoulPlanSoulTypeConflict = 9005;

	public const int SoulPlanAlreadyHas = 9006;

	public const int SoulPlanNameEmpty = 9007;

	public const int SoulPlanNameInvalid = 9008;

	public const int SoulPlanNameLengthUpperLimit = 9009;

	public const int SoulPlanSoulEmpty = 9010;

	public const int SoulFilterPlanNameCannotEmpty = 9011;

	public const int SoulFilterPlanNameTooLong = 9012;

	public const int SoulFilterPlanNameSensitive = 9013;

	public const int SoulFilterPlanNotFound = 9014;

	public const int SoulFilterPlanNameNotChange = 9015;

	public const int SoulFilterPlanIsFull = 9016;

	public const int SoulFilterPlanNameIdIsInvalid = 9017;

	public const int SoulFilterPlanFilterInfosInvalid = 9018;

	public const int SoulFilterPlanCannotEmpty = 9019;

	public const int SoulFilterPlanCannotExportEmptyList = 9020;

	public const int SoulFilterPlanExportFailure = 9021;

	public const int SoulFilterPlanExportKeyCannotEmpty = 9022;

	public const int SoulFilterPlanExportContentNotFound = 9023;

	public const int SoulFilterPlanExportContentDecompressFailure = 9024;

	public const int SoulFilterPlanImportCannotEmpty = 9025;

	public const int SoulFilterPlanImportTooMany = 9026;

	public const int SoulFilterPlanExportTooMany = 9027;

	public const int ShilipoGameEnemyNotExists = 9101;

	public const int ShilipoGameEnemyKillCountErr = 9102;

	public const int ShilipoGamePlayCountNotEnough = 9103;

	public const int ShilipoGameEnemyKillCountLimit = 9104;

	public const int ShilipoGameUpgradeLimit = 9105;

	public const int ShilipoGameInstanceIdErr = 9106;

	public const int BossChallengeLevelNotExists = 9201;

	public const int BossChallengeEntryNotExists = 9202;

	public const int BossChallengeNotOpenTime = 9203;

	public const int BossChallengeNodeNotExists = 9204;

	public const int DiceNotEnoughRound = 9301;

	public const int DiceNoRoundReward = 9302;

	public const int DiceClaimedRoundReward = 9303;

	public const int DiceRollDailyMaxCount = 9304;

	public const int BattlePassOperationalActivityNotInRewardTime = 9401;

	public const int BattlePassBuyLevelLessThanCurrLevel = 9402;

	public const int BattlePassBuyLevelLimit = 9403;

	public const int BattlePassNoReward = 9404;

	public const int BattlePassBuyLevelCalculateCostErr = 9405;

	public const int BattlePassNotStart = 9406;

	public const int TreasureCardIdNotExist = 10000;

	public const int TreasureCardLocked = 10001;

	public const int TreasureCardReceiveCountLimit = 10002;

	public const int ErrCodeStartTowerGameFailedSameTowerExisted = 10003;

	public const int ErrCodeClimbTowerConfigError = 10004;

	public const int ErrCodeClimbTowerNotExistGame = 10005;

	public const int ErrCodeEnterTowerWayPointFailedNotLinked = 10006;

	public const int ErrCodeEnterTowerWayPointFailedEventNotCompleted = 10007;

	public const int ErrCodeClimbTowerEventNotMatch = 10008;

	public const int ErrCodeClimbTowerEventCompletedAlready = 10010;

	public const int ErrCodeClimbTowerStartBattleFailedEnergyLess = 10011;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedInvalidStem = 10012;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedStackLimit = 10013;

	public const int ErrCodeClimbTowerTreasureCardlock = 10014;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedBuyAlready = 10015;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedMoneyLess = 10016;

	public const int ErrCodeClimbTowerChooseTreasureCardFailedNotChoice = 10017;

	public const int ErrCodeClimbTowerChooseOptionFailedCurrencyLess = 10018;

	public const int ErrCodeEnterTowerWayPointFailedNotStartPoint = 10019;

	public const int ErrCodeClimbTowerNotOpen = 10020;

	public const int ErrCodeEnterTowerWayPointFailedNotHaveTreasureCard = 10021;

	public const int ErrCodeEnterTowerWayPointFailedCurrencyNotSatisify = 10022;

	public const int ErrCodeEnterTowerWayPointFailedSpecialEventNotCompleted = 10023;

	public const int ErrCodeClimbTowerFormationCharIdInvalid = 10024;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedNotFormationChard = 10025;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedNotHaveSkill = 10026;

	public const int ErrCodeClimbTowerClimbTowerBuyTreasureCardFailedNotHavePassiveSkill = 10027;

	public const int ErrCodeClimbTowerChooseOptionFailedNoDeadCharId = 10028;

	public const int ErrCodeClimbTowerReviveCharacterFailedNoDeadCharId = 10029;

	public const int ErrCodeClimbTowerChallengeCountLess = 10030;

	public const int ErrCodeClimbTowerDifficultyLocked = 10050;

	public const int ErrCodeClimbTowerUsedTalentPointsNotEnough = 10051;

	public const int ErrCodeClimbTowerPreTalentLocked = 10052;

	public const int ErrCodeClimbTowerTalentPointsNotEnough = 10053;

	public const int ErrCodeClimbTowerTalentUnlocked = 10054;

	public const int ErrCodeClimbTowerLimitatorNotOpen = 10055;

	public const int ErrCodeClimbTowerUsedLimitatorsTooMany = 10056;

	public const int ErrCodeClimbTowerUsedDuplicateLimitators = 10057;

	public const int ErrCodeClimbTowerCannotUsedLimitators = 10058;

	public const int ErrCodeClimbTowerChoosePreEventNotCompleted = 10059;

	public const int ErrCodeClimbTowerActorIsLocked = 10060;

	public const int ErrCodeClimbTowerTreasureCardDropRefreshCountLess = 10061;

	public const int ErrCodeClimbTowerTreasureCardDropRefreshMoneyLess = 10062;

	public const int ErrCodeJiuruTowerParamError = 10040;

	public const int ErrCodeJiuruTowerTypeNotOpenToday = 10041;

	public const int ErrCodeJiuruTowerTimesNotEnough = 10042;

	public const int ErrCodeJiuruTowerLocked = 10043;

	public const int ErrCodeJiuruTowerFinishBattleInvalid = 10045;

	public const int ErrCodeJiuruTowerResetSubLevelIdInvalid = 10046;

	public const int ErrCodeDivineWeaponCharacterFuncIsLocked = 10300;

	public const int ErrCodeDivineWeaponAchievementsNotCompleted = 10301;

	public const int ErrCodeDivineWeaponPreEnhanceNotComplete = 10302;

	public const int ErrCodeDivineWeaponEnhanceUnitMax = 10303;

	public const int ErrCodeDivineWeaponEnhanceUnitInfoNotFound = 10304;

	public const int ErrCodeDivineWeaponEnhanceMaterialNotEnough = 10305;

	public const int ErrCodeDivineWeaponEnhanceWeaponGradeError = 10306;

	public const int ErrCodeDivineWeaponAchievementIsCompleted = 10307;

	public const int ErrCodeDivineWeaponPreAchievementNotCompleted = 10308;

	public const int ErrCodeDivineWeaponAchievementIdError = 10309;

	public const int ErrCodeStarCrystalCharacterFuncIsLocked = 10400;

	public const int ErrCodeStarCrystalCondenseShouldDropFirst = 10401;

	public const int ErrCodeStarCrystalSlotIsLock = 10402;

	public const int ErrCodeStarCrystalCondenseMaterialNotEnough = 10403;

	public const int ErrCodeCrossServerError = 10500;

	public const int ErrCodeBattleReportWallBattleNotFound = 10501;

	public const int ErrCodeBattleReportWallAddFailedNotFound = 10502;

	public const int ErrCodeBattleReportIdInvalid = 10504;

	public const int ErrCodeBattleReportWallCountLimit = 10505;

	public const int ErrCodeBattleReportWallBattleBattleReportLiked = 10506;

	public const int ErrCodeBattleReportWallBattleBattleReportUnliked = 10507;

	public const int PlayerLostRewardRetrievalInvalid = 10563;

	public const int PlayerLostRewardRetrievalRepeat = 10564;

	public const int ErrCodeFundUnknownRewardId = 10600;

	public const int ErrCodeFundNoOpenFundId = 10601;

	public const int ErrCodeFundNotActiveFundId = 10602;

	public const int ErrCodeFundAlreadyGotRewardId = 10603;

	public const int ErrCodeFundSignDayCountLess = 10604;

	public const int ErrCodeBuildingNotExist = 10700;

	public const int ErrCodeBuildingTypeInvalid = 10701;

	public const int ErrCodeBuildingInLevelUp = 10702;

	public const int ErrCodeBuildingLevelIsMax = 10703;

	public const int ErrCodeBuildingUpgradeConditionsNotMatch = 10704;

	public const int ErrCodeBuildingUpgradeMaterialsNotEnough = 10705;

	public const int ErrCodeBuildingNotInLevelUp = 10706;

	public const int ErrCodeBuildingLevelUpEndTimeNotUp = 10707;

	public const int ErrCodeNeedOtherBuildingLevelNotReady = 10708;

	public const int ErrCodeBuildingUpgradeIsCompleted = 10709;

	public const int ErrCodeStoreItemUnlockTypeInvalid = 10710;

	public const int ErrCodeStoreLevelLowThanNeed = 10711;

	public const int ErrCodeFlowerPoolNodeAlreadyUnlock = 10720;

	public const int ErrCodeFlowerPoolUnlockMaterialNotEnough = 10721;

	public const int ErrCodeFlowerPoolUnlockQueueWasFull = 10722;

	public const int ErrCodeFlowerPoolUnlockNodeNeedPreNodeNotUnlock = 10723;

	public const int ErrCodeFlowerPoolAnyNodeInProcessingUnlockStatus = 10724;

	public const int ErrCodeFlowerPoolCancelUnlockNodeNotMath = 10725;

	public const int ErrCodeFlowerPoolNodeNotUnlock = 10726;

	public const int ErrCodeFoodNotUnlock = 10730;

	public const int ErrCodeFoodQualityNotExist = 10731;

	public const int ErrCodeSpecialFoodNotExist = 10732;

	public const int ErrCodeFoodMaterialsNotEnough = 10733;

	public const int ErrCodeFoodChangKnackValInvalid = 10734;

	public const int ErrCodeFoodCountInvalid = 10735;

	public const int ErrCodeFoodCannotAutoCook = 10736;

	public const int ErrCodeCookingSeasoningNotExist = 10737;

	public const int ErrCodeSeasoningNotUnlock = 10738;

	public const int ErrCodeHomeCookingDelicousDailyLimit = 10739;

	public const int ErrCodeHomePlantLandIsLock = 10740;

	public const int ErrCodeHomePlantLandInPlanting = 10741;

	public const int ErrCodeHomePlantSeedInvalid = 10742;

	public const int ErrCodeHomePlantSeedIsLock = 10743;

	public const int ErrCodeHomePlantNotFindPlantInfo = 10744;

	public const int ErrCodeHomePlantSeedNotRipen = 10745;

	public const int ErrCodeHomePlantSeedNotEnough = 10746;

	public const int ErrCodeHomePlantSeedEventNotFound = 10747;

	public const int ErrCodeHomePlantSeedEventExpire = 10748;

	public const int ErrCodeHomePlantSeedEventIsCompleted = 10749;

	public const int ErrCodeHomePlantSeedNotHasCompleted = 10750;

	public const int ErrCodeHomePlantBatchCompleteFuncLocked = 10751;

	public const int ErrCodeHomePlantBatchPlantFuncLocked = 10752;

	public const int ErrCodeHomePlantBatchPlantLandNotEnougt = 10753;

	public const int ErrCodeHomeScenePutOffFailedPosEmpty = 10800;

	public const int ErrCodeHomeScenePutOnFailedObjectNotOwn = 10801;

	public const int ErrCodeHomeScenePutOnFailedObjectAlreadyOn = 10802;

	public const int ErrCodeHomeScenePutOnFailedObjectNotSupport = 10803;

	public const int ErrCodeHomeScenePutOnFailedObjectNotMatch = 10804;

	public const int ErrCodeHomeScenePutOnFailedConfigError = 10805;

	public const int ErrCodeHomeScenePutOnFailedSkinHasOne = 10806;

	public const int ErrCodeHomeScenePutOnFailedSkinCharHasOne = 10807;

	public const int ErrCodeGetHomeSceneObjectGiftFailedHasNotGift = 10808;

	public const int ErrCodeHomeSceneObjectHasGiftNotSuppert = 10809;

	public const int ErrCodeHomeScenePutOnFailedSkinPosHasOne = 10810;

	public const int ErrCodeHomeBgmSongNotUnlock = 10820;

	public const int ErrCodeHomeMusicGameSongNotUnlock = 10821;

	public const int ErrCodeHomeMusicGameSongScoreInvalid = 10822;

	public const int ErrCodeHomeTravelCityIsLcok = 10840;

	public const int ErrCodeHomeTravelCityAlreadyExistTravel = 10841;

	public const int ErrCodeHomeTravelCharacterError = 10842;

	public const int ErrCodeHomeTravelCharacterIsInTravel = 10843;

	public const int ErrCodeHomeTravelFoodNotEnough = 10844;

	public const int ErrCodeHomeTravelInfoNotFind = 10845;

	public const int ErrCodeHomeTravelTimeNotEnd = 10846;

	public const int ErrCodeHomeTravelNoteIdInvalid = 10847;

	public const int ErrCodeHomeTravelNoteNotFullCollection = 10848;

	public const int ErrCodeHomeTravelNoteFullCollectionRewardAlreadyReceive = 10849;

	public const int ErrCodeHomeTravelCityLevelNotEnough = 10850;

	public const int ErrCodeHomeTravelCharacterTotalCountMax = 10851;

	public const int ErrCodeHomeTravelNoteAchievementIdInvalid = 10852;

	public const int ErrCodeHomeTravelNoteAchievementAlreadyReceived = 10853;

	public const int ErrCodeHomeTravelNoteAchievementNotComplete = 10854;

	public const int ErrCodeHomeTravelTeamCharacterCountLimitError = 10855;

	public const int ErrCodeHomeTravelFoodCountError = 10856;

	public const int ErrCodeHomeTravelFoodIdError = 10857;

	public const int ErrCodeHomeTravelFoodBagItemNotEnough = 10858;

	public const int ErrCodeHomeCharacterDailyMissionIdInvalid = 10880;

	public const int ErrCodeHomeCharacterDailyMissionCountLimit = 10881;

	public const int ErrCodeHomeGiftIdInvaild = 10882;

	public const int ErrCodeHomeCharacterReceiveGiftCountLimit = 10883;

	public const int ErrCodeHomeCharacterLevelRewardNothing = 10884;

	public const int ErrCodeHomeRecoverItemCharacterMissionNotMatch = 10885;

	public const int ErrCodeHomeCharacterReceiveGiftLevelMax = 10886;

	public const int ErrCodeBaoQingTianCaseNotFound = 11000;

	public const int ErrCodeBaoQingTianQuestionLocked = 11001;

	public const int ErrCodeBaoQingTianQuestionIsCompleted = 11002;

	public const int ErrCodeBaoQingTianQuestionIdInvalid = 11003;

	public const int ErrCodeBaoQingTianQuestionAnswerError = 11004;

	public const int ErrCodeBaoQingTianQuestionClueLocked = 11005;

	public const int ErrCodeBaoQingTianQuestionNotCompleted = 11006;

	public const int ErrCodeBaoQingTianCaseNotCompleted = 11007;

	public const int ErrCodeBaoQingTianBookDialogueIdInvalid = 11008;

	public const int ErrCodeInnerForceRefinedInfoAlreadyExists = 11100;

	public const int ErrCodeInnerPowerMainBranchGradeNotMax = 11101;

	public const int ErrCodeInnerForceRefinedAllPropertiesMax = 11102;

	public const int ErrCodeInnerForceRefinedInfoNotExists = 11103;

	public const int ErrCodeInnerForceRefinedSlotNotExists = 11104;

	public const int ErrCodeInnerForceRefinedUnitAlreadyLight = 11105;

	public const int ErrCodeInnerForceRefinedPreUnitNotLight = 11106;

	public const int ErrCodeInnerForceRefinedBrotherUnitAlreadyLight = 11107;

	public const int ErrCodeInnerForceRefinedIsCompleted = 11108;

	public const int ErrCodeInnerForceArcaneSkillInvalid = 11109;

	public const int ErrCodeInnerForceArcaneSkillNotBelongToActor = 11110;

	public const int ErrCodeInnerForceArcaneSkillAlreadyLearned = 11111;

	public const int ErrCodeInnerForceArcaneSkillPreSkillNotLearned = 11112;

	public const int ErrCodeInnerForcePointNotEnough = 11113;

	public const int SelectedArcaneSkillBaseSkillSelected = 11114;

	public const int SelectedArcaneSkillOtherArcaneSkillSelected = 11115;

	public const int SelectedSkillArcaneSkillSelected = 11116;

	public const int ErrCodeInnerForcePropertiesNotEnough = 11117;

	public const int ErrCodeInnerForceNotOpen = 11118;

	public const int ErrCodeOneClickInnerForceRefinedMaxCountExceeded = 11119;

	public const int ErrCodeOneClickInnerForceRefinedNeedHeroCount = 11120;

	public const int ErrCodeRaffleMachineConfNotExist = 11300;

	public const int ErrCodeRaffleMachineNotExist = 11301;

	public const int ErrCodeRafflePrizePoolNotOpen = 11302;

	public const int ErrCodeRafflePinBallMachineSwitchPoolCondNotSatify = 11303;

	public const int ErrCodeRaffleDrawCountInvalid = 11304;

	public const int ErrCodeRaffleLeftCountNotEnough = 11305;

	public const int ErrCodePrizePoolNotUnlock = 11306;

	public const int BossChallengeExLevelNotExists = 12000;

	public const int BossChallengeExEntryNotExists = 12001;

	public const int BossChallengeExNotOpenTime = 12002;

	public const int BossChallengeExNotClearPreDifficultyLevel = 12003;

	public const int BossChallengeExLevelNotCleared = 12004;

	public const int BossChallengeExRankResultNotFound = 12005;

	public const int BossChallengeExChallengeNotClearPreLevel = 12006;

	public const int BossChallengeExLevelNotSweep = 12007;

	public const int BossChallengeExLevelNotClear = 12008;

	public const int BossChallengeExSweepTimesNotEnough = 12009;

	public const int BossChallengeExNotSupportFormation = 12010;

	public const int BossChallengeExPassCantFormation = 12011;

	public const int BossChallengeExCharUnableBattle = 12012;

	public const int BossChallengeExCharAlreadyFormation = 12013;

	public const int BossChallengeExCharOutFormationMax = 12014;

	public const int BossChallengeExCharDontFormation = 12015;

	public const int ErrCodeGlobalMissionNotExisted = 12100;

	public const int ErrCodeGlobalMissionAddProgressInvalidProgress = 12101;

	public const int ErrCodeCliqueTypeNotExist = 12200;

	public const int ErrCodeCliqueLevelNotFirstPass = 12201;

	public const int ErrCodeCliqueChallengeSweepTimesDailyLimit = 12202;

	public const int ErrCodeCliqueChallengeLevelConfigNotExists = 12203;

	public const int ErrCodeCliqueChallengeNotBattleLevel = 12204;

	public const int ErrCodeCliqueChallengeLevelMismatch = 12205;

	public const int ErrCodeCliqueChallengeConditionNotMatch = 12206;

	public const int ErrCodeCliqueChallengeNotEnoughChallengeTimes = 12207;

	public const int ErrCodeCliqueChallengeNotEventLevel = 12208;

	public const int ErrCodeCliqueChallengeCharacterOccupied = 12209;

	public const int ErrCodeCliqueChallengeCliqueTypeNotMatch = 12210;

	public const int ErrCodeCliqueChallengeNoLevelComplete = 12211;

	public const int ErrCodeCliqueChallengeLevelNotComplete = 12212;

	public const int ErrCodeCliqueChallengeCompleteEventCannotBeUncompleted = 12213;

	public const int CliqueChallengeEventCompleteTypeNotSupport = 12214;

	public const int ErrCodeCliqueChallengeNotEnoughEventEditTimes = 12215;

	public const int ErrCodeCliqueChallengeEventCompleteCharCountNotMatch = 12216;

	public const int ErrCodeCliqueChallengeEventCompleteGenusCountNotMatch = 12217;

	public const int ErrCodeCliqueChallengeEventCompleteRarityCountNotMatch = 12218;

	public const int ErrCodeCliqueChallengeEventNotExists = 12219;

	public const int ErrCodeCliqueChallengeEventNotComplete = 12220;

	public const int ErrCodeCliqueChallengeNotEnoughStar = 12221;

	public const int ErrCodeCliqueChallengeEventIsNull = 12222;

	public const int ErrCodeCliqueChallengeEventFormationCountNotMatch = 12223;

	public const int ErrCodeCliqueChallengeCompletedCondCharGenusMatch = 12224;

	public const int ErrCodeCliqueChallengeChallengeModeLocked = 12225;

	public const int ErrCodeCliqueChallengeEventIsCompleteNotMatch = 12226;

	public const int ErrCodeCliqueChallengeRankResultNotFound = 12227;

	public const int CliqueChallengeEventCharacterCountNotMatch = 12228;

	public const int ErrCodeCliqueChallengeEventCompleteGenderNotMatch = 12229;

	public const int ErrCodeCliqueChallengeAddSweepTimeInvalid = 12230;

	public const int ErrCodeCliqueChallengeCollectTimesDailyLimit = 12231;

	public const int ErrCodeCliqueChallengeCollectInvalidMaterialIndex = 12232;

	public const int ErrCodeCliqueChallengeLevelNotOpen = 12233;

	public const int ErrCodeCliqueChallengeAddCollectTimeInvalid = 12234;

	public const int ErrCodeCliqueChallengeCliqueTypeErr = 12235;

	public const int ErrCodeCliqueChallengeSMatchCurNotExist = 12236;

	public const int ErrCodeCliqueChallengeSMatchRacingRewardAlreadyGet = 12237;

	public const int ErrCodeCliqueChallengeSMatchRacingRewardNotEnoughUser = 12238;

	public const int ErrCodeCliqueChallengeSMatchChallengeRewardNotEnoughArch = 12239;

	public const int ErrCodeCliqueChallengeSMatchChallengeRewardAlreadyGet = 12240;

	public const int ErrCodeCliqueChallengeSMatchChallengeNotInRange = 12241;

	public const int ErrCodeCliqueChallengeSMatchChallengeCurNotExist = 12242;

	public const int ErrCodeCliqueChallengeSMatchRacingTaskRewardAlreadyGet = 12243;

	public const int ErrCodeCliqueChallengeSMatchNotActive = 12244;

	public const int ErrCodeAbysslChallengeLevelNotOpen = 12300;

	public const int ErrCodeAbysslChallengeLevelNotSupportSweep = 12301;

	public const int ErrCodeAbysslChallengeLevelSweepLess = 12302;

	public const int ErrCodeAbysslChallengeLevelSweepStageLess = 12303;

	public const int ErrCodeAbysslChallengeUseItemAddSweepOverflow = 12304;

	public const int ErrCodeAbysslChallengeRankQueryFailedNotExisted = 12305;

	public const int ErrCodeAbysslChallengeConditionStageLess = 12306;

	public const int ErrCodeAbysslChallengeLevelIdInvalid = 12307;

	public const int ErrCodeAbysslChallengeSetLevelTimeInvalid = 12308;

	public const int ErrCodeAbysslChallengeSetLevelAffixInvalid = 12309;

	public const int ErrCodeAbysslChallengeNormalDamageLess = 12310;

	public const int ErrCodeRechargeSignOperationalActivityNotSign = 12351;

	public const int ErrCodeRechargeSignOperationalActivityAlreadyGetRewards = 12352;

	public const int ErrCodeRechargeSignOperationalActivityGiftNotBuy = 12353;

	public const int ErrCodeSwordCompetitionNoConfig = 12400;

	public const int ErrCodeSwordCompetitionNoChapter = 12401;

	public const int ErrCodeSwordCompetitionChapterLocked = 12402;

	public const int ErrCodeSwordCompetitionPrePointNotCompleted = 12403;

	public const int ErrCodeSwordCompetitionErrBattleScene = 12404;

	public const int ErrCodeSwordCompetitionPointNotCompleted = 12405;

	public const int JewelryPlanNotExist = 12501;

	public const int JewelryPlanCountIsMax = 12502;

	public const int JewelryPlanInfoNoChange = 12504;

	public const int JewelryPlanJewelryTypeConflict = 12505;

	public const int JewelryPlanAlreadyHas = 12506;

	public const int JewelryPlanNameEmpty = 12507;

	public const int JewelryPlanNameInvalid = 12508;

	public const int JewelryPlanNameLengthUpperLimit = 12509;

	public const int JewelryPlanHasBeenApplyed = 12510;

	public const int ErrCodeTianDiZhanJiInvalidLevelId = 12600;

	public const int ErrCodeTianDiZhanJiNotRepeatedLevel = 12601;

	public const int ErrCodeTianDiZhanJiInvalidBattleSceneLevel = 12602;

	public const int ErrCodeTianDiZhanJiNotClearedLevel = 12603;

	public const int ErrCodeTianDiZhanJiNotSweepLevel = 12604;

	public const int ErrCodeTianDiZhanJiPreLevelNotCleared = 12605;

	public const int ErrCodeTianDiZhanJiNoEntryInfo = 12606;

	public const int ErrCodeTianDiZhanJiPickAffixIdsNotUniq = 12607;

	public const int ErrCodeTianDiZhanJiPickInvalidAffixId = 12608;

	public const int ErrCodeTianDiZhanJiNotClearedEndDramaLevel = 12609;

	public const int ErrCodeTearlessGateAlreadyInGame = 12700;

	public const int ErrCodeTearlessGateInvalidGrid = 12701;

	public const int ErrCodeTearlessGateGridAlreadyReveal = 12702;

	public const int ErrCodeTearlessGateGridNotReveal = 12703;

	public const int ErrCodeTearlessGateGridNoAdjacentReveal = 12704;

	public const int ErrCodeTearlessGateGridHasAdjacentUncompleteBattleGrid = 12705;

	public const int ErrCodeTearlessGateGridEventAlreadyComplete = 12706;

	public const int ErrCodeTearlessGateConfigNotFind = 12707;

	public const int ErrCodeTearlessGateInvalidParam = 12708;

	public const int ErrCodeTearlessGateNotInGame = 12709;

	public const int ErrCodeTearlessGateNotBattleGrid = 12710;

	public const int ErrCodeTearlessGateItemNotEnough = 12711;

	public const int ErrCodeTearlessGateTargetIsDead = 12712;

	public const int ErrCodeTearlessGateUsedBattleActiveItemsRepeated = 12713;

	public const int ErrCodeTearlessGateUsedBattleActiveItemIdInvalid = 12714;

	public const int ErrCodeTearlessGateUsedBattleActiveItemNotEnough = 12715;

	public const int ErrCodeTearlessGateTargetBanBattle = 12716;

	public const int ErrCodeTearlessGateEventNotComplete = 12720;

	public const int ErrCodeTearlessGateEventCannotAutoComplete = 12721;

	public const int ErrCodeTearlessGateInvalidGridState = 12722;

	public const int ErrCodeTearlessGateFabaoLevelNotEnough = 12723;

	public const int ErrCodeTearlessGateItemIdError = 12730;

	public const int ErrCodeTearlessGateItemCanNotUse = 12731;

	public const int ErrCodeTearlessGateDamageTargetInvalid = 12732;

	public const int ErrCodeTearlessGateTargetNotFind = 12733;

	public const int ErrCodeTearlessGateTargetNotSelected = 12734;

	public const int ErrCodeTearlessGateNeedFirstDamageMockMonster = 12735;

	public const int ErrCodeTearlessGateItemCannotDamageTarget = 12736;

	public const int ErrCodeTearlessGateItemNoTargetToDamage = 12737;

	public const int ErrCodeTearlessGateBanActiveItem = 12738;

	public const int ErrCodeTearlessGateBanBattleActiveItem = 12739;

	public const int ErrCodeTearlessGateFacultyIdError = 12740;

	public const int ErrCodeTearlessGateFacultyAlreadyFull = 12741;

	public const int ErrCodeTearlessGatePreFacultyLevelNotMatch = 12742;

	public const int ErrCodeTearlessGateFacultyAlreadyInGame = 12743;

	public const int ErrCodeTearlessGateRewardAlreadyGet = 12750;

	public const int ErrCodeTearlessGateScoreNotEnough = 12751;

	public const int ErrCodeTearlessGateStartBattleFatigueNotEnough = 12752;

	public const int ErrCodeTearlessGateChooseEventBattleEffectCannotDirectComplete = 12753;

	public const int ErrCodeTearlessGateChooseEventChosenIndexMismatch = 12754;

	public const int ErrCodeTearlessGateEventPlaceTimesNotSatisfied = 12755;

	public const int ErrCodeTearlessGateLevelShopNotExist = 12756;

	public const int ErrCodeTearlessGateLevelShopItemNotEnough = 12757;

	public const int ErrCodeTearlessGateLevelShopItemNotExist = 12758;

	public const int ErrCodeTearlessGateLevelShopRefreshNotSupport = 12759;

	public const int ErrCodeTearlessGateLevelShopRefreshNotEnoughItem = 12760;

	public const int ErrCodeTearlessGateBuildShopItemFail = 12761;

	public const int ErrCodeTearlessGateFatigueNotEnough = 12762;

	public const int ErrCodeTearlessGateFabaoEnergyNotEnough = 12763;

	public const int ErrCodeTearlessGateNotUseSpecificFabao = 12764;

	public const int ErrCodeTearlessGateFatigueFull = 12765;

	public const int ErrCodeTearlessGateHandbookItemNotCollected = 12770;

	public const int ErrCodeTearlessGateHandbookItemNotHaveReward = 12771;

	public const int ErrCodeTearlessGateHandbookItemRewardReceived = 12772;

	public const int ErrCodeTearlessGateHandbookSeriesIdError = 12773;

	public const int ErrCodeTearlessGateHandbookSeriesRewardReceived = 12774;

	public const int ErrCodeTearlessGateHandbookSeriesNotFullCollect = 12775;

	public const int ErrCodeTearlessGateHandbookChapterIdError = 12776;

	public const int ErrCodeTearlessGateHandbookChapterProgressRewardReceived = 12777;

	public const int ErrCodeTearlessGateHandbookChapterRewardProgressNotArrive = 12778;

	public const int ErrCodeTearlessGateHandbookChapterProgressRewardNotFind = 12779;

	public const int ErrCodeTearlessGateFaBaoItemCantUsed = 12781;

	public const int ErrCodeTearlessGateUseFaBaoItemEnergyNotEnough = 12782;

	public const int ErrCodeTearlessGateBanFaBao = 12783;

	public const int ErrCodeTearlessGateFaBaoEnergyFull = 12784;

	public const int ErrCodeItemTitleIdAlreadyUnlocked = 12650;

	public const int ErrCodeItemBadgeIdAlreadyUnlocked = 12651;

	public const int ErrCodeItemTitleTimeInvalid = 12652;

	public const int ErrCodeDunHuangNoPaintConfig = 12800;

	public const int ErrCodeDunHuangLevelNotCompleted = 12801;

	public const int ErrCodeDunHuangColorLocked = 12802;

	public const int ErrCodeDunHuangRegionNotInPaint = 12803;

	public const int ErrCodeDunHuangNotPaintColor = 12804;

	public const int ErrCodeDunHuangMuralNotRepaired = 12805;

	public const int ErrCodeCharacterStargazingStepNotExist = 12851;

	public const int ErrCodeTargetLevelNotExist = 12852;

	public const int ErrCodeAlreadyReachTargetLevel = 12853;

	public const int ErrCodeTargetCannotOneClick = 12854;

	public const int ErrCodeCharacterCollectRepeated = 12871;

	public const int ErrCodeCharacterCollectNotExist = 12872;

	public const int ErrCodeCharacterCollectCancelNotExist = 12873;

	public const int ErrCodeSoulStoneLabelTypeNotExist = 12881;

	public const int ErrCodeYunShanRefineDemonEntryInvalid = 12891;

	public const int ErrCodeYunShanRefineDemonSingleGameCheckFailed = 12892;

	public const int ErrCodeYunShanAreaConfigNotFound = 12893;

	public const int ErrCodeYunShanAreaIdInvalid = 12894;

	public const int ErrCodeYunShanAreaIsLocked = 12895;

	public const int ErrCodeYunShanAreaProgressRewardAlreadyReceived = 12896;

	public const int ErrCodeYunShanAreaProgressNotCompleted = 12897;

	public const int ErrCodeYunShanEventIdInvalid = 12898;

	public const int ErrCodeYunShanEventAlreadyFinished = 12899;

	public const int ErrCodeYunShanEventIsLocked = 12900;

	public const int ErrCodeYunShanEventIsNotBattle = 12901;

	public const int ErrCodeYunShanActorEquippedThisGuard = 12902;

	public const int ErrCodeYunShanGuardNotFound = 12903;

	public const int ErrCodeYunShanActorNotEquippedGuard = 12904;

	public const int ErrCodeYunShanRepeatIdInvalid = 12905;

	public const int ErrCodeYunShanRepeatIsLocked = 12906;

	public const int ErrCodeYunShanRepeatNeedFinishFirst = 12907;

	public const int ErrCodeYunShanRepeatIsNotLoop = 12908;

	public const int ErrCodeYunShanRepeatEnergyNotEnough = 12909;

	public const int ErrCodeYunShanRepeatSweepItemNotEnough = 12910;

	public const int ErrCodeYunShanEntryIdInvalid = 12911;

	public const int ErrCodeYunShanGuardFuncIsLocked = 12912;

	public const int ErrCodeYunShanRefineDemonFuncIsLocked = 12913;

	public const int ErrCodeYunShanNotEnter = 12914;

	public const int ErrCodeYunShanRefineDemonSingleGameTooFast = 12915;

	public const int ErrCodeFishConfigNotFind = 12951;

	public const int ErrCodeFishLevelNotOpen = 12952;

	public const int ErrCodeFishPreLevelNotComplete = 12953;

	public const int ErrCodePassLevelRecordInvalidParam = 13101;

	public const int ErrCodeBackFlowHeadlinesItemIdNotFound = 13201;

	public const int ErrCodeBackFlowHeadlinesRewardReceived = 13202;

	public const int ErrCodeBackFlowActivityGiftNotExit = 13203;

	public const int ErrCodeBackFlowActivityNotContainsGift = 13204;

	public const int ErrCodeActorConditionNotMeet_HaveArcaneSkill = 13301;

	public const int ErrCodeActorConditionNotMeet_NonArcaneSkillLevelMax = 13302;

	public const int ErrCodeActorConditionNotMeet_InnerForcePoint = 13303;

	public const int ErrCodeActorConditionNotMeet_HaveDivineWeapon = 13304;

	public const int ErrCodeActorConditionNotMeet_DivineWeaponSkillLevel = 13305;

	public const int ErrCodeActorConditionNotMeet_BigStarStepTotalLevel = 13306;

	public const int ErrCodeActorConditionNotMeet_LevelMax = 13307;

	public const int ErrCodeProgressRewardIdError = 13401;

	public const int ErrCodeProgressRewardProgressError = 13402;

	public const int ErrCodeProgressRewardReceived = 13403;

	public const int ErrCodeProgressRewardProgressNotEnough = 13404;

	public const int ErrCodeInvalidPreviewLevelId = 13450;

	public const int ErrCodeFaBaoNotExist = 13000;

	public const int ErrCodeFaBaoAlreadyUnlock = 13001;

	public const int ErrCodeFaBaoUnlockFail = 13002;

	public const int ErrCodeFaBaoNotUnlock = 13003;

	public const int ErrCodeFaBaoForgeSlotActiveNeedItems = 13004;

	public const int ErrCodeFaBaoForgeSlotAlreadyActived = 13005;

	public const int ErrCodeFaBaoForgeSlotIdillegality = 13006;

	public const int ErrCodeFaBaoForgeSlotNotAllActived = 13007;

	public const int ErrCodeFaBaoMaxLevel = 13008;

	public const int ErrCodeFaBaoForgeSlotActiveFail = 13009;

	public const int ErrCodeFaBaoSoulSlotAlreadyUnlock = 13010;

	public const int ErrCodeFaBaoSoulSlotNotUnlock = 13011;

	public const int ErrCodeFaBaoSoulSlotillegality = 13012;

	public const int ErrCodeFaBaoSoulSlotUnlockeNeedItems = 13013;

	public const int ErrCodeFaBaoSoulSlotLevelUpNeedItems = 13014;

	public const int ErrCodeFaBaoSoulSlotPointMaxLevel = 13015;

	public const int ErrCodeFaBaoSoulSlotPrePointNotFinish = 13016;

	public const int ErrCodeFaBaoSoulSlotPointLevelUpFail = 13017;

	public const int ErrCodeFaBaoLinbaoNotExist = 13018;

	public const int ErrCodeFaBaoLinbaoBeUsed = 13019;

	public const int ErrCodeFaBaoPointsNotEnough = 13020;

	public const int ErrCodeFaBaoLinbaoEquipNone = 13021;

	public const int ErrCodeFaBaoLinbaoEquipFail = 13022;

	public const int ErrCodeFaBaoLinbaoLevelUpFail = 13023;

	public const int ErrCodeFaBaoLinbaoSlotNotMatch = 13024;

	public const int ErrCodeFaBaoLevelUpFail = 13025;

	public const int ErrCodeFaBaoExtractNumTooMore = 13026;

	public const int ErrCodeFaBaoExtractNoMaterials = 13027;

	public const int ErrCodeFaBaoEnchantSlotErr = 13028;

	public const int ErrCodeFaBaoEnchantSlotLevelLess = 13029;

	public const int ErrCodeFaBaoEnchantNoCharacter = 13030;

	public const int ErrCodeFaBaoEnchantSameCharacter = 13031;

	public const int ErrCodeFaBaoCarrySlotUnlock = 13032;

	public const int ErrCodeFaBaoCarryAlreayCarry = 13033;

	public const int ErrCodeFaBaoUnlockCondtionNotMatch = 13034;

	public const int ErrCodeFaBaoUnlockNeedItemsNotEnough = 13035;

	public const int ErrCodeFaBaoEnchantCharacterCant = 13036;

	public const int ErrCodeFaBaoCarryIdError = 13037;

	public const int ErrCodeBattleTypeNotSupportFaBaoAttachEnergy = 13038;

	public const int ErrCodeFaBaoConditionNotReachLevel = 13039;

	public const int ErrCodeFaBaoCarryNotExist = 13040;

	public const int ErrCodeSelfBuildSectNotInited = 13501;

	public const int ErrCodeSBSectShiTuRelationIsNotReady = 13502;

	public const int ErrCodeSBSectNotSeason = 13503;

	public const int ErrCodeSBSectNotInBattleSeason = 13504;

	public const int ErrCodeSBSectNotInRewardSeason = 13505;

	public const int ErrCodeSBSectNotJoinSeason = 13506;

	public const int ErrCodeSBSectShiFuNotEnough = 13507;

	public const int ErrCodeSBSectCantBeShiFu = 13508;

	public const int ErrCodeSBSectCantBeTuDi = 13509;

	public const int ErrCodeSBSectTuDiUnlock = 13510;

	public const int ErrCodeSBSectNoTuDIOnSlot = 13511;

	public const int ErrCodeSBSectHomeStyleNotExist = 13512;

	public const int ErrCodeSBSectHomeStyleNotUnlock = 13513;

	public const int ErrCodeSBSectHomeStyleBeUsed = 13514;

	public const int ErrCodeSBSectPlaqueStyleNotExist = 13515;

	public const int ErrCodeSBSectPlaqueStyleNotUnlock = 13516;

	public const int ErrCodeSBSectPlaqueStyleBeUsed = 13517;

	public const int ErrCodeSBSectUserSeasonNotInit = 13518;

	public const int ErrCodeSBSectUserAlreadyJoinSeason = 13519;

	public const int ErrCodeSBSectCantGetRankList = 13520;

	public const int ErrCodeSBSectMatchingServerError = 13521;

	public const int ErrCodeSBSectDefenceNotFound = 13522;

	public const int ErrCodeSBSectNotMatchedUser = 13523;

	public const int ErrCodeSBSectAlreadyInOtherMatchQueue = 13524;

	public const int ErrCodeSBSectNotInMatchPeroid = 13525;

	public const int ErrCodeSBSectChallengeNumNotEnough = 13526;

	public const int ErrCodeSBSectInChallengeCoolDown = 13527;

	public const int ErrCodeSBSectNotInConfirmPeroid = 13528;

	public const int ErrCodeSBSectNotConfirmChallenge = 13529;

	public const int ErrCodeSBSectConfirmTimeout = 13530;

	public const int ErrCodeSBSectRewardProtectPeriod = 13531;

	public const int ErrCodeSBSectInOneChallenge = 13532;

	public const int ErrCodeSBSectAlreadyRevenge = 13533;

	public const int ErrCodeSBSectChallengeNotExist = 13534;

	public const int ErrCodeSBSectReputationClaimLevelError = 13535;

	public const int ErrCodeSBSectReputationLevelNotEnough = 13536;

	public const int ErrCodeSBSectInChallenge = 13537;

	public const int ErrCodeSBSectHomeStyleIsTimeout = 13538;

	public const int ErrCodeSBSectShiFu_SSR = 13539;

	public const int ErrCodeSBSectShiFu_Level = 13540;

	public const int ErrCodeSBSectShiFu_InnerMain = 13541;

	public const int ErrCodeSBSectShiFu_InnerBranch = 13542;

	public const int ErrCodeSBSectShiFu_WeaponEnhanceLv = 13543;

	public const int ErrCodeSBSectShiFu_EquipSection = 13544;

	public const int ErrCodeSBSectShiFu_StargazingTotalLevel = 13545;

	public const int ErrCodeSBSectShiFu_WeaponGrade = 13546;

	public const int ErrCodeSBSectShiFuCantDown = 13547;

	public const int ErrCodeSBSectOrganSurgeryIdInvalid = 13551;

	public const int ErrCodeSBSectOrganSurgeryStudyStateNotUnlock = 13552;

	public const int ErrCodeSBSectOrganSurgeryStudyItemNotEnough = 13553;

	public const int ErrCodeSBSectOrganSurgeryNotGrasp = 13554;

	public const int ErrCodeSBSectOrganIdInvalid = 13556;

	public const int ErrCodeSBSectOrganUpgradeNotUnlock = 13557;

	public const int ErrCodeSBSectOrganUpgradeLevelMax = 13558;

	public const int ErrCodeSBSectOrganUpgradeCondNotMatch = 13559;

	public const int ErrCodeSBSectOrganUpgradeItemNotEnough = 13560;

	public const int ErrCodeSBSectHuanShouCrystalNotFound = 13571;

	public const int ErrCodeSBSectHuanShouConfNotFound = 13572;

	public const int ErrCodeSBSectHuanShouCrystalLevelReachMax = 13573;

	public const int ErrCodeSBSectHuanShouCrystalStrengthenInvalidCost = 13574;

	public const int ErrCodeSBSectHuanShouCrystalStrengthenExpNotMatch = 13575;

	public const int ErrCodeSBSectHuanShouCrystalEvolveLevelNotReach = 13576;

	public const int ErrCodeSBSectHuanShouCrystalEvolveRemoveTermDplicate = 13577;

	public const int ErrCodeSBSectHuanShouCrystalEvolveRemoveTermNotMatch = 13578;

	public const int ErrCodeSBSectHuanShouCrystalTermSlotInvalid = 13579;

	public const int ErrCodeSBSectHuanShouCrystalAlreadyInReforge = 13580;

	public const int ErrCodeSBSectHuanShouCrystalTermNotUnlock = 13581;

	public const int ErrCodeSBSectHuanShouCrystalNotInReforge = 13582;

	public const int ErrCodeSBSectHuanShouEvolveMax = 13583;

	public const int ErrCodeSBSectHuanShouPrefabInvalid = 13584;

	public const int ErrCodeSBSectHuanShouPrefabAlreadySaved = 13585;

	public const int ErrCodeSBSectHuanShouSnapshotIndexInvalid = 13586;

	public const int ErrCodeSBSectHuanShouResourcePointNotUnlock = 13587;

	public const int ErrCodeSBSectHuanShouPrayPointNotUnlock = 13588;

	public const int ErrCodeSBSectHuanShouResourcePointNotInited = 13589;

	public const int ErrCodeSBSectHuanShouPrayChanceNotEnough = 13590;

	public const int ErrCodeSBSectHuanShouCrystalPlanInvalid = 13591;

	public const int ErrCodeSBSectHuanShouNameSensitive = 13592;

	public const int ErrCodeSBSectHuanShouNameTooLong = 13593;

	public const int ErrCodeSBSectHuanShouCrystalPlateNotUnlock = 13594;

	public const int ErrCodeSBSectHuanShouCrystalSlotInvalid = 13595;

	public const int ErrCodeSBSectHuanShouBaseNotUnlock = 13596;

	public const int ErrCodeSBSectHuanShouNotInSaveTime = 13597;

	public const int ErrCodeSBSectHuanShouAlreadyInBattle = 13598;

	public const int ErrCodeSBSectHuanShouPrefabDeleteLast = 13599;

	public const int ErrCodeSBSectHuanShouEvolveLocked = 13600;

	public const int ErrCodeSBSectGetEmbattleRewardCondNotMatch = 13601;

	public const int ErrCodeSBSectHasGotEmbattleReward = 13602;

	public const int ErrCodeSBSectCityNotExist = 13603;

	public const int ErrCodeSBSectStrategyNotExist = 13604;

	public const int ErrCodeSBSectAtLeastFormationOneCharacter = 13605;

	public const int ErrCodeSBSectFormationCharacterBeyondMaxLimit = 13606;

	public const int ErrCodeSBSectFormationCharacterDuplicate = 13607;

	public const int ErrCodeSBSectCharacterUsedInOtherCity = 13608;

	public const int ErrCodeSBSectOrganCostNotEnough = 13609;

	public const int ErrCodeSBSectOrganBeyondMaxLimit = 13610;

	public const int ErrCodeSBSectPositionCannotCustomEmbattle = 13611;

	public const int ErrCodeSBSectPositionAlreadyUsed = 13612;

	public const int ErrCodeSBSectPositionRepelWithOthers = 13613;

	public const int ErrCodeSBSectChallengeInfoNotFound = 13614;

	public const int ErrCodeSBSectNeedMatchConfirmFirst = 13615;

	public const int ErrCodeSBSectChallengeTimeout = 13616;

	public const int ErrCodeSBSectCityCanOnlyChallengeOnce = 13617;

	public const int ErrCodeSBSectCannotFoundDefenderInfo = 13618;

	public const int ErrCodeSBSectCannotFoundDefenderCityInfo = 13619;

	public const int ErrCodeSBSectExportCompressError = 13620;

	public const int ErrCodeSBSectImportDecompressError = 13621;

	public const int ErrCodeSBSectAiTacticInvalid = 13622;

	public const int ErrCodeSBSectDefenderFormationCheckError = 13623;

	public const int ErrCodeSBSectHuanShouCrystalFragRewardGained = 13624;

	public const int ErrCodeSBSectHuanShouCrystalFragNotEnough = 13625;

	public const int ErrCodeSBSectHuanShouTooShort = 13626;

	public const int ErrCodeSBSectBattleTimesNotEnough = 13627;

	public const int ErrCodeSBSectCityIsAlreadyBroken = 13628;

	public const int ErrCodeBattleTypeNotSupportHuanShou = 13651;

	public const int ErrCodeNotCarryHuanShou = 13652;

	public const int ErrCodeHasAliveHuanShou = 13653;

	public const int ErrCodeSummonHuanShouInCoolDown = 13654;

	public const int ErrCodeSummonHuanShouInvalidPos = 13655;

	public const int ErrCodeSummonHuanShouFailed = 13656;

	public const int ErrCodeHuanShouSkillDontExist = 13657;

	public const int ErrCodeHuanShouNotEnoughActionPoint = 13658;

	public const int ErrCodeFormationHuanShouError = 13659;

	public const int ErrCodeFormationSameHuanShou = 13660;

	public const int ErrCodeNotFormationHuanShou = 13661;

	public const int ErrCodeFormationHuanShouNotMatch = 13662;

	public const int ErrCodeSelfBuildSectPoolError = 13663;

	public const int ErrCodeSelfBuildSectFormationCharIdError = 13664;

	public const int ErrCodeSBSectHuanShouReforgeNeedEvolve = 13665;

	public const int ErrCodeSBSectChallengeReportNotFound = 13670;

	public const int ErrCodeSBSectChallengeReportCannotRevenge = 13671;

	public const int ErrCodeSBSectCityReportDailyShareLimit = 13672;

	public const int ErrCodeSBSectCityReportNotFound = 13673;

	public const int ErrCodeCustomizedCharNotInited = 13701;

	public const int ErrCodeSouShenModuleNotOpen = 13801;

	public const int ErrCodeSouShenGuildHallNotOpen = 13802;

	public const int ErrCodeSouShenGuildHallRestNotOpen = 13803;

	public const int ErrCodeSouShenGuildHallCardGroupNotOpen = 13804;

	public const int ErrCodeSouShenGuildHallRollNotOpen = 13805;

	public const int ErrCodeSouShenCardGroupNameSensitive = 13806;

	public const int ErrCodeSouShenCardGroupNameTooLong = 13807;

	public const int ErrCodeSouShenCantStart = 13808;

	public const int ErrCodeSouShenCardGroupFull = 13809;

	public const int ErrCodeSouShenCardGroupNotExist = 13810;

	public const int ErrCodeSouShenCardNotExist = 13811;

	public const int ErrCodeSouShenNotHaveCard = 13812;

	public const int ErrCodeSouShenCardNumFull = 13813;

	public const int ErrCodeSouShenCardInCardGroup = 13814;

	public const int ErrCodeSouShenCardNotInCardGroup = 13815;

	public const int ErrCodeSouShenCharCardUsedRefiner = 13816;

	public const int ErrCodeSouShenRefinerCardUsedChar = 13817;

	public const int ErrCodeSouShenCardNumFullInCardGroup = 13818;

	public const int ErrCodeSouShenCardInGroupNotHaveEnough = 13819;

	public const int ErrCodeSouShenCardGroupNameNotChange = 13820;

	public const int ErrCodeSouShenCardGroupSortNotNeed = 13821;

	public const int ErrCodeSouShenCardGroupSkillNotValid = 13822;

	public const int ErrCodeSouShenCardGroupSkillCantEquip = 13823;

	public const int ErrCodeSouShenCardGroupSkillNotEquip = 13824;

	public const int ErrCodeSouShenComposeNumError = 13825;

	public const int ErrCodeSouShenComposeYaoChenNotEnough = 13826;

	public const int ErrCodeSouShenDecomposeCardNotEnough = 13827;

	public const int ErrCodeSouShenExportNotExist = 13828;

	public const int ErrCodeSouShenExportSaveError = 13829;

	public const int ErrCodeSouShenCardGroupCantFormation = 13830;

	public const int ErrCodeSouShenCardGroupOriginalFull = 13831;

	public const int ErrCodeSouShenCardGroupCharFull = 13832;

	public const int ErrCodeSouShenCardGroupImportNothing = 13833;

	public const int ErrCodeSouShenGuildHallMonsterRefinerUnlocked = 13834;

	public const int ErrCodeSouShenGuildHallMonsterRefinerNotExist = 13835;

	public const int ErrCodeSouShenMissionNPCLocked = 13836;

	public const int ErrCodeSouShenMissionNPCCompleted = 13837;

	public const int ErrCodeSouShenGuildHallBossNotExist = 13838;

	public const int ErrCodeSouShenGuildHallBossNotUnlock = 13839;

	public const int ErrCodeSouShenGuildHallMonsterRefinerNotOnline = 13840;

	public const int ErrCodeSouShenNotFormationaCardGroup = 13841;

	public const int ErrCodeSouShenNotFormationaDefence = 13842;

	public const int ErrCodeSouShenMissionNPCNotExist = 13843;

	public const int ErrCodeSouShenCardAttackHaveFormationMembers = 13844;

	public const int ErrCodeSouShenNotSupportFormationaDefence = 13845;

	public const int ErrCodeSouShenNotSupportFormationaAttack = 13846;

	public const int ErrCodeSouShenMonsterRefinerNotExist = 13847;

	public const int ErrCodeSouShenMonsterRefinerNotUnlock = 13848;

	public const int ErrCodeSouShenMonsterRefinerInCardGroup = 13849;

	public const int ErrCodeSouShenCannotSetActorInFormation = 13850;

	public const int ErrCodeBattleTypeNotSupportSouShenCard = 13851;

	public const int ErrCodeSouShenExchangeNotInHandCard = 13852;

	public const int ErrCodeSouShenInstanceCardNotInHand = 13853;

	public const int ErrCodeSouShenNotEnoughCost = 13854;

	public const int ErrCodeSouShenAchievePointNotEnough = 13855;

	public const int ErrCodeSouShenAchieveRewardGained = 13856;

	public const int ErrCodeSouShenNoMonsterRefiner = 13857;

	public const int ErrCodeSouShenExchangeCardDuplicate = 13858;

	public const int ErrCodeSouShenCardFormationConfirm = 13859;

	public const int ErrCodeSouShenExploreEventIdInvalid = 13860;

	public const int ErrCodeSouShenExploreAreaIsLocked = 13861;

	public const int ErrCodeSouShenExploreUnlockConditionNotMatch = 13862;

	public const int ErrCodeSouShenExploreEventAlreadyFinished = 13863;

	public const int ErrCodeSouShenExploreEventIsNotNormalEvent = 13864;

	public const int ErrCodeSouShenExploreEventIsNotBattleEvent = 13865;

	public const int ErrCodeSouShenExploreBattleEventCannotStartNow = 13866;

	public const int ErrCodeSouShenExploreEventNotFinished = 13867;

	public const int ErrCodeJiuruTownBattleNotInLevel = 13868;

	public const int ErrCodeCliqueChallengeNormalBattleNotInLevel = 13869;

	public const int ErrCodeCliqueChallengeNormalLevelNotFinish = 13870;

	public const int ErrCodeSouShenNoMonsterRefinerSpell = 13871;

	public const int ErrCodeSouShenMonsterRefinerSpellUseLimit = 13872;

	public const int ErrCodeSouShenAlreadyFormationConfirm = 13873;

	public const int ErrCodeSouShenCharacterCountLimit = 13874;

	public const int ErrCodeSouShenPlayCardMaxNum = 13875;

	public const int ErrCodeSouShenAlreadyEndTurn = 13876;

	public const int ErrCodeSouShenOrgCardPoolNotExist = 13877;

	public const int ErrCodeSouShenSelectCardPoolNotExist = 13878;

	public const int ErrCodeSouShenSelectCardNumError = 13879;

	public const int ErrCodeSouShenSelectCardTickNotEnough = 13880;

	public const int ErrCodeSouShenComposeCardNewNotSupport = 13881;

	public const int ErrCodeSouShenComposeCardItemNotEnough = 13882;

	public const int ErrCodeSouShenActiveTaskNoRewardCanGet = 13883;

	public const int ErrCodeBattleTypeNotSupportCustomizedFaBao = 13884;

	public const int ErrCodeSouShenPVPMatchingServerError = 13900;

	public const int ErrCodeSouShenPVPMatchingNotOpen = 13901;

	public const int ErrCodeSouShenPVPAlreadyInMatchQueue = 13902;

	public const int ErrCodeSouShenPVPCardGroupError = 13903;

	public const int ErrCodeSouShenPVPNoWeekRewardCantGet = 13904;

	public const int ErrCodeSouShenPVPUnsupportBattleType = 13905;

	public const int ErrCodeSouShenPVPMatchingTimeout = 13906;

	public const int ErrCodeSouShenPVPPlayerNumbers = 13907;

	public const int ErrCodeSouShenPVPReportNotExist = 13908;

	public const int ErrCodeSouShenPVPEffectNotMatch = 13909;

	public const int ErrCodeSouShenPVPSkinFillFail = 13910;

	public const int ErrCodeSouShenPVPAlreadyMatched = 13911;

	public const int ErrCodeAppointTimesReachLimit = 14201;

	public const int ErrCodeAppointCharRarityNotMatch = 14202;

	public const int ErrCodeAppointNotInProgress = 14203;

	public const int ErrCodeAppointGameFunctionTypeNotSupport = 14204;

	public const int ErrCodeAppointGameFunctionCannotUseDailyReward = 14205;

	public const int ErrCodeAppointAlreadyInProgress = 14206;

	public const int ErrCodeAppointLocked = 14207;

	public const int ErrCodeAppointCharRepeat = 14208;

	public const int ErrCodeAppointCharCountNotMatch = 14209;

	public const int ErrCodeXiyouInvalidPackId = 14300;

	public const int ErrCodeXiyouNotInGame = 14301;

	public const int ErrCodeXiyouPackCannotBuy = 14302;

	public const int ErrCodeXiyouItemNotEnough = 14303;

	public const int ErrCodeXiyouNoPackOpened = 14304;

	public const int ErrCodeXiyouInvalidParam = 14305;

	public const int ErrCodeXiyouAlreadyInGame = 14306;

	public const int ErrCodeXiyouRelicLocked = 14307;

	public const int ErrCodeXiyouMonsterRefinerLocked = 14308;

	public const int ErrCodeXiyouWayPointNotComplete = 14309;

	public const int ErrCodeXiyouCurGameNotFinish = 14310;

	public const int ErrCodeXiyouHasOpenedCardPack = 14311;

	public const int ErrCodeXiyouEventTypeNotMatch = 14312;

	public const int ErrCodeXiyouShopItemNotExist = 14313;

	public const int ErrCodeXiyouWayPointNotConnected = 14314;

	public const int ErrCodeXiyouGoldNotEnough = 14315;

	public const int ErrCodeXiyouCardNotExist = 14316;

	public const int ErrCodeXiyouCardAlreadyExist = 14317;

	public const int ErrCodeXiyouDifficultyLocked = 14318;

	public const int ErrCodeXiyouBuyTimesReachLimit = 14319;

	public const int ErrCodeXiyouBattleNotFinish = 14320;

	public const int ErrCodeXiyouConditionNotMatch = 14321;

	public const int ErrCodeXiyouBattleAlreadyFinish = 14322;

	public const int ErrCodeXiyouInvalidEffectType = 14323;

	public const int ErrCodeXiyouPackCoinNotEnough = 14324;

	public const int ErrCodeXiyouEventIdNotMatch = 14325;

	public const int ErrCodeXiyouCurrHpNotEnough = 14326;

	public const int ErrCodeXiyouMaxHpNotEnough = 14327;

	public const int ErrCodeXiyouGameRecordMax = 14550;

	public const int ErrCodeXiyouGameRecordNotExist = 14551;

	public const int ErrCodeXiyouGameRecordNotValid = 14552;

	public const int ErrCodeXiyouGameRecordAlreadySaved = 14553;

	public const int ErrCodeXiyouReplaceRecordNotExist = 14554;

	public const int ErrCodeXiyouBossNotUnlock = 14560;

	public const int ErrCodeXiyouBossBattleNotUnlock = 14561;

	public const int ErrCodeXiyouNotSupportFormationaAttack = 14562;

	public const int ErrCodeXiyouBossValidFail = 14563;

	public const int ErrCodeXiyouBossEntryNotExist = 14564;

	public const int ErrCodeXiyouNotFormationaDefence = 14565;

	public const int ErrCodeXiyouFacultyAlreadyStudy = 14580;

	public const int ErrCodeXiyouFacultyIdErr = 14581;

	public const int ErrCodeXiyouFacultyTotalLevelNotEnough = 14582;

	public const int ErrCodeXiyouFacultyStudyNeedItemsNotEnough = 14583;

	public const int ErrCodeHomeAutoLocked = 14600;

	public const int ErrCodeHomeAutoOpened = 14601;

	public const int ErrCodeHomeAutoClosed = 14602;

	public const int ErrCodeHomeAutoAndPlantMutex = 14603;

	public const int ErrCodeHomeAutoAndTravelMutex = 14604;

	public const int ErrCodeHomeAutoFoodLocked = 14605;

	public const int ErrCodeHomeAutoTravelCharacterDuplicate = 14606;

	public const int ErrCodeEquipSeparatorTypeNotExist = 14620;

	public const int ErrCodeEquipSeparatorTypeNotInit = 14621;

	public const int ErrCodeEquipSeparatorTypeAddFailed = 14622;

	public const int ErrCodeEquipSeparatorCharNotExist = 14623;

	public const int ErrCodeEquipSeparatorSoulIndexErr = 14624;

	public const int ErrCodeEquipSeparatorBigStarStepErr = 14625;

	public const int ErrCodeEquipSeparatorFabaoSlotNotEnhance = 14626;

	public const int ErrCodeEquipSeparatorFabaoCharHasEnhance = 14627;

	public const int ErrCodeEquipSeparatorCustomizedError = 14628;

	public const int ErrCodeJiuruCompanionLevelNotFound = 14670;

	public const int ErrCodeJiuruCompanionEnterCanOnlyBeUsedOnce = 14671;

	public const int ErrCodeJiuruCompanionDifficultyNotFound = 14672;

	public const int ErrCodeJiuruCompanionDifficultyLevelNotMatch = 14673;

	public const int ErrCodeJiuruCompanionGradeNotFound = 14674;

	public const int ErrCodeJiuruCompanionGradeHadFinished = 14675;

	public const int ErrCodeJiuruCompanionPreGradeNotFinished = 14676;

	public const int ErrCodeJiuruCompanionCannotSweep = 14677;

	public const int ErrCodeKillEffectCanNotFound = 14700;

	public const int ErrCodeAlreadyEquippedThisKillEffect = 14701;

	public const int ErrCodeNotEquippedThisKillEffect = 14702;

	public const int ErrCodeAlreadyOwnedKillEffect = 14703;

	public const int ErrCodeDontOwnThisKillEffect = 14704;

	public const int ErrCodeCantEquipThisKillEffect = 14705;

	public const int ErrCodeKillEffectAvailableSlotIsFull = 14706;

	public const int ErrCodeKillEffectReachMaxSlotLimit = 14707;

	public const int ErrCodeFaBaoChallengeLevelError = 14730;

	public const int ErrCodeFaBaoChallengeLevelNumberError = 14731;

	public const int ErrCodeFaBaoChallengeLevelLocked = 14732;

	public const int ErrCodeFaBaoChallengeLevelNotCompleted = 14733;

	public const int ErrCodeFaBaoChallengeValidFail = 14734;

	public const int ErrCodeFaBaoChallengeNotFabao = 14735;

	public const int ErrCodeRiftReviewAchievementDialogFinished = 14750;

	public const int ErrCodeRiftReviewAchievementDialogNotSatisfied = 14751;

	public const int ErrCodeEightDiagramEntryNotFound = 14800;

	public const int ErrCodeEightDiagramLevelNotFound = 14801;

	public const int ErrCodeEightDiagramLevelFightRecordNotFound = 14802;

	public const int ErrCodeEightDiagramAssistEyeCharacterMustInFormation = 14803;

	public const int ErrCodeEightDiagramPlayerAssistNotSupport = 14804;

	public const int ErrCodeEightDiagramPlayerAssistAlreadyUsed = 14805;

	public const int ErrCodeEightDiagramBossLevelLocked = 14806;

	public const int ErrCodeAbyssReappearActivityNotExist = 14810;

	public const int ErrCodeAbyssReappearLevelNotOpen = 14811;

	public const int ErrCodeAbyssReappearInvalidParam = 14812;

	public const int ErrCodeAbyssReappearLevelRewardAlreadyClaimed = 14813;

	public const int ErrCodeAbyssReappearLevelRewardCondNotMatch = 14814;

	public const int ErrCodeAbyssReappearRankQueryInfoNotExisted = 14815;

	public const int ErrCodeCloudGalleryEntryNotFound = 14830;

	public const int ErrCodeCloudGalleryLevelNotOpen = 14831;

	public const int ErrCodeCloudGalleryInvalidParam = 14832;

	public const int ErrCodeCloudGalleryScoreRewardAlreadyClaimed = 14833;

	public const int ErrCodeCloudGalleryScoreRewardCondNotMatch = 14834;

	public const int ErrCodeCloudGalleryBattleNotInitialized = 14835;

	public const int ErrCodeCloudGalleryBattleAlreadyInitialized = 14836;

	public const int ErrCodeFengShenNoRound = 14850;

	public const int ErrCodeFengShenInstructionIdError = 14851;

	public const int ErrCodeFengShenInstructionLevelMax = 14852;

	public const int ErrCodeFengShenInstructionUpgradeCostGoldNotEnough = 14853;

	public const int ErrCodeFengShenTrained = 14854;

	public const int ErrCodeFengShenTrainingInstructionCountError = 14855;

	public const int ErrCodeFengShenTrainingBufIdError = 14856;

	public const int ErrCodeFengShenEntryConfigNotFound = 14857;

	public const int ErrCodeFengShenRoundIdError = 14858;

	public const int ErrCodeFengShenRoundAlreadyStarted = 14859;

	public const int ErrCodeFengShenRoundCannotStart = 14860;

	public const int ErrCodeFengShenChiefIdError = 14861;

	public const int ErrCodeFengShenAssistAlreadySelected = 14862;

	public const int ErrCodeFengShenAssistIdError = 14863;

	public const int ErrCodeFengShenPracticeNodeIdError = 14864;

	public const int ErrCodeFengShenPracticeNodeNotMatchChief = 14865;

	public const int ErrCodeFengShenPracticeNodeAlreadyLearned = 14866;

	public const int ErrCodeFengShenPracticePreNodeLocked = 14867;

	public const int ErrCodeFengShenPracticeTrainingPropertyNotMatch = 14868;

	public const int ErrCodeFengShenBattleScheduleCannotSkip = 14869;

	public const int ErrCodeFengShenSelectedFaBaoExceedMaxCount = 14870;

	public const int ErrCodeFengShenSelectedFaBaoNotGained = 14871;

	public const int ErrCodeFengShenSelectedDuplicateFaBao = 14872;

	public const int ErrCodeFengShenOnlyLoopStartScheduleCanSelectAssist = 14873;

	public const int ErrCodeFengShenFaBaoSkillValidFail = 14874;

	public const int ErrCodeFengShenFormationInValid = 14875;

	public const int ErrCodeFengShenMapEventNotFound = 14876;

	public const int ErrCodeFengShenMapEventFinished = 14877;

	public const int ErrCodeFengShenMapEventIdError = 14878;

	public const int ErrCodeFengShenMapEventSelectIndexError = 14879;

	public const int ErrCodeFengShenScheduleNotStart = 14880;

	public const int ErrCodeFengShenNotBattleSchedule = 14881;

	public const int ErrCodeFengShenEventMustHandle = 14882;

	public const int ErrCodeFengShenPracticeNodeNotMatchRound = 14883;

	public const int ErrCodeCliqueChallengeChallengeLevelNotFinish = 14931;

	public const int ErrCodeCrosswordActivityNotOpen = 15000;

	public const int ErrCodeCrosswordLevelIdError = 15001;

	public const int ErrCodeCrosswordLevelLocked = 15002;

	public const int ErrCodeCrosswordLevelEnergyNotEnough = 15003;

	public const int ErrCodeAccumulateSelectCardRewardCondNotMatch = 15031;

	public const int ErrCodeAccumulateSelectCardNodeRewardNotClaimed = 15032;

	public const int ErrCodeAccumulateSelectCardMilestoneRewardNotClaimed = 15033;

	public const int ErrCodeAccumulateSelectCardRewardAlreadyClaimed = 15034;

	public const int ErrCodeAccumulateSelectCardNoRewardToClaim = 15035;

	public const int ErrCodeAccumulateSelectCardPhaseDataNotFound = 15036;

	public const int ErrCodeAccumulateSelectCardMilestoneDataNotFound = 15037;

	public const int ErrCodeAccumulateSelectCardInvalidParam = 15038;

	public const int ErrCodeHotSpringGameConfigNotFound = 15050;

	public const int ErrCodeHotSpringLevelIdError = 15051;

	public const int ErrCodeHotSpringPreLevelNotPassed = 15052;

	public const int ErrCodeHotSpringSpringFestivalLevelNotReached = 15053;

	public const int ErrCodeHotSpringGameStatisticInvalid = 15054;

	public const int ErrCodeHotSpringLevelScoreIllegal = 15055;

	public const int ErrCodeHotSpringInteractRoleIllegal = 15056;

	public const int ErrCodeHotSpringInteractFeelingIllegal = 15057;

	public const int ErrCodeHotSpringNotStartGame = 15058;

	public const int ErrCodeHotSpringRoleIdError = 15059;

	public const int ErrCodeHotSpringRoleFeelingNotEnough = 15060;

	public const int ErrCodeHotSpringRoleFeelingRewardAlreadyGot = 15061;

	public const int ErrCodeHotSpringLevelAlreadyPassed = 15062;

	public const int ErrCodeAbysslChallengeNewNotSupport = 15101;

	public const int ErrCodeAbysslChallengeNewIsEnd = 15102;

	public const int ErrCodeAbysslChallengeNewFirstHalfNotFinish = 15103;

	public const int ErrCodeAbysslChallengeNewRoundNotExist = 15104;

	public const int ErrCodeAbysslChallengeNewFormationInValid = 15105;

	public const int ErrCodeAbysslChallengeNewSweepTimeNotEnough = 15106;

	public const int ErrCodeAbysslChallengeNewNotSweepStage = 15107;

	public const int ErrCodeAbysslChallengeNewWeekSweepNotExist = 15108;

	public const int ErrCodeAbysslChallengeSweepRewardAlreadyGet = 15109;

	public const int ErrCodeAbysslChallengeSweepRewardTimeNotEnough = 15110;

	public const int ErrCodeCharIsNotGodDemon = 15151;

	public const int ErrCodeGodDemonSlotNotExist = 15152;

	public const int ErrCodeGodDemonSlotStarUnreach = 15153;

	public const int ErrCodeGodDemonRatioNotExist = 15154;

	public const int ErrCodeGodDemonSlotNotSupportSign = 15155;

	public const int ErrCodeGodDemonSlotNotSupportRarity = 15156;

	public const int ErrCodeGodDemonJoinCharNotExist = 15157;

	public const int ErrCodeGodDemonJoinCharSame = 15158;

	public const int ErrCodeGodDemonAlreadyJoin = 15159;

	public const int ErrCodeGodDemonSlotHaveJoinChar = 15160;

	public const int ErrCodeGodDemonNotSuchJoinChar = 15161;

	public const int ErrCodeGodDemonSlotLimitSign = 15162;

	public const int ErrCodeWishJewelryPoolNotUnlock = 15201;

	public const int ErrCodeWishJewelrySelectNotEnoughConsumeItems = 15202;

	public const int ErrCodeWishJewelryPoolIsClosed = 15203;

	public const int ErrCodeWishJewelryPoolNotSetTrackItem = 15204;

	public const int ErrCodeWishJewelryPoolCantSetTrackItem = 15205;

	public const int ErrCodeWishJewelryTrackItemNotExist = 15206;

	public const int ErrCodeWishJewelrySetTrackItemAlreadySelected = 15207;

	public const int ErrCodeGDTribulationEntryNotValid = 15251;

	public const int ErrCodeGDTribulationFaBaoSlotNotExist = 15252;

	public const int ErrCodeGDTribulationFaBaoPointNotEnough = 15253;

	public const int ErrCodeGDTribulationPreFaBaoPointNotUnlock = 15254;

	public const int ErrCodeGDTribulationFaBaAlreadyUnlock = 15255;

	public const int ErrCodeGDTribulationFaBaNotUnlock = 15256;

	public const int ErrCodeGDTribulationFaBaEquiped = 15257;

	public const int ErrCodeGDTribulationFaBaEquipMax = 15258;

	public const int ErrCodeGDTribulationFaBaNotEquiped = 15259;

	public const int ErrCodeGDTribulationNotSPCharId = 15260;

	public const int ErrCodeGDTribulationSPCharInnerMax = 15261;

	public const int ErrCodeGDTribulationSPPointNotEnough = 15262;

	public const int ErrCodeGDTribulationCharHaveSkill = 15263;

	public const int ErrCodeGDTribulationSPCharHaveStudySkill = 15264;

	public const int ErrCodeGDTribulationSPCharNot3CLv2Skill = 15265;

	public const int ErrCodeGDTribulationTreasureNotExist = 15266;

	public const int ErrCodeGDTribulationTreasureAlreadyEquip = 15267;

	public const int ErrCodeGDTribulationTreasureNotEquip = 15268;

	public const int ErrCodeGDTribulationTreasureNotUnlock = 15269;

	public const int ErrCodeGDTribulationLevelNotExist = 15270;

	public const int ErrCodeGDTribulationPreLevelNotPass = 15271;

	public const int ErrCodeGDTribulationLevelRecordMax = 15272;

	public const int ErrCodeGDTribulationLevelRecordNotExist = 15273;

	public const int ErrCodeGDTribulationLevelNotSupportRecord = 15274;

	public const int ErrCodeGDTribulationLimitTreasureNotUnlock = 15275;

	public const int ErrCodeGDTribulationLimitTreasureHaveGet = 15276;

	public const int ErrCodeGDTribulationNotChallengeLevel = 15277;

	public const int ErrCodeGDTribulationLimitTreasureOutTime = 15278;

	public const int ErrCodeGDTribulationCreditRewardAlreadyGet = 15279;

	public const int ErrCodeGDTribulationCreditScoreNotReach = 15280;

	public const int ErrCodeGDTribulationFabaoValidFail = 15281;

	public const int ErrCodeGDTribulationBossBattleCompleteNotExist = 15282;

	public const int ErrCodeGDTribulationLevelOpenTime = 15283;

	public const int ErrCodeGDTribulationStrengthNotSupport = 15284;

	public const int ErrCodeGDTribulationStrengthLevelMax = 15285;

	public const int ErrCodeGDTribulationStrengthPointNotEnough = 15286;

	public const int ErrCodeGDTribulationChallengeRewardAlreadyGet = 15287;

	public const int ErrCodeGDTribulationChallengeRewardNotEnoughUser = 15288;

	public const int ErrCodeGDTribulationChallengeLevelDepend = 15289;

	public const int ErrCodeGDTribulationStrengthFBLevelNotEnough = 15290;

	public const int ErrCodeGDTribulationSameLeader = 15291;

	public const int ErrCodeGDTribulationNotSupportLeader = 15292;

	public const int ErrCodeGDTribulationSpecialNotFormation = 15293;

	public const int ErrCodeGDTribulationLeaderIsIgnored = 15294;

	public const int ErrCodeRelicBattleEntryNotValid = 15301;

	public const int ErrCodeRelicBattleLevelNotExist = 15302;

	public const int ErrCodeRelicBattlePreLevelNotPass = 15303;

	public const int ErrCodeRelicBattleLevelRecordNotExist = 15304;

	public const int ErrCodeRelicBattleLevelHasRecord = 15305;

	public const int ErrCodeRelicBattleSpecialNotFormation = 15306;

	public const int ErrCodeRelicBattleCompleteNotExist = 15307;

	public const int ErrCodeRelicBattleFormationNoRelicChar = 15308;

	public const int ErrCodeRelicBattleRelicCharNotInFormation = 15309;

	public const int ErrCodeCTriditinalStyleEntryNotValid = 15351;

	public const int ErrCodeCTriditinalStyleLevelNotExist = 15352;

	public const int ErrCodeCTriditinalStylePreLevelNotPass = 15353;

	public const int ErrCodeCTriditinalStyleNotReachMinScore = 15354;

	public const int ErrCodeCTriditinalStyleInitSecretNotExist = 15355;

	public const int ErrCodeCTriditinalStyleFormation = 15356;

	public const int ErrCodeBotGameNotSeason = 15401;

	public const int ErrCodeBotGameJoinedSeason = 15402;

	public const int ErrCodeBotGameNotMatchStage = 15403;

	public const int ErrCodeBotGameJoinModeQueryFail = 15404;

	public const int ErrCodeBotGameNotJoinSeason = 15405;

	public const int ErrCodeBotGameQueryFail = 15406;

	public const int ErrCodeBotGameBotPointNotEnough = 15407;

	public const int ErrCodeBotGameBeBottedUserNotExist = 15408;

	public const int ErrCodeBotGameCancelBotPointTooMuch = 15409;

	public const int ErrCodeBotGameGlobalMissionNotExist = 15410;

	public const int ErrCodeBotGameGlobalMissionNotComplete = 15411;

	public const int ErrCodeBotGameGlobalMissionRewardGeted = 15412;

	public const int ErrCodeBotGameNotBattleStage = 15413;

	public const int ErrCodeBotGameBattleRewardScoreNotReach = 15414;

	public const int ErrCodeBotGameBattleRewardAlreadyGet = 15415;

	public const int ErrCodeBotGameBattleMissionRewardCantGet = 15416;

	public const int ErrCodeBotGameBattleMissionNotExist = 15417;

	public const int ErrCodeBotGameBattleMissionNotComplete = 15418;

	public const int ErrCodeBotGameBattleMissionRewardGeted = 15419;

	public const int ErrCodeBotGameUserNotBot = 15420;

	public const int ErrCodeBotGameNotBattleRewardStage = 15421;

	public const int ErrCodeBotGameAssistCharNotExist = 15422;

	public const int ErrCodeBotGameAssistCharFull = 15423;

	public const int ErrCodeBotGameAssistCharSelected = 15424;

	public const int ErrCodeBotGameAssistCharNotSelected = 15425;

	public const int ErrCodeBotGameAssistCharCantDump = 15426;

	public const int ErrCodeBotGameCharNotAllowed = 15427;

	public const int ErrCodeVoteNotExist = 15451;

	public const int ErrCodeVoteNotInVoteTime = 15452;

	public const int ErrCodeVotePointNotEnough = 15453;

	public const int ErrCodeVotePlayerLevelNotArrive = 15454;

	public const int ErrCodeVoteItemNotExist = 15455;

	public const int ErrCodeVoteTicketAlreadGet = 15456;

	public const int ErrCodeJiuRuProNotInPeriod = 15501;

	public const int ErrCodeJiuRuProLevelError = 15502;

	public const int ErrCodeJiuRuProAffixNotSupport = 15503;

	public const int ErrCodeJiuRuProAffixMore = 15504;

	public const int ErrCodeCelebrityStoryNotEntryId = 15551;

	public const int ErrCodeCelebrityStoryGameNotFinish = 15552;

	public const int ErrCodeCelebrityStoryOriginNumErr = 15553;

	public const int ErrCodeCelebrityStoryOriginInvalid = 15554;

	public const int ErrCodeCelebrityStoryNoGame = 15555;

	public const int ErrCodePVPLobbyNotOpen = 15601;

	public const int ErrCodePVPLobbyInOneRoom = 15602;

	public const int ErrCodePVPLobbyNotTeamBox = 15603;

	public const int ErrCodePVPLobbyNoEmptyRoom = 15604;

	public const int ErrCodePVPLobbyRoomNotExist = 15605;

	public const int ErrCodePVPLobbyRoomPwdErr = 15606;

	public const int ErrCodePVPLobbyGradeNotReach = 15607;

	public const int ErrCodePVPLobbyRoomFull = 15608;

	public const int ErrCodePVPLobbyRoomNotJoinState = 15609;

	public const int ErrCodePVPLobbyRoomParamChanged = 15610;

	public const int ErrCodePVPLobbyTeamNotSupport = 15611;

	public const int ErrCodePVPLobbyTeamCharNumNotMatch = 15612;

	public const int ErrCodePVPLobbyCharCantUse = 15613;

	public const int ErrCodePVPLobbyRoomIgnoreChar = 15614;

	public const int ErrCodePVPLobbyNotHostUser = 15615;

	public const int ErrCodePVPLobbyRoomCantModify = 15616;

	public const int ErrCodePVPLobbyIgnoreCharMax = 15617;

	public const int ErrCodePVPLobbyRoomInBattle = 15618;

	public const int ErrCodePVPLobbyRoomNotRoomUser = 15619;

	public const int ErrCodePVPLobbyRoomCantKickSelf = 15620;

	public const int ErrCodePVPLobbyRoomOthersNotReady = 15621;

	public const int ErrCodePVPLobbyRoomNotFull = 15622;

	public const int ErrCodePVPLobbyRoomHostCantUnReady = 15623;

	public const int ErrCodePVPLobbyFormatCharsNotEnough = 15624;

	public const int ErrCodeFastUpgradeNotNeedUpgrade = 15651;

	public const int ErrCodeSimulationGameNotEntry = 15701;

	public const int ErrCodeSimulationGameTuneTitleNotExist = 15702;

	public const int ErrCodeSimulationGameTuneTitleNotUnlock = 15703;

	public const int ErrCodeSimulationGameActorNotExist = 15704;

	public const int ErrCodeSimulationGameActorNotUnlock = 15705;

	public const int ErrCodeSimulationGameActorNotRecruited = 15706;

	public const int ErrCodeSimulationGameActorAlreadyAssigned = 15707;

	public const int ErrCodeSimulationGameShowConditionNotMatch = 15708;

	public const int ErrCodeSimulationGameNoActorToRecruit = 15709;

	public const int ErrCodeSimulationGameRecruitNeedMoreInCome = 15710;

	public const int ErrCodeSimulationGameTechNotExist = 15711;

	public const int ErrCodeSimulationGameTechMaxLevel = 15712;

	public const int ErrCodeSimulationGameTechUpgradeNeedMoreInCome = 15713;

	public const int ErrCodeSimulationGameCommentNotExist = 15714;

	public const int ErrCodeSimulationGameCommentNotUnlock = 15715;

	public const int ErrCodeSimulationGameCommentAlreadyLiked = 15716;

	public const int ErrCodeSimulationGameDayMax = 15717;

	public const int ErrCodeSimulationGameActorNotAssigned = 15718;

	public const int ErrCodeSimulationGameNotCanShowTuneTitle = 15719;

	public const int ErrCodeSimulationGameActorTooMuch = 15720;

	public const int ErrCodeWuDaoCupEntryNotFound = 15751;

	public const int ErrCodeWuDaoCupEntryNotOpen = 15752;

	public const int ErrCodeWuDaoCupLevelNotFound = 15753;

	public const int ErrCodeWuDaoCupDifficultyNotFound = 15754;

	public const int ErrCodeWuDaoCupSectNotFound = 15755;

	public const int ErrCodeWuDaoCupLevelNotInEntry = 15756;

	public const int ErrCodeWuDaoCupDifficultyMismatch = 15757;

	public const int ErrCodeWuDaoCupLevelAlreadyFinished = 15758;

	public const int ErrCodeWuDaoCupProsperityNotMatch = 15759;

	public const int ErrCodeWuDaoCupPreSectNotPassed = 15760;

	public const int ErrCodeWuDaoCupNeedResetForUpgrade = 15761;

	public const int ErrCodeWuDaoCupCannotSweep = 15762;

	public const int ErrCodeWuDaoCupCannotSweepChallenge = 15763;

	public const int ErrCodeWuDaoCupChampionSectNotFinished = 15764;

	public const int ErrCodeWuDaoCupChampionInvalidChar = 15765;

	public const int ErrCodeWuDaoCupChampionCareerBanned = 15766;

	public const int ErrCodeWuDaoCupChampionBuffNotFound = 15767;

	public const int ErrCodeWuDaoCupCareerBanned = 15768;

	public const int ErrCodeWuDaoCupCareerActorOverflow = 15769;

	public const int ErrCodeWuDaoCupEntryNotMatch = 15770;

	public const int ErrCodeWuDaoCupSectAlreadyFinish = 15771;

	public const int ErrCodeSixXuanXuLevelConfigNotFound = 16101;

	public const int ErrCodeSixXuanXuLevelNotChallenge = 16102;

	public const int ErrCodeSixXuanXuChallengeRecordNotFound = 16103;

	public const int ErrCodeSixXuanXuLevelGroupNotMatch = 16104;

	public const int ErrCodeSixXuanXuPreLevelNotCompleted = 16105;

	public const int ErrCodeSixXuanXuEntryConfigNotFound = 16106;

	public const int ErrCodeSixXuanXuEntryNotOpen = 16107;

	public const int ErrCodeSixXuanXuEntryDataNotFound = 16108;

	public const int ErrCodeSixXuanXuTalismanSlotNotUnlocked = 16109;

	public const int ErrCodeSixXuanXuTalismanConfigNotFound = 16110;

	public const int ErrCodeSixXuanXuTalismanGroupNotMatch = 16111;

	public const int ErrCodeSixXuanXuTalismanNotUnlocked = 16112;

	public const int ErrCodeSixXuanXuTalismanAlreadyEquipped = 16113;

	public const int ErrCodeSixXuanXuTalismanDisableOthers = 16114;

	public const int ErrCodeSixXuanXuLevelUnlockTimeNotReached = 16115;

	public const int ErrCodeTaiWuXiShuaiEntryConfigNotFound = 16151;

	public const int ErrCodeTaiWuXiShuaiEntryNotOpen = 16152;

	public const int ErrCodeTaiWuXiShuaiEntryDataNotFound = 16153;

	public const int ErrCodeTaiWuXiShuaiMapConfigNotFound = 16154;

	public const int ErrCodeTaiWuXiShuaiMapNotInEntry = 16155;

	public const int ErrCodeTaiWuXiShuaiMapNotOpen = 16156;

	public const int ErrCodeTaiWuXiShuaiCatchNodeConfigNotFound = 16157;

	public const int ErrCodeTaiWuXiShuaiCatchNodeNotInMap = 16158;

	public const int ErrCodeTaiWuXiShuaiCatchCountNotEnough = 16159;

	public const int ErrCodeTaiWuXiShuaiCricketJarFull = 16160;

	public const int ErrCodeTaiWuXiShuaiCaptureSessionNotFound = 16161;

	public const int ErrCodeTaiWuXiShuaiCaptureSessionExpired = 16162;

	public const int ErrCodeTaiWuXiShuaiCaptureGridInvalid = 16163;

	public const int ErrCodeTaiWuXiShuaiCricketPoolConfigNotFound = 16164;

	public const int ErrCodeTaiWuXiShuaiToolConfigNotFound = 16165;

	public const int ErrCodeTaiWuXiShuaiToolLimitExceeded = 16166;

	public const int ErrCodeTaiWuXiShuaiCricketNotFound = 16167;

	public const int ErrCodeTaiWuXiShuaiCricketCannotIdentify = 16168;

	public const int ErrCodeTaiWuXiShuaiIdentifyConfigNotFound = 16169;

	public const int ErrCodeTaiWuXiShuaiHandbookRewardConfigNotFound = 16170;

	public const int ErrCodeTaiWuXiShuaiHandbookRewardNotSatisfied = 16171;

	public const int ErrCodeTaiWuXiShuaiHandbookRewardAlreadyReceived = 16172;

	public const int ErrCodeTaiWuXiShuaiMasterNodeConfigNotFound = 16173;

	public const int ErrCodeTaiWuXiShuaiMasterNodeNotInMap = 16174;

	public const int ErrCodeTaiWuXiShuaiTreasureNodeConfigNotFound = 16175;

	public const int ErrCodeTaiWuXiShuaiTreasureNodeNotInMap = 16176;

	public const int ErrCodeTaiWuXiShuaiTreasureNodeAlreadyReceived = 16177;

	public const int ErrCodeTaiWuXiShuaiNodeConfigNotFound = 16178;

	public const int ErrCodeTaiWuXiShuaiNodeTypeNotMatch = 16179;

	public const int ErrCodeTaiWuXiShuaiCaptureSessionAlreadyRunning = 16180;

	public const int ErrCodeTaiWuXiShuaiToolBuyCountInvalid = 16181;

	public const int ErrCodeTaiWuXiShuaiToolNotEnough = 16182;

	public const int ErrCodeTaiWuXiShuaiBattleAttackerInvalid = 16183;

	public const int ErrCodeTaiWuXiShuaiBattleDefenderInvalid = 16184;

	public const int ErrCodeTaiWuXiShuaiBattleConstConfigNotFound = 16185;

	public const int ErrCodeTaiWuXiShuaiBattlePropConfigNotFound = 16186;

	public const int ErrCodeTaiWuXiShuaiMasterChallengeResultInvalid = 16187;

	public const int ErrCodeTaiWuXiShuaiMasterNodePassConditionNotSatisfied = 16188;

	public const int ErrCodeTaiWuXiShuaiCommonCricketListInvalid = 16189;

	public const int ErrCodeTaiWuXiShuaiCricketSellListInvalid = 16190;

	public const int ErrCodeTaiWuXiShuaiGetHandbookConditionNotSatisfied = 16191;

	public const int ErrCodeMajorBattleFieldConfigInvalid = 16201;

	public const int ErrCodeMajorBattleFieldEntryNotFound = 16202;

	public const int ErrCodeMajorBattleFieldRunAlreadyExists = 16203;

	public const int ErrCodeMajorBattleFieldRunNotFound = 16204;

	public const int ErrCodeMajorBattleFieldRunFinished = 16205;

	public const int ErrCodeMajorBattleFieldRosterInvalid = 16206;

	public const int ErrCodeMajorBattleFieldTeamNotFound = 16207;

	public const int ErrCodeMajorBattleFieldTeamDeployed = 16208;

	public const int ErrCodeMajorBattleFieldTeamNotDeployed = 16209;

	public const int ErrCodeMajorBattleFieldNoAction = 16210;

	public const int ErrCodeMajorBattleFieldPathInvalid = 16211;

	public const int ErrCodeMajorBattleFieldMoveLimit = 16212;

	public const int ErrCodeMajorBattleFieldBattleRequired = 16213;

	public const int ErrCodeMajorBattleFieldBattleNotRequired = 16214;

	public const int ErrCodeMajorBattleFieldBattleInvalid = 16215;

	public const int ErrCodeMajorBattleFieldDifficultyInvalid = 16216;

	public const int ErrCodeMajorBattleFieldRewardLocked = 16217;

	public const int ErrCodeMajorBattleFieldRewardClaimed = 16218;

	public const int ErrCodeMajorBattleFieldStateInvalid = 16219;

	public const int ErrCodeMajorBattleFieldValueOverflow = 16220;

	public const int ErrCodeMajorBattleFieldEventConflict = 16221;

	public const int ErrCodeMajorBattleFieldActivityClosed = 16222;

	public const int ErrCodeMajorBattleFieldCharacterNotOwned = 16223;

	public const int ErrCodeMajorBattleFieldSyncMismatch = 16224;

	public const int ErrCodeMajorBattleFieldRewardInvalid = 16225;

	public const int ErrCodeMajorBattleFieldTeamReturnedToday = 16226;
}
