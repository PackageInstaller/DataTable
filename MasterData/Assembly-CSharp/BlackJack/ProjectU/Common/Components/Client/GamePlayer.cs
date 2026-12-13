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

public class GamePlayer : GamePlayerBase, IGamePlayer, IGamePlayerFund, IGamePlayerFundBase, IGamePlayerBossChallengeEx, IGamePlayerBossChallengeExBase, IGamePlayerTianDiZhanJi, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiJourney, IGamePlayerTianDiJourneyBase, IGamePlayerTearlessGate, IGamePlayerTearlessGateBase, IGamePlayerDunHuangMural, IGamePlayerDunHuangMuralBase, IGamePlayerFish, IGamePlayerFishBase, IGamePlayerYunShan, IGamePlayerYunShanBase, IGamePlayerBackFlow, IGamePlayerBackFlowBase, IGamePlayerProgressReward, IGamePlayerProgressRewardBase, IGamePlayerCustomizedCharacter, IGamePlayerCustomizedCharacterBase, IGamePlayerSelfBuildSect, IGamePlayerSelfBuildSectBase, IGamePlayerPreviewLevel, IGamePlayerPreviewLevelBase, IGamePlayerSouShen, IGamePlayerSouShenBase, IGamePlayerAppoint, IGamePlayerAppointBase, IGamePlayerXiyou, IGamePlayerXiyouBase, IGamePlayerEquipSeparator, IGamePlayerEquipSeparatorBase, IGamePlayerStarShift, IGamePlayerStarShiftBase, IGamePlayerRiftReview, IGamePlayerRiftReviewBase, IGamePlayerJiuruCompanion, IGamePlayerJiuruCompanionBase, IGamePlayerULRBox, IGamePlayerULRBoxBase, IGamePlayerFaBaoChallenge, IGamePlayerFaBaoChallengeBase, IGamePlayerEightDiagram, IGamePlayerEightDiagramBase, IGamePlayerAbyssReappear, IGamePlayerAbyssReappearBase, IGamePlayerCloudGallery, IGamePlayerCloudGalleryBase, IGamePlayerFengShen, IGamePlayerFengShenBase, IGamePlayerCrossword, IGamePlayerCrosswordBase, IGamePlayerHotSpring, IGamePlayerHotSpringBase, IGamePlayerSelectWishJewelry, IGamePlayerSelectWishJewelryBase, IGamePlayerGDTribulation, IGamePlayerGDTribulationBase, IGamePlayerRelicBattle, IGamePlayerRelicBattleBase, IGamePlayerCTriditionalStyle, IGamePlayerCTriditionalStyleBase, IGamePlayerBotGame, IGamePlayerBotGameBase, IGamePlayerVote, IGamePlayerVoteBase, IGamePlayerJiuRuPro, IGamePlayerJiuRuProBase, IGamePlayerCelebrityStory, IGamePlayerCelebrityStoryBase, IGamePlayerStorySummary, IGamePlayerStorySummaryBase, IGamePlayerOldWorldClassic, IGamePlayerOldWorldClassicBase, IGamePlayerSimulationGame, IGamePlayerSimulationGameBase, IGamePlayerBase, IGamePlayerBasicCtxBase, IGamePlayerEventDispatcherBase, IGamePlayerWorldMapBase, IGamePlayerCharacterBase, IGamePlayerRiftBase, IGamePlayerBattleBase, IGamePlayerSelectCardBase, IGamePlayerBagBase, IGamePlayerMailBase, IGamePlayerChatBase, IGamePlayerFriendBase, IGamePlayerDelegateMissionBase, IGamePlayerPrestigeBase, IGamePlayerEveryDaySignBase, IGamePlayerArenaBase, IGamePlayerPushBase, IGamePlayerMissionBase, IGamePlayerDataStatisticsBase, IGamePlayerGMCmdBase, IGamePlayerFixedStoreBase, IGamePlayerRandomStoreBase, IGamePlayerFuncOpenBase, IGamePlayerSecretsDailyCopyBase, IGamePlayerSummaryBase, IGamePlayerComposeBase, IGamePlayerTeamBase, IGamePlayerCampsiteBase, IGamePlayerConditionBase, IGamePlayerSurveyBase, IGamePlayerDanmakuBase, IGamePlayerGuildBase, IGamePlayerRankingListBase, IGamePlayerCommentBase, IGamePlayerMountainBase, IGamePlayerCliqueManualBase, IGamePlayerShrineBase, IGamePlayerHalloweenBase, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerShareBookBase, IGamePlayerClientFuncEntryBase, IGamePlayerCharSimpleInfoBase, IGamePlayerUseItemBase, IGamePlayerResourceBase, IGamePlayerGiftStoreBase, IGamePlayerRechargeStoreBase, IGamePlayerUnrealSeaBase, IGamePlayerFuncLockBase, IGamePlayerMotseTheoryBase, IGamePlayerExchangeStoreBase, IGamePlayerChasmBase, IGamePlayerOldRegionBase, IGamePlayerBuddhaBase, IGamePlayerSoulPlanBase, IGamePlayerActivityCampBase, IGamePlayerShilipoGameBase, IGamePlayerBossChallengeBase, IGamePlayerBattlePassBase, IGamePlayerDiceBase, IGamePlayerClimbTowerBase, IGamePlayerJiuruTowerBase, IGamePlayerPeakArenaBase, IGamePlayerGuildBattleBase, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerBaoQingTianBase, IGamePlayerCliqueChallengeBase, IGamePlayerAbysslChallengeBase, IGamePlayerRaffleBase, IGamePlayerSwordCompetitionBase, IGamePlayerJewelryPlanBase, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerBasicCtx, IGamePlayerEventDispatcher, IGamePlayerWorldMap, IGamePlayerCharacter, IGamePlayerBag, IGamePlayerUseItem, IGamePlayerGMCmd, IGamePlayerBattle, IGamePlayerRift, IGamePlayerSelectedCard, IGamePlayerMail, IGamePlayerChat, IGamePlayerFriend, IGamePlayerDelegateMission, IGamePlayerPrestige, IGamePlayerEveryDaySign, IGamePlayerArena, IGamePlayerPeakArena, IGamePlayerPush, IGamePlayerMission, IGamePlayerDataStatistics, IGamePlayerFixedStore, IGamePlayerRandomStore, IGamePlayerSecretsDailyCopy, IGamePlayerFuncOpen, IGamePlayerSummary, IGamePlayerCompose, IGamePlayerTeam, IGamePlayerSurvey, IGamePlayerCampsite, IGamePlayerRedPoint, IGamePlayerRedPointBase, IGamePlayerDanmaku, IGamePlayerGuild, IGamePlayerRankingList, IGamePlayerComment, IGamePlayerCliqueManual, IGamePlayerMountain, IGamePlayerShrine, IGamePlayerHalloween, IGamePlayerOperationalActivity, IGamePlayerShareBook, IGamePlayerClientFuncEntry, IGamePlayerCharSimpleInfo, IGamePlayerResource, IGamePlayerGiftStore, IGamePlayerRechargeStore, IGamePlayerUnrealSea, IGamePlayerFuncLock, IGamePlayerMotseTheory, IGamePlayerExchangeStore, IGamePlayerChasm, IGamePlayerOldRegion, IGamePlayerBuddha, IGamePlayerSoulPlan, IGamePlayerActivityCamp, IGamePlayerShilipoGame, IGamePlayerBossChallenge, IGamePlayerBattlePass, IGamePlayerDice, IGamePlayerClimbTower, IGamePlayerJiuruTower, IGamePlayerGuildBattle, IGamePlayerHome, IGamePlayerCliqueChallenge, IGamePlayerAbysslChallenge, IGamePlayerRaffle, IGamePlayerSwordCompetition, IGamePlayerJewelryPlan, IGamePlayerFaBao, IGamePlayerSixXuanXu, IGamePlayerSixXuanXuBase, IGamePlayerTaiWuXiShuai, IGamePlayerTaiWuXiShuaiBase, IGamePlayerEnv, IGamePlayerEnvBase
{
	private GamePlayerCompBasicCtx _0024Web;

	private GamePlayerCompEventDispatcher _0024xeb;

	private GamePlayerCompWorldMap _0024Xeb;

	private GamePlayerCompEventPipe _0024yeb;

	private GamePlayerCompCharacter _0024Yeb;

	private GamePlayerCompBag _0024zeb;

	private GamePlayerCompUseItem _0024Zeb;

	private GamePlayerCompGMCmd _0024aEb;

	private GamePlayerCompBattle _0024AEb;

	private GamePlayerCompRift _0024bEb;

	private GamePlayerCompSelectCard _0024BEb;

	private GamePlayerCompMail _0024cEb;

	private GamePlayerCompChat _0024CEb;

	private GamePlayerCompFriend _0024dEb;

	private GamePlayerCompDelegateMission _0024DEb;

	private GamePlayerCompPrestige _0024eEb;

	private GamePlayerCompEveryDaySign _0024EEb;

	private GamePlayerCompArena _0024fEb;

	private GamePlayerCompPeakArena _0024FEb;

	private GamePlayerCompPush _0024gEb;

	private GamePlayerCompMission _0024GEb;

	private GamePlayerCompDataStatistics _0024hEb;

	private IGamePlayerCompFixedStore _0024HEb;

	private IGamePlayerCompRandomStore _0024iEb;

	private IGamePlayerCompSecretsDailyCopy _0024IEb;

	private IGamePlayerCompCompose _0024jEb;

	private IGamePlayerCompFuncOpen _0024JEb;

	private IGamePlayerCompSummary _0024kEb;

	private IGamePlayerCompTeam _0024KEb;

	private IGamePlayerCompSurvey _0024lEb;

	private IGamePlayerCompCampsite _0024LEb;

	private IGamePlayerCompCondition _0024mEb;

	private IGamePlayerRedPoint _0024MEb;

	private IGamePlayerCompDanmaku _0024nEb;

	private IGamePlayerCompGuild _0024NEb;

	private IGamePlayerCompRankingList _0024oEb;

	private IGamePlayerCompComment _0024OEb;

	private IGamePlayerCliqueManual _0024pEb;

	private IGamePlayerCompMountain _0024PEb;

	private IGamePlayerCompShrine _0024qEb;

	private IGamePlayerCompHalloween _0024QEb;

	private IGamePlayerCompOperationalActivity _0024rEb;

	private IGamePlayerCompShareBook _0024REb;

	private IGamePlayerCompMessageNotification _0024sEb;

	private IGamePlayerCompClientFuncEntry _0024SEb;

	private IGamePlayerCompCharSimpleInfo _0024tEb;

	private IGamePlayerCompResource _0024TEb;

	private IGamePlayerCompGiftStore _0024uEb;

	private IGamePlayerCompRechargeStore _0024UEb;

	private IGamePlayerCompUnrealSea _0024vEb;

	private IGamePlayerCompFuncLock _0024VEb;

	private IGamePlayerCompMotseTheory _0024wEb;

	private IGamePlayerCompExchangeStore _0024WEb;

	private IGamePlayerCompChasm _0024xEb;

	private IGamePlayerCompOldRegion _0024XEb;

	private IGamePlayerCompBuddha _0024yEb;

	private IGamePlayerCompSoulPlan _0024YEb;

	private IGamePlayerCompActivityCamp _0024zEb;

	private IGamePlayerCompShilipoGame _0024ZEb;

	private IGamePlayerCompBossChallenge _0024afb;

	private IGamePlayerCompBattlePass _0024Afb;

	private IGamePlayerCompDice _0024bfb;

	private IGamePlayerClimbTower _0024Bfb;

	private IGamePlayerJiuruTower _0024cfb;

	private IGamePlayerCompFund _0024Cfb;

	private IGamePlayerGuildBattle _0024dfb;

	private IGamePlayerCompHome _0024Dfb;

	private IGamePlayerCompBaoQingTian _0024efb;

	private IGamePlayerCompBossChallengeEx _0024Efb;

	private IGamePlayerCompCliqueChallenge _0024ffb;

	private IGamePlayerCompAbysslChallenge _0024Ffb;

	private IGamePlayerCompRaffle _0024gfb;

	private IGamePlayerCompSwordCompetition _0024Gfb;

	private IGamePlayerCompJewelryPlan _0024hfb;

	private IGamePlayerCompTianDiZhanJi _0024Hfb;

	private IGamePlayerCompTianDiJourney _0024ifb;

	private IGamePlayerCompTearlessGate _0024Ifb;

	private IGamePlayerCompDunHuangMural _0024jfb;

	private IGamePlayerCompFish _0024Jfb;

	private IGamePlayerCompFaBao _0024kfb;

	private IGamePlayerCompYunShan _0024Kfb;

	private IGamePlayerCompBackFlow _0024lfb;

	private IGamePlayerCompProgressReward _0024Lfb;

	private IGamePlayerCompCustomizedCharacter _0024mfb;

	private IGamePlayerCompSelfBuildSect _0024Mfb;

	private IGamePlayerCompPreviewLevel _0024nfb;

	private IGamePlayerCompSouShen _0024Nfb;

	private IGamePlayerCompAppoint _0024ofb;

	private IGamePlayerCompXiyou _0024Ofb;

	private IGamePlayerCompEquipSeparator _0024pfb;

	private IGamePlayerCompStarShift _0024Pfb;

	private IGamePlayerCompRiftReview _0024qfb;

	private IGamePlayerCompJiuruCompanion _0024Qfb;

	private IGamePlayerCompWuDaoCup _0024rfb;

	private IGamePlayerCompULRBox _0024Rfb;

	private IGamePlayerCompFaBaoChallenge _0024sfb;

	private IGamePlayerCompEightDiagram _0024Sfb;

	private IGamePlayerCompAbyssReappear _0024tfb;

	private IGamePlayerCompCloudGallery _0024Tfb;

	private IGamePlayerCompFengShen _0024ufb;

	private IGamePlayerCompCrossword _0024Ufb;

	private IGamePlayerCompHotSpring _0024vfb;

	private IGamePlayerCompSelectWishJewelry _0024Vfb;

	private IGamePlayerCompGDTribulation _0024wfb;

	private IGamePlayerCompRelicBattle _0024Wfb;

	private IGamePlayerCompCTriditionalStyle _0024xfb;

	private IGamePlayerCompBotGame _0024Xfb;

	private IGamePlayerCompVote _0024yfb;

	private IGamePlayerCompJiuRuPro _0024Yfb;

	private IGamePlayerCompCelebrityStory _0024zfb;

	private IGamePlayerCompStorySummary _0024Zfb;

	private IGamePlayerCompOldWorldClassic _0024aFb;

	private IGamePlayerCompSimulationGame _0024AFb;

	private IGamePlayerCompSixXuanXu _0024bFb;

	private IGamePlayerCompTaiWuXiShuai _0024BFb;

	private DateTime _0024cFb;

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024fEb.ArenaTopRankPlayers;

	public GamePlayer(IDataContainerProvider _1, IGamePlayerContextEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024AAD()
	{
		_0024zeb = _0024bWB<GamePlayerCompBag>();
		_0024yeb = _0024bWB<GamePlayerCompEventPipe>();
		_0024Web = _0024bWB<GamePlayerCompBasicCtx>();
		_0024xeb = _0024bWB<GamePlayerCompEventDispatcher>();
		_0024Xeb = _0024bWB<GamePlayerCompWorldMap>();
		_0024Yeb = _0024bWB<GamePlayerCompCharacter>();
		_0024Zeb = _0024bWB<GamePlayerCompUseItem>();
		_0024aEb = _0024bWB<GamePlayerCompGMCmd>();
		_0024AEb = _0024bWB<GamePlayerCompBattle>();
		_0024bEb = _0024bWB<GamePlayerCompRift>();
		_0024BEb = _0024bWB<GamePlayerCompSelectCard>();
		_0024cEb = _0024bWB<GamePlayerCompMail>();
		_0024CEb = _0024bWB<GamePlayerCompChat>();
		_0024dEb = _0024bWB<GamePlayerCompFriend>();
		_0024DEb = _0024bWB<GamePlayerCompDelegateMission>();
		_0024eEb = _0024bWB<GamePlayerCompPrestige>();
		_0024EEb = _0024bWB<GamePlayerCompEveryDaySign>();
		_0024gEb = _0024bWB<GamePlayerCompPush>();
		_0024fEb = _0024bWB<GamePlayerCompArena>();
		_0024FEb = _0024bWB<GamePlayerCompPeakArena>();
		_0024GEb = _0024bWB<GamePlayerCompMission>();
		_0024hEb = _0024bWB<GamePlayerCompDataStatistics>();
		_0024HEb = _0024bWB<GamePlayerCompFixedStore>();
		_0024iEb = _0024bWB<GamePlayerCompRandomStore>();
		_0024IEb = _0024bWB<GamePlayerCompSecretsDailyCopy>();
		_0024jEb = _0024bWB<GamePlayerCompCompose>();
		_0024JEb = _0024bWB<GamePlayerCompFuncOpen>();
		_0024kEb = _0024bWB<GamePlayerCompSummary>();
		_0024KEb = _0024bWB<GamePlayerCompTeam>();
		_0024lEb = _0024bWB<GamePlayerCompSurvey>();
		_0024mEb = _0024bWB<GamePlayerCompCondition>();
		_0024LEb = _0024bWB<GamePlayerCompCampsite>();
		_0024MEb = _0024bWB<GamePlayerCompRedPoint>();
		_0024nEb = _0024bWB<GamePlayerCompDanmaku>();
		_0024NEb = _0024bWB<GamePlayerCompGuild>();
		_0024oEb = _0024bWB<GamePlayerCompRankingList>();
		_0024OEb = _0024bWB<GamePlayerCompComment>();
		_0024pEb = _0024bWB<GamePlayerCompCliqueManual>();
		_0024PEb = _0024bWB<GamePlayerCompMountain>();
		_0024qEb = _0024bWB<GamePlayerCompShrine>();
		_0024QEb = _0024bWB<GamePlayerCompHalloween>();
		_0024rEb = _0024bWB<GamePlayerCompOperationalActivity>();
		_0024REb = _0024bWB<GamePlayerCompShareBook>();
		_0024sEb = _0024bWB<GamePlayerCompMessageNotification>();
		_0024SEb = _0024bWB<GamePlayerCompClientFuncEntry>();
		_0024tEb = _0024bWB<GamePlayerCompCharSimpleInfo>();
		_0024TEb = _0024bWB<GamePlayerCompResource>();
		_0024uEb = _0024bWB<GamePlayerCompGiftStore>();
		_0024UEb = _0024bWB<GamePlayerCompRechargeStore>();
		_0024Lfb = _0024bWB<GamePlayerCompProgressReward>();
		_0024vEb = _0024bWB<GamePlayerCompUnrealSea>();
		_0024VEb = _0024bWB<GamePlayerCompFuncLock>();
		_0024wEb = _0024bWB<GamePlayerCompMotseTheory>();
		_0024WEb = _0024bWB<GamePlayerCompExchangeStore>();
		_0024xEb = _0024bWB<GamePlayerCompChasm>();
		_0024XEb = _0024bWB<GamePlayerCompOldRegion>();
		_0024yEb = _0024bWB<GamePlayerCompBuddha>();
		_0024YEb = _0024bWB<GamePlayerCompSoulPlan>();
		_0024zEb = _0024bWB<GamePlayerCompActivityCamp>();
		_0024ZEb = _0024bWB<GamePlayerCompShilipoGame>();
		_0024afb = _0024bWB<GamePlayerCompBossChallenge>();
		_0024Afb = _0024bWB<GamePlayerCompBattlePass>();
		_0024bfb = _0024bWB<GamePlayerCompDice>();
		_0024Bfb = _0024bWB<GamePlayerCompClimbTower>();
		_0024cfb = _0024bWB<GamePlayerCompJiuruTower>();
		_0024Cfb = _0024bWB<GamePlayerCompFund>();
		_0024dfb = _0024bWB<GamePlayerCompGuildBattle>();
		_0024Dfb = _0024bWB<GamePlayerCompHome>();
		_0024efb = _0024bWB<GamePlayerCompBaoQingTian>();
		_0024Efb = _0024bWB<GamePlayerCompBossChallengeEx>();
		_0024ffb = _0024bWB<GamePlayerCompCliqueChallenge>();
		_0024Ffb = _0024bWB<GamePlayerCompAbysslChallenge>();
		_0024gfb = _0024bWB<GamePlayerCompRaffle>();
		_0024Gfb = _0024bWB<GamePlayerCompSwordCompetition>();
		_0024hfb = _0024bWB<GamePlayerCompJewelryPlan>();
		_0024Hfb = _0024bWB<GamePlayerCompTianDiZhanJi>();
		_0024ifb = _0024bWB<GamePlayerCompTianDiJourney>();
		_0024Ifb = _0024bWB<GamePlayerCompTearlessGate>();
		_0024jfb = _0024bWB<GamePlayerCompDunHuangMural>();
		_0024Jfb = _0024bWB<GamePlayerCompFish>();
		_0024kfb = _0024bWB<GamePlayerCompFaBao>();
		_0024Kfb = _0024bWB<GamePlayerCompYunShan>();
		_0024lfb = _0024bWB<GamePlayerCompBackFlow>();
		_0024mfb = _0024bWB<GamePlayerCompCustomizedCharacter>();
		_0024Mfb = _0024bWB<GamePlayerCompSelfBuildSect>();
		_0024nfb = _0024bWB<GamePlayerCompPreviewLevel>();
		_0024Nfb = _0024bWB<GamePlayerCompSouShen>();
		_0024ofb = _0024bWB<GamePlayerCompAppoint>();
		_0024Ofb = _0024bWB<GamePlayerCompXiyou>();
		_0024pfb = _0024bWB<GamePlayerCompEquipSeparator>();
		_0024Pfb = _0024bWB<GamePlayerCompStarShift>();
		_0024qfb = _0024bWB<GamePlayerCompRiftReview>();
		_0024Qfb = _0024bWB<GamePlayerCompJiuruCompanion>();
		_0024rfb = _0024bWB<GamePlayerCompWuDaoCup>();
		_0024Rfb = _0024bWB<GamePlayerCompULRBox>();
		_0024sfb = _0024bWB<GamePlayerCompFaBaoChallenge>();
		_0024Sfb = _0024bWB<GamePlayerCompEightDiagram>();
		_0024tfb = _0024bWB<GamePlayerCompAbyssReappear>();
		_0024Tfb = _0024bWB<GamePlayerCompCloudGallery>();
		_0024ufb = _0024bWB<GamePlayerCompFengShen>();
		_0024Ufb = _0024bWB<GamePlayerCompCrossword>();
		_0024vfb = _0024bWB<GamePlayerCompHotSpring>();
		_0024Vfb = _0024bWB<GamePlayerCompSelectWishJewelry>();
		_0024wfb = _0024bWB<GamePlayerCompGDTribulation>();
		_0024Wfb = _0024bWB<GamePlayerCompRelicBattle>();
		_0024xfb = _0024bWB<GamePlayerCompCTriditionalStyle>();
		_0024Xfb = _0024bWB<GamePlayerCompBotGame>();
		_0024yfb = _0024bWB<GamePlayerCompVote>();
		_0024Yfb = _0024bWB<GamePlayerCompJiuRuPro>();
		_0024zfb = _0024bWB<GamePlayerCompCelebrityStory>();
		_0024Zfb = _0024bWB<GamePlayerCompStorySummary>();
		_0024aFb = _0024bWB<GamePlayerCompOldWorldClassic>();
		_0024AFb = _0024bWB<GamePlayerCompSimulationGame>();
		_0024bFb = _0024bWB<GamePlayerCompSixXuanXu>();
		_0024BFb = _0024bWB<GamePlayerCompTaiWuXiShuai>();
	}

	protected override void _0024bAD()
	{
		base._0024bAD();
		_0024cFb = _0024Jpd();
	}

	public void _0024WjB(uint _1)
	{
		if (!(_0024Jpd() >= _0024cFb))
		{
			return;
		}
		int num = 5000;
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024ZPd((uint)num);
		}
		_0024cFb = _0024cFb.AddMilliseconds(num);
	}

	public int _0024xjB()
	{
		return _0024Web._0024VdD();
	}

	public int _0024XjB()
	{
		return _0024Web._0024WdD();
	}

	public void _0024hpd(string _1, bool _1)
	{
		((IGamePlayerBasicCtx)_0024Web)._0024hpd(_1, _1);
	}

	public void _0024Hpd(int _1)
	{
		((IGamePlayerBasicCtx)_0024Web)._0024Hpd(_1);
	}

	public void _0024ipd(int _1, int _1, DateTime _1, bool _1)
	{
		_0024Web._0024ipd(_1, _1, _1, _1);
	}

	public void _0024Ipd(CurrencyType _1, long _1)
	{
		_0024Web._0024Ipd(_1, _1);
	}

	public WayPointInfo _0024LYd()
	{
		return _0024Xeb._0024LYd();
	}

	public WayPointInfo _0024mYd(int _1)
	{
		return _0024Xeb._0024mYd(_1);
	}

	public int _0024MYd()
	{
		return _0024Xeb._0024MYd();
	}

	public int _0024nYd()
	{
		return _0024Xeb._0024nYd();
	}

	public int _0024NYd(int _1)
	{
		return _0024Xeb._0024NYd(_1);
	}

	public int _0024oYd()
	{
		return _0024Xeb._0024oYd();
	}

	public int _0024OYd(int _1)
	{
		return _0024Xeb._0024OYd(_1);
	}

	public void _0024pYd(ref int _1)
	{
		_0024Xeb._0024pYd(ref _1);
	}

	public void _0024PYd(int _1, int _1, int _1)
	{
		_0024Xeb._0024PYd(_1, _1, _1);
	}

	public void _0024qYd(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		_0024Xeb._0024qYd(_1, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024QYd(IDictionary<int, int> _1)
	{
		_0024Xeb._0024QYd(_1);
	}

	public List<RandomEvent> _0024rYd()
	{
		return _0024Xeb._0024rYd();
	}

	public RandomEvent _0024RYd(int _1, int _1)
	{
		return _0024Xeb._0024RYd(_1, _1);
	}

	public List<KeyValuePair<int, int>> _0024sYd(int _1)
	{
		return _0024Xeb._0024sYd(_1);
	}

	public bool _0024SYd(int _1)
	{
		return _0024Xeb._0024SYd(_1);
	}

	public bool _0024tYd(int _1)
	{
		return _0024Xeb._0024tYd(_1);
	}

	public int _0024TYd(int _1)
	{
		return _0024Xeb._0024TYd(_1);
	}

	public void _0024uYd(int _1, int _1, int _1)
	{
		_0024Xeb._0024uYd(_1, _1, _1);
	}

	public bool _0024UYd()
	{
		return _0024Xeb._0024UYd();
	}

	public override int _0024BAD()
	{
		return _0024vRd().Count;
	}

	public override void _0024Kfd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		base._0024Kfd(_1, _1, _1, _1, _1);
		_0024hsd(_1, _1);
	}

	public void _0024yjB(CharacterInfo _1)
	{
		_0024Yeb._0024IhD(_1, GameFunctionType.GameFunctionType_None);
	}

	public int _0024gPd(int _1)
	{
		return _0024Yeb._0024gPd(_1);
	}

	public bool _0024GPd(int _1)
	{
		return _0024Yeb._0024GPd(_1);
	}

	public int _0024hPd(int _1)
	{
		return _0024Yeb._0024hPd(_1);
	}

	public void _0024HPd(int _1, List<BagItem> _1)
	{
		_0024Yeb._0024HPd(_1, _1);
	}

	public bool _0024mPd(int _1, int _1, List<BagItem> _1, out int _1)
	{
		return _0024Yeb._0024mPd(_1, _1, _1, out _1);
	}

	public bool _0024MPd(int _1, List<int> _1, List<BagItem> _1, out int _1)
	{
		return _0024Yeb._0024MPd(_1, _1, _1, out _1);
	}

	public void _0024nPd(int _1, int _1, List<BagItem> _1)
	{
		_0024Yeb._0024nPd(_1, _1, _1);
	}

	public void _0024RPd(int _1, List<BagItem> _1)
	{
		_0024Yeb._0024RPd(_1, _1);
	}

	public bool _0024IPd(int _1, int _1, int _1, IEnumerable<BagItem> _1, int _1, int _1)
	{
		return _0024Yeb._0024IPd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024jPd(int _1, int _1, int _1)
	{
		_0024Yeb._0024jPd(_1, _1, _1);
	}

	public void _0024JPd(int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		_0024Yeb._0024JPd(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024kPd(int _1, int _1)
	{
		_0024Yeb._0024kPd(_1, _1);
	}

	public void _0024KPd(int _1, int _1, int _1)
	{
		_0024Yeb._0024KPd(_1, _1, _1);
	}

	public void _0024lPd(int _1, int _1)
	{
		_0024Yeb._0024lPd(_1, _1);
	}

	public IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024LPd(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024Yeb._0024LPd(_1, _1, _1, _1);
	}

	public bool _0024PPd(int _1, int _1)
	{
		return _0024Yeb._0024PPd(_1, _1);
	}

	public bool _0024qPd(int _1)
	{
		return _0024Yeb._0024qPd(_1);
	}

	public int _0024QPd(int _1)
	{
		return _0024Yeb._0024QPd(_1);
	}

	public HashSet<int> _0024rPd(int _1)
	{
		return _0024Yeb._0024rPd(_1);
	}

	public void _0024pPd(int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024Yeb._0024pPd(_1, _1, _1, _1, out _1);
	}

	public void _0024mOd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "")
	{
		_0024zeb._0024mOd(_1, _1, _1, _1);
	}

	public int _0024MOd(int _1, ItemType _1)
	{
		return _0024zeb._0024MOd(_1, _1);
	}

	public int _0024nOd(ItemType _1, int _1)
	{
		return _0024zeb._0024nOd(_1, _1);
	}

	public IEnumerable<T> _0024NOd<T>(ItemType _1) where T : BagItem
	{
		return _0024zeb._0024NOd<T>(_1);
	}

	public IEnumerable<T> _0024oOd<T>(ItemType _1) where T : BagItem
	{
		return _0024zeb._0024oOd<T>(_1);
	}

	public IEnumerable<T> _0024OOd<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024zeb._0024OOd<T>(_1, _1);
	}

	public IEnumerable<T> _0024kOd<T>(BagType _1) where T : BagItem
	{
		return _0024zeb._0024kOd<T>(_1);
	}

	public IEnumerable<T> _0024KOd<T>(BagType _1) where T : BagItem
	{
		return _0024zeb._0024KOd<T>(_1);
	}

	public IEnumerable<T> _0024lOd<T>(ItemFunType _1) where T : BagItem
	{
		return _0024zeb._0024lOd<T>(_1);
	}

	public void _0024LOd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false)
	{
		_0024zeb._0024LOd(_1, _1, _1, _1);
	}

	public IEnumerable<int> _0024pOd()
	{
		return _0024zeb._0024pOd();
	}

	public long _0024POd(List<int> _1)
	{
		return _0024zeb._0024POd(_1);
	}

	public void _0024qOd(SoulItemInfo _1, List<long> _1, List<BagItem> _1)
	{
		_0024zeb._0024qOd(_1, _1, _1);
	}

	public Fix64 _0024QOd(long _1)
	{
		return _0024zeb._0024QOd(_1);
	}

	public void _0024rOd(List<long> _1, BagItem _1)
	{
		_0024zeb._0024rOd(_1, _1);
	}

	public void _0024ROd(long _1)
	{
		_0024zeb._0024ROd(_1);
	}

	public void _0024sOd(long _1, bool _1)
	{
		_0024zeb._0024sOd(_1, _1);
	}

	public int _0024SOd(SoulItemInfo _1, int _1)
	{
		return _0024zeb._0024SOd(_1, _1);
	}

	public void _0024tOd(int _1, IEnumerable<long> _1)
	{
		_0024zeb._0024tOd(_1, _1);
	}

	public IEnumerable<int> _0024TOd()
	{
		return _0024zeb._0024TOd();
	}

	public int _0024uOd(BagType _1)
	{
		return _0024zeb._0024uOd(_1);
	}

	public int _0024gpd()
	{
		return _0024zeb._0024gpd();
	}

	public int _0024Gpd(int _1)
	{
		return _0024zeb._0024Gpd(_1);
	}

	public void _0024vOd(List<BagItem> _1, List<BagItem> _1)
	{
		_0024zeb._0024vOd(_1, _1);
	}

	public void _0024VOd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1)
	{
		_0024zeb._0024VOd(_1, _1, _1, _1);
	}

	public void _0024UOd(int _1, bool _1)
	{
		_0024zeb._0024UOd(_1, _1);
	}

	public IEnumerable<int> _0024wOd()
	{
		return _0024zeb._0024wOd();
	}

	public void _0024WOd(int _1, int _1, long _1)
	{
		_0024zeb._0024WOd(_1, _1, _1);
	}

	public void _0024fvd(int _1)
	{
		_0024bEb._0024fvd(_1);
	}

	public void _0024Fvd(int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		_0024bEb._0024Fvd(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024gvd(int _1, int _1)
	{
		_0024bEb._0024gvd(_1, _1);
	}

	public void _0024Gvd(int _1, int _1)
	{
		_0024bEb._0024Gvd(_1, _1);
	}

	public IEnumerable<RiftChapterInfo> _0024hvd(int _1)
	{
		return _0024bEb._0024hvd(_1);
	}

	public RiftChapterBehavieInfo _0024Hvd(int _1)
	{
		return _0024bEb._0024Hvd(_1);
	}

	public bool _0024ivd()
	{
		return _0024bEb._0024ivd();
	}

	public void _0024Lpd(BattleResultStatInfo _1)
	{
		_0024AEb._0024Lpd(_1);
	}

	public BattleResultStatInfo _0024Kpd()
	{
		return _0024AEb._0024Kpd();
	}

	public Dictionary<int, Grid2D> _0024kpd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		return _0024AEb._0024kpd(_1, _1, _1, _1, out _1);
	}

	public void _0024Nvd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		_0024BEb._0024Nvd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024ovd(int _1, IReadOnlyList<int> _1)
	{
		_0024BEb._0024ovd(_1, _1);
	}

	public void _0024Ovd(int _1)
	{
		_0024BEb._0024Ovd(_1);
	}

	public void _0024pvd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1)
	{
		_0024BEb._0024pvd(_1, _1, _1);
	}

	public int _0024Pvd(int _1, bool _1)
	{
		return _0024BEb._0024Pvd(_1, _1);
	}

	public List<SelectedCardUnit> _0024qvd()
	{
		return _0024BEb._0024qvd();
	}

	public Dictionary<int, SelectedPoolStatistics> _0024Qvd()
	{
		return _0024BEb._0024Qvd();
	}

	public CardGuaranteeTimesInfo _0024rvd(int _1)
	{
		return _0024BEb._0024rvd(_1);
	}

	public int _0024Rvd(int _1)
	{
		return _0024BEb._0024Rvd(_1);
	}

	public int _0024svd(int _1)
	{
		return _0024BEb._0024svd(_1);
	}

	public void _0024Svd(int _1)
	{
		_0024BEb._0024Svd(_1);
	}

	public void _0024Otd(List<Mail> _1)
	{
		_0024cEb._0024Otd(_1);
	}

	public void _0024ptd()
	{
		_0024cEb._0024ptd();
	}

	public bool _0024Ptd(out int _1)
	{
		return _0024cEb._0024Ptd(out _1);
	}

	public void _0024qtd(List<ulong> _1)
	{
		_0024cEb._0024qtd(_1);
	}

	public void _0024aqd(ChatChannelType _1, List<ChatInfo> _1)
	{
		_0024CEb._0024aqd(_1, _1);
	}

	public void _0024Aqd(ChatChannelType _1, ChatInfo _1)
	{
		_0024CEb._0024Aqd(_1, _1);
	}

	public void _0024bqd(ChatInfo _1, string _1)
	{
		_0024CEb._0024bqd(_1, _1);
	}

	public void _0024Bqd(ChatChannelType _1)
	{
		_0024CEb._0024Bqd(_1);
	}

	public void _0024cqd()
	{
		_0024CEb._0024cqd();
	}

	public IEnumerable<ChatInfo> _0024Cqd(ChatChannelType _1, string _1 = null)
	{
		return _0024CEb._0024Cqd(_1, _1);
	}

	public IEnumerable<UserSummary> _0024dqd()
	{
		return _0024CEb._0024dqd();
	}

	public void _0024Dqd(UserSummary _1)
	{
		_0024CEb._0024Dqd(_1);
	}

	public UserSummary _0024eqd()
	{
		return _0024CEb._0024eqd();
	}

	public void _0024Eqd(string _1)
	{
		_0024CEb._0024Eqd(_1);
	}

	public int _0024fqd(ChatChannelType _1, string _1 = null)
	{
		return _0024CEb._0024fqd(_1, _1);
	}

	public void _0024Fqd(ChatChannelType _1, string _1 = null)
	{
		_0024CEb._0024Fqd(_1, _1);
	}

	public void _0024gqd()
	{
		_0024CEb._0024gqd();
	}

	public void _0024Gqd()
	{
		_0024CEb._0024Gqd();
	}

	public ChatSaveData _0024hqd()
	{
		return _0024CEb._0024hqd();
	}

	public void _0024Hqd(ChatSaveData _1)
	{
		_0024CEb._0024Hqd(_1);
	}

	public bool _0024iqd(out int _1)
	{
		return _0024CEb._0024iqd(out _1);
	}

	public void _0024XRd(UserSocialRelationInfo _1)
	{
		_0024dEb._0024XRd(_1);
	}

	public void _0024yRd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1)
	{
		_0024dEb._0024yRd(_1, _1, _1);
	}

	public List<UserSummary> _0024YRd()
	{
		return _0024dEb._0024YRd();
	}

	public List<UserSummary> _0024zRd()
	{
		return _0024dEb._0024zRd();
	}

	public void _0024ZRd(List<UserSummary> _1)
	{
		_0024dEb._0024ZRd(_1);
	}

	public void _0024asd(List<UserSummary> _1)
	{
		_0024dEb._0024asd(_1);
	}

	public new bool _0024Asd(string _1)
	{
		return _0024dEb._0024Asd(_1);
	}

	public bool _0024bsd(string _1)
	{
		return _0024dEb._0024bsd(_1);
	}

	public List<UserSummary> _0024vRd()
	{
		return _0024dEb._0024vRd();
	}

	public List<UserSummary> _0024VRd()
	{
		return _0024dEb._0024VRd();
	}

	public List<UserSummary> _0024wRd()
	{
		return _0024dEb._0024wRd();
	}

	public List<UserSummary> _0024WRd()
	{
		return _0024dEb._0024WRd();
	}

	public List<UserSummary> _0024xRd()
	{
		return _0024dEb._0024xRd();
	}

	public void _0024Bsd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		_0024dEb._0024Bsd(_1);
	}

	public void _0024csd(List<string> _1)
	{
		_0024dEb._0024csd(_1);
	}

	public bool _0024jsd(out int _1)
	{
		return _0024dEb._0024jsd(out _1);
	}

	public void _0024Csd(CoupletsScrollType _1, int _1, int _1)
	{
		_0024dEb._0024Csd(_1, _1, _1);
	}

	public void _0024dsd()
	{
		_0024dEb._0024dsd();
	}

	public void _0024Dsd(string _1, int _1, int _1)
	{
		_0024dEb._0024Dsd(_1, _1, _1);
	}

	public void _0024esd(List<int> _1)
	{
		_0024dEb._0024esd(_1);
	}

	public void _0024Esd(List<int> _1)
	{
		_0024dEb._0024Esd(_1);
	}

	public void _0024fsd()
	{
		_0024dEb._0024fsd();
	}

	public void _0024Fsd()
	{
		_0024dEb._0024Fsd();
	}

	public void _0024gsd(List<FriendAidCharSimpleInfo> _1)
	{
		_0024dEb._0024gsd(_1);
	}

	public List<FriendAidCharSimpleInfo> _0024Gsd()
	{
		return _0024dEb._0024Gsd();
	}

	public void _0024hsd(string _1, CharInstanceInfo _1)
	{
		_0024dEb._0024hsd(_1, _1);
	}

	public CharInstanceInfo _0024Hsd(string _1, int _1)
	{
		return _0024dEb._0024Hsd(_1, _1);
	}

	public IStaticActor _0024isd(string _1, int _1)
	{
		return _0024dEb._0024isd(_1, _1);
	}

	public long _0024Isd(long _1, bool _1)
	{
		return _0024dEb._0024Isd(_1, _1);
	}

	public IEnumerable<int> _0024rQd(DistrictType _1)
	{
		return _0024DEb._0024rQd(_1);
	}

	public void _0024RQd(PendingDelegateMissionInfo _1)
	{
		_0024DEb._0024RQd(_1);
	}

	public void _0024sQd(ProcessingDelegateMissionInfo _1)
	{
		_0024DEb._0024sQd(_1);
	}

	public void _0024SQd(WaitCooperateDelegateMissionInfo _1)
	{
		_0024DEb._0024SQd(_1);
	}

	public void _0024tQd(int _1)
	{
		_0024DEb._0024tQd(_1);
	}

	public void _0024TQd(int _1)
	{
		_0024DEb._0024TQd(_1);
	}

	public void _0024PQd(int _1, DateTime _1)
	{
		_0024DEb._0024PQd(_1, _1);
	}

	public void _0024qQd(ProcessingDelegateMissionInfo _1)
	{
		_0024DEb._0024qQd(_1);
	}

	public void _0024QQd(int _1, bool _1)
	{
		_0024DEb._0024QQd(_1, _1);
	}

	public void _0024trd(DateTime _1, int _1)
	{
		_0024EEb._0024trd(_1, _1);
	}

	public void _0024zod(ArenaBattleInfo _1, bool _1)
	{
		_0024fEb._0024zod(_1, _1);
	}

	public void _0024aOd(ulong _1, bool _1, ArenaBattleInfo _1)
	{
		_0024fEb._0024aOd(_1, _1, _1);
	}

	public void _0024bOd(int _1, bool _1, BattleRecord _1)
	{
		_0024fEb._0024bOd(_1, _1, _1);
	}

	public void _0024cOd(List<ArenaBattleReportInfo> _1, int _1)
	{
		_0024fEb._0024cOd(_1, _1);
	}

	public void _0024Zod(ArenaBattleInfo _1)
	{
		_0024fEb._0024Zod(_1);
	}

	public void _0024BOd(List<ArenaPlayerSimpleInfo> _1, long _1)
	{
		_0024fEb._0024BOd(_1, _1);
	}

	public int _0024AOd(ulong _1)
	{
		return _0024fEb._0024AOd(_1);
	}

	public ArenaBattleReportInfo _0024COd(ulong _1)
	{
		return _0024fEb._0024COd(_1);
	}

	public void _0024dOd(ArenaPlayerInfo _1)
	{
		_0024fEb._0024dOd(_1);
	}

	public void _0024DOd(bool _1)
	{
		_0024fEb._0024DOd(_1);
	}

	public int _0024fOd()
	{
		return _0024fEb._0024fOd();
	}

	public int _0024eOd()
	{
		return _0024fEb._0024eOd();
	}

	public int _0024EOd()
	{
		return _0024fEb._0024EOd();
	}

	public int _0024FOd()
	{
		return _0024fEb._0024FOd();
	}

	public int _0024gOd()
	{
		return _0024fEb._0024gOd();
	}

	public void _0024GOd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1)
	{
		_0024fEb._0024GOd(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024STd(int _1)
	{
		_0024FEb._0024STd(_1);
	}

	public void _0024tTd(int _1)
	{
		_0024FEb._0024tTd(_1);
	}

	public void _0024TTd(int _1)
	{
		_0024FEb._0024TTd(_1);
	}

	public new PeakArenaPlayerInfo _0024cAD()
	{
		return _0024FEb._0024cAD();
	}

	public new PeakArenaSeasonInfo _0024CAD()
	{
		return _0024FEb._0024CAD();
	}

	public new void _0024dAD(PeakArenaBattleReportInfo _1)
	{
		_0024FEb._0024dAD(_1);
	}

	public void _0024uTd(int _1)
	{
		_0024FEb._0024uTd(_1);
	}

	public void _0024UTd(int _1, int _1)
	{
		_0024FEb._0024UTd(_1, _1);
	}

	public void _0024vTd(List<PeakArenaBattleReportInfo> _1, int _1)
	{
		_0024FEb._0024vTd(_1, _1);
	}

	public new bool _0024DAD()
	{
		return _0024FEb._0024DAD();
	}

	public int _0024VTd()
	{
		return _0024FEb._0024VTd();
	}

	public void _0024wTd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1)
	{
		_0024FEb._0024wTd(_1);
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024WTd()
	{
		return _0024FEb._0024WTd();
	}

	public bool _0024xTd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		return _0024FEb._0024xTd(_1, _1, _1, _1);
	}

	public bool _0024XTd(string _1, List<int> _1, List<int> _1, List<int> _1)
	{
		return _0024FEb._0024XTd(_1, _1, _1, _1);
	}

	public long _0024yTd()
	{
		return _0024FEb._0024yTd();
	}

	public void _0024YTd(PeakArenaGlobalSeasonInfo _1, long _1)
	{
		_0024FEb._0024YTd(_1, _1);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024zTd(ArenaKnockoutsGroupType _1)
	{
		return _0024FEb._0024zTd(_1);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024ZTd(int _1)
	{
		return _0024FEb._0024ZTd(_1);
	}

	public ArenaKnockoutsMatchState _0024aud(int _1)
	{
		return _0024FEb._0024aud(_1);
	}

	public ArenaKnockoutsPlayerState _0024Aud(int _1, string _1)
	{
		return _0024FEb._0024Aud(_1, _1);
	}

	public void _0024bud(List<UserSummary> _1)
	{
		_0024FEb._0024bud(_1);
	}

	public UserSummary _0024Bud(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		return _0024FEb._0024Bud(_1, _1, _1);
	}

	public UserSummary _0024cud(string _1)
	{
		return _0024FEb._0024cud(_1);
	}

	public bool _0024Cud(ArenaKnockoutsGroupType _1, int _1)
	{
		return _0024FEb._0024Cud(_1, _1);
	}

	public int _0024dud(int _1, string _1)
	{
		return _0024FEb._0024dud(_1, _1);
	}

	public void _0024Dud(bool _1)
	{
		_0024FEb._0024Dud(_1);
	}

	public ArenaKnockoutsGroupType _0024eud()
	{
		return _0024FEb._0024eud();
	}

	public ArenaKnockoutsGroupType _0024Eud(string _1, bool _1)
	{
		return _0024FEb._0024Eud(_1, _1);
	}

	public bool _0024fud(string _1)
	{
		return _0024FEb._0024fud(_1);
	}

	public void _0024Fud(int _1)
	{
		_0024FEb._0024Fud(_1);
	}

	public long _0024gud(int _1, string _1)
	{
		return _0024FEb._0024gud(_1, _1);
	}

	public int _0024Gud()
	{
		return _0024FEb._0024Gud();
	}

	public int _0024hud()
	{
		return _0024FEb._0024hud();
	}

	public int _0024Hud()
	{
		return _0024FEb._0024Hud();
	}

	public void _0024iud(PeakArenaBattleDataInfo _1)
	{
		_0024FEb._0024iud(_1);
	}

	public void _0024Iud(int _1, int _1)
	{
		_0024FEb._0024Iud(_1, _1);
	}

	public void _0024jud(List<int> _1)
	{
		_0024FEb._0024jud(_1);
	}

	public IEnumerable<int> _0024Jud(string _1)
	{
		return _0024FEb._0024Jud(_1);
	}

	public void _0024Qud(int _1, List<int> _1, List<int> _1)
	{
		_0024FEb._0024Qud(_1, _1, _1);
	}

	public List<ChatInfo> _0024rud(int _1)
	{
		return _0024FEb._0024rud(_1);
	}

	public void _0024Rud(int _1, ChatInfo _1)
	{
		_0024FEb._0024Rud(_1, _1);
	}

	public DateTime _0024rtd()
	{
		return _0024GEb._0024rtd();
	}

	public void _0024Rtd(int _1)
	{
		_0024GEb._0024Rtd(_1);
	}

	public void _0024std(int _1, int _1, List<BagItem> _1)
	{
		_0024GEb._0024std(_1, _1, _1);
	}

	public bool _0024Std(int _1, int _1)
	{
		return _0024GEb._0024Std(_1, _1);
	}

	public void _0024ttd(int _1, int _1, List<BagItem> _1)
	{
		_0024GEb._0024ttd(_1, _1, _1);
	}

	public void _0024Ttd(MissionType _1, List<int> _1)
	{
		_0024GEb._0024Ttd(_1, _1);
	}

	public void _0024utd(int _1, bool _1, List<BagItem> _1)
	{
		_0024GEb._0024utd(_1, _1, _1);
	}

	public int _0024Utd()
	{
		return _0024GEb._0024Utd();
	}

	public void _0024vtd(bool _1, List<BagItem> _1)
	{
		_0024GEb._0024vtd(_1, _1);
	}

	public IEnumerable<int> _0024Vtd(bool _1)
	{
		return _0024GEb._0024Vtd(_1);
	}

	public int _0024wtd()
	{
		return _0024GEb._0024wtd();
	}

	public bool _0024Wtd(int _1)
	{
		return _0024GEb._0024Wtd(_1);
	}

	public void _0024xtd(List<int> _1, List<BagItem> _1)
	{
		_0024GEb._0024xtd(_1, _1);
	}

	public bool _0024uRd(FixedStore _1, FixedStoreItem _1, int _1, out int _1)
	{
		return _0024HEb._0024uRd(_1, _1, _1, out _1);
	}

	public bool _0024URd(int _1, int _1, int _1, DateTime _1, out int _1)
	{
		return _0024HEb._0024URd(_1, _1, _1, _1, out _1);
	}

	public void _0024Yud(RandomStore _1)
	{
		_0024iEb._0024Yud(_1);
	}

	public void _0024zud(RandomStore _1)
	{
		_0024iEb._0024zud(_1);
	}

	public void _0024Zud(int _1, int _1, int _1)
	{
		_0024iEb._0024Zud(_1, _1, _1);
	}

	public bool _0024EQd(List<BagItem> _1, List<BagItem> _1, out int _1)
	{
		return _0024jEb._0024EQd(_1, _1, out _1);
	}

	public void _0024fQd(int _1, bool _1)
	{
		_0024jEb._0024fQd(_1, _1);
	}

	public void _0024oXd(int _1)
	{
		_0024lEb._0024oXd(_1);
	}

	public void _0024OXd(Survey _1)
	{
		_0024lEb._0024OXd(_1);
	}

	public void _0024pXd(Survey _1)
	{
		_0024lEb._0024pXd(_1);
	}

	public void _0024PXd(int _1, bool _1)
	{
		_0024lEb._0024PXd(_1, _1);
	}

	public Survey _0024qXd()
	{
		return _0024lEb._0024qXd();
	}

	public void _0024cPd(int _1, int _1, int _1, sbyte _1)
	{
		_0024LEb._0024cPd(_1, _1, _1, _1);
	}

	public void _0024CPd(int _1, int _1, int _1, sbyte _1)
	{
		_0024LEb._0024CPd(_1, _1, _1, _1);
	}

	public void _0024dPd(int _1)
	{
		_0024LEb._0024dPd(_1);
	}

	public void _0024DPd(int _1)
	{
		_0024LEb._0024DPd(_1);
	}

	public void _0024Lvd(SecretsCopyType _1, int _1, int _1 = 0)
	{
		_0024IEb._0024Lvd(_1, _1, _1);
	}

	public void _0024mvd(SecretsCopyType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1, int _1)
	{
		_0024IEb._0024mvd(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, out _1, _1);
	}

	public void _0024Mvd(SecretsCopyType _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1)
	{
		_0024IEb._0024Mvd(_1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024nvd(int _1, int _1)
	{
		_0024IEb._0024nvd(_1, _1);
	}

	public ISectionTeam _0024zXd()
	{
		return _0024KEb._0024zXd();
	}

	public void _0024ZXd(SectionTeam _1)
	{
		_0024KEb._0024ZXd(_1);
	}

	public void _0024mpd(ulong _1)
	{
		((IGamePlayerBattle)_0024AEb)._0024mpd(_1);
	}

	public IClientGameSession _0024Mpd()
	{
		return ((IGamePlayerBattle)_0024AEb)._0024Mpd();
	}

	public bool _0024npd(GameSessionInitInfo _1)
	{
		return ((IGamePlayerBattle)_0024AEb)._0024npd(_1);
	}

	public void _0024Npd()
	{
		_0024AEb._0024Npd();
	}

	public void _0024opd(BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024AEb._0024opd(_1, _1);
	}

	public bool _0024Opd(int _1)
	{
		return _0024AEb._0024Opd(_1);
	}

	public bool _0024KUd(GameFunctionType _1, int _1 = 0)
	{
		return _0024MEb._0024KUd(_1, _1);
	}

	public bool _0024lUd(GameFunctionType _1, int _1 = 0, int _1 = 0)
	{
		return _0024MEb._0024lUd(_1, _1, _1);
	}

	public bool _0024LUd(GameFunctionType _1)
	{
		return _0024MEb._0024LUd(_1);
	}

	public void _0024mUd(GameFunctionType _1)
	{
		_0024MEb._0024mUd(_1);
	}

	public void _0024oUd(GameFunctionType _1)
	{
		_0024MEb._0024oUd(_1);
	}

	public void _0024OUd(GameFunctionType _1, int _1, int _1)
	{
		_0024MEb._0024OUd(_1, _1, _1);
	}

	public bool _0024pUd(GameFunctionType _1, int _1)
	{
		return _0024MEb._0024pUd(_1, _1);
	}

	public bool _0024PUd(GameFunctionType _1, int _1, out int _1)
	{
		return _0024MEb._0024PUd(_1, _1, out _1);
	}

	public void _0024qUd(GameFunctionType _1)
	{
		_0024MEb._0024qUd(_1);
	}

	public void _0024QUd(GameFunctionType _1, int _1, List<int> _1)
	{
		_0024MEb._0024QUd(_1, _1, _1);
	}

	public bool _0024rUd(GameFunctionType _1, int _1)
	{
		return _0024MEb._0024rUd(_1, _1);
	}

	public bool _0024RUd(GameFunctionType _1, int _1, out List<int> _1)
	{
		return _0024MEb._0024RUd(_1, _1, out _1);
	}

	public bool _0024sUd(GameFunctionType _1, int _1, int _1)
	{
		return _0024MEb._0024sUd(_1, _1, _1);
	}

	public bool _0024SUd(GameFunctionType _1, int _1, int _1)
	{
		return _0024MEb._0024SUd(_1, _1, _1);
	}

	public bool _0024NUd(GameFunctionType _1, int _1 = 0)
	{
		return _0024MEb._0024NUd(_1, _1);
	}

	public RedPointPersistenceData _0024MUd()
	{
		return _0024MEb._0024MUd();
	}

	public void _0024nUd(RedPointPersistenceData _1)
	{
		_0024MEb._0024nUd(_1);
	}

	public GamePlayerCompDataStatistics _0024YjB()
	{
		return _0024hEb;
	}

	public void _0024rrd(Action<int> _1)
	{
		_0024xeb._0024rrd(_1);
	}

	public void _0024Rrd(Action<int> _1)
	{
		_0024xeb._0024Rrd(_1);
	}

	public void _0024srd(Action<NotificationMessage> _1)
	{
		_0024xeb._0024srd(_1);
	}

	public LevelDanmaku _0024NQd()
	{
		return _0024nEb._0024NQd();
	}

	public void _0024oQd(LevelDanmaku _1)
	{
		_0024nEb._0024oQd(_1);
	}

	public void _0024OQd(PostDanmakuEntry _1)
	{
		_0024nEb._0024OQd(_1);
	}

	public void _0024pQd()
	{
		_0024nEb._0024pQd();
	}

	public IGuild _0024HSd()
	{
		return _0024NEb._0024HSd();
	}

	public void _0024iSd(IGuild _1)
	{
		_0024NEb._0024iSd(_1);
	}

	public void _0024Ztd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1)
	{
		_0024PEb._0024Ztd(_1, _1, _1, _1);
	}

	public new void _0024eAD(DateTime _1)
	{
		_0024PEb._0024eAD(_1);
	}

	public MountainCurrentNodeState _0024ATd()
	{
		return _0024PEb._0024ATd();
	}

	public Dictionary<int, int> _0024bTd()
	{
		return _0024PEb._0024bTd();
	}

	public MountainSeasonStatisticsInfo _0024BTd()
	{
		return _0024PEb._0024BTd();
	}

	public int _0024aTd()
	{
		return _0024PEb._0024aTd();
	}

	public List<MountainNodeInfo> _0024cTd()
	{
		return _0024PEb._0024cTd();
	}

	public MountainSeasonState _0024CTd()
	{
		return _0024PEb._0024CTd();
	}

	public int _0024Ytd()
	{
		return _0024PEb._0024Ytd();
	}

	public void _0024ztd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024PEb._0024ztd(_1, _1, _1, _1);
	}

	public int _0024dTd()
	{
		return _0024PEb._0024dTd();
	}

	public void _0024DTd(int _1, List<BagItem> _1)
	{
		_0024PEb._0024DTd(_1, _1);
	}

	public bool _0024AUd(string _1)
	{
		return _0024oEb._0024AUd(_1);
	}

	public void _0024bUd(RankingListInfo _1)
	{
		_0024oEb._0024bUd(_1);
	}

	public RankingListInfo _0024BUd(string _1)
	{
		return _0024oEb._0024BUd(_1);
	}

	public List<CharCommentEntry> _0024DQd(int _1, CommentType _1)
	{
		return _0024OEb._0024DQd(_1, _1);
	}

	public void _0024eQd(int _1, CommentType _1, List<CharCommentEntry> _1)
	{
		_0024OEb._0024eQd(_1, _1, _1);
	}

	public void _0024vqd(int _1)
	{
		_0024pEb._0024vqd(_1);
	}

	public IEnumerable<int> _0024Vqd()
	{
		return _0024pEb._0024Vqd();
	}

	public CliqueMissionInfo _0024wqd(int _1)
	{
		return _0024pEb._0024wqd(_1);
	}

	public IEnumerable<int> _0024Wqd()
	{
		return _0024pEb._0024Wqd();
	}

	public IEnumerable<CliqueMissionInfo> _0024xqd()
	{
		return _0024pEb._0024xqd();
	}

	public ShrineState _0024Hwd()
	{
		return _0024qEb._0024Hwd();
	}

	public void _0024iwd(int _1 = 0)
	{
		_0024qEb._0024iwd();
	}

	public void _0024Iwd(int _1 = 0)
	{
		_0024qEb._0024Iwd();
	}

	public void _0024jwd()
	{
		_0024qEb._0024jwd();
	}

	public int _0024Jwd()
	{
		return _0024qEb._0024Jwd();
	}

	public int _0024kwd()
	{
		return _0024qEb._0024kwd();
	}

	public int _0024Kwd()
	{
		return _0024qEb._0024Kwd();
	}

	public int _0024lwd()
	{
		return _0024qEb._0024lwd();
	}

	public void _0024Lwd(int _1)
	{
		_0024qEb._0024Lwd(_1);
	}

	public void _0024pSd(bool _1, int _1, BattleRecord _1)
	{
		_0024QEb._0024pSd(_1, _1, _1);
	}

	public HashSet<int> _0024qSd()
	{
		return _0024QEb._0024qSd();
	}

	public HashSet<int> _0024PSd()
	{
		return _0024QEb._0024PSd();
	}

	public void _0024gwd(int _1)
	{
		_0024REb._0024gwd(_1);
	}

	public PictureAlbumState _0024Gwd(int _1)
	{
		return _0024REb._0024Gwd(_1);
	}

	public bool _0024iTd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		return _0024rEb._0024iTd(_1, out _1);
	}

	public bool _0024ITd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1)
	{
		return _0024rEb._0024ITd(_1, out _1);
	}

	public void _0024jTd()
	{
		_0024rEb._0024jTd();
	}

	public void _0024JTd(int _1)
	{
		_0024rEb._0024JTd(_1);
	}

	public void _0024kTd(int _1, int _1)
	{
		_0024rEb._0024kTd(_1, _1);
	}

	public void _0024KTd(ulong _1, RechargeBenefitLinkInfo _1)
	{
		_0024rEb._0024KTd(_1, _1);
	}

	public void _0024lTd(ulong _1)
	{
		_0024rEb._0024lTd(_1);
	}

	public void _0024LTd(WebInfoShowControl _1)
	{
		_0024rEb._0024LTd(_1);
	}

	public WebInfoShowControl _0024mTd()
	{
		return _0024rEb._0024mTd();
	}

	public void _0024MTd(ulong _1)
	{
		_0024rEb._0024MTd(_1);
	}

	public void _0024nTd(ulong _1, int _1)
	{
		_0024rEb._0024nTd(_1, _1);
	}

	public void _0024NTd(ulong _1, int _1)
	{
		_0024rEb._0024NTd(_1, _1);
	}

	public void _0024oTd()
	{
		_0024rEb._0024oTd();
	}

	public void _0024OTd(int _1)
	{
		_0024rEb._0024OTd(_1);
	}

	public void _0024pTd(int _1)
	{
		_0024rEb._0024pTd(_1);
	}

	public void _0024PTd(int _1)
	{
		_0024rEb._0024PTd(_1);
	}

	public void _0024qTd(ulong _1, int _1)
	{
		_0024rEb._0024qTd(_1, _1);
	}

	public void _0024QTd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1)
	{
		_0024rEb._0024QTd(_1, _1, _1);
	}

	public bool _0024rTd(ulong _1)
	{
		return _0024rEb._0024rTd(_1);
	}

	public int _0024RTd(ulong _1)
	{
		return _0024rEb._0024RTd(_1);
	}

	public void _0024sTd(ulong _1)
	{
		_0024rEb._0024sTd(_1);
	}

	public List<BackFlowRecommendItemInfo> _0024IOd()
	{
		return _0024lfb._0024IOd();
	}

	public List<ConfigDataBackFlowBlessItemInfo> _0024jOd()
	{
		return _0024lfb._0024jOd();
	}

	public ConfigDataBackFlowBlessItemInfo[] _0024JOd()
	{
		return _0024lfb._0024JOd();
	}

	public bool _0024jqd(ClientFuncEntry _1)
	{
		return _0024SEb._0024jqd(_1);
	}

	public void _0024Jqd(IEnumerable<ClientFuncEntry> _1)
	{
		_0024SEb._0024Jqd(_1);
	}

	public IEnumerable<SystemPushType> _0024Wud()
	{
		return _0024gEb._0024Wud();
	}

	public bool _0024xud()
	{
		return _0024gEb._0024xud();
	}

	public void _0024Xud()
	{
		_0024gEb._0024Xud();
	}

	public void _0024dvd(int _1, DateTime _1)
	{
		_0024TEb._0024dvd(_1, _1);
	}

	public int _0024Dvd()
	{
		return _0024TEb._0024Dvd();
	}

	public void _0024cUd(int _1, int _1, string _1)
	{
		_0024UEb._0024cUd(_1, _1, _1);
	}

	public void _0024CUd(string _1)
	{
		_0024UEb._0024CUd(_1);
	}

	public void _0024dUd(int _1)
	{
		_0024UEb._0024dUd(_1);
	}

	public IEnumerable<string> _0024ESd()
	{
		return _0024uEb._0024ESd();
	}

	public void _0024fSd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1)
	{
		_0024uEb._0024fSd(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024FSd(string _1)
	{
		_0024uEb._0024FSd(_1);
	}

	public void _0024gSd(int _1, List<BagItem> _1, DateTime _1)
	{
		_0024uEb._0024gSd(_1, _1, _1);
	}

	public bool _0024GSd(ConfigDataGiftStoreItemInfo _1)
	{
		return _0024uEb._0024GSd(_1);
	}

	public void _0024iYd(int _1, bool _1, BattleRecord _1)
	{
		_0024vEb._0024iYd(_1, _1, _1);
	}

	public void _0024kYd(int _1, out int _1, out int _1)
	{
		_0024vEb._0024kYd(_1, out _1, out _1);
	}

	public void _0024IYd(int _1, int _1)
	{
		_0024vEb._0024IYd(_1, _1);
	}

	public void _0024jYd(int _1, int _1)
	{
		_0024vEb._0024jYd(_1, _1);
	}

	public void _0024JYd(int _1, int _1)
	{
		_0024vEb._0024JYd(_1, _1);
	}

	public bool _0024KYd(ItemType _1, int _1, long _1, int _1, List<int> _1, bool _1, GameFunctionType _1, string _1)
	{
		return _0024Zeb._0024KYd(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public new bool _0024EAD(int _1, int _1, out int _1)
	{
		return _0024Zeb._0024EAD(_1, _1, out _1);
	}

	public void _0024ksd(LockedGameFunction _1, List<LockGameFuncParam> _1)
	{
		_0024VEb._0024ksd(_1, _1);
	}

	public IEnumerable<LockGameFuncParam> _0024Ksd(LockedGameFunction _1)
	{
		return _0024VEb._0024Ksd(_1);
	}

	public void _0024hod(int _1, bool _1)
	{
		_0024Ffb._0024hod(_1, _1);
	}

	public void _0024Hod(BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Ffb._0024Hod(_1, _1);
	}

	public void _0024iod(int _1, int _1, int _1)
	{
		_0024Ffb._0024iod(_1, _1, _1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024mod(int _1)
	{
		return _0024Ffb._0024mod(_1);
	}

	public void _0024Iod(int _1)
	{
		_0024Ffb._0024Iod(_1);
	}

	public void _0024jod(int _1, int _1)
	{
		_0024Ffb._0024jod(_1, _1);
	}

	public int _0024Jod()
	{
		return _0024Ffb._0024Jod();
	}

	public int _0024kod()
	{
		return _0024Ffb._0024kod();
	}

	public bool _0024Kod()
	{
		return _0024Ffb._0024Kod();
	}

	public void _0024lod(Dictionary<int, int> _1)
	{
		_0024Ffb._0024lod(_1);
	}

	public Dictionary<int, int> _0024Lod()
	{
		return _0024Ffb._0024Lod();
	}

	public void _0024Xtd(bool _1, int _1, BattleRecord _1)
	{
		_0024wEb._0024Xtd(_1, _1, _1);
	}

	public void _0024ytd(bool _1, int _1, BattleRecord _1, int _1)
	{
		_0024wEb._0024ytd(_1, _1, _1, _1);
	}

	public bool _0024Trd(int _1, int _1, int _1, out int _1)
	{
		return _0024WEb._0024Trd(_1, _1, _1, out _1);
	}

	public bool _0024urd(int _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024WEb._0024urd(_1, _1, out _1);
	}

	public ExchangeStore _0024Urd(int _1)
	{
		return _0024WEb._0024Urd(_1);
	}

	public void _0024vrd(int _1)
	{
		_0024WEb._0024vrd(_1);
	}

	public IGlobalEventOfChasm _0024sPd()
	{
		return _0024xEb._0024sPd();
	}

	public void _0024SPd(ProChasmInfo _1)
	{
		_0024xEb._0024SPd(_1);
	}

	public void _0024tPd(ProChasmInfo _1)
	{
		_0024xEb._0024tPd(_1);
	}

	public IEnumerable<int> _0024eTd()
	{
		return _0024XEb._0024eTd();
	}

	public int? _0024ETd()
	{
		return _0024XEb._0024ETd();
	}

	public void _0024fTd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024XEb._0024fTd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024gTd(int _1)
	{
		_0024XEb._0024gTd(_1);
	}

	public bool _0024GTd(int _1, out int _1, out string _1)
	{
		return _0024XEb._0024GTd(_1, out _1, out _1);
	}

	public void _0024Zpd(int _1, bool _1, int _1)
	{
		_0024yEb._0024Zpd(_1, _1, _1);
	}

	public int _0024aPd(int _1)
	{
		return _0024yEb._0024aPd(_1);
	}

	public void _0024APd(int _1)
	{
		_0024yEb._0024APd(_1);
	}

	public void _0024hXd(SoulPlanInfo _1)
	{
		_0024YEb._0024hXd(_1);
	}

	public void _0024HXd(int _1)
	{
		_0024YEb._0024HXd(_1);
	}

	public void _0024iXd(int _1, int _1)
	{
		_0024YEb._0024iXd(_1, _1);
	}

	public void _0024IXd(int _1, bool _1)
	{
		_0024YEb._0024IXd(_1, _1);
	}

	public IEnumerable<SoulFilterPlanInfo> _0024jXd()
	{
		return _0024YEb._0024jXd();
	}

	public void _0024JXd(SoulFilterPlanInfo _1)
	{
		_0024YEb._0024JXd(_1);
	}

	public void _0024kXd(int _1, SoulFilterPlanInfo _1)
	{
		_0024YEb._0024kXd(_1, _1);
	}

	public void _0024KXd(int _1, string _1)
	{
		_0024YEb._0024KXd(_1, _1);
	}

	public void _0024lXd(int _1)
	{
		_0024YEb._0024lXd(_1);
	}

	public void _0024LXd(List<SoulFilterPlanInfo> _1)
	{
		_0024YEb._0024LXd(_1);
	}

	public void _0024sod(int _1, int _1, sbyte _1)
	{
		_0024zEb._0024sod(_1, _1, _1);
	}

	public void _0024hwd(Dictionary<int, int> _1)
	{
		_0024ZEb._0024hwd(_1);
	}

	public BossChallengeEntryInfo _0024Qpd(int _1)
	{
		return _0024afb._0024Qpd(_1);
	}

	public int _0024rpd()
	{
		return _0024afb._0024rpd();
	}

	public void _0024ppd(int _1)
	{
		_0024Afb._0024ppd(_1);
	}

	public void _0024Ppd(int _1, int _1)
	{
		_0024Afb._0024Ppd(_1, _1);
	}

	public void _0024qpd(bool _1)
	{
		_0024Afb._0024qpd(_1);
	}

	public void _0024lqd(int _1, ClimbTowerEventInfo _1)
	{
		_0024Bfb._0024lqd(_1, _1);
	}

	public IStaticActor _0024Lqd(int _1, int _1)
	{
		return _0024Bfb._0024Lqd(_1, _1);
	}

	public bool _0024mqd(int _1, int _1)
	{
		return _0024Bfb._0024mqd(_1, _1);
	}

	public int _0024Mqd()
	{
		return _0024Bfb._0024Mqd();
	}

	public int _0024nqd()
	{
		return _0024Bfb._0024nqd();
	}

	public bool _0024Nqd(int _1)
	{
		return _0024Bfb._0024Nqd(_1);
	}

	public int _0024mtd()
	{
		return _0024cfb._0024mtd();
	}

	public void _0024Mtd(JiuruTowerType _1, int _1, int _1)
	{
		_0024cfb._0024Mtd(_1, _1, _1);
	}

	public void _0024ntd(JiuruTowerType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out JiuruTowerBattleFinishInterfaceInfo _1)
	{
		_0024cfb._0024ntd(_1, _1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024Ntd(int _1)
	{
		_0024cfb._0024Ntd(_1);
	}

	public void _0024otd(JiuruTowerType _1, int _1, List<BagItem> _1, out JiuruTowerSweepInterfaceInfo _1)
	{
		_0024cfb._0024otd(_1, _1, _1, out _1);
	}

	public void _0024Lsd(int _1)
	{
		_0024Cfb._0024Lsd(_1);
	}

	public void _0024jSd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024dfb._0024jSd(_1, _1);
	}

	public void _0024JSd(int _1, BattleRecord _1, bool _1)
	{
		_0024dfb._0024JSd(_1, _1, _1);
	}

	public void _0024kSd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024dfb._0024kSd(_1, _1);
	}

	public void _0024KSd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		_0024dfb._0024KSd(_1, _1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024lSd(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024dfb._0024lSd(_1, _1);
	}

	public void _0024LSd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		_0024dfb._0024LSd(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024mSd(List<BagItem> _1)
	{
		_0024dfb._0024mSd(_1);
	}

	public int _0024MSd()
	{
		return _0024dfb._0024MSd();
	}

	public bool _0024nSd(int _1)
	{
		return _0024dfb._0024nSd(_1);
	}

	public HashSet<int> _0024NSd(int _1)
	{
		return _0024dfb._0024NSd(_1);
	}

	public void _0024oSd(int _1, List<BagItem> _1)
	{
		_0024dfb._0024oSd(_1, _1);
	}

	public void _0024QSd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024Dfb._0024QSd(_1, _1, _1, _1);
	}

	public void _0024rSd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024Dfb._0024rSd(_1, _1, _1, _1);
	}

	public void _0024RSd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		_0024Dfb._0024RSd(_1, _1);
	}

	public void _0024sSd(int _1)
	{
		_0024Dfb._0024sSd(_1);
	}

	public void _0024YSd(int _1, List<BagItem> _1, int _1)
	{
		_0024Dfb._0024YSd(_1, _1, _1);
	}

	public void _0024tSd(int _1, int _1, int _1, DateTime _1, DateTime _1, List<PlantSeedEventInfo> _1)
	{
		_0024Dfb._0024tSd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024TSd(int _1, IEnumerable<PlantSeedEventInfo> _1)
	{
		_0024Dfb._0024TSd(_1, _1);
	}

	public void _0024uSd(DateTime _1)
	{
		_0024Dfb._0024uSd(_1);
	}

	public void _0024USd()
	{
		_0024Dfb._0024USd();
	}

	public void _0024vSd(HomeAutoData _1)
	{
		_0024Dfb._0024vSd(_1);
	}

	public void _0024VSd(DateTime _1)
	{
		_0024Dfb._0024VSd(_1);
	}

	public List<ItemInfo> _0024wSd()
	{
		return _0024Dfb._0024wSd();
	}

	public List<ItemInfo> _0024WSd(List<HomeAutoTravelData> _1, int _1)
	{
		return _0024Dfb._0024WSd(_1, _1);
	}

	public int _0024xSd(List<HomeAutoTravelData> _1)
	{
		return _0024Dfb._0024xSd(_1);
	}

	public void _0024XSd(List<HomeTravelInfo> _1)
	{
		_0024Dfb._0024XSd(_1);
	}

	public void _0024ySd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		_0024Dfb._0024ySd(_1, _1);
	}

	public int _0024spd()
	{
		return _0024Efb._0024spd();
	}

	public void _0024Spd(int _1, bool _1, bool _1, List<int> _1)
	{
		_0024Efb._0024Spd(_1, _1, _1, _1);
	}

	public void _0024tpd(int _1)
	{
		_0024Efb._0024tpd(_1);
	}

	public void _0024Oqd(int _1, bool _1)
	{
		_0024ffb._0024Oqd(_1, _1);
	}

	public void _0024pqd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1)
	{
		_0024ffb._0024pqd(_1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024Pqd(CliqueChallengeEventInfo _1)
	{
		_0024ffb._0024Pqd(_1);
	}

	public void _0024qqd(List<CliqueChallengeEventInfo> _1)
	{
		_0024ffb._0024qqd(_1);
	}

	public void _0024Qqd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1)
	{
		_0024ffb._0024Qqd(_1, _1, _1);
	}

	public void _0024rqd(List<BagItem> _1)
	{
		_0024ffb._0024rqd(_1);
	}

	public CliqueChallengeEventInfo _0024Rqd(int _1)
	{
		return _0024ffb._0024Rqd(_1);
	}

	public CliqueChallenge _0024sqd()
	{
		return _0024ffb._0024sqd();
	}

	public int _0024Sqd()
	{
		return _0024ffb._0024Sqd();
	}

	public int _0024tqd()
	{
		return _0024ffb._0024tqd();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024Tqd(CliqueChallengeCliqueType _1)
	{
		return _0024ffb._0024Tqd(_1);
	}

	public void _0024uqd(int _1, List<BagItem> _1)
	{
		_0024ffb._0024uqd(_1, _1);
	}

	public void _0024Uqd(int _1, int _1, List<BagItem> _1)
	{
		_0024ffb._0024Uqd(_1, _1, _1);
	}

	public void _0024QXd(int _1)
	{
		_0024Gfb._0024QXd(_1);
	}

	public void _0024rXd(int _1, bool _1, BattleRecord _1, List<int> _1)
	{
		_0024Gfb._0024rXd(_1, _1, _1, _1);
	}

	public void _0024RXd(out int _1, out int _1)
	{
		_0024Gfb._0024RXd(out _1, out _1);
	}

	public void _0024yud(int _1, IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		_0024gfb._0024yud(_1, _1, _1, _1);
	}

	public bool _0024ftd(JewelryPlanInfo _1)
	{
		return _0024hfb._0024ftd(_1);
	}

	public bool _0024Ftd(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024gtd(int _1, int _1)
	{
		return _0024hfb._0024gtd(_1, _1);
	}

	public int _0024DYd()
	{
		return _0024Hfb._0024DYd();
	}

	public void _0024eYd(int _1, int _1, IEnumerable<int> _1)
	{
		_0024Hfb._0024eYd(_1, _1, _1);
	}

	public void _0024EYd(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1)
	{
		_0024Hfb._0024EYd(_1, _1, _1);
	}

	public void _0024fYd(int _1)
	{
		_0024Hfb._0024fYd(_1);
	}

	public int _0024FYd(TianDiZhanJiChallengeLevelInfo _1)
	{
		return _0024Hfb._0024FYd(_1);
	}

	public void _0024ayd(List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024ayd(_1);
	}

	public void _0024Ayd()
	{
		_0024Ifb._0024Ayd();
	}

	public void _0024byd(List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024byd(_1);
	}

	public void _0024Byd(List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024Byd(_1);
	}

	public void _0024cyd(Grid2D _1, List<int> _1, int _1)
	{
		_0024Ifb._0024cyd(_1, _1, _1);
	}

	public void _0024Cyd(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1)
	{
		_0024Ifb._0024Cyd(_1, _1, _1);
	}

	public void _0024dyd(List<BagItem> _1)
	{
		_0024Ifb._0024dyd(_1);
	}

	public void _0024Dyd(List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024Dyd(_1);
	}

	public void _0024eyd()
	{
		_0024Ifb._0024eyd();
	}

	public void _0024Eyd(TearlessGateGameInfo _1)
	{
		_0024Ifb._0024Eyd(_1);
	}

	public TearlessGateGameInfo _0024fyd()
	{
		return _0024Ifb._0024fyd();
	}

	public TearlessGateLevelInfo _0024Fyd()
	{
		return _0024Ifb._0024Fyd();
	}

	public TearlessGateGridInfo[,] _0024gyd()
	{
		return _0024Ifb._0024gyd();
	}

	public HashSet<int> _0024Gyd()
	{
		return _0024Ifb._0024Gyd();
	}

	public int _0024hyd()
	{
		return _0024Ifb._0024hyd();
	}

	public bool _0024Hyd(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		return _0024Ifb._0024Hyd(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<TearlessGateStoreItem> _0024iyd(Grid2D _1)
	{
		return _0024Ifb._0024iyd(_1);
	}

	public bool _0024jyd(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		return _0024Ifb._0024jyd(_1, _1, _1, out _1);
	}

	public IEnumerable<TearlessGateStoreItem> _0024Jyd()
	{
		return _0024Ifb._0024Jyd();
	}

	public bool _0024kyd(List<TearlessGateStoreItem> _1)
	{
		return _0024Ifb._0024kyd(_1);
	}

	public TearlessGateStoreItem _0024Iyd(Grid2D _1, int _1)
	{
		return _0024Ifb._0024Iyd(_1, _1);
	}

	public void _0024Kyd(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024Kyd(_1, _1, _1);
	}

	public bool _0024lyd(int _1, Grid2D _1, out int _1)
	{
		return _0024Ifb._0024lyd(_1, _1, out _1);
	}

	public bool _0024zyd(int _1, out int _1)
	{
		return _0024Ifb._0024zyd(_1, out _1);
	}

	public void _0024Zyd(int _1)
	{
		_0024Ifb._0024Zyd(_1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024aYd(int _1)
	{
		return _0024Ifb._0024aYd(_1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024AYd(int _1, out int _1)
	{
		return _0024Ifb._0024AYd(_1, out _1);
	}

	public int _0024bYd(int _1)
	{
		return _0024Ifb._0024bYd(_1);
	}

	public int _0024BYd(ConfigDataTearlessGateFacultyInfo _1)
	{
		return _0024Ifb._0024BYd(_1);
	}

	public bool _0024cYd(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		return _0024Ifb._0024cYd(_1);
	}

	public void _0024pyd(int _1)
	{
		_0024Ifb._0024pyd(_1);
	}

	public void _0024Pyd(int _1)
	{
		_0024Ifb._0024Pyd(_1);
	}

	public void _0024qyd(int _1, int _1)
	{
		_0024Ifb._0024qyd(_1, _1);
	}

	public bool _0024Qyd(int _1)
	{
		return _0024Ifb._0024Qyd(_1);
	}

	public bool _0024ryd(int _1)
	{
		return _0024Ifb._0024ryd(_1);
	}

	public bool _0024Ryd(int _1)
	{
		return _0024Ifb._0024Ryd(_1);
	}

	public int _0024syd(int _1)
	{
		return _0024Ifb._0024syd(_1);
	}

	public bool _0024Syd(int _1, int _1)
	{
		return _0024Ifb._0024Syd(_1, _1);
	}

	public IEnumerable<int> _0024Myd()
	{
		return _0024Ifb._0024Myd();
	}

	public int _0024nyd(int _1, int _1 = 0)
	{
		return _0024Ifb._0024nyd(_1, _1);
	}

	public int _0024Nyd(int _1)
	{
		return _0024Ifb._0024Nyd(_1);
	}

	public int _0024oyd(int _1, int _1 = 0)
	{
		return _0024Ifb._0024oyd(_1, _1);
	}

	public int _0024Oyd(int _1)
	{
		return _0024Ifb._0024Oyd(_1);
	}

	public ITearlessGateBuf _0024tyd(int _1)
	{
		return _0024Ifb._0024tyd(_1);
	}

	public void _0024Tyd(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1)
	{
		_0024Ifb._0024Tyd(_1, _1, _1, _1);
	}

	public int _0024uyd(int _1)
	{
		return _0024Ifb._0024uyd(_1);
	}

	public int _0024Uyd()
	{
		return _0024Ifb._0024Uyd();
	}

	public void _0024CYd(List<TianDiJourneyMilestoneRankQueryItem> _1)
	{
		_0024ifb._0024CYd(_1);
	}

	public void _0024dYd(List<TianDiJourneyAbyssChallengeHardItem> _1)
	{
		_0024ifb._0024dYd(_1);
	}

	public void _0024uQd(int _1, List<DunHuangMuralRegionInfo> _1)
	{
		_0024jfb._0024uQd(_1, _1);
	}

	public void _0024UQd(int _1)
	{
		_0024jfb._0024UQd(_1);
	}

	public void _0024rRd(int _1, int _1, List<int> _1)
	{
		_0024Jfb._0024rRd(_1, _1, _1);
	}

	public void _0024RRd(List<FishScoreInfo> _1)
	{
		_0024Jfb._0024RRd(_1);
	}

	public int _0024sRd(int _1)
	{
		return _0024Jfb._0024sRd(_1);
	}

	public bool _0024SRd(int _1)
	{
		return _0024Jfb._0024SRd(_1);
	}

	public bool _0024tRd()
	{
		return _0024Jfb._0024tRd();
	}

	public FishScoreInfo _0024TRd()
	{
		return _0024Jfb._0024TRd();
	}

	public void _0024wrd(int _1)
	{
		_0024kfb._0024wrd(_1);
	}

	public void _0024Wrd(int _1, int _1)
	{
		_0024kfb._0024Wrd(_1, _1);
	}

	public void _0024xrd(int _1)
	{
		_0024kfb._0024xrd(_1);
	}

	public void _0024Xrd(int _1, int _1)
	{
		_0024kfb._0024Xrd(_1, _1);
	}

	public void _0024yrd(int _1, int _1)
	{
		_0024kfb._0024yrd(_1, _1);
	}

	public void _0024Yrd(int _1, int _1, int _1)
	{
		_0024kfb._0024Yrd(_1, _1, _1);
	}

	public void _0024zrd(int _1, int _1, int _1)
	{
		_0024kfb._0024zrd(_1, _1, _1);
	}

	public void _0024Zrd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1)
	{
		_0024kfb._0024Zrd(_1, _1, _1, out _1, out _1);
	}

	public void _0024ARd(int _1, int _1)
	{
		_0024kfb._0024ARd(_1, _1);
	}

	public FaBaoFormationSetupActor _0024aRd(int _1)
	{
		return _0024kfb._0024aRd(_1);
	}

	public bool _0024bRd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1)
	{
		return _0024kfb._0024bRd(_1, _1, out _1, out _1);
	}

	public void _0024BRd(Dictionary<int, int> _1)
	{
		_0024kfb._0024BRd(_1);
	}

	public int _0024cRd()
	{
		return _0024kfb._0024cRd();
	}

	public IFaBaoActor _0024dRd(int _1, int _1)
	{
		return _0024kfb._0024dRd(_1, _1);
	}

	public IFaBaoActor _0024DRd(int _1, int _1, Dictionary<int, int> _1)
	{
		return _0024kfb._0024DRd(_1, _1, _1);
	}

	public void _0024Mzd(int _1, int _1, bool _1, int _1)
	{
		_0024Kfb._0024Mzd(_1, _1, _1, _1);
	}

	public void _0024nzd(int _1, int _1, bool _1, int _1)
	{
		_0024Kfb._0024nzd(_1, _1, _1, _1);
	}

	public void _0024Nzd(int _1, List<BagItem> _1)
	{
		_0024Kfb._0024Nzd(_1, _1);
	}

	public YunShanActorInfo _0024ozd(int _1, int _1)
	{
		return _0024Kfb._0024ozd(_1, _1);
	}

	public IEnumerable<YunShanActorInfo> _0024Ozd(int _1)
	{
		return _0024Kfb._0024Ozd(_1);
	}

	public new bool _0024fAD(int _1, int _1)
	{
		return _0024Kfb._0024fAD(_1, _1);
	}

	public void _0024pzd(int _1, int _1)
	{
		_0024Kfb._0024pzd(_1, _1);
	}

	public void _0024Pzd(int _1, List<BagItem> _1, YunShanEventBattleResult _1)
	{
		_0024Kfb._0024Pzd(_1, _1, _1);
	}

	public IEnumerable<YunShanGuardInfo> _0024qzd(int _1)
	{
		return _0024Kfb._0024qzd(_1);
	}

	public YunShanGuardInfo _0024Qzd(int _1, int _1)
	{
		return _0024Kfb._0024Qzd(_1, _1);
	}

	public void _0024rzd(int _1, int _1, ushort _1, int _1)
	{
		_0024Kfb._0024rzd(_1, _1, _1, _1);
	}

	public void _0024Rzd(int _1, int _1, ushort _1)
	{
		_0024Kfb._0024Rzd(_1, _1, _1);
	}

	public void _0024szd(int _1, int _1)
	{
		_0024Kfb._0024szd(_1, _1);
	}

	public void _0024Szd(int _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024Kfb._0024Szd(_1, _1, _1, _1);
	}

	public void _0024tzd(int _1, List<BagItem> _1)
	{
		_0024Kfb._0024tzd(_1, _1);
	}

	public YunShanClientData _0024Tzd(int _1)
	{
		return _0024Kfb._0024Tzd(_1);
	}

	public void _0024uzd(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		_0024Kfb._0024uzd(_1, _1);
	}

	public void _0024hOd(int _1)
	{
		_0024lfb._0024hOd(_1);
	}

	public List<int> _0024HOd()
	{
		return _0024lfb._0024HOd();
	}

	public bool _0024iOd(int _1)
	{
		return _0024lfb._0024iOd(_1);
	}

	public void _0024wud(int _1, int _1)
	{
		_0024Lfb._0024wud(_1, _1);
	}

	public bool _0024Lyd()
	{
		return _0024Ifb._0024Lyd();
	}

	public bool _0024myd()
	{
		return _0024Ifb._0024myd();
	}

	public bool _0024vyd()
	{
		return _0024Ifb._0024vyd();
	}

	public IEnumerable<Grid2D> _0024Vyd(SkillFormType _1, Grid2D _1)
	{
		return _0024Ifb._0024Vyd(_1, _1);
	}

	public bool _0024hQd(int _1, out int _1, out int _1, out int _1)
	{
		return _0024mfb._0024hQd(_1, out _1, out _1, out _1);
	}

	public int _0024HQd(long _1)
	{
		return _0024mfb._0024HQd(_1);
	}

	public int _0024iQd(long _1)
	{
		return _0024mfb._0024iQd(_1);
	}

	public void _0024IQd(bool _1, List<CustomizedCharacterInfo> _1)
	{
		_0024mfb._0024IQd(_1, _1);
	}

	public void _0024JQd()
	{
		_0024mfb._0024JQd();
	}

	public void _0024kQd()
	{
		_0024mfb._0024kQd();
	}

	public void _0024jQd(List<CustomizedCharacterInfo> _1)
	{
		_0024mfb._0024jQd(_1);
	}

	public void _0024KQd(int _1, int _1, bool _1, bool _1)
	{
		_0024mfb._0024KQd(_1, _1, _1, _1);
	}

	public void _0024lQd(int _1, int _1, bool _1, bool _1)
	{
		_0024mfb._0024lQd(_1, _1, _1, _1);
	}

	public void _0024LQd(int _1, long _1)
	{
		_0024mfb._0024LQd(_1, _1);
	}

	public void _0024mQd(int _1, CharacterEquipType _1)
	{
		_0024mfb._0024mQd(_1, _1);
	}

	public void _0024MQd(int _1, long _1, int _1)
	{
		_0024mfb._0024MQd(_1, _1, _1);
	}

	public void _0024nQd(int _1, long _1)
	{
		_0024mfb._0024nQd(_1, _1);
	}

	public void _0024XVd(List<long> _1)
	{
		_0024Mfb._0024XVd(_1);
	}

	public void _0024yVd(List<KeyValuePair<int, int>> _1)
	{
		_0024Mfb._0024yVd(_1);
	}

	public void _0024YVd(Dictionary<int, DateTime> _1)
	{
		_0024Mfb._0024YVd(_1);
	}

	public void _0024zVd(int _1)
	{
		_0024Mfb._0024zVd(_1);
	}

	public int _0024ZVd(int _1)
	{
		return _0024Mfb._0024ZVd(_1);
	}

	public bool _0024awd(int _1)
	{
		return _0024Mfb._0024awd(_1);
	}

	public void _0024Awd(int _1)
	{
		_0024Mfb._0024Awd(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024bwd()
	{
		return _0024Mfb._0024bwd();
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024Bwd(int _1)
	{
		return _0024Mfb._0024Bwd(_1);
	}

	public int _0024cwd()
	{
		return _0024Mfb._0024cwd();
	}

	public List<SBSectHuanShouCrystalInstance> _0024Cwd()
	{
		return _0024Mfb._0024Cwd();
	}

	public void _0024nVd(List<SBSectChallengeReportInfo> _1)
	{
		_0024Mfb._0024nVd(_1);
	}

	public DateTime _0024oVd()
	{
		return _0024Mfb._0024oVd();
	}

	public bool _0024Uvd(int _1, out int _1, out int _1, out int _1)
	{
		return _0024Mfb._0024Uvd(_1, out _1, out _1, out _1);
	}

	public int _0024vvd(long _1)
	{
		return _0024Mfb._0024vvd(_1);
	}

	public int _0024Vvd(long _1)
	{
		return _0024Mfb._0024Vvd(_1);
	}

	public int _0024wvd()
	{
		return _0024Mfb._0024wvd();
	}

	public void _0024Wvd(bool _1, List<SBSectCharacterInfo> _1)
	{
		_0024Mfb._0024Wvd(_1, _1);
	}

	public void _0024xvd()
	{
		_0024Mfb._0024xvd();
	}

	public void _0024Xvd()
	{
		_0024Mfb._0024Xvd();
	}

	public void _0024yvd(int _1)
	{
		_0024Mfb._0024yvd(_1);
	}

	public void _0024Yvd(int _1)
	{
		_0024Mfb._0024Yvd(_1);
	}

	public void _0024zvd(Dictionary<int, int> _1)
	{
		_0024Mfb._0024zvd(_1);
	}

	public void _0024Zvd(int _1, int _1)
	{
		_0024Mfb._0024Zvd(_1, _1);
	}

	public void _0024DVd(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024Mfb._0024DVd(_1, _1, _1);
	}

	public void _0024dVd(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024Mfb._0024dVd(_1, _1, _1);
	}

	public void _0024aVd(int _1, int _1, bool _1, bool _1)
	{
		_0024Mfb._0024aVd(_1, _1, _1, _1);
	}

	public void _0024AVd(int _1, int _1, bool _1, bool _1)
	{
		_0024Mfb._0024AVd(_1, _1, _1, _1);
	}

	public void _0024bVd(int _1, long _1)
	{
		_0024Mfb._0024bVd(_1, _1);
	}

	public void _0024BVd(int _1, CharacterEquipType _1)
	{
		_0024Mfb._0024BVd(_1, _1);
	}

	public void _0024cVd(int _1, long _1, int _1)
	{
		_0024Mfb._0024cVd(_1, _1, _1);
	}

	public void _0024CVd(int _1, long _1)
	{
		_0024Mfb._0024CVd(_1, _1);
	}

	public void _0024eVd(int _1, SBSectSeasonStage _1)
	{
		_0024Mfb._0024eVd(_1, _1);
	}

	public void _0024EVd(int _1)
	{
		_0024Mfb._0024EVd(_1);
	}

	public void _0024fVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1)
	{
		_0024Mfb._0024fVd(_1, _1, _1, _1, _1);
	}

	public void _0024FVd(ulong _1, bool _1)
	{
		_0024Mfb._0024FVd(_1, _1);
	}

	public void _0024gVd(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		_0024Mfb._0024gVd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024GVd(int _1, List<BagItem> _1)
	{
		_0024Mfb._0024GVd(_1, _1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024hVd()
	{
		return _0024Mfb._0024hVd();
	}

	public bool _0024NVd()
	{
		return _0024Mfb._0024NVd();
	}

	public void _0024QVd(long _1, List<ItemInfo> _1, int _1)
	{
		_0024Mfb._0024QVd(_1, _1, _1);
	}

	public void _0024rVd(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		_0024Mfb._0024rVd(_1, _1, _1, _1);
	}

	public void _0024RVd(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		_0024Mfb._0024RVd(_1, _1, _1);
	}

	public void _0024sVd(long _1, bool _1)
	{
		_0024Mfb._0024sVd(_1, _1);
	}

	public void _0024SVd(int _1, int _1, long _1)
	{
		_0024Mfb._0024SVd(_1, _1, _1);
	}

	public void _0024tVd(int _1, int _1)
	{
		_0024Mfb._0024tVd(_1, _1);
	}

	public void _0024TVd(int _1, int _1)
	{
		_0024Mfb._0024TVd(_1, _1);
	}

	public void _0024uVd(int _1, string _1)
	{
		_0024Mfb._0024uVd(_1, _1);
	}

	public void _0024UVd(int _1)
	{
		_0024Mfb._0024UVd(_1);
	}

	public void _0024vVd(int _1, int _1)
	{
		_0024Mfb._0024vVd(_1, _1);
	}

	public void _0024VVd(int _1, string _1)
	{
		_0024Mfb._0024VVd(_1, _1);
	}

	public void _0024wVd(int _1, int _1)
	{
		_0024Mfb._0024wVd(_1, _1);
	}

	public void _0024WVd(int _1)
	{
		_0024Mfb._0024WVd(_1);
	}

	public void _0024xVd(int _1)
	{
		_0024Mfb._0024xVd(_1);
	}

	public void _0024HVd()
	{
		_0024Mfb._0024HVd();
	}

	public IEnumerable<SBSectCityInfo> _0024iVd()
	{
		return _0024Mfb._0024iVd();
	}

	public bool _0024IVd()
	{
		return _0024Mfb._0024IVd();
	}

	public void _0024jVd(List<BagItem> _1)
	{
		_0024Mfb._0024jVd(_1);
	}

	public SBSectDefenceInfo _0024JVd()
	{
		return _0024Mfb._0024JVd();
	}

	public void _0024kVd(SBSectCityDefenceSimpleInfo _1)
	{
		_0024Mfb._0024kVd(_1);
	}

	public void _0024KVd(int _1, int _1)
	{
		_0024Mfb._0024KVd(_1, _1);
	}

	public void _0024lVd(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1)
	{
		_0024Mfb._0024lVd(_1, _1, _1, out _1);
	}

	public void _0024LVd()
	{
		_0024Mfb._0024LVd();
	}

	public void _0024mVd(bool _1)
	{
		_0024Mfb._0024mVd(_1);
	}

	public bool _0024MVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		return _0024Mfb._0024MVd(out _1, out _1);
	}

	public void _0024OVd(int _1, int _1)
	{
		_0024Mfb._0024OVd(_1, _1);
	}

	public void _0024pVd(int _1)
	{
		_0024Mfb._0024pVd(_1);
	}

	public bool _0024PVd(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		return _0024Mfb._0024PVd(out _1, out _1);
	}

	public void _0024vud(int _1, int _1)
	{
		_0024nfb._0024vud(_1, _1);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024Vud(int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, List<BagItem> _1)
	{
		return _0024nfb._0024Vud(_1, _1, _1, _1, _1, _1, _1);
	}

	public SouShenCharacterMonsterRefinerCard _0024ywd(int _1)
	{
		return _0024Nfb._0024ywd(_1);
	}

	public SouShenCharacterCard _0024Ywd(int _1)
	{
		return _0024Nfb._0024Ywd(_1);
	}

	public SouShenMonsterCard _0024zwd(int _1)
	{
		return _0024Nfb._0024zwd(_1);
	}

	public SouShenSpellCard _0024Zwd(int _1)
	{
		return _0024Nfb._0024Zwd(_1);
	}

	public int _0024aWd(int _1)
	{
		return _0024Nfb._0024aWd(_1);
	}

	public bool _0024AWd(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1)
	{
		return _0024Nfb._0024AWd(_1, out _1, out _1, out _1, out _1);
	}

	public SouShenCharacterCard _0024bWd(int _1, int _1)
	{
		return _0024Nfb._0024bWd(_1, _1);
	}

	public IStaticActor _0024BWd(int _1, int _1)
	{
		return _0024Nfb._0024BWd(_1, _1);
	}

	public IStaticActor _0024cWd(int _1)
	{
		return _0024Nfb._0024cWd(_1);
	}

	public IStaticActor _0024CWd(int _1)
	{
		return _0024Nfb._0024CWd(_1);
	}

	public IStaticActor _0024dWd(int _1)
	{
		return _0024Nfb._0024dWd(_1);
	}

	public IStaticActor _0024xwd(int _1)
	{
		return _0024Nfb._0024xwd(_1);
	}

	public IStaticActor _0024Xwd(int _1)
	{
		return _0024Nfb._0024Xwd(_1);
	}

	public SouShenCharacterMonsterRefinerCard _0024DWd(int _1)
	{
		return _0024Nfb._0024DWd(_1);
	}

	public SouShenMonsterCard _0024eWd(int _1, int _1)
	{
		return _0024Nfb._0024eWd(_1, _1);
	}

	public SouShenSpellCard _0024EWd(int _1, int _1)
	{
		return _0024Nfb._0024EWd(_1, _1);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024fWd()
	{
		return _0024Nfb._0024fWd();
	}

	public IEnumerable<int> _0024FWd()
	{
		return _0024Nfb._0024FWd();
	}

	public IEnumerable<SouShenCharacterCard> _0024gWd()
	{
		return _0024Nfb._0024gWd();
	}

	public IEnumerable<int> _0024GWd()
	{
		return _0024Nfb._0024GWd();
	}

	public IEnumerable<SouShenMonsterCard> _0024hWd()
	{
		return _0024Nfb._0024hWd();
	}

	public IEnumerable<int> _0024HWd()
	{
		return _0024Nfb._0024HWd();
	}

	public IEnumerable<SouShenSpellCard> _0024iWd()
	{
		return _0024Nfb._0024iWd();
	}

	public IEnumerable<int> _0024IWd()
	{
		return _0024Nfb._0024IWd();
	}

	public void _0024jWd(SouShenCardGroupInfo _1)
	{
		_0024Nfb._0024jWd(_1);
	}

	public void _0024JWd(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024Nfb._0024JWd(_1, _1, _1, _1);
	}

	public void _0024kWd(bool _1, int _1, int _1, bool _1)
	{
		_0024Nfb._0024kWd(_1, _1, _1, _1);
	}

	public void _0024KWd(int _1, string _1)
	{
		_0024Nfb._0024KWd(_1, _1);
	}

	public void _0024lWd(int _1, List<int> _1)
	{
		_0024Nfb._0024lWd(_1, _1);
	}

	public void _0024mWd(List<int> _1)
	{
		_0024Nfb._0024mWd(_1);
	}

	public void _0024MWd(int _1, int _1, int _1, bool _1, bool _1)
	{
		_0024Nfb._0024MWd(_1, _1, _1, _1, _1);
	}

	public void _0024nWd(int _1)
	{
		_0024Nfb._0024nWd(_1);
	}

	public void _0024NWd(int _1, List<int> _1)
	{
		_0024Nfb._0024NWd(_1, _1);
	}

	public void _0024oWd(List<int> _1, List<BagItem> _1)
	{
		_0024Nfb._0024oWd(_1, _1);
	}

	public void _0024OWd(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024Nfb._0024OWd(_1, _1);
	}

	public void _0024pWd(List<int> _1, DateTime _1)
	{
		_0024Nfb._0024pWd(_1, _1);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024PWd()
	{
		return _0024Nfb._0024PWd();
	}

	public void _0024qWd(int _1)
	{
		_0024Nfb._0024qWd(_1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024QWd()
	{
		return _0024Nfb._0024QWd();
	}

	public void _0024SWd(bool _1, int _1, int _1, int _1)
	{
		_0024Nfb._0024SWd(_1, _1, _1, _1);
	}

	public void _0024tWd(BattleRecord _1, SouShenBattleResultInfo _1)
	{
		_0024Nfb._0024tWd(_1, _1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024rWd()
	{
		return _0024Nfb._0024rWd();
	}

	public void _0024RWd(int _1)
	{
		_0024Nfb._0024RWd(_1);
	}

	public int _0024sWd()
	{
		return _0024Nfb._0024sWd();
	}

	public void _0024Swd(SouShenAchieveType _1)
	{
		_0024Nfb._0024Swd(_1);
	}

	public void _0024twd(int _1)
	{
		_0024Nfb._0024twd(_1);
	}

	public bool _0024Twd(int _1)
	{
		return _0024Nfb._0024Twd(_1);
	}

	public bool _0024uwd(int _1)
	{
		return _0024Nfb._0024uwd(_1);
	}

	public bool _0024Uwd(int _1, SouShenExploreEventUnlockCondition _1)
	{
		return _0024Nfb._0024Uwd(_1, _1);
	}

	public bool _0024vwd(int _1, out DateTime _1)
	{
		return _0024Nfb._0024vwd(_1, out _1);
	}

	public void _0024Vwd(int _1, List<BagItem> _1)
	{
		_0024Nfb._0024Vwd(_1, _1);
	}

	public bool _0024wwd(int _1, out SouShenExploreClientData _1)
	{
		return _0024Nfb._0024wwd(_1, out _1);
	}

	public void _0024TWd(List<BagItem> _1)
	{
		_0024Nfb._0024TWd(_1);
	}

	public void _0024uWd(SouShenPVPBattleReportInfo _1)
	{
		_0024Nfb._0024uWd(_1);
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024UWd()
	{
		return _0024Nfb._0024UWd();
	}

	public void _0024vWd(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		_0024Nfb._0024vWd(_1, _1, _1, _1, _1);
	}

	public void _0024VWd(int _1)
	{
		_0024Nfb._0024VWd(_1);
	}

	public void _0024wWd(int _1)
	{
		_0024Nfb._0024wWd(_1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024WWd()
	{
		return _0024Nfb._0024WWd();
	}

	public bool _0024xWd()
	{
		return _0024Nfb._0024xWd();
	}

	public int _0024XWd()
	{
		return _0024Nfb._0024XWd();
	}

	public int _0024yWd()
	{
		return _0024Nfb._0024yWd();
	}

	public void _0024Sod(int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		_0024ofb._0024Sod(_1, _1, _1, _1, _1);
	}

	public void _0024tod()
	{
		_0024ofb._0024tod();
	}

	public void _0024Tod(GameFunctionType _1, bool _1)
	{
		_0024ofb._0024Tod(_1, _1);
	}

	public void _0024uod(GameFunctionType _1)
	{
		_0024ofb._0024uod(_1);
	}

	public void _0024Uod(int _1)
	{
		_0024ofb._0024Uod(_1);
	}

	public void _0024vod(int _1)
	{
		_0024ofb._0024vod(_1);
	}

	public void _0024Vod()
	{
		_0024ofb._0024Vod();
	}

	public void _0024wod(AppointCompleteInfo _1)
	{
		_0024ofb._0024wod(_1);
	}

	public AppointInfo _0024Wod()
	{
		return _0024ofb._0024Wod();
	}

	public int _0024xod()
	{
		return _0024ofb._0024xod();
	}

	public int _0024Xod()
	{
		return _0024ofb._0024Xod();
	}

	public List<GameFunctionType> _0024yod()
	{
		return _0024ofb._0024yod();
	}

	public GameFunctionType _0024Yod()
	{
		return _0024ofb._0024Yod();
	}

	public void _0024Bzd(XiyouGameInfo _1)
	{
		_0024Ofb._0024Bzd(_1);
	}

	public void _0024czd()
	{
		_0024Ofb._0024czd();
	}

	public void _0024Czd(XiyouWayPointInfo _1)
	{
		_0024Ofb._0024Czd(_1);
	}

	public void _0024dzd(int _1, List<int> _1)
	{
		_0024Ofb._0024dzd(_1, _1);
	}

	public void _0024Dzd(int _1, List<int> _1, XiyouEventInfo _1)
	{
		_0024Ofb._0024Dzd(_1, _1, _1);
	}

	public void _0024ezd(List<XiyouGetRewardReqParam> _1)
	{
		_0024Ofb._0024ezd(_1);
	}

	public void _0024Ezd(XiyouOpenedCardPackInfo _1, int _1, int _1)
	{
		_0024Ofb._0024Ezd(_1, _1, _1);
	}

	public void _0024fzd(List<int> _1)
	{
		_0024Ofb._0024fzd(_1);
	}

	public void _0024Fzd(int _1, int _1)
	{
		_0024Ofb._0024Fzd(_1, _1);
	}

	public void _0024gzd(BattleRecord _1, XiyouWayPointBattleResultInfo _1)
	{
		_0024Ofb._0024gzd(_1, _1);
	}

	public void _0024Gzd(int _1, XiyouGameRecordInfo _1)
	{
		_0024Ofb._0024Gzd(_1, _1);
	}

	public void _0024hzd(int _1)
	{
		_0024Ofb._0024hzd(_1);
	}

	public int _0024Hzd()
	{
		return _0024Ofb._0024Hzd();
	}

	public int _0024izd()
	{
		return _0024Ofb._0024izd();
	}

	public int _0024Izd()
	{
		return _0024Ofb._0024Izd();
	}

	public XiyouGameRecordInfo _0024jzd()
	{
		return _0024Ofb._0024jzd();
	}

	public DateTime _0024Jzd(int _1)
	{
		return _0024Ofb._0024Jzd(_1);
	}

	public void _0024kzd(int _1, int _1, int _1)
	{
		_0024Ofb._0024kzd(_1, _1, _1);
	}

	public void _0024Kzd(BattleRecord _1, XiyouBossBattleResultInfo _1)
	{
		_0024Ofb._0024Kzd(_1, _1);
	}

	public void _0024lzd(int _1, int _1)
	{
		_0024Ofb._0024lzd(_1, _1);
	}

	public bool _0024Lzd(int _1, int _1, out int _1)
	{
		return _0024Ofb._0024Lzd(_1, _1, out _1);
	}

	public bool _0024Brd(EquipSeparatorType _1)
	{
		return _0024pfb._0024Brd(_1);
	}

	public void _0024crd(EquipSeparatorType _1)
	{
		_0024pfb._0024crd(_1);
	}

	public void _0024Drd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		_0024pfb._0024Drd(_1, _1, _1, _1, _1);
	}

	public void _0024erd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1)
	{
		_0024pfb._0024erd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024Erd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1)
	{
		_0024pfb._0024Erd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024frd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		_0024pfb._0024frd(_1, _1, _1, _1, _1);
	}

	public void _0024Frd(EquipSeparatorType _1, int _1, int _1)
	{
		_0024pfb._0024Frd(_1, _1, _1);
	}

	public void _0024grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024pfb._0024grd(_1, _1, _1, out _1);
	}

	public void _0024Grd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024pfb._0024Grd(_1, _1, _1, out _1);
	}

	public void _0024hrd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024pfb._0024hrd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024Crd(EquipSeparatorType _1)
	{
		_0024pfb._0024Crd(_1);
	}

	public void _0024drd(EquipSeparatorType _1, int _1, bool _1)
	{
		_0024pfb._0024drd(_1, _1, _1);
	}

	public IEnumerable<IStaticActor> _0024Hrd(EquipSeparatorType _1)
	{
		return _0024pfb._0024Hrd(_1);
	}

	public IEnumerable<IStaticActor> _0024ird(EquipSeparatorType _1)
	{
		return _0024pfb._0024ird(_1);
	}

	public int _0024Ird(EquipSeparatorType _1, long _1)
	{
		return _0024pfb._0024Ird(_1, _1);
	}

	public int _0024jrd(EquipSeparatorType _1, long _1)
	{
		return _0024pfb._0024jrd(_1, _1);
	}

	public int _0024Jrd(EquipSeparatorType _1, int _1, int _1)
	{
		return _0024pfb._0024Jrd(_1, _1, _1);
	}

	public int _0024krd(EquipSeparatorType _1, int _1, out int _1)
	{
		return _0024pfb._0024krd(_1, _1, out _1);
	}

	public bool _0024Krd(EquipSeparatorType _1)
	{
		return _0024pfb._0024Krd(_1);
	}

	public IEnumerable<int> _0024lrd(EquipSeparatorType _1)
	{
		return _0024pfb._0024lrd(_1);
	}

	public SoulPlanInfo _0024Lrd(EquipSeparatorType _1, int _1)
	{
		return _0024pfb._0024Lrd(_1, _1);
	}

	public bool _0024mrd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1)
	{
		return _0024pfb._0024mrd(_1, _1, out _1, out _1, out _1);
	}

	public bool _0024Mrd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024pfb._0024Mrd(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024nrd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1)
	{
		return _0024pfb._0024nrd(_1, _1, _1, _1, out _1);
	}

	public void _0024Ivd(int _1)
	{
		_0024qfb._0024Ivd(_1);
	}

	public void _0024jvd(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, List<RiftReviewSectionInfo> _1)
	{
		_0024qfb._0024jvd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024Jvd(RiftChapterDifficult _1, out ItemInfo _1, out int _1, out int _1)
	{
		_0024qfb._0024Jvd(_1, out _1, out _1, out _1);
	}

	public void _0024kvd(int _1, out ItemInfo _1, out int _1, out int _1)
	{
		_0024qfb._0024kvd(_1, out _1, out _1, out _1);
	}

	public void _0024Kvd(int _1)
	{
		_0024qfb._0024Kvd(_1);
	}

	public bool _0024lvd(int _1, out int _1, out int _1)
	{
		return _0024qfb._0024lvd(_1, out _1, out _1);
	}

	public void _0024Htd(int _1, int _1)
	{
		_0024Qfb._0024Htd(_1, _1);
	}

	public void _0024itd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1)
	{
		_0024Qfb._0024itd(_1, _1, _1, _1, _1);
	}

	public void _0024Itd(int _1, List<BagItem> _1, List<int> _1)
	{
		_0024Qfb._0024Itd(_1, _1, _1);
	}

	public void _0024jtd()
	{
		_0024Qfb._0024jtd();
	}

	public int _0024Jtd()
	{
		return _0024Qfb._0024Jtd();
	}

	public HashSet<int> _0024ktd()
	{
		return _0024Qfb._0024ktd();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024Ktd()
	{
		return _0024Qfb._0024Ktd();
	}

	public HashSet<int> _0024ltd()
	{
		return _0024Qfb._0024ltd();
	}

	public JiuruCompanionEnterInfo _0024Ltd(int _1)
	{
		return _0024Qfb._0024Ltd(_1);
	}

	public void _0024zjB(int _1, int _1)
	{
		_0024rfb._0024VYd(_1, _1);
	}

	public void _0024ZjB(int _1, int _1, int _1)
	{
		_0024rfb._0024wYd(_1, _1, _1);
	}

	public void _0024aJB(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1)
	{
		_0024rfb._0024WYd(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024AJB(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1)
	{
		_0024rfb._0024xYd(_1, _1, _1, _1, _1);
	}

	public void _0024bJB(int _1)
	{
		_0024rfb._0024XYd(_1);
	}

	public void _0024BJB(int _1, int _1, int _1)
	{
		_0024rfb._0024yYd(_1, _1, _1);
	}

	public ConfigDataWuDaoCupLevelInfo _0024cJB(int _1, int _1)
	{
		return _0024rfb._0024YYd(_1, _1);
	}

	public int _0024CJB(int _1, int _1)
	{
		return _0024rfb._0024zYd(_1, _1);
	}

	public HashSet<int> _0024dJB(int _1, int _1)
	{
		return _0024rfb._0024ZYd(_1, _1);
	}

	public int _0024DJB(int _1)
	{
		return _0024rfb._0024azd(_1);
	}

	public HashSet<int> _0024eJB(int _1)
	{
		return _0024rfb._0024Azd(_1);
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024EJB()
	{
		return _0024rfb._0024bzd();
	}

	public IEnumerable<ULRBoxInfo> _0024gYd()
	{
		return _0024Rfb._0024gYd();
	}

	public bool _0024GYd(int _1, int _1)
	{
		return _0024Rfb._0024GYd(_1, _1);
	}

	public bool _0024hYd(int _1)
	{
		return _0024Rfb._0024hYd(_1);
	}

	public int _0024HYd(int _1)
	{
		return _0024Rfb._0024HYd(_1);
	}

	public bool _0024ERd(int _1, int _1)
	{
		return _0024sfb._0024ERd(_1, _1);
	}

	public void _0024vQd(int _1, bool _1, int _1)
	{
		_0024Sfb._0024vQd(_1, _1, _1);
	}

	public void _0024VQd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024Sfb._0024VQd(_1, _1, _1, _1, _1);
	}

	public void _0024wQd(int _1)
	{
		_0024Sfb._0024wQd(_1);
	}

	public EightDiagramFightRecord _0024WQd(int _1)
	{
		return _0024Sfb._0024WQd(_1);
	}

	public EightDiagramRewardInfo _0024xQd(int _1)
	{
		return _0024Sfb._0024xQd(_1);
	}

	public IEnumerable<int> _0024XQd(int _1)
	{
		return _0024Sfb._0024XQd(_1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024yQd(int _1)
	{
		return _0024Sfb._0024yQd(_1);
	}

	public void _0024fod(int _1, int _1, List<BagItem> _1)
	{
		_0024tfb._0024fod(_1, _1, _1);
	}

	public void _0024Fod(int _1, int _1)
	{
		_0024tfb._0024Fod(_1, _1);
	}

	public void _0024god(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_0024tfb._0024god(_1, _1, _1, out _1);
	}

	public AbyssReappearLevelInfo _0024God(int _1)
	{
		return _0024tfb._0024God(_1);
	}

	public void _0024Xqd(int _1)
	{
		_0024Tfb._0024Xqd(_1);
	}

	public void _0024yqd(int _1, List<int> _1)
	{
		_0024Tfb._0024yqd(_1, _1);
	}

	public void _0024Yqd(int _1, int _1)
	{
		_0024Tfb._0024Yqd(_1, _1);
	}

	public void _0024zqd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		_0024Tfb._0024zqd(_1, _1, _1, _1);
	}

	public void _0024Zqd(int _1, List<BagItem> _1)
	{
		_0024Tfb._0024Zqd(_1, _1);
	}

	public int _0024aQd(int _1)
	{
		return _0024Tfb._0024aQd(_1);
	}

	public bool _0024AQd(int _1, out int _1)
	{
		return _0024Tfb._0024AQd(_1, out _1);
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024bQd(int _1)
	{
		return _0024Tfb._0024bQd(_1);
	}

	public bool _0024BQd(int _1, out int _1)
	{
		return _0024Tfb._0024BQd(_1, out _1);
	}

	public int _0024cQd(int _1)
	{
		return _0024Tfb._0024cQd(_1);
	}

	public bool _0024CQd(int _1, int _1)
	{
		return _0024Tfb._0024CQd(_1, _1);
	}

	public int _0024dQd(int _1, int _1)
	{
		return _0024Tfb._0024dQd(_1, _1);
	}

	public FengShenRoundInfo _0024fRd()
	{
		return _0024ufb._0024fRd();
	}

	public IStaticActor _0024FRd(int _1, int _1, int _1)
	{
		return _0024ufb._0024FRd(_1, _1, _1);
	}

	public int _0024gRd(int _1)
	{
		return _0024ufb._0024gRd(_1);
	}

	public void _0024GRd(int _1, int _1)
	{
		_0024ufb._0024GRd(_1, _1);
	}

	public void _0024hRd(out FengShenFinalStatisticsInfo _1)
	{
		_0024ufb._0024hRd(out _1);
	}

	public void _0024HRd(int _1)
	{
		_0024ufb._0024HRd(_1);
	}

	public void _0024iRd(int _1, int _1, bool _1)
	{
		_0024ufb._0024iRd(_1, _1, _1);
	}

	public void _0024IRd(int _1, int _1, bool _1)
	{
		_0024ufb._0024IRd(_1, _1, _1);
	}

	public void _0024jRd(int _1)
	{
		_0024ufb._0024jRd(_1);
	}

	public void _0024JRd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1)
	{
		_0024ufb._0024JRd(_1, _1);
	}

	public void _0024kRd(List<int> _1)
	{
		_0024ufb._0024kRd(_1);
	}

	public void _0024KRd(int _1)
	{
		_0024ufb._0024KRd(_1);
	}

	public void _0024lRd(int _1, bool _1, out FengShenFinalStatisticsInfo _1)
	{
		_0024ufb._0024lRd(_1, _1, out _1);
	}

	public void _0024LRd(FengShenTrainingInfo _1)
	{
		_0024ufb._0024LRd(_1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024mRd(FengShenTrainingInfo _1, List<int> _1)
	{
		return _0024ufb._0024mRd(_1, _1);
	}

	public FengShenTrainingEffectMultipleResultInfo _0024MRd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _0024ufb._0024MRd(_1, _1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024NRd(int _1)
	{
		return _0024ufb._0024NRd(_1);
	}

	public void _0024nRd(FengShenTrainingInfo _1)
	{
		_0024ufb._0024nRd(_1);
	}

	public int _0024zSd(int _1)
	{
		return _0024vfb._0024zSd(_1);
	}

	public HotSpringRoleInfo _0024ZSd(int _1)
	{
		return _0024vfb._0024ZSd(_1);
	}

	public int _0024atd()
	{
		return _0024vfb._0024atd();
	}

	public int _0024Atd()
	{
		return _0024vfb._0024Atd();
	}

	public IEnumerable<int> _0024btd()
	{
		return _0024vfb._0024btd();
	}

	public void _0024Btd(int _1, int _1, List<int> _1)
	{
		_0024vfb._0024Btd(_1, _1, _1);
	}

	public void _0024ctd(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024vfb._0024ctd(_1, _1);
	}

	public void _0024Ctd()
	{
		_0024vfb._0024Ctd();
	}

	public void _0024dtd(int _1, int _1, List<BagItem> _1)
	{
		_0024vfb._0024dtd(_1, _1, _1);
	}

	public void _0024Dtd(List<HotSpringBroadcastInfo> _1)
	{
		_0024vfb._0024Dtd(_1);
	}

	public bool _0024etd()
	{
		return _0024vfb._0024etd();
	}

	public HotSpringBroadcastInfo _0024Etd()
	{
		return _0024vfb._0024Etd();
	}

	public bool _0024FQd(int _1)
	{
		return _0024Ufb._0024FQd(_1);
	}

	public int _0024gQd()
	{
		return _0024Ufb._0024gQd();
	}

	public void _0024tvd(WishJewelrySelectResultInfo _1)
	{
		_0024Vfb._0024tvd(_1);
	}

	public void _0024Tvd(int _1, int _1, int _1)
	{
		_0024Vfb._0024Tvd(_1, _1, _1);
	}

	public void _0024uvd(ulong _1, List<BagItem> _1)
	{
		_0024Vfb._0024uvd(_1, _1);
	}

	public void _0024msd(int _1, int _1, int _1, List<BagItem> _1)
	{
		_0024wfb._0024msd(_1, _1, _1, _1);
	}

	public void _0024Msd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024wfb._0024Msd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024nsd(int _1, int _1, int _1)
	{
		_0024wfb._0024nsd(_1, _1, _1);
	}

	public void _0024Nsd(int _1, int _1, int _1, List<BagItem> _1)
	{
		_0024wfb._0024Nsd(_1, _1, _1, _1);
	}

	public void _0024osd(int _1, int _1, List<BagItem> _1)
	{
		_0024wfb._0024osd(_1, _1, _1);
	}

	public void _0024Osd(int _1, int _1)
	{
		_0024wfb._0024Osd(_1, _1);
	}

	public void _0024psd(int _1, int _1, int _1)
	{
		_0024wfb._0024psd(_1, _1, _1);
	}

	public void _0024Psd(int _1, int _1)
	{
		_0024wfb._0024Psd(_1, _1);
	}

	public void _0024qsd(int _1, int _1)
	{
		_0024wfb._0024qsd(_1, _1);
	}

	public void _0024Qsd(int _1, int _1, int _1, bool _1)
	{
		_0024wfb._0024Qsd(_1, _1, _1, _1);
	}

	public void _0024rsd(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		_0024wfb._0024rsd(_1, _1, _1, _1, _1);
	}

	public void _0024Rsd(int _1, int _1, List<int> _1)
	{
		_0024wfb._0024Rsd(_1, _1, _1);
	}

	public void _0024ssd(int _1, List<BagItem> _1)
	{
		_0024wfb._0024ssd(_1, _1);
	}

	public void _0024Ssd(int _1, int _1)
	{
		_0024wfb._0024Ssd(_1, _1);
	}

	public GDTribulationEntryInfo _0024tsd(int _1)
	{
		return _0024wfb._0024tsd(_1);
	}

	public GDTribulationEntryInfo _0024usd(int _1)
	{
		return _0024wfb._0024usd(_1);
	}

	public GDTribulationLevelInfo _0024Usd(int _1, int _1)
	{
		return _0024wfb._0024Usd(_1, _1);
	}

	public int _0024vsd()
	{
		return _0024wfb._0024vsd();
	}

	public int _0024Vsd()
	{
		return _0024wfb._0024Vsd();
	}

	public int _0024wsd()
	{
		return _0024wfb._0024wsd();
	}

	public GDTribulationEntryInfo _0024Tsd()
	{
		return _0024wfb._0024Tsd();
	}

	public bool _0024Wsd(int _1, out int _1, out int _1, out Dictionary<int, int> _1)
	{
		return _0024wfb._0024Wsd(_1, out _1, out _1, out _1);
	}

	public int _0024Ysd(GDTribulationEntryInfo _1, GDTribulationFabaoStrengthType _1)
	{
		return _0024wfb._0024Ysd(_1, _1);
	}

	public void _0024xsd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1)
	{
		_0024wfb._0024xsd(_1, _1);
	}

	public bool _0024Xsd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1)
	{
		return _0024wfb._0024Xsd(_1, out _1, out _1);
	}

	public bool _0024ysd(int _1)
	{
		return _0024wfb._0024ysd(_1);
	}

	public void _0024tUd(int _1, int _1)
	{
		_0024Wfb._0024tUd(_1, _1);
	}

	public void _0024TUd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Wfb._0024TUd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024uUd(int _1, int _1)
	{
		_0024Wfb._0024uUd(_1, _1);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024UUd()
	{
		return _0024Wfb._0024UUd();
	}

	public IEnumerable<int> _0024vUd()
	{
		return _0024Wfb._0024vUd();
	}

	public int _0024VUd()
	{
		return _0024Wfb._0024VUd();
	}

	public int _0024wUd()
	{
		return _0024Wfb._0024wUd();
	}

	public int _0024WUd()
	{
		return _0024Wfb._0024WUd();
	}

	public void _0024bPd(int _1, int _1, int _1)
	{
		_0024xfb._0024bPd(_1, _1, _1);
	}

	public void _0024BPd(int _1, int _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024xfb._0024BPd(_1, _1, _1, _1, _1);
	}

	public void _0024upd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1)
	{
		_0024Xfb._0024upd(_1, _1);
	}

	public void _0024Upd(List<CharSimplestInfo> _1)
	{
		_0024Xfb._0024Upd(_1);
	}

	public void _0024vpd(int _1, bool _1, BotGameBottedInfo _1)
	{
		_0024Xfb._0024vpd(_1, _1, _1);
	}

	public void _0024Vpd(int _1, List<BagItem> _1)
	{
		_0024Xfb._0024Vpd(_1, _1);
	}

	public void _0024wpd()
	{
		_0024Xfb._0024wpd();
	}

	public void _0024Wpd(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Xfb._0024Wpd(_1, _1, _1, _1);
	}

	public void _0024xpd(int _1, List<BagItem> _1)
	{
		_0024Xfb._0024xpd(_1, _1);
	}

	public int _0024Xpd()
	{
		return _0024Xfb._0024Xpd();
	}

	public void _0024ypd(int _1, List<BagItem> _1)
	{
		_0024Xfb._0024ypd(_1, _1);
	}

	public void _0024Ypd()
	{
		_0024Xfb._0024Ypd();
	}

	public void _0024zpd(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Xfb._0024zpd(_1, _1, _1);
	}

	public void _0024Gtd(int _1, int _1, List<int> _1, int _1)
	{
		_0024Yfb._0024Gtd(_1, _1, _1, _1);
	}

	public void _0024htd(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Yfb._0024htd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024ePd(int _1, List<int> _1, Dictionary<int, int> _1, CelebrityStoryEventInfo _1)
	{
		_0024zfb._0024ePd(_1, _1, _1, _1);
	}

	public void _0024EPd(int _1)
	{
		_0024zfb._0024EPd(_1);
	}

	public void _0024fPd(int _1, CelebrityStoryEventInfo _1)
	{
		_0024zfb._0024fPd(_1, _1);
	}

	public Dictionary<int, int> _0024FPd(int _1)
	{
		return _0024zfb._0024FPd(_1);
	}

	public List<StorySummarySpecialItemInfo> _0024mXd(int _1)
	{
		return _0024Zfb._0024mXd(_1);
	}

	public void _0024MXd(int _1, out int _1, out int _1)
	{
		_0024Zfb._0024MXd(_1, out _1, out _1);
	}

	public int _0024NXd(int _1)
	{
		return _0024Zfb._0024NXd(_1);
	}

	public void _0024nXd(int _1, int _1)
	{
		_0024Zfb._0024nXd(_1, _1);
	}

	public void _0024hTd(GameFunctionType _1)
	{
		_0024aFb._0024hTd(_1);
	}

	public void _0024HTd()
	{
		_0024aFb._0024HTd();
	}

	public void _0024Pwd(int _1, IEnumerable<int> _1)
	{
		_0024bFb._0024Pwd(_1, _1);
	}

	public void _0024fJB(int _1, int _1, int _1)
	{
		_0024bFb._0024qwd(_1, _1, _1);
	}

	private void _0024FAD(int _1, int _1, int _1)
	{
		_0024fJB(_1, _1, _1);
	}

	void IGamePlayerSixXuanXu._0024qwd(int _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FAD
		this._0024FAD(_1, _1, _1);
	}

	public void _0024Qwd(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024bFb._0024Qwd(_1, _1, _1);
	}

	public void _0024rwd(int _1, int _1)
	{
		_0024bFb._0024rwd(_1, _1);
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024Rwd()
	{
		return _0024bFb._0024Rwd();
	}

	public int _0024sXd()
	{
		return _0024BFb._0024sXd();
	}

	public void _0024SXd(int _1, int _1, int _1)
	{
		_0024BFb._0024SXd(_1, _1, _1);
	}

	public void _0024tXd(TaiWuXiShuaiCaptureStartResult _1)
	{
		_0024BFb._0024tXd(_1);
	}

	public void _0024TXd(int _1, TaiWuXiShuaiCaptureToolUseResult _1)
	{
		_0024BFb._0024TXd(_1, _1);
	}

	public void _0024uXd(int _1, TaiWuXiShuaiCaptureCommitResult _1)
	{
		_0024BFb._0024uXd(_1, _1);
	}

	public void _0024UXd(int _1)
	{
		_0024BFb._0024UXd(_1);
	}

	public void _0024vXd(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1)
	{
		_0024BFb._0024vXd(_1, _1, _1);
	}

	public void _0024VXd(int _1, IEnumerable<BagItem> _1)
	{
		_0024BFb._0024VXd(_1, _1);
	}

	public void _0024wXd(int _1, IEnumerable<long> _1)
	{
		_0024BFb._0024wXd(_1, _1);
	}

	public void _0024WXd(TaiWuXiShuaiIdentifyResult _1)
	{
		_0024BFb._0024WXd(_1);
	}

	public void _0024xXd(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024BFb._0024xXd(_1, _1, _1);
	}

	public void _0024XXd(int _1, int _1, bool _1, IEnumerable<BagItem> _1)
	{
		_0024BFb._0024XXd(_1, _1, _1, _1);
	}

	public void _0024yXd(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024BFb._0024yXd(_1, _1, _1);
	}

	public void _0024mwd(int _1, SimulationGameOperateInfo _1)
	{
		_0024AFb._0024mwd(_1, _1);
	}

	public void _0024Mwd(int _1, int _1, List<int> _1, bool _1)
	{
		_0024AFb._0024Mwd(_1, _1, _1, _1);
	}

	public void _0024nwd(int _1, int _1)
	{
		_0024AFb._0024nwd(_1, _1);
	}

	public void _0024Nwd(int _1, int _1, int _1)
	{
		_0024AFb._0024Nwd(_1, _1, _1);
	}

	public void _0024owd(int _1, int _1)
	{
		_0024AFb._0024owd(_1, _1);
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024Owd(int _1)
	{
		return _0024AFb._0024Owd(_1);
	}

	public void _0024pwd(int _1, List<int> _1, out Dictionary<int, int> _1)
	{
		_0024AFb._0024pwd(_1, _1, out _1);
	}
}
