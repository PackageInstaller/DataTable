using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common.Components.Base.WayPoint;
using BlackJack.ProjectU.CommonDefine.CommonDefine;
using BlackJack.ProjectU.Protocol;
using BlackJack.UtilityTools;
using ProjectU.LogicComp.Comp.Base;
using ProjectU.LogicComp.Comp.Base.ClimbTower;
using ProjectU.LogicComp.DC.Base;
using ProjectU.LogicComp.DataStruct;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerBase : IGamePlayerCompOwner, IDataContainerProvider, IGamePlayerContextEnvProvider, IRectificationFuncParamContainer, IGamePlayerBase, IGamePlayerFundBase, IGamePlayerBossChallengeExBase, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiJourneyBase, IGamePlayerTearlessGateBase, IGamePlayerDunHuangMuralBase, IGamePlayerFishBase, IGamePlayerYunShanBase, IGamePlayerBackFlowBase, IGamePlayerProgressRewardBase, IGamePlayerCustomizedCharacterBase, IGamePlayerSelfBuildSectBase, IGamePlayerPreviewLevelBase, IGamePlayerSouShenBase, IGamePlayerAppointBase, IGamePlayerXiyouBase, IGamePlayerEquipSeparatorBase, IGamePlayerStarShiftBase, IGamePlayerRiftReviewBase, IGamePlayerJiuruCompanionBase, IGamePlayerULRBoxBase, IGamePlayerFaBaoChallengeBase, IGamePlayerEightDiagramBase, IGamePlayerAbyssReappearBase, IGamePlayerCloudGalleryBase, IGamePlayerFengShenBase, IGamePlayerCrosswordBase, IGamePlayerHotSpringBase, IGamePlayerSelectWishJewelryBase, IGamePlayerGDTribulationBase, IGamePlayerRelicBattleBase, IGamePlayerCTriditionalStyleBase, IGamePlayerBotGameBase, IGamePlayerVoteBase, IGamePlayerJiuRuProBase, IGamePlayerCelebrityStoryBase, IGamePlayerStorySummaryBase, IGamePlayerOldWorldClassicBase, IGamePlayerSimulationGameBase, IGamePlayerBasicCtxBase, IGamePlayerEventDispatcherBase, IGamePlayerWorldMapBase, IGamePlayerCharacterBase, IGamePlayerRiftBase, IGamePlayerBattleBase, IGamePlayerSelectCardBase, IGamePlayerBagBase, IGamePlayerMailBase, IGamePlayerChatBase, IGamePlayerFriendBase, IGamePlayerDelegateMissionBase, IGamePlayerPrestigeBase, IGamePlayerEveryDaySignBase, IGamePlayerArenaBase, IGamePlayerPushBase, IGamePlayerMissionBase, IGamePlayerDataStatisticsBase, IGamePlayerGMCmdBase, IGamePlayerFixedStoreBase, IGamePlayerRandomStoreBase, IGamePlayerFuncOpenBase, IGamePlayerSecretsDailyCopyBase, IGamePlayerSummaryBase, IGamePlayerComposeBase, IGamePlayerTeamBase, IGamePlayerCampsiteBase, IGamePlayerConditionBase, IGamePlayerSurveyBase, IGamePlayerDanmakuBase, IGamePlayerGuildBase, IGamePlayerRankingListBase, IGamePlayerCommentBase, IGamePlayerMountainBase, IGamePlayerCliqueManualBase, IGamePlayerShrineBase, IGamePlayerHalloweenBase, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerShareBookBase, IGamePlayerClientFuncEntryBase, IGamePlayerCharSimpleInfoBase, IGamePlayerUseItemBase, IGamePlayerResourceBase, IGamePlayerGiftStoreBase, IGamePlayerRechargeStoreBase, IGamePlayerUnrealSeaBase, IGamePlayerFuncLockBase, IGamePlayerMotseTheoryBase, IGamePlayerExchangeStoreBase, IGamePlayerChasmBase, IGamePlayerOldRegionBase, IGamePlayerBuddhaBase, IGamePlayerSoulPlanBase, IGamePlayerActivityCampBase, IGamePlayerShilipoGameBase, IGamePlayerBossChallengeBase, IGamePlayerBattlePassBase, IGamePlayerDiceBase, IGamePlayerClimbTowerBase, IGamePlayerJiuruTowerBase, IGamePlayerPeakArenaBase, IGamePlayerGuildBattleBase, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerBaoQingTianBase, IGamePlayerCliqueChallengeBase, IGamePlayerAbysslChallengeBase, IGamePlayerRaffleBase, IGamePlayerSwordCompetitionBase, IGamePlayerJewelryPlanBase, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerEnvBase
{
	private IDataContainerProvider _0024hlb;

	protected readonly IGamePlayerContextEnv m_env;

	protected HashSet<IGamePlayerComp> m_comps = new HashSet<IGamePlayerComp>();

	protected Dictionary<string, IGamePlayerComp> m_name2Comp = new Dictionary<string, IGamePlayerComp>();

	private bool _0024Hlb;

	protected RectificationFuncParamContainer m_rectificationFuncParamContainer = new RectificationFuncParamContainer();

	private IGamePlayerCompBasicCtxBase _0024ilb;

	private IGamePlayerEventDispatcherBase _0024Ilb;

	private IGamePlayerCompWorldMapBase _0024jlb;

	private IGamePlayerCompEventPipeBase _0024Jlb;

	private IGamePlayerCompCharacterBase _0024klb;

	private IGamePlayerCompRiftBase _0024Klb;

	private IGamePlayerCompSelectCardBase _0024llb;

	private IGamePlayerCompBagBase _0024Llb;

	private IGamePlayerCompMailBase _0024mlb;

	private IGamePlayerCompChatBase _0024Mlb;

	private IGamePlayerCompFriendBase _0024nlb;

	private IGamePlayerCompDelegateMissionBase _0024Nlb;

	private IGamePlayerCompPrestigeBase _0024olb;

	private IGamePlayerCompEveryDaySignBase _0024Olb;

	private IGamePlayerCompBattleBase _0024plb;

	private IGamePlayerCompArenaBase _0024Plb;

	private IGamePlayerCompPeakArenaBase _0024qlb;

	private IGamePlayerCompPushBase _0024Qlb;

	private IGamePlayerCompMissionBase _0024rlb;

	private IGamePlayerCompDataStatisticsBase _0024Rlb;

	private IGamePlayerCompGMCmdBase _0024slb;

	private IGamePlayerCompFixedStoreBase _0024Slb;

	private IGamePlayerCompRandomStoreBase _0024tlb;

	private IGamePlayerCompFuncOpenBase _0024Tlb;

	private IGamePlayerCompSecretsDailyCopyBase _0024ulb;

	private IGamePlayerCompSummaryBase _0024Ulb;

	private IGamePlayerCompComposeBase _0024vlb;

	private IGamePlayerCompTeamBase _0024Vlb;

	private IGamePlayerCompCampsiteBase _0024wlb;

	private IGamePlayerCompConditionBase _0024Wlb;

	private IGamePlayerCompSurveyBase _0024xlb;

	private IGamePlayerCompDanmakuBase _0024Xlb;

	private IGamePlayerCompGuildBase _0024ylb;

	private IGamePlayerCompCommentBase _0024Ylb;

	private IGamePlayerCompMountainBase _0024zlb;

	private IGamePlayerCompCliqueManualBase _0024Zlb;

	private IGamePlayerCompShrineBase _0024aLb;

	private IGamePlayerCompHalloweenBase _0024ALb;

	private IGamePlayerCompOperationalActivityBase _0024bLb;

	private IGamePlayerCompShareBookBase _0024BLb;

	private IGamePlayerCompUseItemBase _0024cLb;

	private IGamePlayerCompResourceBase _0024CLb;

	private IGamePlayerCompRechargeStoreBase _0024dLb;

	private IGamePlayerCompGiftStoreBase _0024DLb;

	private IGamePlayerCompUnrealSeaBase _0024eLb;

	private IGamePlayerCompMotseTheoryBase _0024ELb;

	private IGamePlayerCompExchangeStoreBase _0024fLb;

	private IGamePlayerCompChasmBase _0024FLb;

	private IGamePlayerCompOldRegionBase _0024gLb;

	private IGamePlayerCompBuddhaBase _0024GLb;

	private IGamePlayerCompSoulPlanBase _0024hLb;

	private IGamePlayerCompActivityCampBase _0024HLb;

	private IGamePlayerCompShilipoGameBase _0024iLb;

	private IGamePlayerCompBossChallengeBase _0024ILb;

	private IGamePlayerCompBattlePassBase _0024jLb;

	private IGamePlayerCompDiceBase _0024JLb;

	private IGamePlayerCompClimbTowerBase _0024kLb;

	private IGamePlayerCompJiuruTowerBase _0024KLb;

	private IGamePlayerCompGuildBattleBase _0024lLb;

	protected IGamePlayerCompFuncLockBase m_compFuncLockBase;

	private IGamePlayerCompFundBase _0024LLb;

	protected IGamePlayerCompHomeBase m_compHomeBase;

	protected IGamePlayerCompBaoQingTianBase m_compBaoQingTianBase;

	private IGamePlayerCompBossChallengeExBase _0024mLb;

	private IGamePlayerCompCliqueChallengeBase _0024MLb;

	private IGamePlayerCompAbysslChallengeBase _0024nLb;

	private IGamePlayerRaffleBase _0024NLb;

	private IGamePlayerCompSwordCompetitionBase _0024oLb;

	private IGamePlayerCompJewelryPlanBase _0024OLb;

	private IGamePlayerCompTianDiZhanJiBase _0024pLb;

	private IGamePlayerCompTianDiJourneyBase _0024PLb;

	private IGamePlayerCompTearlessGateBase _0024qLb;

	private IGamePlayerCompDunHuangMuralBase _0024QLb;

	private IGamePlayerCompFishBase _0024rLb;

	private IGamePlayerCompFaBaoBase _0024RLb;

	private IGamePlayerCompYunShanBase _0024sLb;

	private IGamePlayerCompBackFlowBase _0024SLb;

	private IGamePlayerCompProgressRewardBase _0024tLb;

	private IGamePlayerCompCustomizedCharacterBase _0024TLb;

	private IGamePlayerCompSelfBuildSectBase _0024uLb;

	private IGamePlayerCompPreviewLevelBase _0024ULb;

	private IGamePlayerCompSouShenBase _0024vLb;

	private IGamePlayerCompAppointBase _0024VLb;

	private IGamePlayerCompXiyouBase _0024wLb;

	private IGamePlayerCompEquipSeparatorBase _0024WLb;

	private IGamePlayerCompStarShiftBase _0024xLb;

	private IGamePlayerCompRiftReviewBase _0024XLb;

	private IGamePlayerCompJiuruCompanionBase _0024yLb;

	private IGamePlayerCompULRBoxBase _0024YLb;

	private IGamePlayerCompFaBaoChallengeBase _0024zLb;

	private IGamePlayerCompEightDiagramBase _0024ZLb;

	private IGamePlayerCompAbyssReappearBase _0024amb;

	private IGamePlayerCompCloudGalleryBase _0024Amb;

	private IGamePlayerCompFengShenBase _0024bmb;

	private IGamePlayerCompCrosswordBase _0024Bmb;

	private IGamePlayerCompHotSpringBase _0024cmb;

	private IGamePlayerCompSelectWishJewelryBase _0024Cmb;

	private IGamePlayerCompGDTribulationBase _0024dmb;

	private IGamePlayerCompRelicBattleBase _0024Dmb;

	private IGamePlayerCompCTriditionalStyleBase _0024emb;

	private IGamePlayerCompBotGameBase _0024Emb;

	private IGamePlayerCompVoteBase _0024fmb;

	private IGamePlayerCompJiuRuProBase _0024Fmb;

	private IGamePlayerCompCelebrityStoryBase _0024gmb;

	private IGamePlayerCompStorySummaryBase _0024Gmb;

	private IGamePlayerCompOldWorldClassicBase _0024hmb;

	private IGamePlayerCompRedPointBase _0024Hmb;

	private IGamePlayerCompSimulationGameBase _0024imb;

	private IGamePlayerCompWuDaoCupBase _0024Imb;

	private IGamePlayerCompSixXuanXuBase _0024jmb;

	private IGamePlayerCompTaiWuXiShuaiBase _0024kmb;

	protected GamePlayerBase(IDataContainerProvider _1, IGamePlayerContextEnv _1)
	{
		_0024hlb = _1;
		m_env = _1;
	}

	public bool _0024AXB()
	{
		if (!_0024Hlb)
		{
			_0024zfD();
			_0024vwD();
			_0024Hlb = true;
		}
		m_rectificationFuncParamContainer._0024yec();
		_0024cXB();
		if (!_0024CXB())
		{
			return false;
		}
		if (!_0024dXB())
		{
			return false;
		}
		if (!_0024DXB())
		{
			return false;
		}
		_0024ZfD();
		return true;
	}

	protected virtual void _0024vwD()
	{
		_0024ilb = _0024BXB<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024Ilb = _0024BXB<IGamePlayerCompEventDispatcherBase>("EventDispatcher");
		_0024jlb = _0024BXB<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024Jlb = _0024BXB<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024klb = _0024BXB<IGamePlayerCompCharacterBase>("Character");
		_0024Klb = _0024BXB<IGamePlayerCompRiftBase>("Rift");
		_0024plb = _0024BXB<IGamePlayerCompBattleBase>("Battle");
		_0024llb = _0024BXB<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024Llb = _0024BXB<IGamePlayerCompBagBase>("Bag");
		_0024mlb = _0024BXB<IGamePlayerCompMailBase>("Mail");
		_0024Mlb = _0024BXB<IGamePlayerCompChatBase>("Chat");
		_0024nlb = _0024BXB<IGamePlayerCompFriendBase>("Friend");
		_0024Nlb = _0024BXB<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024olb = _0024BXB<IGamePlayerCompPrestigeBase>("Prestige");
		_0024Olb = _0024BXB<IGamePlayerCompEveryDaySignBase>("EveryDaySign");
		_0024Qlb = _0024BXB<IGamePlayerCompPushBase>("Push");
		_0024Plb = _0024BXB<IGamePlayerCompArenaBase>("Arena");
		_0024qlb = _0024BXB<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024rlb = _0024BXB<IGamePlayerCompMissionBase>("Mission");
		_0024Rlb = _0024BXB<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024slb = _0024BXB<IGamePlayerCompGMCmdBase>("GMCmd");
		_0024Slb = _0024BXB<IGamePlayerCompFixedStoreBase>("FixedStore");
		_0024tlb = _0024BXB<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024ulb = _0024BXB<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024Tlb = _0024BXB<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024Ulb = _0024BXB<IGamePlayerCompSummaryBase>("Summary");
		_0024vlb = _0024BXB<IGamePlayerCompComposeBase>("Compose");
		_0024Vlb = _0024BXB<IGamePlayerCompTeamBase>("Team");
		_0024wlb = _0024BXB<IGamePlayerCompCampsiteBase>("Campsite");
		_0024Wlb = _0024BXB<IGamePlayerCompConditionBase>("Condition");
		_0024xlb = _0024BXB<IGamePlayerCompSurveyBase>("Survey");
		_0024Xlb = _0024BXB<IGamePlayerCompDanmakuBase>("Danmaku");
		_0024ylb = _0024BXB<IGamePlayerCompGuildBase>("Guild");
		_0024Ylb = _0024BXB<IGamePlayerCompCommentBase>("Comment");
		_0024zlb = _0024BXB<IGamePlayerCompMountainBase>("Mountain");
		_0024Zlb = _0024BXB<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024aLb = _0024BXB<IGamePlayerCompShrineBase>("Shrine");
		_0024ALb = _0024BXB<IGamePlayerCompHalloweenBase>("Halloween");
		_0024bLb = _0024BXB<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024BLb = _0024BXB<IGamePlayerCompShareBookBase>("ShareBook");
		_0024cLb = _0024BXB<IGamePlayerCompUseItemBase>("UserItem");
		_0024CLb = _0024BXB<IGamePlayerCompResourceBase>("Resource");
		_0024dLb = _0024BXB<IGamePlayerCompRechargeStoreBase>("RechargeStore");
		_0024DLb = _0024BXB<IGamePlayerCompGiftStoreBase>("GiftStore");
		_0024eLb = _0024BXB<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024ELb = _0024BXB<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024fLb = _0024BXB<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024FLb = _0024BXB<IGamePlayerCompChasmBase>("Chasm");
		_0024gLb = _0024BXB<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024GLb = _0024BXB<IGamePlayerCompBuddhaBase>("Buddha");
		_0024hLb = _0024BXB<IGamePlayerCompSoulPlanBase>("SoulPlan");
		_0024HLb = _0024BXB<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024iLb = _0024BXB<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		_0024ILb = _0024BXB<IGamePlayerCompBossChallengeBase>("BossChallenge");
		_0024jLb = _0024BXB<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024JLb = _0024BXB<IGamePlayerCompDiceBase>("Dice");
		_0024kLb = _0024BXB<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024KLb = _0024BXB<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		_0024lLb = _0024BXB<IGamePlayerCompGuildBattleBase>("GuildBattle");
		m_compFuncLockBase = _0024BXB<IGamePlayerCompFuncLockBase>("FuncLock");
		_0024LLb = _0024BXB<IGamePlayerCompFundBase>("Fund");
		m_compHomeBase = _0024BXB<IGamePlayerCompHomeBase>("Home");
		m_compBaoQingTianBase = _0024BXB<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024mLb = _0024BXB<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		_0024MLb = _0024BXB<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		_0024nLb = _0024BXB<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024NLb = _0024BXB<IGamePlayerCompRaffleBase>("Raffle");
		_0024oLb = _0024BXB<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024OLb = _0024BXB<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		_0024pLb = _0024BXB<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		_0024PLb = _0024BXB<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		_0024qLb = _0024BXB<IGamePlayerCompTearlessGateBase>("TearlessGate");
		_0024QLb = _0024BXB<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024rLb = _0024BXB<IGamePlayerCompFishBase>("Fish");
		_0024RLb = _0024BXB<IGamePlayerCompFaBaoBase>("FaBao");
		_0024sLb = _0024BXB<IGamePlayerCompYunShanBase>("YunShan");
		_0024SLb = _0024BXB<IGamePlayerCompBackFlowBase>("BackFlow");
		_0024tLb = _0024BXB<IGamePlayerCompProgressRewardBase>("ProgressReward");
		_0024TLb = _0024BXB<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		_0024uLb = _0024BXB<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024ULb = _0024BXB<IGamePlayerCompPreviewLevelBase>("PreviewLevel");
		_0024vLb = _0024BXB<IGamePlayerCompSouShenBase>("SouShen");
		_0024VLb = _0024BXB<IGamePlayerCompAppointBase>("Appoint");
		_0024wLb = _0024BXB<IGamePlayerCompXiyouBase>("Xiyou");
		_0024WLb = _0024BXB<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		_0024xLb = _0024BXB<IGamePlayerCompStarShiftBase>("StarShift");
		_0024XLb = _0024BXB<IGamePlayerCompRiftReviewBase>("RiftReview");
		_0024yLb = _0024BXB<IGamePlayerCompJiuruCompanionBase>("JiuruCompanion");
		_0024YLb = _0024BXB<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024zLb = _0024BXB<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		_0024ZLb = _0024BXB<IGamePlayerCompEightDiagramBase>("EightDiagram");
		_0024amb = _0024BXB<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		_0024Amb = _0024BXB<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		_0024bmb = _0024BXB<IGamePlayerCompFengShenBase>("FengShen");
		_0024Bmb = _0024BXB<IGamePlayerCompCrosswordBase>("Crossword");
		_0024cmb = _0024BXB<IGamePlayerCompHotSpringBase>("HotSpring");
		_0024Cmb = _0024BXB<IGamePlayerCompSelectWishJewelryBase>("SelectWishJewelry");
		_0024dmb = _0024BXB<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024Dmb = _0024BXB<IGamePlayerCompRelicBattleBase>("RelicBattle");
		_0024emb = _0024BXB<IGamePlayerCompCTriditionalStyleBase>("CTriditionalStyle");
		_0024Emb = _0024BXB<IGamePlayerCompBotGameBase>("BotGame");
		_0024fmb = _0024BXB<IGamePlayerCompVoteBase>("Vote");
		_0024Fmb = _0024BXB<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		_0024gmb = _0024BXB<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		_0024Gmb = _0024BXB<IGamePlayerCompStorySummaryBase>("StorySummary");
		_0024hmb = _0024BXB<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		_0024Hmb = _0024BXB<IGamePlayerCompRedPointBase>("RedPoint");
		_0024imb = _0024BXB<IGamePlayerCompSimulationGameBase>("SimulationGame");
		_0024Imb = _0024BXB<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		_0024jmb = _0024BXB<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		_0024kmb = _0024BXB<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
	}

	protected virtual void _0024ZfD()
	{
		_0024jlb._0024UPe();
	}

	protected abstract void _0024zfD();

	protected T _0024bXB<T>() where T : class, IGamePlayerComp
	{
		T val = (T)Activator.CreateInstance(typeof(T), this);
		m_comps.Add(val);
		m_name2Comp.Add(val.GetName(), val);
		return val;
	}

	private T _0024VwD<T>(string _1) where T : class, IGamePlayerComp
	{
		return _0024BXB<T>(_1);
	}

	T IGamePlayerCompOwner._0024ypD<T>(string _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VwD
		return this._0024VwD<T>(_1);
	}

	public IGamePlayerEnvBase _0024YpD()
	{
		return this;
	}

	protected T _0024BXB<T>(string _1) where T : class, IGamePlayerComp
	{
		if (m_name2Comp.TryGetValue(_1, out var value))
		{
			return value as T;
		}
		return null;
	}

	private void _0024cXB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024ZVd();
		}
	}

	private bool _0024CXB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp.Init())
			{
				m_env.LogErrorFormatEx("comp init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	private bool _0024dXB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024VSd())
			{
				m_env.LogErrorFormatEx("comp post init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	private bool _0024DXB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024Kvd())
			{
				m_env.LogErrorFormatEx("comp final init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	public IGamePlayerContextEnv _0024zpD()
	{
		return m_env;
	}

	public bool _0024eXB(GameFunctionType _1, out int _1)
	{
		return _0024Tlb._0024bUD(_1, out _1);
	}

	public int _0024wwD(int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024klb._0024QmD())
		{
			if (_0024Rlb._0024pPD(item._0024MIC(), CharStatisticalDataType.InnerGradeUp) >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024WwD(Predicate<IStaticActor> _1 = null)
	{
		if (_1 == null)
		{
			return _0024klb._0024QmD().Count();
		}
		int num = 0;
		foreach (IStaticActor item in _0024klb._0024QmD())
		{
			if (_1(item))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024xwD(int _1, int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024klb._0024QmD())
		{
			int num2 = 0;
			foreach (CharacterStargazingStepInfo item2 in item._0024DNC())
			{
				if (item2.Level >= _1)
				{
					num2++;
				}
			}
			if (num2 >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024XwD(int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024klb._0024QmD())
		{
			bool flag = true;
			foreach (CharacterEquipInfo item2 in item._0024eLd())
			{
				if (item2.Section < _1)
				{
					flag = false;
					break;
				}
			}
			if (flag)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024ywD(JiuruTowerType _1, int _1)
	{
		return _0024KLb._0024gAe(_1) >= _1;
	}

	public int _0024YwD(JiuruTowerType _1)
	{
		return _0024KLb._0024gAe(_1);
	}

	private long _0024zwD(int _1)
	{
		return _0024Llb._0024eHD(_1);
	}

	long IGamePlayerEnvBase._0024AGe(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zwD
		return this._0024zwD(_1);
	}

	public string _0024nTd()
	{
		return _0024ilb._0024nTd();
	}

	public string _0024tiD()
	{
		return _0024ilb._0024tiD();
	}

	public int _0024TiD()
	{
		return _0024ilb._0024TiD();
	}

	public void _0024ZwD(IGameEventPipeListener _1)
	{
		_0024Jlb._0024PsD(_1);
	}

	public void _0024aWD(IGameEventPipeListener _1)
	{
		_0024Jlb._0024qsD(_1);
	}

	public void _0024AWD(GameEvent _1)
	{
		_0024Jlb._0024QsD(_1);
	}

	public int _0024uiD()
	{
		return _0024ilb._0024uiD();
	}

	public int _0024UiD()
	{
		return _0024ilb._0024UiD();
	}

	public int _0024viD()
	{
		return _0024ilb._0024viD();
	}

	public int _0024ViD()
	{
		return _0024ilb._0024ViD();
	}

	public long _0024wiD()
	{
		return _0024ilb._0024wiD();
	}

	public long _0024XiD()
	{
		return _0024ilb._0024XiD();
	}

	public int _0024yiD()
	{
		return _0024ilb._0024yiD();
	}

	public int _0024SjD()
	{
		return _0024ilb._0024SjD();
	}

	public HashSet<int> _0024ujD()
	{
		return _0024ilb._0024ujD();
	}

	public int _0024iJD()
	{
		return _0024ilb._0024iJD();
	}

	public int _0024WiD()
	{
		return _0024ilb._0024WiD();
	}

	public int _0024xiD()
	{
		return _0024ilb._0024xiD();
	}

	public IEnumerable<int> _0024BJD()
	{
		return _0024ilb._0024BJD();
	}

	public IEnumerable<int> _0024cJD()
	{
		return _0024ilb._0024cJD();
	}

	public IEnumerable<int> _0024CJD()
	{
		return _0024ilb._0024CJD();
	}

	public IEnumerable<int> _0024dJD()
	{
		return _0024ilb._0024dJD();
	}

	public DateTime _0024YID()
	{
		return _0024ilb._0024YID();
	}

	public PlayerBasicRedPointInfo _0024UjD()
	{
		return _0024ilb._0024UjD();
	}

	public void _0024vjD(List<int> _1, out int _1)
	{
		_0024ilb._0024vjD(_1, out _1);
	}

	public long _0024ajD(CurrencyType _1)
	{
		return _0024ilb._0024ajD(_1);
	}

	public Dictionary<CurrencyType, long> _0024AjD()
	{
		return _0024ilb._0024AjD();
	}

	public DateTime _0024NTd()
	{
		return _0024ilb._0024NTd();
	}

	public DayOfWeek _0024dID()
	{
		return _0024ilb._0024dID();
	}

	public DateTime _0024DID(DateTime _1)
	{
		return _0024ilb._0024DID(_1);
	}

	public int _0024YiD()
	{
		return _0024ilb._0024YiD();
	}

	public int _0024ziD()
	{
		return _0024ilb._0024ziD();
	}

	public bool _0024ZiD(int _1)
	{
		return _0024ilb._0024ZiD(_1);
	}

	public int _0024aID()
	{
		return _0024ilb._0024aID();
	}

	public int _0024AID()
	{
		return _0024ilb._0024AID();
	}

	public DateTime _0024XID()
	{
		return _0024ilb._0024XID();
	}

	public DateTime _0024yID()
	{
		return _0024ilb._0024yID();
	}

	public bool _0024BID()
	{
		return _0024ilb._0024BID();
	}

	public DateTime _0024bID()
	{
		return _0024ilb._0024bID();
	}

	public string _0024ojD()
	{
		return _0024ilb._0024ojD();
	}

	public void _0024OjD()
	{
		_0024ilb._0024OjD();
	}

	public DateTime _0024pjD()
	{
		return _0024ilb._0024pjD();
	}

	public DateTime _0024CID()
	{
		return _0024ilb._0024CID();
	}

	public DateTime _0024cID()
	{
		return _0024ilb._0024cID();
	}

	public long _0024eID(CurrencyType _1, long _1, GameFunctionType _1, string _1 = null, bool _1 = false, string _1 = null)
	{
		return _0024ilb._0024eID(_1, _1, _1, _1, _1, _1);
	}

	public long _0024fID(CurrencyType _1)
	{
		return _0024ilb._0024fID(_1);
	}

	public long _0024FID(CurrencyType _1)
	{
		return _0024ilb._0024FID(_1);
	}

	public void _0024gID(int _1)
	{
		_0024ilb._0024gID(_1);
	}

	public long _0024GID()
	{
		return _0024ilb._0024GID();
	}

	public bool _0024hID(int _1, int _1, out int _1)
	{
		return _0024ilb._0024hID(_1, _1, out _1);
	}

	public bool _0024HID(int _1, out int _1)
	{
		return _0024ilb._0024HID(_1, out _1);
	}

	public bool _0024iID(int _1, out int _1)
	{
		return _0024ilb._0024iID(_1, out _1);
	}

	public bool _0024IID(int _1, out int _1)
	{
		return _0024ilb._0024IID(_1, out _1);
	}

	public bool _0024jID(int _1, out int _1)
	{
		return _0024ilb._0024jID(_1, out _1);
	}

	public int _0024JID()
	{
		return _0024ilb._0024JID();
	}

	public bool _0024kID(int _1, out int _1)
	{
		return _0024ilb._0024kID(_1, out _1);
	}

	public bool _0024wID(int _1)
	{
		return _0024ilb._0024wID(_1);
	}

	public IEnumerable<int> _0024QID()
	{
		return _0024ilb._0024QID();
	}

	public bool _0024rID(List<int> _1, out int _1)
	{
		return _0024ilb._0024rID(_1, out _1);
	}

	public void _0024MjD(IEnumerable<GameFunctionType> _1)
	{
		_0024ilb._0024MjD(_1);
	}

	public void _0024njD(IEnumerable<GameFunctionType> _1)
	{
		_0024ilb._0024njD(_1);
	}

	public bool _0024RID(GameFunctionType _1)
	{
		return _0024ilb._0024RID(_1);
	}

	public IEnumerable<int> _0024sID()
	{
		return _0024ilb._0024sID();
	}

	public DateTime _0024TID()
	{
		return _0024ilb._0024TID();
	}

	public int _0024uID()
	{
		return _0024ilb._0024uID();
	}

	public bool _0024UID(out int _1)
	{
		return _0024ilb._0024UID(out _1);
	}

	public bool _0024vID(out int _1)
	{
		return _0024ilb._0024vID(out _1);
	}

	public int _0024VID()
	{
		return _0024ilb._0024VID();
	}

	public bool _0024eJD(string _1, bool _1, out int _1)
	{
		return _0024ilb._0024eJD(_1, _1, out _1);
	}

	public bool _0024xID()
	{
		return _0024ilb._0024xID();
	}

	public bool _0024EJD()
	{
		return _0024ilb._0024EJD();
	}

	public bool _0024fJD()
	{
		return _0024ilb._0024fJD();
	}

	public void _0024FJD()
	{
		_0024ilb._0024FJD();
	}

	public int _0024gJD()
	{
		return _0024ilb._0024gJD();
	}

	public void _0024OID(DateTime _1)
	{
		_0024ilb._0024OID(_1);
	}

	public DateTime _0024pID()
	{
		return _0024ilb._0024pID();
	}

	public void _0024PID(DateTime _1)
	{
		_0024ilb._0024PID(_1);
	}

	public DateTime _0024qID()
	{
		return _0024ilb._0024qID();
	}

	public long _0024GJD(CurrencyType _1)
	{
		return _0024ilb._0024GJD(_1);
	}

	public long _0024hJD(CurrencyType _1)
	{
		return _0024ilb._0024hJD(_1);
	}

	public int _0024EID(CurrencyType _1)
	{
		return _0024ilb._0024EID(_1);
	}

	public void _0024ejD(DateTime _1, bool _1)
	{
		_0024ilb._0024ejD(_1, _1);
	}

	public void _0024EjD(bool _1)
	{
		_0024ilb._0024EjD(_1);
	}

	public bool _0024fjD()
	{
		return _0024ilb._0024fjD();
	}

	public int _0024FjD()
	{
		return _0024ilb._0024FjD();
	}

	public BattleType _0024gjD()
	{
		return _0024ilb._0024gjD();
	}

	public int _0024GjD()
	{
		return _0024ilb._0024GjD();
	}

	public void _0024hjD(BattleType _1, int _1, int _1)
	{
		_0024ilb._0024hjD(_1, _1, _1);
	}

	public void _0024HjD(DateTime _1)
	{
		_0024ilb._0024HjD(_1);
	}

	public void _0024ijD()
	{
		_0024ilb._0024ijD();
	}

	public NoviceSpeedBuffInfo _0024IjD()
	{
		return _0024ilb._0024IjD();
	}

	public bool _0024jjD()
	{
		return _0024ilb._0024jjD();
	}

	public bool _0024JjD(PeakArenaFlag _1, out int _1)
	{
		return _0024ilb._0024JjD(_1, out _1);
	}

	public bool _0024kjD(PeakArenaFlag _1, out int _1)
	{
		return _0024ilb._0024kjD(_1, out _1);
	}

	public bool _0024KjD(PeakArenaFlag _1)
	{
		return _0024ilb._0024KjD(_1);
	}

	public IEnumerable<int> _0024ljD()
	{
		return _0024ilb._0024ljD();
	}

	public bool _0024PjD(CurrencyType _1, long _1)
	{
		return _0024ilb._0024PjD(_1, _1);
	}

	public IList<int> _0024qjD()
	{
		return _0024ilb._0024qjD();
	}

	public IDictionary<int, DateTime> _0024QjD()
	{
		return _0024ilb._0024QjD();
	}

	public IDictionary<Rarity, int> _0024YjD()
	{
		return _0024ilb._0024YjD();
	}

	public IList<KeyValuePair<int, DateTime>> _0024zjD()
	{
		return _0024ilb._0024zjD();
	}

	public bool _0024ZjD(bool _1, out int _1)
	{
		return _0024ilb._0024ZjD(_1, out _1);
	}

	public PlayerLostRewardRetrievalInfo _0024aJD()
	{
		return _0024ilb._0024aJD();
	}

	public void _0024BjD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		_0024ilb._0024BjD(_1, _1, _1, _1);
	}

	public void _0024cjD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		_0024ilb._0024cjD(_1, _1, _1, _1);
	}

	public void _0024CjD(List<KeyValuePair<CharacterShowSwitchType, bool>> _1)
	{
		_0024ilb._0024CjD(_1);
	}

	public bool _0024yjD(CharacterShowSwitchType _1)
	{
		return _0024ilb._0024yjD(_1);
	}

	public void _0024EXB(int _1)
	{
		_0024ilb._0024rjD(_1);
	}

	public void _0024fXB(int _1, DateTime _1)
	{
		_0024ilb._0024RjD(_1, _1);
	}

	public void _0024god(IGamePlayerEventListener _1)
	{
		_0024Ilb._0024god(_1);
	}

	public void _0024God(IGamePlayerEventListener _1)
	{
		_0024Ilb._0024God(_1);
	}

	public void _0024hod(Action<int> _1)
	{
		_0024Ilb._0024hod(_1);
	}

	public void _0024Hod(Action<int> _1)
	{
		_0024Ilb._0024Hod(_1);
	}

	public void _0024iod(Action<int, int> _1)
	{
		_0024Ilb._0024iod(_1);
	}

	public void _0024Iod(Action<int, int> _1)
	{
		_0024Ilb._0024Iod(_1);
	}

	public void _0024jod(Action<CurrencyType, long> _1)
	{
		_0024Ilb._0024jod(_1);
	}

	public void _0024Jod(Action<CurrencyType, long> _1)
	{
		_0024Ilb._0024Jod(_1);
	}

	public void _0024kod(Action<CurrencyType, long> _1)
	{
		_0024Ilb._0024kod(_1);
	}

	public void _0024Kod(Action<CurrencyType, long> _1)
	{
		_0024Ilb._0024Kod(_1);
	}

	public void _0024lod(Action<int, int> _1)
	{
		_0024Ilb._0024lod(_1);
	}

	public void _0024Lod(Action<int, int> _1)
	{
		_0024Ilb._0024Lod(_1);
	}

	public void _0024mod(Action<DistrictType, PrestigeLevel> _1)
	{
		_0024Ilb._0024mod(_1);
	}

	public void _0024Mod(Action<DistrictType, PrestigeLevel> _1)
	{
		_0024Ilb._0024Mod(_1);
	}

	public void _0024nod(Action<DistrictType> _1)
	{
		_0024Ilb._0024nod(_1);
	}

	public void _0024Nod(Action<DistrictType> _1)
	{
		_0024Ilb._0024Nod(_1);
	}

	public void _0024ood(Action<DistrictType> _1)
	{
		_0024Ilb._0024ood(_1);
	}

	public void _0024Ood(Action<DistrictType> _1)
	{
		_0024Ilb._0024Ood(_1);
	}

	public void _0024pod(Action _1)
	{
		_0024Ilb._0024pod(_1);
	}

	public void _0024Pod(Action _1)
	{
		_0024Ilb._0024Pod(_1);
	}

	public void _0024qod(Action _1)
	{
		_0024Ilb._0024qod(_1);
	}

	public void _0024Qod(Action _1)
	{
		_0024Ilb._0024Qod(_1);
	}

	public void _0024rod(Action<int> _1)
	{
		_0024Ilb._0024rod(_1);
	}

	public void _0024Rod(Action<int> _1)
	{
		_0024Ilb._0024Rod(_1);
	}

	public void _0024sod(Action _1)
	{
		_0024Ilb._0024sod(_1);
	}

	public void _0024Sod(Action _1)
	{
		_0024Ilb._0024Sod(_1);
	}

	public void _0024tod(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024Ilb._0024tod(_1);
	}

	public void _0024Tod(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024Ilb._0024Tod(_1);
	}

	public void _0024uod(Action<int, int, int> _1)
	{
		_0024Ilb._0024uod(_1);
	}

	public void _0024Uod(Action<int, int, int> _1)
	{
		_0024Ilb._0024Uod(_1);
	}

	public void _0024vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024Ilb._0024vod(_1);
	}

	public void _0024Vod(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024Ilb._0024Vod(_1);
	}

	public void _0024wod(Action _1)
	{
		_0024Ilb._0024wod(_1);
	}

	public void _0024Wod(Action _1)
	{
		_0024Ilb._0024Wod(_1);
	}

	public void _0024xod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024Ilb._0024xod(_1);
	}

	public void _0024Xod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024Ilb._0024Xod(_1);
	}

	public void _0024yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024Ilb._0024yod(_1);
	}

	public void _0024Yod(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024Ilb._0024Yod(_1);
	}

	public void _0024zod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024Ilb._0024zod(_1);
	}

	public void _0024Zod(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024Ilb._0024Zod(_1);
	}

	public void _0024aOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024Ilb._0024aOd(_1);
	}

	public void _0024AOd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024Ilb._0024AOd(_1);
	}

	public void _0024bOd(Action<List<RandomEvent>> _1)
	{
		_0024Ilb._0024bOd(_1);
	}

	public void _0024BOd(Action<List<RandomEvent>> _1)
	{
		_0024Ilb._0024BOd(_1);
	}

	public void _0024cOd(Action<GameFunctionType> _1)
	{
		_0024Ilb._0024cOd(_1);
	}

	public void _0024COd(Action<GameFunctionType> _1)
	{
		_0024Ilb._0024COd(_1);
	}

	public void _0024dOd(Action _1)
	{
		_0024Ilb._0024dOd(_1);
	}

	public void _0024DOd(Action _1)
	{
		_0024Ilb._0024DOd(_1);
	}

	public void _0024eOd(Action _1)
	{
		_0024Ilb._0024eOd(_1);
	}

	public void _0024EOd(Action _1)
	{
		_0024Ilb._0024EOd(_1);
	}

	public void _0024fOd(Action<List<int>> _1)
	{
		_0024Ilb._0024fOd(_1);
	}

	public void _0024FOd(Action<List<int>> _1)
	{
		_0024Ilb._0024FOd(_1);
	}

	public void _0024gOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		_0024Ilb._0024gOd(_1);
	}

	public void _0024GOd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		_0024Ilb._0024GOd(_1);
	}

	public void _0024hOd(Action _1)
	{
		_0024Ilb._0024hOd(_1);
	}

	public void _0024HOd(Action _1)
	{
		_0024Ilb._0024HOd(_1);
	}

	public void _0024iOd(Action<UserSummary, bool> _1)
	{
		_0024Ilb._0024iOd(_1);
	}

	public void _0024IOd(Action<UserSummary, bool> _1)
	{
		_0024Ilb._0024IOd(_1);
	}

	public void _0024jOd(Action<List<ulong>> _1)
	{
		_0024Ilb._0024jOd(_1);
	}

	public void _0024JOd(Action<List<ulong>> _1)
	{
		_0024Ilb._0024JOd(_1);
	}

	public void _0024kOd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024Ilb._0024kOd(_1, _1, _1);
	}

	public void _0024KOd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024Ilb._0024KOd(_1, _1, _1);
	}

	public void _0024lOd(Action<int> _1)
	{
		_0024Ilb._0024lOd(_1);
	}

	public void _0024LOd(Action<int> _1)
	{
		_0024Ilb._0024LOd(_1);
	}

	public void _0024mOd(Action<DateTime> _1)
	{
		_0024Ilb._0024mOd(_1);
	}

	public void _0024MOd(Action<DateTime> _1)
	{
		_0024Ilb._0024MOd(_1);
	}

	public void _0024nOd(Action<int, bool> _1)
	{
		_0024Ilb._0024nOd(_1);
	}

	public void _0024NOd(Action<int, bool> _1)
	{
		_0024Ilb._0024NOd(_1);
	}

	public void _0024oOd(Action<int> _1)
	{
		_0024Ilb._0024oOd(_1);
	}

	public void _0024OOd(Action<int> _1)
	{
		_0024Ilb._0024OOd(_1);
	}

	public void _0024pOd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024pOd(_1);
	}

	public void _0024POd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024POd(_1);
	}

	public void _0024qOd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024qOd(_1);
	}

	public void _0024QOd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024QOd(_1);
	}

	public void _0024rOd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024rOd(_1);
	}

	public void _0024ROd(Action<ILBOperationalActivityBase> _1)
	{
		_0024Ilb._0024ROd(_1);
	}

	public void _0024sOd(Action<int, int> _1)
	{
		_0024Ilb._0024sOd(_1);
	}

	public void _0024SOd(Action<int, int> _1)
	{
		_0024Ilb._0024SOd(_1);
	}

	public void _0024tOd(Action<int, int, int> _1)
	{
		_0024Ilb._0024tOd(_1);
	}

	public void _0024TOd(Action<int, int, int> _1)
	{
		_0024Ilb._0024TOd(_1);
	}

	public void _0024uOd(Action<int> _1)
	{
		m_compHomeBase._0024oge(_1);
	}

	public void _0024UOd(Action<int> _1)
	{
		m_compHomeBase._0024Oge(_1);
	}

	public void _0024vOd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024Ilb._0024vOd(_1);
	}

	public void _0024VOd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024Ilb._0024VOd(_1);
	}

	public void _0024wOd(Action<int> _1)
	{
		_0024Ilb._0024wOd(_1);
	}

	public void _0024WOd(Action<int> _1)
	{
		_0024Ilb._0024WOd(_1);
	}

	public IPlayerBasicInfoDataContainerBase _0024UPd()
	{
		return _0024hlb._0024UPd();
	}

	public IWorldMapDataContainerBase _0024vPd()
	{
		return _0024hlb._0024vPd();
	}

	public ICharacterDataContainerBase _0024VPd()
	{
		return _0024hlb._0024VPd();
	}

	public IBagDataContainerBase _0024wPd()
	{
		return _0024hlb._0024wPd();
	}

	public IRiftDataContainerBase _0024WPd()
	{
		return _0024hlb._0024WPd();
	}

	public IBattleDataContainerBase _0024xPd()
	{
		return _0024hlb._0024xPd();
	}

	public ISelectCardDataContainerBase _0024XPd()
	{
		return _0024hlb._0024XPd();
	}

	public IMailDataContainerBase _0024yPd()
	{
		return _0024hlb._0024yPd();
	}

	public IChatDataContainerBase _0024YPd()
	{
		return _0024hlb._0024YPd();
	}

	public IFriendDataContainerBase _0024zPd()
	{
		return _0024hlb._0024zPd();
	}

	public IDelegateMissionDataContainerBase _0024ZPd()
	{
		return _0024hlb._0024ZPd();
	}

	public IPrestigeDataContainerBase _0024aqd()
	{
		return _0024hlb._0024aqd();
	}

	public IEveryDaySignDataContainerBase _0024Aqd()
	{
		return _0024hlb._0024Aqd();
	}

	public IArenaDataContainerBase _0024bqd()
	{
		return _0024hlb._0024bqd();
	}

	public IPeakArenaDataContainerBase _0024Bqd()
	{
		return _0024hlb._0024Bqd();
	}

	public IPushDataContainerBase _0024cqd()
	{
		return _0024hlb._0024cqd();
	}

	public IMissionDataContainerBase _0024Cqd()
	{
		return _0024hlb._0024Cqd();
	}

	public IDataStatisticsDataContainerBase _0024dqd()
	{
		return _0024hlb._0024dqd();
	}

	public IFixedStoresDataContainerBase _0024Dqd()
	{
		return _0024hlb._0024Dqd();
	}

	public IRandomStoresDataContainerBase _0024eqd()
	{
		return _0024hlb._0024eqd();
	}

	public ISecretsDailyCopyDataContainerBase _0024Eqd()
	{
		return _0024hlb._0024Eqd();
	}

	public ISummaryDataContainerBase _0024fqd()
	{
		return _0024hlb._0024fqd();
	}

	public IBusinessCardDataContainerBase _0024Fqd()
	{
		return _0024hlb._0024Fqd();
	}

	public IUserSimpleInfoDataContainerBase _0024gqd()
	{
		return _0024hlb._0024gqd();
	}

	public ICharSimpleInfoDataContainerBase _0024Gqd()
	{
		return _0024hlb._0024Gqd();
	}

	public IComposeDataContainerBase _0024hqd()
	{
		return _0024hlb._0024hqd();
	}

	public ISurveyDataContainerBase _0024Hqd()
	{
		return _0024hlb._0024Hqd();
	}

	public ICampsiteDataContainerBase _0024iqd()
	{
		return _0024hlb._0024iqd();
	}

	public IDanmakuDataContainerBase _0024Iqd()
	{
		return _0024hlb._0024Iqd();
	}

	public IGuildDataContainerBase _0024jqd()
	{
		return _0024hlb._0024jqd();
	}

	public ICommentDataContainerBase _0024Jqd()
	{
		return _0024hlb._0024Jqd();
	}

	public IMountainDataContainerBase _0024kqd()
	{
		return _0024hlb._0024kqd();
	}

	public ICliqueManualDataContainerBase _0024Kqd()
	{
		return _0024hlb._0024Kqd();
	}

	public IAbysslChallengeDataContainerBase _0024Zqd()
	{
		return _0024hlb._0024Zqd();
	}

	public ISwordCompetitionDataContainerBase _0024aQd()
	{
		return _0024hlb._0024aQd();
	}

	public IRaffleDataContainerBase _0024AQd()
	{
		return _0024hlb._0024AQd();
	}

	public IShrineDataContainerBase _0024lqd()
	{
		return _0024hlb._0024lqd();
	}

	public IHalloweenDataContainerBase _0024Lqd()
	{
		return _0024hlb._0024Lqd();
	}

	public IOperationalActivityDataContainerBase _0024mqd()
	{
		return _0024hlb._0024mqd();
	}

	public IShareBookDataContainerBase _0024Mqd()
	{
		return _0024hlb._0024Mqd();
	}

	public IRankingListDataContainerBase _0024nqd()
	{
		return _0024hlb._0024nqd();
	}

	public IResourceDataContainerBase _0024Nqd()
	{
		return _0024hlb._0024Nqd();
	}

	public IGiftStoreDataContainerBase _0024oqd()
	{
		return _0024hlb._0024oqd();
	}

	public IRechargeStoreDataContainerBase _0024Oqd()
	{
		return _0024hlb._0024Oqd();
	}

	public IUnrealSeaDataContainerBase _0024pqd()
	{
		return _0024hlb._0024pqd();
	}

	public ITeamDataContainerBase _0024Pqd()
	{
		return _0024hlb._0024Pqd();
	}

	public IMotseTheoryDataContainerBase _0024qqd()
	{
		return _0024hlb._0024qqd();
	}

	public IExchangeStoreDataContainerBase _0024Qqd()
	{
		return _0024hlb._0024Qqd();
	}

	public IChasmDataContainerBase _0024rqd()
	{
		return _0024hlb._0024rqd();
	}

	public IOldRegionDataContainerBase _0024Rqd()
	{
		return _0024hlb._0024Rqd();
	}

	public IBuddhaDataContainerBase _0024sqd()
	{
		return _0024hlb._0024sqd();
	}

	public ISoulPlanDataContainerBase _0024Sqd()
	{
		return _0024hlb._0024Sqd();
	}

	public IActivityCampDataContainerBase _0024tqd()
	{
		return _0024hlb._0024tqd();
	}

	public IShilipoGameDataContainerBase _0024Tqd()
	{
		return _0024hlb._0024Tqd();
	}

	public IBossChallengeDataContainerBase _0024uqd()
	{
		return _0024hlb._0024uqd();
	}

	public IBattlePassDataContainerBase _0024Uqd()
	{
		return _0024hlb._0024Uqd();
	}

	public IDiceDataContainerBase _0024vqd()
	{
		return _0024hlb._0024vqd();
	}

	public IClimbTowerDataContainerBase _0024Vqd()
	{
		return _0024hlb._0024Vqd();
	}

	public IJiuruTowerDataContainerBase _0024wqd()
	{
		return _0024hlb._0024wqd();
	}

	public IFundDataContainerBase _0024Wqd()
	{
		return _0024hlb._0024Wqd();
	}

	public IGuildBattleDataContainerBase _0024xqd()
	{
		return _0024hlb._0024xqd();
	}

	public IHomeDataContainerBase _0024Xqd()
	{
		return _0024hlb._0024Xqd();
	}

	public IBaoQingTianDataContainerBase _0024yqd()
	{
		return _0024hlb._0024yqd();
	}

	public IBossChallengeExDataContainerBase _0024Yqd()
	{
		return _0024hlb._0024Yqd();
	}

	public ICliqueChallengeDataContainerBase _0024zqd()
	{
		return _0024hlb._0024zqd();
	}

	public IJewelryPlanDataContainerBase _0024bQd()
	{
		return _0024hlb._0024bQd();
	}

	public ITianDiZhanJiDataContainerBase _0024BQd()
	{
		return _0024hlb._0024BQd();
	}

	public ITianDiJourneyDataContainerBase _0024cQd()
	{
		return _0024hlb._0024cQd();
	}

	public ITearlessGateDataContainerBase _0024CQd()
	{
		return _0024hlb._0024CQd();
	}

	public IDunHuangMuralDataContainerBase _0024dQd()
	{
		return _0024hlb._0024dQd();
	}

	public IFaBaoDataContainerBase _0024eQd()
	{
		return _0024hlb._0024eQd();
	}

	public IFishDataContainerBase _0024DQd()
	{
		return _0024hlb._0024DQd();
	}

	public IYunShanDataContainerBase _0024EQd()
	{
		return _0024hlb._0024EQd();
	}

	public IBackFlowDataContainerBase _0024fQd()
	{
		return _0024hlb._0024fQd();
	}

	public IProgressRewardDataContainerBase _0024FQd()
	{
		return _0024hlb._0024FQd();
	}

	public ICustomizedCharacterDataContainerBase _0024gQd()
	{
		return _0024hlb._0024gQd();
	}

	public ISelfBuildSectDataContainerBase _0024GQd()
	{
		return _0024hlb._0024GQd();
	}

	public IPreviewLevelDataContainerBase _0024hQd()
	{
		return _0024hlb._0024hQd();
	}

	public ISouShenDataContainerBase _0024HQd()
	{
		return _0024hlb._0024HQd();
	}

	public IAppointDataContainerBase _0024iQd()
	{
		return _0024hlb._0024iQd();
	}

	public IXiyouDataContainerBase _0024IQd()
	{
		return _0024hlb._0024IQd();
	}

	public IEquipSeparatorDataContainerBase _0024jQd()
	{
		return _0024hlb._0024jQd();
	}

	public IStarShiftDataContainerBase _0024JQd()
	{
		return _0024hlb._0024JQd();
	}

	public IRiftReviewDataContainerBase _0024kQd()
	{
		return _0024hlb._0024kQd();
	}

	public IJiuruCompanionDataContainerBase _0024KQd()
	{
		return _0024hlb._0024KQd();
	}

	public IULRBoxDataContainerBase _0024lQd()
	{
		return _0024hlb._0024lQd();
	}

	public IFaBaoChallengeDataContainerBase _0024LQd()
	{
		return _0024hlb._0024LQd();
	}

	public IEightDiagramDataContainerBase _0024mQd()
	{
		return _0024hlb._0024mQd();
	}

	public IAbyssReappearDataContainerBase _0024MQd()
	{
		return _0024hlb._0024MQd();
	}

	public ICloudGalleryDataContainerBase _0024nQd()
	{
		return _0024hlb._0024nQd();
	}

	public IFengShenDataContainerBase _0024NQd()
	{
		return _0024hlb._0024NQd();
	}

	public ICrosswordDataContainerBase _0024oQd()
	{
		return _0024hlb._0024oQd();
	}

	public IHotSpringDataContainerBase _0024OQd()
	{
		return _0024hlb._0024OQd();
	}

	public ISelectWishJewelryDataContainerBase _0024pQd()
	{
		return _0024hlb._0024pQd();
	}

	public IGDTribulationDataContainerBase _0024PQd()
	{
		return _0024hlb._0024PQd();
	}

	public IRelicBattleDataContainerBase _0024qQd()
	{
		return _0024hlb._0024qQd();
	}

	public ICTriditionalStyleDataContainerBase _0024QQd()
	{
		return _0024hlb._0024QQd();
	}

	public IBotGameDataContainerBase _0024rQd()
	{
		return _0024hlb._0024rQd();
	}

	public IVoteDataContainerBase _0024RQd()
	{
		return _0024hlb._0024RQd();
	}

	public IJiuRuProDataContainerBase _0024sQd()
	{
		return _0024hlb._0024sQd();
	}

	public ICelebrityStoryDataContainerBase _0024SQd()
	{
		return _0024hlb._0024SQd();
	}

	public IStorySummaryDataContainerBase _0024tQd()
	{
		return _0024hlb._0024tQd();
	}

	public IOldWorldClassicDataContainerBase _0024TQd()
	{
		return _0024hlb._0024TQd();
	}

	public IRedPointDataContainerBase _0024uQd()
	{
		return _0024hlb._0024uQd();
	}

	public ISimulationGameDataContainerBase _0024UQd()
	{
		return _0024hlb._0024UQd();
	}

	public IWuDaoCupDataContainerBase _0024vQd()
	{
		return _0024hlb._0024vQd();
	}

	public ISixXuanXuDataContainerBase _0024VQd()
	{
		return _0024hlb._0024VQd();
	}

	public ITaiWuXiShuaiDataContainerBase _0024wQd()
	{
		return _0024hlb._0024wQd();
	}

	public int _0024bWD()
	{
		return _0024jlb._0024bWD();
	}

	public void _0024BWD(int _1, ConfigDataWorldMapInfo _1)
	{
		_0024jlb._0024BWD(_1, _1);
	}

	public WayPointInfo _0024cWD(int _1)
	{
		return _0024jlb._0024cWD(_1);
	}

	public bool _0024CWD(int _1, out int _1)
	{
		return _0024jlb._0024CWD(_1, out _1);
	}

	public bool _0024dWD(int _1, int _1 = 0)
	{
		return _0024jlb._0024dWD(_1, _1);
	}

	public List<int> _0024DWD(int _1)
	{
		return _0024jlb._0024DWD(_1);
	}

	public List<int> _0024eWD(int _1)
	{
		return _0024jlb._0024eWD(_1);
	}

	public void _0024EWD(int _1)
	{
		_0024jlb._0024EWD(_1);
	}

	public bool _0024fWD(int _1, out int _1, out int _1)
	{
		return _0024jlb._0024fWD(_1, out _1, out _1);
	}

	public void _0024FWD(int _1, int _1)
	{
		_0024jlb._0024FWD(_1, _1);
	}

	public IChapter _0024gWD(int _1)
	{
		return _0024jlb._0024gWD(_1);
	}

	public bool _0024GWD(int _1, out int _1)
	{
		return _0024jlb._0024GWD(_1, out _1);
	}

	public void _0024hWD(int _1)
	{
		_0024jlb._0024hWD(_1);
	}

	public bool _0024HWD(int _1)
	{
		return _0024jlb._0024HWD(_1);
	}

	public WorldInfo _0024iWD(int _1)
	{
		return _0024jlb._0024iWD(_1);
	}

	public bool _0024IWD(int _1)
	{
		return _0024jlb._0024IWD(_1);
	}

	public IPointNode _0024jWD(int _1)
	{
		return _0024jlb._0024jWD(_1);
	}

	public bool _0024SlD(out int _1)
	{
		return _0024wlb._0024SlD(out _1);
	}

	public bool _0024tlD(List<BagItem> _1, out int _1)
	{
		return _0024wlb._0024tlD(_1, out _1);
	}

	public int _0024ulD()
	{
		return _0024wlb._0024ulD();
	}

	public int _0024UlD()
	{
		return _0024wlb._0024UlD();
	}

	public int _0024vlD()
	{
		return _0024wlb._0024vlD();
	}

	public int _0024VlD(CampType _1)
	{
		return _0024wlb._0024VlD(_1);
	}

	public bool _0024wlD(int _1, int _1, out int _1, int _1 = -1)
	{
		return _0024wlb._0024wlD(_1, _1, out _1, _1);
	}

	public bool _0024WlD(int _1, int _1, out int _1)
	{
		return _0024wlb._0024WlD(_1, _1, out _1);
	}

	public bool _0024xlD(int _1, out int _1)
	{
		return _0024wlb._0024xlD(_1, out _1);
	}

	public bool _0024ALD(int _1)
	{
		return _0024wlb._0024ALD(_1);
	}

	public bool _0024bLD(int _1)
	{
		return _0024wlb._0024bLD(_1);
	}

	public bool _0024BLD(int _1, out int _1)
	{
		return _0024wlb._0024BLD(_1, out _1);
	}

	public bool _0024cLD(int _1)
	{
		return _0024wlb._0024cLD(_1);
	}

	public bool _0024CLD(int _1)
	{
		return _0024wlb._0024CLD(_1);
	}

	public bool _0024dLD(int _1)
	{
		return _0024wlb._0024dLD(_1);
	}

	public bool _0024DLD(int _1, out int _1)
	{
		return _0024wlb._0024DLD(_1, out _1);
	}

	public void _0024eLD(int _1)
	{
		_0024wlb._0024eLD(_1);
	}

	public bool _0024XlD(int _1)
	{
		return _0024wlb._0024XlD(_1);
	}

	public bool _0024ylD(int _1, out int _1)
	{
		return _0024wlb._0024ylD(_1, out _1);
	}

	public int _0024YlD()
	{
		return _0024wlb._0024YlD();
	}

	public void _0024zlD(int _1)
	{
		_0024wlb._0024zlD(_1);
	}

	public bool _0024ZlD(int _1)
	{
		return _0024wlb._0024ZlD(_1);
	}

	public int _0024aLD()
	{
		return _0024wlb._0024aLD();
	}

	public bool _0024JWD(int _1, int _1, int _1, out int _1)
	{
		return _0024jlb._0024JWD(_1, _1, _1, out _1);
	}

	public bool _0024kWD(int _1, int _1)
	{
		return _0024jlb._0024kWD(_1, _1);
	}

	public void _0024KWD(RandomEvent _1)
	{
		_0024jlb._0024KWD(_1);
	}

	public bool _0024lWD(int _1, int _1, int _1, out int _1)
	{
		return _0024jlb._0024lWD(_1, _1, _1, out _1);
	}

	public bool _0024LWD(int _1, out int _1)
	{
		return _0024jlb._0024LWD(_1, out _1);
	}

	public bool _0024mWD(IDictionary<int, int> _1, out int _1)
	{
		return _0024jlb._0024mWD(_1, out _1);
	}

	public bool _0024aMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024aMD(_1, _1, out _1);
	}

	public bool _0024fND(int _1, int _1, int _1, out int _1)
	{
		return _0024klb._0024fND(_1, _1, _1, out _1);
	}

	public int _0024FND(int _1, int _1, int _1)
	{
		return _0024klb._0024FND(_1, _1, _1);
	}

	public IList<ItemInfo> _0024gND(int _1, int _1, int _1)
	{
		return _0024klb._0024gND(_1, _1, _1);
	}

	public void _0024GND(int _1, int _1, int _1)
	{
		_0024klb._0024GND(_1, _1, _1);
	}

	public bool _0024oMD(int _1, int _1, bool _1, out int _1, out int _1, out int _1)
	{
		return _0024klb._0024oMD(_1, _1, _1, out _1, out _1, out _1);
	}

	public bool _0024LnD(int _1, int _1, int _1, out int _1)
	{
		return _0024klb._0024LnD(_1, _1, _1, out _1);
	}

	public bool _0024mnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024mnD(_1, _1, out _1);
	}

	public void _0024MnD(int _1, int _1, int _1)
	{
		_0024klb._0024MnD(_1, _1, _1);
	}

	public void _0024nnD(int _1, int _1)
	{
		_0024klb._0024nnD(_1, _1);
	}

	public IEnumerable<KillEffectInfo> _0024NnD()
	{
		return _0024klb._0024NnD();
	}

	public KillEffectInfo _0024onD(int _1)
	{
		return _0024klb._0024onD(_1);
	}

	public void _0024OnD(int _1, int _1)
	{
		_0024klb._0024OnD(_1, _1);
	}

	public void _0024pnD(int _1, int _1)
	{
		_0024klb._0024pnD(_1, _1);
	}

	public bool _0024fnD(int _1, bool _1, ref int _1, int _1, out int _1)
	{
		return _0024klb._0024fnD(_1, _1, ref _1, _1, out _1);
	}

	public int _0024EnD(int _1)
	{
		return _0024klb._0024EnD(_1);
	}

	public bool _0024lnD(int _1, out int _1)
	{
		return _0024klb._0024lnD(_1, out _1);
	}

	public bool _0024FnD(int _1, out int _1)
	{
		return _0024klb._0024FnD(_1, out _1);
	}

	public void _0024gnD(int _1, InnerForceRefinedInfo _1)
	{
		_0024klb._0024gnD(_1, _1);
	}

	public bool _0024GnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024GnD(_1, _1, out _1);
	}

	public void _0024hnD(int _1, int _1, bool _1)
	{
		_0024klb._0024hnD(_1, _1, _1);
	}

	public bool _0024HnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024HnD(_1, _1, out _1);
	}

	public bool _0024inD(int _1, int _1, out int _1)
	{
		return _0024klb._0024inD(_1, _1, out _1);
	}

	public void _0024InD(int _1, int _1)
	{
		_0024klb._0024InD(_1, _1);
	}

	public CharacterInfo _0024omD(int _1)
	{
		return _0024klb._0024omD(_1);
	}

	public IStaticActor _0024qmD(int _1)
	{
		return _0024klb._0024qmD(_1);
	}

	public IEnumerable<IStaticActor> _0024QmD()
	{
		return _0024klb._0024QmD();
	}

	public IEnumerable<IStaticActor> _0024rmD(IEnumerable<int> _1)
	{
		return _0024klb._0024rmD(_1);
	}

	public bool _0024RmD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null)
	{
		return _0024klb._0024RmD(_1, out _1, _1, _1);
	}

	public bool _0024tmD(int _1, out int _1)
	{
		return _0024klb._0024tmD(_1, out _1);
	}

	public bool _0024TmD(int _1, out int _1)
	{
		return _0024klb._0024TmD(_1, out _1);
	}

	public bool _0024LMD(int _1, out int _1)
	{
		return _0024klb._0024LMD(_1, out _1);
	}

	public bool _0024mMD(int _1, out int _1)
	{
		return _0024klb._0024mMD(_1, out _1);
	}

	public bool _0024RnD(int _1, bool _1, int _1, out int _1)
	{
		return _0024klb._0024RnD(_1, _1, _1, out _1);
	}

	public bool _0024snD(int _1, bool _1, int _1, out int _1)
	{
		return _0024klb._0024snD(_1, _1, _1, out _1);
	}

	public bool _0024QnD(int _1, bool _1, int _1, out int _1)
	{
		return _0024klb._0024QnD(_1, _1, _1, out _1);
	}

	public bool _0024rnD(int _1, bool _1, int _1, out int _1)
	{
		return _0024klb._0024rnD(_1, _1, _1, out _1);
	}

	public RiftBattleLevelInfo _0024MWD(int _1)
	{
		return _0024Klb._0024MWD(_1);
	}

	public bool _0024nWD(int _1, out int _1)
	{
		return _0024Klb._0024nWD(_1, out _1);
	}

	public bool _0024NWD(int _1, int _1, out int _1)
	{
		return _0024Klb._0024NWD(_1, _1, out _1);
	}

	public bool _0024oWD(int _1, int _1)
	{
		return _0024Klb._0024oWD(_1, _1);
	}

	public bool _0024OWD(int _1, int _1, out int _1)
	{
		return _0024Klb._0024OWD(_1, _1, out _1);
	}

	public bool _0024pWD(int _1, out int _1)
	{
		return _0024Klb._0024pWD(_1, out _1);
	}

	public bool _0024PWD(int _1, out int _1)
	{
		return _0024Klb._0024PWD(_1, out _1);
	}

	public bool _0024qWD(int _1)
	{
		return _0024Klb._0024qWD(_1);
	}

	public int _0024QWD(int _1)
	{
		return _0024Klb._0024QWD(_1);
	}

	public bool _0024rWD(int _1, List<BagItem> _1, out int _1)
	{
		return _0024Klb._0024rWD(_1, _1, out _1);
	}

	public bool _0024RWD(int _1)
	{
		return _0024Klb._0024RWD(_1);
	}

	public int _0024sWD()
	{
		return _0024Klb._0024sWD();
	}

	public int _0024SWD()
	{
		return _0024Klb._0024SWD();
	}

	public int _0024tWD()
	{
		return _0024Klb._0024tWD();
	}

	public int _0024TWD()
	{
		return _0024Klb._0024TWD();
	}

	public ConfigDataRiftUnrealSeaInfo _0024uWD()
	{
		return _0024Klb._0024uWD();
	}

	public bool _0024UWD(int _1)
	{
		return _0024Klb._0024UWD(_1);
	}

	public bool _0024vWD(int _1, out int _1)
	{
		return _0024Klb._0024vWD(_1, out _1);
	}

	public bool _0024WMD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024klb._0024WMD(_1, _1, out _1);
	}

	public bool _0024xMD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024klb._0024xMD(_1, _1, out _1);
	}

	public bool _0024XMD(int _1, long _1, bool _1, out int _1)
	{
		return _0024klb._0024XMD(_1, _1, _1, out _1);
	}

	public bool _0024yMD(int _1, long _1, bool _1, out int _1)
	{
		return _0024klb._0024yMD(_1, _1, _1, out _1);
	}

	public bool _0024YMD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024klb._0024YMD(_1, _1, out _1);
	}

	public void _0024zMD(int _1, CharacterEquipType _1)
	{
		_0024klb._0024zMD(_1, _1);
	}

	public bool _0024ZMD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		return _0024klb._0024ZMD(_1, _1, _1, out _1);
	}

	public void _0024anD(int _1, CharacterEquipType _1, int _1)
	{
		_0024klb._0024anD(_1, _1, _1);
	}

	public Dictionary<int, int> _0024AnD(int _1, CharacterEquipType _1, int _1)
	{
		return _0024klb._0024AnD(_1, _1, _1);
	}

	public bool _0024bnD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		return _0024klb._0024bnD(_1, _1, _1, out _1);
	}

	public bool _0024VWD(int _1, bool _1, DateTime _1, out SelectCardCostTypeResult _1, out int _1)
	{
		return _0024llb._0024VWD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024wWD(int _1, IReadOnlyList<int> _1, out int _1)
	{
		return _0024llb._0024wWD(_1, _1, out _1);
	}

	public bool _0024WWD(int _1, out int _1)
	{
		return _0024llb._0024WWD(_1, out _1);
	}

	public SelectCardCostTypeResult _0024xWD(int _1, bool _1, DateTime _1)
	{
		return _0024llb._0024xWD(_1, _1, _1);
	}

	public bool _0024XWD(int _1)
	{
		return _0024llb._0024XWD(_1);
	}

	public void _0024yWD(int _1)
	{
		_0024llb._0024yWD(_1);
	}

	public DateTime _0024YWD(int _1)
	{
		return _0024llb._0024YWD(_1);
	}

	public DateTime _0024zWD(int _1)
	{
		return _0024llb._0024zWD(_1);
	}

	public bool _0024ZWD(int _1)
	{
		return _0024llb._0024ZWD(_1);
	}

	public CardPoolInfo _0024axD(int _1)
	{
		return _0024llb._0024axD(_1);
	}

	public bool _0024AxD(int _1, bool _1, int _1, int _1, out int _1)
	{
		return _0024llb._0024AxD(_1, _1, _1, _1, out _1);
	}

	public int _0024bxD(int _1)
	{
		return _0024llb._0024bxD(_1);
	}

	public int _0024BxD(int _1, int _1, int _1)
	{
		return _0024llb._0024BxD(_1, _1, _1);
	}

	public void _0024cxD(int _1)
	{
		_0024llb._0024cxD(_1);
	}

	public void _0024CxD(int _1, int _1, int _1)
	{
		_0024llb._0024CxD(_1, _1, _1);
	}

	public bool _0024dxD(int _1, out int _1)
	{
		return _0024llb._0024dxD(_1, out _1);
	}

	public bool _0024hND(int _1, int _1, out int _1)
	{
		return _0024klb._0024hND(_1, _1, out _1);
	}

	public bool _0024HND(int _1, int _1, ref int _1, out int _1)
	{
		return _0024klb._0024HND(_1, _1, ref _1, out _1);
	}

	public bool _0024iND(int _1, out int _1)
	{
		return _0024klb._0024iND(_1, out _1);
	}

	public bool _0024IND(int _1, out int _1)
	{
		return _0024klb._0024IND(_1, out _1);
	}

	public bool _0024jND(int _1, long _1, int _1, out int _1)
	{
		return _0024klb._0024jND(_1, _1, _1, out _1);
	}

	public bool _0024JND(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1)
	{
		return _0024klb._0024JND(_1, _1, _1, out _1, out _1, out _1);
	}

	public bool _0024kND(int _1, long _1, int _1, out int _1)
	{
		return _0024klb._0024kND(_1, _1, _1, out _1);
	}

	public bool _0024KND(int _1, long _1, out int _1)
	{
		return _0024klb._0024KND(_1, _1, out _1);
	}

	public bool _0024lND(int _1, long _1, out int _1)
	{
		return _0024klb._0024lND(_1, _1, out _1);
	}

	public int _0024umD()
	{
		return _0024klb._0024umD();
	}

	public bool _0024UmD(int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024klb._0024UmD(_1, _1, out _1);
	}

	public bool _0024vmD(int _1, int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024klb._0024vmD(_1, _1, _1, out _1);
	}

	public bool _0024VmD(int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024klb._0024VmD(_1, _1, out _1);
	}

	public void _0024wmD(int _1, InnerPowerBranch _1, int _1, bool _1 = false)
	{
		_0024klb._0024wmD(_1, _1, _1, _1);
	}

	public Dictionary<int, int> _0024WmD(int _1, InnerPowerBranch _1, int _1, int _1)
	{
		return _0024klb._0024WmD(_1, _1, _1, _1);
	}

	public bool _0024BnD(int _1, out int _1, out int _1)
	{
		return _0024klb._0024BnD(_1, out _1, out _1);
	}

	public List<CharacterFastUpgradeInfo> _0024cnD(int _1)
	{
		return _0024klb._0024cnD(_1);
	}

	public bool _0024CnD(int _1, int _1, out CharacterFastUpgradeInfo _1)
	{
		return _0024klb._0024CnD(_1, _1, out _1);
	}

	public bool _0024dnD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1)
	{
		return _0024klb._0024dnD(_1, _1, out _1, out _1);
	}

	public bool _0024DnD(int _1, int _1, CharacterFastUpgradeInfo _1 = null)
	{
		return _0024klb._0024DnD(_1, _1, _1);
	}

	public bool _0024enD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		return _0024klb._0024enD(_1, _1, out _1, out _1);
	}

	public bool _0024xmD(int _1, int _1, out int _1)
	{
		return _0024klb._0024xmD(_1, _1, out _1);
	}

	public bool _0024XmD(int _1, int _1, out int _1)
	{
		return _0024klb._0024XmD(_1, _1, out _1);
	}

	public bool _0024ymD(int _1, int _1)
	{
		return _0024klb._0024ymD(_1, _1);
	}

	public bool _0024XnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024XnD(_1, _1, out _1);
	}

	public void _0024ynD(int _1, int _1)
	{
		_0024klb._0024ynD(_1, _1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024YnD(int _1)
	{
		return _0024klb._0024YnD(_1);
	}

	public bool _0024znD(int _1, out int _1)
	{
		return _0024klb._0024znD(_1, out _1);
	}

	public void _0024ZnD(int _1)
	{
		_0024klb._0024ZnD(_1);
	}

	public bool _0024aND(int _1, int _1, out int _1)
	{
		return _0024klb._0024aND(_1, _1, out _1);
	}

	public void _0024AND(int _1, int _1)
	{
		_0024klb._0024AND(_1, _1);
	}

	public bool _0024bND(int _1, out int _1)
	{
		return _0024klb._0024bND(_1, out _1);
	}

	public List<CharacterFetterInfo> _0024lMD()
	{
		return _0024klb._0024lMD();
	}

	public bool _0024BND(int _1, int _1, out int _1)
	{
		return _0024klb._0024BND(_1, _1, out _1);
	}

	public bool _0024cND(int _1, int _1, out int _1)
	{
		return _0024klb._0024cND(_1, _1, out _1);
	}

	public bool _0024CND(int _1, int _1, out int _1)
	{
		return _0024klb._0024CND(_1, _1, out _1);
	}

	public bool _0024dND(int _1, int _1, out int _1)
	{
		return _0024klb._0024dND(_1, _1, out _1);
	}

	public bool _0024pMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024pMD(_1, _1, out _1);
	}

	public bool _0024PMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024PMD(_1, _1, out _1);
	}

	public IEnumerable<CharacterInfo> _0024SmD()
	{
		return _0024klb._0024SmD();
	}

	public List<IStaticActor> _0024IMD(int _1)
	{
		return _0024klb._0024IMD(_1);
	}

	public bool _0024jMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024jMD(_1, _1, out _1);
	}

	public bool _0024JMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024JMD(_1, _1, out _1);
	}

	public HashSet<int> _0024kMD(int _1)
	{
		return _0024klb._0024kMD(_1);
	}

	public bool _0024CMD(int _1)
	{
		return _0024klb._0024CMD(_1);
	}

	public bool _0024dMD(int _1)
	{
		return _0024klb._0024dMD(_1);
	}

	public bool _0024DMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024DMD(_1, _1, out _1);
	}

	public void _0024eMD(int _1, out int _1, out int _1)
	{
		_0024klb._0024eMD(_1, out _1, out _1);
	}

	public int _0024DxD(int _1)
	{
		return _0024klb._0024DND(_1);
	}

	public int _0024exD(int _1)
	{
		return _0024klb._0024eND(_1);
	}

	public IStaticActorPool _0024EMD(int _1, int _1, BattleType _1 = BattleType.BattleType_None)
	{
		return _0024klb._0024EMD(_1, _1, _1);
	}

	public bool _0024fMD(int _1)
	{
		return _0024klb._0024fMD(_1);
	}

	public int _0024FMD(int _1)
	{
		return _0024klb._0024FMD(_1);
	}

	public int _0024gMD()
	{
		return _0024klb._0024gMD();
	}

	public int _0024GMD()
	{
		return _0024klb._0024GMD();
	}

	public int _0024hMD()
	{
		return _0024klb._0024hMD();
	}

	public int _0024HMD()
	{
		return _0024klb._0024HMD();
	}

	public int _0024iMD()
	{
		return _0024klb._0024iMD();
	}

	public CharacterFetterInfo _0024KMD(int _1)
	{
		return _0024klb._0024KMD(_1);
	}

	public bool _0024rMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return _0024klb._0024rMD(_1, _1, _1, out _1);
	}

	public bool _0024RMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return _0024klb._0024RMD(_1, _1, _1, out _1);
	}

	public bool _0024sMD(int _1, int _1, out int _1)
	{
		return _0024klb._0024sMD(_1, _1, out _1);
	}

	public void _0024SMD(int _1, int _1, List<int> _1, bool _1)
	{
		_0024klb._0024SMD(_1, _1, _1, _1);
	}

	public void _0024tMD(int _1, int _1)
	{
		_0024klb._0024tMD(_1, _1);
	}

	public bool _0024TMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1)
	{
		return _0024klb._0024TMD(_1, _1, _1, _1, out _1);
	}

	public void _0024uMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		_0024klb._0024uMD(_1, _1, _1, _1);
	}

	public List<ItemInfo> _0024UMD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024klb._0024UMD(_1, _1, _1, _1);
	}

	public bool _0024lHD(long _1, List<long> _1, List<BagItem> _1)
	{
		return _0024Llb._0024lHD(_1, _1, _1);
	}

	public bool _0024UHD(List<long> _1, out int _1)
	{
		return _0024Llb._0024UHD(_1, out _1);
	}

	public bool _0024vHD(List<long> _1, out int _1)
	{
		return _0024Llb._0024vHD(_1, out _1);
	}

	public bool _0024XHD(long _1)
	{
		return _0024Llb._0024XHD(_1);
	}

	public int _0024yHD(long _1)
	{
		return _0024Llb._0024yHD(_1);
	}

	public int _0024whD(long _1)
	{
		return _0024Llb._0024whD(_1);
	}

	public bool _0024EHD(IEnumerable<long> _1, bool _1)
	{
		return _0024Llb._0024EHD(_1, _1);
	}

	public bool _0024fHD(IEnumerable<long> _1, bool _1, out int _1)
	{
		return _0024Llb._0024fHD(_1, _1, out _1);
	}

	public bool _0024YHD(Rarity _1, int _1, out int _1)
	{
		return _0024Llb._0024YHD(_1, _1, out _1);
	}

	public void _0024zHD(Rarity _1, int _1)
	{
		_0024Llb._0024zHD(_1, _1);
	}

	public int _0024THD(List<long> _1)
	{
		return _0024Llb._0024THD(_1);
	}

	public int _0024sHD(List<long> _1)
	{
		return _0024Llb._0024sHD(_1);
	}

	public int _0024SHD(List<BagItem> _1)
	{
		return _0024Llb._0024SHD(_1);
	}

	public T _0024jhD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024Llb._0024jhD<T>(_1, _1);
	}

	public T _0024JhD<T>(long _1) where T : BagItem
	{
		return _0024Llb._0024JhD<T>(_1);
	}

	public IEnumerable<T> _0024khD<T>(ItemType _1) where T : BagItem
	{
		return _0024Llb._0024khD<T>(_1);
	}

	public IEnumerable<T> _0024KhD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024Llb._0024KhD<T>(_1, _1);
	}

	public IEnumerable<T> _0024lhD<T>() where T : BagItem
	{
		return _0024Llb._0024lhD<T>();
	}

	public IEnumerable<T> _0024LhD<T>(ItemFunType _1) where T : BagItem
	{
		return _0024Llb._0024LhD<T>(_1);
	}

	public bool _0024ShD(IEnumerable<ItemInfo> _1)
	{
		return _0024Llb._0024ShD(_1);
	}

	public bool _0024thD(ItemInfo _1)
	{
		return _0024Llb._0024thD(_1);
	}

	public T _0024ThD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024Llb._0024ThD<T>(_1, _1);
	}

	public IEnumerable<T> _0024uhD<T>() where T : BagItem
	{
		return _0024Llb._0024uhD<T>();
	}

	public bool _0024LHD(SoulItemInfo _1, out int _1)
	{
		return _0024Llb._0024LHD(_1, out _1);
	}

	public int _0024mHD(SoulItemInfo _1, int _1, bool _1 = false)
	{
		return _0024Llb._0024mHD(_1, _1, _1);
	}

	public bool _0024yhD(List<int> _1, out List<BagItem> _1, out long _1, out int _1)
	{
		return _0024Llb._0024yhD(_1, out _1, out _1, out _1);
	}

	public bool _0024RhD()
	{
		return _0024Llb._0024RhD();
	}

	public void _0024nhD(long _1, GameFunctionType _1, string _1 = null)
	{
		_0024Llb._0024nhD(_1, _1, _1);
	}

	public void _0024OhD(ItemInfo _1, GameFunctionType _1, string _1 = null)
	{
		_0024Llb._0024OhD(_1, _1, _1);
	}

	public void _0024NhD(BagItem _1, GameFunctionType _1, string _1 = null, Dictionary<string, object> _1 = null)
	{
		_0024Llb._0024NhD(_1, _1, _1, _1);
	}

	public bool _0024QHD(long _1, int _1, out int _1)
	{
		return _0024Llb._0024QHD(_1, _1, out _1);
	}

	public bool _0024rHD(long _1, out int _1)
	{
		return _0024Llb._0024rHD(_1, out _1);
	}

	public bool _0024RHD(List<long> _1, int _1, out int _1)
	{
		return _0024Llb._0024RHD(_1, _1, out _1);
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024PHD()
	{
		return _0024Llb._0024PHD();
	}

	public void _0024qHD()
	{
		_0024Llb._0024qHD();
	}

	public void _0024MHD(List<SoulRemakeWaitSelectItemInfo> _1)
	{
		_0024Llb._0024MHD(_1);
	}

	public bool _0024nHD(long _1, out int _1)
	{
		return _0024Llb._0024nHD(_1, out _1);
	}

	public int _0024NHD()
	{
		return _0024Llb._0024NHD();
	}

	public void _0024oHD(int _1)
	{
		_0024Llb._0024oHD(_1);
	}

	public void _0024OHD(long _1, int _1)
	{
		_0024Llb._0024OHD(_1, _1);
	}

	public void _0024pHD(long _1)
	{
		_0024Llb._0024pHD(_1);
	}

	public bool _0024FHD(ItemType _1, int _1, int _1)
	{
		return _0024Llb._0024FHD(_1, _1, _1);
	}

	public bool _0024gHD(ItemType _1, int _1, int _1, out int _1, out int _1)
	{
		return _0024Llb._0024gHD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024ZHD(long _1, bool _1, out int _1)
	{
		return _0024Llb._0024ZHD(_1, _1, out _1);
	}

	public bool _0024aiD(IEnumerable<long> _1, bool _1)
	{
		return _0024Llb._0024aiD(_1, _1);
	}

	public bool _0024biD(IEnumerable<long> _1, bool _1, out int _1)
	{
		return _0024Llb._0024biD(_1, _1, out _1);
	}

	public int _0024GHD(ItemType _1, int _1)
	{
		return _0024Llb._0024GHD(_1, _1);
	}

	public bool _0024hHD(int _1, out int _1)
	{
		return _0024Llb._0024hHD(_1, out _1);
	}

	public void _0024HHD(int _1)
	{
		_0024Llb._0024HHD(_1);
	}

	public bool _0024iHD(int _1, int _1, out int _1)
	{
		return _0024Llb._0024iHD(_1, _1, out _1);
	}

	public void _0024IHD(int _1, DateTime _1, int _1)
	{
		_0024Llb._0024IHD(_1, _1, _1);
	}

	public int _0024jHD()
	{
		return _0024Llb._0024jHD();
	}

	public DateTime _0024JHD(int _1)
	{
		return _0024Llb._0024JHD(_1);
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024kHD()
	{
		return _0024Llb._0024kHD();
	}

	public int _0024BiD(SoulItemInfo _1, int _1)
	{
		return _0024Llb._0024BiD(_1, _1);
	}

	public bool _0024YhD(int _1, bool _1, out int _1)
	{
		return _0024Llb._0024YhD(_1, _1, out _1);
	}

	public void _0024miD(out List<BagItem> _1, out List<ItemInfo> _1)
	{
		_0024Llb._0024miD(out _1, out _1);
	}

	public List<ItemInfo> _0024ciD(int _1, int _1, bool _1, out int _1)
	{
		return _0024Llb._0024ciD(_1, _1, _1, out _1);
	}

	public bool _0024CiD(List<long> _1, List<int> _1, bool _1, out int _1, out List<ItemInfo> _1, out int _1)
	{
		return _0024Llb._0024CiD(_1, _1, _1, out _1, out _1, out _1);
	}

	public List<SoulItemInfo> _0024MiD(int _1, List<PropertiesId> _1, bool _1, bool _1 = false)
	{
		return _0024Llb._0024MiD(_1, _1, _1, _1);
	}

	public bool _0024zhD(int _1, int _1, out int _1)
	{
		return _0024Llb._0024zhD(_1, _1, out _1);
	}

	public bool _0024ExD(Mail _1, out int _1)
	{
		return _0024mlb._0024ExD(_1, out _1);
	}

	public List<Mail> _0024fxD()
	{
		return _0024mlb._0024fxD();
	}

	public Mail _0024FxD(ulong _1)
	{
		return _0024mlb._0024FxD(_1);
	}

	public bool _0024gxD(ulong _1, out int _1)
	{
		return _0024mlb._0024gxD(_1, out _1);
	}

	public bool _0024GxD(ulong _1, out int _1, bool _1 = true)
	{
		return _0024mlb._0024GxD(_1, out _1, _1);
	}

	public void _0024hxD(ulong _1)
	{
		_0024mlb._0024hxD(_1);
	}

	public bool _0024HxD(out int _1)
	{
		return _0024mlb._0024HxD(out _1);
	}

	public bool _0024XND(ChatChannelType _1, out int _1)
	{
		return _0024Mlb._0024XND(_1, out _1);
	}

	public void _0024yND(ChatChannelType _1, string _1 = null, string _1 = null)
	{
		_0024Mlb._0024yND(_1, _1, _1);
	}

	public DateTime _0024YND()
	{
		return _0024Mlb._0024YND();
	}

	public string _0024zND()
	{
		return _0024Mlb._0024zND();
	}

	public bool _0024ZND()
	{
		return _0024Mlb._0024ZND();
	}

	public bool _0024aoD()
	{
		return _0024Mlb._0024aoD();
	}

	public void _0024AoD(int _1, DateTime _1, string _1 = "")
	{
		_0024Mlb._0024AoD(_1, _1, _1);
	}

	public void _0024boD()
	{
		_0024Mlb._0024boD();
	}

	public string _0024BoD()
	{
		return _0024Mlb._0024BoD();
	}

	public void _0024coD(string _1, int _1, string _1)
	{
		_0024Mlb._0024coD(_1, _1, _1);
	}

	public List<string> _0024CoD()
	{
		return _0024Mlb._0024CoD();
	}

	public void _0024doD(string _1)
	{
		_0024Mlb._0024doD(_1);
	}

	public bool _0024EWd(string _1)
	{
		return _0024nlb._0024EWd(_1);
	}

	public uint _0024huD()
	{
		return _0024nlb._0024huD();
	}

	public uint _0024HuD(uint _1)
	{
		return _0024nlb._0024HuD(_1);
	}

	public void _0024iuD(string _1)
	{
		_0024nlb._0024iuD(_1);
	}

	public BusinessCardInfoSet _0024IuD()
	{
		return _0024nlb._0024IuD();
	}

	public void _0024EuD(string _1)
	{
		_0024nlb._0024EuD(_1);
	}

	public bool _0024fuD(string _1, out int _1)
	{
		return _0024nlb._0024fuD(_1, out _1);
	}

	public bool _0024FuD(string _1)
	{
		return _0024nlb._0024FuD(_1);
	}

	public bool _0024guD(string _1)
	{
		return _0024nlb._0024guD(_1);
	}

	public bool _0024GuD(string _1, out int _1)
	{
		return _0024nlb._0024GuD(_1, out _1);
	}

	public bool _0024juD(Dictionary<BusinessCardDisPlayCharacterSite, int> _1, out int _1)
	{
		return _0024nlb._0024juD(_1, out _1);
	}

	public bool _0024JuD(string _1, out int _1)
	{
		return _0024nlb._0024JuD(_1, out _1);
	}

	public void _0024kuD(string _1)
	{
		_0024nlb._0024kuD(_1);
	}

	public void _0024NWd(int _1)
	{
		_0024nlb._0024NWd(_1);
	}

	public bool _0024KuD(string _1, out int _1)
	{
		return _0024nlb._0024KuD(_1, out _1);
	}

	public bool _0024luD(string _1)
	{
		return _0024nlb._0024luD(_1);
	}

	public void _0024LuD(string _1)
	{
		_0024nlb._0024LuD(_1);
	}

	public bool _0024muD(out int _1)
	{
		return _0024nlb._0024muD(out _1);
	}

	public bool _0024nuD(CoupletsScrollType _1, int _1, int _1, out int _1)
	{
		return _0024nlb._0024nuD(_1, _1, _1, out _1);
	}

	public bool _0024NuD(out int _1)
	{
		return _0024nlb._0024NuD(out _1);
	}

	public bool _0024ouD(int _1, out int _1)
	{
		return _0024nlb._0024ouD(_1, out _1);
	}

	public bool _0024OuD(out int _1)
	{
		return _0024nlb._0024OuD(out _1);
	}

	public bool _0024puD(string _1, int _1, out int _1)
	{
		return _0024nlb._0024puD(_1, _1, out _1);
	}

	public CoupletsInfo _0024PuD()
	{
		return _0024nlb._0024PuD();
	}

	public IEnumerable<int> _0024quD()
	{
		return _0024nlb._0024quD();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024QuD()
	{
		return _0024nlb._0024QuD();
	}

	public int _0024ruD()
	{
		return _0024nlb._0024ruD();
	}

	public IEnumerable<ReceiveWordInfo> _0024RuD()
	{
		return _0024nlb._0024RuD();
	}

	public IEnumerable<int> _0024suD()
	{
		return _0024nlb._0024suD();
	}

	public IEnumerable<string> _0024SuD()
	{
		return _0024nlb._0024SuD();
	}

	public bool _0024tuD(string _1)
	{
		return _0024nlb._0024tuD(_1);
	}

	public int _0024TuD()
	{
		return _0024nlb._0024TuD();
	}

	public void _0024uuD(int _1)
	{
		_0024nlb._0024uuD(_1);
	}

	public void _0024UuD(List<ReceiveWordInfo> _1)
	{
		_0024nlb._0024UuD(_1);
	}

	public void _0024vuD(int _1, List<ReceiveWordInfo> _1)
	{
		_0024nlb._0024vuD(_1, _1);
	}

	public int _0024VuD()
	{
		return _0024nlb._0024VuD();
	}

	public List<int> _0024wuD()
	{
		return _0024nlb._0024wuD();
	}

	public bool _0024WuD(List<int> _1, out int _1)
	{
		return _0024nlb._0024WuD(_1, out _1);
	}

	public bool _0024xuD(string _1, int _1, out int _1)
	{
		return _0024nlb._0024xuD(_1, _1, out _1);
	}

	public bool _0024XuD(string _1, int _1, out int _1)
	{
		return _0024nlb._0024XuD(_1, _1, out _1);
	}

	public long _0024yuD(long _1)
	{
		return _0024nlb._0024yuD(_1);
	}

	public int _0024YuD()
	{
		return _0024nlb._0024YuD();
	}

	public int _0024vPD()
	{
		return _0024Nlb._0024vPD();
	}

	public int _0024UPD()
	{
		return _0024Nlb._0024UPD();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024wPD()
	{
		return _0024Nlb._0024wPD();
	}

	public ILBProcessingDelegateMissionBase _0024WPD(int _1)
	{
		return _0024Nlb._0024WPD(_1);
	}

	public int _0024sqD()
	{
		return _0024Nlb._0024sqD();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024SqD()
	{
		return _0024Nlb._0024SqD();
	}

	public PendingDelegateMissionInfo _0024xPD(int _1)
	{
		return _0024Nlb._0024xPD(_1);
	}

	public bool _0024CqD(int _1, bool _1, List<int> _1, out bool _1, out int _1)
	{
		return _0024Nlb._0024CqD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024GqD(int _1, out int _1)
	{
		return _0024Nlb._0024GqD(_1, out _1);
	}

	public bool _0024dqD(int _1, out int _1)
	{
		return _0024Nlb._0024dqD(_1, out _1);
	}

	public List<int> _0024DqD(int _1)
	{
		return _0024Nlb._0024DqD(_1);
	}

	public bool _0024eqD(int _1, out int _1)
	{
		return _0024Nlb._0024eqD(_1, out _1);
	}

	public bool _0024EqD(int _1, out int _1)
	{
		return _0024Nlb._0024EqD(_1, out _1);
	}

	public bool _0024cqD(int _1)
	{
		return _0024Nlb._0024cqD(_1);
	}

	public bool _0024AqD(int _1)
	{
		return _0024Nlb._0024AqD(_1);
	}

	public bool _0024FXB(int _1, out int _1)
	{
		return _0024Nlb._0024pqD(_1, out _1);
	}

	public void _0024bqD(int _1)
	{
		_0024Nlb._0024bqD(_1);
	}

	public bool _0024fqD(List<DelegateAcceptCondInfo> _1, List<int> _1)
	{
		return _0024Nlb._0024fqD(_1, _1);
	}

	public List<WaitCooperateDelegateMissionInfo> _0024FqD()
	{
		return _0024Nlb._0024FqD();
	}

	public WaitCooperateDelegateMissionInfo _0024gqD(int _1)
	{
		return _0024Nlb._0024gqD(_1);
	}

	public bool _0024hqD(int _1, out int _1)
	{
		return _0024Nlb._0024hqD(_1, out _1);
	}

	public void _0024HqD(int _1)
	{
		_0024Nlb._0024HqD(_1);
	}

	public bool _0024iqD(string _1, int _1, out int _1)
	{
		return _0024Nlb._0024iqD(_1, _1, out _1);
	}

	public bool _0024IqD(int _1, out int _1)
	{
		return _0024Nlb._0024IqD(_1, out _1);
	}

	public void _0024jqD(int _1, ulong _1)
	{
		_0024Nlb._0024jqD(_1, _1);
	}

	public bool _0024JqD(int _1, out int _1)
	{
		return _0024Nlb._0024JqD(_1, out _1);
	}

	public void _0024kqD(int _1, ulong _1)
	{
		_0024Nlb._0024kqD(_1, _1);
	}

	public bool _0024KqD(int _1, out int _1)
	{
		return _0024Nlb._0024KqD(_1, out _1);
	}

	public bool _0024lqD(int _1)
	{
		return _0024Nlb._0024lqD(_1);
	}

	public int _0024LqD()
	{
		return _0024Nlb._0024LqD();
	}

	public int _0024mqD()
	{
		return _0024Nlb._0024mqD();
	}

	public bool _0024qqD(int _1, int _1, out int _1)
	{
		return _0024Nlb._0024qqD(_1, _1, out _1);
	}

	public int _0024QqD(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		return _0024Nlb._0024QqD(_1, _1);
	}

	public bool _0024ZPD(int _1)
	{
		return _0024Nlb._0024ZPD(_1);
	}

	public List<int> _0024aqD(int _1)
	{
		return _0024Nlb._0024aqD(_1);
	}

	public int _0024ixD(DistrictType _1)
	{
		return _0024olb._0024ixD(_1);
	}

	public PrestigeLevel _0024IxD(DistrictType _1)
	{
		return _0024olb._0024IxD(_1);
	}

	public bool _0024jxD(DistrictType _1)
	{
		return _0024olb._0024jxD(_1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024JxD()
	{
		return _0024olb._0024JxD();
	}

	public DateTime _0024rsD()
	{
		return _0024Olb._0024rsD();
	}

	public int _0024RsD()
	{
		return _0024Olb._0024RsD();
	}

	public bool _0024ssD()
	{
		return _0024Olb._0024ssD();
	}

	public bool _0024lGD(out int _1)
	{
		return _0024Plb._0024lGD(out _1);
	}

	public ArenaPlayerInfo _0024jGD()
	{
		return _0024Plb._0024jGD();
	}

	public ArenaBattleInfo _0024qGD()
	{
		return _0024Plb._0024qGD();
	}

	public ArenaBattleInfo _0024fGD()
	{
		return _0024Plb._0024fGD();
	}

	public bool _0024QGD()
	{
		return _0024Plb._0024QGD();
	}

	public bool _0024JGD(out int _1)
	{
		return _0024Plb._0024JGD(out _1);
	}

	public int _0024kGD()
	{
		return _0024Plb._0024kGD();
	}

	public void _0024KGD(int _1)
	{
		_0024Plb._0024KGD(_1);
	}

	public bool _0024bGD(ArenaDefensiveInfo _1, out int _1)
	{
		return _0024Plb._0024bGD(_1, out _1);
	}

	public List<ArenaBattleReportInfo> _0024BGD()
	{
		return _0024Plb._0024BGD();
	}

	public int _0024cGD()
	{
		return _0024Plb._0024cGD();
	}

	public DateTime _0024CGD()
	{
		return _0024Plb._0024CGD();
	}

	public void _0024mGD(ArenaDefensiveInfo _1)
	{
		_0024Plb._0024mGD(_1);
	}

	public void _0024eGD(int _1)
	{
		_0024Plb._0024eGD(_1);
	}

	public int _0024MGD()
	{
		return _0024Plb._0024MGD();
	}

	public int _0024rGD()
	{
		return _0024Plb._0024rGD();
	}

	public int _0024RGD()
	{
		return _0024Plb._0024RGD();
	}

	public bool _0024sGD(out int _1)
	{
		return _0024Plb._0024sGD(out _1);
	}

	public ConfigDataArenaTicketPriceInfo _0024TGD()
	{
		return _0024Plb._0024TGD();
	}

	public bool _0024gGD()
	{
		return _0024Plb._0024gGD();
	}

	public void _0024uGD(int _1, int _1, List<int> _1)
	{
		_0024Plb._0024uGD(_1, _1, _1);
	}

	public void _0024UGD()
	{
		_0024Plb._0024UGD();
	}

	public ArenaDefensiveInfo _0024tGD()
	{
		return _0024Plb._0024tGD();
	}

	public void _0024GGD(int _1)
	{
		_0024Plb._0024GGD(_1);
	}

	public void _0024VGD(int _1)
	{
		_0024Plb._0024VGD(_1);
	}

	public void _0024wGD(int _1)
	{
		_0024Plb._0024wGD(_1);
	}

	public int _0024nGD()
	{
		return _0024Plb._0024nGD();
	}

	public bool _0024NGD(ulong _1, out int _1)
	{
		return _0024Plb._0024NGD(_1, out _1);
	}

	public void _0024oGD(ulong _1)
	{
		_0024Plb._0024oGD(_1);
	}

	public int _0024vGD()
	{
		return _0024Plb._0024vGD();
	}

	public void _0024ZGD(ArenaBattleReportInfo _1, int _1, ushort _1)
	{
		_0024Plb._0024ZGD(_1, _1, _1);
	}

	public ArenaBattleReportInfo _0024hGD(ulong _1)
	{
		return _0024Plb._0024hGD(_1);
	}

	public bool _0024ahD(ulong _1, out int _1)
	{
		return _0024Plb._0024ahD(_1, out _1);
	}

	public void _0024AhD(ulong _1)
	{
		_0024Plb._0024AhD(_1);
	}

	public DateTime _0024iGD()
	{
		return _0024Plb._0024iGD();
	}

	public DateTime _0024dGD()
	{
		return _0024Plb._0024dGD();
	}

	public bool _0024HGD()
	{
		return _0024Plb._0024HGD();
	}

	public bool _0024kxD(bool _1, SystemPushType _1, out int _1)
	{
		return _0024Qlb._0024kxD(_1, _1, out _1);
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024KxD()
	{
		return _0024rlb._0024KxD();
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024lxD(MissionType _1)
	{
		return _0024rlb._0024lxD(_1);
	}

	public IEnumerable<int> _0024LxD()
	{
		return _0024rlb._0024LxD();
	}

	public ILBGamePlayerProcessingMissionBase _0024mxD(int _1)
	{
		return _0024rlb._0024mxD(_1);
	}

	public void _0024MxD(IEnumerable<GlobalMissionInfo> _1)
	{
		_0024rlb._0024MxD(_1);
	}

	public DateTime _0024nxD()
	{
		return _0024rlb._0024nxD();
	}

	public bool _0024NxD()
	{
		return _0024rlb._0024NxD();
	}

	public bool _0024oxD(int _1, bool _1, out int _1)
	{
		return _0024rlb._0024oxD(_1, _1, out _1);
	}

	public bool _0024OxD(out int _1)
	{
		return _0024rlb._0024OxD(out _1);
	}

	public bool _0024pxD(int _1, out int _1)
	{
		return _0024rlb._0024pxD(_1, out _1);
	}

	public GameFunctionType _0024Ayd(MissionType _1)
	{
		return _0024rlb._0024Ayd(_1);
	}

	public bool _0024PxD(int _1, out int _1)
	{
		return _0024rlb._0024PxD(_1, out _1);
	}

	public void _0024qxD(int _1)
	{
		_0024rlb._0024qxD(_1);
	}

	public virtual int _0024aFD()
	{
		throw new NotImplementedException("GetFriendNums");
	}

	public int _0024QxD(PrestigeLevel _1)
	{
		int num = 0;
		foreach (DistrictPrestigeInfo item in _0024olb._0024JxD())
		{
			if (_0024olb._0024IxD(item.m_districtType) >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024rxD(int _1)
	{
		return _0024rlb._0024rxD(_1);
	}

	public bool _0024RxD(int _1)
	{
		return _0024rlb._0024RxD(_1);
	}

	public bool _0024sxD(int _1)
	{
		return _0024rlb._0024mxD(_1)?._0024tHe() ?? false;
	}

	public bool _0024SxD(int _1, out int _1)
	{
		return _0024rlb._0024vhe(_1, out _1);
	}

	public bool _0024txD(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			return _0024Llb._0024WhD(configDataItemInfo.ItemType, _1, _1);
		}
		return false;
	}

	public int _0024TxD(Rarity _1, int _1)
	{
		int num = 0;
		foreach (SoulItemInfo item in _0024Llb._0024lhD<SoulItemInfo>())
		{
			if (item.Level >= _1)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
				if (configDataItemInfo != null && (_1 == Rarity.Rarity_None || configDataItemInfo.Rarity == _1))
				{
					num++;
				}
			}
		}
		return num;
	}

	public IEnumerable<BagItem> _0024uxD(Predicate<BagItem> _1)
	{
		IEnumerable<BagItem> enumerable = _0024Llb._0024lhD<BagItem>();
		if (_1 == null)
		{
			return enumerable;
		}
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in enumerable)
		{
			if (_1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024UxD(int _1)
	{
		return (from keyValuePair in _0024Llb._0024kHD()
			select ConfigDataLoader.Instance.GetConfigDataItemInfo(keyValuePair.Key)).Count((ConfigDataItemInfo configDataItemInfo) => configDataItemInfo.Rarity == (Rarity)_1);
	}

	public IEnumerable<WayPointChapterInfo> _0024vxD(Predicate<WayPointChapterInfo> _1)
	{
		IEnumerable<WayPointChapterInfo> enumerable = _0024jlb._0024WPe();
		if (_1 == null)
		{
			return enumerable;
		}
		List<WayPointChapterInfo> list = new List<WayPointChapterInfo>();
		foreach (WayPointChapterInfo item in enumerable)
		{
			if (_1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024VxD(int _1)
	{
		return _0024Klb._0024rKe(_1);
	}

	public int _0024wxD()
	{
		return _0024ilb._0024cJD().Count();
	}

	public int _0024WxD()
	{
		return _0024ilb._0024dJD().Count();
	}

	public IEnumerable<IStaticActor> _0024xxD(Predicate<IStaticActor> _1)
	{
		IEnumerable<IStaticActor> enumerable = _0024klb._0024QmD();
		if (_1 == null)
		{
			return enumerable;
		}
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (IStaticActor item in enumerable)
		{
			if (_1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024XxD()
	{
		return _0024qlb._0024XxD();
	}

	public int _0024yxD()
	{
		return _0024qlb._0024yxD();
	}

	public bool _0024YxD(int _1, out int _1)
	{
		return _0024qlb._0024YxD(_1, out _1);
	}

	public void _0024zxD()
	{
		_0024qlb._0024zxD();
	}

	public void _0024ZxD()
	{
		_0024qlb._0024ZxD();
	}

	public bool _0024aXD()
	{
		return _0024qlb._0024aXD();
	}

	public void _0024AXD(int _1)
	{
		_0024qlb._0024AXD(_1);
	}

	public int _0024bXD()
	{
		return _0024qlb._0024bXD();
	}

	public int _0024BXD()
	{
		return _0024qlb._0024BXD();
	}

	public void _0024cXD(int _1)
	{
		_0024qlb._0024cXD(_1);
	}

	public int _0024CXD()
	{
		return _0024qlb._0024CXD();
	}

	public int _0024dXD()
	{
		return _0024qlb._0024dXD();
	}

	public int _0024DXD()
	{
		return _0024qlb._0024DXD();
	}

	public bool _0024eXD(ulong _1)
	{
		return _0024qlb._0024eXD(_1);
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024EXD()
	{
		return _0024qlb._0024EXD();
	}

	public void _0024fXD(PeakArenaBattleDataInfo _1)
	{
		_0024qlb._0024fXD(_1);
	}

	public bool _0024FXD(int _1, int _1, out int _1)
	{
		return _0024qlb._0024FXD(_1, _1, out _1);
	}

	public bool _0024gXD(List<int> _1, out int _1)
	{
		return _0024qlb._0024gXD(_1, out _1);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024GXD()
	{
		return _0024qlb._0024GXD();
	}

	public PeakArenaPlayerSeasonInfo _0024hXD(int _1)
	{
		return _0024qlb._0024hXD(_1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024HXD()
	{
		return _0024qlb._0024HXD();
	}

	public PeakArenaCharacterTotalInfo _0024iXD(int _1)
	{
		return _0024qlb._0024iXD(_1);
	}

	public PeakArenaAchieveInfo _0024IXD()
	{
		return _0024qlb._0024IXD();
	}

	public int _0024jXD(int _1)
	{
		return _0024Klb._0024RKe(_1);
	}

	public int _0024JXD()
	{
		return _0024Klb._0024sKe();
	}

	public int _0024kXD()
	{
		return _0024oLb._0024PNe();
	}

	public int _0024KXD(int _1, int _1)
	{
		ICliqueChallenge cliqueChallenge = _0024MLb._0024mOD();
		Func<ICollection<int>, int> func = (ICollection<int> collection) =>
		{
			int num2 = 0;
			if (_1 == -1)
			{
				foreach (int item in collection)
				{
					ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item);
					IList<int> starsToTargetCliqueLevelsWithoutEventLevel = ConfigDataLoader.Instance.GetStarsToTargetCliqueLevelsWithoutEventLevel(configDataCliqueChallengeLevelInfo.CliqueType, configDataCliqueChallengeLevelInfo.LevelType, item);
					num2 += starsToTargetCliqueLevelsWithoutEventLevel.Count;
				}
			}
			else
			{
				foreach (int item2 in collection)
				{
					ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo2 = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(item2);
					if (configDataCliqueChallengeLevelInfo2.CliqueType == (CliqueChallengeCliqueType)_1)
					{
						IList<int> starsToTargetCliqueLevelsWithoutEventLevel2 = ConfigDataLoader.Instance.GetStarsToTargetCliqueLevelsWithoutEventLevel(configDataCliqueChallengeLevelInfo2.CliqueType, configDataCliqueChallengeLevelInfo2.LevelType, item2);
						num2 += starsToTargetCliqueLevelsWithoutEventLevel2.Count;
					}
				}
			}
			return num2;
		};
		int num = 0;
		if (_1 == -1)
		{
			foreach (CliqueChallengeMode item3 in Enum.GetValues(typeof(CliqueChallengeMode)).Cast<CliqueChallengeMode>())
			{
				Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(item3);
				num += func(passDictByMode.Values);
			}
			return num;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode2 = cliqueChallenge.GetPassDictByMode((CliqueChallengeMode)_1);
		return func(passDictByMode2.Values);
	}

	public int _0024lXD(MissionType _1)
	{
		int num = (from num2 in _0024rlb._0024LxD()
			select ConfigDataLoader.Instance.GetConfigDataMissionInfo(num2) into configDataMissionInfo
			where configDataMissionInfo != null
			select configDataMissionInfo).Count((ConfigDataMissionInfo configDataMissionInfo) => configDataMissionInfo.MissionType == _1);
		IEnumerable<ILBGamePlayerProcessingMissionBase> source = _0024rlb._0024lxD(_1);
		return num + source.Count((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024tHe());
	}

	public bool _0024LXD(SecretsCopyType _1, int _1)
	{
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeLevelInfo())
			{
				ConfigDataCreateLifeLevelInfo value2 = item.Value;
				if (value2.MonsterLevel == _1 && !_0024ulb._0024YXD(SecretsCopyType.SecretsCopyType_CreateLife, value2.ID))
				{
					return false;
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightLevelInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightLevelInfo())
			{
				ConfigDataSpiritLightLevelInfo value = item2.Value;
				if (value.MonsterLevel == _1 && !_0024ulb._0024YXD(SecretsCopyType.SecretsCopyType_SpiritLight, value.ID))
				{
					return false;
				}
			}
			break;
		}
		return true;
	}

	public int _0024mXD()
	{
		return Enumerable.Count(_0024plb._0024qJd());
	}

	public bool _0024MXD(int _1)
	{
		return _0024rlb._0024MXD(_1);
	}

	public bool _0024nXD(ILBGamePlayerProcessingMissionBase _1)
	{
		return _0024rlb._0024nXD(_1);
	}

	public int _0024NXD(int _1)
	{
		return _0024rlb._0024NXD(_1);
	}

	public NoviceStageStatus _0024oXD(int _1, int _1)
	{
		return _0024rlb._0024oXD(_1, _1);
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024OXD(int _1)
	{
		return _0024rlb._0024OXD(_1);
	}

	public List<int> _0024pXD(int _1)
	{
		return _0024rlb._0024pXD(_1);
	}

	public DateTime _0024PXD()
	{
		return _0024rlb._0024PXD();
	}

	public bool _0024qXD()
	{
		return _0024rlb._0024qXD();
	}

	public int _0024QXD()
	{
		return _0024rlb._0024QXD();
	}

	public bool _0024rXD(int _1, int _1, out int _1)
	{
		return _0024rlb._0024rXD(_1, _1, out _1);
	}

	public int _0024RXD()
	{
		return _0024rlb._0024RXD();
	}

	public int _0024sXD()
	{
		return _0024rlb._0024sXD();
	}

	public int _0024SXD(int _1)
	{
		return _0024rlb._0024SXD(_1);
	}

	public DateTime _0024tXD()
	{
		return _0024rlb._0024tXD();
	}

	public bool _0024TXD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false)
	{
		return _0024rlb._0024TXD(_1, out _1, out _1, _1, _1);
	}

	public long _0024mPD(StatisticalDataType _1)
	{
		return _0024Rlb._0024mPD(_1);
	}

	public long _0024MPD(StatisticalDataType _1, int _1)
	{
		return _0024Rlb._0024MPD(_1, _1);
	}

	public void _0024nPD(StatisticalDataType _1, long _1)
	{
		_0024Rlb._0024nPD(_1, _1);
	}

	public void _0024NPD(StatisticalDataType _1, int _1, long _1)
	{
		_0024Rlb._0024NPD(_1, _1, _1);
	}

	public void _0024tPD(StatisticalDataType _1)
	{
		_0024Rlb._0024tPD(_1);
	}

	public void _0024TPD(StatisticalDataType _1)
	{
		_0024Rlb._0024TPD(_1);
	}

	public long _0024oPD(StatisticalDataType _1)
	{
		return _0024Rlb._0024oPD(_1);
	}

	public long _0024OPD(StatisticalDataType _1, int _1)
	{
		return _0024Rlb._0024OPD(_1, _1);
	}

	public long _0024pPD(int _1, CharStatisticalDataType _1)
	{
		return _0024Rlb._0024pPD(_1, _1);
	}

	public long _0024PPD(int _1, CharStatisticalDataType _1, int _1)
	{
		return _0024Rlb._0024PPD(_1, _1, _1);
	}

	public void _0024qPD(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024Rlb._0024qPD(_1, _1, _1);
	}

	public void _0024QPD(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024Rlb._0024QPD(_1, _1, _1, _1);
	}

	public void _0024rPD(int _1)
	{
		_0024Rlb._0024rPD(_1);
	}

	public FixedStore _0024duD(int _1)
	{
		return _0024Slb._0024duD(_1);
	}

	public bool _0024gXB(FixedStore _1, FixedStoreItem _1, int _1, DateTime _1, out int _1, int _1 = 0)
	{
		return _0024Slb._0024DuD(_1, _1, _1, _1, out _1);
	}

	public BattleType _0024iJd()
	{
		return _0024plb._0024iJd();
	}

	public int _0024IJd(int _1)
	{
		return _0024plb._0024IJd(_1);
	}

	public int[] _0024jJd()
	{
		return _0024plb._0024jJd();
	}

	public void _0024JJd(BattleType _1, params int[] _1)
	{
		_0024plb._0024JJd(_1, _1);
	}

	public int _0024kJd()
	{
		return _0024plb._0024kJd();
	}

	public void _0024KJd(int _1)
	{
		_0024plb._0024KJd(_1);
	}

	public ControllerId _0024lJd()
	{
		return _0024plb._0024lJd();
	}

	public bool _0024LJd(ControllerId _1)
	{
		return _0024plb._0024LJd(_1);
	}

	public void _0024mJd(ControllerId _1)
	{
		_0024plb._0024mJd(_1);
	}

	public virtual void _0024MJd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		_0024plb._0024MJd(_1, _1, _1, _1, _1);
	}

	public bool _0024OJd(out int _1)
	{
		return _0024plb._0024OJd(out _1);
	}

	public void _0024PJd()
	{
		_0024plb._0024PJd();
	}

	public List<int> _0024qJd()
	{
		return _0024plb._0024qJd();
	}

	public List<int> _0024QJd()
	{
		return _0024plb._0024QJd();
	}

	public BattleFormationArchiveInfo _0024rJd(BattleFormationArchiveType _1)
	{
		return _0024plb._0024rJd(_1);
	}

	public void _0024RJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		_0024plb._0024RJd(_1, _1, _1, _1, _1);
	}

	public int _0024sJd()
	{
		return _0024plb._0024sJd();
	}

	public bool _0024SJd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
	{
		return _0024plb._0024SJd(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024tJd(BattleRecord _1, out int _1, out BattleResultStatInfo _1)
	{
		return _0024plb._0024tJd(_1, out _1, out _1);
	}

	public BattleBase _0024Lkd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return _0024plb._0024Lkd(_1, _1);
	}

	public ulong _0024TJd()
	{
		return _0024plb._0024TJd();
	}

	public void _0024uJd(ulong _1)
	{
		_0024plb._0024uJd(_1);
	}

	public bool _0024UJd()
	{
		return _0024plb._0024UJd();
	}

	public void _0024vJd(bool _1)
	{
		_0024plb._0024vJd(_1);
	}

	public PlayerEnvironmentInfo _0024ekd(BattleType _1, params int[] _1)
	{
		return _0024plb._0024ekd(_1, _1);
	}

	public IEnumerable<int> _0024Ekd(BattleType _1, params int[] _1)
	{
		return _0024plb._0024Ekd(_1, _1);
	}

	public void _0024fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1)
	{
		_0024plb._0024fkd(_1, _1, out _1, out _1);
	}

	public void _0024Fkd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1)
	{
		_0024plb._0024Fkd(_1, _1, out _1, out _1);
	}

	public void _0024gkd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_0024plb._0024gkd(_1, out _1, out _1, out _1, out _1);
	}

	public IEnumerable<int> _0024VJd(BattleType _1)
	{
		return _0024plb._0024VJd(_1);
	}

	public ISouShenProviderForBattle _0024kkd(BattleType _1)
	{
		return _0024plb._0024kkd(_1);
	}

	public ICustomizedFaBaoProviderForBattle _0024lkd(BattleType _1)
	{
		return _0024plb._0024lkd(_1);
	}

	public bool _0024kzd(int _1, out RandomStore _1, out int _1)
	{
		return _0024tlb._0024kzd(_1, out _1, out _1);
	}

	public bool _0024uXD(RandomStore _1, out int _1)
	{
		return _0024tlb._0024uXD(_1, out _1);
	}

	public bool _0024UXD(RandomStoreItem _1, out int _1)
	{
		return _0024tlb._0024UXD(_1, out _1);
	}

	public int _0024vXD()
	{
		return _0024tlb._0024vXD();
	}

	public bool _0024bUD(GameFunctionType _1, out int _1)
	{
		return _0024Tlb._0024bUD(_1, out _1);
	}

	public bool _0024BUD(GameFunctionType _1)
	{
		return _0024Tlb._0024BUD(_1);
	}

	public bool _0024gvD(string _1, out int _1, out List<BagItem> _1)
	{
		return _0024slb._0024gvD(_1, out _1, out _1);
	}

	public bool _0024VXD(SecretsCopyType _1)
	{
		return _0024ulb._0024VXD(_1);
	}

	public List<int> _0024wXD(SecretsCopyType _1)
	{
		return _0024ulb._0024wXD(_1);
	}

	public bool _0024WXD(SecretsCopyType _1, int _1)
	{
		return _0024ulb._0024WXD(_1, _1);
	}

	public List<int> _0024xXD(SecretsCopyType _1)
	{
		return _0024ulb._0024xXD(_1);
	}

	public bool _0024XXD(SecretsCopyType _1, int _1, out int _1, int _1 = 0)
	{
		return _0024ulb._0024XXD(_1, _1, out _1, _1);
	}

	public bool _0024yXD(SecretsCopyType _1, int _1, bool _1, out int _1)
	{
		return _0024ulb._0024yXD(_1, _1, _1, out _1);
	}

	public bool _0024YXD(SecretsCopyType _1, int _1)
	{
		return _0024ulb._0024YXD(_1, _1);
	}

	public int _0024zXD(SecretsCopyType _1)
	{
		return _0024ulb._0024zXD(_1);
	}

	public int _0024ZXD(SecretsCopyType _1)
	{
		return _0024ulb._0024ZXD(_1);
	}

	public int _0024ayD()
	{
		return _0024ulb._0024ayD();
	}

	public int _0024AyD()
	{
		return _0024ulb._0024AyD();
	}

	public int _0024byD(SecretsCopyType _1)
	{
		return _0024ulb._0024byD(_1);
	}

	public int _0024ByD(SecretsCopyType _1)
	{
		return _0024ulb._0024ByD(_1);
	}

	public bool _0024cyD(SecretsCopyType _1, int _1)
	{
		return _0024ulb._0024cyD(_1, _1);
	}

	public int _0024CyD(int _1)
	{
		return _0024ulb._0024CyD(_1);
	}

	public SecretsDailyCopyCalcConfigInfo _0024dyD(SecretsCopyType _1, int _1)
	{
		return _0024ulb._0024dyD(_1, _1);
	}

	public void _0024DyD(SecretsCopyType _1)
	{
		_0024ulb._0024DyD(_1);
	}

	public bool _0024eyD(int _1, int _1, out int _1)
	{
		return _0024ulb._0024eyD(_1, _1, out _1);
	}

	public bool _0024EyD(out int _1, out int _1)
	{
		return _0024ulb._0024EyD(out _1, out _1);
	}

	public bool _0024fyD(out int _1, out int _1)
	{
		return _0024ulb._0024fyD(out _1, out _1);
	}

	public BusinessCard _0024FyD()
	{
		return _0024Ulb._0024FyD();
	}

	public UserSummary _0024gyD()
	{
		return _0024Ulb._0024gyD();
	}

	public PlayerBusinessCardInfo _0024GyD()
	{
		return _0024Ulb._0024GyD();
	}

	public void _0024hyD(string _1)
	{
		_0024Ulb._0024hyD(_1);
	}

	public void _0024HyD(List<int> _1)
	{
		_0024Ulb._0024HyD(_1);
	}

	public void _0024GXB(int _1)
	{
		_0024Ulb._0024MNe(_1);
	}

	public int _0024iyD()
	{
		return _0024Ulb._0024iyD();
	}

	public void _0024IyD(IList<KeyValuePair<int, DateTime>> _1)
	{
		_0024Ulb._0024IyD(_1);
	}

	public void _0024jyD(IDictionary<Rarity, int> _1)
	{
		_0024Ulb._0024jyD(_1);
	}

	public void _0024JyD(BusinessCard _1)
	{
		_0024Ulb._0024JyD(_1);
	}

	public bool CanComposeItem(int _1, int _1, out int _1)
	{
		return _0024vlb.CanComposeItem(_1, _1, out _1);
	}

	public bool ComposeItem(int _1, int _1, List<BagItem> _1, out int _1)
	{
		return _0024vlb.ComposeItem(_1, _1, _1, out _1);
	}

	public bool CanTripodSelect(int _1, bool _1, out int _1)
	{
		return _0024vlb.CanTripodSelect(_1, _1, out _1);
	}

	public int GetWakanCount()
	{
		return _0024vlb.GetWakanCount();
	}

	public int GetSelectedTimes()
	{
		return _0024vlb.GetSelectedTimes();
	}

	public bool CanSoulDecompose(List<Rarity> _1, bool _1, out int _1)
	{
		return _0024vlb.CanSoulDecompose(_1, _1, out _1);
	}

	public List<BagItem> OnSoulDecompose(List<Rarity> _1, bool _1)
	{
		return _0024vlb.OnSoulDecompose(_1, _1);
	}

	public List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> _1, bool _1)
	{
		return _0024vlb.GetCanDecomposeSouls(_1, _1);
	}

	public List<BagItem> CalcSoulDecomposeOutput(List<Rarity> _1, bool _1)
	{
		return _0024vlb.CalcSoulDecomposeOutput(_1, _1);
	}

	public bool _0024kyD(GameFunctionType _1, int _1, TeamSetting _1, out int _1)
	{
		return _0024Vlb._0024kyD(_1, _1, _1, out _1);
	}

	public virtual bool _0024KyD(GameFunctionType _1, int _1, out int _1)
	{
		return _0024Vlb._0024KyD(_1, _1, out _1);
	}

	public bool _0024lyD(GameFunctionType _1, int _1, int _1, out int _1)
	{
		return _0024Vlb._0024lyD(_1, _1, _1, out _1);
	}

	public List<TeamViewInfo> _0024LyD(GameFunctionType _1, int _1, int _1)
	{
		return _0024Vlb._0024LyD(_1, _1, _1);
	}

	public TeamSimpleInfo _0024myD()
	{
		return _0024Vlb._0024myD();
	}

	public void _0024ICD()
	{
		_0024Vlb._0024ICD();
	}

	public int _0024MyD()
	{
		return _0024Vlb._0024MyD();
	}

	public bool _0024nyD()
	{
		return _0024Vlb._0024nyD();
	}

	public TeamSummary _0024NyD(GameFunctionType _1, int _1)
	{
		return _0024Vlb._0024NyD(_1, _1);
	}

	public bool _0024oyD()
	{
		return _0024Vlb._0024oyD();
	}

	public void _0024OyD(bool _1)
	{
		_0024Vlb._0024OyD(_1);
	}

	public bool _0024ZpD(ConditionInfo _1, out int _1)
	{
		return _0024Wlb._0024ZpD(_1, out _1);
	}

	public bool _0024aPD(List<ConditionInfo> _1, out int _1)
	{
		return _0024Wlb._0024aPD(_1, out _1);
	}

	public bool _0024pyD(int _1, out int _1)
	{
		return _0024xlb._0024pyD(_1, out _1);
	}

	public void _0024PyD(int _1, bool _1)
	{
		_0024xlb._0024PyD(_1, _1);
	}

	public bool _0024KPD()
	{
		return _0024Xlb._0024KPD();
	}

	public bool _0024lPD(BattleType _1, int _1, out int _1)
	{
		return _0024Xlb._0024lPD(_1, _1, out _1);
	}

	public bool _0024LPD(BattleType _1, int _1, PostDanmakuEntry _1, out int _1)
	{
		return _0024Xlb._0024LPD(_1, _1, _1, out _1);
	}

	public bool _0024qyD()
	{
		return _0024ylb._0024qyD();
	}

	public ulong _0024QyD()
	{
		return _0024ylb._0024QyD();
	}

	public void _0024ryD(ulong _1)
	{
		_0024ylb._0024ryD(_1);
	}

	public void _0024RyD()
	{
		_0024ylb._0024RyD();
	}

	public void _0024syD()
	{
		_0024ylb._0024syD();
	}

	public bool _0024SyD(out int _1)
	{
		return _0024ylb._0024SyD(out _1);
	}

	public void _0024tyD()
	{
		_0024ylb._0024tyD();
	}

	public bool _0024TyD(out int _1)
	{
		return _0024ylb._0024TyD(out _1);
	}

	public DateTime _0024uyD()
	{
		return _0024ylb._0024uyD();
	}

	public bool _0024UyD(int _1, int _1, out int _1)
	{
		return _0024ylb._0024UyD(_1, _1, out _1);
	}

	public bool _0024vyD(int _1, List<int> _1, out int _1)
	{
		return _0024ylb._0024vyD(_1, _1, out _1);
	}

	public bool _0024VyD(int _1, List<int> _1, out int _1, out int _1)
	{
		return _0024ylb._0024VyD(_1, _1, out _1, out _1);
	}

	public int _0024wyD(int _1, List<int> _1)
	{
		return _0024ylb._0024wyD(_1, _1);
	}

	public bool _0024WyD(out int _1)
	{
		return _0024ylb._0024WyD(out _1);
	}

	public void _0024xyD()
	{
		_0024ylb._0024xyD();
	}

	public void _0024XyD()
	{
		_0024ylb._0024XyD();
	}

	public void _0024yyD()
	{
		_0024ylb._0024yyD();
	}

	public void _0024YyD()
	{
		_0024ylb._0024YyD();
	}

	public IEnumerable<GuildInviteInfo> _0024zyD()
	{
		return _0024ylb._0024zyD();
	}

	public GuildInviteInfo _0024ZyD(ulong _1)
	{
		return _0024ylb._0024ZyD(_1);
	}

	public bool _0024aYD(ulong _1, out int _1)
	{
		return _0024ylb._0024aYD(_1, out _1);
	}

	public bool _0024AYD(GuildInviteInfo _1)
	{
		return _0024ylb._0024AYD(_1);
	}

	public bool _0024bYD(ulong _1, out int _1)
	{
		return _0024ylb._0024bYD(_1, out _1);
	}

	public bool _0024BYD(out int _1)
	{
		return _0024ylb._0024BYD(out _1);
	}

	public bool _0024cYD(ulong _1, out int _1)
	{
		return _0024ylb._0024cYD(_1, out _1);
	}

	public void _0024CYD(bool _1, ulong _1)
	{
		_0024ylb._0024CYD(_1, _1);
	}

	public void _0024dYD(ulong _1)
	{
		_0024ylb._0024dYD(_1);
	}

	public bool _0024DYD(out int _1)
	{
		return _0024ylb._0024DYD(out _1);
	}

	public bool _0024UpD(int _1, out int _1)
	{
		return _0024Ylb._0024UpD(_1, out _1);
	}

	public bool _0024vpD(int _1, ulong _1, out int _1)
	{
		return _0024Ylb._0024vpD(_1, _1, out _1);
	}

	public bool _0024VpD(int _1, out int _1)
	{
		return _0024Ylb._0024VpD(_1, out _1);
	}

	public bool _0024wpD()
	{
		return _0024Ylb._0024wpD();
	}

	public bool _0024jpD(int _1)
	{
		return _0024Zlb._0024jpD(_1);
	}

	public void _0024LpD(int _1)
	{
		_0024Zlb._0024LpD(_1);
	}

	public void _0024eYD(int _1)
	{
		_0024zlb._0024eYD(_1);
	}

	public void _0024EYD(int _1, List<BagItem> _1)
	{
		_0024zlb._0024EYD(_1, _1);
	}

	public void _0024fYD(int _1)
	{
		_0024zlb._0024fYD(_1);
	}

	public void _0024FYD(List<BagItem> _1)
	{
		_0024zlb._0024FYD(_1);
	}

	public void _0024gYD(int _1)
	{
		_0024zlb._0024gYD(_1);
	}

	public void _0024GYD(List<BagItem> _1)
	{
		_0024zlb._0024GYD(_1);
	}

	public void _0024hYD(MountainBattleBeforeChoice _1, bool _1, List<BagItem> _1)
	{
		_0024zlb._0024hYD(_1, _1, _1);
	}

	public void _0024HYD(int _1)
	{
		_0024zlb._0024HYD(_1);
	}

	public void _0024iYD()
	{
		_0024zlb._0024iYD();
	}

	public bool _0024IYD()
	{
		return _0024zlb._0024IYD();
	}

	public DateTime _0024jYD()
	{
		return _0024zlb._0024jYD();
	}

	public void _0024CFD(DateTime _1)
	{
		_0024zlb._0024CFD(_1);
	}

	public IEnumerable<int> _0024JYD()
	{
		return _0024zlb._0024JYD();
	}

	public List<int> _0024kYD()
	{
		return _0024zlb._0024kYD();
	}

	public bool _0024KYD()
	{
		return _0024zlb._0024KYD();
	}

	public bool _0024lYD(out int _1, out int _1, out List<int> _1)
	{
		return _0024zlb._0024lYD(out _1, out _1, out _1);
	}

	public int _0024LYD()
	{
		return _0024aLb._0024LYD();
	}

	public int _0024mYD()
	{
		return _0024aLb._0024mYD();
	}

	public bool _0024MYD(out int _1)
	{
		return _0024aLb._0024MYD(out _1);
	}

	public bool _0024nYD(out int _1)
	{
		return _0024aLb._0024nYD(out _1);
	}

	public bool _0024NYD(out int _1)
	{
		return _0024aLb._0024NYD(out _1);
	}

	public bool _0024oYD(out int _1)
	{
		return _0024aLb._0024oYD(out _1);
	}

	public void _0024OYD()
	{
		_0024aLb._0024OYD();
	}

	public bool _0024pYD(int _1, out int _1)
	{
		return _0024aLb._0024pYD(_1, out _1);
	}

	public List<int> _0024PYD()
	{
		return _0024aLb._0024PYD();
	}

	public int _0024qYD()
	{
		return _0024aLb._0024qYD();
	}

	public bool _0024QYD(int _1, out int _1)
	{
		return _0024ALb._0024QYD(_1, out _1);
	}

	public void _0024rYD(int _1)
	{
		_0024ALb._0024rYD(_1);
	}

	public void _0024RYD(bool _1, int _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024ALb._0024RYD(_1, _1, _1, _1);
	}

	public bool _0024sYD(int _1, out int _1)
	{
		return _0024ALb._0024sYD(_1, out _1);
	}

	public void _0024SYD(int _1)
	{
		_0024ALb._0024SYD(_1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024tYD()
	{
		return _0024bLb._0024tYD();
	}

	public IEnumerable<ILBOperationalActivityBase> _0024TYD(OperationalActivityType _1)
	{
		return _0024bLb._0024TYD(_1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024uYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		return _0024bLb._0024uYD(_1, _1);
	}

	public ILBOperationalActivityBase _0024UYD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		return _0024bLb._0024UYD(_1, _1);
	}

	public ILBOperationalActivityBase _0024vYD(ulong _1)
	{
		return _0024bLb._0024vYD(_1);
	}

	public ILBOperationalActivityBase _0024VYD(int _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		return _0024bLb._0024VYD(_1, _1);
	}

	public ILBOperationalActivityBase _0024wYD(int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024bLb._0024wYD(_1, _1);
	}

	public T _0024WYD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase
	{
		return _0024bLb._0024WYD<T>(_1);
	}

	public ILBOperationalActivityBase _0024xYD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		return _0024bLb._0024xYD(_1, _1);
	}

	public bool _0024XYD()
	{
		return _0024bLb._0024XYD();
	}

	public bool _0024yYD()
	{
		return _0024bLb._0024yYD();
	}

	public bool _0024YYD()
	{
		return _0024bLb._0024YYD();
	}

	public bool _0024zYD(int _1, out int _1)
	{
		return _0024bLb._0024zYD(_1, out _1);
	}

	public void _0024ZYD(bool _1)
	{
		_0024bLb._0024ZYD(_1);
	}

	public bool _0024azD()
	{
		return _0024bLb._0024azD();
	}

	public bool _0024AzD(ulong _1, int _1, List<ProDictionary> _1, out int _1)
	{
		return _0024bLb._0024AzD(_1, _1, _1, out _1);
	}

	public bool _0024bzD(ulong _1, int _1)
	{
		return _0024bLb._0024bzD(_1, _1);
	}

	public bool _0024BzD(int _1, out int _1)
	{
		return _0024bLb._0024BzD(_1, out _1);
	}

	public bool _0024czD(out int _1)
	{
		return _0024bLb._0024czD(out _1);
	}

	public bool _0024CzD(int _1, out int _1)
	{
		return _0024bLb._0024CzD(_1, out _1);
	}

	public bool _0024dzD(int _1, int _1, out int _1)
	{
		return _0024bLb._0024dzD(_1, _1, out _1);
	}

	public bool _0024DzD(int _1, bool _1, DateTime _1, out int _1)
	{
		return _0024bLb._0024DzD(_1, _1, _1, out _1);
	}

	public DateTime _0024ezD(int _1, DateTime _1)
	{
		return _0024bLb._0024ezD(_1, _1);
	}

	public void _0024EzD()
	{
		_0024bLb._0024EzD();
	}

	public bool _0024fzD(out int _1)
	{
		return _0024bLb._0024fzD(out _1);
	}

	public bool _0024FzD(int _1, int _1, out int _1)
	{
		return _0024bLb._0024FzD(_1, _1, out _1);
	}

	public bool _0024gzD(out int _1)
	{
		return _0024bLb._0024gzD(out _1);
	}

	public bool _0024GzD(out int _1)
	{
		return _0024bLb._0024GzD(out _1);
	}

	public void _0024hzD(bool _1)
	{
		_0024bLb._0024hzD(_1);
	}

	public void _0024HzD(int _1, int _1)
	{
		_0024bLb._0024HzD(_1, _1);
	}

	public IEnumerable<int> _0024izD()
	{
		return _0024BLb._0024izD();
	}

	public IEnumerable<int> _0024IzD()
	{
		return _0024BLb._0024IzD();
	}

	public bool _0024jzD(int _1)
	{
		return _0024BLb._0024jzD(_1);
	}

	public int _0024JzD(int _1)
	{
		return _0024BLb._0024JzD(_1);
	}

	public bool _0024wJd(int _1)
	{
		return _0024plb._0024wJd(_1);
	}

	public bool _0024YJd(int _1)
	{
		return _0024plb._0024YJd(_1);
	}

	public int _0024Gkd(int _1)
	{
		return _0024plb._0024Gkd(_1);
	}

	public int _0024hkd(ConfigDataBattleSceneInfo _1)
	{
		return _0024plb._0024hkd(_1);
	}

	public bool _0024mkd()
	{
		return _0024plb._0024mkd();
	}

	public List<BotGameAidBattleInfo> _0024Mkd(bool _1)
	{
		return _0024plb._0024Mkd(_1);
	}

	public bool _0024nkd(string _1, CharInstanceInfo _1, out int _1)
	{
		return _0024plb._0024nkd(_1, _1, out _1);
	}

	public bool _0024Nkd(List<string> _1, out int _1)
	{
		return _0024plb._0024Nkd(_1, out _1);
	}

	public bool _0024okd(List<string> _1, out int _1)
	{
		return _0024plb._0024okd(_1, out _1);
	}

	public List<Dictionary<string, object>> _0024Okd()
	{
		return _0024plb._0024Okd();
	}

	public bool _0024pkd(BattleType _1)
	{
		return _0024plb._0024pkd(_1);
	}

	public bool _0024kzD(int _1)
	{
		return _0024dLb._0024kzD(_1);
	}

	public void _0024KzD()
	{
		_0024dLb._0024KzD();
	}

	public GiftStoreItem _0024lzD(int _1)
	{
		return _0024DLb._0024lzD(_1);
	}

	public bool _0024LzD(int _1, out int _1)
	{
		return _0024DLb._0024LzD(_1, out _1);
	}

	public int _0024mzD(int _1)
	{
		return _0024DLb._0024mzD(_1);
	}

	public void _0024MzD(int _1)
	{
		_0024DLb._0024MzD(_1);
	}

	public bool _0024nzD(int _1, out int _1)
	{
		return _0024DLb._0024nzD(_1, out _1);
	}

	public bool _0024NzD(int _1, out int _1)
	{
		return _0024eLb._0024NzD(_1, out _1);
	}

	public bool _0024ozD(int _1)
	{
		return _0024eLb._0024ozD(_1);
	}

	public bool _0024OzD(int _1)
	{
		return _0024eLb._0024OzD(_1);
	}

	public bool _0024pzD(int _1)
	{
		return _0024eLb._0024pzD(_1);
	}

	public bool _0024PzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024PzD(_1, _1, out _1);
	}

	public bool _0024qzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024qzD(_1, _1, out _1);
	}

	public bool _0024QzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024QzD(_1, _1, out _1);
	}

	public IEnumerable<int> _0024rzD(int _1)
	{
		return _0024eLb._0024rzD(_1);
	}

	public void _0024RzD(int _1, int _1)
	{
		_0024eLb._0024RzD(_1, _1);
	}

	public void _0024szD(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024eLb._0024szD(_1, _1, _1, _1, _1, _1);
	}

	public void _0024SzD(int _1)
	{
		_0024eLb._0024SzD(_1);
	}

	public void _0024tzD(int _1)
	{
		_0024eLb._0024tzD(_1);
	}

	public bool _0024TzD(int _1)
	{
		return _0024eLb._0024TzD(_1);
	}

	public void _0024uzD(int _1)
	{
		_0024eLb._0024uzD(_1);
	}

	public int _0024UzD(int _1)
	{
		return _0024eLb._0024UzD(_1);
	}

	public bool _0024vzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024vzD(_1, _1, out _1);
	}

	public void _0024VzD(int _1)
	{
		_0024eLb._0024VzD(_1);
	}

	public bool _0024wzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024wzD(_1, _1, out _1);
	}

	public bool _0024WzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024WzD(_1, _1, out _1);
	}

	public bool _0024xzD(int _1, int _1, out int _1)
	{
		return _0024eLb._0024xzD(_1, _1, out _1);
	}

	public Dictionary<LineSectionInfo, bool> _0024XzD(int _1)
	{
		return _0024eLb._0024XzD(_1);
	}

	public bool _0024yzD(UnrealSeaLineSectionType _1, int _1)
	{
		return _0024eLb._0024yzD(_1, _1);
	}

	public bool _0024YzD(int _1, out bool _1, out bool _1)
	{
		return _0024eLb._0024YzD(_1, out _1, out _1);
	}

	public bool _0024zzD(int _1)
	{
		return _0024eLb._0024zzD(_1);
	}

	public bool _0024ZzD(int _1)
	{
		return _0024eLb._0024ZzD(_1);
	}

	public bool _0024dFD(int _1, int _1, out int _1)
	{
		return _0024cLb._0024dFD(_1, _1, out _1);
	}

	public MonthCard _0024aZD(int _1)
	{
		return _0024CLb._0024aZD(_1);
	}

	public bool _0024AZD(int _1)
	{
		return _0024CLb._0024AZD(_1);
	}

	public int _0024bZD(MonthCardEffectType _1)
	{
		return _0024CLb._0024bZD(_1);
	}

	public bool _0024BZD(OperationalActivityType _1)
	{
		int _2;
		return _0024bLb._0024kAe(_1, out _2, ActivtyOpenLimitFlag.InOperation);
	}

	public bool _0024cZD(int _1)
	{
		int _2;
		return _0024bLb._0024KAe(_1, out _2, ActivtyOpenLimitFlag.InOperation);
	}

	public ILBOperationalActivityBase _0024WYD(OperationalActivityType _1)
	{
		return _0024bLb._0024xYD(_1);
	}

	public ILBSpringFestivalOperationalBase _0024hXB()
	{
		return _0024bLb._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestival) as ILBSpringFestivalOperationalBase;
	}

	public bool _0024CZD()
	{
		return _0024zlb._0024Kie();
	}

	public int _0024dZD(int _1)
	{
		return _0024ELb._0024dZD(_1);
	}

	public int _0024DZD(int _1)
	{
		return _0024ELb._0024DZD(_1);
	}

	public int _0024eZD(int _1)
	{
		return _0024ELb._0024eZD(_1);
	}

	public int _0024EZD(int _1)
	{
		return _0024ELb._0024EZD(_1);
	}

	public List<MoziBossUnitUnlockInfo> _0024fZD(int _1)
	{
		return _0024ELb._0024fZD(_1);
	}

	public IEnumerable<int> _0024FZD(int _1)
	{
		return _0024ELb._0024FZD(_1);
	}

	public IEnumerable<int> _0024gZD(int _1)
	{
		return _0024ELb._0024gZD(_1);
	}

	public bool _0024GZD(int _1)
	{
		return _0024ELb._0024GZD(_1);
	}

	public bool _0024hZD(int _1, out int _1)
	{
		return _0024ELb._0024hZD(_1, out _1);
	}

	public void _0024HZD(int _1)
	{
		_0024ELb._0024HZD(_1);
	}

	public void _0024iZD(int _1, bool _1, List<int> _1)
	{
		_0024ELb._0024iZD(_1, _1, _1);
	}

	public bool _0024IZD(int _1, out int _1)
	{
		return _0024ELb._0024IZD(_1, out _1);
	}

	public void _0024jZD(int _1)
	{
		_0024ELb._0024jZD(_1);
	}

	public void _0024JZD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		_0024ELb._0024JZD(_1, _1, _1, _1);
	}

	public bool _0024kZD(int _1, out int _1)
	{
		return _0024ELb._0024kZD(_1, out _1);
	}

	public bool _0024KZD(int _1, int _1)
	{
		return _0024ELb._0024KZD(_1, _1);
	}

	public void _0024lZD(int _1)
	{
		_0024ELb._0024lZD(_1);
	}

	public bool _0024LZD(int _1, out int _1)
	{
		return _0024ELb._0024LZD(_1, out _1);
	}

	public bool _0024mZD(int _1, int _1)
	{
		return _0024ELb._0024mZD(_1, _1);
	}

	public void _0024MZD(int _1)
	{
		_0024ELb._0024MZD(_1);
	}

	public int _0024nZD(int _1)
	{
		return _0024ELb._0024nZD(_1);
	}

	public bool _0024NZD(int _1)
	{
		return _0024ELb._0024NZD(_1);
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024oZD(int _1)
	{
		return _0024ELb._0024oZD(_1);
	}

	public bool _0024SsD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1)
	{
		return _0024fLb._0024SsD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024tsD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1)
	{
		return _0024fLb._0024tsD(_1, _1, out _1, out _1, out _1);
	}

	public bool _0024TsD(int _1, out int _1)
	{
		return _0024fLb._0024TsD(_1, out _1);
	}

	public int _0024OZD()
	{
		return _0024qlb._0024OZD();
	}

	public PeakArenaPlayerInfo _0024AFD()
	{
		return _0024qlb._0024AFD();
	}

	public PeakArenaSeasonInfo _0024bFD()
	{
		return _0024qlb._0024bFD();
	}

	public bool _0024cFD()
	{
		return _0024qlb._0024cFD();
	}

	public TimeSpan _0024pZD()
	{
		return _0024qlb._0024pZD();
	}

	public void _0024PZD(DateTime _1)
	{
		_0024qlb._0024PZD(_1);
	}

	public void _0024BFD(PeakArenaBattleReportInfo _1)
	{
		_0024qlb._0024BFD(_1);
	}

	public int _0024qZD()
	{
		return _0024qlb._0024qZD();
	}

	public List<PeakArenaBattleReportInfo> _0024QZD()
	{
		return _0024qlb._0024QZD();
	}

	public bool _0024rZD(ulong _1, int _1, out int _1)
	{
		return _0024qlb._0024rZD(_1, _1, out _1);
	}

	public PeakArenaBattleReportInfo _0024RZD(ulong _1)
	{
		return _0024qlb._0024RZD(_1);
	}

	public void _0024sZD(ulong _1)
	{
		_0024qlb._0024sZD(_1);
	}

	public bool _0024SZD(out int _1)
	{
		return _0024qlb._0024SZD(out _1);
	}

	public bool _0024tZD(int _1, int _1)
	{
		return _0024qlb._0024tZD(_1, _1);
	}

	public void _0024TZD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		_0024qlb._0024TZD(_1, _1, _1, _1, _1);
	}

	public bool _0024uZD(int _1)
	{
		return _0024qlb._0024uZD(_1);
	}

	public bool _0024UZD(int _1)
	{
		return _0024qlb._0024UZD(_1);
	}

	public bool _0024vZD(int _1)
	{
		return _0024qlb._0024vZD(_1);
	}

	public bool _0024VZD(int _1)
	{
		return _0024qlb._0024VZD(_1);
	}

	public void _0024wZD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1)
	{
		_0024qlb._0024wZD(out _1, out _1, out _1, out _1);
	}

	public void _0024WZD(out List<int> _1, out List<int> _1)
	{
		_0024qlb._0024WZD(out _1, out _1);
	}

	public void _0024xZD(out List<int> _1)
	{
		_0024qlb._0024xZD(out _1);
	}

	public bool _0024XZD(int _1, bool _1, int _1, out int _1)
	{
		return _0024qlb._0024XZD(_1, _1, _1, out _1);
	}

	public bool _0024yZD(int _1, bool _1, int _1, out int _1)
	{
		return _0024qlb._0024yZD(_1, _1, _1, out _1);
	}

	public IStaticActor _0024YZD(int _1)
	{
		return _0024qlb._0024YZD(_1);
	}

	public bool _0024zZD(int _1, out int _1)
	{
		return _0024qlb._0024zZD(_1, out _1);
	}

	public void _0024ZZD()
	{
		_0024qlb._0024ZZD();
	}

	public bool _0024aae(string _1 = null)
	{
		return _0024qlb._0024aae(_1);
	}

	public PeakArenaPlayOffMatchupInfo _0024UYd(string _1)
	{
		return _0024qlb._0024UYd(_1);
	}

	public void _0024Aae(ulong _1)
	{
		_0024qlb._0024Aae(_1);
	}

	public ulong _0024bae()
	{
		return _0024qlb._0024bae();
	}

	public int _0024Bae(int _1)
	{
		return _0024qlb._0024Bae(_1);
	}

	public int _0024cae(int _1)
	{
		return _0024qlb._0024cae(_1);
	}

	public bool _0024Cae(int _1, out int _1)
	{
		return _0024qlb._0024Cae(_1, out _1);
	}

	public bool _0024vYd(int _1, string _1, int _1, out int _1)
	{
		return _0024qlb._0024vYd(_1, _1, _1, out _1);
	}

	public void _0024VYd(int _1, int _1, string _1, int _1)
	{
		_0024qlb._0024VYd(_1, _1, _1, _1);
	}

	public int _0024dae(int _1, string _1)
	{
		return _0024qlb._0024dae(_1, _1);
	}

	public bool _0024Dae(int _1)
	{
		return _0024qlb._0024Dae(_1);
	}

	public void _0024eae(int _1)
	{
		_0024qlb._0024eae(_1);
	}

	public PeakArenaInfo _0024Eae(int _1)
	{
		return _0024qlb._0024Eae(_1);
	}

	public IEnumerable<PeakArenaInfo> _0024fae()
	{
		return _0024qlb._0024fae();
	}

	public bool _0024Fae(int _1, out int _1)
	{
		return _0024qlb._0024Fae(_1, out _1);
	}

	public int _0024gae()
	{
		return _0024qlb._0024gae();
	}

	public PeakArenaInfo _0024Gae()
	{
		return _0024qlb._0024Gae();
	}

	public bool _0024RgD(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024VLb._0024RgD(_1, _1, _1, out _1);
	}

	public bool _0024sgD(out int _1)
	{
		return _0024VLb._0024sgD(out _1);
	}

	public bool _0024SgD(GameFunctionType _1, bool _1, out int _1)
	{
		return _0024VLb._0024SgD(_1, _1, out _1);
	}

	public bool _0024tgD(GameFunctionType _1, out int _1)
	{
		return _0024VLb._0024tgD(_1, out _1);
	}

	public bool _0024TgD(int _1, out int _1)
	{
		return _0024VLb._0024TgD(_1, out _1);
	}

	public bool _0024ugD(int _1, out int _1)
	{
		return _0024VLb._0024ugD(_1, out _1);
	}

	public GameFunctionType _0024UgD(GameFunctionType _1)
	{
		return _0024VLb._0024UgD(_1);
	}

	public int _0024vgD(GameFunctionType _1)
	{
		return _0024VLb._0024vgD(_1);
	}

	public int _0024VgD(GameFunctionType _1)
	{
		return _0024VLb._0024VgD(_1);
	}

	public int _0024wgD(int _1)
	{
		return _0024VLb._0024wgD(_1);
	}

	public bool _0024hae(int _1, int _1, int _1, int _1, out int _1)
	{
		return _0024wLb._0024hae(_1, _1, _1, _1, out _1);
	}

	public bool _0024Hae(out int _1)
	{
		return _0024wLb._0024Hae(out _1);
	}

	public bool _0024iae(int _1, out int _1)
	{
		return _0024wLb._0024iae(_1, out _1);
	}

	public bool _0024Iae(int _1, List<int> _1, out int _1)
	{
		return _0024wLb._0024Iae(_1, _1, out _1);
	}

	public bool _0024jae(List<XiyouGetRewardReqParam> _1, out int _1)
	{
		return _0024wLb._0024jae(_1, out _1);
	}

	public bool _0024Jae(int _1, List<int> _1, out int _1)
	{
		return _0024wLb._0024Jae(_1, _1, out _1);
	}

	public bool _0024kae(int _1, out int _1)
	{
		return _0024wLb._0024kae(_1, out _1);
	}

	public bool _0024Kae(List<int> _1, out int _1)
	{
		return _0024wLb._0024Kae(_1, out _1);
	}

	public XiyouGameInfo _0024lae()
	{
		return _0024wLb._0024lae();
	}

	public XiyouGlobalInfo _0024Lae(int _1)
	{
		return _0024wLb._0024Lae(_1);
	}

	public IEnumerable<int> _0024mae(int _1)
	{
		return _0024wLb._0024mae(_1);
	}

	public IEnumerable<int> _0024Mae(int _1)
	{
		return _0024wLb._0024Mae(_1);
	}

	public IEnumerable<int> _0024nae(int _1)
	{
		return _0024wLb._0024nae(_1);
	}

	public bool _0024UND(int _1, int _1, out int _1)
	{
		return _0024FLb._0024UND(_1, _1, out _1);
	}

	public void _0024vND(int _1, int _1)
	{
		_0024FLb._0024vND(_1, _1);
	}

	public bool _0024VND(int _1, int _1, out int _1, out int _1)
	{
		return _0024FLb._0024VND(_1, _1, out _1, out _1);
	}

	public void _0024wND(int _1, int _1)
	{
		_0024FLb._0024wND(_1, _1);
	}

	public IEnumerable<int> _0024Xud()
	{
		return _0024FLb._0024Xud();
	}

	public void _0024yud(int _1, int _1, bool _1, DateTime _1)
	{
		_0024FLb._0024yud(_1, _1, _1, _1);
	}

	public void _0024Yud(ProChasmInfo _1)
	{
		_0024FLb._0024Yud(_1);
	}

	public void _0024WND(int _1)
	{
		_0024FLb._0024WND(_1);
	}

	public void _0024xND()
	{
		_0024FLb._0024xND();
	}

	public bool _0024zud()
	{
		return _0024FLb._0024zud();
	}

	public bool _0024Nae(int _1)
	{
		return _0024gLb._0024Nae(_1);
	}

	public bool _0024oae(int _1, bool _1, out int _1)
	{
		return _0024gLb._0024oae(_1, _1, out _1);
	}

	public bool _0024Oae(int _1, bool _1, out int _1)
	{
		return _0024gLb._0024Oae(_1, _1, out _1);
	}

	public void _0024pae(int _1)
	{
		_0024gLb._0024pae(_1);
	}

	public void _0024Pae(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024gLb._0024Pae(_1, _1, _1, _1, _1, _1);
	}

	public bool _0024qae(int _1, out int _1)
	{
		return _0024gLb._0024qae(_1, out _1);
	}

	public bool _0024Qae(int _1, out int _1, out int _1)
	{
		return _0024gLb._0024Qae(_1, out _1, out _1);
	}

	public bool _0024JKD(int _1, int _1, out int _1)
	{
		return _0024GLb._0024JKD(_1, _1, out _1);
	}

	public void _0024kKD(int _1, int _1)
	{
		_0024GLb._0024kKD(_1, _1);
	}

	public bool _0024KKD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return _0024GLb._0024KKD(_1, _1, _1, out _1);
	}

	public void _0024lKD(int _1, List<int> _1, List<int> _1)
	{
		_0024GLb._0024lKD(_1, _1, _1);
	}

	public void _0024LKD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		_0024GLb._0024LKD(_1, _1, _1, _1);
	}

	public ILBOperationalActivityBase _0024sKD(int _1)
	{
		return _0024GLb._0024sKD(_1);
	}

	public int _0024SKD(int _1)
	{
		return _0024GLb._0024SKD(_1);
	}

	public List<int> _0024uKD(int _1)
	{
		return _0024GLb._0024uKD(_1);
	}

	public List<int> _0024UKD(int _1)
	{
		return _0024GLb._0024UKD(_1);
	}

	public int _0024qKD(int _1)
	{
		return _0024GLb._0024qKD(_1);
	}

	public int _0024PKD(int _1)
	{
		return _0024GLb._0024PKD(_1);
	}

	public int _0024NKD(int _1)
	{
		return _0024GLb._0024NKD(_1);
	}

	public int _0024pKD(int _1)
	{
		return _0024GLb._0024pKD(_1);
	}

	public BuddhaUnitInfo _0024oKD(int _1)
	{
		return _0024GLb._0024oKD(_1);
	}

	public BuddhaLevelInfo _0024OKD(int _1)
	{
		return _0024GLb._0024OKD(_1);
	}

	public bool _0024rKD(int _1, out int _1)
	{
		return _0024GLb._0024rKD(_1, out _1);
	}

	public BuddhaHighestInfo _0024RKD(OldRegionCopyBattleType _1)
	{
		return _0024GLb._0024RKD(_1);
	}

	public List<SoulPlanInfo> _0024rae()
	{
		return _0024hLb._0024rae();
	}

	public SoulPlanInfo _0024Rae(int _1)
	{
		return _0024hLb._0024Rae(_1);
	}

	public SoulPlanInfo _0024sae(int _1)
	{
		return _0024hLb._0024sae(_1);
	}

	public List<SoulPlanInfo> _0024Sae(long _1)
	{
		return _0024hLb._0024Sae(_1);
	}

	public SoulPlanInfo _0024tae(long[] _1, List<int> _1 = null)
	{
		return _0024hLb._0024tae(_1, _1);
	}

	public int _0024Tae()
	{
		return _0024hLb._0024Tae();
	}

	public bool _0024uae(SoulPlanInfo _1, out int _1)
	{
		return _0024hLb._0024uae(_1, out _1);
	}

	public bool _0024Uae(int _1, out int _1)
	{
		return _0024hLb._0024Uae(_1, out _1);
	}

	public bool _0024vae(int _1, int _1, out int _1)
	{
		return _0024hLb._0024vae(_1, _1, out _1);
	}

	public bool _0024Vae(int _1, bool _1, out int _1)
	{
		return _0024hLb._0024Vae(_1, _1, out _1);
	}

	public bool _0024wae(SoulFilterPlanInfo _1, out int _1)
	{
		return _0024hLb._0024wae(_1, out _1);
	}

	public bool _0024Wae(int _1, SoulFilterPlanInfo _1, out int _1)
	{
		return _0024hLb._0024Wae(_1, _1, out _1);
	}

	public bool _0024xae(int _1, string _1, out int _1)
	{
		return _0024hLb._0024xae(_1, _1, out _1);
	}

	public bool _0024Xae(int _1, out int _1)
	{
		return _0024hLb._0024Xae(_1, out _1);
	}

	public bool _0024yae(List<SoulFilterPlanInfo> _1, out int _1)
	{
		return _0024hLb._0024yae(_1, out _1);
	}

	public bool _0024MgD(int _1, out int _1)
	{
		return _0024HLb._0024MgD(_1, out _1);
	}

	public void _0024ngD(int _1)
	{
		_0024HLb._0024ngD(_1);
	}

	public ILBOperationalActivityBase _0024Yae(int _1)
	{
		return _0024bLb._0024Yae(_1);
	}

	public bool _0024zae(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1)
	{
		return _0024bLb._0024zae(_1, _1, _1, out _1);
	}

	public bool _0024Zae(ulong _1, out int _1)
	{
		return _0024bLb._0024Zae(_1, out _1);
	}

	public bool _0024NgD(int _1, int _1, out int _1)
	{
		return _0024HLb._0024NgD(_1, _1, out _1);
	}

	public bool _0024ogD(int _1, out int _1)
	{
		return _0024HLb._0024ogD(_1, out _1);
	}

	public bool _0024OgD(int _1)
	{
		return _0024HLb._0024OgD(_1);
	}

	public void _0024rgD(int _1, int _1, sbyte _1, bool _1 = true)
	{
		_0024HLb._0024rgD(_1, _1, _1, _1);
	}

	public void _0024pgD(int _1)
	{
		_0024HLb._0024pgD(_1);
	}

	public bool _0024PgD(int _1, out int _1)
	{
		return _0024HLb._0024PgD(_1, out _1);
	}

	public void _0024qgD(int _1)
	{
		_0024HLb._0024qgD(_1);
	}

	public int _0024aAe()
	{
		return _0024iLb._0024aAe();
	}

	public int _0024AAe()
	{
		return _0024iLb._0024AAe();
	}

	public int _0024bAe()
	{
		return _0024iLb._0024bAe();
	}

	public int _0024BAe()
	{
		return _0024iLb._0024BAe();
	}

	public int _0024cAe()
	{
		return _0024iLb._0024cAe();
	}

	public bool _0024CAe(Dictionary<int, int> _1, out int _1)
	{
		return _0024iLb._0024CAe(_1, out _1);
	}

	public bool _0024TJD(int _1, out int _1)
	{
		return _0024ILb._0024TJD(_1, out _1);
	}

	public void _0024uJD(int _1)
	{
		_0024ILb._0024uJD(_1);
	}

	public void _0024VTd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		_0024ILb._0024VTd(_1, _1, _1, _1);
	}

	public void _0024UJD(int _1)
	{
		_0024ILb._0024UJD(_1);
	}

	public HashSet<int> _0024vJD(int _1, int _1)
	{
		return _0024ILb._0024vJD(_1, _1);
	}

	public int _0024VJD(int _1)
	{
		return _0024ILb._0024VJD(_1);
	}

	public bool _0024MJD(int _1, out long _1, out int _1)
	{
		return _0024jLb._0024MJD(_1, out _1, out _1);
	}

	public bool _0024nJD(out List<int> _1, out int _1)
	{
		return _0024jLb._0024nJD(out _1, out _1);
	}

	public int _0024NJD()
	{
		return _0024jLb._0024NJD();
	}

	public int _0024oJD()
	{
		return _0024jLb._0024oJD();
	}

	public int _0024OJD()
	{
		return _0024jLb._0024OJD();
	}

	public int _0024pJD()
	{
		return _0024jLb._0024pJD();
	}

	public int _0024PJD()
	{
		return _0024jLb._0024PJD();
	}

	public bool _0024qJD()
	{
		return _0024jLb._0024qJD();
	}

	public void _0024QJD(int _1, int _1, int _1, out int _1, out int _1)
	{
		_0024jLb._0024QJD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024rJD(int _1, int _1, out long _1)
	{
		return _0024jLb._0024rJD(_1, _1, out _1);
	}

	public List<int> _0024RJD(int _1, int _1, bool _1 = false, int _1 = 0)
	{
		return _0024jLb._0024RJD(_1, _1, _1, _1);
	}

	public bool _0024aQD(int _1, out int _1)
	{
		return _0024JLb._0024aQD(_1, out _1);
	}

	public bool _0024AQD(int _1, out int _1)
	{
		return _0024JLb._0024AQD(_1, out _1);
	}

	public int _0024bQD()
	{
		return _0024JLb._0024bQD();
	}

	public int _0024BQD()
	{
		return _0024JLb._0024BQD();
	}

	public void _0024cQD(int _1)
	{
		_0024JLb._0024cQD(_1);
	}

	public int _0024CQD()
	{
		return _0024JLb._0024CQD();
	}

	public void _0024dQD(int _1)
	{
		_0024JLb._0024dQD(_1);
	}

	public int _0024DQD()
	{
		return _0024JLb._0024DQD();
	}

	public void _0024eQD(int _1)
	{
		_0024JLb._0024eQD(_1);
	}

	public bool _0024EQD(int _1, out int _1)
	{
		return _0024JLb._0024EQD(_1, out _1);
	}

	public void _0024fQD(int _1)
	{
		_0024JLb._0024fQD(_1);
	}

	public List<int> _0024FQD()
	{
		return _0024JLb._0024FQD();
	}

	public void _0024gQD(int _1, bool _1)
	{
		_0024JLb._0024gQD(_1, _1);
	}

	public List<DiceHistoryInfo> _0024GQD()
	{
		return _0024JLb._0024GQD();
	}

	public void _0024hQD(List<BagItem> _1, long _1)
	{
		_0024JLb._0024hQD(_1, _1);
	}

	public int _0024HQD()
	{
		return _0024JLb._0024HQD();
	}

	public void _0024iQD(int _1)
	{
		_0024JLb._0024iQD(_1);
	}

	public bool _0024IQD(int _1, bool _1, out int _1)
	{
		return _0024JLb._0024IQD(_1, _1, out _1);
	}

	public int _0024jQD()
	{
		return _0024JLb._0024jQD();
	}

	public IEnumerable<int> _0024DoD()
	{
		return _0024kLb._0024DoD();
	}

	public bool _0024eoD(int _1)
	{
		return _0024kLb._0024eoD(_1);
	}

	public IClimbTowerGame _0024EoD(int _1)
	{
		return _0024kLb._0024EoD(_1);
	}

	public IEnumerable<IClimbTowerGame> _0024foD()
	{
		return _0024kLb._0024foD();
	}

	public bool _0024FoD(int _1)
	{
		return _0024kLb._0024FoD(_1);
	}

	public bool _0024goD(int _1, List<int> _1, int _1, List<int> _1, out int _1)
	{
		return _0024kLb._0024goD(_1, _1, _1, _1, out _1);
	}

	public void _0024GoD(ClimbTowerSingleGameInfo _1)
	{
		_0024kLb._0024GoD(_1);
	}

	public bool _0024hoD(int _1, out int _1)
	{
		return _0024kLb._0024hoD(_1, out _1);
	}

	public void _0024HoD(int _1)
	{
		_0024kLb._0024HoD(_1);
	}

	public bool _0024ioD(int _1, int _1, out int _1)
	{
		return _0024kLb._0024ioD(_1, _1, out _1);
	}

	public void _0024IoD(int _1, int _1, ClimbTowerEventInfo _1)
	{
		_0024kLb._0024IoD(_1, _1, _1);
	}

	public bool _0024joD(int _1, int _1, out int _1)
	{
		return _0024kLb._0024joD(_1, _1, out _1);
	}

	public void _0024JoD(int _1, int _1)
	{
		_0024kLb._0024JoD(_1, _1);
	}

	public bool _0024koD(int _1, int _1, int _1, out int _1)
	{
		return _0024kLb._0024koD(_1, _1, _1, out _1);
	}

	public void _0024KoD(int _1, int _1, int _1)
	{
		_0024kLb._0024KoD(_1, _1, _1);
	}

	public bool _0024loD(int _1, int _1, out int _1)
	{
		return _0024kLb._0024loD(_1, _1, out _1);
	}

	public bool _0024LoD(int _1, int _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		return _0024kLb._0024LoD(_1, _1, _1, out _1);
	}

	public void _0024OUd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		_0024kLb._0024OUd(_1, _1, _1);
	}

	public bool _0024moD(int _1, int _1)
	{
		return _0024kLb._0024moD(_1, _1);
	}

	public bool _0024MoD(int _1, out int _1)
	{
		return _0024kLb._0024MoD(_1, out _1);
	}

	public void _0024noD(int _1, int _1)
	{
		_0024kLb._0024noD(_1, _1);
	}

	public int _0024NoD(int _1)
	{
		return _0024kLb._0024NoD(_1);
	}

	public int _0024ooD(int _1)
	{
		return _0024kLb._0024ooD(_1);
	}

	public bool _0024OoD(int _1, out int _1)
	{
		return _0024kLb._0024OoD(_1, out _1);
	}

	public void _0024poD(int _1)
	{
		_0024kLb._0024poD(_1);
	}

	public bool _0024dAe()
	{
		return _0024KLb._0024dAe();
	}

	public bool _0024DAe(JiuruTowerType _1)
	{
		return _0024KLb._0024DAe(_1);
	}

	public bool _0024eAe(JiuruTowerType _1, int _1, int _1, out int _1)
	{
		return _0024KLb._0024eAe(_1, _1, _1, out _1);
	}

	public bool _0024EAe(int _1, out int _1)
	{
		return _0024KLb._0024EAe(_1, out _1);
	}

	public bool _0024fAe(JiuruTowerType _1, int _1, out int _1)
	{
		return _0024KLb._0024fAe(_1, _1, out _1);
	}

	public bool _0024FAe(int _1)
	{
		return _0024KLb._0024FAe(_1);
	}

	public int _0024gAe(JiuruTowerType _1)
	{
		return _0024KLb._0024gAe(_1);
	}

	public int _0024GAe(JiuruTowerType _1)
	{
		return _0024KLb._0024GAe(_1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024hAe()
	{
		return _0024KLb._0024hAe();
	}

	public int _0024HAe(JiuruTowerType _1)
	{
		return _0024KLb._0024HAe(_1);
	}

	public int _0024iAe()
	{
		return _0024KLb._0024iAe();
	}

	public bool _0024pWd(LockedGameFunction _1, int _1, string _1 = null)
	{
		return m_compFuncLockBase._0024pWd(_1, _1, _1);
	}

	public List<int> _0024WnD(int _1, int _1)
	{
		return _0024klb._0024WnD(_1, _1);
	}

	public bool _0024xnD(int _1, int _1, int _1, out int _1)
	{
		return _0024klb._0024xnD(_1, _1, _1, out _1);
	}

	public bool _0024SnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024SnD(_1, _1, out _1);
	}

	public bool _0024tnD(int _1, int _1, out int _1, out int _1)
	{
		return _0024klb._0024tnD(_1, _1, out _1, out _1);
	}

	public bool _0024TnD(int _1, int _1, out int _1)
	{
		return _0024klb._0024TnD(_1, _1, out _1);
	}

	public bool _0024unD(int _1, int _1, out int _1)
	{
		return _0024klb._0024unD(_1, _1, out _1);
	}

	public bool _0024UnD(int _1, int _1, int _1, out int _1)
	{
		return _0024klb._0024UnD(_1, _1, _1, out _1);
	}

	public bool _0024vnD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1)
	{
		return _0024klb._0024vnD(_1, _1, _1, _1, out _1);
	}

	public List<int> _0024VnD(int _1, int _1, int _1)
	{
		return _0024klb._0024VnD(_1, _1, _1);
	}

	public ConfigDataStarCrystalCondense _0024wnD(int _1, StarCrystalSlotType _1, int _1)
	{
		return _0024klb._0024wnD(_1, _1, _1);
	}

	public IEnumerable<int> _0024cMD()
	{
		return _0024klb._0024cMD();
	}

	public bool _0024bMD(int _1, out int _1)
	{
		return _0024klb._0024bMD(_1, out _1);
	}

	public bool _0024BMD(int _1, out int _1)
	{
		return _0024klb._0024BMD(_1, out _1);
	}

	public IEnumerable<int> _0024MMD()
	{
		return _0024klb._0024MMD();
	}

	public bool _0024nMD(int _1)
	{
		return _0024klb._0024nMD(_1);
	}

	public bool _0024NMD(int _1)
	{
		return _0024klb._0024NMD(_1);
	}

	public bool _0024IAe(Dictionary<int, int> _1, out int _1, int _1)
	{
		return _0024bLb._0024IAe(_1, out _1, _1);
	}

	public void _0024jAe(int _1, int _1, int _1, out int _1, out int _1)
	{
		_0024bLb._0024jAe(_1, _1, _1, out _1, out _1);
	}

	public void _0024JAe(Dictionary<int, int> _1, int _1)
	{
		_0024bLb._0024JAe(_1, _1);
	}

	public bool _0024kAe(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024bLb._0024kAe(_1, out _1, _1);
	}

	public bool _0024KAe(int _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024bLb._0024KAe(_1, out _1, _1);
	}

	public GameFunctionType _0024lAe(OperationalActivityType _1)
	{
		return _0024bLb._0024lAe(_1);
	}

	public bool _0024LAe(int _1, out int _1)
	{
		return _0024bLb._0024LAe(_1, out _1);
	}

	public bool _0024mAe(ulong _1, int _1, int _1, out int _1)
	{
		return _0024bLb._0024mAe(_1, _1, _1, out _1);
	}

	public void _0024MAe(ulong _1, int _1, int _1)
	{
		_0024bLb._0024MAe(_1, _1, _1);
	}

	public UTuple<bool, int> _0024nAe(MultiDropFuncType _1)
	{
		return _0024bLb._0024nAe(_1);
	}

	public int _0024NAe(int _1)
	{
		return _0024bLb._0024NAe(_1);
	}

	public List<LinearGiftItem> _0024oAe(ulong _1)
	{
		return _0024bLb._0024oAe(_1);
	}

	public void _0024OAe(int _1, int _1, int _1, int _1, int _1)
	{
		_0024bLb._0024OAe(_1, _1, _1, _1, _1);
	}

	public void _0024pAe()
	{
		_0024bLb._0024pAe();
	}

	public bool _0024cUD(int _1, out int _1)
	{
		return _0024LLb._0024cUD(_1, out _1);
	}

	public FundInfo _0024dUD()
	{
		return _0024LLb._0024dUD();
	}

	public int _0024PAe()
	{
		return _0024lLb._0024PAe();
	}

	public bool _0024qAe(GuildBattleSetDefFormationInfo _1, out int _1)
	{
		return _0024lLb._0024qAe(_1, out _1);
	}

	public bool _0024QAe(GuildBattleAttackBattleInfo _1, out int _1)
	{
		return _0024lLb._0024QAe(_1, out _1);
	}

	public void _0024rAe(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024lLb._0024rAe(_1, _1);
	}

	public bool _0024RAe(GuildBattleAttackBattleInfo _1, out int _1)
	{
		return _0024lLb._0024RAe(_1, out _1);
	}

	public void _0024sAe(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024lLb._0024sAe(_1, _1);
	}

	public void _0024SAe(ulong _1, bool _1, List<int> _1, int _1)
	{
		_0024lLb._0024SAe(_1, _1, _1, _1);
	}

	public GuildBattleAttackBattleInfo _0024tAe()
	{
		return _0024lLb._0024tAe();
	}

	public bool _0024TAe(GuildBattlePVEBattleInfo _1, out int _1)
	{
		return _0024lLb._0024TAe(_1, out _1);
	}

	public void _0024uAe(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024lLb._0024uAe(_1, _1);
	}

	public void _0024UAe(bool _1, int _1, int _1, List<int> _1)
	{
		_0024lLb._0024UAe(_1, _1, _1, _1);
	}

	public GuildBattlePVEBattleInfo _0024vAe()
	{
		return _0024lLb._0024vAe();
	}

	public void _0024VAe(GuildBattleSetDefFormationInfo _1)
	{
		_0024lLb._0024VAe(_1);
	}

	public GuildBattleSetDefFormationInfo _0024wAe()
	{
		return _0024lLb._0024wAe();
	}

	public int _0024WAe()
	{
		return _0024lLb._0024WAe();
	}

	public int _0024xAe()
	{
		return _0024lLb._0024xAe();
	}

	public int _0024XAe(int _1)
	{
		return _0024lLb._0024XAe(_1);
	}

	public void _0024yAe()
	{
		_0024lLb._0024yAe();
	}

	public bool _0024YAe(int _1, out int _1, out int _1, out int _1)
	{
		return _0024lLb._0024YAe(_1, out _1, out _1, out _1);
	}

	public T _0024zAe<T>(HomeBuildingType _1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024zAe<T>(_1);
	}

	public T _0024ZAe<T>(int _1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024ZAe<T>(_1);
	}

	public bool _0024abe(int _1, out int _1)
	{
		return m_compHomeBase._0024abe(_1, out _1);
	}

	public void _0024Abe(int _1)
	{
		m_compHomeBase._0024Abe(_1);
	}

	public bool _0024bbe(int _1, out int _1)
	{
		return m_compHomeBase._0024bbe(_1, out _1);
	}

	public bool _0024Bbe(int _1, out int _1)
	{
		return m_compHomeBase._0024Bbe(_1, out _1);
	}

	public void _0024cbe(int _1)
	{
		m_compHomeBase._0024cbe(_1);
	}

	public HomeSceneCustsomizeObjectInfo _0024Cbe(HomeSceneCustsomizePosType _1)
	{
		return m_compHomeBase._0024Cbe(_1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024dbe()
	{
		return m_compHomeBase._0024dbe();
	}

	public bool _0024Dbe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		return m_compHomeBase._0024Dbe(_1, _1, _1, out _1);
	}

	public bool _0024ebe(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		return m_compHomeBase._0024ebe(_1, _1, _1, out _1);
	}

	public bool _0024Ebe(HomeSceneCustsomizePosType _1, out int _1)
	{
		return m_compHomeBase._0024Ebe(_1, out _1);
	}

	public void _0024fbe(IEnumerable<int> _1)
	{
		m_compHomeBase._0024fbe(_1);
	}

	public void _0024Fbe(HomeSceneCustsomizePosType _1)
	{
		m_compHomeBase._0024Fbe(_1);
	}

	public IEnumerable<int> _0024gbe()
	{
		return m_compHomeBase._0024gbe();
	}

	public IEnumerable<int> _0024Gbe()
	{
		return m_compHomeBase._0024Gbe();
	}

	public MusicGameSongInfo _0024hbe(int _1)
	{
		return m_compHomeBase._0024hbe(_1);
	}

	public void _0024Hbe(MusicGameSongPlayResult _1)
	{
		m_compHomeBase._0024Hbe(_1);
	}

	public int _0024ibe()
	{
		return m_compHomeBase._0024ibe();
	}

	public bool _0024Ibe(int _1, out int _1)
	{
		return m_compHomeBase._0024Ibe(_1, out _1);
	}

	public bool _0024jbe(out int _1)
	{
		return m_compHomeBase._0024jbe(out _1);
	}

	public bool _0024Jbe(out int _1)
	{
		return m_compHomeBase._0024Jbe(out _1);
	}

	public bool _0024kbe(int _1, List<HomeAutoTravelData> _1, out int _1)
	{
		return m_compHomeBase._0024kbe(_1, _1, out _1);
	}

	public bool _0024Kbe(out int _1)
	{
		return m_compHomeBase._0024Kbe(out _1);
	}

	public HomeAutoData _0024lbe()
	{
		return m_compHomeBase._0024lbe();
	}

	public List<int> _0024Lbe()
	{
		return m_compHomeBase._0024Lbe();
	}

	public bool _0024mbe()
	{
		return m_compHomeBase._0024mbe();
	}

	public bool _0024Mbe(int _1, out int _1)
	{
		return m_compHomeBase._0024Mbe(_1, out _1);
	}

	public int _0024nbe()
	{
		return m_compHomeBase._0024nbe();
	}

	public bool _0024Nbe(int _1, int _1, bool _1)
	{
		return m_compHomeBase._0024Nbe(_1, _1, _1);
	}

	public int _0024obe(int _1)
	{
		return m_compHomeBase._0024obe(_1);
	}

	public bool _0024Obe(int _1, BagItem _1, out int _1)
	{
		return m_compHomeBase._0024Obe(_1, _1, out _1);
	}

	public int _0024pbe()
	{
		return m_compHomeBase._0024pbe();
	}

	public void _0024Pbe(int _1, BagItem _1)
	{
		m_compHomeBase._0024Pbe(_1, _1);
	}

	public int _0024qbe(int _1, BagItem _1)
	{
		return m_compHomeBase._0024qbe(_1, _1);
	}

	public bool _0024Qbe(int _1, out int _1)
	{
		return m_compHomeBase._0024Qbe(_1, out _1);
	}

	public void _0024rbe(int _1, int _1)
	{
		m_compHomeBase._0024rbe(_1, _1);
	}

	public bool _0024Rbe(int _1, out int _1)
	{
		return m_compHomeBase._0024Rbe(_1, out _1);
	}

	public void _0024sbe(int _1)
	{
		m_compHomeBase._0024sbe(_1);
	}

	public void _0024Sbe(int _1)
	{
		m_compHomeBase._0024Sbe(_1);
	}

	public bool _0024tbe(int _1, out int _1)
	{
		return m_compHomeBase._0024tbe(_1, out _1);
	}

	public void _0024Tbe(out List<BagItem> _1)
	{
		m_compHomeBase._0024Tbe(out _1);
	}

	public IEnumerable<int> _0024ube()
	{
		return m_compHomeBase._0024ube();
	}

	public bool _0024Ube(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024Ube(_1, _1, _1, out _1);
	}

	public void _0024vbe(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1)
	{
		m_compHomeBase._0024vbe(_1, _1, out _1, _1);
	}

	public bool _0024Vbe(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024Vbe(_1, _1, out _1);
	}

	public void _0024wbe(int _1, int _1, out List<BagItem> _1)
	{
		m_compHomeBase._0024wbe(_1, _1, out _1);
	}

	public int _0024Wbe(int _1)
	{
		return m_compHomeBase._0024Wbe(_1);
	}

	public void _0024xpD(IRectificationFuncParamProvider _1)
	{
		m_rectificationFuncParamContainer._0024xpD(_1);
	}

	public int _0024XpD(RectificationFunctionType _1, int _1 = 0, int _1 = 0)
	{
		return m_rectificationFuncParamContainer._0024XpD(_1, _1, _1);
	}

	public void _0024xbe(List<PlantInfo> _1)
	{
		m_compHomeBase._0024xbe(_1);
	}

	public bool _0024Xbe(int _1, int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024Xbe(_1, _1, _1, out _1);
	}

	public DateTime _0024ybe(int _1, DateTime _1)
	{
		return m_compHomeBase._0024ybe(_1, _1);
	}

	public PlantInfo _0024Ybe(int _1, int _1, int _1, DateTime _1, DateTime _1)
	{
		return m_compHomeBase._0024Ybe(_1, _1, _1, _1, _1);
	}

	public bool _0024zbe(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024zbe(_1, _1, out _1);
	}

	public void _0024Zbe(int _1, int _1)
	{
		m_compHomeBase._0024Zbe(_1, _1);
	}

	public bool _0024aBe(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024aBe(_1, _1, out _1);
	}

	public void _0024ABe(int _1, int _1)
	{
		m_compHomeBase._0024ABe(_1, _1);
	}

	public List<ItemInfo> _0024bBe(int _1, int _1)
	{
		return m_compHomeBase._0024bBe(_1, _1);
	}

	public bool _0024BBe(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024BBe(_1, _1, out _1);
	}

	public void _0024cBe(int _1, int _1)
	{
		m_compHomeBase._0024cBe(_1, _1);
	}

	public List<int> _0024CBe()
	{
		return m_compHomeBase._0024CBe();
	}

	public List<int> _0024dBe(int _1)
	{
		return m_compHomeBase._0024dBe(_1);
	}

	public bool _0024DBe()
	{
		return m_compHomeBase._0024DBe();
	}

	public bool _0024eBe()
	{
		return m_compHomeBase._0024eBe();
	}

	public List<int> _0024EBe()
	{
		return m_compHomeBase._0024EBe();
	}

	public bool _0024fBe(int _1, int _1, out int _1, out List<int> _1)
	{
		return m_compHomeBase._0024fBe(_1, _1, out _1, out _1);
	}

	public bool _0024FBe(out int _1, out List<int> _1, out List<int> _1)
	{
		return m_compHomeBase._0024FBe(out _1, out _1, out _1);
	}

	public bool _0024gBe(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return m_compHomeBase._0024gBe(_1, _1, _1, out _1);
	}

	public bool _0024GBe(int _1, out int _1)
	{
		return m_compHomeBase._0024GBe(_1, out _1);
	}

	public bool _0024hBe(int _1, out int _1)
	{
		return m_compHomeBase._0024hBe(_1, out _1);
	}

	public void _0024HBe(HomeTravelInfo _1, bool _1)
	{
		m_compHomeBase._0024HBe(_1, _1);
	}

	public bool _0024iBe(int _1, out int _1)
	{
		return m_compHomeBase._0024iBe(_1, out _1);
	}

	public void _0024IBe(int _1)
	{
		m_compHomeBase._0024IBe(_1);
	}

	public bool _0024jBe(int _1, out int _1)
	{
		return m_compHomeBase._0024jBe(_1, out _1);
	}

	public void _0024JBe(int _1)
	{
		m_compHomeBase._0024JBe(_1);
	}

	public int _0024kBe(List<int> _1, List<int> _1)
	{
		return m_compHomeBase._0024kBe(_1, _1);
	}

	public List<ItemInfo> _0024KBe(int _1, int _1, List<int> _1)
	{
		return m_compHomeBase._0024KBe(_1, _1, _1);
	}

	public int _0024lBe()
	{
		return m_compHomeBase._0024lBe();
	}

	public List<ItemInfo> _0024LBe(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		return m_compHomeBase._0024LBe(_1, _1, _1);
	}

	public double _0024mBe(int _1, List<int> _1, List<int> _1)
	{
		return m_compHomeBase._0024mBe(_1, _1, _1);
	}

	public int _0024MBe(int _1)
	{
		return m_compHomeBase._0024MBe(_1);
	}

	public bool _0024nBe()
	{
		return m_compHomeBase._0024nBe();
	}

	public bool _0024NBe(List<int> _1, out int _1, out int _1, out int _1)
	{
		return m_compHomeBase._0024NBe(_1, out _1, out _1, out _1);
	}

	public int _0024oBe(List<int> _1)
	{
		return m_compHomeBase._0024oBe(_1);
	}

	public IEnumerable<HomeTravelCharacterInfo> _0024OBe()
	{
		return m_compHomeBase._0024OBe();
	}

	public void _0024xOd(Action<IEnumerable<int>> _1)
	{
		_0024Ilb._0024xOd(_1);
	}

	public void _0024XOd(Action<IEnumerable<int>> _1)
	{
		_0024Ilb._0024XOd(_1);
	}

	public void _0024yOd(Action<IEnumerable<BagItem>> _1)
	{
		_0024Ilb._0024yOd(_1);
	}

	public void _0024YOd(Action<IEnumerable<BagItem>> _1)
	{
		_0024Ilb._0024YOd(_1);
	}

	public void _0024zOd(Action<int, int> _1)
	{
		_0024Ilb._0024zOd(_1);
	}

	public void _0024ZOd(Action<int, int> _1)
	{
		_0024Ilb._0024ZOd(_1);
	}

	public void _0024apd(Action _1)
	{
		_0024Ilb._0024apd(_1);
	}

	public void _0024Apd(Action<AppointCompleteInfo> _1)
	{
		_0024Ilb._0024Apd(_1);
	}

	public void _0024bpd(Action<AppointCompleteInfo> _1)
	{
		_0024Ilb._0024bpd(_1);
	}

	public void _0024Bpd(Action<int, bool> _1)
	{
		_0024Ilb._0024Bpd(_1);
	}

	public void _0024cpd(Action<int, bool> _1)
	{
		_0024Ilb._0024cpd(_1);
	}

	public int _0024niD()
	{
		return m_compBaoQingTianBase._0024niD();
	}

	public BaoQingTianCaseInfo _0024NiD(int _1)
	{
		return m_compBaoQingTianBase._0024NiD(_1);
	}

	public bool _0024oiD(int _1, int _1, List<int> _1, out int _1)
	{
		return m_compBaoQingTianBase._0024oiD(_1, _1, _1, out _1);
	}

	public void _0024OiD(int _1, int _1)
	{
		m_compBaoQingTianBase._0024OiD(_1, _1);
	}

	public bool _0024piD(int _1, out int _1)
	{
		return m_compBaoQingTianBase._0024piD(_1, out _1);
	}

	public void _0024PiD(int _1, List<int> _1, bool _1)
	{
		m_compBaoQingTianBase._0024PiD(_1, _1, _1);
	}

	public bool _0024qiD(int _1)
	{
		return m_compBaoQingTianBase._0024qiD(_1);
	}

	public bool _0024QiD(int _1, out int _1)
	{
		return m_compBaoQingTianBase._0024QiD(_1, out _1);
	}

	public bool _0024dkD(int _1, out int _1)
	{
		return _0024mLb._0024dkD(_1, out _1);
	}

	public void _0024DkD(int _1)
	{
		_0024mLb._0024DkD(_1);
	}

	public bool _0024ekD(int _1, out int _1)
	{
		return _0024mLb._0024ekD(_1, out _1);
	}

	public void _0024EkD(int _1)
	{
		_0024mLb._0024EkD(_1);
	}

	public void _0024XTd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		_0024mLb._0024XTd(_1, _1, _1, _1);
	}

	public void _0024FkD(int _1)
	{
		_0024mLb._0024FkD(_1);
	}

	public BossChallengeExEntryInfo _0024gkD(int _1)
	{
		return _0024mLb._0024gkD(_1);
	}

	public BossChallengeExResultScoreInfo _0024fkD(int _1, bool _1)
	{
		return _0024mLb._0024fkD(_1, _1);
	}

	public bool _0024GkD(int _1, bool _1, bool _1, List<int> _1, out int _1)
	{
		return _0024mLb._0024GkD(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<int> _0024hkD(int _1)
	{
		return _0024mLb._0024hkD(_1);
	}

	public bool _0024iOD(int _1, out int _1, out bool _1)
	{
		return _0024MLb._0024iOD(_1, out _1, out _1);
	}

	public bool _0024IOD(CliqueChallengeEventInfo _1, out int _1)
	{
		return _0024MLb._0024IOD(_1, out _1);
	}

	public bool _0024jOD(List<CliqueChallengeEventInfo> _1, out int _1)
	{
		return _0024MLb._0024jOD(_1, out _1);
	}

	public bool _0024fOD(int _1, int _1, out int _1)
	{
		return _0024MLb._0024fOD(_1, _1, out _1);
	}

	public bool _0024FOD(List<CliqueChallengeCliqueType> _1, int _1, out int _1)
	{
		return _0024MLb._0024FOD(_1, _1, out _1);
	}

	public bool _0024gOD(out int _1)
	{
		return _0024MLb._0024gOD(out _1);
	}

	public void _0024sUd(int _1, int _1, out bool _1, out List<BagItem> _1)
	{
		_0024MLb._0024sUd(_1, _1, out _1, out _1);
	}

	public int _0024GOD(CliqueChallengeCliqueType _1, bool _1)
	{
		return _0024MLb._0024GOD(_1, _1);
	}

	public bool _0024hOD(int _1, List<int> _1, out int _1)
	{
		return _0024MLb._0024hOD(_1, _1, out _1);
	}

	public bool _0024HOD(int _1, List<int> _1, out int _1)
	{
		return _0024MLb._0024HOD(_1, _1, out _1);
	}

	public int _0024JOD(int _1)
	{
		return _0024MLb._0024JOD(_1);
	}

	public bool _0024kOD(int _1, IList<int> _1, out int _1)
	{
		return _0024MLb._0024kOD(_1, _1, out _1);
	}

	public int _0024KOD(int _1, IList<int> _1)
	{
		return _0024MLb._0024KOD(_1, _1);
	}

	public void _0024lOD()
	{
		_0024MLb._0024lOD();
	}

	public void _0024LOD(int _1)
	{
		_0024MLb._0024LOD(_1);
	}

	public ICliqueChallenge _0024mOD()
	{
		return _0024MLb._0024mOD();
	}

	public int _0024MOD()
	{
		return _0024MLb._0024MOD();
	}

	public int _0024nOD()
	{
		return _0024MLb._0024nOD();
	}

	public int _0024NOD()
	{
		return _0024MLb._0024NOD();
	}

	public int _0024oOD()
	{
		return _0024MLb._0024oOD();
	}

	public ConfigDataCliqueChallengeSMatchInfo _0024OOD()
	{
		return _0024MLb._0024OOD();
	}

	public int _0024pOD(CliqueChallengeCliqueType _1)
	{
		return _0024MLb._0024pOD(_1);
	}

	public int _0024POD(CliqueChallengeCliqueType _1, int _1)
	{
		return _0024MLb._0024POD(_1, _1);
	}

	public bool _0024qOD(int _1, int _1, int _1, out int _1)
	{
		return _0024MLb._0024qOD(_1, _1, _1, out _1);
	}

	public List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024QOD()
	{
		return _0024MLb._0024QOD();
	}

	public bool _0024rOD(int _1, int _1, out int _1)
	{
		return _0024MLb._0024rOD(_1, _1, out _1);
	}

	public int _0024ROD()
	{
		return _0024MLb._0024ROD();
	}

	public bool _0024sOD(CliqueChallengeCliqueType _1)
	{
		return _0024MLb._0024sOD(_1);
	}

	public bool _0024SOD(CliqueChallengeCliqueType _1)
	{
		return _0024MLb._0024SOD(_1);
	}

	public bool _0024rFD()
	{
		return _0024nLb._0024rFD();
	}

	public T _0024RFD<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return _0024nLb._0024RFD<T>(_1);
	}

	public IEnumerable<T> _0024sFD<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024nLb._0024sFD<T>();
	}

	public int _0024SFD()
	{
		return _0024nLb._0024SFD();
	}

	public int _0024tFD()
	{
		return _0024nLb._0024tFD();
	}

	public void _0024wFD(AbysslChallengeOpenLevelInfo _1)
	{
		_0024nLb._0024wFD(_1);
	}

	public bool _0024WFD(int _1, out int _1)
	{
		return _0024nLb._0024WFD(_1, out _1);
	}

	public bool _0024xFD(int _1, out int _1)
	{
		return _0024nLb._0024xFD(_1, out _1);
	}

	public void _0024XFD(int _1)
	{
		_0024nLb._0024XFD(_1);
	}

	public void _0024yFD(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024nLb._0024yFD(_1, _1, _1);
	}

	public bool _0024YFD(int _1, int _1, out int _1)
	{
		return _0024nLb._0024YFD(_1, _1, out _1);
	}

	public void _0024zFD(int _1, int _1)
	{
		_0024nLb._0024zFD(_1, _1);
	}

	public void _0024cgD(AbyssChallengeRoundGlobalInfo _1)
	{
		_0024nLb._0024cgD(_1);
	}

	public AbyssChallengeRoundInfo _0024CgD()
	{
		return _0024nLb._0024CgD();
	}

	public bool _0024dgD(int _1, bool _1, out int _1)
	{
		return _0024nLb._0024dgD(_1, _1, out _1);
	}

	public bool _0024DgD(int _1, int _1, int _1, out int _1)
	{
		return _0024nLb._0024DgD(_1, _1, _1, out _1);
	}

	public IEnumerable<int> _0024ggD()
	{
		return _0024nLb._0024ggD();
	}

	public int _0024egD()
	{
		return _0024nLb._0024egD();
	}

	public int _0024EgD(bool _1)
	{
		return _0024nLb._0024EgD(_1);
	}

	public bool _0024GgD(int _1, out int _1)
	{
		return _0024nLb._0024GgD(_1, out _1);
	}

	public int _0024FgD(int _1)
	{
		return _0024nLb._0024FgD(_1);
	}

	public bool _0024igD(int _1, int _1, out int _1)
	{
		return _0024nLb._0024igD(_1, _1, out _1);
	}

	public WeekDropInfo _0024hgD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		return _0024nLb._0024hgD(_1, _1);
	}

	public int _0024HgD()
	{
		return _0024nLb._0024HgD();
	}

	public IReadOnlyRaffle GetReadOnlyRaffle()
	{
		return _0024NLb.GetReadOnlyRaffle();
	}

	public Raffle GetRaffle()
	{
		return _0024NLb.GetRaffle();
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1)
	{
		return _0024NLb.GetReadOnlyPinBallSlotMachineById(_1);
	}

	public bool CanDrawFromPinBallSlotMachine(int _1, int _1, int _1, out int _1)
	{
		return _0024NLb.CanDrawFromPinBallSlotMachine(_1, _1, _1, out _1);
	}

	public bool _0024pBe(int _1, out int _1)
	{
		return _0024oLb._0024pBe(_1, out _1);
	}

	public bool _0024PBe(int _1, out int _1)
	{
		return _0024oLb._0024PBe(_1, out _1);
	}

	public bool _0024qBe(int _1, out int _1)
	{
		return _0024oLb._0024qBe(_1, out _1);
	}

	public bool _0024QBe(int _1)
	{
		return _0024oLb._0024QBe(_1);
	}

	public bool _0024rBe(int _1, List<BagItem> _1, out int _1)
	{
		return _0024oLb._0024rBe(_1, _1, out _1);
	}

	public int _0024RBe()
	{
		return _0024oLb._0024RBe();
	}

	public List<JewelryPlanInfo> _0024sBe(int _1)
	{
		return _0024OLb._0024sBe(_1);
	}

	public JewelryPlanInfo _0024SBe(int _1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024tBe(int _1, int _1)
	{
		return _0024OLb._0024tBe(_1, _1);
	}

	public bool _0024TBe(JewelryPlanInfo _1, out int _1)
	{
		return _0024OLb._0024TBe(_1, out _1);
	}

	public bool _0024uBe(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024UBe(int _1, int _1, out int _1)
	{
		return _0024OLb._0024UBe(_1, _1, out _1);
	}

	public MinBattlePowerCharJewelryInfo _0024vBe(List<InstanceBagItem> _1)
	{
		return _0024OLb._0024vBe(_1);
	}

	public InstanceBagItem _0024VBe(List<InstanceBagItem> _1)
	{
		return _0024OLb._0024VBe(_1);
	}

	public TianDiZhanJiEntryInfo _0024wBe(int _1)
	{
		return _0024pLb._0024wBe(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024WBe(int _1)
	{
		return _0024pLb._0024WBe(_1);
	}

	public IEnumerable<int> _0024xBe()
	{
		return _0024pLb._0024xBe();
	}

	public bool _0024XBe(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024pLb._0024XBe(_1, _1, _1, out _1);
	}

	public bool _0024yBe(int _1, out int _1)
	{
		return _0024pLb._0024yBe(_1, out _1);
	}

	public List<TianDiJourneyMilestoneItem> _0024YBe(DateTime _1, DateTime _1)
	{
		return _0024PLb._0024YBe(_1, _1);
	}

	public int _0024zBe(int _1)
	{
		return _0024PLb._0024zBe(_1);
	}

	public TearlessGateGridInfo _0024ZBe(Grid2D _1)
	{
		return _0024qLb._0024ZBe(_1);
	}

	public bool _0024ace(int _1, List<int> _1, out int _1)
	{
		return _0024qLb._0024ace(_1, _1, out _1);
	}

	public bool _0024Ace(out int _1)
	{
		return _0024qLb._0024Ace(out _1);
	}

	public bool _0024bce(Grid2D _1, out int _1)
	{
		return _0024qLb._0024bce(_1, out _1);
	}

	public bool _0024Bce(Grid2D _1, int _1, int _1, out int _1)
	{
		return _0024qLb._0024Bce(_1, _1, _1, out _1);
	}

	public bool _0024cce(Grid2D _1, List<int> _1, int _1, out int _1)
	{
		return _0024qLb._0024cce(_1, _1, _1, out _1);
	}

	public bool _0024Cce(out int _1)
	{
		return _0024qLb._0024Cce(out _1);
	}

	public bool _0024dce(Grid2D _1, out int _1)
	{
		return _0024qLb._0024dce(_1, out _1);
	}

	public bool _0024Dce(Grid2D _1, out int _1)
	{
		return _0024qLb._0024Dce(_1, out _1);
	}

	public HashSet<int> _0024ece()
	{
		return _0024qLb._0024ece();
	}

	public int _0024Ece()
	{
		return _0024qLb._0024Ece();
	}

	public int _0024fce()
	{
		return _0024qLb._0024fce();
	}

	public bool _0024Fce(Grid2D _1, int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		return _0024qLb._0024Fce(_1, _1, _1, out _1, out _1);
	}

	public bool _0024gce(out int _1)
	{
		return _0024qLb._0024gce(out _1);
	}

	public bool _0024Gce(out int _1)
	{
		return _0024qLb._0024Gce(out _1);
	}

	public bool _0024hce(int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		return _0024qLb._0024hce(_1, _1, out _1, out _1);
	}

	public int _0024Hce(int _1)
	{
		return _0024qLb._0024Hce(_1);
	}

	public int _0024ice()
	{
		return _0024qLb._0024ice();
	}

	public bool _0024Ice(int _1)
	{
		return _0024qLb._0024Ice(_1);
	}

	public TearlessGateMonster _0024jce(Grid2D _1)
	{
		return _0024qLb._0024jce(_1);
	}

	public bool _0024Jce(int _1, Grid2D _1, out int _1)
	{
		return _0024qLb._0024Jce(_1, _1, out _1);
	}

	public int _0024kce(int _1)
	{
		return _0024qLb._0024kce(_1);
	}

	public int _0024Kce()
	{
		return _0024qLb._0024Kce();
	}

	public List<int> _0024kQD()
	{
		return _0024QLb._0024kQD();
	}

	public bool _0024KQD(int _1)
	{
		return _0024QLb._0024KQD(_1);
	}

	public bool _0024lQD(int _1, bool _1, out int _1)
	{
		return _0024QLb._0024lQD(_1, _1, out _1);
	}

	public List<DunHuangMuralRegionInfo> _0024LQD(int _1)
	{
		return _0024QLb._0024LQD(_1);
	}

	public bool _0024mQD(int _1, List<DunHuangMuralRegionInfo> _1, out int _1)
	{
		return _0024QLb._0024mQD(_1, _1, out _1);
	}

	public bool _0024MQD(int _1, out int _1)
	{
		return _0024QLb._0024MQD(_1, out _1);
	}

	public bool _0024nQD(int _1)
	{
		return _0024QLb._0024nQD(_1);
	}

	public bool _0024auD(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024rLb._0024auD(_1, _1, _1, out _1);
	}

	public int _0024AuD()
	{
		return _0024rLb._0024AuD();
	}

	public int _0024buD()
	{
		return _0024rLb._0024buD();
	}

	public int _0024BuD(int _1)
	{
		return _0024rLb._0024BuD(_1);
	}

	public int _0024cuD()
	{
		return _0024rLb._0024cuD();
	}

	public Dictionary<int, int> _0024CuD()
	{
		return _0024rLb._0024CuD();
	}

	public bool _0024ihD(int _1, out int _1)
	{
		return _0024SLb._0024ihD(_1, out _1);
	}

	public bool _0024lce(int _1, int _1, out int _1)
	{
		return _0024tLb._0024lce(_1, _1, out _1);
	}

	public bool _0024Lce(int _1, int _1)
	{
		return _0024tLb._0024Lce(_1, _1);
	}

	public bool _0024mce(int _1, int _1, out int _1)
	{
		return _0024ULb._0024mce(_1, _1, out _1);
	}

	public bool _0024Mce(int _1)
	{
		return _0024ULb._0024Mce(_1);
	}

	public bool _0024nce(int _1, out int _1)
	{
		return _0024XLb._0024nce(_1, out _1);
	}

	public bool _0024Nce(int _1, out int _1)
	{
		return _0024XLb._0024Nce(_1, out _1);
	}

	public bool _0024oce(int _1)
	{
		return _0024XLb._0024oce(_1);
	}

	public IEnumerable<int> _0024Oce(RiftChapterDifficult _1, out int _1)
	{
		return _0024XLb._0024Oce(_1, out _1);
	}

	public DateTime _0024pce(int _1)
	{
		return _0024XLb._0024pce(_1);
	}

	public int _0024Pce(int _1)
	{
		return _0024XLb._0024Pce(_1);
	}

	public int _0024qce(int _1)
	{
		return _0024XLb._0024qce(_1);
	}

	public IEnumerable<int> _0024Qce(int _1)
	{
		return _0024XLb._0024Qce(_1);
	}

	public void _0024rce(int _1)
	{
		_0024XLb._0024rce(_1);
	}

	public bool _0024Rce(int _1, out int _1)
	{
		return _0024XLb._0024Rce(_1, out _1);
	}

	public bool _0024EFD(int _1, out int _1)
	{
		return _0024amb._0024EFD(_1, out _1);
	}

	public bool _0024fFD(int _1, int _1, out int _1)
	{
		return _0024amb._0024fFD(_1, _1, out _1);
	}

	public bool _0024FFD(int _1, out int _1)
	{
		return _0024amb._0024FFD(_1, out _1);
	}

	public bool _0024npD(int _1, out int _1)
	{
		return _0024Amb._0024npD(_1, out _1);
	}

	public bool _0024NpD(int _1, out int _1)
	{
		return _0024Amb._0024NpD(_1, out _1);
	}

	public bool _0024opD(int _1, out int _1)
	{
		return _0024Amb._0024opD(_1, out _1);
	}

	public bool _0024OpD(int _1, out int _1)
	{
		return _0024Amb._0024OpD(_1, out _1);
	}

	public bool _0024ppD(int _1, out int _1)
	{
		return _0024Amb._0024ppD(_1, out _1);
	}

	public int _0024PpD(int _1)
	{
		return _0024Amb._0024PpD(_1);
	}

	public IDictionary<int, int> _0024qpD(int _1)
	{
		return _0024Amb._0024qpD(_1);
	}

	public bool _0024QpD(int _1, out int _1)
	{
		return _0024Amb._0024QpD(_1, out _1);
	}

	public bool _0024FTD(int _1, out int _1)
	{
		return _0024bmb._0024FTD(_1, out _1);
	}

	public void _0024gTD(int _1)
	{
		_0024bmb._0024gTD(_1);
	}

	public bool _0024GTD(List<int> _1, int _1, out int _1)
	{
		return _0024bmb._0024GTD(_1, _1, out _1);
	}

	public IStaticActor _0024OtD(int _1)
	{
		return _0024bmb._0024OtD(_1);
	}

	public IEnumerable<IStaticActor> _0024ptD()
	{
		return _0024bmb._0024ptD();
	}

	public int _0024PtD()
	{
		return _0024bmb._0024PtD();
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024NtD(int _1)
	{
		return _0024bmb._0024NtD(_1);
	}

	public IEnumerable<int> _0024otD(int _1)
	{
		return _0024bmb._0024otD(_1);
	}

	public bool _0024ETD(int _1, int _1, int _1, out int _1)
	{
		return _0024bmb._0024ETD(_1, _1, _1, out _1);
	}

	public void _0024fTD(int _1, int _1, int _1)
	{
		_0024bmb._0024fTD(_1, _1, _1);
	}

	public bool _0024APD(IEnumerable<int> _1, out int _1)
	{
		return _0024Bmb._0024APD(_1, out _1);
	}

	public void _0024bPD(IEnumerable<int> _1)
	{
		_0024Bmb._0024bPD(_1);
	}

	public bool _0024BPD(int _1, out int _1)
	{
		return _0024Bmb._0024BPD(_1, out _1);
	}

	public void _0024cPD(int _1)
	{
		_0024Bmb._0024cPD(_1);
	}

	public void _0024CPD(int _1, bool _1, List<int> _1)
	{
		_0024Bmb._0024CPD(_1, _1, _1);
	}

	public IEnumerable<int> _0024dPD()
	{
		return _0024Bmb._0024dPD();
	}

	public JiuRuProEntryInfo _0024sce()
	{
		return _0024Fmb._0024sce();
	}

	public int _0024Sce()
	{
		return _0024Fmb._0024Sce();
	}

	public int _0024RkD()
	{
		return _0024Emb._0024RkD();
	}

	public List<CharSimplestInfo> _0024skD(List<int> _1)
	{
		return _0024Emb._0024skD(_1);
	}

	public List<CharInstanceInfo> _0024SkD()
	{
		return _0024Emb._0024SkD();
	}

	public bool _0024tkD(List<int> _1, out int _1)
	{
		return _0024Emb._0024tkD(_1, out _1);
	}

	public bool _0024TkD(List<int> _1, out int _1)
	{
		return _0024Emb._0024TkD(_1, out _1);
	}

	public bool _0024ukD(int _1, bool _1, out int _1)
	{
		return _0024Emb._0024ukD(_1, _1, out _1);
	}

	public BotGameGSEntryInfo _0024UkD()
	{
		return _0024Emb._0024UkD();
	}

	public void _0024vkD(BotGameSeasonRedisInfo _1)
	{
		_0024Emb._0024vkD(_1);
	}

	public BotGameSeasonRedisInfo _0024VkD()
	{
		return _0024Emb._0024VkD();
	}

	public void _0024wkD(BotGameBottedInfo _1)
	{
		_0024Emb._0024wkD(_1);
	}

	public BotGameBottedInfo _0024WkD()
	{
		return _0024Emb._0024WkD();
	}

	public bool _0024xkD(int _1, out int _1)
	{
		return _0024Emb._0024xkD(_1, out _1);
	}

	public bool _0024XkD(out int _1)
	{
		return _0024Emb._0024XkD(out _1);
	}

	public bool _0024ykD(int _1, out int _1)
	{
		return _0024Emb._0024ykD(_1, out _1);
	}

	public bool _0024YkD(int _1, out int _1)
	{
		return _0024Emb._0024YkD(_1, out _1);
	}

	public bool _0024zkD(out int _1)
	{
		return _0024Emb._0024zkD(out _1);
	}

	public void _0024ZkD(BotGameAidLogInfo _1)
	{
		_0024Emb._0024ZkD(_1);
	}

	public List<BotGameAidLogInfo> _0024aKD()
	{
		return _0024Emb._0024aKD();
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024clD()
	{
		return _0024emb._0024clD();
	}

	public CTriditionalStyleEntryInfo _0024ClD(int _1)
	{
		return _0024emb._0024ClD(_1);
	}

	public bool _0024dlD(int _1, int _1, int _1, out int _1)
	{
		return _0024emb._0024dlD(_1, _1, _1, out _1);
	}

	public int _0024DlD()
	{
		return _0024plb._0024IJd(0);
	}

	public int _0024elD()
	{
		return _0024plb._0024IJd(1);
	}

	public bool _0024iLD(int _1, List<int> _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024gmb._0024iLD(_1, _1, _1, out _1);
	}

	public bool _0024ILD(int _1, out int _1)
	{
		return _0024gmb._0024ILD(_1, out _1);
	}

	public List<ConfigDataCelebrifyStoryOriginInfo> _0024JLD(int _1)
	{
		return _0024gmb._0024JLD(_1);
	}

	public int _0024kLD(int _1)
	{
		return _0024gmb._0024kLD(_1);
	}

	public int _0024KLD()
	{
		return _0024gmb._0024KLD();
	}

	public CelebrityStoryEntryInfo _0024lLD()
	{
		return _0024gmb._0024lLD();
	}

	public bool _0024ePD()
	{
		return _0024TLb._0024ePD();
	}

	public IStaticActor _0024EPD(int _1)
	{
		return _0024TLb._0024EPD(_1);
	}

	public IEnumerable<IStaticActor> _0024fPD()
	{
		return _0024TLb._0024fPD();
	}

	public bool _0024FPD(out int _1)
	{
		return _0024TLb._0024FPD(out _1);
	}

	public bool _0024gPD(out int _1)
	{
		return _0024TLb._0024gPD(out _1);
	}

	public bool _0024GPD(int _1, int _1, bool _1, out int _1)
	{
		return _0024TLb._0024GPD(_1, _1, _1, out _1);
	}

	public bool _0024hPD(int _1, int _1, bool _1, out int _1)
	{
		return _0024TLb._0024hPD(_1, _1, _1, out _1);
	}

	public bool _0024HPD(int _1, long _1, out int _1)
	{
		return _0024TLb._0024HPD(_1, _1, out _1);
	}

	public bool _0024iPD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024TLb._0024iPD(_1, _1, out _1);
	}

	public bool _0024IPD(int _1, long _1, int _1, out int _1)
	{
		return _0024TLb._0024IPD(_1, _1, _1, out _1);
	}

	public bool _0024jPD(int _1, long _1, out int _1)
	{
		return _0024TLb._0024jPD(_1, _1, out _1);
	}

	public bool _0024pQD(int _1, bool _1, out int _1)
	{
		return _0024ZLb._0024pQD(_1, _1, out _1);
	}

	public bool _0024PQD(int _1, out int _1)
	{
		return _0024ZLb._0024PQD(_1, out _1);
	}

	public bool _0024YRD(EquipSeparatorType _1, out int _1)
	{
		return _0024WLb._0024YRD(_1, out _1);
	}

	public bool _0024zRD(EquipSeparatorType _1, out int _1)
	{
		return _0024WLb._0024zRD(_1, out _1);
	}

	public bool _0024ZRD(EquipSeparatorType _1, out int _1)
	{
		return _0024WLb._0024ZRD(_1, out _1);
	}

	public bool _0024asD(EquipSeparatorType _1, int _1, out int _1)
	{
		return _0024WLb._0024asD(_1, _1, out _1);
	}

	public bool _0024AsD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024WLb._0024AsD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024bsD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1)
	{
		return _0024WLb._0024bsD(_1, _1, out _1, out _1, out _1, out _1);
	}

	public bool _0024BsD(EquipSeparatorType _1, int _1)
	{
		return _0024WLb._0024BsD(_1, _1);
	}

	public bool _0024csD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1)
	{
		return _0024WLb._0024csD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024CsD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		return _0024WLb._0024CsD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024dsD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024WLb._0024dsD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024DsD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024WLb._0024DsD(_1, _1, _1, out _1);
	}

	public bool _0024esD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024WLb._0024esD(_1, _1, _1, out _1);
	}

	public bool _0024EsD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024WLb._0024EsD(_1, _1, _1, out _1);
	}

	public bool _0024fsD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1)
	{
		return _0024WLb._0024fsD(_1, _1, _1, ref _1, _1, out _1);
	}

	public int _0024FsD(EquipSeparatorType _1, int _1)
	{
		return _0024WLb._0024FsD(_1, _1);
	}

	public InstanceBagItem _0024gsD(EquipSeparatorType _1, List<InstanceBagItem> _1)
	{
		return _0024WLb._0024gsD(_1, _1);
	}

	public IStaticActor _0024GsD(EquipSeparatorType _1, int _1)
	{
		return _0024WLb._0024GsD(_1, _1);
	}

	public List<int> _0024hsD(EquipSeparatorType _1)
	{
		return _0024WLb._0024hsD(_1);
	}

	public bool _0024GSD(IFaBaoActor _1, FaBaoCondInfo _1, out int _1)
	{
		return _0024RLb._0024GSD(_1, _1, out _1);
	}

	public bool _0024hSD(IFaBaoActor _1, List<FaBaoCondInfo> _1, out int _1)
	{
		return _0024RLb._0024hSD(_1, _1, out _1);
	}

	public bool _0024vsD(out int _1)
	{
		return _0024RLb._0024vsD(out _1);
	}

	public bool _0024VsD(out int _1)
	{
		return _0024RLb._0024VsD(out _1);
	}

	public IEnumerable<IFaBaoActor> _0024wsD()
	{
		return _0024RLb._0024wsD();
	}

	public IFaBaoActor _0024WsD(int _1)
	{
		return _0024RLb._0024WsD(_1);
	}

	public bool _0024xsD(int _1, out int _1)
	{
		return _0024RLb._0024xsD(_1, out _1);
	}

	public bool _0024XsD(int _1, int _1, out int _1)
	{
		return _0024RLb._0024XsD(_1, _1, out _1);
	}

	public bool _0024ysD(int _1, out int _1)
	{
		return _0024RLb._0024ysD(_1, out _1);
	}

	public bool _0024YsD(int _1, int _1, out int _1)
	{
		return _0024RLb._0024YsD(_1, _1, out _1);
	}

	public bool _0024zsD(int _1, int _1, out int _1)
	{
		return _0024RLb._0024zsD(_1, _1, out _1);
	}

	public bool _0024ZsD(int _1, int _1, int _1, out int _1)
	{
		return _0024RLb._0024ZsD(_1, _1, _1, out _1);
	}

	public int _0024aSD()
	{
		return _0024RLb._0024aSD();
	}

	public bool _0024ASD(int _1)
	{
		return _0024RLb._0024ASD(_1);
	}

	public bool _0024bSD(int _1, int _1, int _1, out int _1)
	{
		return _0024RLb._0024bSD(_1, _1, _1, out _1);
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024BSD()
	{
		return _0024RLb._0024BSD();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024cSD(FaBaoLinbaoType _1)
	{
		return _0024RLb._0024cSD(_1);
	}

	public IFaBaoActor _0024CSD(int _1)
	{
		return _0024RLb._0024CSD(_1);
	}

	public Dictionary<int, IFaBaoActor> _0024dSD()
	{
		return _0024RLb._0024dSD();
	}

	public int _0024eSD(int _1)
	{
		return _0024RLb._0024eSD(_1);
	}

	public bool _0024DSD(int _1)
	{
		return _0024RLb._0024DSD(_1);
	}

	public bool _0024ESD(int _1)
	{
		return _0024RLb._0024ESD(_1);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024fSD()
	{
		return _0024RLb._0024fSD();
	}

	public bool _0024FSD(int _1, out int _1)
	{
		return _0024RLb._0024FSD(_1, out _1);
	}

	public bool _0024gSD(Dictionary<int, int> _1, out int _1)
	{
		return _0024RLb._0024gSD(_1, out _1);
	}

	public bool _0024rSD(int _1, int _1, out int _1)
	{
		return _0024zLb._0024rSD(_1, _1, out _1);
	}

	public void _0024RSD(int _1, int _1)
	{
		_0024zLb._0024RSD(_1, _1);
	}

	public void _0024sSD(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024zLb._0024sSD(_1, _1, _1, _1);
	}

	public int _0024SSD(int _1)
	{
		return _0024zLb._0024SSD(_1);
	}

	public FaBaoChallengeDifficultyInfo _0024tSD(int _1)
	{
		return _0024zLb._0024tSD(_1);
	}

	public ConfigDataFengShenEntryInfo _0024ItD()
	{
		return _0024bmb._0024ItD();
	}

	public bool _0024jtD(int _1, int _1, out int _1)
	{
		return _0024bmb._0024jtD(_1, _1, out _1);
	}

	public bool _0024JtD(out int _1)
	{
		return _0024bmb._0024JtD(out _1);
	}

	public bool _0024ktD(int _1, out int _1)
	{
		return _0024bmb._0024ktD(_1, out _1);
	}

	public bool _0024KtD(int _1, int _1, bool _1, out int _1)
	{
		return _0024bmb._0024KtD(_1, _1, _1, out _1);
	}

	public bool _0024ltD(int _1, int _1, bool _1, out int _1)
	{
		return _0024bmb._0024ltD(_1, _1, _1, out _1);
	}

	public bool _0024LtD(int _1, out int _1)
	{
		return _0024bmb._0024LtD(_1, out _1);
	}

	public bool _0024mtD(out int _1)
	{
		return _0024bmb._0024mtD(out _1);
	}

	public bool _0024MtD(List<int> _1, out int _1)
	{
		return _0024bmb._0024MtD(_1, out _1);
	}

	public bool _0024ntD(out int _1)
	{
		return _0024bmb._0024ntD(out _1);
	}

	public ConfigDataGDTribulationEntryInfo _0024eUD()
	{
		return _0024dmb._0024eUD();
	}

	public bool _0024gUD(int _1, int _1, int _1, out int _1)
	{
		return _0024dmb._0024gUD(_1, _1, _1, out _1);
	}

	public bool _0024GUD(int _1, int _1, int _1, out int _1)
	{
		return _0024dmb._0024GUD(_1, _1, _1, out _1);
	}

	public bool _0024hUD(int _1, int _1, int _1, out int _1)
	{
		return _0024dmb._0024hUD(_1, _1, _1, out _1);
	}

	public bool _0024HUD(int _1, int _1, out int _1)
	{
		return _0024dmb._0024HUD(_1, _1, out _1);
	}

	public bool _0024iUD(int _1, int _1, out int _1)
	{
		return _0024dmb._0024iUD(_1, _1, out _1);
	}

	public bool _0024IUD(int _1, int _1, int _1, out int _1)
	{
		return _0024dmb._0024IUD(_1, _1, _1, out _1);
	}

	public IStaticActor _0024jUD(int _1, int _1)
	{
		return _0024dmb._0024jUD(_1, _1);
	}

	public bool _0024EUD(int _1, int _1, out int _1)
	{
		return _0024dmb._0024EUD(_1, _1, out _1);
	}

	public bool _0024fUD(int _1, int _1)
	{
		return _0024dmb._0024fUD(_1, _1);
	}

	public bool _0024JUD(int _1, int _1, out int _1)
	{
		return _0024dmb._0024JUD(_1, _1, out _1);
	}

	public bool _0024kUD(int _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024dmb._0024kUD(_1, _1, _1, _1, out _1);
	}

	public bool _0024KUD(int _1, int _1, int _1, bool _1, out List<int> _1, out int _1)
	{
		return _0024dmb._0024KUD(_1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024lUD(int _1, int _1, out List<int> _1, out int _1)
	{
		return _0024dmb._0024lUD(_1, _1, out _1, out _1);
	}

	public bool _0024LUD(int _1, int _1, out int _1)
	{
		return _0024dmb._0024LUD(_1, _1, out _1);
	}

	public bool _0024FUD(int _1)
	{
		return _0024dmb._0024FUD(_1);
	}

	public ConfigDataHotSpringGameInfo _0024tce()
	{
		return _0024cmb._0024tce();
	}

	public bool _0024Tce(int _1, out int _1)
	{
		return _0024cmb._0024Tce(_1, out _1);
	}

	public bool _0024uce(int _1, int _1, HotSpringGameStatisticInfo _1, out int _1)
	{
		return _0024cmb._0024uce(_1, _1, _1, out _1);
	}

	public bool _0024Uce(out int _1)
	{
		return _0024cmb._0024Uce(out _1);
	}

	public bool _0024vce(int _1, int _1, out int _1)
	{
		return _0024cmb._0024vce(_1, _1, out _1);
	}

	public bool _0024Vce(out int _1)
	{
		return _0024cmb._0024Vce(out _1);
	}

	public int _0024wce(int _1)
	{
		return _0024cmb._0024wce(_1);
	}

	public int _0024Wce(int _1)
	{
		return _0024cmb._0024Wce(_1);
	}

	public int _0024xce(int _1)
	{
		return _0024wce(_1);
	}

	public int _0024Xce(int _1, int _1, int _1)
	{
		return _0024Dmb._0024yke(_1, _1, _1);
	}

	public bool _0024yce(int _1, int _1, int _1, int _1)
	{
		return _0024emb._0024ElD(_1, _1, _1, _1);
	}

	public int _0024Yce(int _1, int _1)
	{
		return _0024emb._0024flD(_1, _1);
	}

	public bool _0024zce(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024emb._0024ClD(_1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return false;
		}
		if (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(_1, out var value))
		{
			return false;
		}
		return value.FirstPass;
	}

	public int _0024Zce(int _1, bool _1)
	{
		return _0024qlb._0024pke(_1, _1);
	}

	public ConfigDataJiuRuProEntryInfo _0024aCe()
	{
		return _0024Fmb._0024aCe();
	}

	public bool _0024ACe(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024Fmb._0024ACe(_1, _1, _1, out _1);
	}

	public bool _0024bCe(int _1, out int _1)
	{
		return _0024yLb._0024bCe(_1, out _1);
	}

	public bool _0024BCe(int _1, out int _1)
	{
		return _0024yLb._0024BCe(_1, out _1);
	}

	public bool _0024cCe(out int _1)
	{
		return _0024yLb._0024cCe(out _1);
	}

	public bool _0024jCe()
	{
		return _0024hmb._0024jCe();
	}

	public bool _0024JCe()
	{
		return _0024hmb._0024JCe();
	}

	public void _0024kCe(out List<ItemInfo> _1, out int _1, out int _1)
	{
		_0024hmb._0024kCe(out _1, out _1, out _1);
	}

	public bool _0024KCe(GameFunctionType _1, out int _1)
	{
		return _0024hmb._0024KCe(_1, out _1);
	}

	public bool _0024lCe(out int _1)
	{
		return _0024hmb._0024lCe(out _1);
	}

	public bool _0024LCe()
	{
		return _0024qlb._0024LCe();
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024mCe()
	{
		return _0024qlb._0024mCe();
	}

	public GSPVPLobbyInfo _0024MCe()
	{
		return _0024qlb._0024MCe();
	}

	public bool _0024nCe(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return _0024qlb._0024nCe(_1, _1, _1, out _1);
	}

	public List<CharInstanceInfo> _0024NCe(PVPLobbyBattleModeType _1)
	{
		return _0024qlb._0024NCe(_1);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024oCe(PVPLobbyBattleModeType _1)
	{
		return _0024qlb._0024oCe(_1);
	}

	public void _0024OCe(PVPLobbyRoomBaseInfo _1)
	{
		_0024qlb._0024OCe(_1);
	}

	public void _0024pCe(PVPLobbyRoomBaseInfo _1)
	{
		_0024qlb._0024pCe(_1);
	}

	public bool _0024PCe(PVPLobbyRoomUpdateState _1)
	{
		return _0024qlb._0024PCe(_1);
	}

	public bool _0024qCe(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024qCe(_1, _1, out _1, out _1);
	}

	public bool _0024QCe(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024QCe(_1, _1, out _1, out _1);
	}

	public bool _0024rCe(int _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024rCe(_1, out _1, out _1);
	}

	public bool _0024RCe(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024RCe(_1, _1, out _1, out _1);
	}

	public bool _0024sCe(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024sCe(_1, _1, out _1, out _1);
	}

	public bool _0024SCe(List<int> _1, List<int> _1, out int _1)
	{
		return _0024qlb._0024SCe(_1, _1, out _1);
	}

	public void _0024tCe(PVPLobbyBattleReportInfo _1)
	{
		_0024qlb._0024tCe(_1);
	}

	public int _0024TCe()
	{
		return _0024qlb._0024TCe();
	}

	public List<PVPLobbyBattleReportInfo> _0024uCe()
	{
		return _0024qlb._0024uCe();
	}

	public bool _0024UCe(out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024qlb._0024UCe(out _1, out _1);
	}

	public bool _0024vCe()
	{
		return _0024Hmb._0024vCe();
	}

	public RedPointCharSetUpInfo _0024VCe()
	{
		return _0024Hmb._0024VCe();
	}

	public bool _0024wCe(int _1, out bool _1, out bool _1, out Dictionary<int, bool> _1)
	{
		return _0024Hmb._0024wCe(_1, out _1, out _1, out _1);
	}

	public bool _0024WCe(RedPointCharSetUpInfo _1, out int _1)
	{
		return _0024Hmb._0024WCe(_1, out _1);
	}

	public void _0024xCe(RedPointCharSetUpInfo _1)
	{
		_0024Hmb._0024xCe(_1);
	}

	public RelicBattleEntryInfo _0024XCe(int _1)
	{
		return _0024Dmb._0024XCe(_1);
	}

	public ConfigDataRelicBattleEntryInfo _0024yCe()
	{
		return _0024Dmb._0024yCe();
	}

	public bool _0024YCe(int _1, int _1, out int _1)
	{
		return _0024Dmb._0024YCe(_1, _1, out _1);
	}

	public bool _0024zCe(int _1, int _1, out int _1)
	{
		return _0024Dmb._0024zCe(_1, _1, out _1);
	}

	public void _0024ZCe(List<RelicBattleEntryRankInfo> _1)
	{
		_0024Dmb._0024ZCe(_1);
	}

	public ConfigDataWishJewelryOperationalInfo _0024ade(int _1)
	{
		return _0024Cmb._0024ade(_1);
	}

	public bool _0024Ade(int _1, int _1)
	{
		return _0024Cmb._0024Ade(_1, _1);
	}

	public bool _0024bde(int _1)
	{
		return _0024Cmb._0024bde(_1);
	}

	public WishJewelryPoolInfo _0024Bde(int _1)
	{
		return _0024Cmb._0024Bde(_1);
	}

	public bool _0024cde(int _1, int _1, bool _1, out int _1)
	{
		return _0024Cmb._0024cde(_1, _1, _1, out _1);
	}

	public bool _0024Cde(int _1, int _1, int _1, out int _1)
	{
		return _0024Cmb._0024Cde(_1, _1, _1, out _1);
	}

	public int _0024dde()
	{
		return _0024uLb._0024dde();
	}

	public int _0024Dde(int _1)
	{
		return _0024uLb._0024Dde(_1);
	}

	public SBSectHuanShouSnapshotInfo _0024ede(int _1)
	{
		return _0024uLb._0024ede(_1);
	}

	public bool _0024Ede(int _1, out int _1)
	{
		return _0024uLb._0024Ede(_1, out _1);
	}

	public bool _0024fde(int _1)
	{
		return _0024uLb._0024fde(_1);
	}

	public bool _0024Fde(int _1, out int _1)
	{
		return _0024uLb._0024Fde(_1, out _1);
	}

	public void _0024gde(int _1)
	{
		_0024uLb._0024gde(_1);
	}

	public bool _0024Gde(int _1, out int _1)
	{
		return _0024uLb._0024Gde(_1, out _1);
	}

	public void _0024hde(int _1)
	{
		_0024uLb._0024hde(_1);
	}

	public int _0024Hde(int _1)
	{
		return _0024uLb._0024Hde(_1);
	}

	public int _0024ide(int _1)
	{
		return _0024uLb._0024ide(_1);
	}

	public SBSectOrganSurgeryState _0024Ide(int _1)
	{
		return _0024uLb._0024Ide(_1);
	}

	public SBSectOrganInfo _0024jde(int _1)
	{
		return _0024uLb._0024jde(_1);
	}

	public int _0024Jde(Predicate<SBSectOrganInfo> _1)
	{
		IEnumerable<SBSectOrganInfo> enumerable = _0024uLb._0024HLe();
		if (_1 == null)
		{
			return enumerable.Count();
		}
		int num = 0;
		foreach (SBSectOrganInfo item in enumerable)
		{
			if (_1(item))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024kde(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		return _0024uLb._0024eLe(_1);
	}

	int IGamePlayerEnvBase._0024bGe(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kde
		return this._0024kde(_1);
	}

	private int _0024Kde()
	{
		return _0024uLb._0024ELe();
	}

	int IGamePlayerEnvBase._0024BGe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Kde
		return this._0024Kde();
	}

	public int _0024lde(int _1, Predicate<SBSectDefenceOrganInfo> _1)
	{
		return _0024uLb._0024iLe(_1, _1);
	}

	public int _0024Lde()
	{
		Dictionary<int, int>  = new Dictionary<int, int>();
		_0024kDe(ref );
		return .Count;
	}

	public int _0024mde()
	{
		Dictionary<int, int>  = new Dictionary<int, int>();
		_0024jDe(ref );
		return .Count;
	}

	public void _0024Mde(SBSectChallengeReportInfo _1)
	{
		_0024uLb._0024Mde(_1);
	}

	public bool _0024nde(ulong _1, ulong _1, int _1, out int _1)
	{
		return _0024uLb._0024nde(_1, _1, _1, out _1);
	}

	public bool _0024Nde(ulong _1, ulong _1, out SBSectChallengeReportInfo _1, out SBSectChallengeReportCityInfo _1)
	{
		return _0024uLb._0024Nde(_1, _1, out _1, out _1);
	}

	public void _0024ode(ulong _1, ulong _1)
	{
		_0024uLb._0024ode(_1, _1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024Ode()
	{
		return _0024uLb._0024Ode();
	}

	public int _0024pde()
	{
		return _0024uLb._0024pde();
	}

	public SBSectHuanShouCrystalInstance _0024Pde(long _1)
	{
		return _0024uLb._0024Pde(_1);
	}

	public bool _0024qde(int _1)
	{
		return _0024uLb._0024qde(_1);
	}

	public bool _0024Qde(int _1)
	{
		return _0024uLb._0024Qde(_1);
	}

	public bool _0024rde(long _1, List<ItemInfo> _1, out int _1)
	{
		return _0024uLb._0024rde(_1, _1, out _1);
	}

	public bool _0024Rde(long _1, out int _1)
	{
		return _0024uLb._0024Rde(_1, out _1);
	}

	public bool _0024sde(long _1, int _1, out int _1)
	{
		return _0024uLb._0024sde(_1, _1, out _1);
	}

	public bool _0024Sde(long _1, out int _1)
	{
		return _0024uLb._0024Sde(_1, out _1);
	}

	public bool _0024tde(int _1, out int _1)
	{
		return _0024uLb._0024tde(_1, out _1);
	}

	public bool _0024Tde(long _1, out int _1)
	{
		return _0024uLb._0024Tde(_1, out _1);
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024ude()
	{
		return _0024uLb._0024ude();
	}

	public List<SBSectHuanShouPrefabInstance> _0024Ude()
	{
		return _0024uLb._0024Ude();
	}

	public List<KeyValuePair<int, int>> _0024vde(int _1)
	{
		return _0024uLb._0024vde(_1);
	}

	public bool _0024Vde(int _1, out int _1)
	{
		return _0024uLb._0024Vde(_1, out _1);
	}

	public bool _0024wde(int _1, out int _1)
	{
		return _0024uLb._0024wde(_1, out _1);
	}

	public bool _0024Wde(int _1)
	{
		return _0024uLb._0024Wde(_1);
	}

	public bool _0024xde(int _1)
	{
		return _0024uLb._0024xde(_1);
	}

	public bool _0024Xde()
	{
		return _0024uLb._0024Xde();
	}

	public IStaticActor _0024yde(int _1)
	{
		return _0024uLb._0024yde(_1);
	}

	public IEnumerable<IStaticActor> _0024Yde()
	{
		return _0024uLb._0024Yde();
	}

	public bool _0024zde(out int _1)
	{
		return _0024uLb._0024zde(out _1);
	}

	public bool _0024Zde(out int _1)
	{
		return _0024uLb._0024Zde(out _1);
	}

	public bool _0024aDe(out int _1)
	{
		return _0024uLb._0024aDe(out _1);
	}

	public bool _0024ADe(out int _1)
	{
		return _0024uLb._0024ADe(out _1);
	}

	public bool _0024bDe(out int _1)
	{
		return _0024uLb._0024bDe(out _1);
	}

	public bool _0024BDe(int _1, out int _1)
	{
		return _0024uLb._0024BDe(_1, out _1);
	}

	public bool _0024cDe(int _1, out int _1)
	{
		return _0024uLb._0024cDe(_1, out _1);
	}

	public bool _0024CDe(out int _1)
	{
		return _0024uLb._0024CDe(out _1);
	}

	public bool _0024dDe(Dictionary<int, int> _1, out int _1)
	{
		return _0024uLb._0024dDe(_1, out _1);
	}

	public bool _0024DDe(int _1, int _1, out int _1)
	{
		return _0024uLb._0024DDe(_1, _1, out _1);
	}

	public bool _0024eDe(int _1, int _1, bool _1, out int _1)
	{
		return _0024uLb._0024eDe(_1, _1, _1, out _1);
	}

	public bool _0024EDe(int _1, int _1, bool _1, out int _1)
	{
		return _0024uLb._0024EDe(_1, _1, _1, out _1);
	}

	public bool _0024fDe(int _1, long _1, out int _1)
	{
		return _0024uLb._0024fDe(_1, _1, out _1);
	}

	public bool _0024FDe(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024uLb._0024FDe(_1, _1, out _1);
	}

	public bool _0024gDe(int _1, long _1, int _1, out int _1)
	{
		return _0024uLb._0024gDe(_1, _1, _1, out _1);
	}

	public bool _0024GDe(int _1, long _1, out int _1)
	{
		return _0024uLb._0024GDe(_1, _1, out _1);
	}

	public int _0024hDe()
	{
		return _0024uLb._0024hDe();
	}

	public IEnumerable<int> _0024HDe()
	{
		return _0024uLb._0024HDe();
	}

	public int _0024iDe()
	{
		return _0024uLb._0024iDe();
	}

	public IEnumerable<int> _0024IDe()
	{
		return _0024uLb._0024IDe();
	}

	public bool _0024jDe(ref Dictionary<int, int> _1)
	{
		return _0024uLb._0024jDe(ref _1);
	}

	public bool _0024JDe(int _1)
	{
		return _0024uLb._0024JDe(_1);
	}

	public bool _0024kDe(ref Dictionary<int, int> _1)
	{
		return _0024uLb._0024kDe(ref _1);
	}

	public bool _0024KDe()
	{
		return _0024uLb._0024KDe();
	}

	public SBSectCustomizedActorInfo _0024lDe()
	{
		return _0024uLb._0024lDe();
	}

	public bool _0024LDe(IStaticActor _1, out int _1)
	{
		return _0024uLb._0024LDe(_1, out _1);
	}

	public SBSectCustomizedActorInfo _0024mDe(List<IStaticActor> _1)
	{
		return _0024uLb._0024mDe(_1);
	}

	public virtual bool _0024MDe()
	{
		return _0024uLb._0024MDe();
	}

	public bool _0024nDe()
	{
		return _0024uLb._0024nDe();
	}

	public virtual bool _0024NDe()
	{
		return _0024uLb._0024NDe();
	}

	public virtual bool _0024oDe()
	{
		return _0024uLb._0024oDe();
	}

	public virtual bool _0024ODe()
	{
		return _0024uLb._0024ODe();
	}

	public bool _0024pDe()
	{
		return _0024uLb._0024pDe();
	}

	public int _0024PDe()
	{
		return _0024uLb._0024PDe();
	}

	public int _0024qDe()
	{
		return _0024uLb._0024qDe();
	}

	public int _0024QDe()
	{
		return _0024uLb._0024QDe();
	}

	public bool _0024rDe(out int _1, out bool _1)
	{
		return _0024uLb._0024rDe(out _1, out _1);
	}

	public bool _0024RDe(ulong _1, out int _1)
	{
		return _0024uLb._0024RDe(_1, out _1);
	}

	public bool _0024sDe(ulong _1, out int _1, out SBSectChallengeReportInfo _1)
	{
		return _0024uLb._0024sDe(_1, out _1, out _1);
	}

	public bool _0024SDe()
	{
		return _0024uLb._0024SDe();
	}

	public DateTime _0024tDe()
	{
		return _0024uLb._0024tDe();
	}

	public int _0024TDe()
	{
		return _0024uLb._0024TDe();
	}

	public bool _0024uDe(out int _1)
	{
		return _0024uLb._0024uDe(out _1);
	}

	public int _0024UDe()
	{
		return _0024uLb._0024UDe();
	}

	public int _0024vDe()
	{
		return _0024uLb._0024vDe();
	}

	public int _0024VDe()
	{
		return _0024uLb._0024VDe();
	}

	public void _0024wDe(out int _1, out int _1)
	{
		_0024uLb._0024wDe(out _1, out _1);
	}

	public int _0024WDe()
	{
		return _0024uLb._0024WDe();
	}

	public int _0024xDe()
	{
		return _0024uLb._0024xDe();
	}

	public int _0024XDe(int _1)
	{
		return _0024uLb._0024XDe(_1);
	}

	public bool _0024yDe(out int _1)
	{
		return _0024uLb._0024yDe(out _1);
	}

	public int _0024YDe(int _1)
	{
		return _0024uLb._0024YDe(_1);
	}

	public bool _0024zDe(SBSectCityDefenceSimpleInfo _1, out int _1)
	{
		return _0024uLb._0024zDe(_1, out _1);
	}

	public SBSectChallengeInfo _0024ZDe()
	{
		return _0024uLb._0024ZDe();
	}

	public bool _0024aee(int _1, out int _1)
	{
		return _0024uLb._0024aee(_1, out _1);
	}

	public bool _0024Aee(out int _1)
	{
		return _0024uLb._0024Aee(out _1);
	}

	public bool _0024bee(int _1, out int _1)
	{
		return _0024uLb._0024bee(_1, out _1);
	}

	public bool _0024Bee(int _1, out int _1)
	{
		return _0024uLb._0024Bee(_1, out _1);
	}

	public bool _0024cee(int _1, out int _1)
	{
		return _0024imb._0024cee(_1, out _1);
	}

	public bool _0024Cee(int _1, int _1, List<int> _1, bool _1, out int _1)
	{
		return _0024imb._0024Cee(_1, _1, _1, _1, out _1);
	}

	public bool _0024dee(int _1, out int _1)
	{
		return _0024imb._0024dee(_1, out _1);
	}

	public bool _0024Dee(int _1, int _1, out int _1)
	{
		return _0024imb._0024Dee(_1, _1, out _1);
	}

	public bool _0024eee(int _1, int _1, out int _1)
	{
		return _0024imb._0024eee(_1, _1, out _1);
	}

	public SimulationGameInfo _0024Eee(int _1)
	{
		return _0024imb._0024Eee(_1);
	}

	public IEnumerable<int> _0024fee(int _1)
	{
		return _0024imb._0024fee(_1);
	}

	public IEnumerable<int> _0024Fee(int _1)
	{
		return _0024imb._0024Fee(_1);
	}

	public IEnumerable<int> _0024gee(int _1)
	{
		return _0024imb._0024gee(_1);
	}

	public IEnumerable<int> _0024Gee(int _1, int _1)
	{
		return _0024imb._0024Gee(_1, _1);
	}

	public bool _0024hee(SimulationGameInfo _1, List<SGUnLockCond> _1, List<int> _1)
	{
		return _0024imb._0024hee(_1, _1, _1);
	}

	public bool _0024Hee(SimulationGameInfo _1, SGUnLockCond _1, List<int> _1)
	{
		return _0024imb._0024Hee(_1, _1, _1);
	}

	public bool _0024iee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1)
	{
		return _0024imb._0024iee(_1, _1);
	}

	public bool _0024Iee(List<int> _1, SGShowCond _1)
	{
		return _0024imb._0024Iee(_1, _1);
	}

	public int _0024jee(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1, ConfigDataSimulationGameFameInfo _1)
	{
		return _0024imb._0024jee(_1, _1, _1);
	}

	public int _0024Jee(SimulationGameInfo _1, out List<int> _1)
	{
		return _0024imb._0024Jee(_1, out _1);
	}

	public int _0024kee()
	{
		int num = _0024imb._0024WMe();
		int num2 = _0024imb._0024xMe(num);
		if (num2 <= 0)
		{
			return 0;
		}
		return num2 - 1;
	}

	public int _0024Kee()
	{
		int num = _0024imb._0024WMe();
		return _0024imb._0024XMe(num);
	}

	public int _0024lee()
	{
		int num = _0024imb._0024WMe();
		return _0024imb._0024yMe(num);
	}

	public int _0024Lee()
	{
		int num = _0024imb._0024WMe();
		return _0024imb._0024YMe(num);
	}

	public bool _0024mee(int _1, out int _1)
	{
		return _0024jmb._0024mee(_1, out _1);
	}

	public bool _0024Mee(int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024jmb._0024Mee(_1, _1, out _1);
	}

	public bool _0024nee(int _1, int _1, out int _1)
	{
		return _0024jmb._0024nee(_1, _1, out _1);
	}

	public bool _0024Nee(int _1, int _1, out int _1)
	{
		return _0024jmb._0024Nee(_1, _1, out _1);
	}

	public bool _0024oee(int _1, int _1, out int _1)
	{
		return _0024jmb._0024oee(_1, _1, out _1);
	}

	public ConfigDataSixXuanXuEntryInfo _0024Oee(int _1)
	{
		return _0024jmb._0024Oee(_1);
	}

	public bool _0024pee(int _1, SixXuanXuCondition _1)
	{
		return _0024jmb._0024pee(_1, _1);
	}

	public bool _0024Pee(int _1, IEnumerable<SixXuanXuCondition> _1)
	{
		return _0024jmb._0024Pee(_1, _1);
	}

	public SixXuanXuEntryInfo _0024qee(int _1)
	{
		return _0024jmb._0024qee(_1);
	}

	public void _0024Qee(int _1)
	{
		_0024jmb._0024Qee(_1);
	}

	public void _0024ree(int _1, int _1)
	{
		_0024jmb._0024ree(_1, _1);
	}

	public bool _0024Ree(int _1, int _1)
	{
		return _0024jmb._0024qee(_1)?.CompletedLevelIds.Contains(_1) ?? false;
	}

	public bool _0024see(out int _1)
	{
		return _0024vLb._0024see(out _1);
	}

	public bool _0024See(out int _1)
	{
		return _0024vLb._0024See(out _1);
	}

	public bool _0024tee(out int _1)
	{
		return _0024vLb._0024tee(out _1);
	}

	public bool _0024Tee(out int _1)
	{
		return _0024vLb._0024Tee(out _1);
	}

	public bool _0024uee(out int _1)
	{
		return _0024vLb._0024uee(out _1);
	}

	public SouShenTimeInfo _0024Uee()
	{
		return _0024vLb._0024Uee();
	}

	public SouShenGuildHallInfo _0024vee()
	{
		return _0024vLb._0024vee();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024Vee(int _1)
	{
		return _0024vLb._0024Vee(_1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024wee()
	{
		return _0024vLb._0024wee();
	}

	public bool _0024Wee(out int _1)
	{
		return _0024vLb._0024Wee(out _1);
	}

	public bool _0024xee(int _1, int _1, out int _1)
	{
		return _0024vLb._0024xee(_1, _1, out _1);
	}

	public bool _0024Xee(bool _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024vLb._0024Xee(_1, _1, _1, _1, out _1);
	}

	public bool _0024yee(int _1, string _1, out int _1)
	{
		return _0024vLb._0024yee(_1, _1, out _1);
	}

	public bool _0024Yee(int _1, out int _1)
	{
		return _0024vLb._0024Yee(_1, out _1);
	}

	public bool _0024zee(List<int> _1, out int _1)
	{
		return _0024vLb._0024zee(_1, out _1);
	}

	public bool _0024Zee(int _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024vLb._0024Zee(_1, _1, _1, _1, _1, out _1);
	}

	public SouShenCardGroupInfo _0024aEe(int _1)
	{
		return _0024vLb._0024aEe(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024AEe()
	{
		return _0024vLb._0024AEe();
	}

	public int _0024bEe(SouShenDayPeriod _1)
	{
		return _0024vLb._0024bEe(_1);
	}

	public bool _0024BEe(int _1, out int _1)
	{
		return _0024vLb._0024BEe(_1, out _1);
	}

	public int _0024cEe()
	{
		return _0024vLb._0024cEe();
	}

	public bool _0024CEe(int _1, out int _1)
	{
		return _0024vLb._0024CEe(_1, out _1);
	}

	public bool _0024dEe(List<int> _1, out int _1)
	{
		return _0024vLb._0024dEe(_1, out _1);
	}

	public bool _0024DEe(int _1, out int _1)
	{
		return _0024vLb._0024DEe(_1, out _1);
	}

	public bool _0024eEe(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1)
	{
		return _0024vLb._0024eEe(_1, out _1, out _1);
	}

	public bool _0024EEe(int _1, SouShenCardGroupExportInfo _1, out int _1)
	{
		return _0024vLb._0024EEe(_1, _1, out _1);
	}

	public bool _0024fEe(int _1, out int _1)
	{
		return _0024vLb._0024fEe(_1, out _1);
	}

	public SouShenFengYaoLuInfo _0024FEe(int _1)
	{
		return _0024vLb._0024FEe(_1);
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024gEe()
	{
		return _0024vLb._0024gEe();
	}

	public bool _0024GEe(bool _1, int _1, int _1, out int _1)
	{
		return _0024vLb._0024GEe(_1, _1, _1, out _1);
	}

	public bool _0024hEe(BattleRecord _1, out int _1)
	{
		return _0024vLb._0024hEe(_1, out _1);
	}

	public void _0024HEe(int _1)
	{
		_0024vLb._0024HEe(_1);
	}

	public bool _0024iEe(SouShenAchieveType _1, out int _1)
	{
		return _0024vLb._0024iEe(_1, out _1);
	}

	public int _0024IEe(SouShenAchieveType _1)
	{
		return _0024vLb._0024IEe(_1);
	}

	public bool _0024jEe(SouShenAchieveType _1)
	{
		return _0024vLb._0024jEe(_1);
	}

	public bool _0024JEe(int _1, out int _1)
	{
		return _0024vLb._0024JEe(_1, out _1);
	}

	public bool _0024kEe(out int _1)
	{
		return _0024vLb._0024kEe(out _1);
	}

	public bool _0024KEe(out int _1)
	{
		return _0024vLb._0024KEe(out _1);
	}

	public bool _0024lEe(ulong _1, out int _1)
	{
		return _0024vLb._0024lEe(_1, out _1);
	}

	public void _0024LEe(SouShenCardGroupInfo _1)
	{
		_0024vLb._0024LEe(_1);
	}

	public int _0024mEe()
	{
		return _0024vLb._0024mEe();
	}

	public bool _0024MEe(int _1)
	{
		return _0024vLb._0024MEe(_1);
	}

	public bool _0024nEe(int _1, out int _1)
	{
		return _0024vLb._0024nEe(_1, out _1);
	}

	public bool _0024NEe(int _1, out BattleType _1, out int _1, out int _1, out int _1)
	{
		return _0024vLb._0024NEe(_1, out _1, out _1, out _1, out _1);
	}

	public bool _0024oEe(int _1, int _1, out int _1)
	{
		return _0024vLb._0024oEe(_1, _1, out _1);
	}

	public bool _0024OEe(int _1, out int _1)
	{
		return _0024vLb._0024OEe(_1, out _1);
	}

	public bool _0024pEe(int _1, out int _1)
	{
		return _0024vLb._0024pEe(_1, out _1);
	}

	public bool _0024PEe(out int _1)
	{
		return _0024vLb._0024PEe(out _1);
	}

	public bool _0024qEe(int _1)
	{
		return _0024vLb._0024MEe(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024QEe()
	{
		return _0024vLb._0024AEe();
	}

	public int _0024rEe()
	{
		return _0024vLb._0024gEe().Count();
	}

	public bool _0024REe(int _1, out int _1)
	{
		return _0024kmb._0024REe(_1, out _1);
	}

	public bool _0024sEe(int _1, int _1, out int _1)
	{
		return _0024kmb._0024sEe(_1, _1, out _1);
	}

	public bool _0024SEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024SEe(_1, _1, _1, out _1);
	}

	public bool _0024tEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024tEe(_1, _1, _1, out _1);
	}

	public bool _0024TEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024TEe(_1, _1, _1, out _1);
	}

	public bool _0024uEe(int _1, long _1, int _1, out int _1)
	{
		return _0024kmb._0024uEe(_1, _1, _1, out _1);
	}

	public bool _0024UEe(int _1, long _1, int _1, out int _1)
	{
		return _0024kmb._0024UEe(_1, _1, _1, out _1);
	}

	public bool _0024vEe(int _1, long _1, out int _1)
	{
		return _0024kmb._0024vEe(_1, _1, out _1);
	}

	public bool _0024VEe(int _1, IReadOnlyList<long> _1, out int _1)
	{
		return _0024kmb._0024VEe(_1, _1, out _1);
	}

	public bool _0024wEe(int _1, out int _1)
	{
		return _0024kmb._0024wEe(_1, out _1);
	}

	public bool _0024WEe(int _1, IReadOnlyList<long> _1, out int _1)
	{
		return _0024kmb._0024WEe(_1, _1, out _1);
	}

	public bool _0024xEe(int _1, long _1, out int _1)
	{
		return _0024kmb._0024xEe(_1, _1, out _1);
	}

	public bool _0024XEe(int _1, int _1, out int _1)
	{
		return _0024kmb._0024XEe(_1, _1, out _1);
	}

	public bool _0024yEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024yEe(_1, _1, _1, out _1);
	}

	public bool _0024YEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024YEe(_1, _1, _1, out _1);
	}

	public bool _0024zEe(int _1, int _1, int _1, out int _1)
	{
		return _0024kmb._0024zEe(_1, _1, _1, out _1);
	}

	public ConfigDataTaiWuXiShuaiEntryInfo _0024ZEe(int _1)
	{
		return _0024kmb._0024ZEe(_1);
	}

	public TaiWuXiShuaiEntryInfo _0024afe(int _1)
	{
		return _0024kmb._0024afe(_1);
	}

	public IReadOnlyList<long> _0024Afe(int _1)
	{
		return _0024kmb._0024Afe(_1);
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024bfe(int _1)
	{
		return _0024kmb._0024bfe(_1);
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024Bfe()
	{
		return _0024kmb._0024Bfe();
	}

	public int _0024cfe(int _1, int _1, int _1)
	{
		return _0024kmb._0024cfe(_1, _1, _1);
	}

	public int _0024Cfe(int _1)
	{
		return _0024kmb._0024Cfe(_1);
	}

	public bool _0024dfe(int _1, int _1)
	{
		return _0024kmb._0024dfe(_1, _1);
	}

	public bool _0024Dfe(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1)
	{
		return _0024kmb._0024Dfe(_1, _1, out _1, out _1);
	}

	public bool _0024efe(int _1, out int _1)
	{
		return _0024kmb._0024efe(_1, out _1);
	}

	public bool _0024DFe(int _1)
	{
		return _0024fmb._0024DFe(_1);
	}

	public bool _0024eFe(int _1)
	{
		return _0024fmb._0024eFe(_1);
	}

	public bool _0024EFe(int _1, out int _1)
	{
		return _0024fmb._0024EFe(_1, out _1);
	}

	public bool _0024fFe(int _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024fmb._0024fFe(_1, _1, out _1);
	}

	public void _0024FFe(int _1, Dictionary<int, int> _1)
	{
		_0024fmb._0024FFe(_1, _1);
	}

	public VoteEntryInfo _0024gFe(int _1)
	{
		return _0024fmb._0024gFe(_1);
	}

	public bool _0024HXB(int _1, out int _1)
	{
		return _0024Imb._0024nqe(_1, out _1);
	}

	public bool _0024iXB(int _1, int _1, out int _1)
	{
		return _0024Imb._0024Nqe(_1, _1, out _1);
	}

	public bool _0024IXB(int _1, int _1, out int _1)
	{
		return _0024Imb._0024oqe(_1, _1, out _1);
	}

	public bool _0024jXB(int _1, out int _1)
	{
		return _0024Imb._0024Oqe(_1, out _1);
	}

	public bool _0024JXB(int _1, int _1, int _1, out int _1)
	{
		return _0024Imb._0024pqe(_1, _1, _1, out _1);
	}

	public List<int> _0024kXB(int _1)
	{
		return _0024Imb._0024Pqe(_1);
	}

	public bool _0024KXB(int _1, int _1, int _1)
	{
		return _0024Imb._0024qqe(_1, _1, _1);
	}

	public ConfigDataWuDaoCupEntryInfo _0024lXB(int _1)
	{
		return _0024Imb._0024Qqe(_1);
	}

	public bool _0024GFe(int _1, out int _1)
	{
		return _0024wLb._0024GFe(_1, out _1);
	}

	public bool _0024hFe(BattleRecord _1, out int _1)
	{
		return _0024wLb._0024hFe(_1, out _1);
	}

	public bool _0024HFe(int _1, out int _1)
	{
		return _0024wLb._0024HFe(_1, out _1);
	}

	public bool _0024iFe(int _1, out int _1)
	{
		return _0024wLb._0024iFe(_1, out _1);
	}

	public IEnumerable<XiyouGameRecordInfo> _0024IFe()
	{
		return _0024wLb._0024IFe();
	}

	public XiyouGameRecordInfo _0024jFe(int _1)
	{
		return _0024wLb._0024jFe(_1);
	}

	public bool _0024JFe()
	{
		return _0024wLb._0024JFe();
	}

	public bool _0024kFe(int _1)
	{
		return _0024wLb._0024kFe(_1);
	}

	public IEnumerable<XiyouBossBattleInfo> _0024KFe()
	{
		return _0024wLb._0024KFe();
	}

	public bool _0024lFe(int _1, int _1, out int _1)
	{
		return _0024wLb._0024lFe(_1, _1, out _1);
	}

	public bool _0024LFe(BattleRecord _1, out int _1)
	{
		return _0024wLb._0024LFe(_1, out _1);
	}

	public int _0024mFe(int _1)
	{
		return _0024wLb._0024mFe(_1);
	}

	public bool _0024MFe(int _1, out int _1)
	{
		return _0024wLb._0024MFe(_1, out _1);
	}

	public void _0024nFe(int _1)
	{
		_0024wLb._0024nFe(_1);
	}

	public bool _0024NFe(int _1, out int _1)
	{
		return _0024wLb._0024NFe(_1, out _1);
	}

	public int _0024oFe()
	{
		return _0024wLb._0024oFe();
	}

	public bool _0024OFe(int _1)
	{
		return _0024sLb._0024OFe(_1);
	}

	public bool _0024DFD(int _1, int _1)
	{
		return _0024sLb._0024DFD(_1, _1);
	}

	public bool _0024pFe(int _1, out int _1)
	{
		return _0024sLb._0024pFe(_1, out _1);
	}

	public IEnumerable<IStaticActor> _0024PFe(int _1)
	{
		return _0024sLb._0024PFe(_1);
	}

	public bool _0024qFe(int _1, out int _1)
	{
		return _0024sLb._0024qFe(_1, out _1);
	}

	public bool _0024QFe(int _1, YunShanEventBattleParam _1, out int _1)
	{
		return _0024sLb._0024QFe(_1, _1, out _1);
	}

	public void _0024rFe(int _1, out int _1, out int _1)
	{
		_0024sLb._0024rFe(_1, out _1, out _1);
	}

	public bool _0024RFe(int _1, int _1, ushort _1, int _1, out int _1)
	{
		return _0024sLb._0024RFe(_1, _1, _1, _1, out _1);
	}

	public bool _0024sFe(int _1, int _1, ushort _1, out int _1)
	{
		return _0024sLb._0024sFe(_1, _1, _1, out _1);
	}

	public bool _0024SFe(int _1, int _1, bool _1, int _1, out int _1)
	{
		return _0024sLb._0024SFe(_1, _1, _1, _1, out _1);
	}

	public bool _0024tFe(int _1, int _1, bool _1, int _1, out int _1)
	{
		return _0024sLb._0024tFe(_1, _1, _1, _1, out _1);
	}

	public bool _0024TFe(int _1, out int _1)
	{
		return _0024sLb._0024TFe(_1, out _1);
	}

	public bool _0024uFe(int _1, out int _1)
	{
		return _0024sLb._0024uFe(_1, out _1);
	}

	public bool _0024UFe(int _1, int _1)
	{
		return _0024sLb._0024UFe(_1, _1);
	}

	public bool _0024vFe(int _1, RefineDemonFireLevel _1)
	{
		return _0024sLb._0024vFe(_1, _1);
	}

	public List<int> _0024VFe(int _1)
	{
		return _0024sLb._0024VFe(_1);
	}

	public int _0024wFe(int _1)
	{
		return _0024sLb._0024wFe(_1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024WFe(int _1)
	{
		return _0024sLb._0024WFe(_1);
	}

	public bool _0024xFe(int _1, out int _1)
	{
		return _0024sLb._0024xFe(_1, out _1);
	}

	public bool _0024XFe(int _1, int _1)
	{
		return _0024sLb._0024CRe(_1, _1);
	}

	public bool _0024yFe(int _1)
	{
		return _0024sLb._0024cRe(_1);
	}
}
