using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Guild.Client;
using BlackJack.ProjectU.Protocol;
using FixMath.NET;
using ProjectU.LogicComp.Comp.Base;
using ProjectU.LogicComp.Comp.Client;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Client;

public class GamePlayer : GamePlayerBase, IGamePlayer, IGamePlayerMajorBattleField, IGamePlayerMajorBattleFieldBase, IGamePlayerFund, IGamePlayerFundBase, IGamePlayerBossChallengeEx, IGamePlayerBossChallengeExBase, IGamePlayerTianDiZhanJi, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiJourney, IGamePlayerTianDiJourneyBase, IGamePlayerTearlessGate, IGamePlayerTearlessGateBase, IGamePlayerDunHuangMural, IGamePlayerDunHuangMuralBase, IGamePlayerFish, IGamePlayerFishBase, IGamePlayerYunShan, IGamePlayerYunShanBase, IGamePlayerBackFlow, IGamePlayerBackFlowBase, IGamePlayerProgressReward, IGamePlayerProgressRewardBase, IGamePlayerCustomizedCharacter, IGamePlayerCustomizedCharacterBase, IGamePlayerSelfBuildSect, IGamePlayerSelfBuildSectBase, IGamePlayerPreviewLevel, IGamePlayerPreviewLevelBase, IGamePlayerSouShen, IGamePlayerSouShenBase, IGamePlayerAppoint, IGamePlayerAppointBase, IGamePlayerXiyou, IGamePlayerXiyouBase, IGamePlayerEquipSeparator, IGamePlayerEquipSeparatorBase, IGamePlayerStarShift, IGamePlayerStarShiftBase, IGamePlayerRiftReview, IGamePlayerRiftReviewBase, IGamePlayerJiuruCompanion, IGamePlayerJiuruCompanionBase, IGamePlayerULRBox, IGamePlayerULRBoxBase, IGamePlayerFaBaoChallenge, IGamePlayerFaBaoChallengeBase, IGamePlayerEightDiagram, IGamePlayerEightDiagramBase, IGamePlayerAbyssReappear, IGamePlayerAbyssReappearBase, IGamePlayerCloudGallery, IGamePlayerCloudGalleryBase, IGamePlayerFengShen, IGamePlayerFengShenBase, IGamePlayerCrossword, IGamePlayerCrosswordBase, IGamePlayerHotSpring, IGamePlayerHotSpringBase, IGamePlayerSelectWishJewelry, IGamePlayerSelectWishJewelryBase, IGamePlayerGDTribulation, IGamePlayerGDTribulationBase, IGamePlayerRelicBattle, IGamePlayerRelicBattleBase, IGamePlayerCTriditionalStyle, IGamePlayerCTriditionalStyleBase, IGamePlayerBotGame, IGamePlayerBotGameBase, IGamePlayerVote, IGamePlayerVoteBase, IGamePlayerJiuRuPro, IGamePlayerJiuRuProBase, IGamePlayerCelebrityStory, IGamePlayerCelebrityStoryBase, IGamePlayerStorySummary, IGamePlayerStorySummaryBase, IGamePlayerOldWorldClassic, IGamePlayerOldWorldClassicBase, IGamePlayerSimulationGame, IGamePlayerSimulationGameBase, IGamePlayerBase, IGamePlayerBasicCtxBase, IGamePlayerEventDispatcherBase, IGamePlayerWorldMapBase, IGamePlayerCharacterBase, IGamePlayerRiftBase, IGamePlayerBattleBase, IGamePlayerSelectCardBase, IGamePlayerBagBase, IGamePlayerMailBase, IGamePlayerChatBase, IGamePlayerFriendBase, IGamePlayerDelegateMissionBase, IGamePlayerPrestigeBase, IGamePlayerEveryDaySignBase, IGamePlayerArenaBase, IGamePlayerPushBase, IGamePlayerMissionBase, IGamePlayerDataStatisticsBase, IGamePlayerGMCmdBase, IGamePlayerFixedStoreBase, IGamePlayerRandomStoreBase, IGamePlayerFuncOpenBase, IGamePlayerSecretsDailyCopyBase, IGamePlayerSummaryBase, IGamePlayerComposeBase, IGamePlayerTeamBase, IGamePlayerCampsiteBase, IGamePlayerConditionBase, IGamePlayerSurveyBase, IGamePlayerDanmakuBase, IGamePlayerGuildBase, IGamePlayerRankingListBase, IGamePlayerCommentBase, IGamePlayerMountainBase, IGamePlayerCliqueManualBase, IGamePlayerShrineBase, IGamePlayerHalloweenBase, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerShareBookBase, IGamePlayerClientFuncEntryBase, IGamePlayerCharSimpleInfoBase, IGamePlayerUseItemBase, IGamePlayerResourceBase, IGamePlayerGiftStoreBase, IGamePlayerRechargeStoreBase, IGamePlayerUnrealSeaBase, IGamePlayerFuncLockBase, IGamePlayerMotseTheoryBase, IGamePlayerExchangeStoreBase, IGamePlayerChasmBase, IGamePlayerOldRegionBase, IGamePlayerBuddhaBase, IGamePlayerSoulPlanBase, IGamePlayerActivityCampBase, IGamePlayerShilipoGameBase, IGamePlayerBossChallengeBase, IGamePlayerBattlePassBase, IGamePlayerDiceBase, IGamePlayerClimbTowerBase, IGamePlayerJiuruTowerBase, IGamePlayerPeakArenaBase, IGamePlayerGuildBattleBase, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerBaoQingTianBase, IGamePlayerCliqueChallengeBase, IGamePlayerAbysslChallengeBase, IGamePlayerRaffleBase, IGamePlayerSwordCompetitionBase, IGamePlayerJewelryPlanBase, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerBasicCtx, IGamePlayerEventDispatcher, IGamePlayerWorldMap, IGamePlayerCharacter, IGamePlayerBag, IGamePlayerUseItem, IGamePlayerGMCmd, IGamePlayerBattle, IGamePlayerRift, IGamePlayerSelectedCard, IGamePlayerMail, IGamePlayerChat, IGamePlayerFriend, IGamePlayerDelegateMission, IGamePlayerPrestige, IGamePlayerEveryDaySign, IGamePlayerArena, IGamePlayerPeakArena, IGamePlayerPush, IGamePlayerMission, IGamePlayerDataStatistics, IGamePlayerFixedStore, IGamePlayerRandomStore, IGamePlayerSecretsDailyCopy, IGamePlayerFuncOpen, IGamePlayerSummary, IGamePlayerCompose, IGamePlayerTeam, IGamePlayerSurvey, IGamePlayerCampsite, IGamePlayerRedPoint, IGamePlayerRedPointBase, IGamePlayerDanmaku, IGamePlayerGuild, IGamePlayerRankingList, IGamePlayerComment, IGamePlayerCliqueManual, IGamePlayerMountain, IGamePlayerShrine, IGamePlayerHalloween, IGamePlayerOperationalActivity, IGamePlayerShareBook, IGamePlayerClientFuncEntry, IGamePlayerCharSimpleInfo, IGamePlayerResource, IGamePlayerGiftStore, IGamePlayerRechargeStore, IGamePlayerUnrealSea, IGamePlayerFuncLock, IGamePlayerMotseTheory, IGamePlayerExchangeStore, IGamePlayerChasm, IGamePlayerOldRegion, IGamePlayerBuddha, IGamePlayerSoulPlan, IGamePlayerActivityCamp, IGamePlayerShilipoGame, IGamePlayerBossChallenge, IGamePlayerBattlePass, IGamePlayerDice, IGamePlayerClimbTower, IGamePlayerJiuruTower, IGamePlayerGuildBattle, IGamePlayerHome, IGamePlayerCliqueChallenge, IGamePlayerAbysslChallenge, IGamePlayerRaffle, IGamePlayerSwordCompetition, IGamePlayerJewelryPlan, IGamePlayerFaBao, IGamePlayerSixXuanXu, IGamePlayerSixXuanXuBase, IGamePlayerTaiWuXiShuai, IGamePlayerTaiWuXiShuaiBase, IGamePlayerEnv, IGamePlayerEnvBase
{
	private GamePlayerCompBasicCtx _0024SGb;

	private GamePlayerCompEventDispatcher _0024tGb;

	private GamePlayerCompWorldMap _0024TGb;

	private GamePlayerCompEventPipe _0024uGb;

	private GamePlayerCompCharacter _0024UGb;

	private GamePlayerCompBag _0024vGb;

	private GamePlayerCompUseItem _0024VGb;

	private GamePlayerCompGMCmd _0024wGb;

	private GamePlayerCompBattle _0024WGb;

	private GamePlayerCompRift _0024xGb;

	private GamePlayerCompSelectCard _0024XGb;

	private GamePlayerCompMail _0024yGb;

	private GamePlayerCompChat _0024YGb;

	private GamePlayerCompFriend _0024zGb;

	private GamePlayerCompDelegateMission _0024ZGb;

	private GamePlayerCompPrestige _0024ahb;

	private GamePlayerCompEveryDaySign _0024Ahb;

	private GamePlayerCompArena _0024bhb;

	private GamePlayerCompPeakArena _0024Bhb;

	private GamePlayerCompPush _0024chb;

	private GamePlayerCompMission _0024Chb;

	private GamePlayerCompDataStatistics _0024dhb;

	private IGamePlayerCompFixedStore _0024Dhb;

	private IGamePlayerCompRandomStore _0024ehb;

	private IGamePlayerCompSecretsDailyCopy _0024Ehb;

	private IGamePlayerCompCompose _0024fhb;

	private IGamePlayerCompFuncOpen _0024Fhb;

	private IGamePlayerCompSummary _0024ghb;

	private IGamePlayerCompTeam _0024Ghb;

	private IGamePlayerCompSurvey _0024hhb;

	private IGamePlayerCompCampsite _0024Hhb;

	private IGamePlayerCompCondition _0024ihb;

	private IGamePlayerRedPoint _0024Ihb;

	private IGamePlayerCompDanmaku _0024jhb;

	private IGamePlayerCompGuild _0024Jhb;

	private IGamePlayerCompRankingList _0024khb;

	private IGamePlayerCompComment _0024Khb;

	private IGamePlayerCliqueManual _0024lhb;

	private IGamePlayerCompMountain _0024Lhb;

	private IGamePlayerCompShrine _0024mhb;

	private IGamePlayerCompHalloween _0024Mhb;

	private IGamePlayerCompOperationalActivity _0024nhb;

	private IGamePlayerCompShareBook _0024Nhb;

	private IGamePlayerCompMessageNotification _0024ohb;

	private IGamePlayerCompClientFuncEntry _0024Ohb;

	private IGamePlayerCompCharSimpleInfo _0024phb;

	private IGamePlayerCompResource _0024Phb;

	private IGamePlayerCompGiftStore _0024qhb;

	private IGamePlayerCompRechargeStore _0024Qhb;

	private IGamePlayerCompUnrealSea _0024rhb;

	private IGamePlayerCompFuncLock _0024Rhb;

	private IGamePlayerCompMotseTheory _0024shb;

	private IGamePlayerCompExchangeStore _0024Shb;

	private IGamePlayerCompChasm _0024thb;

	private IGamePlayerCompOldRegion _0024Thb;

	private IGamePlayerCompBuddha _0024uhb;

	private IGamePlayerCompSoulPlan _0024Uhb;

	private IGamePlayerCompActivityCamp _0024vhb;

	private IGamePlayerCompShilipoGame _0024Vhb;

	private IGamePlayerCompBossChallenge _0024whb;

	private IGamePlayerCompBattlePass _0024Whb;

	private IGamePlayerCompDice _0024xhb;

	private IGamePlayerClimbTower _0024Xhb;

	private IGamePlayerJiuruTower _0024yhb;

	private IGamePlayerCompFund _0024Yhb;

	private IGamePlayerGuildBattle _0024zhb;

	private IGamePlayerCompHome _0024Zhb;

	private IGamePlayerCompBaoQingTian _0024aHb;

	private IGamePlayerCompBossChallengeEx _0024AHb;

	private IGamePlayerCompCliqueChallenge _0024bHb;

	private IGamePlayerCompAbysslChallenge _0024BHb;

	private IGamePlayerCompRaffle _0024cHb;

	private IGamePlayerCompSwordCompetition _0024CHb;

	private IGamePlayerCompJewelryPlan _0024dHb;

	private IGamePlayerCompTianDiZhanJi _0024DHb;

	private IGamePlayerCompTianDiJourney _0024eHb;

	private IGamePlayerCompTearlessGate _0024EHb;

	private IGamePlayerCompDunHuangMural _0024fHb;

	private IGamePlayerCompFish _0024FHb;

	private IGamePlayerCompFaBao _0024gHb;

	private IGamePlayerCompYunShan _0024GHb;

	private IGamePlayerCompBackFlow _0024hHb;

	private IGamePlayerCompProgressReward _0024HHb;

	private IGamePlayerCompCustomizedCharacter _0024iHb;

	private IGamePlayerCompSelfBuildSect _0024IHb;

	private IGamePlayerCompPreviewLevel _0024jHb;

	private IGamePlayerCompSouShen _0024JHb;

	private IGamePlayerCompAppoint _0024kHb;

	private IGamePlayerCompXiyou _0024KHb;

	private IGamePlayerCompEquipSeparator _0024lHb;

	private IGamePlayerCompStarShift _0024LHb;

	private IGamePlayerCompRiftReview _0024mHb;

	private IGamePlayerCompJiuruCompanion _0024MHb;

	private IGamePlayerCompWuDaoCup _0024nHb;

	private IGamePlayerCompULRBox _0024oHb;

	private IGamePlayerCompFaBaoChallenge _0024OHb;

	private IGamePlayerCompEightDiagram _0024pHb;

	private IGamePlayerCompAbyssReappear _0024PHb;

	private IGamePlayerCompCloudGallery _0024qHb;

	private IGamePlayerCompFengShen _0024QHb;

	private IGamePlayerCompCrossword _0024rHb;

	private IGamePlayerCompHotSpring _0024RHb;

	private IGamePlayerCompSelectWishJewelry _0024sHb;

	private IGamePlayerCompGDTribulation _0024SHb;

	private IGamePlayerCompRelicBattle _0024tHb;

	private IGamePlayerCompCTriditionalStyle _0024THb;

	private IGamePlayerCompBotGame _0024uHb;

	private IGamePlayerCompVote _0024UHb;

	private IGamePlayerCompJiuRuPro _0024vHb;

	private IGamePlayerCompCelebrityStory _0024VHb;

	private IGamePlayerCompStorySummary _0024wHb;

	private IGamePlayerCompOldWorldClassic _0024WHb;

	private IGamePlayerCompSimulationGame _0024xHb;

	private IGamePlayerCompSixXuanXu _0024XHb;

	private IGamePlayerCompTaiWuXiShuai _0024yHb;

	private DateTime _0024YHb;

	private IGamePlayerCompMajorBattleField _0024zHb;

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024bhb.ArenaTopRankPlayers;

	public GamePlayer(IDataContainerProvider p1, IGamePlayerContextEnv p2)
		: base(p1, p2)
	{
	}

	protected override void _0024bGD()
	{
		_0024vGb = _0024MyB<GamePlayerCompBag>();
		_0024uGb = _0024MyB<GamePlayerCompEventPipe>();
		_0024SGb = _0024MyB<GamePlayerCompBasicCtx>();
		_0024tGb = _0024MyB<GamePlayerCompEventDispatcher>();
		_0024TGb = _0024MyB<GamePlayerCompWorldMap>();
		_0024UGb = _0024MyB<GamePlayerCompCharacter>();
		_0024VGb = _0024MyB<GamePlayerCompUseItem>();
		_0024wGb = _0024MyB<GamePlayerCompGMCmd>();
		_0024WGb = _0024MyB<GamePlayerCompBattle>();
		_0024xGb = _0024MyB<GamePlayerCompRift>();
		_0024XGb = _0024MyB<GamePlayerCompSelectCard>();
		_0024yGb = _0024MyB<GamePlayerCompMail>();
		_0024YGb = _0024MyB<GamePlayerCompChat>();
		_0024zGb = _0024MyB<GamePlayerCompFriend>();
		_0024ZGb = _0024MyB<GamePlayerCompDelegateMission>();
		_0024ahb = _0024MyB<GamePlayerCompPrestige>();
		_0024Ahb = _0024MyB<GamePlayerCompEveryDaySign>();
		_0024chb = _0024MyB<GamePlayerCompPush>();
		_0024bhb = _0024MyB<GamePlayerCompArena>();
		_0024Bhb = _0024MyB<GamePlayerCompPeakArena>();
		_0024Chb = _0024MyB<GamePlayerCompMission>();
		_0024dhb = _0024MyB<GamePlayerCompDataStatistics>();
		_0024Dhb = _0024MyB<GamePlayerCompFixedStore>();
		_0024ehb = _0024MyB<GamePlayerCompRandomStore>();
		_0024Ehb = _0024MyB<GamePlayerCompSecretsDailyCopy>();
		_0024fhb = _0024MyB<GamePlayerCompCompose>();
		_0024Fhb = _0024MyB<GamePlayerCompFuncOpen>();
		_0024ghb = _0024MyB<GamePlayerCompSummary>();
		_0024Ghb = _0024MyB<GamePlayerCompTeam>();
		_0024hhb = _0024MyB<GamePlayerCompSurvey>();
		_0024ihb = _0024MyB<GamePlayerCompCondition>();
		_0024Hhb = _0024MyB<GamePlayerCompCampsite>();
		_0024Ihb = _0024MyB<GamePlayerCompRedPoint>();
		_0024jhb = _0024MyB<GamePlayerCompDanmaku>();
		_0024Jhb = _0024MyB<GamePlayerCompGuild>();
		_0024khb = _0024MyB<GamePlayerCompRankingList>();
		_0024Khb = _0024MyB<GamePlayerCompComment>();
		_0024lhb = _0024MyB<GamePlayerCompCliqueManual>();
		_0024Lhb = _0024MyB<GamePlayerCompMountain>();
		_0024mhb = _0024MyB<GamePlayerCompShrine>();
		_0024Mhb = _0024MyB<GamePlayerCompHalloween>();
		_0024nhb = _0024MyB<GamePlayerCompOperationalActivity>();
		_0024Nhb = _0024MyB<GamePlayerCompShareBook>();
		_0024ohb = _0024MyB<GamePlayerCompMessageNotification>();
		_0024Ohb = _0024MyB<GamePlayerCompClientFuncEntry>();
		_0024phb = _0024MyB<GamePlayerCompCharSimpleInfo>();
		_0024Phb = _0024MyB<GamePlayerCompResource>();
		_0024qhb = _0024MyB<GamePlayerCompGiftStore>();
		_0024Qhb = _0024MyB<GamePlayerCompRechargeStore>();
		_0024HHb = _0024MyB<GamePlayerCompProgressReward>();
		_0024rhb = _0024MyB<GamePlayerCompUnrealSea>();
		_0024Rhb = _0024MyB<GamePlayerCompFuncLock>();
		_0024shb = _0024MyB<GamePlayerCompMotseTheory>();
		_0024Shb = _0024MyB<GamePlayerCompExchangeStore>();
		_0024thb = _0024MyB<GamePlayerCompChasm>();
		_0024Thb = _0024MyB<GamePlayerCompOldRegion>();
		_0024uhb = _0024MyB<GamePlayerCompBuddha>();
		_0024Uhb = _0024MyB<GamePlayerCompSoulPlan>();
		_0024vhb = _0024MyB<GamePlayerCompActivityCamp>();
		_0024Vhb = _0024MyB<GamePlayerCompShilipoGame>();
		_0024whb = _0024MyB<GamePlayerCompBossChallenge>();
		_0024Whb = _0024MyB<GamePlayerCompBattlePass>();
		_0024xhb = _0024MyB<GamePlayerCompDice>();
		_0024Xhb = _0024MyB<GamePlayerCompClimbTower>();
		_0024yhb = _0024MyB<GamePlayerCompJiuruTower>();
		_0024Yhb = _0024MyB<GamePlayerCompFund>();
		_0024zhb = _0024MyB<GamePlayerCompGuildBattle>();
		_0024Zhb = _0024MyB<GamePlayerCompHome>();
		_0024aHb = _0024MyB<GamePlayerCompBaoQingTian>();
		_0024AHb = _0024MyB<GamePlayerCompBossChallengeEx>();
		_0024bHb = _0024MyB<GamePlayerCompCliqueChallenge>();
		_0024BHb = _0024MyB<GamePlayerCompAbysslChallenge>();
		_0024cHb = _0024MyB<GamePlayerCompRaffle>();
		_0024CHb = _0024MyB<GamePlayerCompSwordCompetition>();
		_0024dHb = _0024MyB<GamePlayerCompJewelryPlan>();
		_0024DHb = _0024MyB<GamePlayerCompTianDiZhanJi>();
		_0024eHb = _0024MyB<GamePlayerCompTianDiJourney>();
		_0024EHb = _0024MyB<GamePlayerCompTearlessGate>();
		_0024fHb = _0024MyB<GamePlayerCompDunHuangMural>();
		_0024FHb = _0024MyB<GamePlayerCompFish>();
		_0024gHb = _0024MyB<GamePlayerCompFaBao>();
		_0024GHb = _0024MyB<GamePlayerCompYunShan>();
		_0024hHb = _0024MyB<GamePlayerCompBackFlow>();
		_0024iHb = _0024MyB<GamePlayerCompCustomizedCharacter>();
		_0024IHb = _0024MyB<GamePlayerCompSelfBuildSect>();
		_0024jHb = _0024MyB<GamePlayerCompPreviewLevel>();
		_0024JHb = _0024MyB<GamePlayerCompSouShen>();
		_0024kHb = _0024MyB<GamePlayerCompAppoint>();
		_0024KHb = _0024MyB<GamePlayerCompXiyou>();
		_0024lHb = _0024MyB<GamePlayerCompEquipSeparator>();
		_0024LHb = _0024MyB<GamePlayerCompStarShift>();
		_0024mHb = _0024MyB<GamePlayerCompRiftReview>();
		_0024MHb = _0024MyB<GamePlayerCompJiuruCompanion>();
		_0024nHb = _0024MyB<GamePlayerCompWuDaoCup>();
		_0024oHb = _0024MyB<GamePlayerCompULRBox>();
		_0024OHb = _0024MyB<GamePlayerCompFaBaoChallenge>();
		_0024pHb = _0024MyB<GamePlayerCompEightDiagram>();
		_0024PHb = _0024MyB<GamePlayerCompAbyssReappear>();
		_0024qHb = _0024MyB<GamePlayerCompCloudGallery>();
		_0024QHb = _0024MyB<GamePlayerCompFengShen>();
		_0024rHb = _0024MyB<GamePlayerCompCrossword>();
		_0024RHb = _0024MyB<GamePlayerCompHotSpring>();
		_0024sHb = _0024MyB<GamePlayerCompSelectWishJewelry>();
		_0024SHb = _0024MyB<GamePlayerCompGDTribulation>();
		_0024tHb = _0024MyB<GamePlayerCompRelicBattle>();
		_0024THb = _0024MyB<GamePlayerCompCTriditionalStyle>();
		_0024uHb = _0024MyB<GamePlayerCompBotGame>();
		_0024UHb = _0024MyB<GamePlayerCompVote>();
		_0024vHb = _0024MyB<GamePlayerCompJiuRuPro>();
		_0024VHb = _0024MyB<GamePlayerCompCelebrityStory>();
		_0024wHb = _0024MyB<GamePlayerCompStorySummary>();
		_0024WHb = _0024MyB<GamePlayerCompOldWorldClassic>();
		_0024xHb = _0024MyB<GamePlayerCompSimulationGame>();
		_0024XHb = _0024MyB<GamePlayerCompSixXuanXu>();
		_0024zHb = _0024MyB<GamePlayerCompMajorBattleField>();
		_0024yHb = _0024MyB<GamePlayerCompTaiWuXiShuai>();
	}

	protected override void _0024BGD()
	{
		base._0024BGD();
		_0024YHb = _0024PUd();
	}

	public void _0024elB(uint p1)
	{
		if (!(_0024PUd() >= _0024YHb))
		{
			return;
		}
		int num = 5000;
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024FVd((uint)num);
		}
		_0024YHb = _0024YHb.AddMilliseconds(num);
	}

	public int _0024ElB()
	{
		return _0024SGb._0024wjD();
	}

	public int _0024flB()
	{
		return _0024SGb._0024xjD();
	}

	public void _0024nUd(string p1, bool p2)
	{
		((IGamePlayerBasicCtx)_0024SGb)._0024nUd(p1, p2);
	}

	public void _0024NUd(int p1)
	{
		((IGamePlayerBasicCtx)_0024SGb)._0024NUd(p1);
	}

	public void _0024oUd(int p1, int p2, DateTime p3, bool p4)
	{
		_0024SGb._0024oUd(p1, p2, p3, p4);
	}

	public void _0024OUd(CurrencyType p1, long p2)
	{
		_0024SGb._0024OUd(p1, p2);
	}

	public WayPointInfo _0024lED()
	{
		return _0024TGb._0024lED();
	}

	public WayPointInfo _0024LED(int p1)
	{
		return _0024TGb._0024LED(p1);
	}

	public int _0024mED()
	{
		return _0024TGb._0024mED();
	}

	public int _0024MED()
	{
		return _0024TGb._0024MED();
	}

	public int _0024nED(int p1)
	{
		return _0024TGb._0024nED(p1);
	}

	public int _0024NED()
	{
		return _0024TGb._0024NED();
	}

	public int _0024oED(int p1)
	{
		return _0024TGb._0024oED(p1);
	}

	public void _0024OED(ref int p1)
	{
		_0024TGb._0024OED(ref p1);
	}

	public void _0024pED(int p1, int p2, int p3)
	{
		_0024TGb._0024pED(p1, p2, p3);
	}

	public void _0024PED(int p1, int p2, int p3, bool p4, List<int> p5, List<int> p6, BattleRecord p7, int p8, bool p9)
	{
		_0024TGb._0024PED(p1, p2, p3, p4, p5, p6, p7, p8, p9);
	}

	public void _0024qED(IDictionary<int, int> p1)
	{
		_0024TGb._0024qED(p1);
	}

	public List<RandomEvent> _0024QED()
	{
		return _0024TGb._0024QED();
	}

	public RandomEvent _0024rED(int p1, int p2)
	{
		return _0024TGb._0024rED(p1, p2);
	}

	public List<KeyValuePair<int, int>> _0024RED(int p1)
	{
		return _0024TGb._0024RED(p1);
	}

	public bool _0024sED(int p1)
	{
		return _0024TGb._0024sED(p1);
	}

	public bool _0024SED(int p1)
	{
		return _0024TGb._0024SED(p1);
	}

	public int _0024tED(int p1)
	{
		return _0024TGb._0024tED(p1);
	}

	public void _0024TED(int p1, int p2, int p3)
	{
		_0024TGb._0024TED(p1, p2, p3);
	}

	public bool _0024uED()
	{
		return _0024TGb._0024uED();
	}

	public override int _0024cGD()
	{
		return _0024bXd().Count;
	}

	public override void _0024OKd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5)
	{
		base._0024OKd(p1, p2, p3, p4, p5);
		_0024nXd(p1, p4);
	}

	public void _0024FlB(CharacterInfo p1)
	{
		_0024UGb._0024AND(p1, GameFunctionType.GameFunctionType_None);
	}

	public int _0024mvd(int p1)
	{
		return _0024UGb._0024mvd(p1);
	}

	public bool _0024Mvd(int p1)
	{
		return _0024UGb._0024Mvd(p1);
	}

	public int _0024nvd(int p1)
	{
		return _0024UGb._0024nvd(p1);
	}

	public void _0024Nvd(int p1, List<BagItem> p2)
	{
		_0024UGb._0024Nvd(p1, p2);
	}

	public bool _0024svd(int p1, int p2, List<BagItem> p3, out int p4)
	{
		return _0024UGb._0024svd(p1, p2, p3, out p4);
	}

	public bool _0024Svd(int p1, List<int> p2, List<BagItem> p3, out int p4)
	{
		return _0024UGb._0024Svd(p1, p2, p3, out p4);
	}

	public void _0024tvd(int p1, int p2, List<BagItem> p3)
	{
		_0024UGb._0024tvd(p1, p2, p3);
	}

	public void _0024Xvd(int p1, List<BagItem> p2)
	{
		_0024UGb._0024Xvd(p1, p2);
	}

	public bool _0024Ovd(int p1, int p2, int p3, IEnumerable<BagItem> p4, int p5, int p6)
	{
		return _0024UGb._0024Ovd(p1, p2, p3, p4, p5, p6);
	}

	public void _0024pvd(int p1, int p2, int p3)
	{
		_0024UGb._0024pvd(p1, p2, p3);
	}

	public void _0024Pvd(int p1, int p2, int p3, int p4, int p5, int p6, int p7)
	{
		_0024UGb._0024Pvd(p1, p2, p3, p4, p5, p6, p7);
	}

	public void _0024qvd(int p1, int p2)
	{
		_0024UGb._0024qvd(p1, p2);
	}

	public void _0024Qvd(int p1, int p2, int p3)
	{
		_0024UGb._0024Qvd(p1, p2, p3);
	}

	public void _0024rvd(int p1, int p2)
	{
		_0024UGb._0024rvd(p1, p2);
	}

	public IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Rvd(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		return _0024UGb._0024Rvd(p1, p2, p3, p4);
	}

	public bool _0024Vvd(int p1, int p2)
	{
		return _0024UGb._0024Vvd(p1, p2);
	}

	public bool _0024wvd(int p1)
	{
		return _0024UGb._0024wvd(p1);
	}

	public int _0024Wvd(int p1)
	{
		return _0024UGb._0024Wvd(p1);
	}

	public HashSet<int> _0024xvd(int p1)
	{
		return _0024UGb._0024xvd(p1);
	}

	public void _0024vvd(int p1, bool p2, int p3, int p4, out int p5)
	{
		_0024UGb._0024vvd(p1, p2, p3, p4, out p5);
	}

	public void _0024sud(IEnumerable<BagItem> p1, IEnumerable<AddCurrencyRule> p2, GameFunctionType p3 = GameFunctionType.GameFunctionType_None, string p4 = "")
	{
		_0024vGb._0024sud(p1, p2, p3, p4);
	}

	public int _0024Sud(int p1, ItemType p2)
	{
		return _0024vGb._0024Sud(p1, p2);
	}

	public int _0024tud(ItemType p1, int p2)
	{
		return _0024vGb._0024tud(p1, p2);
	}

	public IEnumerable<T> _0024Tud<T>(ItemType p1) where T : BagItem
	{
		return _0024vGb._0024Tud<T>(p1);
	}

	public IEnumerable<T> _0024uud<T>(ItemType p1) where T : BagItem
	{
		return _0024vGb._0024uud<T>(p1);
	}

	public IEnumerable<T> _0024Uud<T>(ItemType p1, int p2) where T : BagItem
	{
		return _0024vGb._0024Uud<T>(p1, p2);
	}

	public IEnumerable<T> _0024qud<T>(BagType p1) where T : BagItem
	{
		return _0024vGb._0024qud<T>(p1);
	}

	public IEnumerable<T> _0024Qud<T>(BagType p1) where T : BagItem
	{
		return _0024vGb._0024Qud<T>(p1);
	}

	public IEnumerable<T> _0024rud<T>(ItemFunType p1) where T : BagItem
	{
		return _0024vGb._0024rud<T>(p1);
	}

	public void _0024Rud(IEnumerable<BagItem> p1, GameFunctionType p2 = GameFunctionType.GameFunctionType_None, string p3 = "", bool p4 = false)
	{
		_0024vGb._0024Rud(p1, p2, p3, p4);
	}

	public IEnumerable<int> _0024vud()
	{
		return _0024vGb._0024vud();
	}

	public long _0024Vud(List<int> p1)
	{
		return _0024vGb._0024Vud(p1);
	}

	public void _0024wud(SoulItemInfo p1, List<long> p2, List<BagItem> p3)
	{
		_0024vGb._0024wud(p1, p2, p3);
	}

	public Fix64 _0024Wud(long p1)
	{
		return _0024vGb._0024Wud(p1);
	}

	public void _0024xud(List<long> p1, BagItem p2)
	{
		_0024vGb._0024xud(p1, p2);
	}

	public void _0024Xud(long p1)
	{
		_0024vGb._0024Xud(p1);
	}

	public void _0024yud(long p1, bool p2)
	{
		_0024vGb._0024yud(p1, p2);
	}

	public int _0024Yud(SoulItemInfo p1, int p2)
	{
		return _0024vGb._0024Yud(p1, p2);
	}

	public void _0024zud(int p1, IEnumerable<long> p2)
	{
		_0024vGb._0024zud(p1, p2);
	}

	public IEnumerable<int> _0024Zud()
	{
		return _0024vGb._0024Zud();
	}

	public int _0024aUd(BagType p1)
	{
		return _0024vGb._0024aUd(p1);
	}

	public int _0024mUd()
	{
		return _0024vGb._0024mUd();
	}

	public int _0024MUd(int p1)
	{
		return _0024vGb._0024MUd(p1);
	}

	public void _0024bUd(List<BagItem> p1, List<BagItem> p2)
	{
		_0024vGb._0024bUd(p1, p2);
	}

	public void _0024BUd(List<long> p1, List<ItemInfo> p2, BagItem p3, int p4)
	{
		_0024vGb._0024BUd(p1, p2, p3, p4);
	}

	public void _0024AUd(int p1, bool p2)
	{
		_0024vGb._0024AUd(p1, p2);
	}

	public IEnumerable<int> _0024cUd()
	{
		return _0024vGb._0024cUd();
	}

	public void _0024CUd(int p1, int p2, long p3)
	{
		_0024vGb._0024CUd(p1, p2, p3);
	}

	public void _0024rAD(int p1)
	{
		_0024xGb._0024rAD(p1);
	}

	public void _0024RAD(int p1, int p2, bool p3, List<int> p4, List<int> p5, BattleRecord p6, int p7, bool p8)
	{
		_0024xGb._0024RAD(p1, p2, p3, p4, p5, p6, p7, p8);
	}

	public void _0024sAD(int p1, int p2)
	{
		_0024xGb._0024sAD(p1, p2);
	}

	public void _0024SAD(int p1, int p2)
	{
		_0024xGb._0024SAD(p1, p2);
	}

	public IEnumerable<RiftChapterInfo> _0024tAD(int p1)
	{
		return _0024xGb._0024tAD(p1);
	}

	public RiftChapterBehavieInfo _0024TAD(int p1)
	{
		return _0024xGb._0024TAD(p1);
	}

	public bool _0024uAD()
	{
		return _0024xGb._0024uAD();
	}

	public void _0024RUd(BattleResultStatInfo p1)
	{
		_0024WGb._0024RUd(p1);
	}

	public BattleResultStatInfo _0024QUd()
	{
		return _0024WGb._0024QUd();
	}

	public Dictionary<int, Grid2D> _0024qUd(BattleType p1, BattleFormationArchiveType p2, ConfigDataBattleSceneInfo p3, BattleCamp p4, out List<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		return _0024WGb._0024qUd(p1, p2, p3, p4, out p5);
	}

	public void _0024ZAD(int p1, bool p2, List<int> p3, CardGuaranteeTimesInfo p4, DateTime p5, SelectCardCostTypeResult p6)
	{
		_0024XGb._0024ZAD(p1, p2, p3, p4, p5, p6);
	}

	public void _0024abD(int p1, IReadOnlyList<int> p2)
	{
		_0024XGb._0024abD(p1, p2);
	}

	public void _0024AbD(int p1)
	{
		_0024XGb._0024AbD(p1);
	}

	public void _0024bbD(int p1, List<SelectedCardUnit> p2, Dictionary<int, SelectedPoolStatistics> p3)
	{
		_0024XGb._0024bbD(p1, p2, p3);
	}

	public int _0024BbD(int p1, bool p2)
	{
		return _0024XGb._0024BbD(p1, p2);
	}

	public List<SelectedCardUnit> _0024cbD()
	{
		return _0024XGb._0024cbD();
	}

	public Dictionary<int, SelectedPoolStatistics> _0024CbD()
	{
		return _0024XGb._0024CbD();
	}

	public CardGuaranteeTimesInfo _0024dbD(int p1)
	{
		return _0024XGb._0024dbD(p1);
	}

	public int _0024DbD(int p1)
	{
		return _0024XGb._0024DbD(p1);
	}

	public int _0024ebD(int p1)
	{
		return _0024XGb._0024ebD(p1);
	}

	public void _0024EbD(int p1)
	{
		_0024XGb._0024EbD(p1);
	}

	public void _0024vYd(List<Mail> p1)
	{
		_0024yGb._0024vYd(p1);
	}

	public void _0024VYd()
	{
		_0024yGb._0024VYd();
	}

	public bool _0024wYd(out int p1)
	{
		return _0024yGb._0024wYd(out p1);
	}

	public void _0024WYd(List<ulong> p1)
	{
		_0024yGb._0024WYd(p1);
	}

	public void _0024gVd(ChatChannelType p1, List<ChatInfo> p2)
	{
		_0024YGb._0024gVd(p1, p2);
	}

	public void _0024GVd(ChatChannelType p1, ChatInfo p2)
	{
		_0024YGb._0024GVd(p1, p2);
	}

	public void _0024hVd(ChatInfo p1, string p2)
	{
		_0024YGb._0024hVd(p1, p2);
	}

	public void _0024HVd(ChatChannelType p1)
	{
		_0024YGb._0024HVd(p1);
	}

	public void _0024iVd()
	{
		_0024YGb._0024iVd();
	}

	public IEnumerable<ChatInfo> _0024IVd(ChatChannelType p1, string p2 = null)
	{
		return _0024YGb._0024IVd(p1, p2);
	}

	public IEnumerable<UserSummary> _0024jVd()
	{
		return _0024YGb._0024jVd();
	}

	public void _0024JVd(UserSummary p1)
	{
		_0024YGb._0024JVd(p1);
	}

	public UserSummary _0024kVd()
	{
		return _0024YGb._0024kVd();
	}

	public void _0024KVd(string p1)
	{
		_0024YGb._0024KVd(p1);
	}

	public int _0024lVd(ChatChannelType p1, string p2 = null)
	{
		return _0024YGb._0024lVd(p1, p2);
	}

	public void _0024LVd(ChatChannelType p1, string p2 = null)
	{
		_0024YGb._0024LVd(p1, p2);
	}

	public void _0024mVd()
	{
		_0024YGb._0024mVd();
	}

	public void _0024MVd()
	{
		_0024YGb._0024MVd();
	}

	public ChatSaveData _0024nVd()
	{
		return _0024YGb._0024nVd();
	}

	public void _0024NVd(ChatSaveData p1)
	{
		_0024YGb._0024NVd(p1);
	}

	public bool _0024oVd(out int p1)
	{
		return _0024YGb._0024oVd(out p1);
	}

	public void _0024DXd(UserSocialRelationInfo p1)
	{
		_0024zGb._0024DXd(p1);
	}

	public void _0024eXd(FriendSocialRelationFlag p1, bool p2, List<UserSummary> p3)
	{
		_0024zGb._0024eXd(p1, p2, p3);
	}

	public List<UserSummary> _0024EXd()
	{
		return _0024zGb._0024EXd();
	}

	public List<UserSummary> _0024fXd()
	{
		return _0024zGb._0024fXd();
	}

	public void _0024FXd(List<UserSummary> p1)
	{
		_0024zGb._0024FXd(p1);
	}

	public void _0024gXd(List<UserSummary> p1)
	{
		_0024zGb._0024gXd(p1);
	}

	public new bool _0024GXd(string p1)
	{
		return _0024zGb._0024GXd(p1);
	}

	public bool _0024hXd(string p1)
	{
		return _0024zGb._0024hXd(p1);
	}

	public List<UserSummary> _0024bXd()
	{
		return _0024zGb._0024bXd();
	}

	public List<UserSummary> _0024BXd()
	{
		return _0024zGb._0024BXd();
	}

	public List<UserSummary> _0024cXd()
	{
		return _0024zGb._0024cXd();
	}

	public List<UserSummary> _0024CXd()
	{
		return _0024zGb._0024CXd();
	}

	public List<UserSummary> _0024dXd()
	{
		return _0024zGb._0024dXd();
	}

	public void _0024HXd(Dictionary<BusinessCardDisPlayCharacterSite, int> p1)
	{
		_0024zGb._0024HXd(p1);
	}

	public void _0024iXd(List<string> p1)
	{
		_0024zGb._0024iXd(p1);
	}

	public bool _0024pXd(out int p1)
	{
		return _0024zGb._0024pXd(out p1);
	}

	public void _0024IXd(CoupletsScrollType p1, int p2, int p3)
	{
		_0024zGb._0024IXd(p1, p2, p3);
	}

	public void _0024jXd()
	{
		_0024zGb._0024jXd();
	}

	public void _0024JXd(string p1, int p2, int p3)
	{
		_0024zGb._0024JXd(p1, p2, p3);
	}

	public void _0024kXd(List<int> p1)
	{
		_0024zGb._0024kXd(p1);
	}

	public void _0024KXd(List<int> p1)
	{
		_0024zGb._0024KXd(p1);
	}

	public void _0024lXd()
	{
		_0024zGb._0024lXd();
	}

	public void _0024LXd()
	{
		_0024zGb._0024LXd();
	}

	public void _0024mXd(List<FriendAidCharSimpleInfo> p1)
	{
		_0024zGb._0024mXd(p1);
	}

	public List<FriendAidCharSimpleInfo> _0024MXd()
	{
		return _0024zGb._0024MXd();
	}

	public void _0024nXd(string p1, CharInstanceInfo p2)
	{
		_0024zGb._0024nXd(p1, p2);
	}

	public CharInstanceInfo _0024NXd(string p1, int p2)
	{
		return _0024zGb._0024NXd(p1, p2);
	}

	public IStaticActor _0024oXd(string p1, int p2)
	{
		return _0024zGb._0024oXd(p1, p2);
	}

	public long _0024OXd(long p1, bool p2)
	{
		return _0024zGb._0024OXd(p1, p2);
	}

	public IEnumerable<int> _0024xwd(DistrictType p1)
	{
		return _0024ZGb._0024xwd(p1);
	}

	public void _0024Xwd(PendingDelegateMissionInfo p1)
	{
		_0024ZGb._0024Xwd(p1);
	}

	public void _0024ywd(ProcessingDelegateMissionInfo p1)
	{
		_0024ZGb._0024ywd(p1);
	}

	public void _0024Ywd(WaitCooperateDelegateMissionInfo p1)
	{
		_0024ZGb._0024Ywd(p1);
	}

	public void _0024zwd(int p1)
	{
		_0024ZGb._0024zwd(p1);
	}

	public void _0024Zwd(int p1)
	{
		_0024ZGb._0024Zwd(p1);
	}

	public void _0024Vwd(int p1, DateTime p2)
	{
		_0024ZGb._0024Vwd(p1, p2);
	}

	public void _0024wwd(ProcessingDelegateMissionInfo p1)
	{
		_0024ZGb._0024wwd(p1);
	}

	public void _0024Wwd(int p1, bool p2)
	{
		_0024ZGb._0024Wwd(p1, p2);
	}

	public void _0024zWd(DateTime p1, int p2)
	{
		_0024Ahb._0024zWd(p1, p2);
	}

	public void _0024fud(ArenaBattleInfo p1, bool p2)
	{
		_0024bhb._0024fud(p1, p2);
	}

	public void _0024gud(ulong p1, bool p2, ArenaBattleInfo p3)
	{
		_0024bhb._0024gud(p1, p2, p3);
	}

	public void _0024hud(int p1, bool p2, BattleRecord p3)
	{
		_0024bhb._0024hud(p1, p2, p3);
	}

	public void _0024iud(List<ArenaBattleReportInfo> p1, int p2)
	{
		_0024bhb._0024iud(p1, p2);
	}

	public void _0024Fud(ArenaBattleInfo p1)
	{
		_0024bhb._0024Fud(p1);
	}

	public void _0024Hud(List<ArenaPlayerSimpleInfo> p1, long p2)
	{
		_0024bhb._0024Hud(p1, p2);
	}

	public int _0024Gud(ulong p1)
	{
		return _0024bhb._0024Gud(p1);
	}

	public ArenaBattleReportInfo _0024Iud(ulong p1)
	{
		return _0024bhb._0024Iud(p1);
	}

	public void _0024jud(ArenaPlayerInfo p1)
	{
		_0024bhb._0024jud(p1);
	}

	public void _0024Jud(bool p1)
	{
		_0024bhb._0024Jud(p1);
	}

	public int _0024lud()
	{
		return _0024bhb._0024lud();
	}

	public int _0024kud()
	{
		return _0024bhb._0024kud();
	}

	public int _0024Kud()
	{
		return _0024bhb._0024Kud();
	}

	public int _0024Lud()
	{
		return _0024bhb._0024Lud();
	}

	public int _0024mud()
	{
		return _0024bhb._0024mud();
	}

	public void _0024Mud(int p1, bool p2, int p3, int p4, int p5, List<int> p6, ArenaSeasonHistoryInfo p7)
	{
		_0024bhb._0024Mud(p1, p2, p3, p4, p5, p6, p7);
	}

	public void _0024EZd(int p1)
	{
		_0024Bhb._0024EZd(p1);
	}

	public void _0024fZd(int p1)
	{
		_0024Bhb._0024fZd(p1);
	}

	public void _0024FZd(int p1)
	{
		_0024Bhb._0024FZd(p1);
	}

	public new PeakArenaPlayerInfo _0024CGD()
	{
		return _0024Bhb._0024CGD();
	}

	public new PeakArenaSeasonInfo _0024dGD()
	{
		return _0024Bhb._0024dGD();
	}

	public new void _0024DGD(PeakArenaBattleReportInfo p1)
	{
		_0024Bhb._0024DGD(p1);
	}

	public void _0024gZd(int p1)
	{
		_0024Bhb._0024gZd(p1);
	}

	public void _0024GZd(int p1, int p2)
	{
		_0024Bhb._0024GZd(p1, p2);
	}

	public void _0024hZd(List<PeakArenaBattleReportInfo> p1, int p2)
	{
		_0024Bhb._0024hZd(p1, p2);
	}

	public new bool _0024eGD()
	{
		return _0024Bhb._0024eGD();
	}

	public int _0024HZd()
	{
		return _0024Bhb._0024HZd();
	}

	public void _0024iZd(List<PeakArenaSelectedPublicBoxCharacterInfo> p1)
	{
		_0024Bhb._0024iZd(p1);
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024IZd()
	{
		return _0024Bhb._0024IZd();
	}

	public bool _0024jZd(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		return _0024Bhb._0024jZd(p1, p2, p3, p4);
	}

	public bool _0024JZd(string p1, List<int> p2, List<int> p3, List<int> p4)
	{
		return _0024Bhb._0024JZd(p1, p2, p3, p4);
	}

	public long _0024kZd()
	{
		return _0024Bhb._0024kZd();
	}

	public void _0024KZd(PeakArenaGlobalSeasonInfo p1, long p2)
	{
		_0024Bhb._0024KZd(p1, p2);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024lZd(ArenaKnockoutsGroupType p1)
	{
		return _0024Bhb._0024lZd(p1);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024LZd(int p1)
	{
		return _0024Bhb._0024LZd(p1);
	}

	public ArenaKnockoutsMatchState _0024mZd(int p1)
	{
		return _0024Bhb._0024mZd(p1);
	}

	public ArenaKnockoutsPlayerState _0024MZd(int p1, string p2)
	{
		return _0024Bhb._0024MZd(p1, p2);
	}

	public void _0024nZd(List<UserSummary> p1)
	{
		_0024Bhb._0024nZd(p1);
	}

	public UserSummary _0024NZd(ArenaKnockoutsGroupType p1, int p2, int p3)
	{
		return _0024Bhb._0024NZd(p1, p2, p3);
	}

	public UserSummary _0024oZd(string p1)
	{
		return _0024Bhb._0024oZd(p1);
	}

	public bool _0024OZd(ArenaKnockoutsGroupType p1, int p2)
	{
		return _0024Bhb._0024OZd(p1, p2);
	}

	public int _0024pZd(int p1, string p2)
	{
		return _0024Bhb._0024pZd(p1, p2);
	}

	public void _0024PZd(bool p1)
	{
		_0024Bhb._0024PZd(p1);
	}

	public ArenaKnockoutsGroupType _0024qZd()
	{
		return _0024Bhb._0024qZd();
	}

	public ArenaKnockoutsGroupType _0024QZd(string p1, bool p2)
	{
		return _0024Bhb._0024QZd(p1, p2);
	}

	public bool _0024rZd(string p1)
	{
		return _0024Bhb._0024rZd(p1);
	}

	public void _0024RZd(int p1)
	{
		_0024Bhb._0024RZd(p1);
	}

	public long _0024sZd(int p1, string p2)
	{
		return _0024Bhb._0024sZd(p1, p2);
	}

	public int _0024SZd()
	{
		return _0024Bhb._0024SZd();
	}

	public int _0024tZd()
	{
		return _0024Bhb._0024tZd();
	}

	public int _0024TZd()
	{
		return _0024Bhb._0024TZd();
	}

	public void _0024uZd(PeakArenaBattleDataInfo p1)
	{
		_0024Bhb._0024uZd(p1);
	}

	public void _0024UZd(int p1, int p2)
	{
		_0024Bhb._0024UZd(p1, p2);
	}

	public void _0024vZd(List<int> p1)
	{
		_0024Bhb._0024vZd(p1);
	}

	public IEnumerable<int> _0024VZd(string p1)
	{
		return _0024Bhb._0024VZd(p1);
	}

	public void _0024CaD(int p1, List<int> p2, List<int> p3)
	{
		_0024Bhb._0024CaD(p1, p2, p3);
	}

	public List<ChatInfo> _0024daD(int p1)
	{
		return _0024Bhb._0024daD(p1);
	}

	public void _0024DaD(int p1, ChatInfo p2)
	{
		_0024Bhb._0024DaD(p1, p2);
	}

	public DateTime _0024dzd()
	{
		return _0024Chb._0024dzd();
	}

	public void _0024Dzd(int p1)
	{
		_0024Chb._0024Dzd(p1);
	}

	public void _0024ezd(int p1, int p2, List<BagItem> p3)
	{
		_0024Chb._0024ezd(p1, p2, p3);
	}

	public bool _0024Ezd(int p1, int p2)
	{
		return _0024Chb._0024Ezd(p1, p2);
	}

	public void _0024fzd(int p1, int p2, List<BagItem> p3)
	{
		_0024Chb._0024fzd(p1, p2, p3);
	}

	public void _0024Fzd(MissionType p1, List<int> p2)
	{
		_0024Chb._0024Fzd(p1, p2);
	}

	public void _0024gzd(int p1, bool p2, List<BagItem> p3)
	{
		_0024Chb._0024gzd(p1, p2, p3);
	}

	public int _0024Gzd()
	{
		return _0024Chb._0024Gzd();
	}

	public void _0024hzd(bool p1, List<BagItem> p2)
	{
		_0024Chb._0024hzd(p1, p2);
	}

	public IEnumerable<int> _0024Hzd(bool p1)
	{
		return _0024Chb._0024Hzd(p1);
	}

	public int _0024izd()
	{
		return _0024Chb._0024izd();
	}

	public bool _0024Izd(int p1)
	{
		return _0024Chb._0024Izd(p1);
	}

	public void _0024jzd(List<int> p1, List<BagItem> p2)
	{
		_0024Chb._0024jzd(p1, p2);
	}

	public bool _0024aXd(FixedStore p1, FixedStoreItem p2, int p3, out int p4)
	{
		return _0024Dhb._0024aXd(p1, p2, p3, out p4);
	}

	public bool _0024AXd(int p1, int p2, int p3, DateTime p4, out int p5)
	{
		return _0024Dhb._0024AXd(p1, p2, p3, p4, out p5);
	}

	public void _0024KaD(RandomStore p1)
	{
		_0024ehb._0024KaD(p1);
	}

	public void _0024laD(RandomStore p1)
	{
		_0024ehb._0024laD(p1);
	}

	public void _0024LaD(int p1, int p2, int p3)
	{
		_0024ehb._0024LaD(p1, p2, p3);
	}

	public bool _0024Kwd(List<BagItem> p1, List<BagItem> p2, out int p3)
	{
		return _0024fhb._0024Kwd(p1, p2, out p3);
	}

	public void _0024lwd(int p1, bool p2)
	{
		_0024fhb._0024lwd(p1, p2);
	}

	public void _0024aDD(int p1)
	{
		_0024hhb._0024aDD(p1);
	}

	public void _0024ADD(Survey p1)
	{
		_0024hhb._0024ADD(p1);
	}

	public void _0024bDD(Survey p1)
	{
		_0024hhb._0024bDD(p1);
	}

	public void _0024BDD(int p1, bool p2)
	{
		_0024hhb._0024BDD(p1, p2);
	}

	public Survey _0024cDD()
	{
		return _0024hhb._0024cDD();
	}

	public void _0024ivd(int p1, int p2, int p3, sbyte p4)
	{
		_0024Hhb._0024ivd(p1, p2, p3, p4);
	}

	public void _0024Ivd(int p1, int p2, int p3, sbyte p4)
	{
		_0024Hhb._0024Ivd(p1, p2, p3, p4);
	}

	public void _0024jvd(int p1)
	{
		_0024Hhb._0024jvd(p1);
	}

	public void _0024Jvd(int p1)
	{
		_0024Hhb._0024Jvd(p1);
	}

	public void _0024XAD(SecretsCopyType p1, int p2, int p3 = 0)
	{
		_0024Ehb._0024XAD(p1, p2, p3);
	}

	public void _0024yAD(SecretsCopyType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<int> p7, List<BagItem> p8, List<BagItem> p9, List<BagItem> p10, out SecretsDailyCopyFinishedInterfaceInfo p11, int p12)
	{
		_0024Ehb._0024yAD(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, out p11, p12);
	}

	public void _0024YAD(SecretsCopyType p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<BagItem> p6, out SecretsDailyCopyFinishedInterfaceInfo p7)
	{
		_0024Ehb._0024YAD(p1, p2, p3, p4, p5, p6, out p7);
	}

	public void _0024zAD(int p1, int p2)
	{
		_0024Ehb._0024zAD(p1, p2);
	}

	public ISectionTeam _0024lDD()
	{
		return _0024Ghb._0024lDD();
	}

	public void _0024LDD(SectionTeam p1)
	{
		_0024Ghb._0024LDD(p1);
	}

	public void _0024sUd(ulong p1)
	{
		((IGamePlayerBattle)_0024WGb)._0024sUd(p1);
	}

	public IClientGameSession _0024SUd()
	{
		return ((IGamePlayerBattle)_0024WGb)._0024SUd();
	}

	public bool _0024tUd(GameSessionInitInfo p1)
	{
		return ((IGamePlayerBattle)_0024WGb)._0024tUd(p1);
	}

	public void _0024TUd()
	{
		_0024WGb._0024TUd();
	}

	public void _0024uUd(BattleRecord p1, BattleStatisticsInfo p2)
	{
		_0024WGb._0024uUd(p1, p2);
	}

	public bool _0024UUd(int p1)
	{
		return _0024WGb._0024UUd(p1);
	}

	public bool _0024WaD(GameFunctionType p1, int p2 = 0)
	{
		return _0024Ihb._0024WaD(p1, p2);
	}

	public bool _0024xaD(GameFunctionType p1, int p2 = 0, int p3 = 0)
	{
		return _0024Ihb._0024xaD(p1, p2, p3);
	}

	public bool _0024XaD(GameFunctionType p1)
	{
		return _0024Ihb._0024XaD(p1);
	}

	public void _0024yaD(GameFunctionType p1)
	{
		_0024Ihb._0024yaD(p1);
	}

	public void _0024aAD(GameFunctionType p1)
	{
		_0024Ihb._0024aAD(p1);
	}

	public void _0024AAD(GameFunctionType p1, int p2, int p3)
	{
		_0024Ihb._0024AAD(p1, p2, p3);
	}

	public bool _0024bAD(GameFunctionType p1, int p2)
	{
		return _0024Ihb._0024bAD(p1, p2);
	}

	public bool _0024BAD(GameFunctionType p1, int p2, out int p3)
	{
		return _0024Ihb._0024BAD(p1, p2, out p3);
	}

	public void _0024cAD(GameFunctionType p1)
	{
		_0024Ihb._0024cAD(p1);
	}

	public void _0024CAD(GameFunctionType p1, int p2, List<int> p3)
	{
		_0024Ihb._0024CAD(p1, p2, p3);
	}

	public bool _0024dAD(GameFunctionType p1, int p2)
	{
		return _0024Ihb._0024dAD(p1, p2);
	}

	public bool _0024DAD(GameFunctionType p1, int p2, out List<int> p3)
	{
		return _0024Ihb._0024DAD(p1, p2, out p3);
	}

	public bool _0024eAD(GameFunctionType p1, int p2, int p3)
	{
		return _0024Ihb._0024eAD(p1, p2, p3);
	}

	public bool _0024EAD(GameFunctionType p1, int p2, int p3)
	{
		return _0024Ihb._0024EAD(p1, p2, p3);
	}

	public bool _0024ZaD(GameFunctionType p1, int p2 = 0)
	{
		return _0024Ihb._0024ZaD(p1, p2);
	}

	public RedPointPersistenceData _0024YaD()
	{
		return _0024Ihb._0024YaD();
	}

	public void _0024zaD(RedPointPersistenceData p1)
	{
		_0024Ihb._0024zaD(p1);
	}

	public GamePlayerCompDataStatistics _0024glB()
	{
		return _0024dhb;
	}

	public void _0024xWd(Action<int> p1)
	{
		_0024tGb._0024xWd(p1);
	}

	public void _0024XWd(Action<int> p1)
	{
		_0024tGb._0024XWd(p1);
	}

	public void _0024yWd(Action<NotificationMessage> p1)
	{
		_0024tGb._0024yWd(p1);
	}

	public LevelDanmaku _0024Twd()
	{
		return _0024jhb._0024Twd();
	}

	public void _0024uwd(LevelDanmaku p1)
	{
		_0024jhb._0024uwd(p1);
	}

	public void _0024Uwd(PostDanmakuEntry p1)
	{
		_0024jhb._0024Uwd(p1);
	}

	public void _0024vwd()
	{
		_0024jhb._0024vwd();
	}

	public IGuild _0024oyd()
	{
		return _0024Jhb._0024oyd();
	}

	public void _0024Oyd(IGuild p1)
	{
		_0024Jhb._0024Oyd(p1);
	}

	public void _0024Lzd(int p1, DateTime p2, Queue<MountainBattleNodeInfo> p3, Queue<MountainEventNodeInfo> p4)
	{
		_0024Lhb._0024Lzd(p1, p2, p3, p4);
	}

	public new void _0024EGD(DateTime p1)
	{
		_0024Lhb._0024EGD(p1);
	}

	public MountainCurrentNodeState _0024Mzd()
	{
		return _0024Lhb._0024Mzd();
	}

	public Dictionary<int, int> _0024nzd()
	{
		return _0024Lhb._0024nzd();
	}

	public MountainSeasonStatisticsInfo _0024Nzd()
	{
		return _0024Lhb._0024Nzd();
	}

	public int _0024mzd()
	{
		return _0024Lhb._0024mzd();
	}

	public List<MountainNodeInfo> _0024ozd()
	{
		return _0024Lhb._0024ozd();
	}

	public MountainSeasonState _0024Ozd()
	{
		return _0024Lhb._0024Ozd();
	}

	public int _0024Kzd()
	{
		return _0024Lhb._0024Kzd();
	}

	public void _0024lzd(bool p1, List<BagItem> p2, List<BagItem> p3, BattleRecord p4)
	{
		_0024Lhb._0024lzd(p1, p2, p3, p4);
	}

	public int _0024pzd()
	{
		return _0024Lhb._0024pzd();
	}

	public void _0024Pzd(int p1, List<BagItem> p2)
	{
		_0024Lhb._0024Pzd(p1, p2);
	}

	public bool _0024MaD(string p1)
	{
		return _0024khb._0024MaD(p1);
	}

	public void _0024naD(RankingListInfo p1)
	{
		_0024khb._0024naD(p1);
	}

	public RankingListInfo _0024NaD(string p1)
	{
		return _0024khb._0024NaD(p1);
	}

	public List<CharCommentEntry> _0024Jwd(int p1, CommentType p2)
	{
		return _0024Khb._0024Jwd(p1, p2);
	}

	public void _0024kwd(int p1, CommentType p2, List<CharCommentEntry> p3)
	{
		_0024Khb._0024kwd(p1, p2, p3);
	}

	public void _0024bwd(int p1)
	{
		_0024lhb._0024bwd(p1);
	}

	public IEnumerable<int> _0024Bwd()
	{
		return _0024lhb._0024Bwd();
	}

	public CliqueMissionInfo _0024cwd(int p1)
	{
		return _0024lhb._0024cwd(p1);
	}

	public IEnumerable<int> _0024Cwd()
	{
		return _0024lhb._0024Cwd();
	}

	public IEnumerable<CliqueMissionInfo> _0024dwd()
	{
		return _0024lhb._0024dwd();
	}

	public ShrineState _0024TBD()
	{
		return _0024mhb._0024TBD();
	}

	public void _0024uBD(int p1 = 0)
	{
		_0024mhb._0024uBD();
	}

	public void _0024UBD(int p1 = 0)
	{
		_0024mhb._0024UBD();
	}

	public void _0024vBD()
	{
		_0024mhb._0024vBD();
	}

	public int _0024VBD()
	{
		return _0024mhb._0024VBD();
	}

	public int _0024wBD()
	{
		return _0024mhb._0024wBD();
	}

	public int _0024WBD()
	{
		return _0024mhb._0024WBD();
	}

	public int _0024xBD()
	{
		return _0024mhb._0024xBD();
	}

	public void _0024XBD(int p1)
	{
		_0024mhb._0024XBD(p1);
	}

	public void _0024Vyd(bool p1, int p2, BattleRecord p3)
	{
		_0024Mhb._0024Vyd(p1, p2, p3);
	}

	public HashSet<int> _0024Wyd()
	{
		return _0024Mhb._0024Wyd();
	}

	public HashSet<int> _0024wyd()
	{
		return _0024Mhb._0024wyd();
	}

	public void _0024sBD(int p1)
	{
		_0024Nhb._0024sBD(p1);
	}

	public PictureAlbumState _0024SBD(int p1)
	{
		return _0024Nhb._0024SBD(p1);
	}

	public bool _0024uzd(OperationalActivityInfoBase p1, out ILBOperationalActivityBase p2)
	{
		return _0024nhb._0024uzd(p1, out p2);
	}

	public bool _0024Uzd(ProOperationalActivityBasInfo p1, out ILBOperationalActivityBase p2)
	{
		return _0024nhb._0024Uzd(p1, out p2);
	}

	public void _0024vzd()
	{
		_0024nhb._0024vzd();
	}

	public void _0024Vzd(int p1)
	{
		_0024nhb._0024Vzd(p1);
	}

	public void _0024wzd(int p1, int p2)
	{
		_0024nhb._0024wzd(p1, p2);
	}

	public void _0024Wzd(ulong p1, RechargeBenefitLinkInfo p2)
	{
		_0024nhb._0024Wzd(p1, p2);
	}

	public void _0024xzd(ulong p1)
	{
		_0024nhb._0024xzd(p1);
	}

	public void _0024Xzd(WebInfoShowControl p1)
	{
		_0024nhb._0024Xzd(p1);
	}

	public WebInfoShowControl _0024yzd()
	{
		return _0024nhb._0024yzd();
	}

	public void _0024Yzd(ulong p1)
	{
		_0024nhb._0024Yzd(p1);
	}

	public void _0024zzd(ulong p1, int p2)
	{
		_0024nhb._0024zzd(p1, p2);
	}

	public void _0024Zzd(ulong p1, int p2)
	{
		_0024nhb._0024Zzd(p1, p2);
	}

	public void _0024aZd()
	{
		_0024nhb._0024aZd();
	}

	public void _0024AZd(int p1)
	{
		_0024nhb._0024AZd(p1);
	}

	public void _0024bZd(int p1)
	{
		_0024nhb._0024bZd(p1);
	}

	public void _0024BZd(int p1)
	{
		_0024nhb._0024BZd(p1);
	}

	public void _0024cZd(ulong p1, int p2)
	{
		_0024nhb._0024cZd(p1, p2);
	}

	public void _0024CZd(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3)
	{
		_0024nhb._0024CZd(p1, p2, p3);
	}

	public bool _0024dZd(ulong p1)
	{
		return _0024nhb._0024dZd(p1);
	}

	public int _0024DZd(ulong p1)
	{
		return _0024nhb._0024DZd(p1);
	}

	public void _0024eZd(ulong p1)
	{
		_0024nhb._0024eZd(p1);
	}

	public List<BackFlowRecommendItemInfo> _0024Oud()
	{
		return _0024hHb._0024Oud();
	}

	public List<ConfigDataBackFlowBlessItemInfo> _0024pud()
	{
		return _0024hHb._0024pud();
	}

	public ConfigDataBackFlowBlessItemInfo[] _0024Pud()
	{
		return _0024hHb._0024Pud();
	}

	public bool _0024pVd(ClientFuncEntry p1)
	{
		return _0024Ohb._0024pVd(p1);
	}

	public void _0024PVd(IEnumerable<ClientFuncEntry> p1)
	{
		_0024Ohb._0024PVd(p1);
	}

	public IEnumerable<SystemPushType> _0024IaD()
	{
		return _0024chb._0024IaD();
	}

	public bool _0024jaD()
	{
		return _0024chb._0024jaD();
	}

	public void _0024JaD()
	{
		_0024chb._0024JaD();
	}

	public void _0024pAD(int p1, DateTime p2)
	{
		_0024Phb._0024pAD(p1, p2);
	}

	public int _0024PAD()
	{
		return _0024Phb._0024PAD();
	}

	public void _0024oaD(int p1, int p2, string p3)
	{
		_0024Qhb._0024oaD(p1, p2, p3);
	}

	public void _0024OaD(string p1)
	{
		_0024Qhb._0024OaD(p1);
	}

	public void _0024paD(int p1)
	{
		_0024Qhb._0024paD(p1);
	}

	public IEnumerable<string> _0024lyd()
	{
		return _0024qhb._0024lyd();
	}

	public void _0024Lyd(string p1, int p2, int p3, DateTime p4, int p5, bool p6, DateTime p7, DateTime p8)
	{
		_0024qhb._0024Lyd(p1, p2, p3, p4, p5, p6, p7, p8);
	}

	public void _0024myd(string p1)
	{
		_0024qhb._0024myd(p1);
	}

	public void _0024Myd(int p1, List<BagItem> p2, DateTime p3)
	{
		_0024qhb._0024Myd(p1, p2, p3);
	}

	public bool _0024nyd(ConfigDataGiftStoreItemInfo p1)
	{
		return _0024qhb._0024nyd(p1);
	}

	public void _0024HED(int p1, bool p2, BattleRecord p3)
	{
		_0024rhb._0024HED(p1, p2, p3);
	}

	public void _0024JED(int p1, out int p2, out int p3)
	{
		_0024rhb._0024JED(p1, out p2, out p3);
	}

	public void _0024iED(int p1, int p2)
	{
		_0024rhb._0024iED(p1, p2);
	}

	public void _0024IED(int p1, int p2)
	{
		_0024rhb._0024IED(p1, p2);
	}

	public void _0024jED(int p1, int p2)
	{
		_0024rhb._0024jED(p1, p2);
	}

	public bool _0024kED(ItemType p1, int p2, long p3, int p4, List<int> p5, bool p6, GameFunctionType p7, string p8)
	{
		return _0024VGb._0024kED(p1, p2, p3, p4, p5, p6, p7, p8);
	}

	public new bool _0024fGD(int p1, int p2, out int p3)
	{
		return _0024VGb._0024fGD(p1, p2, out p3);
	}

	public void _0024qXd(LockedGameFunction p1, List<LockGameFuncParam> p2)
	{
		_0024Rhb._0024qXd(p1, p2);
	}

	public IEnumerable<LockGameFuncParam> _0024QXd(LockedGameFunction p1)
	{
		return _0024Rhb._0024QXd(p1);
	}

	public void _0024nTd(int p1, bool p2)
	{
		_0024BHb._0024nTd(p1, p2);
	}

	public void _0024NTd(BattleRecord p1, BattleResultStatInfo p2)
	{
		_0024BHb._0024NTd(p1, p2);
	}

	public void _0024oTd(int p1, int p2, int p3)
	{
		_0024BHb._0024oTd(p1, p2, p3);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024sTd(int p1)
	{
		return _0024BHb._0024sTd(p1);
	}

	public void _0024OTd(int p1)
	{
		_0024BHb._0024OTd(p1);
	}

	public void _0024pTd(int p1, int p2)
	{
		_0024BHb._0024pTd(p1, p2);
	}

	public int _0024PTd()
	{
		return _0024BHb._0024PTd();
	}

	public int _0024qTd()
	{
		return _0024BHb._0024qTd();
	}

	public bool _0024QTd()
	{
		return _0024BHb._0024QTd();
	}

	public void _0024rTd(Dictionary<int, int> p1)
	{
		_0024BHb._0024rTd(p1);
	}

	public Dictionary<int, int> _0024RTd()
	{
		return _0024BHb._0024RTd();
	}

	public void _0024Jzd(bool p1, int p2, BattleRecord p3)
	{
		_0024shb._0024Jzd(p1, p2, p3);
	}

	public void _0024kzd(bool p1, int p2, BattleRecord p3, int p4)
	{
		_0024shb._0024kzd(p1, p2, p3, p4);
	}

	public bool _0024ZWd(int p1, int p2, int p3, out int p4)
	{
		return _0024Shb._0024ZWd(p1, p2, p3, out p4);
	}

	public bool _0024axd(int p1, Dictionary<int, int> p2, out int p3)
	{
		return _0024Shb._0024axd(p1, p2, out p3);
	}

	public ExchangeStore _0024Axd(int p1)
	{
		return _0024Shb._0024Axd(p1);
	}

	public void _0024bxd(int p1)
	{
		_0024Shb._0024bxd(p1);
	}

	public IGlobalEventOfChasm _0024yvd()
	{
		return _0024thb._0024yvd();
	}

	public void _0024Yvd(ProChasmInfo p1)
	{
		_0024thb._0024Yvd(p1);
	}

	public void _0024zvd(ProChasmInfo p1)
	{
		_0024thb._0024zvd(p1);
	}

	public IEnumerable<int> _0024qzd()
	{
		return _0024Thb._0024qzd();
	}

	public int? _0024Qzd()
	{
		return _0024Thb._0024Qzd();
	}

	public void _0024rzd(bool p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		_0024Thb._0024rzd(p1, p2, p3, p4, p5, p6);
	}

	public void _0024szd(int p1)
	{
		_0024Thb._0024szd(p1);
	}

	public bool _0024Szd(int p1, out int p2, out string p3)
	{
		return _0024Thb._0024Szd(p1, out p2, out p3);
	}

	public void _0024Fvd(int p1, bool p2, int p3)
	{
		_0024uhb._0024Fvd(p1, p2, p3);
	}

	public int _0024gvd(int p1)
	{
		return _0024uhb._0024gvd(p1);
	}

	public void _0024Gvd(int p1)
	{
		_0024uhb._0024Gvd(p1);
	}

	public void _0024tdD(SoulPlanInfo p1)
	{
		_0024Uhb._0024tdD(p1);
	}

	public void _0024TdD(int p1)
	{
		_0024Uhb._0024TdD(p1);
	}

	public void _0024udD(int p1, int p2)
	{
		_0024Uhb._0024udD(p1, p2);
	}

	public void _0024UdD(int p1, bool p2)
	{
		_0024Uhb._0024UdD(p1, p2);
	}

	public IEnumerable<SoulFilterPlanInfo> _0024vdD()
	{
		return _0024Uhb._0024vdD();
	}

	public void _0024VdD(SoulFilterPlanInfo p1)
	{
		_0024Uhb._0024VdD(p1);
	}

	public void _0024wdD(int p1, SoulFilterPlanInfo p2)
	{
		_0024Uhb._0024wdD(p1, p2);
	}

	public void _0024WdD(int p1, string p2)
	{
		_0024Uhb._0024WdD(p1, p2);
	}

	public void _0024xdD(int p1)
	{
		_0024Uhb._0024xdD(p1);
	}

	public void _0024XdD(List<SoulFilterPlanInfo> p1)
	{
		_0024Uhb._0024XdD(p1);
	}

	public void _0024yTd(int p1, int p2, sbyte p3)
	{
		_0024vhb._0024yTd(p1, p2, p3);
	}

	public void _0024tBD(Dictionary<int, int> p1)
	{
		_0024Vhb._0024tBD(p1);
	}

	public BossChallengeEntryInfo _0024WUd(int p1)
	{
		return _0024whb._0024WUd(p1);
	}

	public int _0024xUd()
	{
		return _0024whb._0024xUd();
	}

	public void _0024vUd(int p1)
	{
		_0024Whb._0024vUd(p1);
	}

	public void _0024VUd(int p1, int p2)
	{
		_0024Whb._0024VUd(p1, p2);
	}

	public void _0024wUd(bool p1)
	{
		_0024Whb._0024wUd(p1);
	}

	public void _0024rVd(int p1, ClimbTowerEventInfo p2)
	{
		_0024Xhb._0024rVd(p1, p2);
	}

	public IStaticActor _0024RVd(int p1, int p2)
	{
		return _0024Xhb._0024RVd(p1, p2);
	}

	public bool _0024sVd(int p1, int p2)
	{
		return _0024Xhb._0024sVd(p1, p2);
	}

	public int _0024SVd()
	{
		return _0024Xhb._0024SVd();
	}

	public int _0024tVd()
	{
		return _0024Xhb._0024tVd();
	}

	public bool _0024TVd(int p1)
	{
		return _0024Xhb._0024TVd(p1);
	}

	public int _0024SYd()
	{
		return _0024yhb._0024SYd();
	}

	public void _0024tYd(JiuruTowerType p1, int p2, int p3)
	{
		_0024yhb._0024tYd(p1, p2, p3);
	}

	public void _0024TYd(JiuruTowerType p1, int p2, int p3, BattleRecord p4, bool p5, List<int> p6, List<BagItem> p7, out JiuruTowerBattleFinishInterfaceInfo p8)
	{
		_0024yhb._0024TYd(p1, p2, p3, p4, p5, p6, p7, out p8);
	}

	public void _0024uYd(int p1)
	{
		_0024yhb._0024uYd(p1);
	}

	public void _0024UYd(JiuruTowerType p1, int p2, List<BagItem> p3, out JiuruTowerSweepInterfaceInfo p4)
	{
		_0024yhb._0024UYd(p1, p2, p3, out p4);
	}

	public void _0024RXd(int p1)
	{
		_0024Yhb._0024RXd(p1);
	}

	public void _0024Pyd(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024zhb._0024Pyd(p1, p2);
	}

	public void _0024qyd(int p1, BattleRecord p2, bool p3)
	{
		_0024zhb._0024qyd(p1, p2, p3);
	}

	public void _0024Qyd(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024zhb._0024Qyd(p1, p2);
	}

	public void _0024ryd(ulong p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, int p7, out GuildBattleAttackFormationFinishInterfaceInfo p8)
	{
		_0024zhb._0024ryd(p1, p2, p3, p4, p5, p6, p7, out p8);
	}

	public void _0024Ryd(int p1, GuildBattlePVEBattleInfo p2)
	{
		_0024zhb._0024Ryd(p1, p2);
	}

	public void _0024syd(int p1, BattleRecord p2, bool p3, List<int> p4, List<BagItem> p5, int p6, GuildBattlePVEFinishInterfaceInfo p7)
	{
		_0024zhb._0024syd(p1, p2, p3, p4, p5, p6, p7);
	}

	public void _0024Syd(List<BagItem> p1)
	{
		_0024zhb._0024Syd(p1);
	}

	public int _0024tyd()
	{
		return _0024zhb._0024tyd();
	}

	public bool _0024Tyd(int p1)
	{
		return _0024zhb._0024Tyd(p1);
	}

	public HashSet<int> _0024uyd(int p1)
	{
		return _0024zhb._0024uyd(p1);
	}

	public void _0024Uyd(int p1, List<BagItem> p2)
	{
		_0024zhb._0024Uyd(p1, p2);
	}

	public void _0024xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4)
	{
		_0024Zhb._0024xyd(p1, p2, p3, p4);
	}

	public void _0024Xyd(int p1, int p2, int p3, HomeTravelHistoryInfo p4)
	{
		_0024Zhb._0024Xyd(p1, p2, p3, p4);
	}

	public void _0024yyd(Dictionary<int, int> p1, Dictionary<int, int> p2)
	{
		_0024Zhb._0024yyd(p1, p2);
	}

	public void _0024Yyd(int p1)
	{
		_0024Zhb._0024Yyd(p1);
	}

	public void _0024fYd(int p1, List<BagItem> p2, int p3)
	{
		_0024Zhb._0024fYd(p1, p2, p3);
	}

	public void _0024Zyd(int p1, int p2, int p3, DateTime p4, DateTime p5, List<PlantSeedEventInfo> p6)
	{
		_0024Zhb._0024Zyd(p1, p2, p3, p4, p5, p6);
	}

	public void _0024aYd(int p1, IEnumerable<PlantSeedEventInfo> p2)
	{
		_0024Zhb._0024aYd(p1, p2);
	}

	public void _0024AYd(DateTime p1)
	{
		_0024Zhb._0024AYd(p1);
	}

	public void _0024bYd()
	{
		_0024Zhb._0024bYd();
	}

	public void _0024BYd(HomeAutoData p1)
	{
		_0024Zhb._0024BYd(p1);
	}

	public void _0024cYd(DateTime p1)
	{
		_0024Zhb._0024cYd(p1);
	}

	public List<ItemInfo> _0024CYd()
	{
		return _0024Zhb._0024CYd();
	}

	public List<ItemInfo> _0024dYd(List<HomeAutoTravelData> p1, int p2)
	{
		return _0024Zhb._0024dYd(p1, p2);
	}

	public int _0024DYd(List<HomeAutoTravelData> p1)
	{
		return _0024Zhb._0024DYd(p1);
	}

	public void _0024eYd(List<HomeTravelInfo> p1)
	{
		_0024Zhb._0024eYd(p1);
	}

	public void _0024EYd(Dictionary<int, int> p1, Dictionary<int, int> p2)
	{
		_0024Zhb._0024EYd(p1, p2);
	}

	public int _0024yUd()
	{
		return _0024AHb._0024yUd();
	}

	public void _0024YUd(int p1, bool p2, bool p3, List<int> p4)
	{
		_0024AHb._0024YUd(p1, p2, p3, p4);
	}

	public void _0024zUd(int p1)
	{
		_0024AHb._0024zUd(p1);
	}

	public void _0024UVd(int p1, bool p2)
	{
		_0024bHb._0024UVd(p1, p2);
	}

	public void _0024vVd(int p1, bool p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, out CliqueChallengeBattleFinishInterfaceInfo p7)
	{
		_0024bHb._0024vVd(p1, p2, p3, p4, p5, p6, out p7);
	}

	public void _0024VVd(CliqueChallengeEventInfo p1)
	{
		_0024bHb._0024VVd(p1);
	}

	public void _0024wVd(List<CliqueChallengeEventInfo> p1)
	{
		_0024bHb._0024wVd(p1);
	}

	public void _0024WVd(List<CliqueChallengeCliqueType> p1, int p2, List<BagItem> p3)
	{
		_0024bHb._0024WVd(p1, p2, p3);
	}

	public void _0024xVd(List<BagItem> p1)
	{
		_0024bHb._0024xVd(p1);
	}

	public CliqueChallengeEventInfo _0024XVd(int p1)
	{
		return _0024bHb._0024XVd(p1);
	}

	public CliqueChallenge _0024yVd()
	{
		return _0024bHb._0024yVd();
	}

	public int _0024YVd()
	{
		return _0024bHb._0024YVd();
	}

	public int _0024zVd()
	{
		return _0024bHb._0024zVd();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024ZVd(CliqueChallengeCliqueType p1)
	{
		return _0024bHb._0024ZVd(p1);
	}

	public void _0024awd(int p1, List<BagItem> p2)
	{
		_0024bHb._0024awd(p1, p2);
	}

	public void _0024Awd(int p1, int p2, List<BagItem> p3)
	{
		_0024bHb._0024Awd(p1, p2, p3);
	}

	public void _0024CDD(int p1)
	{
		_0024CHb._0024CDD(p1);
	}

	public void _0024dDD(int p1, bool p2, BattleRecord p3, List<int> p4)
	{
		_0024CHb._0024dDD(p1, p2, p3, p4);
	}

	public void _0024DDD(out int p1, out int p2)
	{
		_0024CHb._0024DDD(out p1, out p2);
	}

	public void _0024kaD(int p1, IDictionary<int, int> p2, IEnumerable<PrizeRecord> p3, int p4)
	{
		_0024cHb._0024kaD(p1, p2, p3, p4);
	}

	public bool _0024LYd(JewelryPlanInfo p1)
	{
		return _0024dHb._0024LYd(p1);
	}

	public bool _0024mYd(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public bool _0024MYd(int p1, int p2)
	{
		return _0024dHb._0024MYd(p1, p2);
	}

	public int _0024PeD()
	{
		return _0024DHb._0024PeD();
	}

	public void _0024qeD(int p1, int p2, IEnumerable<int> p3)
	{
		_0024DHb._0024qeD(p1, p2, p3);
	}

	public void _0024QeD(bool p1, TianDiZhanJiChallengeLevelInfo p2, BattleResultStatInfo p3)
	{
		_0024DHb._0024QeD(p1, p2, p3);
	}

	public void _0024reD(int p1)
	{
		_0024DHb._0024reD(p1);
	}

	public int _0024ReD(TianDiZhanJiChallengeLevelInfo p1)
	{
		return _0024DHb._0024ReD(p1);
	}

	public void _0024mDD(List<TearlessGateResultInfo> p1)
	{
		_0024EHb._0024mDD(p1);
	}

	public void _0024MDD()
	{
		_0024EHb._0024MDD();
	}

	public void _0024nDD(List<TearlessGateResultInfo> p1)
	{
		_0024EHb._0024nDD(p1);
	}

	public void _0024NDD(List<TearlessGateResultInfo> p1)
	{
		_0024EHb._0024NDD(p1);
	}

	public void _0024oDD(Grid2D p1, List<int> p2, int p3)
	{
		_0024EHb._0024oDD(p1, p2, p3);
	}

	public void _0024ODD(Grid2D p1, BattleRecord p2, TearlessGateBattleFinishResult p3)
	{
		_0024EHb._0024ODD(p1, p2, p3);
	}

	public void _0024pDD(List<BagItem> p1)
	{
		_0024EHb._0024pDD(p1);
	}

	public void _0024PDD(List<TearlessGateResultInfo> p1)
	{
		_0024EHb._0024PDD(p1);
	}

	public void _0024qDD()
	{
		_0024EHb._0024qDD();
	}

	public void _0024QDD(TearlessGateGameInfo p1)
	{
		_0024EHb._0024QDD(p1);
	}

	public TearlessGateGameInfo _0024rDD()
	{
		return _0024EHb._0024rDD();
	}

	public TearlessGateLevelInfo _0024RDD()
	{
		return _0024EHb._0024RDD();
	}

	public TearlessGateGridInfo[,] _0024sDD()
	{
		return _0024EHb._0024sDD();
	}

	public HashSet<int> _0024SDD()
	{
		return _0024EHb._0024SDD();
	}

	public int _0024tDD()
	{
		return _0024EHb._0024tDD();
	}

	public bool _0024TDD(Grid2D p1, int p2, int p3, List<TearlessGateResultInfo> p4, out int p5)
	{
		return _0024EHb._0024TDD(p1, p2, p3, p4, out p5);
	}

	public IEnumerable<TearlessGateStoreItem> _0024uDD(Grid2D p1)
	{
		return _0024EHb._0024uDD(p1);
	}

	public bool _0024vDD(int p1, int p2, List<TearlessGateResultInfo> p3, out int p4)
	{
		return _0024EHb._0024vDD(p1, p2, p3, out p4);
	}

	public IEnumerable<TearlessGateStoreItem> _0024VDD()
	{
		return _0024EHb._0024VDD();
	}

	public bool _0024wDD(List<TearlessGateStoreItem> p1)
	{
		return _0024EHb._0024wDD(p1);
	}

	public TearlessGateStoreItem _0024UDD(Grid2D p1, int p2)
	{
		return _0024EHb._0024UDD(p1, p2);
	}

	public void _0024WDD(int p1, Grid2D p2, List<TearlessGateResultInfo> p3)
	{
		_0024EHb._0024WDD(p1, p2, p3);
	}

	public bool _0024xDD(int p1, Grid2D p2, out int p3)
	{
		return _0024EHb._0024xDD(p1, p2, out p3);
	}

	public bool _0024leD(int p1, out int p2)
	{
		return _0024EHb._0024leD(p1, out p2);
	}

	public void _0024LeD(int p1)
	{
		_0024EHb._0024LeD(p1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024meD(int p1)
	{
		return _0024EHb._0024meD(p1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024MeD(int p1, out int p2)
	{
		return _0024EHb._0024MeD(p1, out p2);
	}

	public int _0024neD(int p1)
	{
		return _0024EHb._0024neD(p1);
	}

	public int _0024NeD(ConfigDataTearlessGateFacultyInfo p1)
	{
		return _0024EHb._0024NeD(p1);
	}

	public bool _0024oeD(ConfigDataTearlessGateFacultyLevelInfo p1)
	{
		return _0024EHb._0024oeD(p1);
	}

	public void _0024beD(int p1)
	{
		_0024EHb._0024beD(p1);
	}

	public void _0024BeD(int p1)
	{
		_0024EHb._0024BeD(p1);
	}

	public void _0024ceD(int p1, int p2)
	{
		_0024EHb._0024ceD(p1, p2);
	}

	public bool _0024CeD(int p1)
	{
		return _0024EHb._0024CeD(p1);
	}

	public bool _0024deD(int p1)
	{
		return _0024EHb._0024deD(p1);
	}

	public bool _0024DeD(int p1)
	{
		return _0024EHb._0024DeD(p1);
	}

	public int _0024eeD(int p1)
	{
		return _0024EHb._0024eeD(p1);
	}

	public bool _0024EeD(int p1, int p2)
	{
		return _0024EHb._0024EeD(p1, p2);
	}

	public IEnumerable<int> _0024YDD()
	{
		return _0024EHb._0024YDD();
	}

	public int _0024zDD(int p1, int p2 = 0)
	{
		return _0024EHb._0024zDD(p1, p2);
	}

	public int _0024ZDD(int p1)
	{
		return _0024EHb._0024ZDD(p1);
	}

	public int _0024aeD(int p1, int p2 = 0)
	{
		return _0024EHb._0024aeD(p1, p2);
	}

	public int _0024AeD(int p1)
	{
		return _0024EHb._0024AeD(p1);
	}

	public ITearlessGateBuf _0024feD(int p1)
	{
		return _0024EHb._0024feD(p1);
	}

	public void _0024FeD(int p1, Grid2D p2, int p3, List<TearlessGateResultInfo> p4)
	{
		_0024EHb._0024FeD(p1, p2, p3, p4);
	}

	public int _0024geD(int p1)
	{
		return _0024EHb._0024geD(p1);
	}

	public int _0024GeD()
	{
		return _0024EHb._0024GeD();
	}

	public void _0024OeD(List<TianDiJourneyMilestoneRankQueryItem> p1)
	{
		_0024eHb._0024OeD(p1);
	}

	public void _0024peD(List<TianDiJourneyAbyssChallengeHardItem> p1)
	{
		_0024eHb._0024peD(p1);
	}

	public void _0024aWd(int p1, List<DunHuangMuralRegionInfo> p2)
	{
		_0024fHb._0024aWd(p1, p2);
	}

	public void _0024AWd(int p1)
	{
		_0024fHb._0024AWd(p1);
	}

	public void _0024xxd(int p1, int p2, List<int> p3)
	{
		_0024FHb._0024xxd(p1, p2, p3);
	}

	public void _0024Xxd(List<FishScoreInfo> p1)
	{
		_0024FHb._0024Xxd(p1);
	}

	public int _0024yxd(int p1)
	{
		return _0024FHb._0024yxd(p1);
	}

	public bool _0024Yxd(int p1)
	{
		return _0024FHb._0024Yxd(p1);
	}

	public bool _0024zxd()
	{
		return _0024FHb._0024zxd();
	}

	public FishScoreInfo _0024Zxd()
	{
		return _0024FHb._0024Zxd();
	}

	public void _0024cxd(int p1)
	{
		_0024gHb._0024cxd(p1);
	}

	public void _0024Cxd(int p1, int p2)
	{
		_0024gHb._0024Cxd(p1, p2);
	}

	public void _0024dxd(int p1)
	{
		_0024gHb._0024dxd(p1);
	}

	public void _0024Dxd(int p1, int p2)
	{
		_0024gHb._0024Dxd(p1, p2);
	}

	public void _0024exd(int p1, int p2)
	{
		_0024gHb._0024exd(p1, p2);
	}

	public void _0024Exd(int p1, int p2, int p3)
	{
		_0024gHb._0024Exd(p1, p2, p3);
	}

	public void _0024fxd(int p1, int p2, int p3)
	{
		_0024gHb._0024fxd(p1, p2, p3);
	}

	public void _0024Fxd(int p1, int p2, List<BagItem> p3, out Dictionary<int, int> p4, out int p5)
	{
		_0024gHb._0024Fxd(p1, p2, p3, out p4, out p5);
	}

	public void _0024Gxd(int p1, int p2)
	{
		_0024gHb._0024Gxd(p1, p2);
	}

	public FaBaoFormationSetupActor _0024gxd(int p1)
	{
		return _0024gHb._0024gxd(p1);
	}

	public bool _0024hxd(BattleType p1, List<int> p2, out List<ConfigDataFaBaoAttachEnergyActivityInfo> p3, out int p4)
	{
		return _0024gHb._0024hxd(p1, p2, out p3, out p4);
	}

	public void _0024Hxd(Dictionary<int, int> p1)
	{
		_0024gHb._0024Hxd(p1);
	}

	public int _0024ixd()
	{
		return _0024gHb._0024ixd();
	}

	public IFaBaoActor _0024jxd(int p1, int p2)
	{
		return _0024gHb._0024jxd(p1, p2);
	}

	public IFaBaoActor _0024Jxd(int p1, int p2, Dictionary<int, int> p3)
	{
		return _0024gHb._0024Jxd(p1, p2, p3);
	}

	public void _0024mfD(int p1, int p2, bool p3, int p4)
	{
		_0024GHb._0024mfD(p1, p2, p3, p4);
	}

	public void _0024MfD(int p1, int p2, bool p3, int p4)
	{
		_0024GHb._0024MfD(p1, p2, p3, p4);
	}

	public void _0024nfD(int p1, List<BagItem> p2)
	{
		_0024GHb._0024nfD(p1, p2);
	}

	public YunShanActorInfo _0024NfD(int p1, int p2)
	{
		return _0024GHb._0024NfD(p1, p2);
	}

	public IEnumerable<YunShanActorInfo> _0024ofD(int p1)
	{
		return _0024GHb._0024ofD(p1);
	}

	public new bool _0024FGD(int p1, int p2)
	{
		return _0024GHb._0024FGD(p1, p2);
	}

	public void _0024OfD(int p1, int p2)
	{
		_0024GHb._0024OfD(p1, p2);
	}

	public void _0024pfD(int p1, List<BagItem> p2, YunShanEventBattleResult p3)
	{
		_0024GHb._0024pfD(p1, p2, p3);
	}

	public IEnumerable<YunShanGuardInfo> _0024PfD(int p1)
	{
		return _0024GHb._0024PfD(p1);
	}

	public YunShanGuardInfo _0024qfD(int p1, int p2)
	{
		return _0024GHb._0024qfD(p1, p2);
	}

	public void _0024QfD(int p1, int p2, ushort p3, int p4)
	{
		_0024GHb._0024QfD(p1, p2, p3, p4);
	}

	public void _0024rfD(int p1, int p2, ushort p3)
	{
		_0024GHb._0024rfD(p1, p2, p3);
	}

	public void _0024RfD(int p1, int p2)
	{
		_0024GHb._0024RfD(p1, p2);
	}

	public void _0024sfD(int p1, bool p2, List<BagItem> p3, BattleRecord p4)
	{
		_0024GHb._0024sfD(p1, p2, p3, p4);
	}

	public void _0024SfD(int p1, List<BagItem> p2)
	{
		_0024GHb._0024SfD(p1, p2);
	}

	public YunShanClientData _0024tfD(int p1)
	{
		return _0024GHb._0024tfD(p1);
	}

	public void _0024TfD(int p1, YunShanRefineDemonSingleGameStatistic p2)
	{
		_0024GHb._0024TfD(p1, p2);
	}

	public void _0024nud(int p1)
	{
		_0024hHb._0024nud(p1);
	}

	public List<int> _0024Nud()
	{
		return _0024hHb._0024Nud();
	}

	public bool _0024oud(int p1)
	{
		return _0024hHb._0024oud(p1);
	}

	public void _0024iaD(int p1, int p2)
	{
		_0024HHb._0024iaD(p1, p2);
	}

	public bool _0024XDD()
	{
		return _0024EHb._0024XDD();
	}

	public bool _0024yDD()
	{
		return _0024EHb._0024yDD();
	}

	public bool _0024heD()
	{
		return _0024EHb._0024heD();
	}

	public IEnumerable<Grid2D> _0024HeD(SkillFormType p1, Grid2D p2)
	{
		return _0024EHb._0024HeD(p1, p2);
	}

	public bool _0024nwd(int p1, out int p2, out int p3, out int p4)
	{
		return _0024iHb._0024nwd(p1, out p2, out p3, out p4);
	}

	public int _0024Nwd(long p1)
	{
		return _0024iHb._0024Nwd(p1);
	}

	public int _0024owd(long p1)
	{
		return _0024iHb._0024owd(p1);
	}

	public void _0024Owd(bool p1, List<CustomizedCharacterInfo> p2)
	{
		_0024iHb._0024Owd(p1, p2);
	}

	public void _0024Pwd()
	{
		_0024iHb._0024Pwd();
	}

	public void _0024qwd()
	{
		_0024iHb._0024qwd();
	}

	public void _0024pwd(List<CustomizedCharacterInfo> p1)
	{
		_0024iHb._0024pwd(p1);
	}

	public void _0024Qwd(int p1, int p2, bool p3, bool p4)
	{
		_0024iHb._0024Qwd(p1, p2, p3, p4);
	}

	public void _0024rwd(int p1, int p2, bool p3, bool p4)
	{
		_0024iHb._0024rwd(p1, p2, p3, p4);
	}

	public void _0024Rwd(int p1, long p2)
	{
		_0024iHb._0024Rwd(p1, p2);
	}

	public void _0024swd(int p1, CharacterEquipType p2)
	{
		_0024iHb._0024swd(p1, p2);
	}

	public void _0024Swd(int p1, long p2, int p3)
	{
		_0024iHb._0024Swd(p1, p2, p3);
	}

	public void _0024twd(int p1, long p2)
	{
		_0024iHb._0024twd(p1, p2);
	}

	public void _0024JBD(List<long> p1)
	{
		_0024IHb._0024JBD(p1);
	}

	public void _0024kBD(List<KeyValuePair<int, int>> p1)
	{
		_0024IHb._0024kBD(p1);
	}

	public void _0024KBD(Dictionary<int, DateTime> p1)
	{
		_0024IHb._0024KBD(p1);
	}

	public void _0024lBD(int p1)
	{
		_0024IHb._0024lBD(p1);
	}

	public int _0024LBD(int p1)
	{
		return _0024IHb._0024LBD(p1);
	}

	public bool _0024mBD(int p1)
	{
		return _0024IHb._0024mBD(p1);
	}

	public void _0024MBD(int p1)
	{
		_0024IHb._0024MBD(p1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024nBD()
	{
		return _0024IHb._0024nBD();
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024NBD(int p1)
	{
		return _0024IHb._0024NBD(p1);
	}

	public int _0024oBD()
	{
		return _0024IHb._0024oBD();
	}

	public List<SBSectHuanShouCrystalInstance> _0024OBD()
	{
		return _0024IHb._0024OBD();
	}

	public void _0024zbD(List<SBSectChallengeReportInfo> p1)
	{
		_0024IHb._0024zbD(p1);
	}

	public DateTime _0024aBD()
	{
		return _0024IHb._0024aBD();
	}

	public bool _0024GbD(int p1, out int p2, out int p3, out int p4)
	{
		return _0024IHb._0024GbD(p1, out p2, out p3, out p4);
	}

	public int _0024hbD(long p1)
	{
		return _0024IHb._0024hbD(p1);
	}

	public int _0024HbD(long p1)
	{
		return _0024IHb._0024HbD(p1);
	}

	public int _0024ibD()
	{
		return _0024IHb._0024ibD();
	}

	public void _0024IbD(bool p1, List<SBSectCharacterInfo> p2)
	{
		_0024IHb._0024IbD(p1, p2);
	}

	public void _0024jbD()
	{
		_0024IHb._0024jbD();
	}

	public void _0024JbD()
	{
		_0024IHb._0024JbD();
	}

	public void _0024kbD(int p1)
	{
		_0024IHb._0024kbD(p1);
	}

	public void _0024KbD(int p1)
	{
		_0024IHb._0024KbD(p1);
	}

	public void _0024lbD(Dictionary<int, int> p1)
	{
		_0024IHb._0024lbD(p1);
	}

	public void _0024LbD(int p1, int p2)
	{
		_0024IHb._0024LbD(p1, p2);
	}

	public void _0024PbD(int p1, SBSectSeasonStage p2, int p3)
	{
		_0024IHb._0024PbD(p1, p2, p3);
	}

	public void _0024pbD(int p1, SBSectSeasonStage p2, int p3)
	{
		_0024IHb._0024pbD(p1, p2, p3);
	}

	public void _0024mbD(int p1, int p2, bool p3, bool p4)
	{
		_0024IHb._0024mbD(p1, p2, p3, p4);
	}

	public void _0024MbD(int p1, int p2, bool p3, bool p4)
	{
		_0024IHb._0024MbD(p1, p2, p3, p4);
	}

	public void _0024nbD(int p1, long p2)
	{
		_0024IHb._0024nbD(p1, p2);
	}

	public void _0024NbD(int p1, CharacterEquipType p2)
	{
		_0024IHb._0024NbD(p1, p2);
	}

	public void _0024obD(int p1, long p2, int p3)
	{
		_0024IHb._0024obD(p1, p2, p3);
	}

	public void _0024ObD(int p1, long p2)
	{
		_0024IHb._0024ObD(p1, p2);
	}

	public void _0024qbD(int p1, SBSectSeasonStage p2)
	{
		_0024IHb._0024qbD(p1, p2);
	}

	public void _0024QbD(int p1)
	{
		_0024IHb._0024QbD(p1);
	}

	public void _0024rbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5)
	{
		_0024IHb._0024rbD(p1, p2, p3, p4, p5);
	}

	public void _0024RbD(ulong p1, bool p2)
	{
		_0024IHb._0024RbD(p1, p2);
	}

	public void _0024sbD(ulong p1, SBSectDefenceInfo p2, SBSectDefencePlayerSummaryInfo p3, DateTime p4, int p5, ulong p6)
	{
		_0024IHb._0024sbD(p1, p2, p3, p4, p5, p6);
	}

	public void _0024SbD(int p1, List<BagItem> p2)
	{
		_0024IHb._0024SbD(p1, p2);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024tbD()
	{
		return _0024IHb._0024tbD();
	}

	public bool _0024ZbD()
	{
		return _0024IHb._0024ZbD();
	}

	public void _0024CBD(long p1, List<ItemInfo> p2, int p3)
	{
		_0024IHb._0024CBD(p1, p2, p3);
	}

	public void _0024dBD(long p1, List<int> p2, int p3, SBSectHuanShouCrystalTermInfo p4)
	{
		_0024IHb._0024dBD(p1, p2, p3, p4);
	}

	public void _0024DBD(long p1, int p2, SBSectHuanShouCrystalTermInfo p3)
	{
		_0024IHb._0024DBD(p1, p2, p3);
	}

	public void _0024eBD(long p1, bool p2)
	{
		_0024IHb._0024eBD(p1, p2);
	}

	public void _0024EBD(int p1, int p2, long p3)
	{
		_0024IHb._0024EBD(p1, p2, p3);
	}

	public void _0024fBD(int p1, int p2)
	{
		_0024IHb._0024fBD(p1, p2);
	}

	public void _0024FBD(int p1, int p2)
	{
		_0024IHb._0024FBD(p1, p2);
	}

	public void _0024gBD(int p1, string p2)
	{
		_0024IHb._0024gBD(p1, p2);
	}

	public void _0024GBD(int p1)
	{
		_0024IHb._0024GBD(p1);
	}

	public void _0024hBD(int p1, int p2)
	{
		_0024IHb._0024hBD(p1, p2);
	}

	public void _0024HBD(int p1, string p2)
	{
		_0024IHb._0024HBD(p1, p2);
	}

	public void _0024iBD(int p1, int p2)
	{
		_0024IHb._0024iBD(p1, p2);
	}

	public void _0024IBD(int p1)
	{
		_0024IHb._0024IBD(p1);
	}

	public void _0024jBD(int p1)
	{
		_0024IHb._0024jBD(p1);
	}

	public void _0024TbD()
	{
		_0024IHb._0024TbD();
	}

	public IEnumerable<SBSectCityInfo> _0024ubD()
	{
		return _0024IHb._0024ubD();
	}

	public bool _0024UbD()
	{
		return _0024IHb._0024UbD();
	}

	public void _0024vbD(List<BagItem> p1)
	{
		_0024IHb._0024vbD(p1);
	}

	public SBSectDefenceInfo _0024VbD()
	{
		return _0024IHb._0024VbD();
	}

	public void _0024wbD(SBSectCityDefenceSimpleInfo p1)
	{
		_0024IHb._0024wbD(p1);
	}

	public void _0024WbD(int p1, int p2)
	{
		_0024IHb._0024WbD(p1, p2);
	}

	public void _0024xbD(int p1, SBSectAttackCityBattleResult p2, BattleRecord p3, out List<int> p4)
	{
		_0024IHb._0024xbD(p1, p2, p3, out p4);
	}

	public void _0024XbD()
	{
		_0024IHb._0024XbD();
	}

	public void _0024ybD(bool p1)
	{
		_0024IHb._0024ybD(p1);
	}

	public bool _0024YbD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2)
	{
		return _0024IHb._0024YbD(out p1, out p2);
	}

	public void _0024ABD(int p1, int p2)
	{
		_0024IHb._0024ABD(p1, p2);
	}

	public void _0024bBD(int p1)
	{
		_0024IHb._0024bBD(p1);
	}

	public bool _0024BBD(out FormationPlayerInfo p1, out List<PlayerTeamBattleFormationInfo.Item> p2)
	{
		return _0024IHb._0024BBD(out p1, out p2);
	}

	public void _0024haD(int p1, int p2)
	{
		_0024jHb._0024haD(p1, p2);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024HaD(int p1, int p2, BattleRecord p3, bool p4, List<int> p5, List<BagItem> p6, List<BagItem> p7)
	{
		return _0024jHb._0024HaD(p1, p2, p3, p4, p5, p6, p7);
	}

	public SouShenCharacterMonsterRefinerCard _0024kcD(int p1)
	{
		return _0024JHb._0024kcD(p1);
	}

	public SouShenCharacterCard _0024KcD(int p1)
	{
		return _0024JHb._0024KcD(p1);
	}

	public SouShenMonsterCard _0024lcD(int p1)
	{
		return _0024JHb._0024lcD(p1);
	}

	public SouShenSpellCard _0024LcD(int p1)
	{
		return _0024JHb._0024LcD(p1);
	}

	public int _0024mcD(int p1)
	{
		return _0024JHb._0024mcD(p1);
	}

	public bool _0024McD(int p1, out SouShenCharacterMonsterRefinerCard p2, out List<SouShenCharacterCard> p3, out List<SouShenMonsterCard> p4, out List<SouShenSpellCard> p5)
	{
		return _0024JHb._0024McD(p1, out p2, out p3, out p4, out p5);
	}

	public SouShenCharacterCard _0024ncD(int p1, int p2)
	{
		return _0024JHb._0024ncD(p1, p2);
	}

	public IStaticActor _0024NcD(int p1, int p2)
	{
		return _0024JHb._0024NcD(p1, p2);
	}

	public IStaticActor _0024ocD(int p1)
	{
		return _0024JHb._0024ocD(p1);
	}

	public IStaticActor _0024OcD(int p1)
	{
		return _0024JHb._0024OcD(p1);
	}

	public IStaticActor _0024pcD(int p1)
	{
		return _0024JHb._0024pcD(p1);
	}

	public IStaticActor _0024jcD(int p1)
	{
		return _0024JHb._0024jcD(p1);
	}

	public IStaticActor _0024JcD(int p1)
	{
		return _0024JHb._0024JcD(p1);
	}

	public SouShenCharacterMonsterRefinerCard _0024PcD(int p1)
	{
		return _0024JHb._0024PcD(p1);
	}

	public SouShenMonsterCard _0024qcD(int p1, int p2)
	{
		return _0024JHb._0024qcD(p1, p2);
	}

	public SouShenSpellCard _0024QcD(int p1, int p2)
	{
		return _0024JHb._0024QcD(p1, p2);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024rcD()
	{
		return _0024JHb._0024rcD();
	}

	public IEnumerable<int> _0024RcD()
	{
		return _0024JHb._0024RcD();
	}

	public IEnumerable<SouShenCharacterCard> _0024scD()
	{
		return _0024JHb._0024scD();
	}

	public IEnumerable<int> _0024ScD()
	{
		return _0024JHb._0024ScD();
	}

	public IEnumerable<SouShenMonsterCard> _0024tcD()
	{
		return _0024JHb._0024tcD();
	}

	public IEnumerable<int> _0024TcD()
	{
		return _0024JHb._0024TcD();
	}

	public IEnumerable<SouShenSpellCard> _0024ucD()
	{
		return _0024JHb._0024ucD();
	}

	public IEnumerable<int> _0024UcD()
	{
		return _0024JHb._0024UcD();
	}

	public void _0024vcD(SouShenCardGroupInfo p1)
	{
		_0024JHb._0024vcD(p1);
	}

	public void _0024VcD(int p1, int p2, List<int> p3, List<int> p4)
	{
		_0024JHb._0024VcD(p1, p2, p3, p4);
	}

	public void _0024wcD(bool p1, int p2, int p3, bool p4)
	{
		_0024JHb._0024wcD(p1, p2, p3, p4);
	}

	public void _0024WcD(int p1, string p2)
	{
		_0024JHb._0024WcD(p1, p2);
	}

	public void _0024xcD(int p1, List<int> p2)
	{
		_0024JHb._0024xcD(p1, p2);
	}

	public void _0024ycD(List<int> p1)
	{
		_0024JHb._0024ycD(p1);
	}

	public void _0024YcD(int p1, int p2, int p3, bool p4, bool p5)
	{
		_0024JHb._0024YcD(p1, p2, p3, p4, p5);
	}

	public void _0024zcD(int p1)
	{
		_0024JHb._0024zcD(p1);
	}

	public void _0024ZcD(int p1, List<int> p2)
	{
		_0024JHb._0024ZcD(p1, p2);
	}

	public void _0024aCD(List<int> p1, List<BagItem> p2)
	{
		_0024JHb._0024aCD(p1, p2);
	}

	public void _0024ACD(int p1, SouShenCardGroupExportInfo p2)
	{
		_0024JHb._0024ACD(p1, p2);
	}

	public void _0024bCD(List<int> p1, DateTime p2)
	{
		_0024JHb._0024bCD(p1, p2);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024BCD()
	{
		return _0024JHb._0024BCD();
	}

	public void _0024cCD(int p1)
	{
		_0024JHb._0024cCD(p1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024CCD()
	{
		return _0024JHb._0024CCD();
	}

	public void _0024ECD(bool p1, int p2, int p3, int p4)
	{
		_0024JHb._0024ECD(p1, p2, p3, p4);
	}

	public void _0024fCD(BattleRecord p1, SouShenBattleResultInfo p2)
	{
		_0024JHb._0024fCD(p1, p2);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024dCD()
	{
		return _0024JHb._0024dCD();
	}

	public void _0024DCD(int p1)
	{
		_0024JHb._0024DCD(p1);
	}

	public int _0024eCD()
	{
		return _0024JHb._0024eCD();
	}

	public void _0024EcD(SouShenAchieveType p1)
	{
		_0024JHb._0024EcD(p1);
	}

	public void _0024fcD(int p1)
	{
		_0024JHb._0024fcD(p1);
	}

	public bool _0024FcD(int p1)
	{
		return _0024JHb._0024FcD(p1);
	}

	public bool _0024gcD(int p1)
	{
		return _0024JHb._0024gcD(p1);
	}

	public bool _0024GcD(int p1, SouShenExploreEventUnlockCondition p2)
	{
		return _0024JHb._0024GcD(p1, p2);
	}

	public bool _0024hcD(int p1, out DateTime p2)
	{
		return _0024JHb._0024hcD(p1, out p2);
	}

	public void _0024HcD(int p1, List<BagItem> p2)
	{
		_0024JHb._0024HcD(p1, p2);
	}

	public bool _0024icD(int p1, out SouShenExploreClientData p2)
	{
		return _0024JHb._0024icD(p1, out p2);
	}

	public void _0024FCD(List<BagItem> p1)
	{
		_0024JHb._0024FCD(p1);
	}

	public void _0024gCD(SouShenPVPBattleReportInfo p1)
	{
		_0024JHb._0024gCD(p1);
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024GCD()
	{
		return _0024JHb._0024GCD();
	}

	public void _0024hCD(SouShenCardPoolInfo p1, int p2, List<int> p3, List<int> p4, int p5)
	{
		_0024JHb._0024hCD(p1, p2, p3, p4, p5);
	}

	public void _0024HCD(int p1)
	{
		_0024JHb._0024HCD(p1);
	}

	public void _0024iCD(int p1)
	{
		_0024JHb._0024iCD(p1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024ICD()
	{
		return _0024JHb._0024ICD();
	}

	public bool _0024jCD()
	{
		return _0024JHb._0024jCD();
	}

	public int _0024JCD()
	{
		return _0024JHb._0024JCD();
	}

	public int _0024kCD()
	{
		return _0024JHb._0024kCD();
	}

	public void _0024YTd(int p1, int p2, List<int> p3, DateTime p4, int p5)
	{
		_0024kHb._0024YTd(p1, p2, p3, p4, p5);
	}

	public void _0024zTd()
	{
		_0024kHb._0024zTd();
	}

	public void _0024ZTd(GameFunctionType p1, bool p2)
	{
		_0024kHb._0024ZTd(p1, p2);
	}

	public void _0024aud(GameFunctionType p1)
	{
		_0024kHb._0024aud(p1);
	}

	public void _0024Aud(int p1)
	{
		_0024kHb._0024Aud(p1);
	}

	public void _0024bud(int p1)
	{
		_0024kHb._0024bud(p1);
	}

	public void _0024Bud()
	{
		_0024kHb._0024Bud();
	}

	public void _0024cud(AppointCompleteInfo p1)
	{
		_0024kHb._0024cud(p1);
	}

	public AppointInfo _0024Cud()
	{
		return _0024kHb._0024Cud();
	}

	public int _0024dud()
	{
		return _0024kHb._0024dud();
	}

	public int _0024Dud()
	{
		return _0024kHb._0024Dud();
	}

	public List<GameFunctionType> _0024eud()
	{
		return _0024kHb._0024eud();
	}

	public GameFunctionType _0024Eud()
	{
		return _0024kHb._0024Eud();
	}

	public void _0024bfD(XiyouGameInfo p1)
	{
		_0024KHb._0024bfD(p1);
	}

	public void _0024BfD()
	{
		_0024KHb._0024BfD();
	}

	public void _0024cfD(XiyouWayPointInfo p1)
	{
		_0024KHb._0024cfD(p1);
	}

	public void _0024CfD(int p1, List<int> p2)
	{
		_0024KHb._0024CfD(p1, p2);
	}

	public void _0024dfD(int p1, List<int> p2, XiyouEventInfo p3)
	{
		_0024KHb._0024dfD(p1, p2, p3);
	}

	public void _0024DfD(List<XiyouGetRewardReqParam> p1)
	{
		_0024KHb._0024DfD(p1);
	}

	public void _0024efD(XiyouOpenedCardPackInfo p1, int p2, int p3)
	{
		_0024KHb._0024efD(p1, p2, p3);
	}

	public void _0024EfD(List<int> p1)
	{
		_0024KHb._0024EfD(p1);
	}

	public void _0024ffD(int p1, int p2)
	{
		_0024KHb._0024ffD(p1, p2);
	}

	public void _0024FfD(BattleRecord p1, XiyouWayPointBattleResultInfo p2)
	{
		_0024KHb._0024FfD(p1, p2);
	}

	public void _0024gfD(int p1, XiyouGameRecordInfo p2)
	{
		_0024KHb._0024gfD(p1, p2);
	}

	public void _0024GfD(int p1)
	{
		_0024KHb._0024GfD(p1);
	}

	public int _0024hfD()
	{
		return _0024KHb._0024hfD();
	}

	public int _0024HfD()
	{
		return _0024KHb._0024HfD();
	}

	public int _0024ifD()
	{
		return _0024KHb._0024ifD();
	}

	public XiyouGameRecordInfo _0024IfD()
	{
		return _0024KHb._0024IfD();
	}

	public DateTime _0024jfD(int p1)
	{
		return _0024KHb._0024jfD(p1);
	}

	public void _0024JfD(int p1, int p2, int p3)
	{
		_0024KHb._0024JfD(p1, p2, p3);
	}

	public void _0024kfD(BattleRecord p1, XiyouBossBattleResultInfo p2)
	{
		_0024KHb._0024kfD(p1, p2);
	}

	public void _0024KfD(int p1, int p2)
	{
		_0024KHb._0024KfD(p1, p2);
	}

	public bool _0024lfD(int p1, int p2, out int p3)
	{
		return _0024KHb._0024lfD(p1, p2, out p3);
	}

	public bool _0024HWd(EquipSeparatorType p1)
	{
		return _0024lHb._0024HWd(p1);
	}

	public void _0024iWd(EquipSeparatorType p1)
	{
		_0024lHb._0024iWd(p1);
	}

	public void _0024JWd(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5)
	{
		_0024lHb._0024JWd(p1, p2, p3, p4, p5);
	}

	public void _0024kWd(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out List<int> p6)
	{
		_0024lHb._0024kWd(p1, p2, p3, p4, p5, out p6);
	}

	public void _0024KWd(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out List<int> p6)
	{
		_0024lHb._0024KWd(p1, p2, p3, p4, p5, out p6);
	}

	public void _0024lWd(EquipSeparatorType p1, int p2, int p3, int p4, bool p5)
	{
		_0024lHb._0024lWd(p1, p2, p3, p4, p5);
	}

	public void _0024LWd(EquipSeparatorType p1, int p2, int p3)
	{
		_0024lHb._0024LWd(p1, p2, p3);
	}

	public void _0024mWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4)
	{
		_0024lHb._0024mWd(p1, p2, p3, out p4);
	}

	public void _0024MWd(EquipSeparatorType p1, int p2, int p3, out List<int> p4)
	{
		_0024lHb._0024MWd(p1, p2, p3, out p4);
	}

	public void _0024nWd(EquipSeparatorType p1, int p2, bool p3, int p4, int p5, out int p6)
	{
		_0024lHb._0024nWd(p1, p2, p3, p4, p5, out p6);
	}

	public void _0024IWd(EquipSeparatorType p1)
	{
		_0024lHb._0024IWd(p1);
	}

	public void _0024jWd(EquipSeparatorType p1, int p2, bool p3)
	{
		_0024lHb._0024jWd(p1, p2, p3);
	}

	public IEnumerable<IStaticActor> _0024NWd(EquipSeparatorType p1)
	{
		return _0024lHb._0024NWd(p1);
	}

	public IEnumerable<IStaticActor> _0024oWd(EquipSeparatorType p1)
	{
		return _0024lHb._0024oWd(p1);
	}

	public int _0024OWd(EquipSeparatorType p1, long p2)
	{
		return _0024lHb._0024OWd(p1, p2);
	}

	public int _0024pWd(EquipSeparatorType p1, long p2)
	{
		return _0024lHb._0024pWd(p1, p2);
	}

	public int _0024PWd(EquipSeparatorType p1, int p2, int p3)
	{
		return _0024lHb._0024PWd(p1, p2, p3);
	}

	public int _0024qWd(EquipSeparatorType p1, int p2, out int p3)
	{
		return _0024lHb._0024qWd(p1, p2, out p3);
	}

	public bool _0024QWd(EquipSeparatorType p1)
	{
		return _0024lHb._0024QWd(p1);
	}

	public IEnumerable<int> _0024rWd(EquipSeparatorType p1)
	{
		return _0024lHb._0024rWd(p1);
	}

	public SoulPlanInfo _0024RWd(EquipSeparatorType p1, int p2)
	{
		return _0024lHb._0024RWd(p1, p2);
	}

	public bool _0024sWd(EquipSeparatorType p1, int p2, out int p3, out int p4, out int p5)
	{
		return _0024lHb._0024sWd(p1, p2, out p3, out p4, out p5);
	}

	public bool _0024SWd(EquipSeparatorType p1, IStaticActor p2, int p3, bool p4, bool p5, out int p6)
	{
		return _0024lHb._0024SWd(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024tWd(EquipSeparatorType p1, int p2, int p3, List<int> p4, out int p5)
	{
		return _0024lHb._0024tWd(p1, p2, p3, p4, out p5);
	}

	public void _0024UAD(int p1)
	{
		_0024mHb._0024UAD(p1);
	}

	public void _0024vAD(int p1, bool p2, List<int> p3, List<int> p4, BattleRecord p5, List<RiftReviewSectionInfo> p6)
	{
		_0024mHb._0024vAD(p1, p2, p3, p4, p5, p6);
	}

	public void _0024VAD(RiftChapterDifficult p1, out ItemInfo p2, out int p3, out int p4)
	{
		_0024mHb._0024VAD(p1, out p2, out p3, out p4);
	}

	public void _0024wAD(int p1, out ItemInfo p2, out int p3, out int p4)
	{
		_0024mHb._0024wAD(p1, out p2, out p3, out p4);
	}

	public void _0024WAD(int p1)
	{
		_0024mHb._0024WAD(p1);
	}

	public bool _0024xAD(int p1, out int p2, out int p3)
	{
		return _0024mHb._0024xAD(p1, out p2, out p3);
	}

	public void _0024oYd(int p1, int p2)
	{
		_0024MHb._0024oYd(p1, p2);
	}

	public void _0024OYd(int p1, bool p2, List<BagItem> p3, List<int> p4, BattleRecord p5)
	{
		_0024MHb._0024OYd(p1, p2, p3, p4, p5);
	}

	public void _0024pYd(int p1, List<BagItem> p2, List<int> p3)
	{
		_0024MHb._0024pYd(p1, p2, p3);
	}

	public void _0024PYd()
	{
		_0024MHb._0024PYd();
	}

	public int _0024qYd()
	{
		return _0024MHb._0024qYd();
	}

	public HashSet<int> _0024QYd()
	{
		return _0024MHb._0024QYd();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024rYd()
	{
		return _0024MHb._0024rYd();
	}

	public HashSet<int> _0024RYd()
	{
		return _0024MHb._0024RYd();
	}

	public JiuruCompanionEnterInfo _0024sYd(int p1)
	{
		return _0024MHb._0024sYd(p1);
	}

	public void _0024GlB(int p1, int p2)
	{
		_0024nHb._0024vED(p1, p2);
	}

	public void _0024hlB(int p1, int p2, int p3)
	{
		_0024nHb._0024VED(p1, p2, p3);
	}

	public void _0024HlB(int p1, int p2, bool p3, List<BagItem> p4, List<BagItem> p5, List<RewardSlotKey> p6, int p7, bool p8, List<int> p9, BattleRecord p10, List<int> p11)
	{
		_0024nHb._0024wED(p1, p2, p3, p4, p5, p6, p7, p8, p9, p10, p11);
	}

	public void _0024ilB(int p1, int p2, List<BagItem> p3, List<RewardSlotKey> p4, List<int> p5)
	{
		_0024nHb._0024WED(p1, p2, p3, p4, p5);
	}

	public void _0024IlB(int p1)
	{
		_0024nHb._0024xED(p1);
	}

	public void _0024jlB(int p1, int p2, int p3)
	{
		_0024nHb._0024XED(p1, p2, p3);
	}

	public ConfigDataWuDaoCupLevelInfo _0024JlB(int p1, int p2)
	{
		return _0024nHb._0024yED(p1, p2);
	}

	public int _0024klB(int p1, int p2)
	{
		return _0024nHb._0024YED(p1, p2);
	}

	public HashSet<int> _0024KlB(int p1, int p2)
	{
		return _0024nHb._0024zED(p1, p2);
	}

	public int _0024llB(int p1)
	{
		return _0024nHb._0024ZED(p1);
	}

	public HashSet<int> _0024LlB(int p1)
	{
		return _0024nHb._0024afD(p1);
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024mlB()
	{
		return _0024nHb._0024AfD();
	}

	public IEnumerable<ULRBoxInfo> _0024FED()
	{
		return _0024oHb._0024FED();
	}

	public bool _0024gED(int p1, int p2)
	{
		return _0024oHb._0024gED(p1, p2);
	}

	public bool _0024GED(int p1)
	{
		return _0024oHb._0024GED(p1);
	}

	public int _0024hED(int p1)
	{
		return _0024oHb._0024hED(p1);
	}

	public bool _0024Kxd(int p1, int p2)
	{
		return _0024OHb._0024Kxd(p1, p2);
	}

	public void _0024bWd(int p1, bool p2, int p3)
	{
		_0024pHb._0024bWd(p1, p2, p3);
	}

	public void _0024BWd(int p1, bool p2, bool p3, List<BagItem> p4, BattleRecord p5)
	{
		_0024pHb._0024BWd(p1, p2, p3, p4, p5);
	}

	public void _0024cWd(int p1)
	{
		_0024pHb._0024cWd(p1);
	}

	public EightDiagramFightRecord _0024CWd(int p1)
	{
		return _0024pHb._0024CWd(p1);
	}

	public EightDiagramRewardInfo _0024dWd(int p1)
	{
		return _0024pHb._0024dWd(p1);
	}

	public IEnumerable<int> _0024DWd(int p1)
	{
		return _0024pHb._0024DWd(p1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024eWd(int p1)
	{
		return _0024pHb._0024eWd(p1);
	}

	public void _0024lTd(int p1, int p2, List<BagItem> p3)
	{
		_0024PHb._0024lTd(p1, p2, p3);
	}

	public void _0024LTd(int p1, int p2)
	{
		_0024PHb._0024LTd(p1, p2);
	}

	public void _0024mTd(int p1, BattleRecord p2, BattleResultStatInfo p3, out List<CharSimpleInfo> p4)
	{
		_0024PHb._0024mTd(p1, p2, p3, out p4);
	}

	public AbyssReappearLevelInfo _0024MTd(int p1)
	{
		return _0024PHb._0024MTd(p1);
	}

	public void _0024Dwd(int p1)
	{
		_0024qHb._0024Dwd(p1);
	}

	public void _0024ewd(int p1, List<int> p2)
	{
		_0024qHb._0024ewd(p1, p2);
	}

	public void _0024Ewd(int p1, int p2)
	{
		_0024qHb._0024Ewd(p1, p2);
	}

	public void _0024fwd(int p1, BattleRecord p2, BattleStatisticsInfo p3, List<int> p4)
	{
		_0024qHb._0024fwd(p1, p2, p3, p4);
	}

	public void _0024Fwd(int p1, List<BagItem> p2)
	{
		_0024qHb._0024Fwd(p1, p2);
	}

	public int _0024gwd(int p1)
	{
		return _0024qHb._0024gwd(p1);
	}

	public bool _0024Gwd(int p1, out int p2)
	{
		return _0024qHb._0024Gwd(p1, out p2);
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024hwd(int p1)
	{
		return _0024qHb._0024hwd(p1);
	}

	public bool _0024Hwd(int p1, out int p2)
	{
		return _0024qHb._0024Hwd(p1, out p2);
	}

	public int _0024iwd(int p1)
	{
		return _0024qHb._0024iwd(p1);
	}

	public bool _0024Iwd(int p1, int p2)
	{
		return _0024qHb._0024Iwd(p1, p2);
	}

	public int _0024jwd(int p1, int p2)
	{
		return _0024qHb._0024jwd(p1, p2);
	}

	public FengShenRoundInfo _0024lxd()
	{
		return _0024QHb._0024lxd();
	}

	public IStaticActor _0024Lxd(int p1, int p2, int p3)
	{
		return _0024QHb._0024Lxd(p1, p2, p3);
	}

	public int _0024mxd(int p1)
	{
		return _0024QHb._0024mxd(p1);
	}

	public void _0024Mxd(int p1, int p2)
	{
		_0024QHb._0024Mxd(p1, p2);
	}

	public void _0024nxd(out FengShenFinalStatisticsInfo p1)
	{
		_0024QHb._0024nxd(out p1);
	}

	public void _0024Nxd(int p1)
	{
		_0024QHb._0024Nxd(p1);
	}

	public void _0024oxd(int p1, int p2, bool p3)
	{
		_0024QHb._0024oxd(p1, p2, p3);
	}

	public void _0024Oxd(int p1, int p2, bool p3)
	{
		_0024QHb._0024Oxd(p1, p2, p3);
	}

	public void _0024pxd(int p1)
	{
		_0024QHb._0024pxd(p1);
	}

	public void _0024Pxd(FengShenTrainingInfo p1, IEnumerable<FengShenMapEventInfo> p2)
	{
		_0024QHb._0024Pxd(p1, p2);
	}

	public void _0024qxd(List<int> p1)
	{
		_0024QHb._0024qxd(p1);
	}

	public void _0024Qxd(int p1)
	{
		_0024QHb._0024Qxd(p1);
	}

	public void _0024rxd(int p1, bool p2, out FengShenFinalStatisticsInfo p3)
	{
		_0024QHb._0024rxd(p1, p2, out p3);
	}

	public void _0024Rxd(FengShenTrainingInfo p1)
	{
		_0024QHb._0024Rxd(p1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024sxd(FengShenTrainingInfo p1, List<int> p2)
	{
		return _0024QHb._0024sxd(p1, p2);
	}

	public FengShenTrainingEffectMultipleResultInfo _0024Sxd(FengShenTrainingInfo p1, FengShenTrainingExecInstructionInfo p2)
	{
		return _0024QHb._0024Sxd(p1, p2);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Txd(int p1)
	{
		return _0024QHb._0024Txd(p1);
	}

	public void _0024txd(FengShenTrainingInfo p1)
	{
		_0024QHb._0024txd(p1);
	}

	public int _0024FYd(int p1)
	{
		return _0024RHb._0024FYd(p1);
	}

	public HotSpringRoleInfo _0024gYd(int p1)
	{
		return _0024RHb._0024gYd(p1);
	}

	public int _0024GYd()
	{
		return _0024RHb._0024GYd();
	}

	public int _0024hYd()
	{
		return _0024RHb._0024hYd();
	}

	public IEnumerable<int> _0024HYd()
	{
		return _0024RHb._0024HYd();
	}

	public void _0024iYd(int p1, int p2, List<int> p3)
	{
		_0024RHb._0024iYd(p1, p2, p3);
	}

	public void _0024IYd(int p1, HotSpringGameStatisticInfo p2)
	{
		_0024RHb._0024IYd(p1, p2);
	}

	public void _0024jYd()
	{
		_0024RHb._0024jYd();
	}

	public void _0024JYd(int p1, int p2, List<BagItem> p3)
	{
		_0024RHb._0024JYd(p1, p2, p3);
	}

	public void _0024kYd(List<HotSpringBroadcastInfo> p1)
	{
		_0024RHb._0024kYd(p1);
	}

	public bool _0024KYd()
	{
		return _0024RHb._0024KYd();
	}

	public HotSpringBroadcastInfo _0024lYd()
	{
		return _0024RHb._0024lYd();
	}

	public bool _0024Lwd(int p1)
	{
		return _0024rHb._0024Lwd(p1);
	}

	public int _0024mwd()
	{
		return _0024rHb._0024mwd();
	}

	public void _0024fbD(WishJewelrySelectResultInfo p1)
	{
		_0024sHb._0024fbD(p1);
	}

	public void _0024FbD(int p1, int p2, int p3)
	{
		_0024sHb._0024FbD(p1, p2, p3);
	}

	public void _0024gbD(ulong p1, List<BagItem> p2)
	{
		_0024sHb._0024gbD(p1, p2);
	}

	public void _0024sXd(int p1, int p2, int p3, List<BagItem> p4)
	{
		_0024SHb._0024sXd(p1, p2, p3, p4);
	}

	public void _0024SXd(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		_0024SHb._0024SXd(p1, p2, p3, p4, p5, p6);
	}

	public void _0024tXd(int p1, int p2, int p3)
	{
		_0024SHb._0024tXd(p1, p2, p3);
	}

	public void _0024TXd(int p1, int p2, int p3, List<BagItem> p4)
	{
		_0024SHb._0024TXd(p1, p2, p3, p4);
	}

	public void _0024uXd(int p1, int p2, List<BagItem> p3)
	{
		_0024SHb._0024uXd(p1, p2, p3);
	}

	public void _0024UXd(int p1, int p2)
	{
		_0024SHb._0024UXd(p1, p2);
	}

	public void _0024vXd(int p1, int p2, int p3)
	{
		_0024SHb._0024vXd(p1, p2, p3);
	}

	public void _0024VXd(int p1, int p2)
	{
		_0024SHb._0024VXd(p1, p2);
	}

	public void _0024wXd(int p1, int p2)
	{
		_0024SHb._0024wXd(p1, p2);
	}

	public void _0024WXd(int p1, int p2, int p3, bool p4)
	{
		_0024SHb._0024WXd(p1, p2, p3, p4);
	}

	public void _0024xXd(int p1, int p2, int p3, bool p4, List<int> p5)
	{
		_0024SHb._0024xXd(p1, p2, p3, p4, p5);
	}

	public void _0024XXd(int p1, int p2, List<int> p3)
	{
		_0024SHb._0024XXd(p1, p2, p3);
	}

	public void _0024yXd(int p1, List<BagItem> p2)
	{
		_0024SHb._0024yXd(p1, p2);
	}

	public void _0024YXd(int p1, int p2)
	{
		_0024SHb._0024YXd(p1, p2);
	}

	public GDTribulationEntryInfo _0024zXd(int p1)
	{
		return _0024SHb._0024zXd(p1);
	}

	public GDTribulationEntryInfo _0024ayd(int p1)
	{
		return _0024SHb._0024ayd(p1);
	}

	public GDTribulationLevelInfo _0024Ayd(int p1, int p2)
	{
		return _0024SHb._0024Ayd(p1, p2);
	}

	public int _0024byd()
	{
		return _0024SHb._0024byd();
	}

	public int _0024Byd()
	{
		return _0024SHb._0024Byd();
	}

	public int _0024cyd()
	{
		return _0024SHb._0024cyd();
	}

	public GDTribulationEntryInfo _0024ZXd()
	{
		return _0024SHb._0024ZXd();
	}

	public bool _0024Cyd(int p1, out int p2, out int p3, out Dictionary<int, int> p4)
	{
		return _0024SHb._0024Cyd(p1, out p2, out p3, out p4);
	}

	public int _0024Eyd(GDTribulationEntryInfo p1, GDTribulationFabaoStrengthType p2)
	{
		return _0024SHb._0024Eyd(p1, p2);
	}

	public void _0024dyd(PlayerTeamBattleFormationInfo p1, ConfigDataBattleSceneInfo p2)
	{
		_0024SHb._0024dyd(p1, p2);
	}

	public bool _0024Dyd(ConfigDataBattleSceneInfo p1, out int p2, out Grid2D p3)
	{
		return _0024SHb._0024Dyd(p1, out p2, out p3);
	}

	public bool _0024eyd(int p1)
	{
		return _0024SHb._0024eyd(p1);
	}

	public void _0024fAD(int p1, int p2)
	{
		_0024tHb._0024fAD(p1, p2);
	}

	public void _0024FAD(int p1, int p2, List<int> p3, List<BagItem> p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		_0024tHb._0024FAD(p1, p2, p3, p4, p5, p6);
	}

	public void _0024gAD(int p1, int p2)
	{
		_0024tHb._0024gAD(p1, p2);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024GAD()
	{
		return _0024tHb._0024GAD();
	}

	public IEnumerable<int> _0024hAD()
	{
		return _0024tHb._0024hAD();
	}

	public int _0024HAD()
	{
		return _0024tHb._0024HAD();
	}

	public int _0024iAD()
	{
		return _0024tHb._0024iAD();
	}

	public int _0024IAD()
	{
		return _0024tHb._0024IAD();
	}

	public void _0024hvd(int p1, int p2, int p3)
	{
		_0024THb._0024hvd(p1, p2, p3);
	}

	public void _0024Hvd(int p1, int p2, List<BagItem> p3, BattleRecord p4, BattleResultStatInfo p5)
	{
		_0024THb._0024Hvd(p1, p2, p3, p4, p5);
	}

	public void _0024avd(BotGameDisplayInfo p1, BotGameSeasonRedisInfo p2)
	{
		_0024uHb._0024avd(p1, p2);
	}

	public void _0024zQe(List<CharSimplestInfo> p1, List<int> p2)
	{
		_0024uHb._0024zQe(p1, p2);
	}

	public void _0024bvd(int p1, bool p2, BotGameBottedInfo p3)
	{
		_0024uHb._0024bvd(p1, p2, p3);
	}

	public void _0024Bvd(int p1, List<BagItem> p2)
	{
		_0024uHb._0024Bvd(p1, p2);
	}

	public void _0024cvd()
	{
		_0024uHb._0024cvd();
	}

	public void _0024Cvd(int p1, ulong p2, BattleRecord p3, BattleResultStatInfo p4)
	{
		_0024uHb._0024Cvd(p1, p2, p3, p4);
	}

	public void _0024dvd(int p1, List<BagItem> p2)
	{
		_0024uHb._0024dvd(p1, p2);
	}

	public int _0024Dvd()
	{
		return _0024uHb._0024Dvd();
	}

	public void _0024evd(int p1, List<BagItem> p2)
	{
		_0024uHb._0024evd(p1, p2);
	}

	public void _0024Evd()
	{
		_0024uHb._0024Evd();
	}

	public void _0024fvd(int p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		_0024uHb._0024fvd(p1, p2, p3);
	}

	public void _0024nYd(int p1, int p2, List<int> p3, int p4)
	{
		_0024vHb._0024nYd(p1, p2, p3, p4);
	}

	public void _0024NYd(int p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		_0024vHb._0024NYd(p1, p2, p3, p4, p5, p6);
	}

	public void _0024kvd(int p1, List<int> p2, Dictionary<int, int> p3, CelebrityStoryEventInfo p4)
	{
		_0024VHb._0024kvd(p1, p2, p3, p4);
	}

	public void _0024Kvd(int p1)
	{
		_0024VHb._0024Kvd(p1);
	}

	public void _0024lvd(int p1, CelebrityStoryEventInfo p2)
	{
		_0024VHb._0024lvd(p1, p2);
	}

	public Dictionary<int, int> _0024Lvd(int p1)
	{
		return _0024VHb._0024Lvd(p1);
	}

	public List<StorySummarySpecialItemInfo> _0024ydD(int p1)
	{
		return _0024wHb._0024ydD(p1);
	}

	public void _0024YdD(int p1, out int p2, out int p3)
	{
		_0024wHb._0024YdD(p1, out p2, out p3);
	}

	public int _0024ZdD(int p1)
	{
		return _0024wHb._0024ZdD(p1);
	}

	public void _0024zdD(int p1, int p2)
	{
		_0024wHb._0024zdD(p1, p2);
	}

	public void _0024tzd(GameFunctionType p1)
	{
		_0024WHb._0024tzd(p1);
	}

	public void _0024Tzd()
	{
		_0024WHb._0024Tzd();
	}

	public void _0024BcD(int p1, IEnumerable<int> p2)
	{
		_0024XHb._0024BcD(p1, p2);
	}

	public void _0024MlB(int p1, int p2, int p3)
	{
		_0024XHb._0024ccD(p1, p2, p3);
	}

	private void _0024gGD(int p1, int p2, int p3)
	{
		_0024MlB(p1, p2, p3);
	}

	void IGamePlayerSixXuanXu._0024ccD(int p1, int p2, int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gGD
		this._0024gGD(p1, p2, p3);
	}

	public void _0024CcD(SixXuanXuBattleFinishResult p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		_0024XHb._0024CcD(p1, p2, p3);
	}

	public void _0024dcD(int p1, int p2)
	{
		_0024XHb._0024dcD(p1, p2);
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024DcD()
	{
		return _0024XHb._0024DcD();
	}

	public int _0024eDD()
	{
		return _0024yHb._0024eDD();
	}

	public void _0024EDD(int p1, int p2, int p3)
	{
		_0024yHb._0024EDD(p1, p2, p3);
	}

	public void _0024fDD(TaiWuXiShuaiCaptureStartResult p1)
	{
		_0024yHb._0024fDD(p1);
	}

	public void _0024FDD(int p1, TaiWuXiShuaiCaptureToolUseResult p2)
	{
		_0024yHb._0024FDD(p1, p2);
	}

	public void _0024gDD(int p1, TaiWuXiShuaiCaptureCommitResult p2)
	{
		_0024yHb._0024gDD(p1, p2);
	}

	public void _0024GDD(int p1)
	{
		_0024yHb._0024GDD(p1);
	}

	public void _0024hDD(int p1, IEnumerable<long> p2, IEnumerable<BagItem> p3)
	{
		_0024yHb._0024hDD(p1, p2, p3);
	}

	public void _0024HDD(int p1, IEnumerable<BagItem> p2)
	{
		_0024yHb._0024HDD(p1, p2);
	}

	public void _0024iDD(int p1, IEnumerable<long> p2)
	{
		_0024yHb._0024iDD(p1, p2);
	}

	public void _0024IDD(TaiWuXiShuaiIdentifyResult p1)
	{
		_0024yHb._0024IDD(p1);
	}

	public void _0024jDD(int p1, int p2, IEnumerable<BagItem> p3)
	{
		_0024yHb._0024jDD(p1, p2, p3);
	}

	public void _0024JDD(int p1, int p2, bool p3, IEnumerable<BagItem> p4)
	{
		_0024yHb._0024JDD(p1, p2, p3, p4);
	}

	public void _0024kDD(int p1, int p2, IEnumerable<BagItem> p3)
	{
		_0024yHb._0024kDD(p1, p2, p3);
	}

	public void _0024yBD(int p1, SimulationGameOperateInfo p2)
	{
		_0024xHb._0024yBD(p1, p2);
	}

	public void _0024YBD(int p1, int p2, List<int> p3, bool p4)
	{
		_0024xHb._0024YBD(p1, p2, p3, p4);
	}

	public void _0024zBD(int p1, int p2)
	{
		_0024xHb._0024zBD(p1, p2);
	}

	public void _0024ZBD(int p1, int p2, int p3)
	{
		_0024xHb._0024ZBD(p1, p2, p3);
	}

	public void _0024acD(int p1, int p2)
	{
		_0024xHb._0024acD(p1, p2);
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024AcD(int p1)
	{
		return _0024xHb._0024AcD(p1);
	}

	public void _0024bcD(int p1, List<int> p2, out Dictionary<int, int> p3)
	{
		_0024xHb._0024bcD(p1, p2, out p3);
	}

	public bool _0024xYd(int p1, List<int> p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4)
	{
		return _0024zHb._0024xYd(p1, p2, p3, out p4);
	}

	public bool _0024XYd(int p1, int p2, List<int> p3)
	{
		return _0024zHb._0024XYd(p1, p2, p3);
	}

	public bool _0024yYd(int p1, int p2)
	{
		return _0024zHb._0024yYd(p1, p2);
	}

	public bool _0024YYd(int p1, int p2, List<int> p3, out MajorBattleFieldOperationResultInfo p4)
	{
		return _0024zHb._0024YYd(p1, p2, p3, out p4);
	}

	public bool _0024zYd(int p1, int p2, MajorBattleFieldTeamBattleInfo p3, int p4)
	{
		return _0024zHb._0024zYd(p1, p2, p3, p4);
	}

	public bool _0024SOE(int p1, int p2, bool p3, int p4, Dictionary<int, int> p5, List<int> p6, BattleRecord p7, BattleStatisticsInfo p8, out MajorBattleFieldOperationResultInfo p9)
	{
		return _0024zHb._0024SOE(p1, p2, p3, p4, p5, p6, p7, p8, out p9);
	}

	public bool _0024azd(int p1, out MajorBattleFieldOperationResultInfo p2)
	{
		return _0024zHb._0024azd(p1, out p2);
	}

	public bool _0024Azd(int p1, int p2)
	{
		return _0024zHb._0024Azd(p1, p2);
	}

	public bool _0024bzd(int p1)
	{
		return _0024zHb._0024bzd(p1);
	}

	public bool _0024Bzd(int p1, int p2, List<BagItem> p3)
	{
		return _0024zHb._0024Bzd(p1, p2, p3);
	}

	public bool _0024czd(int p1, int p2, List<BagItem> p3)
	{
		return _0024zHb._0024czd(p1, p2, p3);
	}
}
