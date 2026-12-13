using Google.Protobuf.Reflection;

namespace BlackJack.ConfigData;

public enum OperationalActivityType
{
	[OriginalName("OperationalActivityType_None")]
	OperationalActivityType_None = 0,
	[OriginalName("OperationalActivityType_PlayerLevelUp")]
	OperationalActivityType_PlayerLevelUp = 1,
	[OriginalName("OperationalActivityType_AccumulateDaysLogin")]
	OperationalActivityType_AccumulateDaysLogin = 2,
	[OriginalName("OperationalActivityType_Survey")]
	OperationalActivityType_Survey = 3,
	[OriginalName("OperationalActivityType_WeChatOfficialAccountsFollow")]
	OperationalActivityType_WeChatOfficialAccountsFollow = 4,
	[OriginalName("OperationalActivityType_FateTurntableActivity")]
	OperationalActivityType_FateTurntableActivity = 5,
	[OriginalName("OperationalActivityType_RechargeRebates")]
	OperationalActivityType_RechargeRebates = 6,
	[OriginalName("OperationalActivityType_FirstRechargeGift")]
	OperationalActivityType_FirstRechargeGift = 7,
	[OriginalName("OperationalActivityType_MonthCardBuy")]
	OperationalActivityType_MonthCardBuy = 8,
	[OriginalName("OperationalActivityType_AppointmenteActivity")]
	OperationalActivityType_AppointmenteActivity = 9,
	[OriginalName("OperationalActivityType_SelectCard")]
	OperationalActivityType_SelectCard = 10,
	[OriginalName("OperationalActivityType_UnrealSea")]
	OperationalActivityType_UnrealSea = 11,
	[OriginalName("OperationalActivityType_RechargeAnnoncement")]
	OperationalActivityType_RechargeAnnoncement = 12,
	[OriginalName("OperationalActivityType_RechargeBenefit")]
	OperationalActivityType_RechargeBenefit = 13,
	[OriginalName("OperationalActivityType_WindowJump")]
	OperationalActivityType_WindowJump = 14,
	[OriginalName("OperationalActivityType_StrangeMaze")]
	OperationalActivityType_StrangeMaze = 15,
	[OriginalName("OperationalActivityType_WebActivityJump")]
	OperationalActivityType_WebActivityJump = 16,
	[OriginalName("OperationalActivityType_ShareActivity")]
	OperationalActivityType_ShareActivity = 17,
	[OriginalName("OperationalActivityType_MotseTheroy")]
	OperationalActivityType_MotseTheroy = 18,
	[OriginalName("OperationalActivityType_BackFlow")]
	OperationalActivityType_BackFlow = 19,
	[OriginalName("OperationalActivityType_OldRegion")]
	OperationalActivityType_OldRegion = 20,
	[OriginalName("OperationalActivityType_Buddha")]
	OperationalActivityType_Buddha = 21,
	[OriginalName("OperationalActivityType_WorldMapNew")]
	OperationalActivityType_WorldMapNew = 22,
	[OriginalName("OperationalActivityType_RiftNew")]
	OperationalActivityType_RiftNew = 23,
	[OriginalName("OperationalActivityType_OldRegionNew")]
	OperationalActivityType_OldRegionNew = 24,
	[OriginalName("OperationalActivityType_PeakArena")]
	OperationalActivityType_PeakArena = 25,
	[OriginalName("OperationalActivityType_XianJian")]
	OperationalActivityType_XianJian = 26,
	[OriginalName("OperationalActivityType_BattlePass")]
	OperationalActivityType_BattlePass = 27,
	[OriginalName("OperationalActivityType_DiceTable")]
	OperationalActivityType_DiceTable = 28,
	[OriginalName("OperationalActivityType_NoviceSpeed")]
	OperationalActivityType_NoviceSpeed = 29,
	[OriginalName("OperationalActivityType_ClimbTower")]
	OperationalActivityType_ClimbTower = 30,
	[OriginalName("OperationalActivityType_HeroSkin")]
	OperationalActivityType_HeroSkin = 31,
	[OriginalName("OperationalActivityType_SoulRemake")]
	OperationalActivityType_SoulRemake = 32,
	[OriginalName("OperationalActivityType_AlipayActivity")]
	OperationalActivityType_AlipayActivity = 33,
	[OriginalName("OperationalActivityType_OmenSelectCard")]
	OperationalActivityType_OmenSelectCard = 34,
	[OriginalName("OperationalActivityType_RechargeStore")]
	OperationalActivityType_RechargeStore = 35,
	[OriginalName("OperationalActivityType_JiuruTower")]
	OperationalActivityType_JiuruTower = 36,
	[OriginalName("OperationalActivityType_Delegate")]
	OperationalActivityType_Delegate = 37,
	[OriginalName("OperationalActivityType_Store")]
	OperationalActivityType_Store = 38,
	[OriginalName("OperationalActivityType_Uncharted")]
	OperationalActivityType_Uncharted = 39,
	[OriginalName("OperationalActivityType_SpringFestival")]
	OperationalActivityType_SpringFestival = 40,
	[OriginalName("OperationalActivityType_SpringFestivalMakeMoney")]
	OperationalActivityType_SpringFestivalMakeMoney = 41,
	[OriginalName("OperationalActivityType_SpringFestivalLionDance")]
	OperationalActivityType_SpringFestivalLionDance = 42,
	[OriginalName("OperationalActivityType_SpringFestivalWordsAuspicious")]
	OperationalActivityType_SpringFestivalWordsAuspicious = 43,
	[OriginalName("OperationalActivityType_QianNv")]
	OperationalActivityType_QianNv = 44,
	[OriginalName("OperationalActivityType_WeekFund")]
	OperationalActivityType_WeekFund = 45,
	[OriginalName("OperationalActivityType_DivineWeapon")]
	OperationalActivityType_DivineWeapon = 46,
	[OriginalName("OperationalActivityType_EnchantmentScrollSelect")]
	OperationalActivityType_EnchantmentScrollSelect = 47,
	[OriginalName("OperationalActivityType_GuildConvene")]
	OperationalActivityType_GuildConvene = 48,
	[OriginalName("OperationalActivityType_FreeTenSelect")]
	OperationalActivityType_FreeTenSelect = 49,
	[OriginalName("OperationalActivityType_Anniversary")]
	OperationalActivityType_Anniversary = 50,
	[OriginalName("OperationalActivityType_BaoQingTian")]
	OperationalActivityType_BaoQingTian = 51,
	[OriginalName("OperationalActivityType_CustomGift")]
	OperationalActivityType_CustomGift = 52,
	[OriginalName("OperationalActivityType_BossChallengeEx")]
	OperationalActivityType_BossChallengeEx = 53,
	[OriginalName("OperationalActivityType_ArcaneSkill")]
	OperationalActivityType_ArcaneSkill = 54,
	[OriginalName("OperationalActivityType_CliqueChallenge")]
	OperationalActivityType_CliqueChallenge = 55,
	[OriginalName("OperationalActivityType_GreenSnake")]
	OperationalActivityType_GreenSnake = 56,
	[OriginalName("OperationalActivityType_AbysslChallenge")]
	OperationalActivityType_AbysslChallenge = 57,
	[OriginalName("OperationalActivityType_RechargeSign")]
	OperationalActivityType_RechargeSign = 58,
	[OriginalName("OperationalActivityType_PinBallMachine")]
	OperationalActivityType_PinBallMachine = 59,
	[OriginalName("OperationalActivityType_SpringFestivalLevel")]
	OperationalActivityType_SpringFestivalLevel = 60,
	[OriginalName("OperationalActivityType_FestivalLimit")]
	OperationalActivityType_FestivalLimit = 61,
	[OriginalName("OperationalActivityType_LimitTimeDiscount")]
	OperationalActivityType_LimitTimeDiscount = 62,
	[OriginalName("OperationalActivityType_SwordCompetition")]
	OperationalActivityType_SwordCompetition = 63,
	[OriginalName("OperationalActivityType_TianDiZhanJi")]
	OperationalActivityType_TianDiZhanJi = 64,
	[OriginalName("OperationalActivityType_MultiDrop")]
	OperationalActivityType_MultiDrop = 65,
	[OriginalName("OperationalActivityType_QuShuiLiuShang")]
	OperationalActivityType_QuShuiLiuShang = 66,
	[OriginalName("OperationalActivityType_FeiHuaLing")]
	OperationalActivityType_FeiHuaLing = 67,
	[OriginalName("OperationalActivityType_DunHuang")]
	OperationalActivityType_DunHuang = 68,
	[OriginalName("OperationalActivityType_TearLessGate")]
	OperationalActivityType_TearLessGate = 69,
	[OriginalName("OperationalActivityType_FreshLevel")]
	OperationalActivityType_FreshLevel = 70,
	[OriginalName("OperationalActivityType_Fish")]
	OperationalActivityType_Fish = 71,
	[OriginalName("OperationalActivityType_FaBao")]
	OperationalActivityType_FaBao = 72,
	[OriginalName("OperationalActivityType_LinearGift")]
	OperationalActivityType_LinearGift = 73,
	[OriginalName("OperationalActivityType_YunShan")]
	OperationalActivityType_YunShan = 74,
	[OriginalName("OperationalActivityType_ShilipoGame")]
	OperationalActivityType_ShilipoGame = 75,
	[OriginalName("OperationalActivityType_FuYunZhaoLu")]
	OperationalActivityType_FuYunZhaoLu = 76,
	[OriginalName("OperationalActivityType_FaBaoShow")]
	OperationalActivityType_FaBaoShow = 77,
	[OriginalName("OperationalActivityType_SelfBuildMain")]
	OperationalActivityType_SelfBuildMain = 78,
	[OriginalName("OperationalActivityType_SouShenMain")]
	OperationalActivityType_SouShenMain = 79,
	[OriginalName("OperationalActivityType_XiyouStory")]
	OperationalActivityType_XiyouStory = 80,
	[OriginalName("OperationalActivityType_SouShenPVPMain")]
	OperationalActivityType_SouShenPVPMain = 81,
	[OriginalName("OperationalActivityType_SouShenSelectCard")]
	OperationalActivityType_SouShenSelectCard = 82,
	[OriginalName("OperationalActivityType_XiyouRogue")]
	OperationalActivityType_XiyouRogue = 83,
	[OriginalName("OperationalActivityType_SouShenActiveTask")]
	OperationalActivityType_SouShenActiveTask = 84,
	[OriginalName("OperationalActivityType_RiftReview")]
	OperationalActivityType_RiftReview = 85,
	[OriginalName("OperationalActivityType_CharacterExclusiveMaterialExchange")]
	OperationalActivityType_CharacterExclusiveMaterialExchange = 86,
	[OriginalName("OperationalActivityType_MoziYunNiHeJi")]
	OperationalActivityType_MoziYunNiHeJi = 87,
	[OriginalName("OperationalActivityType_JiuruCompanion")]
	OperationalActivityType_JiuruCompanion = 88,
	[OriginalName("OperationalActivityType_ManHuang")]
	OperationalActivityType_ManHuang = 89,
	[OriginalName("OperationalActivityType_ShenLinJinDanZengLi")]
	OperationalActivityType_ShenLinJinDanZengLi = 90,
	[OriginalName("OperationalActivityType_DianCang")]
	OperationalActivityType_DianCang = 91,
	[OriginalName("OperationalActivityType_FaBaoChallenge")]
	OperationalActivityType_FaBaoChallenge = 92,
	[OriginalName("OperationalActivityType_NanKeYiMeng")]
	OperationalActivityType_NanKeYiMeng = 93,
	[OriginalName("OperationalActivityType_EightDiagram")]
	OperationalActivityType_EightDiagram = 94,
	[OriginalName("OperationalActivityType_FaBaoAttachEnergy")]
	OperationalActivityType_FaBaoAttachEnergy = 95,
	[OriginalName("OperationalActivityType_DoubleRecharge")]
	OperationalActivityType_DoubleRecharge = 96,
	[OriginalName("OperationalActivityType_AbyssReappear")]
	OperationalActivityType_AbyssReappear = 97,
	[OriginalName("OperationalActivityType_ActivityIntegrationEntry")]
	OperationalActivityType_ActivityIntegrationEntry = 98,
	[OriginalName("OperationalActivityType_FengShen")]
	OperationalActivityType_FengShen = 99,
	[OriginalName("OperationalActivityType_CloudGallery")]
	OperationalActivityType_CloudGallery = 100,
	[OriginalName("OperationalActivityType_CliqueChallengeSparringMatch")]
	OperationalActivityType_CliqueChallengeSparringMatch = 101,
	[OriginalName("OperationalActivityType_FengShenStory")]
	OperationalActivityType_FengShenStory = 102,
	[OriginalName("OperationalActivityType_CliqueChallengeSMatchChallenge")]
	OperationalActivityType_CliqueChallengeSMatchChallenge = 103,
	[OriginalName("OperationalActivityType_CliqueChallengeSMatchOPATShow")]
	OperationalActivityType_CliqueChallengeSMatchOPATShow = 104,
	[OriginalName("OperationalActivityType_Crossword")]
	OperationalActivityType_Crossword = 105,
	[OriginalName("OperationalActivityType_AccumulateSelectCard")]
	OperationalActivityType_AccumulateSelectCard = 106,
	[OriginalName("OperationalActivityType_HotSpring")]
	OperationalActivityType_HotSpring = 107,
	[OriginalName("OperationalActivityType_ExchangeStore")]
	OperationalActivityType_ExchangeStore = 108,
	[OriginalName("OperationalActivityType_StrangeMaze2")]
	OperationalActivityType_StrangeMaze2 = 109,
	[OriginalName("OperationalActivityType_SuHunShow")]
	OperationalActivityType_SuHunShow = 110,
	[OriginalName("OperationalActivityType_SoulAbyssNewHardShow")]
	OperationalActivityType_SoulAbyssNewHardShow = 111,
	[OriginalName("OperationalActivityType_AccumulateDaysLoginV2")]
	OperationalActivityType_AccumulateDaysLoginV2 = 112,
	[OriginalName("OperationalActivityType_SelectWishJewelry")]
	OperationalActivityType_SelectWishJewelry = 113,
	[OriginalName("OperationalActivityType_JiangHuShouJi")]
	OperationalActivityType_JiangHuShouJi = 114,
	[OriginalName("OperationalActivityType_GDTribulation")]
	OperationalActivityType_GDTribulation = 115,
	[OriginalName("OperationalActivityType_RelicBattle")]
	OperationalActivityType_RelicBattle = 116,
	[OriginalName("OperationalActivityType_PeakArenaProtectStar")]
	OperationalActivityType_PeakArenaProtectStar = 117,
	[OriginalName("OperationalActivityType_PeakArenaExtraScore")]
	OperationalActivityType_PeakArenaExtraScore = 118,
	[OriginalName("OperationalActivityType_CTriditionalStyle")]
	OperationalActivityType_CTriditionalStyle = 119,
	[OriginalName("OperationalActivityType_RiftChallenge")]
	OperationalActivityType_RiftChallenge = 120,
	[OriginalName("OperationalActivityType_RiftNewChapter")]
	OperationalActivityType_RiftNewChapter = 121,
	[OriginalName("OperationalActivityType_CollectionPanelShow")]
	OperationalActivityType_CollectionPanelShow = 122,
	[OriginalName("OperationalActivityType_GDTribulationChallenge")]
	OperationalActivityType_GDTribulationChallenge = 123,
	[OriginalName("OperationalActivityType_BotGame")]
	OperationalActivityType_BotGame = 124,
	[OriginalName("OperationalActivityType_SwordCompetitionNewChapter")]
	OperationalActivityType_SwordCompetitionNewChapter = 125,
	[OriginalName("OperationalActivityType_Vote")]
	OperationalActivityType_Vote = 126,
	[OriginalName("OperationalActivityType_JiuRuPro")]
	OperationalActivityType_JiuRuPro = 127,
	[OriginalName("OperationalActivityType_CelebrityStory")]
	OperationalActivityType_CelebrityStory = 128,
	[OriginalName("OperationalActivityType_PVPLobby")]
	OperationalActivityType_PVPLobby = 129,
	[OriginalName("OperationalActivityType_LibaiStory")]
	OperationalActivityType_LibaiStory = 130,
	[OriginalName("OperationalActivityType_BotGameAssistance")]
	OperationalActivityType_BotGameAssistance = 131,
	[OriginalName("OperationalActivityType_CharacterSkinReClaim")]
	OperationalActivityType_CharacterSkinReClaim = 132,
	[OriginalName("OperationalActivityType_SpringFestivalShiTang")]
	OperationalActivityType_SpringFestivalShiTang = 133,
	[OriginalName("OperationalActivityType_ReinforceSkill")]
	OperationalActivityType_ReinforceSkill = 134,
	[OriginalName("OperationalActivityType_UnrealSeaAnniversary")]
	OperationalActivityType_UnrealSeaAnniversary = 135,
	[OriginalName("OperationalActivityType_SimulationGame")]
	OperationalActivityType_SimulationGame = 136,
	[OriginalName("OperationalActivityType_UnrealSeaSanGuo")]
	OperationalActivityType_UnrealSeaSanGuo = 137,
	[OriginalName("OperationalActivityType_WuDaoCup")]
	OperationalActivityType_WuDaoCup = 138,
	[OriginalName("OperationalActivityType_SixXuanXu")]
	OperationalActivityType_SixXuanXu = 140,
	[OriginalName("OperationalActivityType_TaiWuXiShuai")]
	OperationalActivityType_TaiWuXiShuai = 141,
	[OriginalName("OperationalActivityType_KongShanLaiKe")]
	OperationalActivityType_KongShanLaiKe = 142,
	[OriginalName("OperationalActivityType_NoNameBook")]
	OperationalActivityType_NoNameBook = 143,
	[OriginalName("OperationalActivityType_MajorBattleField")]
	OperationalActivityType_MajorBattleField = 144
}
