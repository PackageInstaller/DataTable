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
	private GamePlayerCompBasicCtx _0024vgb;

	private GamePlayerCompEventDispatcher _0024Vgb;

	private GamePlayerCompWorldMap _0024wgb;

	private GamePlayerCompEventPipe _0024Wgb;

	private GamePlayerCompCharacter _0024xgb;

	private GamePlayerCompBag _0024Xgb;

	private GamePlayerCompUseItem _0024ygb;

	private GamePlayerCompGMCmd _0024Ygb;

	private GamePlayerCompBattle _0024zgb;

	private GamePlayerCompRift _0024Zgb;

	private GamePlayerCompSelectCard _0024aGb;

	private GamePlayerCompMail _0024AGb;

	private GamePlayerCompChat _0024bGb;

	private GamePlayerCompFriend _0024BGb;

	private GamePlayerCompDelegateMission _0024cGb;

	private GamePlayerCompPrestige _0024CGb;

	private GamePlayerCompEveryDaySign _0024dGb;

	private GamePlayerCompArena _0024DGb;

	private GamePlayerCompPeakArena _0024eGb;

	private GamePlayerCompPush _0024EGb;

	private GamePlayerCompMission _0024fGb;

	private GamePlayerCompDataStatistics _0024FGb;

	private IGamePlayerCompFixedStore _0024gGb;

	private IGamePlayerCompRandomStore _0024GGb;

	private IGamePlayerCompSecretsDailyCopy _0024hGb;

	private IGamePlayerCompCompose _0024HGb;

	private IGamePlayerCompFuncOpen _0024iGb;

	private IGamePlayerCompSummary _0024IGb;

	private IGamePlayerCompTeam _0024jGb;

	private IGamePlayerCompSurvey _0024JGb;

	private IGamePlayerCompCampsite _0024kGb;

	private IGamePlayerCompCondition _0024KGb;

	private IGamePlayerRedPoint _0024lGb;

	private IGamePlayerCompDanmaku _0024LGb;

	private IGamePlayerCompGuild _0024mGb;

	private IGamePlayerCompRankingList _0024MGb;

	private IGamePlayerCompComment _0024nGb;

	private IGamePlayerCliqueManual _0024NGb;

	private IGamePlayerCompMountain _0024oGb;

	private IGamePlayerCompShrine _0024OGb;

	private IGamePlayerCompHalloween _0024pGb;

	private IGamePlayerCompOperationalActivity _0024PGb;

	private IGamePlayerCompShareBook _0024qGb;

	private IGamePlayerCompMessageNotification _0024QGb;

	private IGamePlayerCompClientFuncEntry _0024rGb;

	private IGamePlayerCompCharSimpleInfo _0024RGb;

	private IGamePlayerCompResource _0024sGb;

	private IGamePlayerCompGiftStore _0024SGb;

	private IGamePlayerCompRechargeStore _0024tGb;

	private IGamePlayerCompUnrealSea _0024TGb;

	private IGamePlayerCompFuncLock _0024uGb;

	private IGamePlayerCompMotseTheory _0024UGb;

	private IGamePlayerCompExchangeStore _0024vGb;

	private IGamePlayerCompChasm _0024VGb;

	private IGamePlayerCompOldRegion _0024wGb;

	private IGamePlayerCompBuddha _0024WGb;

	private IGamePlayerCompSoulPlan _0024xGb;

	private IGamePlayerCompActivityCamp _0024XGb;

	private IGamePlayerCompShilipoGame _0024yGb;

	private IGamePlayerCompBossChallenge _0024YGb;

	private IGamePlayerCompBattlePass _0024zGb;

	private IGamePlayerCompDice _0024ZGb;

	private IGamePlayerClimbTower _0024ahb;

	private IGamePlayerJiuruTower _0024Ahb;

	private IGamePlayerCompFund _0024bhb;

	private IGamePlayerGuildBattle _0024Bhb;

	private IGamePlayerCompHome _0024chb;

	private IGamePlayerCompBaoQingTian _0024Chb;

	private IGamePlayerCompBossChallengeEx _0024dhb;

	private IGamePlayerCompCliqueChallenge _0024Dhb;

	private IGamePlayerCompAbysslChallenge _0024ehb;

	private IGamePlayerCompRaffle _0024Ehb;

	private IGamePlayerCompSwordCompetition _0024fhb;

	private IGamePlayerCompJewelryPlan _0024Fhb;

	private IGamePlayerCompTianDiZhanJi _0024ghb;

	private IGamePlayerCompTianDiJourney _0024Ghb;

	private IGamePlayerCompTearlessGate _0024hhb;

	private IGamePlayerCompDunHuangMural _0024Hhb;

	private IGamePlayerCompFish _0024ihb;

	private IGamePlayerCompFaBao _0024Ihb;

	private IGamePlayerCompYunShan _0024jhb;

	private IGamePlayerCompBackFlow _0024Jhb;

	private IGamePlayerCompProgressReward _0024khb;

	private IGamePlayerCompCustomizedCharacter _0024Khb;

	private IGamePlayerCompSelfBuildSect _0024lhb;

	private IGamePlayerCompPreviewLevel _0024Lhb;

	private IGamePlayerCompSouShen _0024mhb;

	private IGamePlayerCompAppoint _0024Mhb;

	private IGamePlayerCompXiyou _0024nhb;

	private IGamePlayerCompEquipSeparator _0024Nhb;

	private IGamePlayerCompStarShift _0024ohb;

	private IGamePlayerCompRiftReview _0024Ohb;

	private IGamePlayerCompJiuruCompanion _0024phb;

	private IGamePlayerCompWuDaoCup _0024Phb;

	private IGamePlayerCompULRBox _0024Qhb;

	private IGamePlayerCompFaBaoChallenge _0024rhb;

	private IGamePlayerCompEightDiagram _0024Rhb;

	private IGamePlayerCompAbyssReappear _0024shb;

	private IGamePlayerCompCloudGallery _0024Shb;

	private IGamePlayerCompFengShen _0024thb;

	private IGamePlayerCompCrossword _0024Thb;

	private IGamePlayerCompHotSpring _0024uhb;

	private IGamePlayerCompSelectWishJewelry _0024Uhb;

	private IGamePlayerCompGDTribulation _0024vhb;

	private IGamePlayerCompRelicBattle _0024Vhb;

	private IGamePlayerCompCTriditionalStyle _0024whb;

	private IGamePlayerCompBotGame _0024Whb;

	private IGamePlayerCompVote _0024xhb;

	private IGamePlayerCompJiuRuPro _0024Xhb;

	private IGamePlayerCompCelebrityStory _0024yhb;

	private IGamePlayerCompStorySummary _0024Yhb;

	private IGamePlayerCompOldWorldClassic _0024zhb;

	private IGamePlayerCompSimulationGame _0024Zhb;

	private IGamePlayerCompSixXuanXu _0024aHb;

	private IGamePlayerCompTaiWuXiShuai _0024AHb;

	private DateTime _0024bHb;

	public List<ArenaTopRankUserSummary> ArenaTopRankPlayers => _0024DGb.ArenaTopRankPlayers;

	public GamePlayer(IDataContainerProvider _1, IGamePlayerContextEnv _1)
		: base(_1, _1)
	{
	}

	protected override void _0024zfD()
	{
		_0024Xgb = _0024bXB<GamePlayerCompBag>();
		_0024Wgb = _0024bXB<GamePlayerCompEventPipe>();
		_0024vgb = _0024bXB<GamePlayerCompBasicCtx>();
		_0024Vgb = _0024bXB<GamePlayerCompEventDispatcher>();
		_0024wgb = _0024bXB<GamePlayerCompWorldMap>();
		_0024xgb = _0024bXB<GamePlayerCompCharacter>();
		_0024ygb = _0024bXB<GamePlayerCompUseItem>();
		_0024Ygb = _0024bXB<GamePlayerCompGMCmd>();
		_0024zgb = _0024bXB<GamePlayerCompBattle>();
		_0024Zgb = _0024bXB<GamePlayerCompRift>();
		_0024aGb = _0024bXB<GamePlayerCompSelectCard>();
		_0024AGb = _0024bXB<GamePlayerCompMail>();
		_0024bGb = _0024bXB<GamePlayerCompChat>();
		_0024BGb = _0024bXB<GamePlayerCompFriend>();
		_0024cGb = _0024bXB<GamePlayerCompDelegateMission>();
		_0024CGb = _0024bXB<GamePlayerCompPrestige>();
		_0024dGb = _0024bXB<GamePlayerCompEveryDaySign>();
		_0024EGb = _0024bXB<GamePlayerCompPush>();
		_0024DGb = _0024bXB<GamePlayerCompArena>();
		_0024eGb = _0024bXB<GamePlayerCompPeakArena>();
		_0024fGb = _0024bXB<GamePlayerCompMission>();
		_0024FGb = _0024bXB<GamePlayerCompDataStatistics>();
		_0024gGb = _0024bXB<GamePlayerCompFixedStore>();
		_0024GGb = _0024bXB<GamePlayerCompRandomStore>();
		_0024hGb = _0024bXB<GamePlayerCompSecretsDailyCopy>();
		_0024HGb = _0024bXB<GamePlayerCompCompose>();
		_0024iGb = _0024bXB<GamePlayerCompFuncOpen>();
		_0024IGb = _0024bXB<GamePlayerCompSummary>();
		_0024jGb = _0024bXB<GamePlayerCompTeam>();
		_0024JGb = _0024bXB<GamePlayerCompSurvey>();
		_0024KGb = _0024bXB<GamePlayerCompCondition>();
		_0024kGb = _0024bXB<GamePlayerCompCampsite>();
		_0024lGb = _0024bXB<GamePlayerCompRedPoint>();
		_0024LGb = _0024bXB<GamePlayerCompDanmaku>();
		_0024mGb = _0024bXB<GamePlayerCompGuild>();
		_0024MGb = _0024bXB<GamePlayerCompRankingList>();
		_0024nGb = _0024bXB<GamePlayerCompComment>();
		_0024NGb = _0024bXB<GamePlayerCompCliqueManual>();
		_0024oGb = _0024bXB<GamePlayerCompMountain>();
		_0024OGb = _0024bXB<GamePlayerCompShrine>();
		_0024pGb = _0024bXB<GamePlayerCompHalloween>();
		_0024PGb = _0024bXB<GamePlayerCompOperationalActivity>();
		_0024qGb = _0024bXB<GamePlayerCompShareBook>();
		_0024QGb = _0024bXB<GamePlayerCompMessageNotification>();
		_0024rGb = _0024bXB<GamePlayerCompClientFuncEntry>();
		_0024RGb = _0024bXB<GamePlayerCompCharSimpleInfo>();
		_0024sGb = _0024bXB<GamePlayerCompResource>();
		_0024SGb = _0024bXB<GamePlayerCompGiftStore>();
		_0024tGb = _0024bXB<GamePlayerCompRechargeStore>();
		_0024khb = _0024bXB<GamePlayerCompProgressReward>();
		_0024TGb = _0024bXB<GamePlayerCompUnrealSea>();
		_0024uGb = _0024bXB<GamePlayerCompFuncLock>();
		_0024UGb = _0024bXB<GamePlayerCompMotseTheory>();
		_0024vGb = _0024bXB<GamePlayerCompExchangeStore>();
		_0024VGb = _0024bXB<GamePlayerCompChasm>();
		_0024wGb = _0024bXB<GamePlayerCompOldRegion>();
		_0024WGb = _0024bXB<GamePlayerCompBuddha>();
		_0024xGb = _0024bXB<GamePlayerCompSoulPlan>();
		_0024XGb = _0024bXB<GamePlayerCompActivityCamp>();
		_0024yGb = _0024bXB<GamePlayerCompShilipoGame>();
		_0024YGb = _0024bXB<GamePlayerCompBossChallenge>();
		_0024zGb = _0024bXB<GamePlayerCompBattlePass>();
		_0024ZGb = _0024bXB<GamePlayerCompDice>();
		_0024ahb = _0024bXB<GamePlayerCompClimbTower>();
		_0024Ahb = _0024bXB<GamePlayerCompJiuruTower>();
		_0024bhb = _0024bXB<GamePlayerCompFund>();
		_0024Bhb = _0024bXB<GamePlayerCompGuildBattle>();
		_0024chb = _0024bXB<GamePlayerCompHome>();
		_0024Chb = _0024bXB<GamePlayerCompBaoQingTian>();
		_0024dhb = _0024bXB<GamePlayerCompBossChallengeEx>();
		_0024Dhb = _0024bXB<GamePlayerCompCliqueChallenge>();
		_0024ehb = _0024bXB<GamePlayerCompAbysslChallenge>();
		_0024Ehb = _0024bXB<GamePlayerCompRaffle>();
		_0024fhb = _0024bXB<GamePlayerCompSwordCompetition>();
		_0024Fhb = _0024bXB<GamePlayerCompJewelryPlan>();
		_0024ghb = _0024bXB<GamePlayerCompTianDiZhanJi>();
		_0024Ghb = _0024bXB<GamePlayerCompTianDiJourney>();
		_0024hhb = _0024bXB<GamePlayerCompTearlessGate>();
		_0024Hhb = _0024bXB<GamePlayerCompDunHuangMural>();
		_0024ihb = _0024bXB<GamePlayerCompFish>();
		_0024Ihb = _0024bXB<GamePlayerCompFaBao>();
		_0024jhb = _0024bXB<GamePlayerCompYunShan>();
		_0024Jhb = _0024bXB<GamePlayerCompBackFlow>();
		_0024Khb = _0024bXB<GamePlayerCompCustomizedCharacter>();
		_0024lhb = _0024bXB<GamePlayerCompSelfBuildSect>();
		_0024Lhb = _0024bXB<GamePlayerCompPreviewLevel>();
		_0024mhb = _0024bXB<GamePlayerCompSouShen>();
		_0024Mhb = _0024bXB<GamePlayerCompAppoint>();
		_0024nhb = _0024bXB<GamePlayerCompXiyou>();
		_0024Nhb = _0024bXB<GamePlayerCompEquipSeparator>();
		_0024ohb = _0024bXB<GamePlayerCompStarShift>();
		_0024Ohb = _0024bXB<GamePlayerCompRiftReview>();
		_0024phb = _0024bXB<GamePlayerCompJiuruCompanion>();
		_0024Phb = _0024bXB<GamePlayerCompWuDaoCup>();
		_0024Qhb = _0024bXB<GamePlayerCompULRBox>();
		_0024rhb = _0024bXB<GamePlayerCompFaBaoChallenge>();
		_0024Rhb = _0024bXB<GamePlayerCompEightDiagram>();
		_0024shb = _0024bXB<GamePlayerCompAbyssReappear>();
		_0024Shb = _0024bXB<GamePlayerCompCloudGallery>();
		_0024thb = _0024bXB<GamePlayerCompFengShen>();
		_0024Thb = _0024bXB<GamePlayerCompCrossword>();
		_0024uhb = _0024bXB<GamePlayerCompHotSpring>();
		_0024Uhb = _0024bXB<GamePlayerCompSelectWishJewelry>();
		_0024vhb = _0024bXB<GamePlayerCompGDTribulation>();
		_0024Vhb = _0024bXB<GamePlayerCompRelicBattle>();
		_0024whb = _0024bXB<GamePlayerCompCTriditionalStyle>();
		_0024Whb = _0024bXB<GamePlayerCompBotGame>();
		_0024xhb = _0024bXB<GamePlayerCompVote>();
		_0024Xhb = _0024bXB<GamePlayerCompJiuRuPro>();
		_0024yhb = _0024bXB<GamePlayerCompCelebrityStory>();
		_0024Yhb = _0024bXB<GamePlayerCompStorySummary>();
		_0024zhb = _0024bXB<GamePlayerCompOldWorldClassic>();
		_0024Zhb = _0024bXB<GamePlayerCompSimulationGame>();
		_0024aHb = _0024bXB<GamePlayerCompSixXuanXu>();
		_0024AHb = _0024bXB<GamePlayerCompTaiWuXiShuai>();
	}

	protected override void _0024ZfD()
	{
		base._0024ZfD();
		_0024bHb = _0024NTd();
	}

	public void _0024VkB(uint _1)
	{
		if (!(_0024NTd() >= _0024bHb))
		{
			return;
		}
		int num = 5000;
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024DUd((uint)num);
		}
		_0024bHb = _0024bHb.AddMilliseconds(num);
	}

	public int _0024wkB()
	{
		return _0024vgb._0024uiD();
	}

	public int _0024WkB()
	{
		return _0024vgb._0024viD();
	}

	public void _0024lTd(string _1, bool _1)
	{
		((IGamePlayerBasicCtx)_0024vgb)._0024lTd(_1, _1);
	}

	public void _0024LTd(int _1)
	{
		((IGamePlayerBasicCtx)_0024vgb)._0024LTd(_1);
	}

	public void _0024mTd(int _1, int _1, DateTime _1, bool _1)
	{
		_0024vgb._0024mTd(_1, _1, _1, _1);
	}

	public void _0024MTd(CurrencyType _1, long _1)
	{
		_0024vgb._0024MTd(_1, _1);
	}

	public WayPointInfo _0024jDD()
	{
		return _0024wgb._0024jDD();
	}

	public WayPointInfo _0024JDD(int _1)
	{
		return _0024wgb._0024JDD(_1);
	}

	public int _0024kDD()
	{
		return _0024wgb._0024kDD();
	}

	public int _0024KDD()
	{
		return _0024wgb._0024KDD();
	}

	public int _0024lDD(int _1)
	{
		return _0024wgb._0024lDD(_1);
	}

	public int _0024LDD()
	{
		return _0024wgb._0024LDD();
	}

	public int _0024mDD(int _1)
	{
		return _0024wgb._0024mDD(_1);
	}

	public void _0024MDD(ref int _1)
	{
		_0024wgb._0024MDD(ref _1);
	}

	public void _0024nDD(int _1, int _1, int _1)
	{
		_0024wgb._0024nDD(_1, _1, _1);
	}

	public void _0024NDD(int _1, int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		_0024wgb._0024NDD(_1, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024oDD(IDictionary<int, int> _1)
	{
		_0024wgb._0024oDD(_1);
	}

	public List<RandomEvent> _0024ODD()
	{
		return _0024wgb._0024ODD();
	}

	public RandomEvent _0024pDD(int _1, int _1)
	{
		return _0024wgb._0024pDD(_1, _1);
	}

	public List<KeyValuePair<int, int>> _0024PDD(int _1)
	{
		return _0024wgb._0024PDD(_1);
	}

	public bool _0024qDD(int _1)
	{
		return _0024wgb._0024qDD(_1);
	}

	public bool _0024QDD(int _1)
	{
		return _0024wgb._0024QDD(_1);
	}

	public int _0024rDD(int _1)
	{
		return _0024wgb._0024rDD(_1);
	}

	public void _0024RDD(int _1, int _1, int _1)
	{
		_0024wgb._0024RDD(_1, _1, _1);
	}

	public bool _0024sDD()
	{
		return _0024wgb._0024sDD();
	}

	public override int _0024aFD()
	{
		return _0024zwd().Count;
	}

	public override void _0024MJd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		base._0024MJd(_1, _1, _1, _1, _1);
		_0024lWd(_1, _1);
	}

	public void _0024xkB(CharacterInfo _1)
	{
		_0024xgb._0024YmD(_1, GameFunctionType.GameFunctionType_None);
	}

	public int _0024kud(int _1)
	{
		return _0024xgb._0024kud(_1);
	}

	public bool _0024Kud(int _1)
	{
		return _0024xgb._0024Kud(_1);
	}

	public int _0024lud(int _1)
	{
		return _0024xgb._0024lud(_1);
	}

	public void _0024Lud(int _1, List<BagItem> _1)
	{
		_0024xgb._0024Lud(_1, _1);
	}

	public bool _0024qud(int _1, int _1, List<BagItem> _1, out int _1)
	{
		return _0024xgb._0024qud(_1, _1, _1, out _1);
	}

	public bool _0024Qud(int _1, List<int> _1, List<BagItem> _1, out int _1)
	{
		return _0024xgb._0024Qud(_1, _1, _1, out _1);
	}

	public void _0024rud(int _1, int _1, List<BagItem> _1)
	{
		_0024xgb._0024rud(_1, _1, _1);
	}

	public void _0024Vud(int _1, List<BagItem> _1)
	{
		_0024xgb._0024Vud(_1, _1);
	}

	public bool _0024Mud(int _1, int _1, int _1, IEnumerable<BagItem> _1, int _1, int _1)
	{
		return _0024xgb._0024Mud(_1, _1, _1, _1, _1, _1);
	}

	public void _0024nud(int _1, int _1, int _1)
	{
		_0024xgb._0024nud(_1, _1, _1);
	}

	public void _0024Nud(int _1, int _1, int _1, int _1, int _1, int _1, int _1)
	{
		_0024xgb._0024Nud(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024oud(int _1, int _1)
	{
		_0024xgb._0024oud(_1, _1);
	}

	public void _0024Oud(int _1, int _1, int _1)
	{
		_0024xgb._0024Oud(_1, _1, _1);
	}

	public void _0024pud(int _1, int _1)
	{
		_0024xgb._0024pud(_1, _1);
	}

	public IEnumerable<ConfigDataDivineWeaponEnhanceUnitLevelInfo> _0024Pud(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024xgb._0024Pud(_1, _1, _1, _1);
	}

	public bool _0024Tud(int _1, int _1)
	{
		return _0024xgb._0024Tud(_1, _1);
	}

	public bool _0024uud(int _1)
	{
		return _0024xgb._0024uud(_1);
	}

	public int _0024Uud(int _1)
	{
		return _0024xgb._0024Uud(_1);
	}

	public HashSet<int> _0024vud(int _1)
	{
		return _0024xgb._0024vud(_1);
	}

	public void _0024tud(int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024xgb._0024tud(_1, _1, _1, _1, out _1);
	}

	public void _0024qtd(IEnumerable<BagItem> _1, IEnumerable<AddCurrencyRule> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "")
	{
		_0024Xgb._0024qtd(_1, _1, _1, _1);
	}

	public int _0024Qtd(int _1, ItemType _1)
	{
		return _0024Xgb._0024Qtd(_1, _1);
	}

	public int _0024rtd(ItemType _1, int _1)
	{
		return _0024Xgb._0024rtd(_1, _1);
	}

	public IEnumerable<T> _0024Rtd<T>(ItemType _1) where T : BagItem
	{
		return _0024Xgb._0024Rtd<T>(_1);
	}

	public IEnumerable<T> _0024std<T>(ItemType _1) where T : BagItem
	{
		return _0024Xgb._0024std<T>(_1);
	}

	public IEnumerable<T> _0024Std<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024Xgb._0024Std<T>(_1, _1);
	}

	public IEnumerable<T> _0024otd<T>(BagType _1) where T : BagItem
	{
		return _0024Xgb._0024otd<T>(_1);
	}

	public IEnumerable<T> _0024Otd<T>(BagType _1) where T : BagItem
	{
		return _0024Xgb._0024Otd<T>(_1);
	}

	public IEnumerable<T> _0024ptd<T>(ItemFunType _1) where T : BagItem
	{
		return _0024Xgb._0024ptd<T>(_1);
	}

	public void _0024Ptd(IEnumerable<BagItem> _1, GameFunctionType _1 = GameFunctionType.GameFunctionType_None, string _1 = "", bool _1 = false)
	{
		_0024Xgb._0024Ptd(_1, _1, _1, _1);
	}

	public IEnumerable<int> _0024ttd()
	{
		return _0024Xgb._0024ttd();
	}

	public long _0024Ttd(List<int> _1)
	{
		return _0024Xgb._0024Ttd(_1);
	}

	public void _0024utd(SoulItemInfo _1, List<long> _1, List<BagItem> _1)
	{
		_0024Xgb._0024utd(_1, _1, _1);
	}

	public Fix64 _0024Utd(long _1)
	{
		return _0024Xgb._0024Utd(_1);
	}

	public void _0024vtd(List<long> _1, BagItem _1)
	{
		_0024Xgb._0024vtd(_1, _1);
	}

	public void _0024Vtd(long _1)
	{
		_0024Xgb._0024Vtd(_1);
	}

	public void _0024wtd(long _1, bool _1)
	{
		_0024Xgb._0024wtd(_1, _1);
	}

	public int _0024Wtd(SoulItemInfo _1, int _1)
	{
		return _0024Xgb._0024Wtd(_1, _1);
	}

	public void _0024xtd(int _1, IEnumerable<long> _1)
	{
		_0024Xgb._0024xtd(_1, _1);
	}

	public IEnumerable<int> _0024Xtd()
	{
		return _0024Xgb._0024Xtd();
	}

	public int _0024ytd(BagType _1)
	{
		return _0024Xgb._0024ytd(_1);
	}

	public int _0024kTd()
	{
		return _0024Xgb._0024kTd();
	}

	public int _0024KTd(int _1)
	{
		return _0024Xgb._0024KTd(_1);
	}

	public void _0024ztd(List<BagItem> _1, List<BagItem> _1)
	{
		_0024Xgb._0024ztd(_1, _1);
	}

	public void _0024Ztd(List<long> _1, List<ItemInfo> _1, BagItem _1, int _1)
	{
		_0024Xgb._0024Ztd(_1, _1, _1, _1);
	}

	public void _0024Ytd(int _1, bool _1)
	{
		_0024Xgb._0024Ytd(_1, _1);
	}

	public IEnumerable<int> _0024aTd()
	{
		return _0024Xgb._0024aTd();
	}

	public void _0024ATd(int _1, int _1, long _1)
	{
		_0024Xgb._0024ATd(_1, _1, _1);
	}

	public void _0024pZd(int _1)
	{
		_0024Zgb._0024pZd(_1);
	}

	public void _0024PZd(int _1, int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, int _1, bool _1)
	{
		_0024Zgb._0024PZd(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024qZd(int _1, int _1)
	{
		_0024Zgb._0024qZd(_1, _1);
	}

	public void _0024QZd(int _1, int _1)
	{
		_0024Zgb._0024QZd(_1, _1);
	}

	public IEnumerable<RiftChapterInfo> _0024rZd(int _1)
	{
		return _0024Zgb._0024rZd(_1);
	}

	public RiftChapterBehavieInfo _0024RZd(int _1)
	{
		return _0024Zgb._0024RZd(_1);
	}

	public bool _0024sZd()
	{
		return _0024Zgb._0024sZd();
	}

	public void _0024PTd(BattleResultStatInfo _1)
	{
		_0024zgb._0024PTd(_1);
	}

	public BattleResultStatInfo _0024OTd()
	{
		return _0024zgb._0024OTd();
	}

	public Dictionary<int, Grid2D> _0024oTd(BattleType _1, BattleFormationArchiveType _1, ConfigDataBattleSceneInfo _1, BattleCamp _1, out List<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		return _0024zgb._0024oTd(_1, _1, _1, _1, out _1);
	}

	public void _0024XZd(int _1, bool _1, List<int> _1, CardGuaranteeTimesInfo _1, DateTime _1, SelectCardCostTypeResult _1)
	{
		_0024aGb._0024XZd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024yZd(int _1, IReadOnlyList<int> _1)
	{
		_0024aGb._0024yZd(_1, _1);
	}

	public void _0024YZd(int _1)
	{
		_0024aGb._0024YZd(_1);
	}

	public void _0024zZd(int _1, List<SelectedCardUnit> _1, Dictionary<int, SelectedPoolStatistics> _1)
	{
		_0024aGb._0024zZd(_1, _1, _1);
	}

	public int _0024ZZd(int _1, bool _1)
	{
		return _0024aGb._0024ZZd(_1, _1);
	}

	public List<SelectedCardUnit> _0024aaD()
	{
		return _0024aGb._0024aaD();
	}

	public Dictionary<int, SelectedPoolStatistics> _0024AaD()
	{
		return _0024aGb._0024AaD();
	}

	public CardGuaranteeTimesInfo _0024baD(int _1)
	{
		return _0024aGb._0024baD(_1);
	}

	public int _0024BaD(int _1)
	{
		return _0024aGb._0024BaD(_1);
	}

	public int _0024caD(int _1)
	{
		return _0024aGb._0024caD(_1);
	}

	public void _0024CaD(int _1)
	{
		_0024aGb._0024CaD(_1);
	}

	public void _0024tXd(List<Mail> _1)
	{
		_0024AGb._0024tXd(_1);
	}

	public void _0024TXd()
	{
		_0024AGb._0024TXd();
	}

	public bool _0024uXd(out int _1)
	{
		return _0024AGb._0024uXd(out _1);
	}

	public void _0024UXd(List<ulong> _1)
	{
		_0024AGb._0024UXd(_1);
	}

	public void _0024eUd(ChatChannelType _1, List<ChatInfo> _1)
	{
		_0024bGb._0024eUd(_1, _1);
	}

	public void _0024EUd(ChatChannelType _1, ChatInfo _1)
	{
		_0024bGb._0024EUd(_1, _1);
	}

	public void _0024fUd(ChatInfo _1, string _1)
	{
		_0024bGb._0024fUd(_1, _1);
	}

	public void _0024FUd(ChatChannelType _1)
	{
		_0024bGb._0024FUd(_1);
	}

	public void _0024gUd()
	{
		_0024bGb._0024gUd();
	}

	public IEnumerable<ChatInfo> _0024GUd(ChatChannelType _1, string _1 = null)
	{
		return _0024bGb._0024GUd(_1, _1);
	}

	public IEnumerable<UserSummary> _0024hUd()
	{
		return _0024bGb._0024hUd();
	}

	public void _0024HUd(UserSummary _1)
	{
		_0024bGb._0024HUd(_1);
	}

	public UserSummary _0024iUd()
	{
		return _0024bGb._0024iUd();
	}

	public void _0024IUd(string _1)
	{
		_0024bGb._0024IUd(_1);
	}

	public int _0024jUd(ChatChannelType _1, string _1 = null)
	{
		return _0024bGb._0024jUd(_1, _1);
	}

	public void _0024JUd(ChatChannelType _1, string _1 = null)
	{
		_0024bGb._0024JUd(_1, _1);
	}

	public void _0024kUd()
	{
		_0024bGb._0024kUd();
	}

	public void _0024KUd()
	{
		_0024bGb._0024KUd();
	}

	public ChatSaveData _0024lUd()
	{
		return _0024bGb._0024lUd();
	}

	public void _0024LUd(ChatSaveData _1)
	{
		_0024bGb._0024LUd(_1);
	}

	public bool _0024mUd(out int _1)
	{
		return _0024bGb._0024mUd(out _1);
	}

	public void _0024BWd(UserSocialRelationInfo _1)
	{
		_0024BGb._0024BWd(_1);
	}

	public void _0024cWd(FriendSocialRelationFlag _1, bool _1, List<UserSummary> _1)
	{
		_0024BGb._0024cWd(_1, _1, _1);
	}

	public List<UserSummary> _0024CWd()
	{
		return _0024BGb._0024CWd();
	}

	public List<UserSummary> _0024dWd()
	{
		return _0024BGb._0024dWd();
	}

	public void _0024DWd(List<UserSummary> _1)
	{
		_0024BGb._0024DWd(_1);
	}

	public void _0024eWd(List<UserSummary> _1)
	{
		_0024BGb._0024eWd(_1);
	}

	public new bool _0024EWd(string _1)
	{
		return _0024BGb._0024EWd(_1);
	}

	public bool _0024fWd(string _1)
	{
		return _0024BGb._0024fWd(_1);
	}

	public List<UserSummary> _0024zwd()
	{
		return _0024BGb._0024zwd();
	}

	public List<UserSummary> _0024Zwd()
	{
		return _0024BGb._0024Zwd();
	}

	public List<UserSummary> _0024aWd()
	{
		return _0024BGb._0024aWd();
	}

	public List<UserSummary> _0024AWd()
	{
		return _0024BGb._0024AWd();
	}

	public List<UserSummary> _0024bWd()
	{
		return _0024BGb._0024bWd();
	}

	public void _0024FWd(Dictionary<BusinessCardDisPlayCharacterSite, int> _1)
	{
		_0024BGb._0024FWd(_1);
	}

	public void _0024gWd(List<string> _1)
	{
		_0024BGb._0024gWd(_1);
	}

	public bool _0024nWd(out int _1)
	{
		return _0024BGb._0024nWd(out _1);
	}

	public void _0024GWd(CoupletsScrollType _1, int _1, int _1)
	{
		_0024BGb._0024GWd(_1, _1, _1);
	}

	public void _0024hWd()
	{
		_0024BGb._0024hWd();
	}

	public void _0024HWd(string _1, int _1, int _1)
	{
		_0024BGb._0024HWd(_1, _1, _1);
	}

	public void _0024iWd(List<int> _1)
	{
		_0024BGb._0024iWd(_1);
	}

	public void _0024IWd(List<int> _1)
	{
		_0024BGb._0024IWd(_1);
	}

	public void _0024jWd()
	{
		_0024BGb._0024jWd();
	}

	public void _0024JWd()
	{
		_0024BGb._0024JWd();
	}

	public void _0024kWd(List<FriendAidCharSimpleInfo> _1)
	{
		_0024BGb._0024kWd(_1);
	}

	public List<FriendAidCharSimpleInfo> _0024KWd()
	{
		return _0024BGb._0024KWd();
	}

	public void _0024lWd(string _1, CharInstanceInfo _1)
	{
		_0024BGb._0024lWd(_1, _1);
	}

	public CharInstanceInfo _0024LWd(string _1, int _1)
	{
		return _0024BGb._0024LWd(_1, _1);
	}

	public IStaticActor _0024mWd(string _1, int _1)
	{
		return _0024BGb._0024mWd(_1, _1);
	}

	public long _0024MWd(long _1, bool _1)
	{
		return _0024BGb._0024MWd(_1, _1);
	}

	public IEnumerable<int> _0024vvd(DistrictType _1)
	{
		return _0024cGb._0024vvd(_1);
	}

	public void _0024Vvd(PendingDelegateMissionInfo _1)
	{
		_0024cGb._0024Vvd(_1);
	}

	public void _0024wvd(ProcessingDelegateMissionInfo _1)
	{
		_0024cGb._0024wvd(_1);
	}

	public void _0024Wvd(WaitCooperateDelegateMissionInfo _1)
	{
		_0024cGb._0024Wvd(_1);
	}

	public void _0024xvd(int _1)
	{
		_0024cGb._0024xvd(_1);
	}

	public void _0024Xvd(int _1)
	{
		_0024cGb._0024Xvd(_1);
	}

	public void _0024Tvd(int _1, DateTime _1)
	{
		_0024cGb._0024Tvd(_1, _1);
	}

	public void _0024uvd(ProcessingDelegateMissionInfo _1)
	{
		_0024cGb._0024uvd(_1);
	}

	public void _0024Uvd(int _1, bool _1)
	{
		_0024cGb._0024Uvd(_1, _1);
	}

	public void _0024xVd(DateTime _1, int _1)
	{
		_0024dGb._0024xVd(_1, _1);
	}

	public void _0024dtd(ArenaBattleInfo _1, bool _1)
	{
		_0024DGb._0024dtd(_1, _1);
	}

	public void _0024etd(ulong _1, bool _1, ArenaBattleInfo _1)
	{
		_0024DGb._0024etd(_1, _1, _1);
	}

	public void _0024ftd(int _1, bool _1, BattleRecord _1)
	{
		_0024DGb._0024ftd(_1, _1, _1);
	}

	public void _0024gtd(List<ArenaBattleReportInfo> _1, int _1)
	{
		_0024DGb._0024gtd(_1, _1);
	}

	public void _0024Dtd(ArenaBattleInfo _1)
	{
		_0024DGb._0024Dtd(_1);
	}

	public void _0024Ftd(List<ArenaPlayerSimpleInfo> _1, long _1)
	{
		_0024DGb._0024Ftd(_1, _1);
	}

	public int _0024Etd(ulong _1)
	{
		return _0024DGb._0024Etd(_1);
	}

	public ArenaBattleReportInfo _0024Gtd(ulong _1)
	{
		return _0024DGb._0024Gtd(_1);
	}

	public void _0024htd(ArenaPlayerInfo _1)
	{
		_0024DGb._0024htd(_1);
	}

	public void _0024Htd(bool _1)
	{
		_0024DGb._0024Htd(_1);
	}

	public int _0024jtd()
	{
		return _0024DGb._0024jtd();
	}

	public int _0024itd()
	{
		return _0024DGb._0024itd();
	}

	public int _0024Itd()
	{
		return _0024DGb._0024Itd();
	}

	public int _0024Jtd()
	{
		return _0024DGb._0024Jtd();
	}

	public int _0024ktd()
	{
		return _0024DGb._0024ktd();
	}

	public void _0024Ktd(int _1, bool _1, int _1, int _1, int _1, List<int> _1, ArenaSeasonHistoryInfo _1)
	{
		_0024DGb._0024Ktd(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024CYd(int _1)
	{
		_0024eGb._0024CYd(_1);
	}

	public void _0024dYd(int _1)
	{
		_0024eGb._0024dYd(_1);
	}

	public void _0024DYd(int _1)
	{
		_0024eGb._0024DYd(_1);
	}

	public new PeakArenaPlayerInfo _0024AFD()
	{
		return _0024eGb._0024AFD();
	}

	public new PeakArenaSeasonInfo _0024bFD()
	{
		return _0024eGb._0024bFD();
	}

	public new void _0024BFD(PeakArenaBattleReportInfo _1)
	{
		_0024eGb._0024BFD(_1);
	}

	public void _0024eYd(int _1)
	{
		_0024eGb._0024eYd(_1);
	}

	public void _0024EYd(int _1, int _1)
	{
		_0024eGb._0024EYd(_1, _1);
	}

	public void _0024fYd(List<PeakArenaBattleReportInfo> _1, int _1)
	{
		_0024eGb._0024fYd(_1, _1);
	}

	public new bool _0024cFD()
	{
		return _0024eGb._0024cFD();
	}

	public int _0024FYd()
	{
		return _0024eGb._0024FYd();
	}

	public void _0024gYd(List<PeakArenaSelectedPublicBoxCharacterInfo> _1)
	{
		_0024eGb._0024gYd(_1);
	}

	public List<PeakArenaSelectedPublicBoxCharacterInfo> _0024GYd()
	{
		return _0024eGb._0024GYd();
	}

	public bool _0024hYd(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		return _0024eGb._0024hYd(_1, _1, _1, _1);
	}

	public bool _0024HYd(string _1, List<int> _1, List<int> _1, List<int> _1)
	{
		return _0024eGb._0024HYd(_1, _1, _1, _1);
	}

	public long _0024iYd()
	{
		return _0024eGb._0024iYd();
	}

	public void _0024IYd(PeakArenaGlobalSeasonInfo _1, long _1)
	{
		_0024eGb._0024IYd(_1, _1);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024jYd(ArenaKnockoutsGroupType _1)
	{
		return _0024eGb._0024jYd(_1);
	}

	public List<PeakArenaPlayOffMatchupInfo> _0024JYd(int _1)
	{
		return _0024eGb._0024JYd(_1);
	}

	public ArenaKnockoutsMatchState _0024kYd(int _1)
	{
		return _0024eGb._0024kYd(_1);
	}

	public ArenaKnockoutsPlayerState _0024KYd(int _1, string _1)
	{
		return _0024eGb._0024KYd(_1, _1);
	}

	public void _0024lYd(List<UserSummary> _1)
	{
		_0024eGb._0024lYd(_1);
	}

	public UserSummary _0024LYd(ArenaKnockoutsGroupType _1, int _1, int _1)
	{
		return _0024eGb._0024LYd(_1, _1, _1);
	}

	public UserSummary _0024mYd(string _1)
	{
		return _0024eGb._0024mYd(_1);
	}

	public bool _0024MYd(ArenaKnockoutsGroupType _1, int _1)
	{
		return _0024eGb._0024MYd(_1, _1);
	}

	public int _0024nYd(int _1, string _1)
	{
		return _0024eGb._0024nYd(_1, _1);
	}

	public void _0024NYd(bool _1)
	{
		_0024eGb._0024NYd(_1);
	}

	public ArenaKnockoutsGroupType _0024oYd()
	{
		return _0024eGb._0024oYd();
	}

	public ArenaKnockoutsGroupType _0024OYd(string _1, bool _1)
	{
		return _0024eGb._0024OYd(_1, _1);
	}

	public bool _0024pYd(string _1)
	{
		return _0024eGb._0024pYd(_1);
	}

	public void _0024PYd(int _1)
	{
		_0024eGb._0024PYd(_1);
	}

	public long _0024qYd(int _1, string _1)
	{
		return _0024eGb._0024qYd(_1, _1);
	}

	public int _0024QYd()
	{
		return _0024eGb._0024QYd();
	}

	public int _0024rYd()
	{
		return _0024eGb._0024rYd();
	}

	public int _0024RYd()
	{
		return _0024eGb._0024RYd();
	}

	public void _0024sYd(PeakArenaBattleDataInfo _1)
	{
		_0024eGb._0024sYd(_1);
	}

	public void _0024SYd(int _1, int _1)
	{
		_0024eGb._0024SYd(_1, _1);
	}

	public void _0024tYd(List<int> _1)
	{
		_0024eGb._0024tYd(_1);
	}

	public IEnumerable<int> _0024TYd(string _1)
	{
		return _0024eGb._0024TYd(_1);
	}

	public void _0024Azd(int _1, List<int> _1, List<int> _1)
	{
		_0024eGb._0024Azd(_1, _1, _1);
	}

	public List<ChatInfo> _0024bzd(int _1)
	{
		return _0024eGb._0024bzd(_1);
	}

	public void _0024Bzd(int _1, ChatInfo _1)
	{
		_0024eGb._0024Bzd(_1, _1);
	}

	public DateTime _0024byd()
	{
		return _0024fGb._0024byd();
	}

	public void _0024Byd(int _1)
	{
		_0024fGb._0024Byd(_1);
	}

	public void _0024cyd(int _1, int _1, List<BagItem> _1)
	{
		_0024fGb._0024cyd(_1, _1, _1);
	}

	public bool _0024Cyd(int _1, int _1)
	{
		return _0024fGb._0024Cyd(_1, _1);
	}

	public void _0024dyd(int _1, int _1, List<BagItem> _1)
	{
		_0024fGb._0024dyd(_1, _1, _1);
	}

	public void _0024Dyd(MissionType _1, List<int> _1)
	{
		_0024fGb._0024Dyd(_1, _1);
	}

	public void _0024eyd(int _1, bool _1, List<BagItem> _1)
	{
		_0024fGb._0024eyd(_1, _1, _1);
	}

	public int _0024Eyd()
	{
		return _0024fGb._0024Eyd();
	}

	public void _0024fyd(bool _1, List<BagItem> _1)
	{
		_0024fGb._0024fyd(_1, _1);
	}

	public IEnumerable<int> _0024Fyd(bool _1)
	{
		return _0024fGb._0024Fyd(_1);
	}

	public int _0024gyd()
	{
		return _0024fGb._0024gyd();
	}

	public bool _0024Gyd(int _1)
	{
		return _0024fGb._0024Gyd(_1);
	}

	public void _0024hyd(List<int> _1, List<BagItem> _1)
	{
		_0024fGb._0024hyd(_1, _1);
	}

	public bool _0024ywd(FixedStore _1, FixedStoreItem _1, int _1, out int _1)
	{
		return _0024gGb._0024ywd(_1, _1, _1, out _1);
	}

	public bool _0024Ywd(int _1, int _1, int _1, DateTime _1, out int _1)
	{
		return _0024gGb._0024Ywd(_1, _1, _1, _1, out _1);
	}

	public void _0024Izd(RandomStore _1)
	{
		_0024GGb._0024Izd(_1);
	}

	public void _0024jzd(RandomStore _1)
	{
		_0024GGb._0024jzd(_1);
	}

	public void _0024Jzd(int _1, int _1, int _1)
	{
		_0024GGb._0024Jzd(_1, _1, _1);
	}

	public bool _0024Ivd(List<BagItem> _1, List<BagItem> _1, out int _1)
	{
		return _0024HGb._0024Ivd(_1, _1, out _1);
	}

	public void _0024jvd(int _1, bool _1)
	{
		_0024HGb._0024jvd(_1, _1);
	}

	public void _0024ycD(int _1)
	{
		_0024JGb._0024ycD(_1);
	}

	public void _0024YcD(Survey _1)
	{
		_0024JGb._0024YcD(_1);
	}

	public void _0024zcD(Survey _1)
	{
		_0024JGb._0024zcD(_1);
	}

	public void _0024ZcD(int _1, bool _1)
	{
		_0024JGb._0024ZcD(_1, _1);
	}

	public Survey _0024aCD()
	{
		return _0024JGb._0024aCD();
	}

	public void _0024gud(int _1, int _1, int _1, sbyte _1)
	{
		_0024kGb._0024gud(_1, _1, _1, _1);
	}

	public void _0024Gud(int _1, int _1, int _1, sbyte _1)
	{
		_0024kGb._0024Gud(_1, _1, _1, _1);
	}

	public void _0024hud(int _1)
	{
		_0024kGb._0024hud(_1);
	}

	public void _0024Hud(int _1)
	{
		_0024kGb._0024Hud(_1);
	}

	public void _0024VZd(SecretsCopyType _1, int _1, int _1 = 0)
	{
		_0024hGb._0024VZd(_1, _1, _1);
	}

	public void _0024wZd(SecretsCopyType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<int> _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1, int _1)
	{
		_0024hGb._0024wZd(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, out _1, _1);
	}

	public void _0024WZd(SecretsCopyType _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<BagItem> _1, out SecretsDailyCopyFinishedInterfaceInfo _1)
	{
		_0024hGb._0024WZd(_1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024xZd(int _1, int _1)
	{
		_0024hGb._0024xZd(_1, _1);
	}

	public ISectionTeam _0024jCD()
	{
		return _0024jGb._0024jCD();
	}

	public void _0024JCD(SectionTeam _1)
	{
		_0024jGb._0024JCD(_1);
	}

	public void _0024qTd(ulong _1)
	{
		((IGamePlayerBattle)_0024zgb)._0024qTd(_1);
	}

	public IClientGameSession _0024QTd()
	{
		return ((IGamePlayerBattle)_0024zgb)._0024QTd();
	}

	public bool _0024rTd(GameSessionInitInfo _1)
	{
		return ((IGamePlayerBattle)_0024zgb)._0024rTd(_1);
	}

	public void _0024RTd()
	{
		_0024zgb._0024RTd();
	}

	public void _0024sTd(BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024zgb._0024sTd(_1, _1);
	}

	public bool _0024STd(int _1)
	{
		return _0024zgb._0024STd(_1);
	}

	public bool _0024Uzd(GameFunctionType _1, int _1 = 0)
	{
		return _0024lGb._0024Uzd(_1, _1);
	}

	public bool _0024vzd(GameFunctionType _1, int _1 = 0, int _1 = 0)
	{
		return _0024lGb._0024vzd(_1, _1, _1);
	}

	public bool _0024Vzd(GameFunctionType _1)
	{
		return _0024lGb._0024Vzd(_1);
	}

	public void _0024wzd(GameFunctionType _1)
	{
		_0024lGb._0024wzd(_1);
	}

	public void _0024yzd(GameFunctionType _1)
	{
		_0024lGb._0024yzd(_1);
	}

	public void _0024Yzd(GameFunctionType _1, int _1, int _1)
	{
		_0024lGb._0024Yzd(_1, _1, _1);
	}

	public bool _0024zzd(GameFunctionType _1, int _1)
	{
		return _0024lGb._0024zzd(_1, _1);
	}

	public bool _0024Zzd(GameFunctionType _1, int _1, out int _1)
	{
		return _0024lGb._0024Zzd(_1, _1, out _1);
	}

	public void _0024aZd(GameFunctionType _1)
	{
		_0024lGb._0024aZd(_1);
	}

	public void _0024AZd(GameFunctionType _1, int _1, List<int> _1)
	{
		_0024lGb._0024AZd(_1, _1, _1);
	}

	public bool _0024bZd(GameFunctionType _1, int _1)
	{
		return _0024lGb._0024bZd(_1, _1);
	}

	public bool _0024BZd(GameFunctionType _1, int _1, out List<int> _1)
	{
		return _0024lGb._0024BZd(_1, _1, out _1);
	}

	public bool _0024cZd(GameFunctionType _1, int _1, int _1)
	{
		return _0024lGb._0024cZd(_1, _1, _1);
	}

	public bool _0024CZd(GameFunctionType _1, int _1, int _1)
	{
		return _0024lGb._0024CZd(_1, _1, _1);
	}

	public bool _0024Xzd(GameFunctionType _1, int _1 = 0)
	{
		return _0024lGb._0024Xzd(_1, _1);
	}

	public RedPointPersistenceData _0024Wzd()
	{
		return _0024lGb._0024Wzd();
	}

	public void _0024xzd(RedPointPersistenceData _1)
	{
		_0024lGb._0024xzd(_1);
	}

	public GamePlayerCompDataStatistics _0024XkB()
	{
		return _0024FGb;
	}

	public void _0024vVd(Action<int> _1)
	{
		_0024Vgb._0024vVd(_1);
	}

	public void _0024VVd(Action<int> _1)
	{
		_0024Vgb._0024VVd(_1);
	}

	public void _0024wVd(Action<NotificationMessage> _1)
	{
		_0024Vgb._0024wVd(_1);
	}

	public LevelDanmaku _0024Rvd()
	{
		return _0024LGb._0024Rvd();
	}

	public void _0024svd(LevelDanmaku _1)
	{
		_0024LGb._0024svd(_1);
	}

	public void _0024Svd(PostDanmakuEntry _1)
	{
		_0024LGb._0024Svd(_1);
	}

	public void _0024tvd()
	{
		_0024LGb._0024tvd();
	}

	public IGuild _0024mxd()
	{
		return _0024mGb._0024mxd();
	}

	public void _0024Mxd(IGuild _1)
	{
		_0024mGb._0024Mxd(_1);
	}

	public void _0024Jyd(int _1, DateTime _1, Queue<MountainBattleNodeInfo> _1, Queue<MountainEventNodeInfo> _1)
	{
		_0024oGb._0024Jyd(_1, _1, _1, _1);
	}

	public new void _0024CFD(DateTime _1)
	{
		_0024oGb._0024CFD(_1);
	}

	public MountainCurrentNodeState _0024Kyd()
	{
		return _0024oGb._0024Kyd();
	}

	public Dictionary<int, int> _0024lyd()
	{
		return _0024oGb._0024lyd();
	}

	public MountainSeasonStatisticsInfo _0024Lyd()
	{
		return _0024oGb._0024Lyd();
	}

	public int _0024kyd()
	{
		return _0024oGb._0024kyd();
	}

	public List<MountainNodeInfo> _0024myd()
	{
		return _0024oGb._0024myd();
	}

	public MountainSeasonState _0024Myd()
	{
		return _0024oGb._0024Myd();
	}

	public int _0024Iyd()
	{
		return _0024oGb._0024Iyd();
	}

	public void _0024jyd(bool _1, List<BagItem> _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024oGb._0024jyd(_1, _1, _1, _1);
	}

	public int _0024nyd()
	{
		return _0024oGb._0024nyd();
	}

	public void _0024Nyd(int _1, List<BagItem> _1)
	{
		_0024oGb._0024Nyd(_1, _1);
	}

	public bool _0024Kzd(string _1)
	{
		return _0024MGb._0024Kzd(_1);
	}

	public void _0024lzd(RankingListInfo _1)
	{
		_0024MGb._0024lzd(_1);
	}

	public RankingListInfo _0024Lzd(string _1)
	{
		return _0024MGb._0024Lzd(_1);
	}

	public List<CharCommentEntry> _0024Hvd(int _1, CommentType _1)
	{
		return _0024nGb._0024Hvd(_1, _1);
	}

	public void _0024ivd(int _1, CommentType _1, List<CharCommentEntry> _1)
	{
		_0024nGb._0024ivd(_1, _1, _1);
	}

	public void _0024zUd(int _1)
	{
		_0024NGb._0024zUd(_1);
	}

	public IEnumerable<int> _0024ZUd()
	{
		return _0024NGb._0024ZUd();
	}

	public CliqueMissionInfo _0024avd(int _1)
	{
		return _0024NGb._0024avd(_1);
	}

	public IEnumerable<int> _0024Avd()
	{
		return _0024NGb._0024Avd();
	}

	public IEnumerable<CliqueMissionInfo> _0024bvd()
	{
		return _0024NGb._0024bvd();
	}

	public ShrineState _0024RAD()
	{
		return _0024OGb._0024RAD();
	}

	public void _0024sAD(int _1 = 0)
	{
		_0024OGb._0024sAD();
	}

	public void _0024SAD(int _1 = 0)
	{
		_0024OGb._0024SAD();
	}

	public void _0024tAD()
	{
		_0024OGb._0024tAD();
	}

	public int _0024TAD()
	{
		return _0024OGb._0024TAD();
	}

	public int _0024uAD()
	{
		return _0024OGb._0024uAD();
	}

	public int _0024UAD()
	{
		return _0024OGb._0024UAD();
	}

	public int _0024vAD()
	{
		return _0024OGb._0024vAD();
	}

	public void _0024VAD(int _1)
	{
		_0024OGb._0024VAD(_1);
	}

	public void _0024Txd(bool _1, int _1, BattleRecord _1)
	{
		_0024pGb._0024Txd(_1, _1, _1);
	}

	public HashSet<int> _0024Uxd()
	{
		return _0024pGb._0024Uxd();
	}

	public HashSet<int> _0024uxd()
	{
		return _0024pGb._0024uxd();
	}

	public void _0024qAD(int _1)
	{
		_0024qGb._0024qAD(_1);
	}

	public PictureAlbumState _0024QAD(int _1)
	{
		return _0024qGb._0024QAD(_1);
	}

	public bool _0024syd(OperationalActivityInfoBase _1, out ILBOperationalActivityBase _1)
	{
		return _0024PGb._0024syd(_1, out _1);
	}

	public bool _0024Syd(ProOperationalActivityBasInfo _1, out ILBOperationalActivityBase _1)
	{
		return _0024PGb._0024Syd(_1, out _1);
	}

	public void _0024tyd()
	{
		_0024PGb._0024tyd();
	}

	public void _0024Tyd(int _1)
	{
		_0024PGb._0024Tyd(_1);
	}

	public void _0024uyd(int _1, int _1)
	{
		_0024PGb._0024uyd(_1, _1);
	}

	public void _0024Uyd(ulong _1, RechargeBenefitLinkInfo _1)
	{
		_0024PGb._0024Uyd(_1, _1);
	}

	public void _0024vyd(ulong _1)
	{
		_0024PGb._0024vyd(_1);
	}

	public void _0024Vyd(WebInfoShowControl _1)
	{
		_0024PGb._0024Vyd(_1);
	}

	public WebInfoShowControl _0024wyd()
	{
		return _0024PGb._0024wyd();
	}

	public void _0024Wyd(ulong _1)
	{
		_0024PGb._0024Wyd(_1);
	}

	public void _0024xyd(ulong _1, int _1)
	{
		_0024PGb._0024xyd(_1, _1);
	}

	public void _0024Xyd(ulong _1, int _1)
	{
		_0024PGb._0024Xyd(_1, _1);
	}

	public void _0024yyd()
	{
		_0024PGb._0024yyd();
	}

	public void _0024Yyd(int _1)
	{
		_0024PGb._0024Yyd(_1);
	}

	public void _0024zyd(int _1)
	{
		_0024PGb._0024zyd(_1);
	}

	public void _0024Zyd(int _1)
	{
		_0024PGb._0024Zyd(_1);
	}

	public void _0024aYd(ulong _1, int _1)
	{
		_0024PGb._0024aYd(_1, _1);
	}

	public void _0024AYd(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1)
	{
		_0024PGb._0024AYd(_1, _1, _1);
	}

	public bool _0024bYd(ulong _1)
	{
		return _0024PGb._0024bYd(_1);
	}

	public int _0024BYd(ulong _1)
	{
		return _0024PGb._0024BYd(_1);
	}

	public void _0024cYd(ulong _1)
	{
		_0024PGb._0024cYd(_1);
	}

	public List<BackFlowRecommendItemInfo> _0024Mtd()
	{
		return _0024Jhb._0024Mtd();
	}

	public List<ConfigDataBackFlowBlessItemInfo> _0024ntd()
	{
		return _0024Jhb._0024ntd();
	}

	public ConfigDataBackFlowBlessItemInfo[] _0024Ntd()
	{
		return _0024Jhb._0024Ntd();
	}

	public bool _0024nUd(ClientFuncEntry _1)
	{
		return _0024rGb._0024nUd(_1);
	}

	public void _0024NUd(IEnumerable<ClientFuncEntry> _1)
	{
		_0024rGb._0024NUd(_1);
	}

	public IEnumerable<SystemPushType> _0024Gzd()
	{
		return _0024EGb._0024Gzd();
	}

	public bool _0024hzd()
	{
		return _0024EGb._0024hzd();
	}

	public void _0024Hzd()
	{
		_0024EGb._0024Hzd();
	}

	public void _0024nZd(int _1, DateTime _1)
	{
		_0024sGb._0024nZd(_1, _1);
	}

	public int _0024NZd()
	{
		return _0024sGb._0024NZd();
	}

	public void _0024mzd(int _1, int _1, string _1)
	{
		_0024tGb._0024mzd(_1, _1, _1);
	}

	public void _0024Mzd(string _1)
	{
		_0024tGb._0024Mzd(_1);
	}

	public void _0024nzd(int _1)
	{
		_0024tGb._0024nzd(_1);
	}

	public IEnumerable<string> _0024jxd()
	{
		return _0024SGb._0024jxd();
	}

	public void _0024Jxd(string _1, int _1, int _1, DateTime _1, int _1, bool _1, DateTime _1, DateTime _1)
	{
		_0024SGb._0024Jxd(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024kxd(string _1)
	{
		_0024SGb._0024kxd(_1);
	}

	public void _0024Kxd(int _1, List<BagItem> _1, DateTime _1)
	{
		_0024SGb._0024Kxd(_1, _1, _1);
	}

	public bool _0024lxd(ConfigDataGiftStoreItemInfo _1)
	{
		return _0024SGb._0024lxd(_1);
	}

	public void _0024FDD(int _1, bool _1, BattleRecord _1)
	{
		_0024TGb._0024FDD(_1, _1, _1);
	}

	public void _0024HDD(int _1, out int _1, out int _1)
	{
		_0024TGb._0024HDD(_1, out _1, out _1);
	}

	public void _0024gDD(int _1, int _1)
	{
		_0024TGb._0024gDD(_1, _1);
	}

	public void _0024GDD(int _1, int _1)
	{
		_0024TGb._0024GDD(_1, _1);
	}

	public void _0024hDD(int _1, int _1)
	{
		_0024TGb._0024hDD(_1, _1);
	}

	public bool _0024iDD(ItemType _1, int _1, long _1, int _1, List<int> _1, bool _1, GameFunctionType _1, string _1)
	{
		return _0024ygb._0024iDD(_1, _1, _1, _1, _1, _1, _1, _1);
	}

	public new bool _0024dFD(int _1, int _1, out int _1)
	{
		return _0024ygb._0024dFD(_1, _1, out _1);
	}

	public void _0024oWd(LockedGameFunction _1, List<LockGameFuncParam> _1)
	{
		_0024uGb._0024oWd(_1, _1);
	}

	public IEnumerable<LockGameFuncParam> _0024OWd(LockedGameFunction _1)
	{
		return _0024uGb._0024OWd(_1);
	}

	public void _0024lSd(int _1, bool _1)
	{
		_0024ehb._0024lSd(_1, _1);
	}

	public void _0024LSd(BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024ehb._0024LSd(_1, _1);
	}

	public void _0024mSd(int _1, int _1, int _1)
	{
		_0024ehb._0024mSd(_1, _1, _1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024qSd(int _1)
	{
		return _0024ehb._0024qSd(_1);
	}

	public void _0024MSd(int _1)
	{
		_0024ehb._0024MSd(_1);
	}

	public void _0024nSd(int _1, int _1)
	{
		_0024ehb._0024nSd(_1, _1);
	}

	public int _0024NSd()
	{
		return _0024ehb._0024NSd();
	}

	public int _0024oSd()
	{
		return _0024ehb._0024oSd();
	}

	public bool _0024OSd()
	{
		return _0024ehb._0024OSd();
	}

	public void _0024pSd(Dictionary<int, int> _1)
	{
		_0024ehb._0024pSd(_1);
	}

	public Dictionary<int, int> _0024PSd()
	{
		return _0024ehb._0024PSd();
	}

	public void _0024Hyd(bool _1, int _1, BattleRecord _1)
	{
		_0024UGb._0024Hyd(_1, _1, _1);
	}

	public void _0024iyd(bool _1, int _1, BattleRecord _1, int _1)
	{
		_0024UGb._0024iyd(_1, _1, _1, _1);
	}

	public bool _0024XVd(int _1, int _1, int _1, out int _1)
	{
		return _0024vGb._0024XVd(_1, _1, _1, out _1);
	}

	public bool _0024yVd(int _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024vGb._0024yVd(_1, _1, out _1);
	}

	public ExchangeStore _0024YVd(int _1)
	{
		return _0024vGb._0024YVd(_1);
	}

	public void _0024zVd(int _1)
	{
		_0024vGb._0024zVd(_1);
	}

	public IGlobalEventOfChasm _0024wud()
	{
		return _0024VGb._0024wud();
	}

	public void _0024Wud(ProChasmInfo _1)
	{
		_0024VGb._0024Wud(_1);
	}

	public void _0024xud(ProChasmInfo _1)
	{
		_0024VGb._0024xud(_1);
	}

	public IEnumerable<int> _0024oyd()
	{
		return _0024wGb._0024oyd();
	}

	public int? _0024Oyd()
	{
		return _0024wGb._0024Oyd();
	}

	public void _0024pyd(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024wGb._0024pyd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024qyd(int _1)
	{
		_0024wGb._0024qyd(_1);
	}

	public bool _0024Qyd(int _1, out int _1, out string _1)
	{
		return _0024wGb._0024Qyd(_1, out _1, out _1);
	}

	public void _0024Dud(int _1, bool _1, int _1)
	{
		_0024WGb._0024Dud(_1, _1, _1);
	}

	public int _0024eud(int _1)
	{
		return _0024WGb._0024eud(_1);
	}

	public void _0024Eud(int _1)
	{
		_0024WGb._0024Eud(_1);
	}

	public void _0024rcD(SoulPlanInfo _1)
	{
		_0024xGb._0024rcD(_1);
	}

	public void _0024RcD(int _1)
	{
		_0024xGb._0024RcD(_1);
	}

	public void _0024scD(int _1, int _1)
	{
		_0024xGb._0024scD(_1, _1);
	}

	public void _0024ScD(int _1, bool _1)
	{
		_0024xGb._0024ScD(_1, _1);
	}

	public IEnumerable<SoulFilterPlanInfo> _0024tcD()
	{
		return _0024xGb._0024tcD();
	}

	public void _0024TcD(SoulFilterPlanInfo _1)
	{
		_0024xGb._0024TcD(_1);
	}

	public void _0024ucD(int _1, SoulFilterPlanInfo _1)
	{
		_0024xGb._0024ucD(_1, _1);
	}

	public void _0024UcD(int _1, string _1)
	{
		_0024xGb._0024UcD(_1, _1);
	}

	public void _0024vcD(int _1)
	{
		_0024xGb._0024vcD(_1);
	}

	public void _0024VcD(List<SoulFilterPlanInfo> _1)
	{
		_0024xGb._0024VcD(_1);
	}

	public void _0024wSd(int _1, int _1, sbyte _1)
	{
		_0024XGb._0024wSd(_1, _1, _1);
	}

	public void _0024rAD(Dictionary<int, int> _1)
	{
		_0024yGb._0024rAD(_1);
	}

	public BossChallengeEntryInfo _0024UTd(int _1)
	{
		return _0024YGb._0024UTd(_1);
	}

	public int _0024vTd()
	{
		return _0024YGb._0024vTd();
	}

	public void _0024tTd(int _1)
	{
		_0024zGb._0024tTd(_1);
	}

	public void _0024TTd(int _1, int _1)
	{
		_0024zGb._0024TTd(_1, _1);
	}

	public void _0024uTd(bool _1)
	{
		_0024zGb._0024uTd(_1);
	}

	public void _0024pUd(int _1, ClimbTowerEventInfo _1)
	{
		_0024ahb._0024pUd(_1, _1);
	}

	public IStaticActor _0024PUd(int _1, int _1)
	{
		return _0024ahb._0024PUd(_1, _1);
	}

	public bool _0024qUd(int _1, int _1)
	{
		return _0024ahb._0024qUd(_1, _1);
	}

	public int _0024QUd()
	{
		return _0024ahb._0024QUd();
	}

	public int _0024rUd()
	{
		return _0024ahb._0024rUd();
	}

	public bool _0024RUd(int _1)
	{
		return _0024ahb._0024RUd(_1);
	}

	public int _0024QXd()
	{
		return _0024Ahb._0024QXd();
	}

	public void _0024rXd(JiuruTowerType _1, int _1, int _1)
	{
		_0024Ahb._0024rXd(_1, _1, _1);
	}

	public void _0024RXd(JiuruTowerType _1, int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out JiuruTowerBattleFinishInterfaceInfo _1)
	{
		_0024Ahb._0024RXd(_1, _1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024sXd(int _1)
	{
		_0024Ahb._0024sXd(_1);
	}

	public void _0024SXd(JiuruTowerType _1, int _1, List<BagItem> _1, out JiuruTowerSweepInterfaceInfo _1)
	{
		_0024Ahb._0024SXd(_1, _1, _1, out _1);
	}

	public void _0024PWd(int _1)
	{
		_0024bhb._0024PWd(_1);
	}

	public void _0024Nxd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024Bhb._0024Nxd(_1, _1);
	}

	public void _0024oxd(int _1, BattleRecord _1, bool _1)
	{
		_0024Bhb._0024oxd(_1, _1, _1);
	}

	public void _0024Oxd(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024Bhb._0024Oxd(_1, _1);
	}

	public void _0024pxd(ulong _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, out GuildBattleAttackFormationFinishInterfaceInfo _1)
	{
		_0024Bhb._0024pxd(_1, _1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024Pxd(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024Bhb._0024Pxd(_1, _1);
	}

	public void _0024qxd(int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, int _1, GuildBattlePVEFinishInterfaceInfo _1)
	{
		_0024Bhb._0024qxd(_1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024Qxd(List<BagItem> _1)
	{
		_0024Bhb._0024Qxd(_1);
	}

	public int _0024rxd()
	{
		return _0024Bhb._0024rxd();
	}

	public bool _0024Rxd(int _1)
	{
		return _0024Bhb._0024Rxd(_1);
	}

	public HashSet<int> _0024sxd(int _1)
	{
		return _0024Bhb._0024sxd(_1);
	}

	public void _0024Sxd(int _1, List<BagItem> _1)
	{
		_0024Bhb._0024Sxd(_1, _1);
	}

	public void _0024vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024chb._0024vxd(_1, _1, _1, _1);
	}

	public void _0024Vxd(int _1, int _1, int _1, HomeTravelHistoryInfo _1)
	{
		_0024chb._0024Vxd(_1, _1, _1, _1);
	}

	public void _0024wxd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		_0024chb._0024wxd(_1, _1);
	}

	public void _0024Wxd(int _1)
	{
		_0024chb._0024Wxd(_1);
	}

	public void _0024dXd(int _1, List<BagItem> _1, int _1)
	{
		_0024chb._0024dXd(_1, _1, _1);
	}

	public void _0024Xxd(int _1, int _1, int _1, DateTime _1, DateTime _1, List<PlantSeedEventInfo> _1)
	{
		_0024chb._0024Xxd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024yxd(int _1, IEnumerable<PlantSeedEventInfo> _1)
	{
		_0024chb._0024yxd(_1, _1);
	}

	public void _0024Yxd(DateTime _1)
	{
		_0024chb._0024Yxd(_1);
	}

	public void _0024zxd()
	{
		_0024chb._0024zxd();
	}

	public void _0024Zxd(HomeAutoData _1)
	{
		_0024chb._0024Zxd(_1);
	}

	public void _0024aXd(DateTime _1)
	{
		_0024chb._0024aXd(_1);
	}

	public List<ItemInfo> _0024AXd()
	{
		return _0024chb._0024AXd();
	}

	public List<ItemInfo> _0024bXd(List<HomeAutoTravelData> _1, int _1)
	{
		return _0024chb._0024bXd(_1, _1);
	}

	public int _0024BXd(List<HomeAutoTravelData> _1)
	{
		return _0024chb._0024BXd(_1);
	}

	public void _0024cXd(List<HomeTravelInfo> _1)
	{
		_0024chb._0024cXd(_1);
	}

	public void _0024CXd(Dictionary<int, int> _1, Dictionary<int, int> _1)
	{
		_0024chb._0024CXd(_1, _1);
	}

	public int _0024wTd()
	{
		return _0024dhb._0024wTd();
	}

	public void _0024WTd(int _1, bool _1, bool _1, List<int> _1)
	{
		_0024dhb._0024WTd(_1, _1, _1, _1);
	}

	public void _0024xTd(int _1)
	{
		_0024dhb._0024xTd(_1);
	}

	public void _0024SUd(int _1, bool _1)
	{
		_0024Dhb._0024SUd(_1, _1);
	}

	public void _0024tUd(int _1, bool _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, out CliqueChallengeBattleFinishInterfaceInfo _1)
	{
		_0024Dhb._0024tUd(_1, _1, _1, _1, _1, _1, out _1);
	}

	public void _0024TUd(CliqueChallengeEventInfo _1)
	{
		_0024Dhb._0024TUd(_1);
	}

	public void _0024uUd(List<CliqueChallengeEventInfo> _1)
	{
		_0024Dhb._0024uUd(_1);
	}

	public void _0024UUd(List<CliqueChallengeCliqueType> _1, int _1, List<BagItem> _1)
	{
		_0024Dhb._0024UUd(_1, _1, _1);
	}

	public void _0024vUd(List<BagItem> _1)
	{
		_0024Dhb._0024vUd(_1);
	}

	public CliqueChallengeEventInfo _0024VUd(int _1)
	{
		return _0024Dhb._0024VUd(_1);
	}

	public CliqueChallenge _0024wUd()
	{
		return _0024Dhb._0024wUd();
	}

	public int _0024WUd()
	{
		return _0024Dhb._0024WUd();
	}

	public int _0024xUd()
	{
		return _0024Dhb._0024xUd();
	}

	public CliqueChallengeCollectLimitOpenInfo _0024XUd(CliqueChallengeCliqueType _1)
	{
		return _0024Dhb._0024XUd(_1);
	}

	public void _0024yUd(int _1, List<BagItem> _1)
	{
		_0024Dhb._0024yUd(_1, _1);
	}

	public void _0024YUd(int _1, int _1, List<BagItem> _1)
	{
		_0024Dhb._0024YUd(_1, _1, _1);
	}

	public void _0024ACD(int _1)
	{
		_0024fhb._0024ACD(_1);
	}

	public void _0024bCD(int _1, bool _1, BattleRecord _1, List<int> _1)
	{
		_0024fhb._0024bCD(_1, _1, _1, _1);
	}

	public void _0024BCD(out int _1, out int _1)
	{
		_0024fhb._0024BCD(out _1, out _1);
	}

	public void _0024izd(int _1, IDictionary<int, int> _1, IEnumerable<PrizeRecord> _1, int _1)
	{
		_0024Ehb._0024izd(_1, _1, _1, _1);
	}

	public bool _0024JXd(JewelryPlanInfo _1)
	{
		return _0024Fhb._0024JXd(_1);
	}

	public bool _0024kXd(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024KXd(int _1, int _1)
	{
		return _0024Fhb._0024KXd(_1, _1);
	}

	public int _0024NdD()
	{
		return _0024ghb._0024NdD();
	}

	public void _0024odD(int _1, int _1, IEnumerable<int> _1)
	{
		_0024ghb._0024odD(_1, _1, _1);
	}

	public void _0024OdD(bool _1, TianDiZhanJiChallengeLevelInfo _1, BattleResultStatInfo _1)
	{
		_0024ghb._0024OdD(_1, _1, _1);
	}

	public void _0024pdD(int _1)
	{
		_0024ghb._0024pdD(_1);
	}

	public int _0024PdD(TianDiZhanJiChallengeLevelInfo _1)
	{
		return _0024ghb._0024PdD(_1);
	}

	public void _0024kCD(List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024kCD(_1);
	}

	public void _0024KCD()
	{
		_0024hhb._0024KCD();
	}

	public void _0024lCD(List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024lCD(_1);
	}

	public void _0024LCD(List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024LCD(_1);
	}

	public void _0024mCD(Grid2D _1, List<int> _1, int _1)
	{
		_0024hhb._0024mCD(_1, _1, _1);
	}

	public void _0024MCD(Grid2D _1, BattleRecord _1, TearlessGateBattleFinishResult _1)
	{
		_0024hhb._0024MCD(_1, _1, _1);
	}

	public void _0024nCD(List<BagItem> _1)
	{
		_0024hhb._0024nCD(_1);
	}

	public void _0024NCD(List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024NCD(_1);
	}

	public void _0024oCD()
	{
		_0024hhb._0024oCD();
	}

	public void _0024OCD(TearlessGateGameInfo _1)
	{
		_0024hhb._0024OCD(_1);
	}

	public TearlessGateGameInfo _0024pCD()
	{
		return _0024hhb._0024pCD();
	}

	public TearlessGateLevelInfo _0024PCD()
	{
		return _0024hhb._0024PCD();
	}

	public TearlessGateGridInfo[,] _0024qCD()
	{
		return _0024hhb._0024qCD();
	}

	public HashSet<int> _0024QCD()
	{
		return _0024hhb._0024QCD();
	}

	public int _0024rCD()
	{
		return _0024hhb._0024rCD();
	}

	public bool _0024RCD(Grid2D _1, int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		return _0024hhb._0024RCD(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<TearlessGateStoreItem> _0024sCD(Grid2D _1)
	{
		return _0024hhb._0024sCD(_1);
	}

	public bool _0024tCD(int _1, int _1, List<TearlessGateResultInfo> _1, out int _1)
	{
		return _0024hhb._0024tCD(_1, _1, _1, out _1);
	}

	public IEnumerable<TearlessGateStoreItem> _0024TCD()
	{
		return _0024hhb._0024TCD();
	}

	public bool _0024uCD(List<TearlessGateStoreItem> _1)
	{
		return _0024hhb._0024uCD(_1);
	}

	public TearlessGateStoreItem _0024SCD(Grid2D _1, int _1)
	{
		return _0024hhb._0024SCD(_1, _1);
	}

	public void _0024UCD(int _1, Grid2D _1, List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024UCD(_1, _1, _1);
	}

	public bool _0024vCD(int _1, Grid2D _1, out int _1)
	{
		return _0024hhb._0024vCD(_1, _1, out _1);
	}

	public bool _0024jdD(int _1, out int _1)
	{
		return _0024hhb._0024jdD(_1, out _1);
	}

	public void _0024JdD(int _1)
	{
		_0024hhb._0024JdD(_1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024kdD(int _1)
	{
		return _0024hhb._0024kdD(_1);
	}

	public ConfigDataTearlessGateFacultyLevelInfo _0024KdD(int _1, out int _1)
	{
		return _0024hhb._0024KdD(_1, out _1);
	}

	public int _0024ldD(int _1)
	{
		return _0024hhb._0024ldD(_1);
	}

	public int _0024LdD(ConfigDataTearlessGateFacultyInfo _1)
	{
		return _0024hhb._0024LdD(_1);
	}

	public bool _0024mdD(ConfigDataTearlessGateFacultyLevelInfo _1)
	{
		return _0024hhb._0024mdD(_1);
	}

	public void _0024zCD(int _1)
	{
		_0024hhb._0024zCD(_1);
	}

	public void _0024ZCD(int _1)
	{
		_0024hhb._0024ZCD(_1);
	}

	public void _0024adD(int _1, int _1)
	{
		_0024hhb._0024adD(_1, _1);
	}

	public bool _0024AdD(int _1)
	{
		return _0024hhb._0024AdD(_1);
	}

	public bool _0024bdD(int _1)
	{
		return _0024hhb._0024bdD(_1);
	}

	public bool _0024BdD(int _1)
	{
		return _0024hhb._0024BdD(_1);
	}

	public int _0024cdD(int _1)
	{
		return _0024hhb._0024cdD(_1);
	}

	public bool _0024CdD(int _1, int _1)
	{
		return _0024hhb._0024CdD(_1, _1);
	}

	public IEnumerable<int> _0024WCD()
	{
		return _0024hhb._0024WCD();
	}

	public int _0024xCD(int _1, int _1 = 0)
	{
		return _0024hhb._0024xCD(_1, _1);
	}

	public int _0024XCD(int _1)
	{
		return _0024hhb._0024XCD(_1);
	}

	public int _0024yCD(int _1, int _1 = 0)
	{
		return _0024hhb._0024yCD(_1, _1);
	}

	public int _0024YCD(int _1)
	{
		return _0024hhb._0024YCD(_1);
	}

	public ITearlessGateBuf _0024ddD(int _1)
	{
		return _0024hhb._0024ddD(_1);
	}

	public void _0024DdD(int _1, Grid2D _1, int _1, List<TearlessGateResultInfo> _1)
	{
		_0024hhb._0024DdD(_1, _1, _1, _1);
	}

	public int _0024edD(int _1)
	{
		return _0024hhb._0024edD(_1);
	}

	public int _0024EdD()
	{
		return _0024hhb._0024EdD();
	}

	public void _0024MdD(List<TianDiJourneyMilestoneRankQueryItem> _1)
	{
		_0024Ghb._0024MdD(_1);
	}

	public void _0024ndD(List<TianDiJourneyAbyssChallengeHardItem> _1)
	{
		_0024Ghb._0024ndD(_1);
	}

	public void _0024yvd(int _1, List<DunHuangMuralRegionInfo> _1)
	{
		_0024Hhb._0024yvd(_1, _1);
	}

	public void _0024Yvd(int _1)
	{
		_0024Hhb._0024Yvd(_1);
	}

	public void _0024vwd(int _1, int _1, List<int> _1)
	{
		_0024ihb._0024vwd(_1, _1, _1);
	}

	public void _0024Vwd(List<FishScoreInfo> _1)
	{
		_0024ihb._0024Vwd(_1);
	}

	public int _0024wwd(int _1)
	{
		return _0024ihb._0024wwd(_1);
	}

	public bool _0024Wwd(int _1)
	{
		return _0024ihb._0024Wwd(_1);
	}

	public bool _0024xwd()
	{
		return _0024ihb._0024xwd();
	}

	public FishScoreInfo _0024Xwd()
	{
		return _0024ihb._0024Xwd();
	}

	public void _0024awd(int _1)
	{
		_0024Ihb._0024awd(_1);
	}

	public void _0024Awd(int _1, int _1)
	{
		_0024Ihb._0024Awd(_1, _1);
	}

	public void _0024bwd(int _1)
	{
		_0024Ihb._0024bwd(_1);
	}

	public void _0024Bwd(int _1, int _1)
	{
		_0024Ihb._0024Bwd(_1, _1);
	}

	public void _0024cwd(int _1, int _1)
	{
		_0024Ihb._0024cwd(_1, _1);
	}

	public void _0024Cwd(int _1, int _1, int _1)
	{
		_0024Ihb._0024Cwd(_1, _1, _1);
	}

	public void _0024dwd(int _1, int _1, int _1)
	{
		_0024Ihb._0024dwd(_1, _1, _1);
	}

	public void _0024Dwd(int _1, int _1, List<BagItem> _1, out Dictionary<int, int> _1, out int _1)
	{
		_0024Ihb._0024Dwd(_1, _1, _1, out _1, out _1);
	}

	public void _0024Ewd(int _1, int _1)
	{
		_0024Ihb._0024Ewd(_1, _1);
	}

	public FaBaoFormationSetupActor _0024ewd(int _1)
	{
		return _0024Ihb._0024ewd(_1);
	}

	public bool _0024fwd(BattleType _1, List<int> _1, out List<ConfigDataFaBaoAttachEnergyActivityInfo> _1, out int _1)
	{
		return _0024Ihb._0024fwd(_1, _1, out _1, out _1);
	}

	public void _0024Fwd(Dictionary<int, int> _1)
	{
		_0024Ihb._0024Fwd(_1);
	}

	public int _0024gwd()
	{
		return _0024Ihb._0024gwd();
	}

	public IFaBaoActor _0024hwd(int _1, int _1)
	{
		return _0024Ihb._0024hwd(_1, _1);
	}

	public IFaBaoActor _0024Hwd(int _1, int _1, Dictionary<int, int> _1)
	{
		return _0024Ihb._0024Hwd(_1, _1, _1);
	}

	public void _0024keD(int _1, int _1, bool _1, int _1)
	{
		_0024jhb._0024keD(_1, _1, _1, _1);
	}

	public void _0024KeD(int _1, int _1, bool _1, int _1)
	{
		_0024jhb._0024KeD(_1, _1, _1, _1);
	}

	public void _0024leD(int _1, List<BagItem> _1)
	{
		_0024jhb._0024leD(_1, _1);
	}

	public YunShanActorInfo _0024LeD(int _1, int _1)
	{
		return _0024jhb._0024LeD(_1, _1);
	}

	public IEnumerable<YunShanActorInfo> _0024meD(int _1)
	{
		return _0024jhb._0024meD(_1);
	}

	public new bool _0024DFD(int _1, int _1)
	{
		return _0024jhb._0024DFD(_1, _1);
	}

	public void _0024MeD(int _1, int _1)
	{
		_0024jhb._0024MeD(_1, _1);
	}

	public void _0024neD(int _1, List<BagItem> _1, YunShanEventBattleResult _1)
	{
		_0024jhb._0024neD(_1, _1, _1);
	}

	public IEnumerable<YunShanGuardInfo> _0024NeD(int _1)
	{
		return _0024jhb._0024NeD(_1);
	}

	public YunShanGuardInfo _0024oeD(int _1, int _1)
	{
		return _0024jhb._0024oeD(_1, _1);
	}

	public void _0024OeD(int _1, int _1, ushort _1, int _1)
	{
		_0024jhb._0024OeD(_1, _1, _1, _1);
	}

	public void _0024peD(int _1, int _1, ushort _1)
	{
		_0024jhb._0024peD(_1, _1, _1);
	}

	public void _0024PeD(int _1, int _1)
	{
		_0024jhb._0024PeD(_1, _1);
	}

	public void _0024qeD(int _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024jhb._0024qeD(_1, _1, _1, _1);
	}

	public void _0024QeD(int _1, List<BagItem> _1)
	{
		_0024jhb._0024QeD(_1, _1);
	}

	public YunShanClientData _0024reD(int _1)
	{
		return _0024jhb._0024reD(_1);
	}

	public void _0024ReD(int _1, YunShanRefineDemonSingleGameStatistic _1)
	{
		_0024jhb._0024ReD(_1, _1);
	}

	public void _0024ltd(int _1)
	{
		_0024Jhb._0024ltd(_1);
	}

	public List<int> _0024Ltd()
	{
		return _0024Jhb._0024Ltd();
	}

	public bool _0024mtd(int _1)
	{
		return _0024Jhb._0024mtd(_1);
	}

	public void _0024gzd(int _1, int _1)
	{
		_0024khb._0024gzd(_1, _1);
	}

	public bool _0024VCD()
	{
		return _0024hhb._0024VCD();
	}

	public bool _0024wCD()
	{
		return _0024hhb._0024wCD();
	}

	public bool _0024fdD()
	{
		return _0024hhb._0024fdD();
	}

	public IEnumerable<Grid2D> _0024FdD(SkillFormType _1, Grid2D _1)
	{
		return _0024hhb._0024FdD(_1, _1);
	}

	public bool _0024lvd(int _1, out int _1, out int _1, out int _1)
	{
		return _0024Khb._0024lvd(_1, out _1, out _1, out _1);
	}

	public int _0024Lvd(long _1)
	{
		return _0024Khb._0024Lvd(_1);
	}

	public int _0024mvd(long _1)
	{
		return _0024Khb._0024mvd(_1);
	}

	public void _0024Mvd(bool _1, List<CustomizedCharacterInfo> _1)
	{
		_0024Khb._0024Mvd(_1, _1);
	}

	public void _0024Nvd()
	{
		_0024Khb._0024Nvd();
	}

	public void _0024ovd()
	{
		_0024Khb._0024ovd();
	}

	public void _0024nvd(List<CustomizedCharacterInfo> _1)
	{
		_0024Khb._0024nvd(_1);
	}

	public void _0024Ovd(int _1, int _1, bool _1, bool _1)
	{
		_0024Khb._0024Ovd(_1, _1, _1, _1);
	}

	public void _0024pvd(int _1, int _1, bool _1, bool _1)
	{
		_0024Khb._0024pvd(_1, _1, _1, _1);
	}

	public void _0024Pvd(int _1, long _1)
	{
		_0024Khb._0024Pvd(_1, _1);
	}

	public void _0024qvd(int _1, CharacterEquipType _1)
	{
		_0024Khb._0024qvd(_1, _1);
	}

	public void _0024Qvd(int _1, long _1, int _1)
	{
		_0024Khb._0024Qvd(_1, _1, _1);
	}

	public void _0024rvd(int _1, long _1)
	{
		_0024Khb._0024rvd(_1, _1);
	}

	public void _0024HAD(List<long> _1)
	{
		_0024lhb._0024HAD(_1);
	}

	public void _0024iAD(List<KeyValuePair<int, int>> _1)
	{
		_0024lhb._0024iAD(_1);
	}

	public void _0024IAD(Dictionary<int, DateTime> _1)
	{
		_0024lhb._0024IAD(_1);
	}

	public void _0024jAD(int _1)
	{
		_0024lhb._0024jAD(_1);
	}

	public int _0024JAD(int _1)
	{
		return _0024lhb._0024JAD(_1);
	}

	public bool _0024kAD(int _1)
	{
		return _0024lhb._0024kAD(_1);
	}

	public void _0024KAD(int _1)
	{
		_0024lhb._0024KAD(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024lAD()
	{
		return _0024lhb._0024lAD();
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024LAD(int _1)
	{
		return _0024lhb._0024LAD(_1);
	}

	public int _0024mAD()
	{
		return _0024lhb._0024mAD();
	}

	public List<SBSectHuanShouCrystalInstance> _0024MAD()
	{
		return _0024lhb._0024MAD();
	}

	public void _0024xaD(List<SBSectChallengeReportInfo> _1)
	{
		_0024lhb._0024xaD(_1);
	}

	public DateTime _0024yaD()
	{
		return _0024lhb._0024yaD();
	}

	public bool _0024EaD(int _1, out int _1, out int _1, out int _1)
	{
		return _0024lhb._0024EaD(_1, out _1, out _1, out _1);
	}

	public int _0024faD(long _1)
	{
		return _0024lhb._0024faD(_1);
	}

	public int _0024FaD(long _1)
	{
		return _0024lhb._0024FaD(_1);
	}

	public int _0024gaD()
	{
		return _0024lhb._0024gaD();
	}

	public void _0024GaD(bool _1, List<SBSectCharacterInfo> _1)
	{
		_0024lhb._0024GaD(_1, _1);
	}

	public void _0024haD()
	{
		_0024lhb._0024haD();
	}

	public void _0024HaD()
	{
		_0024lhb._0024HaD();
	}

	public void _0024iaD(int _1)
	{
		_0024lhb._0024iaD(_1);
	}

	public void _0024IaD(int _1)
	{
		_0024lhb._0024IaD(_1);
	}

	public void _0024jaD(Dictionary<int, int> _1)
	{
		_0024lhb._0024jaD(_1);
	}

	public void _0024JaD(int _1, int _1)
	{
		_0024lhb._0024JaD(_1, _1);
	}

	public void _0024NaD(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024lhb._0024NaD(_1, _1, _1);
	}

	public void _0024naD(int _1, SBSectSeasonStage _1, int _1)
	{
		_0024lhb._0024naD(_1, _1, _1);
	}

	public void _0024kaD(int _1, int _1, bool _1, bool _1)
	{
		_0024lhb._0024kaD(_1, _1, _1, _1);
	}

	public void _0024KaD(int _1, int _1, bool _1, bool _1)
	{
		_0024lhb._0024KaD(_1, _1, _1, _1);
	}

	public void _0024laD(int _1, long _1)
	{
		_0024lhb._0024laD(_1, _1);
	}

	public void _0024LaD(int _1, CharacterEquipType _1)
	{
		_0024lhb._0024LaD(_1, _1);
	}

	public void _0024maD(int _1, long _1, int _1)
	{
		_0024lhb._0024maD(_1, _1, _1);
	}

	public void _0024MaD(int _1, long _1)
	{
		_0024lhb._0024MaD(_1, _1);
	}

	public void _0024oaD(int _1, SBSectSeasonStage _1)
	{
		_0024lhb._0024oaD(_1, _1);
	}

	public void _0024OaD(int _1)
	{
		_0024lhb._0024OaD(_1);
	}

	public void _0024paD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1)
	{
		_0024lhb._0024paD(_1, _1, _1, _1, _1);
	}

	public void _0024PaD(ulong _1, bool _1)
	{
		_0024lhb._0024PaD(_1, _1);
	}

	public void _0024qaD(ulong _1, SBSectDefenceInfo _1, SBSectDefencePlayerSummaryInfo _1, DateTime _1, int _1, ulong _1)
	{
		_0024lhb._0024qaD(_1, _1, _1, _1, _1, _1);
	}

	public void _0024QaD(int _1, List<BagItem> _1)
	{
		_0024lhb._0024QaD(_1, _1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024raD()
	{
		return _0024lhb._0024raD();
	}

	public bool _0024XaD()
	{
		return _0024lhb._0024XaD();
	}

	public void _0024AAD(long _1, List<ItemInfo> _1, int _1)
	{
		_0024lhb._0024AAD(_1, _1, _1);
	}

	public void _0024bAD(long _1, List<int> _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		_0024lhb._0024bAD(_1, _1, _1, _1);
	}

	public void _0024BAD(long _1, int _1, SBSectHuanShouCrystalTermInfo _1)
	{
		_0024lhb._0024BAD(_1, _1, _1);
	}

	public void _0024cAD(long _1, bool _1)
	{
		_0024lhb._0024cAD(_1, _1);
	}

	public void _0024CAD(int _1, int _1, long _1)
	{
		_0024lhb._0024CAD(_1, _1, _1);
	}

	public void _0024dAD(int _1, int _1)
	{
		_0024lhb._0024dAD(_1, _1);
	}

	public void _0024DAD(int _1, int _1)
	{
		_0024lhb._0024DAD(_1, _1);
	}

	public void _0024eAD(int _1, string _1)
	{
		_0024lhb._0024eAD(_1, _1);
	}

	public void _0024EAD(int _1)
	{
		_0024lhb._0024EAD(_1);
	}

	public void _0024fAD(int _1, int _1)
	{
		_0024lhb._0024fAD(_1, _1);
	}

	public void _0024FAD(int _1, string _1)
	{
		_0024lhb._0024FAD(_1, _1);
	}

	public void _0024gAD(int _1, int _1)
	{
		_0024lhb._0024gAD(_1, _1);
	}

	public void _0024GAD(int _1)
	{
		_0024lhb._0024GAD(_1);
	}

	public void _0024hAD(int _1)
	{
		_0024lhb._0024hAD(_1);
	}

	public void _0024RaD()
	{
		_0024lhb._0024RaD();
	}

	public IEnumerable<SBSectCityInfo> _0024saD()
	{
		return _0024lhb._0024saD();
	}

	public bool _0024SaD()
	{
		return _0024lhb._0024SaD();
	}

	public void _0024taD(List<BagItem> _1)
	{
		_0024lhb._0024taD(_1);
	}

	public SBSectDefenceInfo _0024TaD()
	{
		return _0024lhb._0024TaD();
	}

	public void _0024uaD(SBSectCityDefenceSimpleInfo _1)
	{
		_0024lhb._0024uaD(_1);
	}

	public void _0024UaD(int _1, int _1)
	{
		_0024lhb._0024UaD(_1, _1);
	}

	public void _0024vaD(int _1, SBSectAttackCityBattleResult _1, BattleRecord _1, out List<int> _1)
	{
		_0024lhb._0024vaD(_1, _1, _1, out _1);
	}

	public void _0024VaD()
	{
		_0024lhb._0024VaD();
	}

	public void _0024waD(bool _1)
	{
		_0024lhb._0024waD(_1);
	}

	public bool _0024WaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		return _0024lhb._0024WaD(out _1, out _1);
	}

	public void _0024YaD(int _1, int _1)
	{
		_0024lhb._0024YaD(_1, _1);
	}

	public void _0024zaD(int _1)
	{
		_0024lhb._0024zaD(_1);
	}

	public bool _0024ZaD(out FormationPlayerInfo _1, out List<PlayerTeamBattleFormationInfo.Item> _1)
	{
		return _0024lhb._0024ZaD(out _1, out _1);
	}

	public void _0024fzd(int _1, int _1)
	{
		_0024Lhb._0024fzd(_1, _1);
	}

	public PreviewLevelBattleFinishInterfaceInfo _0024Fzd(int _1, int _1, BattleRecord _1, bool _1, List<int> _1, List<BagItem> _1, List<BagItem> _1)
	{
		return _0024Lhb._0024Fzd(_1, _1, _1, _1, _1, _1, _1);
	}

	public SouShenCharacterMonsterRefinerCard _0024ibD(int _1)
	{
		return _0024mhb._0024ibD(_1);
	}

	public SouShenCharacterCard _0024IbD(int _1)
	{
		return _0024mhb._0024IbD(_1);
	}

	public SouShenMonsterCard _0024jbD(int _1)
	{
		return _0024mhb._0024jbD(_1);
	}

	public SouShenSpellCard _0024JbD(int _1)
	{
		return _0024mhb._0024JbD(_1);
	}

	public int _0024kbD(int _1)
	{
		return _0024mhb._0024kbD(_1);
	}

	public bool _0024KbD(int _1, out SouShenCharacterMonsterRefinerCard _1, out List<SouShenCharacterCard> _1, out List<SouShenMonsterCard> _1, out List<SouShenSpellCard> _1)
	{
		return _0024mhb._0024KbD(_1, out _1, out _1, out _1, out _1);
	}

	public SouShenCharacterCard _0024lbD(int _1, int _1)
	{
		return _0024mhb._0024lbD(_1, _1);
	}

	public IStaticActor _0024LbD(int _1, int _1)
	{
		return _0024mhb._0024LbD(_1, _1);
	}

	public IStaticActor _0024mbD(int _1)
	{
		return _0024mhb._0024mbD(_1);
	}

	public IStaticActor _0024MbD(int _1)
	{
		return _0024mhb._0024MbD(_1);
	}

	public IStaticActor _0024nbD(int _1)
	{
		return _0024mhb._0024nbD(_1);
	}

	public IStaticActor _0024hbD(int _1)
	{
		return _0024mhb._0024hbD(_1);
	}

	public IStaticActor _0024HbD(int _1)
	{
		return _0024mhb._0024HbD(_1);
	}

	public SouShenCharacterMonsterRefinerCard _0024NbD(int _1)
	{
		return _0024mhb._0024NbD(_1);
	}

	public SouShenMonsterCard _0024obD(int _1, int _1)
	{
		return _0024mhb._0024obD(_1, _1);
	}

	public SouShenSpellCard _0024ObD(int _1, int _1)
	{
		return _0024mhb._0024ObD(_1, _1);
	}

	public IEnumerable<SouShenCharacterMonsterRefinerCard> _0024pbD()
	{
		return _0024mhb._0024pbD();
	}

	public IEnumerable<int> _0024PbD()
	{
		return _0024mhb._0024PbD();
	}

	public IEnumerable<SouShenCharacterCard> _0024qbD()
	{
		return _0024mhb._0024qbD();
	}

	public IEnumerable<int> _0024QbD()
	{
		return _0024mhb._0024QbD();
	}

	public IEnumerable<SouShenMonsterCard> _0024rbD()
	{
		return _0024mhb._0024rbD();
	}

	public IEnumerable<int> _0024RbD()
	{
		return _0024mhb._0024RbD();
	}

	public IEnumerable<SouShenSpellCard> _0024sbD()
	{
		return _0024mhb._0024sbD();
	}

	public IEnumerable<int> _0024SbD()
	{
		return _0024mhb._0024SbD();
	}

	public void _0024tbD(SouShenCardGroupInfo _1)
	{
		_0024mhb._0024tbD(_1);
	}

	public void _0024TbD(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024mhb._0024TbD(_1, _1, _1, _1);
	}

	public void _0024ubD(bool _1, int _1, int _1, bool _1)
	{
		_0024mhb._0024ubD(_1, _1, _1, _1);
	}

	public void _0024UbD(int _1, string _1)
	{
		_0024mhb._0024UbD(_1, _1);
	}

	public void _0024vbD(int _1, List<int> _1)
	{
		_0024mhb._0024vbD(_1, _1);
	}

	public void _0024wbD(List<int> _1)
	{
		_0024mhb._0024wbD(_1);
	}

	public void _0024WbD(int _1, int _1, int _1, bool _1, bool _1)
	{
		_0024mhb._0024WbD(_1, _1, _1, _1, _1);
	}

	public void _0024xbD(int _1)
	{
		_0024mhb._0024xbD(_1);
	}

	public void _0024XbD(int _1, List<int> _1)
	{
		_0024mhb._0024XbD(_1, _1);
	}

	public void _0024ybD(List<int> _1, List<BagItem> _1)
	{
		_0024mhb._0024ybD(_1, _1);
	}

	public void _0024YbD(int _1, SouShenCardGroupExportInfo _1)
	{
		_0024mhb._0024YbD(_1, _1);
	}

	public void _0024zbD(List<int> _1, DateTime _1)
	{
		_0024mhb._0024zbD(_1, _1);
	}

	public IEnumerable<SouShenMissionNPCInfo> _0024ZbD()
	{
		return _0024mhb._0024ZbD();
	}

	public void _0024aBD(int _1)
	{
		_0024mhb._0024aBD(_1);
	}

	public IEnumerable<SouShenBossChallengeInfo> _0024ABD()
	{
		return _0024mhb._0024ABD();
	}

	public void _0024CBD(bool _1, int _1, int _1, int _1)
	{
		_0024mhb._0024CBD(_1, _1, _1, _1);
	}

	public void _0024dBD(BattleRecord _1, SouShenBattleResultInfo _1)
	{
		_0024mhb._0024dBD(_1, _1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024bBD()
	{
		return _0024mhb._0024bBD();
	}

	public void _0024BBD(int _1)
	{
		_0024mhb._0024BBD(_1);
	}

	public int _0024cBD()
	{
		return _0024mhb._0024cBD();
	}

	public void _0024CbD(SouShenAchieveType _1)
	{
		_0024mhb._0024CbD(_1);
	}

	public void _0024dbD(int _1)
	{
		_0024mhb._0024dbD(_1);
	}

	public bool _0024DbD(int _1)
	{
		return _0024mhb._0024DbD(_1);
	}

	public bool _0024ebD(int _1)
	{
		return _0024mhb._0024ebD(_1);
	}

	public bool _0024EbD(int _1, SouShenExploreEventUnlockCondition _1)
	{
		return _0024mhb._0024EbD(_1, _1);
	}

	public bool _0024fbD(int _1, out DateTime _1)
	{
		return _0024mhb._0024fbD(_1, out _1);
	}

	public void _0024FbD(int _1, List<BagItem> _1)
	{
		_0024mhb._0024FbD(_1, _1);
	}

	public bool _0024gbD(int _1, out SouShenExploreClientData _1)
	{
		return _0024mhb._0024gbD(_1, out _1);
	}

	public void _0024DBD(List<BagItem> _1)
	{
		_0024mhb._0024DBD(_1);
	}

	public void _0024eBD(SouShenPVPBattleReportInfo _1)
	{
		_0024mhb._0024eBD(_1);
	}

	public IEnumerable<SouShenPVPBattleReportInfo> _0024EBD()
	{
		return _0024mhb._0024EBD();
	}

	public void _0024fBD(SouShenCardPoolInfo _1, int _1, List<int> _1, List<int> _1, int _1)
	{
		_0024mhb._0024fBD(_1, _1, _1, _1, _1);
	}

	public void _0024FBD(int _1)
	{
		_0024mhb._0024FBD(_1);
	}

	public void _0024gBD(int _1)
	{
		_0024mhb._0024gBD(_1);
	}

	public IEnumerable<ConfigDataSouShenSelectCardPoolInfo> _0024GBD()
	{
		return _0024mhb._0024GBD();
	}

	public bool _0024hBD()
	{
		return _0024mhb._0024hBD();
	}

	public int _0024HBD()
	{
		return _0024mhb._0024HBD();
	}

	public int _0024iBD()
	{
		return _0024mhb._0024iBD();
	}

	public void _0024WSd(int _1, int _1, List<int> _1, DateTime _1, int _1)
	{
		_0024Mhb._0024WSd(_1, _1, _1, _1, _1);
	}

	public void _0024xSd()
	{
		_0024Mhb._0024xSd();
	}

	public void _0024XSd(GameFunctionType _1, bool _1)
	{
		_0024Mhb._0024XSd(_1, _1);
	}

	public void _0024ySd(GameFunctionType _1)
	{
		_0024Mhb._0024ySd(_1);
	}

	public void _0024YSd(int _1)
	{
		_0024Mhb._0024YSd(_1);
	}

	public void _0024zSd(int _1)
	{
		_0024Mhb._0024zSd(_1);
	}

	public void _0024ZSd()
	{
		_0024Mhb._0024ZSd();
	}

	public void _0024atd(AppointCompleteInfo _1)
	{
		_0024Mhb._0024atd(_1);
	}

	public AppointInfo _0024Atd()
	{
		return _0024Mhb._0024Atd();
	}

	public int _0024btd()
	{
		return _0024Mhb._0024btd();
	}

	public int _0024Btd()
	{
		return _0024Mhb._0024Btd();
	}

	public List<GameFunctionType> _0024ctd()
	{
		return _0024Mhb._0024ctd();
	}

	public GameFunctionType _0024Ctd()
	{
		return _0024Mhb._0024Ctd();
	}

	public void _0024zDD(XiyouGameInfo _1)
	{
		_0024nhb._0024zDD(_1);
	}

	public void _0024ZDD()
	{
		_0024nhb._0024ZDD();
	}

	public void _0024aeD(XiyouWayPointInfo _1)
	{
		_0024nhb._0024aeD(_1);
	}

	public void _0024AeD(int _1, List<int> _1)
	{
		_0024nhb._0024AeD(_1, _1);
	}

	public void _0024beD(int _1, List<int> _1, XiyouEventInfo _1)
	{
		_0024nhb._0024beD(_1, _1, _1);
	}

	public void _0024BeD(List<XiyouGetRewardReqParam> _1)
	{
		_0024nhb._0024BeD(_1);
	}

	public void _0024ceD(XiyouOpenedCardPackInfo _1, int _1, int _1)
	{
		_0024nhb._0024ceD(_1, _1, _1);
	}

	public void _0024CeD(List<int> _1)
	{
		_0024nhb._0024CeD(_1);
	}

	public void _0024deD(int _1, int _1)
	{
		_0024nhb._0024deD(_1, _1);
	}

	public void _0024DeD(BattleRecord _1, XiyouWayPointBattleResultInfo _1)
	{
		_0024nhb._0024DeD(_1, _1);
	}

	public void _0024eeD(int _1, XiyouGameRecordInfo _1)
	{
		_0024nhb._0024eeD(_1, _1);
	}

	public void _0024EeD(int _1)
	{
		_0024nhb._0024EeD(_1);
	}

	public int _0024feD()
	{
		return _0024nhb._0024feD();
	}

	public int _0024FeD()
	{
		return _0024nhb._0024FeD();
	}

	public int _0024geD()
	{
		return _0024nhb._0024geD();
	}

	public XiyouGameRecordInfo _0024GeD()
	{
		return _0024nhb._0024GeD();
	}

	public DateTime _0024heD(int _1)
	{
		return _0024nhb._0024heD(_1);
	}

	public void _0024HeD(int _1, int _1, int _1)
	{
		_0024nhb._0024HeD(_1, _1, _1);
	}

	public void _0024ieD(BattleRecord _1, XiyouBossBattleResultInfo _1)
	{
		_0024nhb._0024ieD(_1, _1);
	}

	public void _0024IeD(int _1, int _1)
	{
		_0024nhb._0024IeD(_1, _1);
	}

	public bool _0024jeD(int _1, int _1, out int _1)
	{
		return _0024nhb._0024jeD(_1, _1, out _1);
	}

	public bool _0024FVd(EquipSeparatorType _1)
	{
		return _0024Nhb._0024FVd(_1);
	}

	public void _0024gVd(EquipSeparatorType _1)
	{
		_0024Nhb._0024gVd(_1);
	}

	public void _0024HVd(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1)
	{
		_0024Nhb._0024HVd(_1, _1, _1, _1, _1);
	}

	public void _0024iVd(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out List<int> _1)
	{
		_0024Nhb._0024iVd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024IVd(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out List<int> _1)
	{
		_0024Nhb._0024IVd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024jVd(EquipSeparatorType _1, int _1, int _1, int _1, bool _1)
	{
		_0024Nhb._0024jVd(_1, _1, _1, _1, _1);
	}

	public void _0024JVd(EquipSeparatorType _1, int _1, int _1)
	{
		_0024Nhb._0024JVd(_1, _1, _1);
	}

	public void _0024kVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024Nhb._0024kVd(_1, _1, _1, out _1);
	}

	public void _0024KVd(EquipSeparatorType _1, int _1, int _1, out List<int> _1)
	{
		_0024Nhb._0024KVd(_1, _1, _1, out _1);
	}

	public void _0024lVd(EquipSeparatorType _1, int _1, bool _1, int _1, int _1, out int _1)
	{
		_0024Nhb._0024lVd(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024GVd(EquipSeparatorType _1)
	{
		_0024Nhb._0024GVd(_1);
	}

	public void _0024hVd(EquipSeparatorType _1, int _1, bool _1)
	{
		_0024Nhb._0024hVd(_1, _1, _1);
	}

	public IEnumerable<IStaticActor> _0024LVd(EquipSeparatorType _1)
	{
		return _0024Nhb._0024LVd(_1);
	}

	public IEnumerable<IStaticActor> _0024mVd(EquipSeparatorType _1)
	{
		return _0024Nhb._0024mVd(_1);
	}

	public int _0024MVd(EquipSeparatorType _1, long _1)
	{
		return _0024Nhb._0024MVd(_1, _1);
	}

	public int _0024nVd(EquipSeparatorType _1, long _1)
	{
		return _0024Nhb._0024nVd(_1, _1);
	}

	public int _0024NVd(EquipSeparatorType _1, int _1, int _1)
	{
		return _0024Nhb._0024NVd(_1, _1, _1);
	}

	public int _0024oVd(EquipSeparatorType _1, int _1, out int _1)
	{
		return _0024Nhb._0024oVd(_1, _1, out _1);
	}

	public bool _0024OVd(EquipSeparatorType _1)
	{
		return _0024Nhb._0024OVd(_1);
	}

	public IEnumerable<int> _0024pVd(EquipSeparatorType _1)
	{
		return _0024Nhb._0024pVd(_1);
	}

	public SoulPlanInfo _0024PVd(EquipSeparatorType _1, int _1)
	{
		return _0024Nhb._0024PVd(_1, _1);
	}

	public bool _0024qVd(EquipSeparatorType _1, int _1, out int _1, out int _1, out int _1)
	{
		return _0024Nhb._0024qVd(_1, _1, out _1, out _1, out _1);
	}

	public bool _0024QVd(EquipSeparatorType _1, IStaticActor _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024Nhb._0024QVd(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024rVd(EquipSeparatorType _1, int _1, int _1, List<int> _1, out int _1)
	{
		return _0024Nhb._0024rVd(_1, _1, _1, _1, out _1);
	}

	public void _0024SZd(int _1)
	{
		_0024Ohb._0024SZd(_1);
	}

	public void _0024tZd(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, List<RiftReviewSectionInfo> _1)
	{
		_0024Ohb._0024tZd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024TZd(RiftChapterDifficult _1, out ItemInfo _1, out int _1, out int _1)
	{
		_0024Ohb._0024TZd(_1, out _1, out _1, out _1);
	}

	public void _0024uZd(int _1, out ItemInfo _1, out int _1, out int _1)
	{
		_0024Ohb._0024uZd(_1, out _1, out _1, out _1);
	}

	public void _0024UZd(int _1)
	{
		_0024Ohb._0024UZd(_1);
	}

	public bool _0024vZd(int _1, out int _1, out int _1)
	{
		return _0024Ohb._0024vZd(_1, out _1, out _1);
	}

	public void _0024mXd(int _1, int _1)
	{
		_0024phb._0024mXd(_1, _1);
	}

	public void _0024MXd(int _1, bool _1, List<BagItem> _1, List<int> _1, BattleRecord _1)
	{
		_0024phb._0024MXd(_1, _1, _1, _1, _1);
	}

	public void _0024nXd(int _1, List<BagItem> _1, List<int> _1)
	{
		_0024phb._0024nXd(_1, _1, _1);
	}

	public void _0024NXd()
	{
		_0024phb._0024NXd();
	}

	public int _0024oXd()
	{
		return _0024phb._0024oXd();
	}

	public HashSet<int> _0024OXd()
	{
		return _0024phb._0024OXd();
	}

	public Dictionary<int, JiuruCompanionEnterInfo> _0024pXd()
	{
		return _0024phb._0024pXd();
	}

	public HashSet<int> _0024PXd()
	{
		return _0024phb._0024PXd();
	}

	public JiuruCompanionEnterInfo _0024qXd(int _1)
	{
		return _0024phb._0024qXd(_1);
	}

	public void _0024ykB(int _1, int _1)
	{
		_0024Phb._0024tDD(_1, _1);
	}

	public void _0024YkB(int _1, int _1, int _1)
	{
		_0024Phb._0024TDD(_1, _1, _1);
	}

	public void _0024zkB(int _1, int _1, bool _1, List<BagItem> _1, List<BagItem> _1, List<RewardSlotKey> _1, int _1, bool _1, List<int> _1, BattleRecord _1, List<int> _1)
	{
		_0024Phb._0024uDD(_1, _1, _1, _1, _1, _1, _1, _1, _1, _1, _1);
	}

	public void _0024ZkB(int _1, int _1, List<BagItem> _1, List<RewardSlotKey> _1, List<int> _1)
	{
		_0024Phb._0024UDD(_1, _1, _1, _1, _1);
	}

	public void _0024aKB(int _1)
	{
		_0024Phb._0024vDD(_1);
	}

	public void _0024AKB(int _1, int _1, int _1)
	{
		_0024Phb._0024VDD(_1, _1, _1);
	}

	public ConfigDataWuDaoCupLevelInfo _0024bKB(int _1, int _1)
	{
		return _0024Phb._0024wDD(_1, _1);
	}

	public int _0024BKB(int _1, int _1)
	{
		return _0024Phb._0024WDD(_1, _1);
	}

	public HashSet<int> _0024cKB(int _1, int _1)
	{
		return _0024Phb._0024xDD(_1, _1);
	}

	public int _0024CKB(int _1)
	{
		return _0024Phb._0024XDD(_1);
	}

	public HashSet<int> _0024dKB(int _1)
	{
		return _0024Phb._0024yDD(_1);
	}

	public IEnumerable<WuDaoCupEntryInfo> _0024DKB()
	{
		return _0024Phb._0024YDD();
	}

	public IEnumerable<ULRBoxInfo> _0024DDD()
	{
		return _0024Qhb._0024DDD();
	}

	public bool _0024eDD(int _1, int _1)
	{
		return _0024Qhb._0024eDD(_1, _1);
	}

	public bool _0024EDD(int _1)
	{
		return _0024Qhb._0024EDD(_1);
	}

	public int _0024fDD(int _1)
	{
		return _0024Qhb._0024fDD(_1);
	}

	public bool _0024Iwd(int _1, int _1)
	{
		return _0024rhb._0024Iwd(_1, _1);
	}

	public void _0024zvd(int _1, bool _1, int _1)
	{
		_0024Rhb._0024zvd(_1, _1, _1);
	}

	public void _0024Zvd(int _1, bool _1, bool _1, List<BagItem> _1, BattleRecord _1)
	{
		_0024Rhb._0024Zvd(_1, _1, _1, _1, _1);
	}

	public void _0024aVd(int _1)
	{
		_0024Rhb._0024aVd(_1);
	}

	public EightDiagramFightRecord _0024AVd(int _1)
	{
		return _0024Rhb._0024AVd(_1);
	}

	public EightDiagramRewardInfo _0024bVd(int _1)
	{
		return _0024Rhb._0024bVd(_1);
	}

	public IEnumerable<int> _0024BVd(int _1)
	{
		return _0024Rhb._0024BVd(_1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024cVd(int _1)
	{
		return _0024Rhb._0024cVd(_1);
	}

	public void _0024jSd(int _1, int _1, List<BagItem> _1)
	{
		_0024shb._0024jSd(_1, _1, _1);
	}

	public void _0024JSd(int _1, int _1)
	{
		_0024shb._0024JSd(_1, _1);
	}

	public void _0024kSd(int _1, BattleRecord _1, BattleResultStatInfo _1, out List<CharSimpleInfo> _1)
	{
		_0024shb._0024kSd(_1, _1, _1, out _1);
	}

	public AbyssReappearLevelInfo _0024KSd(int _1)
	{
		return _0024shb._0024KSd(_1);
	}

	public void _0024Bvd(int _1)
	{
		_0024Shb._0024Bvd(_1);
	}

	public void _0024cvd(int _1, List<int> _1)
	{
		_0024Shb._0024cvd(_1, _1);
	}

	public void _0024Cvd(int _1, int _1)
	{
		_0024Shb._0024Cvd(_1, _1);
	}

	public void _0024dvd(int _1, BattleRecord _1, BattleStatisticsInfo _1, List<int> _1)
	{
		_0024Shb._0024dvd(_1, _1, _1, _1);
	}

	public void _0024Dvd(int _1, List<BagItem> _1)
	{
		_0024Shb._0024Dvd(_1, _1);
	}

	public int _0024evd(int _1)
	{
		return _0024Shb._0024evd(_1);
	}

	public bool _0024Evd(int _1, out int _1)
	{
		return _0024Shb._0024Evd(_1, out _1);
	}

	public IEnumerable<CloudGalleryLevelInfo> _0024fvd(int _1)
	{
		return _0024Shb._0024fvd(_1);
	}

	public bool _0024Fvd(int _1, out int _1)
	{
		return _0024Shb._0024Fvd(_1, out _1);
	}

	public int _0024gvd(int _1)
	{
		return _0024Shb._0024gvd(_1);
	}

	public bool _0024Gvd(int _1, int _1)
	{
		return _0024Shb._0024Gvd(_1, _1);
	}

	public int _0024hvd(int _1, int _1)
	{
		return _0024Shb._0024hvd(_1, _1);
	}

	public FengShenRoundInfo _0024jwd()
	{
		return _0024thb._0024jwd();
	}

	public IStaticActor _0024Jwd(int _1, int _1, int _1)
	{
		return _0024thb._0024Jwd(_1, _1, _1);
	}

	public int _0024kwd(int _1)
	{
		return _0024thb._0024kwd(_1);
	}

	public void _0024Kwd(int _1, int _1)
	{
		_0024thb._0024Kwd(_1, _1);
	}

	public void _0024lwd(out FengShenFinalStatisticsInfo _1)
	{
		_0024thb._0024lwd(out _1);
	}

	public void _0024Lwd(int _1)
	{
		_0024thb._0024Lwd(_1);
	}

	public void _0024mwd(int _1, int _1, bool _1)
	{
		_0024thb._0024mwd(_1, _1, _1);
	}

	public void _0024Mwd(int _1, int _1, bool _1)
	{
		_0024thb._0024Mwd(_1, _1, _1);
	}

	public void _0024nwd(int _1)
	{
		_0024thb._0024nwd(_1);
	}

	public void _0024Nwd(FengShenTrainingInfo _1, IEnumerable<FengShenMapEventInfo> _1)
	{
		_0024thb._0024Nwd(_1, _1);
	}

	public void _0024owd(List<int> _1)
	{
		_0024thb._0024owd(_1);
	}

	public void _0024Owd(int _1)
	{
		_0024thb._0024Owd(_1);
	}

	public void _0024pwd(int _1, bool _1, out FengShenFinalStatisticsInfo _1)
	{
		_0024thb._0024pwd(_1, _1, out _1);
	}

	public void _0024Pwd(FengShenTrainingInfo _1)
	{
		_0024thb._0024Pwd(_1);
	}

	public Dictionary<FengShenTrainingPropertyType, int> _0024qwd(FengShenTrainingInfo _1, List<int> _1)
	{
		return _0024thb._0024qwd(_1, _1);
	}

	public FengShenTrainingEffectMultipleResultInfo _0024Qwd(FengShenTrainingInfo _1, FengShenTrainingExecInstructionInfo _1)
	{
		return _0024thb._0024Qwd(_1, _1);
	}

	public IEnumerable<PlayerTeamBattleFormationInfo.Item> _0024Rwd(int _1)
	{
		return _0024thb._0024Rwd(_1);
	}

	public void _0024rwd(FengShenTrainingInfo _1)
	{
		_0024thb._0024rwd(_1);
	}

	public int _0024DXd(int _1)
	{
		return _0024uhb._0024DXd(_1);
	}

	public HotSpringRoleInfo _0024eXd(int _1)
	{
		return _0024uhb._0024eXd(_1);
	}

	public int _0024EXd()
	{
		return _0024uhb._0024EXd();
	}

	public int _0024fXd()
	{
		return _0024uhb._0024fXd();
	}

	public IEnumerable<int> _0024FXd()
	{
		return _0024uhb._0024FXd();
	}

	public void _0024gXd(int _1, int _1, List<int> _1)
	{
		_0024uhb._0024gXd(_1, _1, _1);
	}

	public void _0024GXd(int _1, HotSpringGameStatisticInfo _1)
	{
		_0024uhb._0024GXd(_1, _1);
	}

	public void _0024hXd()
	{
		_0024uhb._0024hXd();
	}

	public void _0024HXd(int _1, int _1, List<BagItem> _1)
	{
		_0024uhb._0024HXd(_1, _1, _1);
	}

	public void _0024iXd(List<HotSpringBroadcastInfo> _1)
	{
		_0024uhb._0024iXd(_1);
	}

	public bool _0024IXd()
	{
		return _0024uhb._0024IXd();
	}

	public HotSpringBroadcastInfo _0024jXd()
	{
		return _0024uhb._0024jXd();
	}

	public bool _0024Jvd(int _1)
	{
		return _0024Thb._0024Jvd(_1);
	}

	public int _0024kvd()
	{
		return _0024Thb._0024kvd();
	}

	public void _0024daD(WishJewelrySelectResultInfo _1)
	{
		_0024Uhb._0024daD(_1);
	}

	public void _0024DaD(int _1, int _1, int _1)
	{
		_0024Uhb._0024DaD(_1, _1, _1);
	}

	public void _0024eaD(ulong _1, List<BagItem> _1)
	{
		_0024Uhb._0024eaD(_1, _1);
	}

	public void _0024qWd(int _1, int _1, int _1, List<BagItem> _1)
	{
		_0024vhb._0024qWd(_1, _1, _1, _1);
	}

	public void _0024QWd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024vhb._0024QWd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024rWd(int _1, int _1, int _1)
	{
		_0024vhb._0024rWd(_1, _1, _1);
	}

	public void _0024RWd(int _1, int _1, int _1, List<BagItem> _1)
	{
		_0024vhb._0024RWd(_1, _1, _1, _1);
	}

	public void _0024sWd(int _1, int _1, List<BagItem> _1)
	{
		_0024vhb._0024sWd(_1, _1, _1);
	}

	public void _0024SWd(int _1, int _1)
	{
		_0024vhb._0024SWd(_1, _1);
	}

	public void _0024tWd(int _1, int _1, int _1)
	{
		_0024vhb._0024tWd(_1, _1, _1);
	}

	public void _0024TWd(int _1, int _1)
	{
		_0024vhb._0024TWd(_1, _1);
	}

	public void _0024uWd(int _1, int _1)
	{
		_0024vhb._0024uWd(_1, _1);
	}

	public void _0024UWd(int _1, int _1, int _1, bool _1)
	{
		_0024vhb._0024UWd(_1, _1, _1, _1);
	}

	public void _0024vWd(int _1, int _1, int _1, bool _1, List<int> _1)
	{
		_0024vhb._0024vWd(_1, _1, _1, _1, _1);
	}

	public void _0024VWd(int _1, int _1, List<int> _1)
	{
		_0024vhb._0024VWd(_1, _1, _1);
	}

	public void _0024wWd(int _1, List<BagItem> _1)
	{
		_0024vhb._0024wWd(_1, _1);
	}

	public void _0024WWd(int _1, int _1)
	{
		_0024vhb._0024WWd(_1, _1);
	}

	public GDTribulationEntryInfo _0024xWd(int _1)
	{
		return _0024vhb._0024xWd(_1);
	}

	public GDTribulationEntryInfo _0024yWd(int _1)
	{
		return _0024vhb._0024yWd(_1);
	}

	public GDTribulationLevelInfo _0024YWd(int _1, int _1)
	{
		return _0024vhb._0024YWd(_1, _1);
	}

	public int _0024zWd()
	{
		return _0024vhb._0024zWd();
	}

	public int _0024ZWd()
	{
		return _0024vhb._0024ZWd();
	}

	public int _0024axd()
	{
		return _0024vhb._0024axd();
	}

	public GDTribulationEntryInfo _0024XWd()
	{
		return _0024vhb._0024XWd();
	}

	public bool _0024Axd(int _1, out int _1, out int _1, out Dictionary<int, int> _1)
	{
		return _0024vhb._0024Axd(_1, out _1, out _1, out _1);
	}

	public int _0024Cxd(GDTribulationEntryInfo _1, GDTribulationFabaoStrengthType _1)
	{
		return _0024vhb._0024Cxd(_1, _1);
	}

	public void _0024bxd(PlayerTeamBattleFormationInfo _1, ConfigDataBattleSceneInfo _1)
	{
		_0024vhb._0024bxd(_1, _1);
	}

	public bool _0024Bxd(ConfigDataBattleSceneInfo _1, out int _1, out Grid2D _1)
	{
		return _0024vhb._0024Bxd(_1, out _1, out _1);
	}

	public bool _0024cxd(int _1)
	{
		return _0024vhb._0024cxd(_1);
	}

	public void _0024dZd(int _1, int _1)
	{
		_0024Vhb._0024dZd(_1, _1);
	}

	public void _0024DZd(int _1, int _1, List<int> _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Vhb._0024DZd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024eZd(int _1, int _1)
	{
		_0024Vhb._0024eZd(_1, _1);
	}

	public IEnumerable<RelicBattleEntryInfo> _0024EZd()
	{
		return _0024Vhb._0024EZd();
	}

	public IEnumerable<int> _0024fZd()
	{
		return _0024Vhb._0024fZd();
	}

	public int _0024FZd()
	{
		return _0024Vhb._0024FZd();
	}

	public int _0024gZd()
	{
		return _0024Vhb._0024gZd();
	}

	public int _0024GZd()
	{
		return _0024Vhb._0024GZd();
	}

	public void _0024fud(int _1, int _1, int _1)
	{
		_0024whb._0024fud(_1, _1, _1);
	}

	public void _0024Fud(int _1, int _1, List<BagItem> _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024whb._0024Fud(_1, _1, _1, _1, _1);
	}

	public void _0024yTd(BotGameDisplayInfo _1, BotGameSeasonRedisInfo _1)
	{
		_0024Whb._0024yTd(_1, _1);
	}

	public void _0024YTd(List<CharSimplestInfo> _1)
	{
		_0024Whb._0024YTd(_1);
	}

	public void _0024zTd(int _1, bool _1, BotGameBottedInfo _1)
	{
		_0024Whb._0024zTd(_1, _1, _1);
	}

	public void _0024ZTd(int _1, List<BagItem> _1)
	{
		_0024Whb._0024ZTd(_1, _1);
	}

	public void _0024aud()
	{
		_0024Whb._0024aud();
	}

	public void _0024Aud(int _1, ulong _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Whb._0024Aud(_1, _1, _1, _1);
	}

	public void _0024bud(int _1, List<BagItem> _1)
	{
		_0024Whb._0024bud(_1, _1);
	}

	public int _0024Bud()
	{
		return _0024Whb._0024Bud();
	}

	public void _0024cud(int _1, List<BagItem> _1)
	{
		_0024Whb._0024cud(_1, _1);
	}

	public void _0024Cud()
	{
		_0024Whb._0024Cud();
	}

	public void _0024dud(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Whb._0024dud(_1, _1, _1);
	}

	public void _0024lXd(int _1, int _1, List<int> _1, int _1)
	{
		_0024Xhb._0024lXd(_1, _1, _1, _1);
	}

	public void _0024LXd(int _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024Xhb._0024LXd(_1, _1, _1, _1, _1, _1);
	}

	public void _0024iud(int _1, List<int> _1, Dictionary<int, int> _1, CelebrityStoryEventInfo _1)
	{
		_0024yhb._0024iud(_1, _1, _1, _1);
	}

	public void _0024Iud(int _1)
	{
		_0024yhb._0024Iud(_1);
	}

	public void _0024jud(int _1, CelebrityStoryEventInfo _1)
	{
		_0024yhb._0024jud(_1, _1);
	}

	public Dictionary<int, int> _0024Jud(int _1)
	{
		return _0024yhb._0024Jud(_1);
	}

	public List<StorySummarySpecialItemInfo> _0024wcD(int _1)
	{
		return _0024Yhb._0024wcD(_1);
	}

	public void _0024WcD(int _1, out int _1, out int _1)
	{
		_0024Yhb._0024WcD(_1, out _1, out _1);
	}

	public int _0024XcD(int _1)
	{
		return _0024Yhb._0024XcD(_1);
	}

	public void _0024xcD(int _1, int _1)
	{
		_0024Yhb._0024xcD(_1, _1);
	}

	public void _0024ryd(GameFunctionType _1)
	{
		_0024zhb._0024ryd(_1);
	}

	public void _0024Ryd()
	{
		_0024zhb._0024Ryd();
	}

	public void _0024ZAD(int _1, IEnumerable<int> _1)
	{
		_0024aHb._0024ZAD(_1, _1);
	}

	public void _0024eKB(int _1, int _1, int _1)
	{
		_0024aHb._0024abD(_1, _1, _1);
	}

	private void _0024eFD(int _1, int _1, int _1)
	{
		_0024eKB(_1, _1, _1);
	}

	void IGamePlayerSixXuanXu._0024abD(int _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eFD
		this._0024eFD(_1, _1, _1);
	}

	public void _0024AbD(SixXuanXuBattleFinishResult _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024aHb._0024AbD(_1, _1, _1);
	}

	public void _0024bbD(int _1, int _1)
	{
		_0024aHb._0024bbD(_1, _1);
	}

	public IEnumerable<SixXuanXuEntryInfo> _0024BbD()
	{
		return _0024aHb._0024BbD();
	}

	public int _0024cCD()
	{
		return _0024AHb._0024cCD();
	}

	public void _0024CCD(int _1, int _1, int _1)
	{
		_0024AHb._0024CCD(_1, _1, _1);
	}

	public void _0024dCD(TaiWuXiShuaiCaptureStartResult _1)
	{
		_0024AHb._0024dCD(_1);
	}

	public void _0024DCD(int _1, TaiWuXiShuaiCaptureToolUseResult _1)
	{
		_0024AHb._0024DCD(_1, _1);
	}

	public void _0024eCD(int _1, TaiWuXiShuaiCaptureCommitResult _1)
	{
		_0024AHb._0024eCD(_1, _1);
	}

	public void _0024ECD(int _1)
	{
		_0024AHb._0024ECD(_1);
	}

	public void _0024fCD(int _1, IEnumerable<long> _1, IEnumerable<BagItem> _1)
	{
		_0024AHb._0024fCD(_1, _1, _1);
	}

	public void _0024FCD(int _1, IEnumerable<BagItem> _1)
	{
		_0024AHb._0024FCD(_1, _1);
	}

	public void _0024gCD(int _1, IEnumerable<long> _1)
	{
		_0024AHb._0024gCD(_1, _1);
	}

	public void _0024GCD(TaiWuXiShuaiIdentifyResult _1)
	{
		_0024AHb._0024GCD(_1);
	}

	public void _0024hCD(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024AHb._0024hCD(_1, _1, _1);
	}

	public void _0024HCD(int _1, int _1, bool _1, IEnumerable<BagItem> _1)
	{
		_0024AHb._0024HCD(_1, _1, _1, _1);
	}

	public void _0024iCD(int _1, int _1, IEnumerable<BagItem> _1)
	{
		_0024AHb._0024iCD(_1, _1, _1);
	}

	public void _0024wAD(int _1, SimulationGameOperateInfo _1)
	{
		_0024Zhb._0024wAD(_1, _1);
	}

	public void _0024WAD(int _1, int _1, List<int> _1, bool _1)
	{
		_0024Zhb._0024WAD(_1, _1, _1, _1);
	}

	public void _0024xAD(int _1, int _1)
	{
		_0024Zhb._0024xAD(_1, _1);
	}

	public void _0024XAD(int _1, int _1, int _1)
	{
		_0024Zhb._0024XAD(_1, _1, _1);
	}

	public void _0024yAD(int _1, int _1)
	{
		_0024Zhb._0024yAD(_1, _1);
	}

	public IEnumerable<KeyValuePair<int, bool>> _0024YAD(int _1)
	{
		return _0024Zhb._0024YAD(_1);
	}

	public void _0024zAD(int _1, List<int> _1, out Dictionary<int, int> _1)
	{
		_0024Zhb._0024zAD(_1, _1, out _1);
	}
}
