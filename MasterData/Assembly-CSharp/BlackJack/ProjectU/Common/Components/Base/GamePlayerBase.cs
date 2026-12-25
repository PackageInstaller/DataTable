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

public abstract class GamePlayerBase : IGamePlayerCompOwner, IDataContainerProvider, IGamePlayerContextEnvProvider, IRectificationFuncParamContainer, IGamePlayerBase, IGamePlayerMajorBattleFieldBase, IGamePlayerFundBase, IGamePlayerBossChallengeExBase, IGamePlayerTianDiZhanJiBase, IGamePlayerTianDiJourneyBase, IGamePlayerTearlessGateBase, IGamePlayerDunHuangMuralBase, IGamePlayerFishBase, IGamePlayerYunShanBase, IGamePlayerBackFlowBase, IGamePlayerProgressRewardBase, IGamePlayerCustomizedCharacterBase, IGamePlayerSelfBuildSectBase, IGamePlayerPreviewLevelBase, IGamePlayerSouShenBase, IGamePlayerAppointBase, IGamePlayerXiyouBase, IGamePlayerEquipSeparatorBase, IGamePlayerStarShiftBase, IGamePlayerRiftReviewBase, IGamePlayerJiuruCompanionBase, IGamePlayerULRBoxBase, IGamePlayerFaBaoChallengeBase, IGamePlayerEightDiagramBase, IGamePlayerAbyssReappearBase, IGamePlayerCloudGalleryBase, IGamePlayerFengShenBase, IGamePlayerCrosswordBase, IGamePlayerHotSpringBase, IGamePlayerSelectWishJewelryBase, IGamePlayerGDTribulationBase, IGamePlayerRelicBattleBase, IGamePlayerCTriditionalStyleBase, IGamePlayerBotGameBase, IGamePlayerVoteBase, IGamePlayerJiuRuProBase, IGamePlayerCelebrityStoryBase, IGamePlayerStorySummaryBase, IGamePlayerOldWorldClassicBase, IGamePlayerSimulationGameBase, IGamePlayerBasicCtxBase, IGamePlayerEventDispatcherBase, IGamePlayerWorldMapBase, IGamePlayerCharacterBase, IGamePlayerRiftBase, IGamePlayerBattleBase, IGamePlayerSelectCardBase, IGamePlayerBagBase, IGamePlayerMailBase, IGamePlayerChatBase, IGamePlayerFriendBase, IGamePlayerDelegateMissionBase, IGamePlayerPrestigeBase, IGamePlayerEveryDaySignBase, IGamePlayerArenaBase, IGamePlayerPushBase, IGamePlayerMissionBase, IGamePlayerDataStatisticsBase, IGamePlayerGMCmdBase, IGamePlayerFixedStoreBase, IGamePlayerRandomStoreBase, IGamePlayerFuncOpenBase, IGamePlayerSecretsDailyCopyBase, IGamePlayerSummaryBase, IGamePlayerComposeBase, IGamePlayerTeamBase, IGamePlayerCampsiteBase, IGamePlayerConditionBase, IGamePlayerSurveyBase, IGamePlayerDanmakuBase, IGamePlayerGuildBase, IGamePlayerRankingListBase, IGamePlayerCommentBase, IGamePlayerMountainBase, IGamePlayerCliqueManualBase, IGamePlayerShrineBase, IGamePlayerHalloweenBase, IGamePlayerOperationalActivityBase, IGamePlayerOperationalActivityMakeMoneyBase, IGamePlayerOperationalActivityLionDanceBase, IGamePlayerCompOperationalActiveBaseDecorateHouse, IGamePlayerCompOperationalActiveBasePrayer, IGamePlayerShareBookBase, IGamePlayerClientFuncEntryBase, IGamePlayerCharSimpleInfoBase, IGamePlayerUseItemBase, IGamePlayerResourceBase, IGamePlayerGiftStoreBase, IGamePlayerRechargeStoreBase, IGamePlayerUnrealSeaBase, IGamePlayerFuncLockBase, IGamePlayerMotseTheoryBase, IGamePlayerExchangeStoreBase, IGamePlayerChasmBase, IGamePlayerOldRegionBase, IGamePlayerBuddhaBase, IGamePlayerSoulPlanBase, IGamePlayerActivityCampBase, IGamePlayerShilipoGameBase, IGamePlayerBossChallengeBase, IGamePlayerBattlePassBase, IGamePlayerDiceBase, IGamePlayerClimbTowerBase, IGamePlayerJiuruTowerBase, IGamePlayerPeakArenaBase, IGamePlayerGuildBattleBase, IGamePlayerHomeBase, IGamePlayerHomeFlowerPoolBase, IGamePlayerHomeCookingBase, IGamePlayerHomePlantBase, IGamePlayerHomeTravelBase, IGamePlayerHomeDailyBase, IGamePlayerBaoQingTianBase, IGamePlayerCliqueChallengeBase, IGamePlayerAbysslChallengeBase, IGamePlayerRaffleBase, IGamePlayerSwordCompetitionBase, IGamePlayerJewelryPlanBase, IGamePlayerFaBaoBase, IGamePlayerFaBaoConditionBase, IGamePlayerEnvBase
{
	private IDataContainerProvider _0024ELb;

	protected readonly IGamePlayerContextEnv m_env;

	protected HashSet<IGamePlayerComp> m_comps = new HashSet<IGamePlayerComp>();

	protected Dictionary<string, IGamePlayerComp> m_name2Comp = new Dictionary<string, IGamePlayerComp>();

	private bool _0024fLb;

	protected RectificationFuncParamContainer m_rectificationFuncParamContainer = new RectificationFuncParamContainer();

	private IGamePlayerCompBasicCtxBase _0024FLb;

	private IGamePlayerEventDispatcherBase _0024gLb;

	private IGamePlayerCompWorldMapBase _0024GLb;

	private IGamePlayerCompEventPipeBase _0024hLb;

	private IGamePlayerCompCharacterBase _0024HLb;

	private IGamePlayerCompRiftBase _0024iLb;

	private IGamePlayerCompSelectCardBase _0024ILb;

	private IGamePlayerCompBagBase _0024jLb;

	private IGamePlayerCompMailBase _0024JLb;

	private IGamePlayerCompChatBase _0024kLb;

	private IGamePlayerCompFriendBase _0024KLb;

	private IGamePlayerCompDelegateMissionBase _0024lLb;

	private IGamePlayerCompPrestigeBase _0024LLb;

	private IGamePlayerCompEveryDaySignBase _0024mLb;

	private IGamePlayerCompBattleBase _0024MLb;

	private IGamePlayerCompArenaBase _0024nLb;

	private IGamePlayerCompPeakArenaBase _0024NLb;

	private IGamePlayerCompPushBase _0024oLb;

	private IGamePlayerCompMissionBase _0024OLb;

	private IGamePlayerCompDataStatisticsBase _0024pLb;

	private IGamePlayerCompGMCmdBase _0024PLb;

	private IGamePlayerCompFixedStoreBase _0024qLb;

	private IGamePlayerCompRandomStoreBase _0024QLb;

	private IGamePlayerCompFuncOpenBase _0024rLb;

	private IGamePlayerCompSecretsDailyCopyBase _0024RLb;

	private IGamePlayerCompSummaryBase _0024sLb;

	private IGamePlayerCompComposeBase _0024SLb;

	private IGamePlayerCompTeamBase _0024tLb;

	private IGamePlayerCompCampsiteBase _0024TLb;

	private IGamePlayerCompConditionBase _0024uLb;

	private IGamePlayerCompSurveyBase _0024ULb;

	private IGamePlayerCompDanmakuBase _0024vLb;

	private IGamePlayerCompGuildBase _0024VLb;

	private IGamePlayerCompCommentBase _0024wLb;

	private IGamePlayerCompMountainBase _0024WLb;

	private IGamePlayerCompCliqueManualBase _0024xLb;

	private IGamePlayerCompShrineBase _0024XLb;

	private IGamePlayerCompHalloweenBase _0024yLb;

	private IGamePlayerCompOperationalActivityBase _0024YLb;

	private IGamePlayerCompShareBookBase _0024zLb;

	private IGamePlayerCompUseItemBase _0024ZLb;

	private IGamePlayerCompResourceBase _0024amb;

	private IGamePlayerCompRechargeStoreBase _0024Amb;

	private IGamePlayerCompGiftStoreBase _0024bmb;

	private IGamePlayerCompUnrealSeaBase _0024Bmb;

	private IGamePlayerCompMotseTheoryBase _0024cmb;

	private IGamePlayerCompExchangeStoreBase _0024Cmb;

	private IGamePlayerCompChasmBase _0024dmb;

	private IGamePlayerCompOldRegionBase _0024Dmb;

	private IGamePlayerCompBuddhaBase _0024emb;

	private IGamePlayerCompSoulPlanBase _0024Emb;

	private IGamePlayerCompActivityCampBase _0024fmb;

	private IGamePlayerCompShilipoGameBase _0024Fmb;

	private IGamePlayerCompBossChallengeBase _0024gmb;

	private IGamePlayerCompBattlePassBase _0024Gmb;

	private IGamePlayerCompDiceBase _0024hmb;

	private IGamePlayerCompClimbTowerBase _0024Hmb;

	private IGamePlayerCompJiuruTowerBase _0024imb;

	private IGamePlayerCompGuildBattleBase _0024Imb;

	protected IGamePlayerCompFuncLockBase m_compFuncLockBase;

	private IGamePlayerCompFundBase _0024jmb;

	protected IGamePlayerCompHomeBase m_compHomeBase;

	protected IGamePlayerCompBaoQingTianBase m_compBaoQingTianBase;

	private IGamePlayerCompBossChallengeExBase _0024Jmb;

	private IGamePlayerCompCliqueChallengeBase _0024kmb;

	private IGamePlayerCompAbysslChallengeBase _0024Kmb;

	private IGamePlayerRaffleBase _0024lmb;

	private IGamePlayerCompSwordCompetitionBase _0024Lmb;

	private IGamePlayerCompJewelryPlanBase _0024mmb;

	private IGamePlayerCompTianDiZhanJiBase _0024Mmb;

	private IGamePlayerCompTianDiJourneyBase _0024nmb;

	private IGamePlayerCompTearlessGateBase _0024Nmb;

	private IGamePlayerCompDunHuangMuralBase _0024omb;

	private IGamePlayerCompFishBase _0024Omb;

	private IGamePlayerCompFaBaoBase _0024pmb;

	private IGamePlayerCompYunShanBase _0024Pmb;

	private IGamePlayerCompBackFlowBase _0024qmb;

	private IGamePlayerCompProgressRewardBase _0024Qmb;

	private IGamePlayerCompCustomizedCharacterBase _0024rmb;

	private IGamePlayerCompSelfBuildSectBase _0024Rmb;

	private IGamePlayerCompPreviewLevelBase _0024smb;

	private IGamePlayerCompSouShenBase _0024Smb;

	private IGamePlayerCompAppointBase _0024tmb;

	private IGamePlayerCompXiyouBase _0024Tmb;

	private IGamePlayerCompEquipSeparatorBase _0024umb;

	private IGamePlayerCompStarShiftBase _0024Umb;

	private IGamePlayerCompRiftReviewBase _0024vmb;

	private IGamePlayerCompJiuruCompanionBase _0024Vmb;

	private IGamePlayerCompULRBoxBase _0024wmb;

	private IGamePlayerCompFaBaoChallengeBase _0024Wmb;

	private IGamePlayerCompEightDiagramBase _0024xmb;

	private IGamePlayerCompAbyssReappearBase _0024Xmb;

	private IGamePlayerCompCloudGalleryBase _0024ymb;

	private IGamePlayerCompFengShenBase _0024Ymb;

	private IGamePlayerCompCrosswordBase _0024zmb;

	private IGamePlayerCompHotSpringBase _0024Zmb;

	private IGamePlayerCompSelectWishJewelryBase _0024aMb;

	private IGamePlayerCompGDTribulationBase _0024AMb;

	private IGamePlayerCompRelicBattleBase _0024bMb;

	private IGamePlayerCompCTriditionalStyleBase _0024BMb;

	private IGamePlayerCompBotGameBase _0024cMb;

	private IGamePlayerCompVoteBase _0024CMb;

	private IGamePlayerCompJiuRuProBase _0024dMb;

	private IGamePlayerCompCelebrityStoryBase _0024DMb;

	private IGamePlayerCompStorySummaryBase _0024eMb;

	private IGamePlayerCompOldWorldClassicBase _0024EMb;

	private IGamePlayerCompRedPointBase _0024fMb;

	private IGamePlayerCompSimulationGameBase _0024FMb;

	private IGamePlayerCompWuDaoCupBase _0024gMb;

	private IGamePlayerCompSixXuanXuBase _0024GMb;

	private IGamePlayerCompMajorBattleFieldBase _0024hMb;

	private IGamePlayerCompTaiWuXiShuaiBase _0024HMb;

	protected GamePlayerBase(IDataContainerProvider p1, IGamePlayerContextEnv p2)
	{
		_0024ELb = p1;
		m_env = p2;
	}

	public bool _0024myB()
	{
		if (!_0024fLb)
		{
			_0024bGD();
			_0024xxD();
			_0024fLb = true;
		}
		m_rectificationFuncParamContainer._0024mfc();
		_0024NyB();
		if (!_0024oyB())
		{
			return false;
		}
		if (!_0024OyB())
		{
			return false;
		}
		if (!_0024pyB())
		{
			return false;
		}
		_0024BGD();
		return true;
	}

	protected virtual void _0024xxD()
	{
		_0024FLb = _0024nyB<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024gLb = _0024nyB<IGamePlayerCompEventDispatcherBase>("EventDispatcher");
		_0024GLb = _0024nyB<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024hLb = _0024nyB<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024HLb = _0024nyB<IGamePlayerCompCharacterBase>("Character");
		_0024iLb = _0024nyB<IGamePlayerCompRiftBase>("Rift");
		_0024MLb = _0024nyB<IGamePlayerCompBattleBase>("Battle");
		_0024ILb = _0024nyB<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024jLb = _0024nyB<IGamePlayerCompBagBase>("Bag");
		_0024JLb = _0024nyB<IGamePlayerCompMailBase>("Mail");
		_0024kLb = _0024nyB<IGamePlayerCompChatBase>("Chat");
		_0024KLb = _0024nyB<IGamePlayerCompFriendBase>("Friend");
		_0024lLb = _0024nyB<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024LLb = _0024nyB<IGamePlayerCompPrestigeBase>("Prestige");
		_0024mLb = _0024nyB<IGamePlayerCompEveryDaySignBase>("EveryDaySign");
		_0024oLb = _0024nyB<IGamePlayerCompPushBase>("Push");
		_0024nLb = _0024nyB<IGamePlayerCompArenaBase>("Arena");
		_0024NLb = _0024nyB<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024OLb = _0024nyB<IGamePlayerCompMissionBase>("Mission");
		_0024pLb = _0024nyB<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024PLb = _0024nyB<IGamePlayerCompGMCmdBase>("GMCmd");
		_0024qLb = _0024nyB<IGamePlayerCompFixedStoreBase>("FixedStore");
		_0024QLb = _0024nyB<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024RLb = _0024nyB<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024rLb = _0024nyB<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024sLb = _0024nyB<IGamePlayerCompSummaryBase>("Summary");
		_0024SLb = _0024nyB<IGamePlayerCompComposeBase>("Compose");
		_0024tLb = _0024nyB<IGamePlayerCompTeamBase>("Team");
		_0024TLb = _0024nyB<IGamePlayerCompCampsiteBase>("Campsite");
		_0024uLb = _0024nyB<IGamePlayerCompConditionBase>("Condition");
		_0024ULb = _0024nyB<IGamePlayerCompSurveyBase>("Survey");
		_0024vLb = _0024nyB<IGamePlayerCompDanmakuBase>("Danmaku");
		_0024VLb = _0024nyB<IGamePlayerCompGuildBase>("Guild");
		_0024wLb = _0024nyB<IGamePlayerCompCommentBase>("Comment");
		_0024WLb = _0024nyB<IGamePlayerCompMountainBase>("Mountain");
		_0024xLb = _0024nyB<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024XLb = _0024nyB<IGamePlayerCompShrineBase>("Shrine");
		_0024yLb = _0024nyB<IGamePlayerCompHalloweenBase>("Halloween");
		_0024YLb = _0024nyB<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024zLb = _0024nyB<IGamePlayerCompShareBookBase>("ShareBook");
		_0024ZLb = _0024nyB<IGamePlayerCompUseItemBase>("UserItem");
		_0024amb = _0024nyB<IGamePlayerCompResourceBase>("Resource");
		_0024Amb = _0024nyB<IGamePlayerCompRechargeStoreBase>("RechargeStore");
		_0024bmb = _0024nyB<IGamePlayerCompGiftStoreBase>("GiftStore");
		_0024Bmb = _0024nyB<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024cmb = _0024nyB<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024Cmb = _0024nyB<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024dmb = _0024nyB<IGamePlayerCompChasmBase>("Chasm");
		_0024Dmb = _0024nyB<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024emb = _0024nyB<IGamePlayerCompBuddhaBase>("Buddha");
		_0024Emb = _0024nyB<IGamePlayerCompSoulPlanBase>("SoulPlan");
		_0024fmb = _0024nyB<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024Fmb = _0024nyB<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		_0024gmb = _0024nyB<IGamePlayerCompBossChallengeBase>("BossChallenge");
		_0024Gmb = _0024nyB<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024hmb = _0024nyB<IGamePlayerCompDiceBase>("Dice");
		_0024Hmb = _0024nyB<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024imb = _0024nyB<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		_0024Imb = _0024nyB<IGamePlayerCompGuildBattleBase>("GuildBattle");
		m_compFuncLockBase = _0024nyB<IGamePlayerCompFuncLockBase>("FuncLock");
		_0024jmb = _0024nyB<IGamePlayerCompFundBase>("Fund");
		m_compHomeBase = _0024nyB<IGamePlayerCompHomeBase>("Home");
		m_compBaoQingTianBase = _0024nyB<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024Jmb = _0024nyB<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		_0024kmb = _0024nyB<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		_0024Kmb = _0024nyB<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024lmb = _0024nyB<IGamePlayerCompRaffleBase>("Raffle");
		_0024Lmb = _0024nyB<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024mmb = _0024nyB<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		_0024Mmb = _0024nyB<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		_0024nmb = _0024nyB<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		_0024Nmb = _0024nyB<IGamePlayerCompTearlessGateBase>("TearlessGate");
		_0024omb = _0024nyB<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024Omb = _0024nyB<IGamePlayerCompFishBase>("Fish");
		_0024pmb = _0024nyB<IGamePlayerCompFaBaoBase>("FaBao");
		_0024Pmb = _0024nyB<IGamePlayerCompYunShanBase>("YunShan");
		_0024qmb = _0024nyB<IGamePlayerCompBackFlowBase>("BackFlow");
		_0024Qmb = _0024nyB<IGamePlayerCompProgressRewardBase>("ProgressReward");
		_0024rmb = _0024nyB<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		_0024Rmb = _0024nyB<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024smb = _0024nyB<IGamePlayerCompPreviewLevelBase>("PreviewLevel");
		_0024Smb = _0024nyB<IGamePlayerCompSouShenBase>("SouShen");
		_0024tmb = _0024nyB<IGamePlayerCompAppointBase>("Appoint");
		_0024Tmb = _0024nyB<IGamePlayerCompXiyouBase>("Xiyou");
		_0024umb = _0024nyB<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		_0024Umb = _0024nyB<IGamePlayerCompStarShiftBase>("StarShift");
		_0024vmb = _0024nyB<IGamePlayerCompRiftReviewBase>("RiftReview");
		_0024Vmb = _0024nyB<IGamePlayerCompJiuruCompanionBase>("JiuruCompanion");
		_0024wmb = _0024nyB<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024Wmb = _0024nyB<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		_0024xmb = _0024nyB<IGamePlayerCompEightDiagramBase>("EightDiagram");
		_0024Xmb = _0024nyB<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		_0024ymb = _0024nyB<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		_0024Ymb = _0024nyB<IGamePlayerCompFengShenBase>("FengShen");
		_0024zmb = _0024nyB<IGamePlayerCompCrosswordBase>("Crossword");
		_0024Zmb = _0024nyB<IGamePlayerCompHotSpringBase>("HotSpring");
		_0024aMb = _0024nyB<IGamePlayerCompSelectWishJewelryBase>("SelectWishJewelry");
		_0024AMb = _0024nyB<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024bMb = _0024nyB<IGamePlayerCompRelicBattleBase>("RelicBattle");
		_0024BMb = _0024nyB<IGamePlayerCompCTriditionalStyleBase>("CTriditionalStyle");
		_0024cMb = _0024nyB<IGamePlayerCompBotGameBase>("BotGame");
		_0024CMb = _0024nyB<IGamePlayerCompVoteBase>("Vote");
		_0024dMb = _0024nyB<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		_0024DMb = _0024nyB<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		_0024eMb = _0024nyB<IGamePlayerCompStorySummaryBase>("StorySummary");
		_0024EMb = _0024nyB<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		_0024fMb = _0024nyB<IGamePlayerCompRedPointBase>("RedPoint");
		_0024FMb = _0024nyB<IGamePlayerCompSimulationGameBase>("SimulationGame");
		_0024gMb = _0024nyB<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		_0024hMb = _0024nyB<IGamePlayerCompMajorBattleFieldBase>("MajorBattleField");
		_0024GMb = _0024nyB<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		_0024HMb = _0024nyB<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
	}

	protected virtual void _0024BGD()
	{
		_0024GLb._0024Jre();
	}

	protected abstract void _0024bGD();

	protected T _0024MyB<T>() where T : class, IGamePlayerComp
	{
		T val = (T)Activator.CreateInstance(typeof(T), this);
		m_comps.Add(val);
		m_name2Comp.Add(val.GetName(), val);
		return val;
	}

	private T _0024XxD<T>(string p1) where T : class, IGamePlayerComp
	{
		return _0024nyB<T>(p1);
	}

	T IGamePlayerCompOwner._0024aQD<T>(string p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XxD
		return this._0024XxD<T>(p1);
	}

	public IGamePlayerEnvBase _0024AQD()
	{
		return this;
	}

	protected T _0024nyB<T>(string p1) where T : class, IGamePlayerComp
	{
		if (m_name2Comp.TryGetValue(p1, out var value))
		{
			return value as T;
		}
		return null;
	}

	private void _0024NyB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024Bxd();
		}
	}

	private bool _0024oyB()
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

	private bool _0024OyB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024XTd())
			{
				m_env.LogErrorFormatEx("comp post init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	private bool _0024pyB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024Mwd())
			{
				m_env.LogErrorFormatEx("comp final init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	public IGamePlayerContextEnv _0024bQD()
	{
		return m_env;
	}

	public bool _0024PyB(GameFunctionType p1, out int p2)
	{
		return _0024rLb._0024dVD(p1, out p2);
	}

	public int _0024yxD(int p1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024HLb._0024SnD())
		{
			if (_0024pLb._0024rQD(item._0024IJC(), CharStatisticalDataType.InnerGradeUp) >= p1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024YxD(Predicate<IStaticActor> p1 = null)
	{
		if (p1 == null)
		{
			return _0024HLb._0024SnD().Count();
		}
		int num = 0;
		foreach (IStaticActor item in _0024HLb._0024SnD())
		{
			if (p1(item))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024zxD(int p1, int p2)
	{
		int num = 0;
		foreach (IStaticActor item in _0024HLb._0024SnD())
		{
			int num2 = 0;
			foreach (CharacterStargazingStepInfo item2 in item._0024cOC())
			{
				if (item2.Level >= p1)
				{
					num2++;
				}
			}
			if (num2 >= p2)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024ZxD(int p1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024HLb._0024SnD())
		{
			bool flag = true;
			foreach (CharacterEquipInfo item2 in item._0024gMd())
			{
				if (item2.Section < p1)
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

	public bool _0024aXD(JiuruTowerType p1, int p2)
	{
		return _0024imb._0024iBe(p1) >= p2;
	}

	public int _0024AXD(JiuruTowerType p1)
	{
		return _0024imb._0024iBe(p1);
	}

	private long _0024bXD(int p1)
	{
		return _0024jLb._0024gID(p1);
	}

	long IGamePlayerEnvBase._0024lHe(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bXD
		return this._0024bXD(p1);
	}

	public string _0024pUd()
	{
		return _0024FLb._0024pUd();
	}

	public string _0024vjD()
	{
		return _0024FLb._0024vjD();
	}

	public int _0024VjD()
	{
		return _0024FLb._0024VjD();
	}

	public void _0024BXD(IGameEventPipeListener p1)
	{
		_0024hLb._0024RtD(p1);
	}

	public void _0024cXD(IGameEventPipeListener p1)
	{
		_0024hLb._0024stD(p1);
	}

	public void _0024CXD(GameEvent p1)
	{
		_0024hLb._0024StD(p1);
	}

	public int _0024wjD()
	{
		return _0024FLb._0024wjD();
	}

	public int _0024WjD()
	{
		return _0024FLb._0024WjD();
	}

	public int _0024xjD()
	{
		return _0024FLb._0024xjD();
	}

	public int _0024XjD()
	{
		return _0024FLb._0024XjD();
	}

	public long _0024yjD()
	{
		return _0024FLb._0024yjD();
	}

	public long _0024ZjD()
	{
		return _0024FLb._0024ZjD();
	}

	public int _0024aJD()
	{
		return _0024FLb._0024aJD();
	}

	public int _0024UkD()
	{
		return _0024FLb._0024UkD();
	}

	public HashSet<int> _0024wkD()
	{
		return _0024FLb._0024wkD();
	}

	public int _0024kKD()
	{
		return _0024FLb._0024kKD();
	}

	public int _0024YjD()
	{
		return _0024FLb._0024YjD();
	}

	public int _0024zjD()
	{
		return _0024FLb._0024zjD();
	}

	public IEnumerable<int> _0024DKD()
	{
		return _0024FLb._0024DKD();
	}

	public IEnumerable<int> _0024eKD()
	{
		return _0024FLb._0024eKD();
	}

	public IEnumerable<int> _0024EKD()
	{
		return _0024FLb._0024EKD();
	}

	public IEnumerable<int> _0024fKD()
	{
		return _0024FLb._0024fKD();
	}

	public DateTime _0024AkD()
	{
		return _0024FLb._0024AkD();
	}

	public PlayerBasicRedPointInfo _0024WkD()
	{
		return _0024FLb._0024WkD();
	}

	public void _0024xkD(List<int> p1, out int p2)
	{
		_0024FLb._0024xkD(p1, out p2);
	}

	public long _0024ckD(CurrencyType p1)
	{
		return _0024FLb._0024ckD(p1);
	}

	public Dictionary<CurrencyType, long> _0024CkD()
	{
		return _0024FLb._0024CkD();
	}

	public DateTime _0024PUd()
	{
		return _0024FLb._0024PUd();
	}

	public DayOfWeek _0024fJD()
	{
		return _0024FLb._0024fJD();
	}

	public DateTime _0024FJD(DateTime p1)
	{
		return _0024FLb._0024FJD(p1);
	}

	public int _0024AJD()
	{
		return _0024FLb._0024AJD();
	}

	public int _0024bJD()
	{
		return _0024FLb._0024bJD();
	}

	public bool _0024BJD(int p1)
	{
		return _0024FLb._0024BJD(p1);
	}

	public int _0024cJD()
	{
		return _0024FLb._0024cJD();
	}

	public int _0024CJD()
	{
		return _0024FLb._0024CJD();
	}

	public DateTime _0024ZJD()
	{
		return _0024FLb._0024ZJD();
	}

	public DateTime _0024akD()
	{
		return _0024FLb._0024akD();
	}

	public bool _0024DJD()
	{
		return _0024FLb._0024DJD();
	}

	public DateTime _0024dJD()
	{
		return _0024FLb._0024dJD();
	}

	public string _0024qkD()
	{
		return _0024FLb._0024qkD();
	}

	public void _0024QkD()
	{
		_0024FLb._0024QkD();
	}

	public DateTime _0024rkD()
	{
		return _0024FLb._0024rkD();
	}

	public DateTime _0024EJD()
	{
		return _0024FLb._0024EJD();
	}

	public DateTime _0024eJD()
	{
		return _0024FLb._0024eJD();
	}

	public long _0024gJD(CurrencyType p1, long p2, GameFunctionType p3, string p4 = null, bool p5 = false, string p6 = null)
	{
		return _0024FLb._0024gJD(p1, p2, p3, p4, p5, p6);
	}

	public long _0024hJD(CurrencyType p1)
	{
		return _0024FLb._0024hJD(p1);
	}

	public long _0024HJD(CurrencyType p1)
	{
		return _0024FLb._0024HJD(p1);
	}

	public void _0024iJD(int p1)
	{
		_0024FLb._0024iJD(p1);
	}

	public long _0024IJD()
	{
		return _0024FLb._0024IJD();
	}

	public bool _0024jJD(int p1, int p2, out int p3)
	{
		return _0024FLb._0024jJD(p1, p2, out p3);
	}

	public bool _0024JJD(int p1, out int p2)
	{
		return _0024FLb._0024JJD(p1, out p2);
	}

	public bool _0024kJD(int p1, out int p2)
	{
		return _0024FLb._0024kJD(p1, out p2);
	}

	public bool _0024KJD(int p1, out int p2)
	{
		return _0024FLb._0024KJD(p1, out p2);
	}

	public bool _0024lJD(int p1, out int p2)
	{
		return _0024FLb._0024lJD(p1, out p2);
	}

	public int _0024LJD()
	{
		return _0024FLb._0024LJD();
	}

	public bool _0024mJD(int p1, out int p2)
	{
		return _0024FLb._0024mJD(p1, out p2);
	}

	public bool _0024yJD(int p1)
	{
		return _0024FLb._0024yJD(p1);
	}

	public IEnumerable<int> _0024SJD()
	{
		return _0024FLb._0024SJD();
	}

	public bool _0024tJD(List<int> p1, out int p2)
	{
		return _0024FLb._0024tJD(p1, out p2);
	}

	public void _0024OkD(IEnumerable<GameFunctionType> p1)
	{
		_0024FLb._0024OkD(p1);
	}

	public void _0024pkD(IEnumerable<GameFunctionType> p1)
	{
		_0024FLb._0024pkD(p1);
	}

	public bool _0024TJD(GameFunctionType p1)
	{
		return _0024FLb._0024TJD(p1);
	}

	public IEnumerable<int> _0024uJD()
	{
		return _0024FLb._0024uJD();
	}

	public DateTime _0024VJD()
	{
		return _0024FLb._0024VJD();
	}

	public int _0024wJD()
	{
		return _0024FLb._0024wJD();
	}

	public bool _0024WJD(out int p1)
	{
		return _0024FLb._0024WJD(out p1);
	}

	public bool _0024xJD(out int p1)
	{
		return _0024FLb._0024xJD(out p1);
	}

	public int _0024XJD()
	{
		return _0024FLb._0024XJD();
	}

	public bool _0024gKD(string p1, bool p2, out int p3)
	{
		return _0024FLb._0024gKD(p1, p2, out p3);
	}

	public bool _0024zJD()
	{
		return _0024FLb._0024zJD();
	}

	public bool _0024GKD()
	{
		return _0024FLb._0024GKD();
	}

	public bool _0024hKD()
	{
		return _0024FLb._0024hKD();
	}

	public void _0024HKD()
	{
		_0024FLb._0024HKD();
	}

	public int _0024iKD()
	{
		return _0024FLb._0024iKD();
	}

	public void _0024QJD(DateTime p1)
	{
		_0024FLb._0024QJD(p1);
	}

	public DateTime _0024rJD()
	{
		return _0024FLb._0024rJD();
	}

	public void _0024RJD(DateTime p1)
	{
		_0024FLb._0024RJD(p1);
	}

	public DateTime _0024sJD()
	{
		return _0024FLb._0024sJD();
	}

	public long _0024IKD(CurrencyType p1)
	{
		return _0024FLb._0024IKD(p1);
	}

	public long _0024jKD(CurrencyType p1)
	{
		return _0024FLb._0024jKD(p1);
	}

	public int _0024GJD(CurrencyType p1)
	{
		return _0024FLb._0024GJD(p1);
	}

	public void _0024gkD(DateTime p1, bool p2)
	{
		_0024FLb._0024gkD(p1, p2);
	}

	public void _0024GkD(bool p1)
	{
		_0024FLb._0024GkD(p1);
	}

	public bool _0024hkD()
	{
		return _0024FLb._0024hkD();
	}

	public int _0024HkD()
	{
		return _0024FLb._0024HkD();
	}

	public BattleType _0024ikD()
	{
		return _0024FLb._0024ikD();
	}

	public int _0024IkD()
	{
		return _0024FLb._0024IkD();
	}

	public void _0024jkD(BattleType p1, int p2, int p3)
	{
		_0024FLb._0024jkD(p1, p2, p3);
	}

	public void _0024JkD(DateTime p1)
	{
		_0024FLb._0024JkD(p1);
	}

	public void _0024kkD()
	{
		_0024FLb._0024kkD();
	}

	public NoviceSpeedBuffInfo _0024KkD()
	{
		return _0024FLb._0024KkD();
	}

	public bool _0024lkD()
	{
		return _0024FLb._0024lkD();
	}

	public bool _0024LkD(PeakArenaFlag p1, out int p2)
	{
		return _0024FLb._0024LkD(p1, out p2);
	}

	public bool _0024mkD(PeakArenaFlag p1, out int p2)
	{
		return _0024FLb._0024mkD(p1, out p2);
	}

	public bool _0024MkD(PeakArenaFlag p1)
	{
		return _0024FLb._0024MkD(p1);
	}

	public IEnumerable<int> _0024nkD()
	{
		return _0024FLb._0024nkD();
	}

	public bool _0024RkD(CurrencyType p1, long p2)
	{
		return _0024FLb._0024RkD(p1, p2);
	}

	public IList<int> _0024skD()
	{
		return _0024FLb._0024skD();
	}

	public IDictionary<int, DateTime> _0024SkD()
	{
		return _0024FLb._0024SkD();
	}

	public IDictionary<Rarity, int> _0024AKD()
	{
		return _0024FLb._0024AKD();
	}

	public IList<KeyValuePair<int, DateTime>> _0024bKD()
	{
		return _0024FLb._0024bKD();
	}

	public bool _0024BKD(bool p1, out int p2)
	{
		return _0024FLb._0024BKD(p1, out p2);
	}

	public PlayerLostRewardRetrievalInfo _0024cKD()
	{
		return _0024FLb._0024cKD();
	}

	public void _0024DkD(int p1, GameFunctionType p2, bool p3 = false, string p4 = null)
	{
		_0024FLb._0024DkD(p1, p2, p3, p4);
	}

	public void _0024ekD(int p1, GameFunctionType p2, bool p3 = false, string p4 = null)
	{
		_0024FLb._0024ekD(p1, p2, p3, p4);
	}

	public void _0024EkD(List<KeyValuePair<CharacterShowSwitchType, bool>> p1)
	{
		_0024FLb._0024EkD(p1);
	}

	public bool _0024aKD(CharacterShowSwitchType p1)
	{
		return _0024FLb._0024aKD(p1);
	}

	public void _0024qyB(int p1)
	{
		_0024FLb._0024tkD(p1);
	}

	public void _0024QyB(int p1, DateTime p2)
	{
		_0024FLb._0024TkD(p1, p2);
	}

	public void _0024ipd(IGamePlayerEventListener p1)
	{
		_0024gLb._0024ipd(p1);
	}

	public void _0024Ipd(IGamePlayerEventListener p1)
	{
		_0024gLb._0024Ipd(p1);
	}

	public void _0024jpd(Action<int> p1)
	{
		_0024gLb._0024jpd(p1);
	}

	public void _0024Jpd(Action<int> p1)
	{
		_0024gLb._0024Jpd(p1);
	}

	public void _0024kpd(Action<int, int> p1)
	{
		_0024gLb._0024kpd(p1);
	}

	public void _0024Kpd(Action<int, int> p1)
	{
		_0024gLb._0024Kpd(p1);
	}

	public void _0024lpd(Action<CurrencyType, long> p1)
	{
		_0024gLb._0024lpd(p1);
	}

	public void _0024Lpd(Action<CurrencyType, long> p1)
	{
		_0024gLb._0024Lpd(p1);
	}

	public void _0024mpd(Action<CurrencyType, long> p1)
	{
		_0024gLb._0024mpd(p1);
	}

	public void _0024Mpd(Action<CurrencyType, long> p1)
	{
		_0024gLb._0024Mpd(p1);
	}

	public void _0024npd(Action<int, int> p1)
	{
		_0024gLb._0024npd(p1);
	}

	public void _0024Npd(Action<int, int> p1)
	{
		_0024gLb._0024Npd(p1);
	}

	public void _0024opd(Action<DistrictType, PrestigeLevel> p1)
	{
		_0024gLb._0024opd(p1);
	}

	public void _0024Opd(Action<DistrictType, PrestigeLevel> p1)
	{
		_0024gLb._0024Opd(p1);
	}

	public void _0024ppd(Action<DistrictType> p1)
	{
		_0024gLb._0024ppd(p1);
	}

	public void _0024Ppd(Action<DistrictType> p1)
	{
		_0024gLb._0024Ppd(p1);
	}

	public void _0024qpd(Action<DistrictType> p1)
	{
		_0024gLb._0024qpd(p1);
	}

	public void _0024Qpd(Action<DistrictType> p1)
	{
		_0024gLb._0024Qpd(p1);
	}

	public void _0024rpd(Action p1)
	{
		_0024gLb._0024rpd(p1);
	}

	public void _0024Rpd(Action p1)
	{
		_0024gLb._0024Rpd(p1);
	}

	public void _0024spd(Action p1)
	{
		_0024gLb._0024spd(p1);
	}

	public void _0024Spd(Action p1)
	{
		_0024gLb._0024Spd(p1);
	}

	public void _0024tpd(Action<int> p1)
	{
		_0024gLb._0024tpd(p1);
	}

	public void _0024Tpd(Action<int> p1)
	{
		_0024gLb._0024Tpd(p1);
	}

	public void _0024upd(Action p1)
	{
		_0024gLb._0024upd(p1);
	}

	public void _0024Upd(Action p1)
	{
		_0024gLb._0024Upd(p1);
	}

	public void _0024vpd(Action<ILBProcessingDelegateMissionBase> p1)
	{
		_0024gLb._0024vpd(p1);
	}

	public void _0024Vpd(Action<ILBProcessingDelegateMissionBase> p1)
	{
		_0024gLb._0024Vpd(p1);
	}

	public void _0024wpd(Action<int, int, int> p1)
	{
		_0024gLb._0024wpd(p1);
	}

	public void _0024Wpd(Action<int, int, int> p1)
	{
		_0024gLb._0024Wpd(p1);
	}

	public void _0024xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1)
	{
		_0024gLb._0024xpd(p1);
	}

	public void _0024Xpd(Action<ILBGamePlayerProcessingMissionBase, bool> p1)
	{
		_0024gLb._0024Xpd(p1);
	}

	public void _0024ypd(Action p1)
	{
		_0024gLb._0024ypd(p1);
	}

	public void _0024Ypd(Action p1)
	{
		_0024gLb._0024Ypd(p1);
	}

	public void _0024zpd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024gLb._0024zpd(p1);
	}

	public void _0024Zpd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024gLb._0024Zpd(p1);
	}

	public void _0024aPd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1)
	{
		_0024gLb._0024aPd(p1);
	}

	public void _0024APd(Action<ILBGamePlayerProcessingMissionBase, int, int> p1)
	{
		_0024gLb._0024APd(p1);
	}

	public void _0024bPd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024gLb._0024bPd(p1);
	}

	public void _0024BPd(Action<ILBGamePlayerProcessingMissionBase> p1)
	{
		_0024gLb._0024BPd(p1);
	}

	public void _0024cPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1)
	{
		_0024gLb._0024cPd(p1);
	}

	public void _0024CPd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> p1)
	{
		_0024gLb._0024CPd(p1);
	}

	public void _0024dPd(Action<List<RandomEvent>> p1)
	{
		_0024gLb._0024dPd(p1);
	}

	public void _0024DPd(Action<List<RandomEvent>> p1)
	{
		_0024gLb._0024DPd(p1);
	}

	public void _0024ePd(Action<GameFunctionType> p1)
	{
		_0024gLb._0024ePd(p1);
	}

	public void _0024EPd(Action<GameFunctionType> p1)
	{
		_0024gLb._0024EPd(p1);
	}

	public void _0024fPd(Action p1)
	{
		_0024gLb._0024fPd(p1);
	}

	public void _0024FPd(Action p1)
	{
		_0024gLb._0024FPd(p1);
	}

	public void _0024gPd(Action p1)
	{
		_0024gLb._0024gPd(p1);
	}

	public void _0024GPd(Action p1)
	{
		_0024gLb._0024GPd(p1);
	}

	public void _0024hPd(Action<List<int>> p1)
	{
		_0024gLb._0024hPd(p1);
	}

	public void _0024HPd(Action<List<int>> p1)
	{
		_0024gLb._0024HPd(p1);
	}

	public void _0024iPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1)
	{
		_0024gLb._0024iPd(p1);
	}

	public void _0024IPd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> p1)
	{
		_0024gLb._0024IPd(p1);
	}

	public void _0024jPd(Action p1)
	{
		_0024gLb._0024jPd(p1);
	}

	public void _0024JPd(Action p1)
	{
		_0024gLb._0024JPd(p1);
	}

	public void _0024kPd(Action<UserSummary, bool> p1)
	{
		_0024gLb._0024kPd(p1);
	}

	public void _0024KPd(Action<UserSummary, bool> p1)
	{
		_0024gLb._0024KPd(p1);
	}

	public void _0024lPd(Action<List<ulong>> p1)
	{
		_0024gLb._0024lPd(p1);
	}

	public void _0024LPd(Action<List<ulong>> p1)
	{
		_0024gLb._0024LPd(p1);
	}

	public void _0024mPd(Action<BagItem> p1, ItemType p2, int p3)
	{
		_0024gLb._0024mPd(p1, p2, p3);
	}

	public void _0024MPd(Action<BagItem> p1, ItemType p2, int p3)
	{
		_0024gLb._0024MPd(p1, p2, p3);
	}

	public void _0024nPd(Action<int> p1)
	{
		_0024gLb._0024nPd(p1);
	}

	public void _0024NPd(Action<int> p1)
	{
		_0024gLb._0024NPd(p1);
	}

	public void _0024oPd(Action<DateTime> p1)
	{
		_0024gLb._0024oPd(p1);
	}

	public void _0024OPd(Action<DateTime> p1)
	{
		_0024gLb._0024OPd(p1);
	}

	public void _0024pPd(Action<int, bool> p1)
	{
		_0024gLb._0024pPd(p1);
	}

	public void _0024PPd(Action<int, bool> p1)
	{
		_0024gLb._0024PPd(p1);
	}

	public void _0024qPd(Action<int> p1)
	{
		_0024gLb._0024qPd(p1);
	}

	public void _0024QPd(Action<int> p1)
	{
		_0024gLb._0024QPd(p1);
	}

	public void _0024rPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024rPd(p1);
	}

	public void _0024RPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024RPd(p1);
	}

	public void _0024sPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024sPd(p1);
	}

	public void _0024SPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024SPd(p1);
	}

	public void _0024tPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024tPd(p1);
	}

	public void _0024TPd(Action<ILBOperationalActivityBase> p1)
	{
		_0024gLb._0024TPd(p1);
	}

	public void _0024uPd(Action<int, int> p1)
	{
		_0024gLb._0024uPd(p1);
	}

	public void _0024UPd(Action<int, int> p1)
	{
		_0024gLb._0024UPd(p1);
	}

	public void _0024vPd(Action<int, int, int> p1)
	{
		_0024gLb._0024vPd(p1);
	}

	public void _0024VPd(Action<int, int, int> p1)
	{
		_0024gLb._0024VPd(p1);
	}

	public void _0024wPd(Action<int> p1)
	{
		m_compHomeBase._0024Yhe(p1);
	}

	public void _0024WPd(Action<int> p1)
	{
		m_compHomeBase._0024zhe(p1);
	}

	public void _0024xPd(Action<HomeTravelEventTextProcess> p1)
	{
		_0024gLb._0024xPd(p1);
	}

	public void _0024XPd(Action<HomeTravelEventTextProcess> p1)
	{
		_0024gLb._0024XPd(p1);
	}

	public void _0024yPd(Action<int> p1)
	{
		_0024gLb._0024yPd(p1);
	}

	public void _0024YPd(Action<int> p1)
	{
		_0024gLb._0024YPd(p1);
	}

	public IPlayerBasicInfoDataContainerBase _0024WQd()
	{
		return _0024ELb._0024WQd();
	}

	public IWorldMapDataContainerBase _0024xQd()
	{
		return _0024ELb._0024xQd();
	}

	public bool _0024ZQe(int p1, int p2)
	{
		return _0024XQd()._0024bpE(p1, p2);
	}

	public void _0024are(Dictionary<int, List<int>> p1)
	{
		_0024HLb._0024are(p1);
	}

	public ICharacterDataContainerBase _0024XQd()
	{
		return _0024ELb._0024XQd();
	}

	public IBagDataContainerBase _0024yQd()
	{
		return _0024ELb._0024yQd();
	}

	public IRiftDataContainerBase _0024YQd()
	{
		return _0024ELb._0024YQd();
	}

	public IBattleDataContainerBase _0024zQd()
	{
		return _0024ELb._0024zQd();
	}

	public ISelectCardDataContainerBase _0024ZQd()
	{
		return _0024ELb._0024ZQd();
	}

	public IMailDataContainerBase _0024ard()
	{
		return _0024ELb._0024ard();
	}

	public IChatDataContainerBase _0024Ard()
	{
		return _0024ELb._0024Ard();
	}

	public IFriendDataContainerBase _0024brd()
	{
		return _0024ELb._0024brd();
	}

	public IDelegateMissionDataContainerBase _0024Brd()
	{
		return _0024ELb._0024Brd();
	}

	public IPrestigeDataContainerBase _0024crd()
	{
		return _0024ELb._0024crd();
	}

	public IEveryDaySignDataContainerBase _0024Crd()
	{
		return _0024ELb._0024Crd();
	}

	public IArenaDataContainerBase _0024drd()
	{
		return _0024ELb._0024drd();
	}

	public IPeakArenaDataContainerBase _0024Drd()
	{
		return _0024ELb._0024Drd();
	}

	public IPushDataContainerBase _0024erd()
	{
		return _0024ELb._0024erd();
	}

	public IMissionDataContainerBase _0024Erd()
	{
		return _0024ELb._0024Erd();
	}

	public IDataStatisticsDataContainerBase _0024frd()
	{
		return _0024ELb._0024frd();
	}

	public IFixedStoresDataContainerBase _0024Frd()
	{
		return _0024ELb._0024Frd();
	}

	public IRandomStoresDataContainerBase _0024grd()
	{
		return _0024ELb._0024grd();
	}

	public ISecretsDailyCopyDataContainerBase _0024Grd()
	{
		return _0024ELb._0024Grd();
	}

	public ISummaryDataContainerBase _0024hrd()
	{
		return _0024ELb._0024hrd();
	}

	public IBusinessCardDataContainerBase _0024Hrd()
	{
		return _0024ELb._0024Hrd();
	}

	public IUserSimpleInfoDataContainerBase _0024ird()
	{
		return _0024ELb._0024ird();
	}

	public ICharSimpleInfoDataContainerBase _0024Ird()
	{
		return _0024ELb._0024Ird();
	}

	public IComposeDataContainerBase _0024jrd()
	{
		return _0024ELb._0024jrd();
	}

	public ISurveyDataContainerBase _0024Jrd()
	{
		return _0024ELb._0024Jrd();
	}

	public ICampsiteDataContainerBase _0024krd()
	{
		return _0024ELb._0024krd();
	}

	public IDanmakuDataContainerBase _0024Krd()
	{
		return _0024ELb._0024Krd();
	}

	public IGuildDataContainerBase _0024lrd()
	{
		return _0024ELb._0024lrd();
	}

	public ICommentDataContainerBase _0024Lrd()
	{
		return _0024ELb._0024Lrd();
	}

	public IMountainDataContainerBase _0024mrd()
	{
		return _0024ELb._0024mrd();
	}

	public ICliqueManualDataContainerBase _0024Mrd()
	{
		return _0024ELb._0024Mrd();
	}

	public IAbysslChallengeDataContainerBase _0024BRd()
	{
		return _0024ELb._0024BRd();
	}

	public ISwordCompetitionDataContainerBase _0024cRd()
	{
		return _0024ELb._0024cRd();
	}

	public IRaffleDataContainerBase _0024CRd()
	{
		return _0024ELb._0024CRd();
	}

	public IShrineDataContainerBase _0024nrd()
	{
		return _0024ELb._0024nrd();
	}

	public IHalloweenDataContainerBase _0024Nrd()
	{
		return _0024ELb._0024Nrd();
	}

	public IOperationalActivityDataContainerBase _0024ord()
	{
		return _0024ELb._0024ord();
	}

	public IShareBookDataContainerBase _0024Ord()
	{
		return _0024ELb._0024Ord();
	}

	public IRankingListDataContainerBase _0024prd()
	{
		return _0024ELb._0024prd();
	}

	public IResourceDataContainerBase _0024Prd()
	{
		return _0024ELb._0024Prd();
	}

	public IGiftStoreDataContainerBase _0024qrd()
	{
		return _0024ELb._0024qrd();
	}

	public IRechargeStoreDataContainerBase _0024Qrd()
	{
		return _0024ELb._0024Qrd();
	}

	public IUnrealSeaDataContainerBase _0024rrd()
	{
		return _0024ELb._0024rrd();
	}

	public ITeamDataContainerBase _0024Rrd()
	{
		return _0024ELb._0024Rrd();
	}

	public IMotseTheoryDataContainerBase _0024srd()
	{
		return _0024ELb._0024srd();
	}

	public IExchangeStoreDataContainerBase _0024Srd()
	{
		return _0024ELb._0024Srd();
	}

	public IChasmDataContainerBase _0024trd()
	{
		return _0024ELb._0024trd();
	}

	public IOldRegionDataContainerBase _0024Trd()
	{
		return _0024ELb._0024Trd();
	}

	public IBuddhaDataContainerBase _0024urd()
	{
		return _0024ELb._0024urd();
	}

	public ISoulPlanDataContainerBase _0024Urd()
	{
		return _0024ELb._0024Urd();
	}

	public IActivityCampDataContainerBase _0024vrd()
	{
		return _0024ELb._0024vrd();
	}

	public IShilipoGameDataContainerBase _0024Vrd()
	{
		return _0024ELb._0024Vrd();
	}

	public IBossChallengeDataContainerBase _0024wrd()
	{
		return _0024ELb._0024wrd();
	}

	public IBattlePassDataContainerBase _0024Wrd()
	{
		return _0024ELb._0024Wrd();
	}

	public IDiceDataContainerBase _0024xrd()
	{
		return _0024ELb._0024xrd();
	}

	public IClimbTowerDataContainerBase _0024Xrd()
	{
		return _0024ELb._0024Xrd();
	}

	public IJiuruTowerDataContainerBase _0024yrd()
	{
		return _0024ELb._0024yrd();
	}

	public IFundDataContainerBase _0024Yrd()
	{
		return _0024ELb._0024Yrd();
	}

	public IGuildBattleDataContainerBase _0024zrd()
	{
		return _0024ELb._0024zrd();
	}

	public IHomeDataContainerBase _0024Zrd()
	{
		return _0024ELb._0024Zrd();
	}

	public IBaoQingTianDataContainerBase _0024aRd()
	{
		return _0024ELb._0024aRd();
	}

	public IBossChallengeExDataContainerBase _0024ARd()
	{
		return _0024ELb._0024ARd();
	}

	public ICliqueChallengeDataContainerBase _0024bRd()
	{
		return _0024ELb._0024bRd();
	}

	public IJewelryPlanDataContainerBase _0024dRd()
	{
		return _0024ELb._0024dRd();
	}

	public ITianDiZhanJiDataContainerBase _0024DRd()
	{
		return _0024ELb._0024DRd();
	}

	public ITianDiJourneyDataContainerBase _0024eRd()
	{
		return _0024ELb._0024eRd();
	}

	public ITearlessGateDataContainerBase _0024ERd()
	{
		return _0024ELb._0024ERd();
	}

	public IDunHuangMuralDataContainerBase _0024fRd()
	{
		return _0024ELb._0024fRd();
	}

	public IFaBaoDataContainerBase _0024gRd()
	{
		return _0024ELb._0024gRd();
	}

	public IFishDataContainerBase _0024FRd()
	{
		return _0024ELb._0024FRd();
	}

	public IYunShanDataContainerBase _0024GRd()
	{
		return _0024ELb._0024GRd();
	}

	public IBackFlowDataContainerBase _0024hRd()
	{
		return _0024ELb._0024hRd();
	}

	public IProgressRewardDataContainerBase _0024HRd()
	{
		return _0024ELb._0024HRd();
	}

	public ICustomizedCharacterDataContainerBase _0024iRd()
	{
		return _0024ELb._0024iRd();
	}

	public ISelfBuildSectDataContainerBase _0024IRd()
	{
		return _0024ELb._0024IRd();
	}

	public IPreviewLevelDataContainerBase _0024jRd()
	{
		return _0024ELb._0024jRd();
	}

	public ISouShenDataContainerBase _0024JRd()
	{
		return _0024ELb._0024JRd();
	}

	public IAppointDataContainerBase _0024kRd()
	{
		return _0024ELb._0024kRd();
	}

	public IXiyouDataContainerBase _0024KRd()
	{
		return _0024ELb._0024KRd();
	}

	public IEquipSeparatorDataContainerBase _0024lRd()
	{
		return _0024ELb._0024lRd();
	}

	public IStarShiftDataContainerBase _0024LRd()
	{
		return _0024ELb._0024LRd();
	}

	public IRiftReviewDataContainerBase _0024mRd()
	{
		return _0024ELb._0024mRd();
	}

	public IJiuruCompanionDataContainerBase _0024MRd()
	{
		return _0024ELb._0024MRd();
	}

	public IULRBoxDataContainerBase _0024nRd()
	{
		return _0024ELb._0024nRd();
	}

	public IFaBaoChallengeDataContainerBase _0024NRd()
	{
		return _0024ELb._0024NRd();
	}

	public IEightDiagramDataContainerBase _0024oRd()
	{
		return _0024ELb._0024oRd();
	}

	public IAbyssReappearDataContainerBase _0024ORd()
	{
		return _0024ELb._0024ORd();
	}

	public ICloudGalleryDataContainerBase _0024pRd()
	{
		return _0024ELb._0024pRd();
	}

	public IFengShenDataContainerBase _0024PRd()
	{
		return _0024ELb._0024PRd();
	}

	public ICrosswordDataContainerBase _0024qRd()
	{
		return _0024ELb._0024qRd();
	}

	public IHotSpringDataContainerBase _0024QRd()
	{
		return _0024ELb._0024QRd();
	}

	public ISelectWishJewelryDataContainerBase _0024rRd()
	{
		return _0024ELb._0024rRd();
	}

	public IGDTribulationDataContainerBase _0024RRd()
	{
		return _0024ELb._0024RRd();
	}

	public IRelicBattleDataContainerBase _0024sRd()
	{
		return _0024ELb._0024sRd();
	}

	public ICTriditionalStyleDataContainerBase _0024SRd()
	{
		return _0024ELb._0024SRd();
	}

	public IBotGameDataContainerBase _0024tRd()
	{
		return _0024ELb._0024tRd();
	}

	public IVoteDataContainerBase _0024TRd()
	{
		return _0024ELb._0024TRd();
	}

	public IJiuRuProDataContainerBase _0024uRd()
	{
		return _0024ELb._0024uRd();
	}

	public ICelebrityStoryDataContainerBase _0024URd()
	{
		return _0024ELb._0024URd();
	}

	public IStorySummaryDataContainerBase _0024vRd()
	{
		return _0024ELb._0024vRd();
	}

	public IOldWorldClassicDataContainerBase _0024VRd()
	{
		return _0024ELb._0024VRd();
	}

	public IRedPointDataContainerBase _0024wRd()
	{
		return _0024ELb._0024wRd();
	}

	public ISimulationGameDataContainerBase _0024WRd()
	{
		return _0024ELb._0024WRd();
	}

	public IWuDaoCupDataContainerBase _0024xRd()
	{
		return _0024ELb._0024xRd();
	}

	public ISixXuanXuDataContainerBase _0024XRd()
	{
		return _0024ELb._0024XRd();
	}

	public IMajorBattleFieldDataContainerBase _0024zRd()
	{
		return _0024ELb._0024zRd();
	}

	public ITaiWuXiShuaiDataContainerBase _0024yRd()
	{
		return _0024ELb._0024yRd();
	}

	public int _0024dXD()
	{
		return _0024GLb._0024dXD();
	}

	public void _0024DXD(int p1, ConfigDataWorldMapInfo p2)
	{
		_0024GLb._0024DXD(p1, p2);
	}

	public WayPointInfo _0024eXD(int p1)
	{
		return _0024GLb._0024eXD(p1);
	}

	public bool _0024EXD(int p1, out int p2)
	{
		return _0024GLb._0024EXD(p1, out p2);
	}

	public bool _0024fXD(int p1, int p2 = 0)
	{
		return _0024GLb._0024fXD(p1, p2);
	}

	public List<int> _0024FXD(int p1)
	{
		return _0024GLb._0024FXD(p1);
	}

	public List<int> _0024gXD(int p1)
	{
		return _0024GLb._0024gXD(p1);
	}

	public void _0024GXD(int p1)
	{
		_0024GLb._0024GXD(p1);
	}

	public bool _0024hXD(int p1, out int p2, out int p3)
	{
		return _0024GLb._0024hXD(p1, out p2, out p3);
	}

	public void _0024HXD(int p1, int p2)
	{
		_0024GLb._0024HXD(p1, p2);
	}

	public IChapter _0024iXD(int p1)
	{
		return _0024GLb._0024iXD(p1);
	}

	public bool _0024IXD(int p1, out int p2)
	{
		return _0024GLb._0024IXD(p1, out p2);
	}

	public void _0024jXD(int p1)
	{
		_0024GLb._0024jXD(p1);
	}

	public bool _0024JXD(int p1)
	{
		return _0024GLb._0024JXD(p1);
	}

	public WorldInfo _0024kXD(int p1)
	{
		return _0024GLb._0024kXD(p1);
	}

	public bool _0024KXD(int p1)
	{
		return _0024GLb._0024KXD(p1);
	}

	public IPointNode _0024lXD(int p1)
	{
		return _0024GLb._0024lXD(p1);
	}

	public bool _0024UmD(out int p1)
	{
		return _0024TLb._0024UmD(out p1);
	}

	public bool _0024vmD(List<BagItem> p1, out int p2)
	{
		return _0024TLb._0024vmD(p1, out p2);
	}

	public int _0024wmD()
	{
		return _0024TLb._0024wmD();
	}

	public int _0024WmD()
	{
		return _0024TLb._0024WmD();
	}

	public int _0024xmD()
	{
		return _0024TLb._0024xmD();
	}

	public int _0024XmD(CampType p1)
	{
		return _0024TLb._0024XmD(p1);
	}

	public bool _0024ymD(int p1, int p2, out int p3, int p4 = -1)
	{
		return _0024TLb._0024ymD(p1, p2, out p3, p4);
	}

	public bool _0024YmD(int p1, int p2, out int p3)
	{
		return _0024TLb._0024YmD(p1, p2, out p3);
	}

	public bool _0024zmD(int p1, out int p2)
	{
		return _0024TLb._0024zmD(p1, out p2);
	}

	public bool _0024CMD(int p1)
	{
		return _0024TLb._0024CMD(p1);
	}

	public bool _0024dMD(int p1)
	{
		return _0024TLb._0024dMD(p1);
	}

	public bool _0024DMD(int p1, out int p2)
	{
		return _0024TLb._0024DMD(p1, out p2);
	}

	public bool _0024eMD(int p1)
	{
		return _0024TLb._0024eMD(p1);
	}

	public bool _0024EMD(int p1)
	{
		return _0024TLb._0024EMD(p1);
	}

	public bool _0024fMD(int p1)
	{
		return _0024TLb._0024fMD(p1);
	}

	public bool _0024FMD(int p1, out int p2)
	{
		return _0024TLb._0024FMD(p1, out p2);
	}

	public void _0024gMD(int p1)
	{
		_0024TLb._0024gMD(p1);
	}

	public bool _0024ZmD(int p1)
	{
		return _0024TLb._0024ZmD(p1);
	}

	public bool _0024aMD(int p1, out int p2)
	{
		return _0024TLb._0024aMD(p1, out p2);
	}

	public int _0024AMD()
	{
		return _0024TLb._0024AMD();
	}

	public void _0024bMD(int p1)
	{
		_0024TLb._0024bMD(p1);
	}

	public bool _0024BMD(int p1)
	{
		return _0024TLb._0024BMD(p1);
	}

	public int _0024cMD()
	{
		return _0024TLb._0024cMD();
	}

	public bool _0024LXD(int p1, int p2, int p3, out int p4)
	{
		return _0024GLb._0024LXD(p1, p2, p3, out p4);
	}

	public bool _0024mXD(int p1, int p2)
	{
		return _0024GLb._0024mXD(p1, p2);
	}

	public void _0024MXD(RandomEvent p1)
	{
		_0024GLb._0024MXD(p1);
	}

	public bool _0024nXD(int p1, int p2, int p3, out int p4)
	{
		return _0024GLb._0024nXD(p1, p2, p3, out p4);
	}

	public bool _0024NXD(int p1, out int p2)
	{
		return _0024GLb._0024NXD(p1, out p2);
	}

	public bool _0024oXD(IDictionary<int, int> p1, out int p2)
	{
		return _0024GLb._0024oXD(p1, out p2);
	}

	public bool _0024cND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024cND(p1, p2, out p3);
	}

	public bool _0024hOD(int p1, int p2, int p3, out int p4)
	{
		return _0024HLb._0024hOD(p1, p2, p3, out p4);
	}

	public int _0024HOD(int p1, int p2, int p3)
	{
		return _0024HLb._0024HOD(p1, p2, p3);
	}

	public IList<ItemInfo> _0024iOD(int p1, int p2, int p3)
	{
		return _0024HLb._0024iOD(p1, p2, p3);
	}

	public void _0024IOD(int p1, int p2, int p3)
	{
		_0024HLb._0024IOD(p1, p2, p3);
	}

	public bool _0024qND(int p1, int p2, bool p3, out int p4, out int p5, out int p6)
	{
		return _0024HLb._0024qND(p1, p2, p3, out p4, out p5, out p6);
	}

	public bool _0024NoD(int p1, int p2, int p3, out int p4)
	{
		return _0024HLb._0024NoD(p1, p2, p3, out p4);
	}

	public bool _0024ooD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024ooD(p1, p2, out p3);
	}

	public void _0024OoD(int p1, int p2, int p3)
	{
		_0024HLb._0024OoD(p1, p2, p3);
	}

	public void _0024poD(int p1, int p2)
	{
		_0024HLb._0024poD(p1, p2);
	}

	public IEnumerable<KillEffectInfo> _0024PoD()
	{
		return _0024HLb._0024PoD();
	}

	public KillEffectInfo _0024qoD(int p1)
	{
		return _0024HLb._0024qoD(p1);
	}

	public void _0024QoD(int p1, int p2)
	{
		_0024HLb._0024QoD(p1, p2);
	}

	public void _0024roD(int p1, int p2)
	{
		_0024HLb._0024roD(p1, p2);
	}

	public bool _0024hoD(int p1, bool p2, ref int p3, int p4, out int p5)
	{
		return _0024HLb._0024hoD(p1, p2, ref p3, p4, out p5);
	}

	public int _0024GoD(int p1)
	{
		return _0024HLb._0024GoD(p1);
	}

	public bool _0024noD(int p1, out int p2)
	{
		return _0024HLb._0024noD(p1, out p2);
	}

	public bool _0024HoD(int p1, out int p2)
	{
		return _0024HLb._0024HoD(p1, out p2);
	}

	public void _0024ioD(int p1, InnerForceRefinedInfo p2)
	{
		_0024HLb._0024ioD(p1, p2);
	}

	public bool _0024IoD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024IoD(p1, p2, out p3);
	}

	public void _0024joD(int p1, int p2, bool p3)
	{
		_0024HLb._0024joD(p1, p2, p3);
	}

	public bool _0024JoD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024JoD(p1, p2, out p3);
	}

	public bool _0024koD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024koD(p1, p2, out p3);
	}

	public void _0024KoD(int p1, int p2)
	{
		_0024HLb._0024KoD(p1, p2);
	}

	public CharacterInfo _0024qnD(int p1)
	{
		return _0024HLb._0024qnD(p1);
	}

	public IStaticActor _0024snD(int p1)
	{
		return _0024HLb._0024snD(p1);
	}

	public IEnumerable<IStaticActor> _0024SnD()
	{
		return _0024HLb._0024SnD();
	}

	public IEnumerable<IStaticActor> _0024tnD(IEnumerable<int> p1)
	{
		return _0024HLb._0024tnD(p1);
	}

	public bool _0024TnD(Predicate<IStaticActor> p1, out List<IStaticActor> p2, bool p3 = false, IEnumerable<int> p4 = null)
	{
		return _0024HLb._0024TnD(p1, out p2, p3, p4);
	}

	public bool _0024vnD(int p1, out int p2)
	{
		return _0024HLb._0024vnD(p1, out p2);
	}

	public bool _0024VnD(int p1, out int p2)
	{
		return _0024HLb._0024VnD(p1, out p2);
	}

	public bool _0024NND(int p1, out int p2)
	{
		return _0024HLb._0024NND(p1, out p2);
	}

	public bool _0024oND(int p1, out int p2)
	{
		return _0024HLb._0024oND(p1, out p2);
	}

	public bool _0024ToD(int p1, bool p2, int p3, out int p4)
	{
		return _0024HLb._0024ToD(p1, p2, p3, out p4);
	}

	public bool _0024uoD(int p1, bool p2, int p3, out int p4)
	{
		return _0024HLb._0024uoD(p1, p2, p3, out p4);
	}

	public bool _0024SoD(int p1, bool p2, int p3, out int p4)
	{
		return _0024HLb._0024SoD(p1, p2, p3, out p4);
	}

	public bool _0024toD(int p1, bool p2, int p3, out int p4)
	{
		return _0024HLb._0024toD(p1, p2, p3, out p4);
	}

	public RiftBattleLevelInfo _0024OXD(int p1)
	{
		return _0024iLb._0024OXD(p1);
	}

	public bool _0024pXD(int p1, out int p2)
	{
		return _0024iLb._0024pXD(p1, out p2);
	}

	public bool _0024PXD(int p1, int p2, out int p3)
	{
		return _0024iLb._0024PXD(p1, p2, out p3);
	}

	public bool _0024qXD(int p1, int p2)
	{
		return _0024iLb._0024qXD(p1, p2);
	}

	public bool _0024QXD(int p1, int p2, out int p3)
	{
		return _0024iLb._0024QXD(p1, p2, out p3);
	}

	public bool _0024rXD(int p1, out int p2)
	{
		return _0024iLb._0024rXD(p1, out p2);
	}

	public bool _0024RXD(int p1, out int p2)
	{
		return _0024iLb._0024RXD(p1, out p2);
	}

	public bool _0024sXD(int p1)
	{
		return _0024iLb._0024sXD(p1);
	}

	public int _0024SXD(int p1)
	{
		return _0024iLb._0024SXD(p1);
	}

	public bool _0024tXD(int p1, List<BagItem> p2, out int p3)
	{
		return _0024iLb._0024tXD(p1, p2, out p3);
	}

	public bool _0024TXD(int p1)
	{
		return _0024iLb._0024TXD(p1);
	}

	public int _0024uXD()
	{
		return _0024iLb._0024uXD();
	}

	public int _0024UXD()
	{
		return _0024iLb._0024UXD();
	}

	public int _0024vXD()
	{
		return _0024iLb._0024vXD();
	}

	public int _0024VXD()
	{
		return _0024iLb._0024VXD();
	}

	public ConfigDataRiftUnrealSeaInfo _0024wXD()
	{
		return _0024iLb._0024wXD();
	}

	public bool _0024WXD(int p1)
	{
		return _0024iLb._0024WXD(p1);
	}

	public bool _0024xXD(int p1, out int p2)
	{
		return _0024iLb._0024xXD(p1, out p2);
	}

	public bool _0024YND(int p1, CharacterEquipType p2, out int p3)
	{
		return _0024HLb._0024YND(p1, p2, out p3);
	}

	public bool _0024zND(int p1, CharacterEquipType p2, out int p3)
	{
		return _0024HLb._0024zND(p1, p2, out p3);
	}

	public bool _0024ZND(int p1, long p2, bool p3, out int p4)
	{
		return _0024HLb._0024ZND(p1, p2, p3, out p4);
	}

	public bool _0024aoD(int p1, long p2, bool p3, out int p4)
	{
		return _0024HLb._0024aoD(p1, p2, p3, out p4);
	}

	public bool _0024AoD(int p1, CharacterEquipType p2, out int p3)
	{
		return _0024HLb._0024AoD(p1, p2, out p3);
	}

	public void _0024boD(int p1, CharacterEquipType p2)
	{
		_0024HLb._0024boD(p1, p2);
	}

	public bool _0024BoD(int p1, CharacterEquipType p2, int p3, out int p4)
	{
		return _0024HLb._0024BoD(p1, p2, p3, out p4);
	}

	public void _0024coD(int p1, CharacterEquipType p2, int p3)
	{
		_0024HLb._0024coD(p1, p2, p3);
	}

	public Dictionary<int, int> _0024CoD(int p1, CharacterEquipType p2, int p3)
	{
		return _0024HLb._0024CoD(p1, p2, p3);
	}

	public bool _0024doD(int p1, CharacterEquipType p2, int p3, out int p4)
	{
		return _0024HLb._0024doD(p1, p2, p3, out p4);
	}

	public bool _0024XXD(int p1, bool p2, DateTime p3, out SelectCardCostTypeResult p4, out int p5)
	{
		return _0024ILb._0024XXD(p1, p2, p3, out p4, out p5);
	}

	public bool _0024yXD(int p1, IReadOnlyList<int> p2, out int p3)
	{
		return _0024ILb._0024yXD(p1, p2, out p3);
	}

	public bool _0024YXD(int p1, out int p2)
	{
		return _0024ILb._0024YXD(p1, out p2);
	}

	public SelectCardCostTypeResult _0024zXD(int p1, bool p2, DateTime p3)
	{
		return _0024ILb._0024zXD(p1, p2, p3);
	}

	public bool _0024ZXD(int p1)
	{
		return _0024ILb._0024ZXD(p1);
	}

	public void _0024ayD(int p1)
	{
		_0024ILb._0024ayD(p1);
	}

	public DateTime _0024AyD(int p1)
	{
		return _0024ILb._0024AyD(p1);
	}

	public DateTime _0024byD(int p1)
	{
		return _0024ILb._0024byD(p1);
	}

	public bool _0024ByD(int p1)
	{
		return _0024ILb._0024ByD(p1);
	}

	public CardPoolInfo _0024cyD(int p1)
	{
		return _0024ILb._0024cyD(p1);
	}

	public bool _0024CyD(int p1, bool p2, int p3, int p4, out int p5)
	{
		return _0024ILb._0024CyD(p1, p2, p3, p4, out p5);
	}

	public int _0024dyD(int p1)
	{
		return _0024ILb._0024dyD(p1);
	}

	public int _0024DyD(int p1, int p2, int p3)
	{
		return _0024ILb._0024DyD(p1, p2, p3);
	}

	public void _0024eyD(int p1)
	{
		_0024ILb._0024eyD(p1);
	}

	public void _0024EyD(int p1, int p2, int p3)
	{
		_0024ILb._0024EyD(p1, p2, p3);
	}

	public bool _0024fyD(int p1, out int p2)
	{
		return _0024ILb._0024fyD(p1, out p2);
	}

	public bool _0024jOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024jOD(p1, p2, out p3);
	}

	public bool _0024JOD(int p1, int p2, ref int p3, out int p4)
	{
		return _0024HLb._0024JOD(p1, p2, ref p3, out p4);
	}

	public bool _0024kOD(int p1, out int p2)
	{
		return _0024HLb._0024kOD(p1, out p2);
	}

	public bool _0024KOD(int p1, out int p2)
	{
		return _0024HLb._0024KOD(p1, out p2);
	}

	public bool _0024lOD(int p1, long p2, int p3, out int p4)
	{
		return _0024HLb._0024lOD(p1, p2, p3, out p4);
	}

	public bool _0024LOD(int p1, long p2, int p3, out int p4, out IStaticActor p5, out SoulItemInfo p6)
	{
		return _0024HLb._0024LOD(p1, p2, p3, out p4, out p5, out p6);
	}

	public bool _0024mOD(int p1, long p2, int p3, out int p4)
	{
		return _0024HLb._0024mOD(p1, p2, p3, out p4);
	}

	public bool _0024MOD(int p1, long p2, out int p3)
	{
		return _0024HLb._0024MOD(p1, p2, out p3);
	}

	public bool _0024nOD(int p1, long p2, out int p3)
	{
		return _0024HLb._0024nOD(p1, p2, out p3);
	}

	public int _0024wnD()
	{
		return _0024HLb._0024wnD();
	}

	public bool _0024WnD(int p1, InnerPowerBranch p2, out int p3)
	{
		return _0024HLb._0024WnD(p1, p2, out p3);
	}

	public bool _0024xnD(int p1, int p2, InnerPowerBranch p3, out int p4)
	{
		return _0024HLb._0024xnD(p1, p2, p3, out p4);
	}

	public bool _0024XnD(int p1, InnerPowerBranch p2, out int p3)
	{
		return _0024HLb._0024XnD(p1, p2, out p3);
	}

	public void _0024ynD(int p1, InnerPowerBranch p2, int p3, bool p4 = false)
	{
		_0024HLb._0024ynD(p1, p2, p3, p4);
	}

	public Dictionary<int, int> _0024YnD(int p1, InnerPowerBranch p2, int p3, int p4)
	{
		return _0024HLb._0024YnD(p1, p2, p3, p4);
	}

	public bool _0024DoD(int p1, out int p2, out int p3)
	{
		return _0024HLb._0024DoD(p1, out p2, out p3);
	}

	public List<CharacterFastUpgradeInfo> _0024eoD(int p1)
	{
		return _0024HLb._0024eoD(p1);
	}

	public bool _0024EoD(int p1, int p2, out CharacterFastUpgradeInfo p3)
	{
		return _0024HLb._0024EoD(p1, p2, out p3);
	}

	public bool _0024foD(int p1, int p2, out CharacterFastUpgradeInfo p3, out int p4)
	{
		return _0024HLb._0024foD(p1, p2, out p3, out p4);
	}

	public bool _0024FoD(int p1, int p2, CharacterFastUpgradeInfo p3 = null)
	{
		return _0024HLb._0024FoD(p1, p2, p3);
	}

	public bool _0024goD(CharacterFastUpgradeInfo p1, IStaticActor p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4)
	{
		return _0024HLb._0024goD(p1, p2, out p3, out p4);
	}

	public bool _0024znD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024znD(p1, p2, out p3);
	}

	public bool _0024ZnD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024ZnD(p1, p2, out p3);
	}

	public bool _0024aND(int p1, int p2)
	{
		return _0024HLb._0024aND(p1, p2);
	}

	public bool _0024ZoD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024ZoD(p1, p2, out p3);
	}

	public void _0024aOD(int p1, int p2)
	{
		_0024HLb._0024aOD(p1, p2);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024AOD(int p1)
	{
		return _0024HLb._0024AOD(p1);
	}

	public bool _0024bOD(int p1, out int p2)
	{
		return _0024HLb._0024bOD(p1, out p2);
	}

	public void _0024BOD(int p1)
	{
		_0024HLb._0024BOD(p1);
	}

	public bool _0024cOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024cOD(p1, p2, out p3);
	}

	public void _0024COD(int p1, int p2)
	{
		_0024HLb._0024COD(p1, p2);
	}

	public bool _0024dOD(int p1, out int p2)
	{
		return _0024HLb._0024dOD(p1, out p2);
	}

	public List<CharacterFetterInfo> _0024nND()
	{
		return _0024HLb._0024nND();
	}

	public bool _0024DOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024DOD(p1, p2, out p3);
	}

	public bool _0024eOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024eOD(p1, p2, out p3);
	}

	public bool _0024EOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024EOD(p1, p2, out p3);
	}

	public bool _0024fOD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024fOD(p1, p2, out p3);
	}

	public bool _0024rND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024rND(p1, p2, out p3);
	}

	public bool _0024RND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024RND(p1, p2, out p3);
	}

	public IEnumerable<CharacterInfo> _0024UnD()
	{
		return _0024HLb._0024UnD();
	}

	public List<IStaticActor> _0024KND(int p1)
	{
		return _0024HLb._0024KND(p1);
	}

	public bool _0024lND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024lND(p1, p2, out p3);
	}

	public bool _0024LND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024LND(p1, p2, out p3);
	}

	public HashSet<int> _0024mND(int p1)
	{
		return _0024HLb._0024mND(p1);
	}

	public bool _0024END(int p1)
	{
		return _0024HLb._0024END(p1);
	}

	public bool _0024fND(int p1)
	{
		return _0024HLb._0024fND(p1);
	}

	public bool _0024FND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024FND(p1, p2, out p3);
	}

	public void _0024gND(int p1, out int p2, out int p3)
	{
		_0024HLb._0024gND(p1, out p2, out p3);
	}

	public int _0024FyD(int p1)
	{
		return _0024HLb._0024FOD(p1);
	}

	public int _0024gyD(int p1)
	{
		return _0024HLb._0024gOD(p1);
	}

	public IStaticActorPool _0024GND(int p1, int p2, BattleType p3 = BattleType.BattleType_None)
	{
		return _0024HLb._0024GND(p1, p2, p3);
	}

	public bool _0024hND(int p1)
	{
		return _0024HLb._0024hND(p1);
	}

	public int _0024HND(int p1)
	{
		return _0024HLb._0024HND(p1);
	}

	public int _0024iND()
	{
		return _0024HLb._0024iND();
	}

	public int _0024IND()
	{
		return _0024HLb._0024IND();
	}

	public int _0024jND()
	{
		return _0024HLb._0024jND();
	}

	public int _0024JND()
	{
		return _0024HLb._0024JND();
	}

	public int _0024kND()
	{
		return _0024HLb._0024kND();
	}

	public CharacterFetterInfo _0024MND(int p1)
	{
		return _0024HLb._0024MND(p1);
	}

	public bool _0024tND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4)
	{
		return _0024HLb._0024tND(p1, p2, p3, out p4);
	}

	public bool _0024TND(int p1, DivineWeaponEnhanceGroupType p2, int p3, out int p4)
	{
		return _0024HLb._0024TND(p1, p2, p3, out p4);
	}

	public bool _0024uND(int p1, int p2, out int p3)
	{
		return _0024HLb._0024uND(p1, p2, out p3);
	}

	public void _0024UND(int p1, int p2, List<int> p3, bool p4)
	{
		_0024HLb._0024UND(p1, p2, p3, p4);
	}

	public void _0024vND(int p1, int p2)
	{
		_0024HLb._0024vND(p1, p2);
	}

	public bool _0024VND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4, out int p5)
	{
		return _0024HLb._0024VND(p1, p2, p3, p4, out p5);
	}

	public void _0024wND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		_0024HLb._0024wND(p1, p2, p3, p4);
	}

	public List<ItemInfo> _0024WND(int p1, DivineWeaponEnhanceGroupType p2, int p3, int p4)
	{
		return _0024HLb._0024WND(p1, p2, p3, p4);
	}

	public bool _0024nID(long p1, List<long> p2, List<BagItem> p3)
	{
		return _0024jLb._0024nID(p1, p2, p3);
	}

	public bool _0024WID(List<long> p1, out int p2)
	{
		return _0024jLb._0024WID(p1, out p2);
	}

	public bool _0024xID(List<long> p1, out int p2)
	{
		return _0024jLb._0024xID(p1, out p2);
	}

	public bool _0024ZID(long p1)
	{
		return _0024jLb._0024ZID(p1);
	}

	public int _0024ajD(long p1)
	{
		return _0024jLb._0024ajD(p1);
	}

	public int _0024yiD(long p1)
	{
		return _0024jLb._0024yiD(p1);
	}

	public bool _0024GID(IEnumerable<long> p1, bool p2)
	{
		return _0024jLb._0024GID(p1, p2);
	}

	public bool _0024hID(IEnumerable<long> p1, bool p2, out int p3)
	{
		return _0024jLb._0024hID(p1, p2, out p3);
	}

	public bool _0024AjD(Rarity p1, int p2, out int p3)
	{
		return _0024jLb._0024AjD(p1, p2, out p3);
	}

	public void _0024bjD(Rarity p1, int p2)
	{
		_0024jLb._0024bjD(p1, p2);
	}

	public int _0024VID(List<long> p1)
	{
		return _0024jLb._0024VID(p1);
	}

	public int _0024uID(List<long> p1)
	{
		return _0024jLb._0024uID(p1);
	}

	public int _0024UID(List<BagItem> p1)
	{
		return _0024jLb._0024UID(p1);
	}

	public T _0024liD<T>(ItemType p1, int p2) where T : BagItem
	{
		return _0024jLb._0024liD<T>(p1, p2);
	}

	public T _0024LiD<T>(long p1) where T : BagItem
	{
		return _0024jLb._0024LiD<T>(p1);
	}

	public IEnumerable<T> _0024miD<T>(ItemType p1) where T : BagItem
	{
		return _0024jLb._0024miD<T>(p1);
	}

	public IEnumerable<T> _0024MiD<T>(ItemType p1, int p2) where T : BagItem
	{
		return _0024jLb._0024MiD<T>(p1, p2);
	}

	public IEnumerable<T> _0024niD<T>() where T : BagItem
	{
		return _0024jLb._0024niD<T>();
	}

	public IEnumerable<T> _0024NiD<T>(ItemFunType p1) where T : BagItem
	{
		return _0024jLb._0024NiD<T>(p1);
	}

	public bool _0024UiD(IEnumerable<ItemInfo> p1)
	{
		return _0024jLb._0024UiD(p1);
	}

	public bool _0024viD(ItemInfo p1)
	{
		return _0024jLb._0024viD(p1);
	}

	public T _0024ViD<T>(ItemType p1, int p2) where T : BagItem
	{
		return _0024jLb._0024ViD<T>(p1, p2);
	}

	public IEnumerable<T> _0024wiD<T>() where T : BagItem
	{
		return _0024jLb._0024wiD<T>();
	}

	public bool _0024NID(SoulItemInfo p1, out int p2)
	{
		return _0024jLb._0024NID(p1, out p2);
	}

	public int _0024oID(SoulItemInfo p1, int p2, bool p3 = false)
	{
		return _0024jLb._0024oID(p1, p2, p3);
	}

	public bool _0024aID(List<int> p1, out List<BagItem> p2, out long p3, out int p4)
	{
		return _0024jLb._0024aID(p1, out p2, out p3, out p4);
	}

	public bool _0024TiD()
	{
		return _0024jLb._0024TiD();
	}

	public void _0024piD(long p1, GameFunctionType p2, string p3 = null)
	{
		_0024jLb._0024piD(p1, p2, p3);
	}

	public void _0024QiD(ItemInfo p1, GameFunctionType p2, string p3 = null)
	{
		_0024jLb._0024QiD(p1, p2, p3);
	}

	public void _0024PiD(BagItem p1, GameFunctionType p2, string p3 = null, Dictionary<string, object> p4 = null)
	{
		_0024jLb._0024PiD(p1, p2, p3, p4);
	}

	public bool _0024SID(long p1, int p2, out int p3)
	{
		return _0024jLb._0024SID(p1, p2, out p3);
	}

	public bool _0024tID(long p1, out int p2)
	{
		return _0024jLb._0024tID(p1, out p2);
	}

	public bool _0024TID(List<long> p1, int p2, out int p3)
	{
		return _0024jLb._0024TID(p1, p2, out p3);
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024RID()
	{
		return _0024jLb._0024RID();
	}

	public void _0024sID()
	{
		_0024jLb._0024sID();
	}

	public void _0024OID(List<SoulRemakeWaitSelectItemInfo> p1)
	{
		_0024jLb._0024OID(p1);
	}

	public bool _0024pID(long p1, out int p2)
	{
		return _0024jLb._0024pID(p1, out p2);
	}

	public int _0024PID()
	{
		return _0024jLb._0024PID();
	}

	public void _0024qID(int p1)
	{
		_0024jLb._0024qID(p1);
	}

	public void _0024QID(long p1, int p2)
	{
		_0024jLb._0024QID(p1, p2);
	}

	public void _0024rID(long p1)
	{
		_0024jLb._0024rID(p1);
	}

	public bool _0024HID(ItemType p1, int p2, int p3)
	{
		return _0024jLb._0024HID(p1, p2, p3);
	}

	public bool _0024iID(ItemType p1, int p2, int p3, out int p4, out int p5)
	{
		return _0024jLb._0024iID(p1, p2, p3, out p4, out p5);
	}

	public bool _0024BjD(long p1, bool p2, out int p3)
	{
		return _0024jLb._0024BjD(p1, p2, out p3);
	}

	public bool _0024cjD(IEnumerable<long> p1, bool p2)
	{
		return _0024jLb._0024cjD(p1, p2);
	}

	public bool _0024djD(IEnumerable<long> p1, bool p2, out int p3)
	{
		return _0024jLb._0024djD(p1, p2, out p3);
	}

	public int _0024IID(ItemType p1, int p2)
	{
		return _0024jLb._0024IID(p1, p2);
	}

	public bool _0024jID(int p1, out int p2)
	{
		return _0024jLb._0024jID(p1, out p2);
	}

	public void _0024JID(int p1)
	{
		_0024jLb._0024JID(p1);
	}

	public bool _0024kID(int p1, int p2, out int p3)
	{
		return _0024jLb._0024kID(p1, p2, out p3);
	}

	public void _0024KID(int p1, DateTime p2, int p3)
	{
		_0024jLb._0024KID(p1, p2, p3);
	}

	public int _0024lID()
	{
		return _0024jLb._0024lID();
	}

	public DateTime _0024LID(int p1)
	{
		return _0024jLb._0024LID(p1);
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024mID()
	{
		return _0024jLb._0024mID();
	}

	public int _0024DjD(SoulItemInfo p1, int p2)
	{
		return _0024jLb._0024DjD(p1, p2);
	}

	public bool _0024AID(int p1, bool p2, out int p3)
	{
		return _0024jLb._0024AID(p1, p2, out p3);
	}

	public void _0024ojD(out List<BagItem> p1, out List<ItemInfo> p2)
	{
		_0024jLb._0024ojD(out p1, out p2);
	}

	public List<ItemInfo> _0024ejD(int p1, int p2, bool p3, out int p4)
	{
		return _0024jLb._0024ejD(p1, p2, p3, out p4);
	}

	public bool _0024EjD(List<long> p1, List<int> p2, bool p3, out int p4, out List<ItemInfo> p5, out int p6)
	{
		return _0024jLb._0024EjD(p1, p2, p3, out p4, out p5, out p6);
	}

	public List<SoulItemInfo> _0024OjD(int p1, List<PropertiesId> p2, bool p3, bool p4 = false)
	{
		return _0024jLb._0024OjD(p1, p2, p3, p4);
	}

	public bool _0024bID(int p1, int p2, out int p3)
	{
		return _0024jLb._0024bID(p1, p2, out p3);
	}

	public bool _0024GyD(Mail p1, out int p2)
	{
		return _0024JLb._0024GyD(p1, out p2);
	}

	public List<Mail> _0024hyD()
	{
		return _0024JLb._0024hyD();
	}

	public Mail _0024HyD(ulong p1)
	{
		return _0024JLb._0024HyD(p1);
	}

	public bool _0024iyD(ulong p1, out int p2)
	{
		return _0024JLb._0024iyD(p1, out p2);
	}

	public bool _0024IyD(ulong p1, out int p2, bool p3 = true)
	{
		return _0024JLb._0024IyD(p1, out p2, p3);
	}

	public void _0024jyD(ulong p1)
	{
		_0024JLb._0024jyD(p1);
	}

	public bool _0024JyD(out int p1)
	{
		return _0024JLb._0024JyD(out p1);
	}

	public bool _0024ZOD(ChatChannelType p1, out int p2)
	{
		return _0024kLb._0024ZOD(p1, out p2);
	}

	public void _0024apD(ChatChannelType p1, string p2 = null, string p3 = null)
	{
		_0024kLb._0024apD(p1, p2, p3);
	}

	public DateTime _0024ApD()
	{
		return _0024kLb._0024ApD();
	}

	public string _0024bpD()
	{
		return _0024kLb._0024bpD();
	}

	public bool _0024BpD()
	{
		return _0024kLb._0024BpD();
	}

	public bool _0024cpD()
	{
		return _0024kLb._0024cpD();
	}

	public void _0024CpD(int p1, DateTime p2, string p3 = "")
	{
		_0024kLb._0024CpD(p1, p2, p3);
	}

	public void _0024dpD()
	{
		_0024kLb._0024dpD();
	}

	public string _0024DpD()
	{
		return _0024kLb._0024DpD();
	}

	public void _0024epD(string p1, int p2, string p3)
	{
		_0024kLb._0024epD(p1, p2, p3);
	}

	public List<string> _0024EpD()
	{
		return _0024kLb._0024EpD();
	}

	public void _0024fpD(string p1)
	{
		_0024kLb._0024fpD(p1);
	}

	public bool _0024GXd(string p1)
	{
		return _0024KLb._0024GXd(p1);
	}

	public uint _0024jvD()
	{
		return _0024KLb._0024jvD();
	}

	public uint _0024JvD(uint p1)
	{
		return _0024KLb._0024JvD(p1);
	}

	public void _0024kvD(string p1)
	{
		_0024KLb._0024kvD(p1);
	}

	public BusinessCardInfoSet _0024KvD()
	{
		return _0024KLb._0024KvD();
	}

	public void _0024GvD(string p1)
	{
		_0024KLb._0024GvD(p1);
	}

	public bool _0024hvD(string p1, out int p2)
	{
		return _0024KLb._0024hvD(p1, out p2);
	}

	public bool _0024HvD(string p1)
	{
		return _0024KLb._0024HvD(p1);
	}

	public bool _0024ivD(string p1)
	{
		return _0024KLb._0024ivD(p1);
	}

	public bool _0024IvD(string p1, out int p2)
	{
		return _0024KLb._0024IvD(p1, out p2);
	}

	public bool _0024lvD(Dictionary<BusinessCardDisPlayCharacterSite, int> p1, out int p2)
	{
		return _0024KLb._0024lvD(p1, out p2);
	}

	public bool _0024LvD(string p1, out int p2)
	{
		return _0024KLb._0024LvD(p1, out p2);
	}

	public void _0024mvD(string p1)
	{
		_0024KLb._0024mvD(p1);
	}

	public void _0024PXd(int p1)
	{
		_0024KLb._0024PXd(p1);
	}

	public bool _0024MvD(string p1, out int p2)
	{
		return _0024KLb._0024MvD(p1, out p2);
	}

	public bool _0024nvD(string p1)
	{
		return _0024KLb._0024nvD(p1);
	}

	public void _0024NvD(string p1)
	{
		_0024KLb._0024NvD(p1);
	}

	public bool _0024ovD(out int p1)
	{
		return _0024KLb._0024ovD(out p1);
	}

	public bool _0024pvD(CoupletsScrollType p1, int p2, int p3, out int p4)
	{
		return _0024KLb._0024pvD(p1, p2, p3, out p4);
	}

	public bool _0024PvD(out int p1)
	{
		return _0024KLb._0024PvD(out p1);
	}

	public bool _0024qvD(int p1, out int p2)
	{
		return _0024KLb._0024qvD(p1, out p2);
	}

	public bool _0024QvD(out int p1)
	{
		return _0024KLb._0024QvD(out p1);
	}

	public bool _0024rvD(string p1, int p2, out int p3)
	{
		return _0024KLb._0024rvD(p1, p2, out p3);
	}

	public CoupletsInfo _0024RvD()
	{
		return _0024KLb._0024RvD();
	}

	public IEnumerable<int> _0024svD()
	{
		return _0024KLb._0024svD();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024SvD()
	{
		return _0024KLb._0024SvD();
	}

	public int _0024tvD()
	{
		return _0024KLb._0024tvD();
	}

	public IEnumerable<ReceiveWordInfo> _0024TvD()
	{
		return _0024KLb._0024TvD();
	}

	public IEnumerable<int> _0024uvD()
	{
		return _0024KLb._0024uvD();
	}

	public IEnumerable<string> _0024UvD()
	{
		return _0024KLb._0024UvD();
	}

	public bool _0024vvD(string p1)
	{
		return _0024KLb._0024vvD(p1);
	}

	public int _0024VvD()
	{
		return _0024KLb._0024VvD();
	}

	public void _0024wvD(int p1)
	{
		_0024KLb._0024wvD(p1);
	}

	public void _0024WvD(List<ReceiveWordInfo> p1)
	{
		_0024KLb._0024WvD(p1);
	}

	public void _0024xvD(int p1, List<ReceiveWordInfo> p2)
	{
		_0024KLb._0024xvD(p1, p2);
	}

	public int _0024XvD()
	{
		return _0024KLb._0024XvD();
	}

	public List<int> _0024yvD()
	{
		return _0024KLb._0024yvD();
	}

	public bool _0024YvD(List<int> p1, out int p2)
	{
		return _0024KLb._0024YvD(p1, out p2);
	}

	public bool _0024zvD(string p1, int p2, out int p3)
	{
		return _0024KLb._0024zvD(p1, p2, out p3);
	}

	public bool _0024ZvD(string p1, int p2, out int p3)
	{
		return _0024KLb._0024ZvD(p1, p2, out p3);
	}

	public long _0024aVD(long p1)
	{
		return _0024KLb._0024aVD(p1);
	}

	public int _0024AVD()
	{
		return _0024KLb._0024AVD();
	}

	public int _0024xQD()
	{
		return _0024lLb._0024xQD();
	}

	public int _0024WQD()
	{
		return _0024lLb._0024WQD();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024yQD()
	{
		return _0024lLb._0024yQD();
	}

	public ILBProcessingDelegateMissionBase _0024YQD(int p1)
	{
		return _0024lLb._0024YQD(p1);
	}

	public int _0024urD()
	{
		return _0024lLb._0024urD();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024UrD()
	{
		return _0024lLb._0024UrD();
	}

	public PendingDelegateMissionInfo _0024zQD(int p1)
	{
		return _0024lLb._0024zQD(p1);
	}

	public bool _0024ErD(int p1, bool p2, List<int> p3, out bool p4, out int p5)
	{
		return _0024lLb._0024ErD(p1, p2, p3, out p4, out p5);
	}

	public bool _0024IrD(int p1, out int p2)
	{
		return _0024lLb._0024IrD(p1, out p2);
	}

	public bool _0024frD(int p1, out int p2)
	{
		return _0024lLb._0024frD(p1, out p2);
	}

	public List<int> _0024FrD(int p1)
	{
		return _0024lLb._0024FrD(p1);
	}

	public bool _0024grD(int p1, out int p2)
	{
		return _0024lLb._0024grD(p1, out p2);
	}

	public bool _0024GrD(int p1, out int p2)
	{
		return _0024lLb._0024GrD(p1, out p2);
	}

	public bool _0024erD(int p1)
	{
		return _0024lLb._0024erD(p1);
	}

	public bool _0024CrD(int p1)
	{
		return _0024lLb._0024CrD(p1);
	}

	public bool _0024ryB(int p1, out int p2)
	{
		return _0024lLb._0024rrD(p1, out p2);
	}

	public void _0024drD(int p1)
	{
		_0024lLb._0024drD(p1);
	}

	public bool _0024hrD(List<DelegateAcceptCondInfo> p1, List<int> p2)
	{
		return _0024lLb._0024hrD(p1, p2);
	}

	public List<WaitCooperateDelegateMissionInfo> _0024HrD()
	{
		return _0024lLb._0024HrD();
	}

	public WaitCooperateDelegateMissionInfo _0024irD(int p1)
	{
		return _0024lLb._0024irD(p1);
	}

	public bool _0024jrD(int p1, out int p2)
	{
		return _0024lLb._0024jrD(p1, out p2);
	}

	public void _0024JrD(int p1)
	{
		_0024lLb._0024JrD(p1);
	}

	public bool _0024krD(string p1, int p2, out int p3)
	{
		return _0024lLb._0024krD(p1, p2, out p3);
	}

	public bool _0024KrD(int p1, out int p2)
	{
		return _0024lLb._0024KrD(p1, out p2);
	}

	public void _0024lrD(int p1, ulong p2)
	{
		_0024lLb._0024lrD(p1, p2);
	}

	public bool _0024LrD(int p1, out int p2)
	{
		return _0024lLb._0024LrD(p1, out p2);
	}

	public void _0024mrD(int p1, ulong p2)
	{
		_0024lLb._0024mrD(p1, p2);
	}

	public bool _0024MrD(int p1, out int p2)
	{
		return _0024lLb._0024MrD(p1, out p2);
	}

	public bool _0024nrD(int p1)
	{
		return _0024lLb._0024nrD(p1);
	}

	public int _0024NrD()
	{
		return _0024lLb._0024NrD();
	}

	public int _0024orD()
	{
		return _0024lLb._0024orD();
	}

	public bool _0024srD(int p1, int p2, out int p3)
	{
		return _0024lLb._0024srD(p1, p2, out p3);
	}

	public int _0024SrD(ConfigDataDelegateMissionInfo p1, List<int> p2)
	{
		return _0024lLb._0024SrD(p1, p2);
	}

	public bool _0024BrD(int p1)
	{
		return _0024lLb._0024BrD(p1);
	}

	public List<int> _0024crD(int p1)
	{
		return _0024lLb._0024crD(p1);
	}

	public int _0024kyD(DistrictType p1)
	{
		return _0024LLb._0024kyD(p1);
	}

	public PrestigeLevel _0024KyD(DistrictType p1)
	{
		return _0024LLb._0024KyD(p1);
	}

	public bool _0024lyD(DistrictType p1)
	{
		return _0024LLb._0024lyD(p1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024LyD()
	{
		return _0024LLb._0024LyD();
	}

	public DateTime _0024ttD()
	{
		return _0024mLb._0024ttD();
	}

	public int _0024TtD()
	{
		return _0024mLb._0024TtD();
	}

	public bool _0024utD()
	{
		return _0024mLb._0024utD();
	}

	public bool _0024nHD(out int p1)
	{
		return _0024nLb._0024nHD(out p1);
	}

	public ArenaPlayerInfo _0024lHD()
	{
		return _0024nLb._0024lHD();
	}

	public ArenaBattleInfo _0024sHD()
	{
		return _0024nLb._0024sHD();
	}

	public ArenaBattleInfo _0024hHD()
	{
		return _0024nLb._0024hHD();
	}

	public bool _0024SHD()
	{
		return _0024nLb._0024SHD();
	}

	public bool _0024LHD(out int p1)
	{
		return _0024nLb._0024LHD(out p1);
	}

	public int _0024mHD()
	{
		return _0024nLb._0024mHD();
	}

	public void _0024MHD(int p1)
	{
		_0024nLb._0024MHD(p1);
	}

	public bool _0024dHD(ArenaDefensiveInfo p1, out int p2)
	{
		return _0024nLb._0024dHD(p1, out p2);
	}

	public List<ArenaBattleReportInfo> _0024DHD()
	{
		return _0024nLb._0024DHD();
	}

	public int _0024eHD()
	{
		return _0024nLb._0024eHD();
	}

	public DateTime _0024EHD()
	{
		return _0024nLb._0024EHD();
	}

	public void _0024oHD(ArenaDefensiveInfo p1)
	{
		_0024nLb._0024oHD(p1);
	}

	public void _0024gHD(int p1)
	{
		_0024nLb._0024gHD(p1);
	}

	public int _0024OHD()
	{
		return _0024nLb._0024OHD();
	}

	public int _0024tHD()
	{
		return _0024nLb._0024tHD();
	}

	public int _0024THD()
	{
		return _0024nLb._0024THD();
	}

	public bool _0024uHD(out int p1)
	{
		return _0024nLb._0024uHD(out p1);
	}

	public ConfigDataArenaTicketPriceInfo _0024VHD()
	{
		return _0024nLb._0024VHD();
	}

	public bool _0024iHD()
	{
		return _0024nLb._0024iHD();
	}

	public void _0024wHD(int p1, int p2, List<int> p3)
	{
		_0024nLb._0024wHD(p1, p2, p3);
	}

	public void _0024WHD()
	{
		_0024nLb._0024WHD();
	}

	public ArenaDefensiveInfo _0024vHD()
	{
		return _0024nLb._0024vHD();
	}

	public void _0024IHD(int p1)
	{
		_0024nLb._0024IHD(p1);
	}

	public void _0024XHD(int p1)
	{
		_0024nLb._0024XHD(p1);
	}

	public void _0024yHD(int p1)
	{
		_0024nLb._0024yHD(p1);
	}

	public int _0024pHD()
	{
		return _0024nLb._0024pHD();
	}

	public bool _0024PHD(ulong p1, out int p2)
	{
		return _0024nLb._0024PHD(p1, out p2);
	}

	public void _0024qHD(ulong p1)
	{
		_0024nLb._0024qHD(p1);
	}

	public int _0024xHD()
	{
		return _0024nLb._0024xHD();
	}

	public void _0024BiD(ArenaBattleReportInfo p1, int p2, ushort p3)
	{
		_0024nLb._0024BiD(p1, p2, p3);
	}

	public ArenaBattleReportInfo _0024jHD(ulong p1)
	{
		return _0024nLb._0024jHD(p1);
	}

	public bool _0024ciD(ulong p1, out int p2)
	{
		return _0024nLb._0024ciD(p1, out p2);
	}

	public void _0024CiD(ulong p1)
	{
		_0024nLb._0024CiD(p1);
	}

	public DateTime _0024kHD()
	{
		return _0024nLb._0024kHD();
	}

	public DateTime _0024fHD()
	{
		return _0024nLb._0024fHD();
	}

	public bool _0024JHD()
	{
		return _0024nLb._0024JHD();
	}

	public bool _0024myD(bool p1, SystemPushType p2, out int p3)
	{
		return _0024oLb._0024myD(p1, p2, out p3);
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024MyD()
	{
		return _0024OLb._0024MyD();
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024nyD(MissionType p1)
	{
		return _0024OLb._0024nyD(p1);
	}

	public IEnumerable<int> _0024NyD()
	{
		return _0024OLb._0024NyD();
	}

	public ILBGamePlayerProcessingMissionBase _0024oyD(int p1)
	{
		return _0024OLb._0024oyD(p1);
	}

	public void _0024OyD(IEnumerable<GlobalMissionInfo> p1)
	{
		_0024OLb._0024OyD(p1);
	}

	public DateTime _0024pyD()
	{
		return _0024OLb._0024pyD();
	}

	public bool _0024PyD()
	{
		return _0024OLb._0024PyD();
	}

	public bool _0024qyD(int p1, bool p2, out int p3)
	{
		return _0024OLb._0024qyD(p1, p2, out p3);
	}

	public bool _0024QyD(out int p1)
	{
		return _0024OLb._0024QyD(out p1);
	}

	public bool _0024ryD(int p1, out int p2)
	{
		return _0024OLb._0024ryD(p1, out p2);
	}

	public GameFunctionType _0024Czd(MissionType p1)
	{
		return _0024OLb._0024Czd(p1);
	}

	public bool _0024RyD(int p1, out int p2)
	{
		return _0024OLb._0024RyD(p1, out p2);
	}

	public void _0024syD(int p1)
	{
		_0024OLb._0024syD(p1);
	}

	public virtual int _0024cGD()
	{
		throw new NotImplementedException("GetFriendNums");
	}

	public int _0024SyD(PrestigeLevel p1)
	{
		int num = 0;
		foreach (DistrictPrestigeInfo item in _0024LLb._0024LyD())
		{
			if (_0024LLb._0024KyD(item.m_districtType) >= p1)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024tyD(int p1)
	{
		return _0024OLb._0024tyD(p1);
	}

	public bool _0024TyD(int p1)
	{
		return _0024OLb._0024TyD(p1);
	}

	public bool _0024uyD(int p1)
	{
		return _0024OLb._0024oyD(p1)?._0024ije() ?? false;
	}

	public bool _0024UyD(int p1, out int p2)
	{
		return _0024OLb._0024kIe(p1, out p2);
	}

	public bool _0024vyD(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo != null)
		{
			return _0024jLb._0024YiD(configDataItemInfo.ItemType, p1, p2);
		}
		return false;
	}

	public int _0024VyD(Rarity p1, int p2)
	{
		int num = 0;
		foreach (SoulItemInfo item in _0024jLb._0024niD<SoulItemInfo>())
		{
			if (item.Level >= p2)
			{
				ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.m_itemId);
				if (configDataItemInfo != null && (p1 == Rarity.Rarity_None || configDataItemInfo.Rarity == p1))
				{
					num++;
				}
			}
		}
		return num;
	}

	public IEnumerable<BagItem> _0024wyD(Predicate<BagItem> p1)
	{
		IEnumerable<BagItem> enumerable = _0024jLb._0024niD<BagItem>();
		if (p1 == null)
		{
			return enumerable;
		}
		List<BagItem> list = new List<BagItem>();
		foreach (BagItem item in enumerable)
		{
			if (p1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024WyD(int p1)
	{
		return (from keyValuePair in _0024jLb._0024mID()
			select ConfigDataLoader.Instance.GetConfigDataItemInfo(keyValuePair.Key)).Count((ConfigDataItemInfo configDataItemInfo) => configDataItemInfo.Rarity == (Rarity)p1);
	}

	public IEnumerable<WayPointChapterInfo> _0024xyD(Predicate<WayPointChapterInfo> p1)
	{
		IEnumerable<WayPointChapterInfo> enumerable = _0024GLb._0024Lre();
		if (p1 == null)
		{
			return enumerable;
		}
		List<WayPointChapterInfo> list = new List<WayPointChapterInfo>();
		foreach (WayPointChapterInfo item in enumerable)
		{
			if (p1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024XyD(int p1)
	{
		return _0024iLb._0024gme(p1);
	}

	public int _0024yyD()
	{
		return _0024FLb._0024eKD().Count();
	}

	public int _0024YyD()
	{
		return _0024FLb._0024fKD().Count();
	}

	public IEnumerable<IStaticActor> _0024zyD(Predicate<IStaticActor> p1)
	{
		IEnumerable<IStaticActor> enumerable = _0024HLb._0024SnD();
		if (p1 == null)
		{
			return enumerable;
		}
		List<IStaticActor> list = new List<IStaticActor>();
		foreach (IStaticActor item in enumerable)
		{
			if (p1(item))
			{
				list.Add(item);
			}
		}
		return list;
	}

	public int _0024ZyD()
	{
		return _0024NLb._0024ZyD();
	}

	public int _0024aYD()
	{
		return _0024NLb._0024aYD();
	}

	public bool _0024AYD(int p1, out int p2)
	{
		return _0024NLb._0024AYD(p1, out p2);
	}

	public void _0024bYD()
	{
		_0024NLb._0024bYD();
	}

	public void _0024BYD()
	{
		_0024NLb._0024BYD();
	}

	public bool _0024cYD()
	{
		return _0024NLb._0024cYD();
	}

	public void _0024CYD(int p1)
	{
		_0024NLb._0024CYD(p1);
	}

	public int _0024dYD()
	{
		return _0024NLb._0024dYD();
	}

	public int _0024DYD()
	{
		return _0024NLb._0024DYD();
	}

	public void _0024eYD(int p1)
	{
		_0024NLb._0024eYD(p1);
	}

	public int _0024EYD()
	{
		return _0024NLb._0024EYD();
	}

	public int _0024fYD()
	{
		return _0024NLb._0024fYD();
	}

	public int _0024FYD()
	{
		return _0024NLb._0024FYD();
	}

	public bool _0024gYD(ulong p1)
	{
		return _0024NLb._0024gYD(p1);
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024GYD()
	{
		return _0024NLb._0024GYD();
	}

	public void _0024hYD(PeakArenaBattleDataInfo p1)
	{
		_0024NLb._0024hYD(p1);
	}

	public bool _0024HYD(int p1, int p2, out int p3)
	{
		return _0024NLb._0024HYD(p1, p2, out p3);
	}

	public bool _0024iYD(List<int> p1, out int p2)
	{
		return _0024NLb._0024iYD(p1, out p2);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024IYD()
	{
		return _0024NLb._0024IYD();
	}

	public PeakArenaPlayerSeasonInfo _0024jYD(int p1)
	{
		return _0024NLb._0024jYD(p1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024JYD()
	{
		return _0024NLb._0024JYD();
	}

	public PeakArenaCharacterTotalInfo _0024kYD(int p1)
	{
		return _0024NLb._0024kYD(p1);
	}

	public PeakArenaAchieveInfo _0024KYD()
	{
		return _0024NLb._0024KYD();
	}

	public int _0024lYD(int p1)
	{
		return _0024iLb._0024Gme(p1);
	}

	public int _0024LYD()
	{
		return _0024iLb._0024hme();
	}

	public int _0024mYD()
	{
		return _0024Lmb._0024Epe();
	}

	public int _0024MYD(int p1, int p2)
	{
		ICliqueChallenge cliqueChallenge = _0024kmb._0024oPD();
		Func<ICollection<int>, int> func = (ICollection<int> collection) =>
		{
			int num2 = 0;
			if (p2 == -1)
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
					if (configDataCliqueChallengeLevelInfo2.CliqueType == (CliqueChallengeCliqueType)p2)
					{
						IList<int> starsToTargetCliqueLevelsWithoutEventLevel2 = ConfigDataLoader.Instance.GetStarsToTargetCliqueLevelsWithoutEventLevel(configDataCliqueChallengeLevelInfo2.CliqueType, configDataCliqueChallengeLevelInfo2.LevelType, item2);
						num2 += starsToTargetCliqueLevelsWithoutEventLevel2.Count;
					}
				}
			}
			return num2;
		};
		int num = 0;
		if (p1 == -1)
		{
			foreach (CliqueChallengeMode item3 in Enum.GetValues(typeof(CliqueChallengeMode)).Cast<CliqueChallengeMode>())
			{
				Dictionary<CliqueChallengeCliqueType, int> passDictByMode = cliqueChallenge.GetPassDictByMode(item3);
				num += func(passDictByMode.Values);
			}
			return num;
		}
		Dictionary<CliqueChallengeCliqueType, int> passDictByMode2 = cliqueChallenge.GetPassDictByMode((CliqueChallengeMode)p1);
		return func(passDictByMode2.Values);
	}

	public int _0024nYD(MissionType p1)
	{
		int num = (from p2 in _0024OLb._0024NyD()
			select ConfigDataLoader.Instance.GetConfigDataMissionInfo(p2) into configDataMissionInfo
			where configDataMissionInfo != null
			select configDataMissionInfo).Count((ConfigDataMissionInfo configDataMissionInfo) => configDataMissionInfo.MissionType == p1);
		IEnumerable<ILBGamePlayerProcessingMissionBase> source = _0024OLb._0024nyD(p1);
		return num + source.Count((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024ije());
	}

	public bool _0024NYD(SecretsCopyType p1, int p2)
	{
		switch (p1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeLevelInfo())
			{
				ConfigDataCreateLifeLevelInfo value2 = item.Value;
				if (value2.MonsterLevel == p2 && !_0024RLb._0024AzD(SecretsCopyType.SecretsCopyType_CreateLife, value2.ID))
				{
					return false;
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightLevelInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightLevelInfo())
			{
				ConfigDataSpiritLightLevelInfo value = item2.Value;
				if (value.MonsterLevel == p2 && !_0024RLb._0024AzD(SecretsCopyType.SecretsCopyType_SpiritLight, value.ID))
				{
					return false;
				}
			}
			break;
		}
		return true;
	}

	public int _0024oYD()
	{
		return Enumerable.Count(_0024MLb._0024sKd());
	}

	public bool _0024OYD(int p1)
	{
		return _0024OLb._0024OYD(p1);
	}

	public bool _0024pYD(ILBGamePlayerProcessingMissionBase p1)
	{
		return _0024OLb._0024pYD(p1);
	}

	public int _0024PYD(int p1)
	{
		return _0024OLb._0024PYD(p1);
	}

	public NoviceStageStatus _0024qYD(int p1, int p2)
	{
		return _0024OLb._0024qYD(p1, p2);
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024QYD(int p1)
	{
		return _0024OLb._0024QYD(p1);
	}

	public List<int> _0024rYD(int p1)
	{
		return _0024OLb._0024rYD(p1);
	}

	public DateTime _0024RYD()
	{
		return _0024OLb._0024RYD();
	}

	public bool _0024sYD()
	{
		return _0024OLb._0024sYD();
	}

	public int _0024SYD()
	{
		return _0024OLb._0024SYD();
	}

	public bool _0024tYD(int p1, int p2, out int p3)
	{
		return _0024OLb._0024tYD(p1, p2, out p3);
	}

	public int _0024TYD()
	{
		return _0024OLb._0024TYD();
	}

	public int _0024uYD()
	{
		return _0024OLb._0024uYD();
	}

	public int _0024UYD(int p1)
	{
		return _0024OLb._0024UYD(p1);
	}

	public DateTime _0024vYD()
	{
		return _0024OLb._0024vYD();
	}

	public bool _0024VYD(int p1, out ILBGamePlayerProcessingMissionBase p2, out int p3, bool p4 = true, bool p5 = false)
	{
		return _0024OLb._0024VYD(p1, out p2, out p3, p4, p5);
	}

	public long _0024oQD(StatisticalDataType p1)
	{
		return _0024pLb._0024oQD(p1);
	}

	public long _0024OQD(StatisticalDataType p1, int p2)
	{
		return _0024pLb._0024OQD(p1, p2);
	}

	public void _0024pQD(StatisticalDataType p1, long p2)
	{
		_0024pLb._0024pQD(p1, p2);
	}

	public void _0024PQD(StatisticalDataType p1, int p2, long p3)
	{
		_0024pLb._0024PQD(p1, p2, p3);
	}

	public void _0024vQD(StatisticalDataType p1)
	{
		_0024pLb._0024vQD(p1);
	}

	public void _0024VQD(StatisticalDataType p1)
	{
		_0024pLb._0024VQD(p1);
	}

	public long _0024qQD(StatisticalDataType p1)
	{
		return _0024pLb._0024qQD(p1);
	}

	public long _0024QQD(StatisticalDataType p1, int p2)
	{
		return _0024pLb._0024QQD(p1, p2);
	}

	public long _0024rQD(int p1, CharStatisticalDataType p2)
	{
		return _0024pLb._0024rQD(p1, p2);
	}

	public long _0024RQD(int p1, CharStatisticalDataType p2, int p3)
	{
		return _0024pLb._0024RQD(p1, p2, p3);
	}

	public void _0024sQD(int p1, CharStatisticalDataType p2, long p3)
	{
		_0024pLb._0024sQD(p1, p2, p3);
	}

	public void _0024SQD(int p1, CharStatisticalDataType p2, int p3, long p4)
	{
		_0024pLb._0024SQD(p1, p2, p3, p4);
	}

	public void _0024tQD(int p1)
	{
		_0024pLb._0024tQD(p1);
	}

	public FixedStore _0024fvD(int p1)
	{
		return _0024qLb._0024fvD(p1);
	}

	public bool _0024RyB(FixedStore p1, FixedStoreItem p2, int p3, DateTime p4, out int p5, int p6 = 0)
	{
		return _0024qLb._0024FvD(p1, p2, p3, p4, out p5);
	}

	public BattleType _0024kKd()
	{
		return _0024MLb._0024kKd();
	}

	public int _0024KKd(int p1)
	{
		return _0024MLb._0024KKd(p1);
	}

	public int[] _0024lKd()
	{
		return _0024MLb._0024lKd();
	}

	public void _0024LKd(BattleType p1, params int[] p2)
	{
		_0024MLb._0024LKd(p1, p2);
	}

	public int _0024mKd()
	{
		return _0024MLb._0024mKd();
	}

	public void _0024MKd(int p1)
	{
		_0024MLb._0024MKd(p1);
	}

	public ControllerId _0024nKd()
	{
		return _0024MLb._0024nKd();
	}

	public bool _0024NKd(ControllerId p1)
	{
		return _0024MLb._0024NKd(p1);
	}

	public void _0024oKd(ControllerId p1)
	{
		_0024MLb._0024oKd(p1);
	}

	public virtual void _0024OKd(string p1, string p2, bool p3, CharInstanceInfo p4, long p5)
	{
		_0024MLb._0024OKd(p1, p2, p3, p4, p5);
	}

	public bool _0024QKd(out int p1)
	{
		return _0024MLb._0024QKd(out p1);
	}

	public void _0024RKd()
	{
		_0024MLb._0024RKd();
	}

	public List<int> _0024sKd()
	{
		return _0024MLb._0024sKd();
	}

	public List<int> _0024SKd()
	{
		return _0024MLb._0024SKd();
	}

	public BattleFormationArchiveInfo _0024tKd(BattleFormationArchiveType p1)
	{
		return _0024MLb._0024tKd(p1);
	}

	public void _0024TKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5)
	{
		_0024MLb._0024TKd(p1, p2, p3, p4, p5);
	}

	public int _0024uKd()
	{
		return _0024MLb._0024uKd();
	}

	public bool _0024UKd(BattleFormationArchiveType p1, IEnumerable<int> p2, int p3, IEnumerable<int> p4, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> p5, out int p6)
	{
		return _0024MLb._0024UKd(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024vKd(BattleRecord p1, out int p2, out BattleResultStatInfo p3)
	{
		return _0024MLb._0024vKd(p1, out p2, out p3);
	}

	public BattleBase _0024Nld(BattleType p1, IPropertiesCalculaterPool p2 = null)
	{
		return _0024MLb._0024Nld(p1, p2);
	}

	public ulong _0024VKd()
	{
		return _0024MLb._0024VKd();
	}

	public void _0024wKd(ulong p1)
	{
		_0024MLb._0024wKd(p1);
	}

	public bool _0024WKd()
	{
		return _0024MLb._0024WKd();
	}

	public void _0024xKd(bool p1)
	{
		_0024MLb._0024xKd(p1);
	}

	public PlayerEnvironmentInfo _0024gld(BattleType p1, params int[] p2)
	{
		return _0024MLb._0024gld(p1, p2);
	}

	public IEnumerable<int> _0024Gld(BattleType p1, params int[] p2)
	{
		return _0024MLb._0024Gld(p1, p2);
	}

	public void _0024hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<int> p3, out List<int> p4)
	{
		_0024MLb._0024hld(p1, p2, out p3, out p4);
	}

	public void _0024Hld(BattleType p1, List<PlayerTeamBattleFormationInfo> p2, out List<ParticularBufInfo> p3, out List<ParticularBufInfo> p4)
	{
		_0024MLb._0024Hld(p1, p2, out p3, out p4);
	}

	public void _0024ild(BattleType p1, out Dictionary<int, int> p2, out Dictionary<int, int> p3, out Dictionary<int, int> p4, out Dictionary<int, int> p5)
	{
		_0024MLb._0024ild(p1, out p2, out p3, out p4, out p5);
	}

	public IEnumerable<int> _0024XKd(BattleType p1)
	{
		return _0024MLb._0024XKd(p1);
	}

	public ISouShenProviderForBattle _0024mld(BattleType p1)
	{
		return _0024MLb._0024mld(p1);
	}

	public ICustomizedFaBaoProviderForBattle _0024nld(BattleType p1)
	{
		return _0024MLb._0024nld(p1);
	}

	public bool _0024maD(int p1, out RandomStore p2, out int p3)
	{
		return _0024QLb._0024maD(p1, out p2, out p3);
	}

	public bool _0024wYD(RandomStore p1, out int p2)
	{
		return _0024QLb._0024wYD(p1, out p2);
	}

	public bool _0024WYD(RandomStoreItem p1, out int p2)
	{
		return _0024QLb._0024WYD(p1, out p2);
	}

	public int _0024xYD()
	{
		return _0024QLb._0024xYD();
	}

	public bool _0024dVD(GameFunctionType p1, out int p2)
	{
		return _0024rLb._0024dVD(p1, out p2);
	}

	public bool _0024DVD(GameFunctionType p1)
	{
		return _0024rLb._0024DVD(p1);
	}

	public bool _0024iwD(string p1, out int p2, out List<BagItem> p3)
	{
		return _0024PLb._0024iwD(p1, out p2, out p3);
	}

	public bool _0024XYD(SecretsCopyType p1)
	{
		return _0024RLb._0024XYD(p1);
	}

	public List<int> _0024yYD(SecretsCopyType p1)
	{
		return _0024RLb._0024yYD(p1);
	}

	public bool _0024YYD(SecretsCopyType p1, int p2)
	{
		return _0024RLb._0024YYD(p1, p2);
	}

	public List<int> _0024zYD(SecretsCopyType p1)
	{
		return _0024RLb._0024zYD(p1);
	}

	public bool _0024ZYD(SecretsCopyType p1, int p2, out int p3, int p4 = 0)
	{
		return _0024RLb._0024ZYD(p1, p2, out p3, p4);
	}

	public bool _0024azD(SecretsCopyType p1, int p2, bool p3, out int p4)
	{
		return _0024RLb._0024azD(p1, p2, p3, out p4);
	}

	public bool _0024AzD(SecretsCopyType p1, int p2)
	{
		return _0024RLb._0024AzD(p1, p2);
	}

	public int _0024bzD(SecretsCopyType p1)
	{
		return _0024RLb._0024bzD(p1);
	}

	public int _0024BzD(SecretsCopyType p1)
	{
		return _0024RLb._0024BzD(p1);
	}

	public int _0024czD()
	{
		return _0024RLb._0024czD();
	}

	public int _0024CzD()
	{
		return _0024RLb._0024CzD();
	}

	public int _0024dzD(SecretsCopyType p1)
	{
		return _0024RLb._0024dzD(p1);
	}

	public int _0024DzD(SecretsCopyType p1)
	{
		return _0024RLb._0024DzD(p1);
	}

	public bool _0024ezD(SecretsCopyType p1, int p2)
	{
		return _0024RLb._0024ezD(p1, p2);
	}

	public int _0024EzD(int p1)
	{
		return _0024RLb._0024EzD(p1);
	}

	public SecretsDailyCopyCalcConfigInfo _0024fzD(SecretsCopyType p1, int p2)
	{
		return _0024RLb._0024fzD(p1, p2);
	}

	public void _0024FzD(SecretsCopyType p1)
	{
		_0024RLb._0024FzD(p1);
	}

	public bool _0024gzD(int p1, int p2, out int p3)
	{
		return _0024RLb._0024gzD(p1, p2, out p3);
	}

	public bool _0024GzD(out int p1, out int p2)
	{
		return _0024RLb._0024GzD(out p1, out p2);
	}

	public bool _0024hzD(out int p1, out int p2)
	{
		return _0024RLb._0024hzD(out p1, out p2);
	}

	public BusinessCard _0024HzD()
	{
		return _0024sLb._0024HzD();
	}

	public UserSummary _0024izD()
	{
		return _0024sLb._0024izD();
	}

	public PlayerBusinessCardInfo _0024IzD()
	{
		return _0024sLb._0024IzD();
	}

	public void _0024jzD(string p1)
	{
		_0024sLb._0024jzD(p1);
	}

	public void _0024JzD(List<int> p1)
	{
		_0024sLb._0024JzD(p1);
	}

	public void _0024syB(int p1)
	{
		_0024sLb._0024Bpe(p1);
	}

	public int _0024kzD()
	{
		return _0024sLb._0024kzD();
	}

	public void _0024KzD(IList<KeyValuePair<int, DateTime>> p1)
	{
		_0024sLb._0024KzD(p1);
	}

	public void _0024lzD(IDictionary<Rarity, int> p1)
	{
		_0024sLb._0024lzD(p1);
	}

	public void _0024LzD(BusinessCard p1)
	{
		_0024sLb._0024LzD(p1);
	}

	public bool CanComposeItem(int p1, int p2, out int p3)
	{
		return _0024SLb.CanComposeItem(p1, p2, out p3);
	}

	public bool ComposeItem(int p1, int p2, List<BagItem> p3, out int p4)
	{
		return _0024SLb.ComposeItem(p1, p2, p3, out p4);
	}

	public bool CanTripodSelect(int p1, bool p2, out int p3)
	{
		return _0024SLb.CanTripodSelect(p1, p2, out p3);
	}

	public int GetWakanCount()
	{
		return _0024SLb.GetWakanCount();
	}

	public int GetSelectedTimes()
	{
		return _0024SLb.GetSelectedTimes();
	}

	public bool CanSoulDecompose(List<Rarity> p1, bool p2, out int p3)
	{
		return _0024SLb.CanSoulDecompose(p1, p2, out p3);
	}

	public List<BagItem> OnSoulDecompose(List<Rarity> p1, bool p2)
	{
		return _0024SLb.OnSoulDecompose(p1, p2);
	}

	public List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> p1, bool p2)
	{
		return _0024SLb.GetCanDecomposeSouls(p1, p2);
	}

	public List<BagItem> CalcSoulDecomposeOutput(List<Rarity> p1, bool p2)
	{
		return _0024SLb.CalcSoulDecomposeOutput(p1, p2);
	}

	public bool _0024mzD(GameFunctionType p1, int p2, TeamSetting p3, out int p4)
	{
		return _0024tLb._0024mzD(p1, p2, p3, out p4);
	}

	public virtual bool _0024MzD(GameFunctionType p1, int p2, out int p3)
	{
		return _0024tLb._0024MzD(p1, p2, out p3);
	}

	public bool _0024nzD(GameFunctionType p1, int p2, int p3, out int p4)
	{
		return _0024tLb._0024nzD(p1, p2, p3, out p4);
	}

	public List<TeamViewInfo> _0024NzD(GameFunctionType p1, int p2, int p3)
	{
		return _0024tLb._0024NzD(p1, p2, p3);
	}

	public TeamSimpleInfo _0024ozD()
	{
		return _0024tLb._0024ozD();
	}

	public void _0024KDD()
	{
		_0024tLb._0024KDD();
	}

	public int _0024OzD()
	{
		return _0024tLb._0024OzD();
	}

	public bool _0024pzD()
	{
		return _0024tLb._0024pzD();
	}

	public TeamSummary _0024PzD(GameFunctionType p1, int p2)
	{
		return _0024tLb._0024PzD(p1, p2);
	}

	public bool _0024qzD()
	{
		return _0024tLb._0024qzD();
	}

	public void _0024QzD(bool p1)
	{
		_0024tLb._0024QzD(p1);
	}

	public bool _0024BQD(ConditionInfo p1, out int p2)
	{
		return _0024uLb._0024BQD(p1, out p2);
	}

	public bool _0024cQD(List<ConditionInfo> p1, out int p2)
	{
		return _0024uLb._0024cQD(p1, out p2);
	}

	public bool _0024rzD(int p1, out int p2)
	{
		return _0024ULb._0024rzD(p1, out p2);
	}

	public void _0024RzD(int p1, bool p2)
	{
		_0024ULb._0024RzD(p1, p2);
	}

	public bool _0024MQD()
	{
		return _0024vLb._0024MQD();
	}

	public bool _0024nQD(BattleType p1, int p2, out int p3)
	{
		return _0024vLb._0024nQD(p1, p2, out p3);
	}

	public bool _0024NQD(BattleType p1, int p2, PostDanmakuEntry p3, out int p4)
	{
		return _0024vLb._0024NQD(p1, p2, p3, out p4);
	}

	public bool _0024szD()
	{
		return _0024VLb._0024szD();
	}

	public ulong _0024SzD()
	{
		return _0024VLb._0024SzD();
	}

	public void _0024tzD(ulong p1)
	{
		_0024VLb._0024tzD(p1);
	}

	public void _0024TzD()
	{
		_0024VLb._0024TzD();
	}

	public void _0024uzD()
	{
		_0024VLb._0024uzD();
	}

	public bool _0024UzD(out int p1)
	{
		return _0024VLb._0024UzD(out p1);
	}

	public void _0024vzD()
	{
		_0024VLb._0024vzD();
	}

	public bool _0024VzD(out int p1)
	{
		return _0024VLb._0024VzD(out p1);
	}

	public DateTime _0024wzD()
	{
		return _0024VLb._0024wzD();
	}

	public bool _0024WzD(int p1, int p2, out int p3)
	{
		return _0024VLb._0024WzD(p1, p2, out p3);
	}

	public bool _0024xzD(int p1, List<int> p2, out int p3)
	{
		return _0024VLb._0024xzD(p1, p2, out p3);
	}

	public bool _0024XzD(int p1, List<int> p2, out int p3, out int p4)
	{
		return _0024VLb._0024XzD(p1, p2, out p3, out p4);
	}

	public int _0024yzD(int p1, List<int> p2)
	{
		return _0024VLb._0024yzD(p1, p2);
	}

	public bool _0024YzD(out int p1)
	{
		return _0024VLb._0024YzD(out p1);
	}

	public void _0024zzD()
	{
		_0024VLb._0024zzD();
	}

	public void _0024ZzD()
	{
		_0024VLb._0024ZzD();
	}

	public void _0024aZD()
	{
		_0024VLb._0024aZD();
	}

	public void _0024AZD()
	{
		_0024VLb._0024AZD();
	}

	public IEnumerable<GuildInviteInfo> _0024bZD()
	{
		return _0024VLb._0024bZD();
	}

	public GuildInviteInfo _0024BZD(ulong p1)
	{
		return _0024VLb._0024BZD(p1);
	}

	public bool _0024cZD(ulong p1, out int p2)
	{
		return _0024VLb._0024cZD(p1, out p2);
	}

	public bool _0024CZD(GuildInviteInfo p1)
	{
		return _0024VLb._0024CZD(p1);
	}

	public bool _0024dZD(ulong p1, out int p2)
	{
		return _0024VLb._0024dZD(p1, out p2);
	}

	public bool _0024DZD(out int p1)
	{
		return _0024VLb._0024DZD(out p1);
	}

	public bool _0024eZD(ulong p1, out int p2)
	{
		return _0024VLb._0024eZD(p1, out p2);
	}

	public void _0024EZD(bool p1, ulong p2)
	{
		_0024VLb._0024EZD(p1, p2);
	}

	public void _0024fZD(ulong p1)
	{
		_0024VLb._0024fZD(p1);
	}

	public bool _0024FZD(out int p1)
	{
		return _0024VLb._0024FZD(out p1);
	}

	public bool _0024WqD(int p1, out int p2)
	{
		return _0024wLb._0024WqD(p1, out p2);
	}

	public bool _0024xqD(int p1, ulong p2, out int p3)
	{
		return _0024wLb._0024xqD(p1, p2, out p3);
	}

	public bool _0024XqD(int p1, out int p2)
	{
		return _0024wLb._0024XqD(p1, out p2);
	}

	public bool _0024yqD()
	{
		return _0024wLb._0024yqD();
	}

	public bool _0024lqD(int p1)
	{
		return _0024xLb._0024lqD(p1);
	}

	public void _0024NqD(int p1)
	{
		_0024xLb._0024NqD(p1);
	}

	public void _0024gZD(int p1)
	{
		_0024WLb._0024gZD(p1);
	}

	public void _0024GZD(int p1, List<BagItem> p2)
	{
		_0024WLb._0024GZD(p1, p2);
	}

	public void _0024hZD(int p1)
	{
		_0024WLb._0024hZD(p1);
	}

	public void _0024HZD(List<BagItem> p1)
	{
		_0024WLb._0024HZD(p1);
	}

	public void _0024iZD(int p1)
	{
		_0024WLb._0024iZD(p1);
	}

	public void _0024IZD(List<BagItem> p1)
	{
		_0024WLb._0024IZD(p1);
	}

	public void _0024jZD(MountainBattleBeforeChoice p1, bool p2, List<BagItem> p3)
	{
		_0024WLb._0024jZD(p1, p2, p3);
	}

	public void _0024JZD(int p1)
	{
		_0024WLb._0024JZD(p1);
	}

	public void _0024kZD()
	{
		_0024WLb._0024kZD();
	}

	public bool _0024KZD()
	{
		return _0024WLb._0024KZD();
	}

	public DateTime _0024lZD()
	{
		return _0024WLb._0024lZD();
	}

	public void _0024EGD(DateTime p1)
	{
		_0024WLb._0024EGD(p1);
	}

	public IEnumerable<int> _0024LZD()
	{
		return _0024WLb._0024LZD();
	}

	public List<int> _0024mZD()
	{
		return _0024WLb._0024mZD();
	}

	public bool _0024MZD()
	{
		return _0024WLb._0024MZD();
	}

	public bool _0024nZD(out int p1, out int p2, out List<int> p3)
	{
		return _0024WLb._0024nZD(out p1, out p2, out p3);
	}

	public int _0024NZD()
	{
		return _0024XLb._0024NZD();
	}

	public int _0024oZD()
	{
		return _0024XLb._0024oZD();
	}

	public bool _0024OZD(out int p1)
	{
		return _0024XLb._0024OZD(out p1);
	}

	public bool _0024pZD(out int p1)
	{
		return _0024XLb._0024pZD(out p1);
	}

	public bool _0024PZD(out int p1)
	{
		return _0024XLb._0024PZD(out p1);
	}

	public bool _0024qZD(out int p1)
	{
		return _0024XLb._0024qZD(out p1);
	}

	public void _0024QZD()
	{
		_0024XLb._0024QZD();
	}

	public bool _0024rZD(int p1, out int p2)
	{
		return _0024XLb._0024rZD(p1, out p2);
	}

	public List<int> _0024RZD()
	{
		return _0024XLb._0024RZD();
	}

	public int _0024sZD()
	{
		return _0024XLb._0024sZD();
	}

	public bool _0024SZD(int p1, out int p2)
	{
		return _0024yLb._0024SZD(p1, out p2);
	}

	public void _0024tZD(int p1)
	{
		_0024yLb._0024tZD(p1);
	}

	public void _0024TZD(bool p1, int p2, BattleRecord p3, BattleStatisticsInfo p4)
	{
		_0024yLb._0024TZD(p1, p2, p3, p4);
	}

	public bool _0024uZD(int p1, out int p2)
	{
		return _0024yLb._0024uZD(p1, out p2);
	}

	public void _0024UZD(int p1)
	{
		_0024yLb._0024UZD(p1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024vZD()
	{
		return _0024YLb._0024vZD();
	}

	public IEnumerable<ILBOperationalActivityBase> _0024VZD(OperationalActivityType p1)
	{
		return _0024YLb._0024VZD(p1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024wZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2)
	{
		return _0024YLb._0024wZD(p1, p2);
	}

	public ILBOperationalActivityBase _0024WZD(OperationalActivityType p1, ActivtyOpenLimitFlag p2)
	{
		return _0024YLb._0024WZD(p1, p2);
	}

	public ILBOperationalActivityBase _0024xZD(ulong p1)
	{
		return _0024YLb._0024xZD(p1);
	}

	public ILBOperationalActivityBase _0024XZD(int p1, Predicate<ILBOperationalActivityBase> p2 = null)
	{
		return _0024YLb._0024XZD(p1, p2);
	}

	public ILBOperationalActivityBase _0024yZD(int p1, ActivtyOpenLimitFlag p2)
	{
		return _0024YLb._0024yZD(p1, p2);
	}

	public T _0024YZD<T>(OperationalActivityType p1) where T : class, ILBOperationalActivityBase
	{
		return _0024YLb._0024YZD<T>(p1);
	}

	public ILBOperationalActivityBase _0024zZD(OperationalActivityType p1, Predicate<ILBOperationalActivityBase> p2 = null)
	{
		return _0024YLb._0024zZD(p1, p2);
	}

	public bool _0024ZZD()
	{
		return _0024YLb._0024ZZD();
	}

	public bool _0024aae()
	{
		return _0024YLb._0024aae();
	}

	public bool _0024Aae()
	{
		return _0024YLb._0024Aae();
	}

	public bool _0024bae(int p1, out int p2)
	{
		return _0024YLb._0024bae(p1, out p2);
	}

	public void _0024Bae(bool p1)
	{
		_0024YLb._0024Bae(p1);
	}

	public bool _0024cae()
	{
		return _0024YLb._0024cae();
	}

	public bool _0024Cae(ulong p1, int p2, List<ProDictionary> p3, out int p4)
	{
		return _0024YLb._0024Cae(p1, p2, p3, out p4);
	}

	public bool _0024dae(ulong p1, int p2)
	{
		return _0024YLb._0024dae(p1, p2);
	}

	public bool _0024Dae(int p1, out int p2)
	{
		return _0024YLb._0024Dae(p1, out p2);
	}

	public bool _0024eae(out int p1)
	{
		return _0024YLb._0024eae(out p1);
	}

	public bool _0024Eae(int p1, out int p2)
	{
		return _0024YLb._0024Eae(p1, out p2);
	}

	public bool _0024fae(int p1, int p2, out int p3)
	{
		return _0024YLb._0024fae(p1, p2, out p3);
	}

	public bool _0024Fae(int p1, bool p2, DateTime p3, out int p4)
	{
		return _0024YLb._0024Fae(p1, p2, p3, out p4);
	}

	public DateTime _0024gae(int p1, DateTime p2)
	{
		return _0024YLb._0024gae(p1, p2);
	}

	public void _0024Gae()
	{
		_0024YLb._0024Gae();
	}

	public bool _0024hae(out int p1)
	{
		return _0024YLb._0024hae(out p1);
	}

	public bool _0024Hae(int p1, int p2, out int p3)
	{
		return _0024YLb._0024Hae(p1, p2, out p3);
	}

	public bool _0024iae(out int p1)
	{
		return _0024YLb._0024iae(out p1);
	}

	public bool _0024Iae(out int p1)
	{
		return _0024YLb._0024Iae(out p1);
	}

	public void _0024jae(bool p1)
	{
		_0024YLb._0024jae(p1);
	}

	public void _0024Jae(int p1, int p2)
	{
		_0024YLb._0024Jae(p1, p2);
	}

	public IEnumerable<int> _0024kae()
	{
		return _0024zLb._0024kae();
	}

	public IEnumerable<int> _0024Kae()
	{
		return _0024zLb._0024Kae();
	}

	public bool _0024lae(int p1)
	{
		return _0024zLb._0024lae(p1);
	}

	public int _0024Lae(int p1)
	{
		return _0024zLb._0024Lae(p1);
	}

	public bool _0024yKd(int p1)
	{
		return _0024MLb._0024yKd(p1);
	}

	public bool _0024Ald(int p1)
	{
		return _0024MLb._0024Ald(p1);
	}

	public int _0024Ild(int p1)
	{
		return _0024MLb._0024Ild(p1);
	}

	public int _0024jld(ConfigDataBattleSceneInfo p1)
	{
		return _0024MLb._0024jld(p1);
	}

	public bool _0024old()
	{
		return _0024MLb._0024old();
	}

	public List<BotGameAidBattleInfo> _0024Old(bool p1)
	{
		return _0024MLb._0024Old(p1);
	}

	public bool _0024pld(string p1, CharInstanceInfo p2, out int p3)
	{
		return _0024MLb._0024pld(p1, p2, out p3);
	}

	public bool _0024Pld(List<string> p1, out int p2)
	{
		return _0024MLb._0024Pld(p1, out p2);
	}

	public bool _0024qld(List<string> p1, out int p2)
	{
		return _0024MLb._0024qld(p1, out p2);
	}

	public List<Dictionary<string, object>> _0024Qld()
	{
		return _0024MLb._0024Qld();
	}

	public bool _0024rld(BattleType p1)
	{
		return _0024MLb._0024rld(p1);
	}

	public bool _0024mae(int p1)
	{
		return _0024Amb._0024mae(p1);
	}

	public void _0024Mae()
	{
		_0024Amb._0024Mae();
	}

	public GiftStoreItem _0024nae(int p1)
	{
		return _0024bmb._0024nae(p1);
	}

	public bool _0024Nae(int p1, out int p2)
	{
		return _0024bmb._0024Nae(p1, out p2);
	}

	public int _0024oae(int p1)
	{
		return _0024bmb._0024oae(p1);
	}

	public void _0024Oae(int p1)
	{
		_0024bmb._0024Oae(p1);
	}

	public bool _0024pae(int p1, out int p2)
	{
		return _0024bmb._0024pae(p1, out p2);
	}

	public bool _0024Pae(int p1, out int p2)
	{
		return _0024Bmb._0024Pae(p1, out p2);
	}

	public bool _0024qae(int p1)
	{
		return _0024Bmb._0024qae(p1);
	}

	public bool _0024Qae(int p1)
	{
		return _0024Bmb._0024Qae(p1);
	}

	public bool _0024rae(int p1)
	{
		return _0024Bmb._0024rae(p1);
	}

	public bool _0024Rae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024Rae(p1, p2, out p3);
	}

	public bool _0024sae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024sae(p1, p2, out p3);
	}

	public bool _0024Sae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024Sae(p1, p2, out p3);
	}

	public IEnumerable<int> _0024tae(int p1)
	{
		return _0024Bmb._0024tae(p1);
	}

	public void _0024Tae(int p1, int p2)
	{
		_0024Bmb._0024Tae(p1, p2);
	}

	public void _0024uae(int p1, bool p2, List<int> p3, List<int> p4, BattleRecord p5, BattleStatisticsInfo p6)
	{
		_0024Bmb._0024uae(p1, p2, p3, p4, p5, p6);
	}

	public void _0024Uae(int p1)
	{
		_0024Bmb._0024Uae(p1);
	}

	public void _0024vae(int p1)
	{
		_0024Bmb._0024vae(p1);
	}

	public bool _0024Vae(int p1)
	{
		return _0024Bmb._0024Vae(p1);
	}

	public void _0024wae(int p1)
	{
		_0024Bmb._0024wae(p1);
	}

	public int _0024Wae(int p1)
	{
		return _0024Bmb._0024Wae(p1);
	}

	public bool _0024xae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024xae(p1, p2, out p3);
	}

	public void _0024Xae(int p1)
	{
		_0024Bmb._0024Xae(p1);
	}

	public bool _0024yae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024yae(p1, p2, out p3);
	}

	public bool _0024Yae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024Yae(p1, p2, out p3);
	}

	public bool _0024zae(int p1, int p2, out int p3)
	{
		return _0024Bmb._0024zae(p1, p2, out p3);
	}

	public Dictionary<LineSectionInfo, bool> _0024Zae(int p1)
	{
		return _0024Bmb._0024Zae(p1);
	}

	public bool _0024aAe(UnrealSeaLineSectionType p1, int p2)
	{
		return _0024Bmb._0024aAe(p1, p2);
	}

	public bool _0024AAe(int p1, out bool p2, out bool p3)
	{
		return _0024Bmb._0024AAe(p1, out p2, out p3);
	}

	public bool _0024bAe(int p1)
	{
		return _0024Bmb._0024bAe(p1);
	}

	public bool _0024BAe(int p1)
	{
		return _0024Bmb._0024BAe(p1);
	}

	public bool _0024fGD(int p1, int p2, out int p3)
	{
		return _0024ZLb._0024fGD(p1, p2, out p3);
	}

	public MonthCard _0024cAe(int p1)
	{
		return _0024amb._0024cAe(p1);
	}

	public bool _0024CAe(int p1)
	{
		return _0024amb._0024CAe(p1);
	}

	public int _0024dAe(MonthCardEffectType p1)
	{
		return _0024amb._0024dAe(p1);
	}

	public bool _0024DAe(OperationalActivityType p1)
	{
		int p2;
		return _0024YLb._0024mBe(p1, out p2, ActivtyOpenLimitFlag.InOperation);
	}

	public bool _0024eAe(int p1)
	{
		int p2;
		return _0024YLb._0024MBe(p1, out p2, ActivtyOpenLimitFlag.InOperation);
	}

	public ILBOperationalActivityBase _0024YZD(OperationalActivityType p1)
	{
		return _0024YLb._0024zZD(p1);
	}

	public ILBSpringFestivalOperationalBase _0024SyB()
	{
		return _0024YLb._0024zZD(OperationalActivityType.OperationalActivityType_SpringFestival) as ILBSpringFestivalOperationalBase;
	}

	public bool _0024EAe()
	{
		return _0024WLb._0024Zje();
	}

	public int _0024fAe(int p1)
	{
		return _0024cmb._0024fAe(p1);
	}

	public int _0024FAe(int p1)
	{
		return _0024cmb._0024FAe(p1);
	}

	public int _0024gAe(int p1)
	{
		return _0024cmb._0024gAe(p1);
	}

	public int _0024GAe(int p1)
	{
		return _0024cmb._0024GAe(p1);
	}

	public List<MoziBossUnitUnlockInfo> _0024hAe(int p1)
	{
		return _0024cmb._0024hAe(p1);
	}

	public IEnumerable<int> _0024HAe(int p1)
	{
		return _0024cmb._0024HAe(p1);
	}

	public IEnumerable<int> _0024iAe(int p1)
	{
		return _0024cmb._0024iAe(p1);
	}

	public bool _0024IAe(int p1)
	{
		return _0024cmb._0024IAe(p1);
	}

	public bool _0024jAe(int p1, out int p2)
	{
		return _0024cmb._0024jAe(p1, out p2);
	}

	public void _0024JAe(int p1)
	{
		_0024cmb._0024JAe(p1);
	}

	public void _0024kAe(int p1, bool p2, List<int> p3)
	{
		_0024cmb._0024kAe(p1, p2, p3);
	}

	public bool _0024KAe(int p1, out int p2)
	{
		return _0024cmb._0024KAe(p1, out p2);
	}

	public void _0024lAe(int p1)
	{
		_0024cmb._0024lAe(p1);
	}

	public void _0024LAe(int p1, bool p2, BattleResultStatInfo p3, int p4)
	{
		_0024cmb._0024LAe(p1, p2, p3, p4);
	}

	public bool _0024mAe(int p1, out int p2)
	{
		return _0024cmb._0024mAe(p1, out p2);
	}

	public bool _0024MAe(int p1, int p2)
	{
		return _0024cmb._0024MAe(p1, p2);
	}

	public void _0024nAe(int p1)
	{
		_0024cmb._0024nAe(p1);
	}

	public bool _0024NAe(int p1, out int p2)
	{
		return _0024cmb._0024NAe(p1, out p2);
	}

	public bool _0024oAe(int p1, int p2)
	{
		return _0024cmb._0024oAe(p1, p2);
	}

	public void _0024OAe(int p1)
	{
		_0024cmb._0024OAe(p1);
	}

	public int _0024pAe(int p1)
	{
		return _0024cmb._0024pAe(p1);
	}

	public bool _0024PAe(int p1)
	{
		return _0024cmb._0024PAe(p1);
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024qAe(int p1)
	{
		return _0024cmb._0024qAe(p1);
	}

	public bool _0024UtD(int p1, int p2, int p3, out ExchangeStoreItem p4, out int p5)
	{
		return _0024Cmb._0024UtD(p1, p2, p3, out p4, out p5);
	}

	public bool _0024vtD(int p1, Dictionary<int, int> p2, out Dictionary<int, ItemInfo> p3, out Dictionary<int, ItemInfo> p4, out int p5)
	{
		return _0024Cmb._0024vtD(p1, p2, out p3, out p4, out p5);
	}

	public bool _0024VtD(int p1, out int p2)
	{
		return _0024Cmb._0024VtD(p1, out p2);
	}

	public int _0024QAe()
	{
		return _0024NLb._0024QAe();
	}

	public PeakArenaPlayerInfo _0024CGD()
	{
		return _0024NLb._0024CGD();
	}

	public PeakArenaSeasonInfo _0024dGD()
	{
		return _0024NLb._0024dGD();
	}

	public bool _0024eGD()
	{
		return _0024NLb._0024eGD();
	}

	public TimeSpan _0024rAe()
	{
		return _0024NLb._0024rAe();
	}

	public void _0024RAe(DateTime p1)
	{
		_0024NLb._0024RAe(p1);
	}

	public void _0024DGD(PeakArenaBattleReportInfo p1)
	{
		_0024NLb._0024DGD(p1);
	}

	public int _0024sAe()
	{
		return _0024NLb._0024sAe();
	}

	public List<PeakArenaBattleReportInfo> _0024SAe()
	{
		return _0024NLb._0024SAe();
	}

	public bool _0024tAe(ulong p1, int p2, out int p3)
	{
		return _0024NLb._0024tAe(p1, p2, out p3);
	}

	public PeakArenaBattleReportInfo _0024TAe(ulong p1)
	{
		return _0024NLb._0024TAe(p1);
	}

	public void _0024uAe(ulong p1)
	{
		_0024NLb._0024uAe(p1);
	}

	public bool _0024UAe(out int p1)
	{
		return _0024NLb._0024UAe(out p1);
	}

	public bool _0024vAe(int p1, int p2)
	{
		return _0024NLb._0024vAe(p1, p2);
	}

	public void _0024VAe(BattleType p1, List<int> p2, List<int> p3, List<int> p4, List<int> p5)
	{
		_0024NLb._0024VAe(p1, p2, p3, p4, p5);
	}

	public bool _0024wAe(int p1)
	{
		return _0024NLb._0024wAe(p1);
	}

	public bool _0024WAe(int p1)
	{
		return _0024NLb._0024WAe(p1);
	}

	public bool _0024xAe(int p1)
	{
		return _0024NLb._0024xAe(p1);
	}

	public bool _0024XAe(int p1)
	{
		return _0024NLb._0024XAe(p1);
	}

	public void _0024yAe(out List<int> p1, out List<int> p2, out List<int> p3, out List<int> p4)
	{
		_0024NLb._0024yAe(out p1, out p2, out p3, out p4);
	}

	public void _0024YAe(out List<int> p1, out List<int> p2)
	{
		_0024NLb._0024YAe(out p1, out p2);
	}

	public void _0024zAe(out List<int> p1)
	{
		_0024NLb._0024zAe(out p1);
	}

	public bool _0024ZAe(int p1, bool p2, int p3, out int p4)
	{
		return _0024NLb._0024ZAe(p1, p2, p3, out p4);
	}

	public bool _0024abe(int p1, bool p2, int p3, out int p4)
	{
		return _0024NLb._0024abe(p1, p2, p3, out p4);
	}

	public IStaticActor _0024Abe(int p1)
	{
		return _0024NLb._0024Abe(p1);
	}

	public bool _0024bbe(int p1, out int p2)
	{
		return _0024NLb._0024bbe(p1, out p2);
	}

	public void _0024Bbe()
	{
		_0024NLb._0024Bbe();
	}

	public bool _0024cbe(string p1 = null)
	{
		return _0024NLb._0024cbe(p1);
	}

	public PeakArenaPlayOffMatchupInfo _0024WZd(string p1)
	{
		return _0024NLb._0024WZd(p1);
	}

	public void _0024Cbe(ulong p1)
	{
		_0024NLb._0024Cbe(p1);
	}

	public ulong _0024dbe()
	{
		return _0024NLb._0024dbe();
	}

	public int _0024Dbe(int p1)
	{
		return _0024NLb._0024Dbe(p1);
	}

	public int _0024ebe(int p1)
	{
		return _0024NLb._0024ebe(p1);
	}

	public bool _0024Ebe(int p1, out int p2)
	{
		return _0024NLb._0024Ebe(p1, out p2);
	}

	public bool _0024xZd(int p1, string p2, int p3, out int p4)
	{
		return _0024NLb._0024xZd(p1, p2, p3, out p4);
	}

	public void _0024XZd(int p1, int p2, string p3, int p4)
	{
		_0024NLb._0024XZd(p1, p2, p3, p4);
	}

	public int _0024fbe(int p1, string p2)
	{
		return _0024NLb._0024fbe(p1, p2);
	}

	public bool _0024Fbe(int p1)
	{
		return _0024NLb._0024Fbe(p1);
	}

	public void _0024gbe(int p1)
	{
		_0024NLb._0024gbe(p1);
	}

	public PeakArenaInfo _0024Gbe(int p1)
	{
		return _0024NLb._0024Gbe(p1);
	}

	public IEnumerable<PeakArenaInfo> _0024hbe()
	{
		return _0024NLb._0024hbe();
	}

	public bool _0024Hbe(int p1, out int p2)
	{
		return _0024NLb._0024Hbe(p1, out p2);
	}

	public int _0024ibe()
	{
		return _0024NLb._0024ibe();
	}

	public PeakArenaInfo _0024Ibe()
	{
		return _0024NLb._0024Ibe();
	}

	public bool _0024ThD(int p1, int p2, List<int> p3, out int p4)
	{
		return _0024tmb._0024ThD(p1, p2, p3, out p4);
	}

	public bool _0024uhD(out int p1)
	{
		return _0024tmb._0024uhD(out p1);
	}

	public bool _0024UhD(GameFunctionType p1, bool p2, out int p3)
	{
		return _0024tmb._0024UhD(p1, p2, out p3);
	}

	public bool _0024vhD(GameFunctionType p1, out int p2)
	{
		return _0024tmb._0024vhD(p1, out p2);
	}

	public bool _0024VhD(int p1, out int p2)
	{
		return _0024tmb._0024VhD(p1, out p2);
	}

	public bool _0024whD(int p1, out int p2)
	{
		return _0024tmb._0024whD(p1, out p2);
	}

	public GameFunctionType _0024WhD(GameFunctionType p1)
	{
		return _0024tmb._0024WhD(p1);
	}

	public int _0024xhD(GameFunctionType p1)
	{
		return _0024tmb._0024xhD(p1);
	}

	public int _0024XhD(GameFunctionType p1)
	{
		return _0024tmb._0024XhD(p1);
	}

	public int _0024yhD(int p1)
	{
		return _0024tmb._0024yhD(p1);
	}

	public bool _0024jbe(int p1, int p2, int p3, int p4, out int p5)
	{
		return _0024Tmb._0024jbe(p1, p2, p3, p4, out p5);
	}

	public bool _0024Jbe(out int p1)
	{
		return _0024Tmb._0024Jbe(out p1);
	}

	public bool _0024kbe(int p1, out int p2)
	{
		return _0024Tmb._0024kbe(p1, out p2);
	}

	public bool _0024Kbe(int p1, List<int> p2, out int p3)
	{
		return _0024Tmb._0024Kbe(p1, p2, out p3);
	}

	public bool _0024lbe(List<XiyouGetRewardReqParam> p1, out int p2)
	{
		return _0024Tmb._0024lbe(p1, out p2);
	}

	public bool _0024Lbe(int p1, List<int> p2, out int p3)
	{
		return _0024Tmb._0024Lbe(p1, p2, out p3);
	}

	public bool _0024mbe(int p1, out int p2)
	{
		return _0024Tmb._0024mbe(p1, out p2);
	}

	public bool _0024Mbe(List<int> p1, out int p2)
	{
		return _0024Tmb._0024Mbe(p1, out p2);
	}

	public XiyouGameInfo _0024nbe()
	{
		return _0024Tmb._0024nbe();
	}

	public XiyouGlobalInfo _0024Nbe(int p1)
	{
		return _0024Tmb._0024Nbe(p1);
	}

	public IEnumerable<int> _0024obe(int p1)
	{
		return _0024Tmb._0024obe(p1);
	}

	public IEnumerable<int> _0024Obe(int p1)
	{
		return _0024Tmb._0024Obe(p1);
	}

	public IEnumerable<int> _0024pbe(int p1)
	{
		return _0024Tmb._0024pbe(p1);
	}

	public bool _0024WOD(int p1, int p2, out int p3)
	{
		return _0024dmb._0024WOD(p1, p2, out p3);
	}

	public void _0024xOD(int p1, int p2)
	{
		_0024dmb._0024xOD(p1, p2);
	}

	public bool _0024XOD(int p1, int p2, out int p3, out int p4)
	{
		return _0024dmb._0024XOD(p1, p2, out p3, out p4);
	}

	public void _0024yOD(int p1, int p2)
	{
		_0024dmb._0024yOD(p1, p2);
	}

	public IEnumerable<int> _0024Zvd()
	{
		return _0024dmb._0024Zvd();
	}

	public void _0024aVd(int p1, int p2, bool p3, DateTime p4)
	{
		_0024dmb._0024aVd(p1, p2, p3, p4);
	}

	public void _0024AVd(ProChasmInfo p1)
	{
		_0024dmb._0024AVd(p1);
	}

	public void _0024YOD(int p1)
	{
		_0024dmb._0024YOD(p1);
	}

	public void _0024zOD()
	{
		_0024dmb._0024zOD();
	}

	public bool _0024bVd()
	{
		return _0024dmb._0024bVd();
	}

	public bool _0024Pbe(int p1)
	{
		return _0024Dmb._0024Pbe(p1);
	}

	public bool _0024qbe(int p1, bool p2, out int p3)
	{
		return _0024Dmb._0024qbe(p1, p2, out p3);
	}

	public bool _0024Qbe(int p1, bool p2, out int p3)
	{
		return _0024Dmb._0024Qbe(p1, p2, out p3);
	}

	public void _0024rbe(int p1)
	{
		_0024Dmb._0024rbe(p1);
	}

	public void _0024Rbe(bool p1, int p2, int p3, int p4, BattleRecord p5, BattleResultStatInfo p6)
	{
		_0024Dmb._0024Rbe(p1, p2, p3, p4, p5, p6);
	}

	public bool _0024sbe(int p1, out int p2)
	{
		return _0024Dmb._0024sbe(p1, out p2);
	}

	public bool _0024Sbe(int p1, out int p2, out int p3)
	{
		return _0024Dmb._0024Sbe(p1, out p2, out p3);
	}

	public bool _0024LLD(int p1, int p2, out int p3)
	{
		return _0024emb._0024LLD(p1, p2, out p3);
	}

	public void _0024mLD(int p1, int p2)
	{
		_0024emb._0024mLD(p1, p2);
	}

	public bool _0024MLD(int p1, List<int> p2, List<int> p3, out int p4)
	{
		return _0024emb._0024MLD(p1, p2, p3, out p4);
	}

	public void _0024nLD(int p1, List<int> p2, List<int> p3)
	{
		_0024emb._0024nLD(p1, p2, p3);
	}

	public void _0024NLD(int p1, bool p2, BattleResultStatInfo p3, int p4)
	{
		_0024emb._0024NLD(p1, p2, p3, p4);
	}

	public ILBOperationalActivityBase _0024uLD(int p1)
	{
		return _0024emb._0024uLD(p1);
	}

	public int _0024ULD(int p1)
	{
		return _0024emb._0024ULD(p1);
	}

	public List<int> _0024wLD(int p1)
	{
		return _0024emb._0024wLD(p1);
	}

	public List<int> _0024WLD(int p1)
	{
		return _0024emb._0024WLD(p1);
	}

	public int _0024sLD(int p1)
	{
		return _0024emb._0024sLD(p1);
	}

	public int _0024RLD(int p1)
	{
		return _0024emb._0024RLD(p1);
	}

	public int _0024PLD(int p1)
	{
		return _0024emb._0024PLD(p1);
	}

	public int _0024rLD(int p1)
	{
		return _0024emb._0024rLD(p1);
	}

	public BuddhaUnitInfo _0024qLD(int p1)
	{
		return _0024emb._0024qLD(p1);
	}

	public BuddhaLevelInfo _0024QLD(int p1)
	{
		return _0024emb._0024QLD(p1);
	}

	public bool _0024tLD(int p1, out int p2)
	{
		return _0024emb._0024tLD(p1, out p2);
	}

	public BuddhaHighestInfo _0024TLD(OldRegionCopyBattleType p1)
	{
		return _0024emb._0024TLD(p1);
	}

	public List<SoulPlanInfo> _0024tbe()
	{
		return _0024Emb._0024tbe();
	}

	public SoulPlanInfo _0024Tbe(int p1)
	{
		return _0024Emb._0024Tbe(p1);
	}

	public SoulPlanInfo _0024ube(int p1)
	{
		return _0024Emb._0024ube(p1);
	}

	public List<SoulPlanInfo> _0024Ube(long p1)
	{
		return _0024Emb._0024Ube(p1);
	}

	public SoulPlanInfo _0024vbe(long[] p1, List<int> p2 = null)
	{
		return _0024Emb._0024vbe(p1, p2);
	}

	public int _0024Vbe()
	{
		return _0024Emb._0024Vbe();
	}

	public bool _0024wbe(SoulPlanInfo p1, out int p2)
	{
		return _0024Emb._0024wbe(p1, out p2);
	}

	public bool _0024Wbe(int p1, out int p2)
	{
		return _0024Emb._0024Wbe(p1, out p2);
	}

	public bool _0024xbe(int p1, int p2, out int p3)
	{
		return _0024Emb._0024xbe(p1, p2, out p3);
	}

	public bool _0024Xbe(int p1, bool p2, out int p3)
	{
		return _0024Emb._0024Xbe(p1, p2, out p3);
	}

	public bool _0024ybe(SoulFilterPlanInfo p1, out int p2)
	{
		return _0024Emb._0024ybe(p1, out p2);
	}

	public bool _0024Ybe(int p1, SoulFilterPlanInfo p2, out int p3)
	{
		return _0024Emb._0024Ybe(p1, p2, out p3);
	}

	public bool _0024zbe(int p1, string p2, out int p3)
	{
		return _0024Emb._0024zbe(p1, p2, out p3);
	}

	public bool _0024Zbe(int p1, out int p2)
	{
		return _0024Emb._0024Zbe(p1, out p2);
	}

	public bool _0024aBe(List<SoulFilterPlanInfo> p1, out int p2)
	{
		return _0024Emb._0024aBe(p1, out p2);
	}

	public bool _0024OhD(int p1, out int p2)
	{
		return _0024fmb._0024OhD(p1, out p2);
	}

	public void _0024phD(int p1)
	{
		_0024fmb._0024phD(p1);
	}

	public ILBOperationalActivityBase _0024ABe(int p1)
	{
		return _0024YLb._0024ABe(p1);
	}

	public bool _0024bBe(ulong p1, int p2, AccumulateSelectCardReceiveRewardType p3, out int p4)
	{
		return _0024YLb._0024bBe(p1, p2, p3, out p4);
	}

	public bool _0024BBe(ulong p1, out int p2)
	{
		return _0024YLb._0024BBe(p1, out p2);
	}

	public bool _0024PhD(int p1, int p2, out int p3)
	{
		return _0024fmb._0024PhD(p1, p2, out p3);
	}

	public bool _0024qhD(int p1, out int p2)
	{
		return _0024fmb._0024qhD(p1, out p2);
	}

	public bool _0024QhD(int p1)
	{
		return _0024fmb._0024QhD(p1);
	}

	public void _0024thD(int p1, int p2, sbyte p3, bool p4 = true)
	{
		_0024fmb._0024thD(p1, p2, p3, p4);
	}

	public void _0024rhD(int p1)
	{
		_0024fmb._0024rhD(p1);
	}

	public bool _0024RhD(int p1, out int p2)
	{
		return _0024fmb._0024RhD(p1, out p2);
	}

	public void _0024shD(int p1)
	{
		_0024fmb._0024shD(p1);
	}

	public int _0024cBe()
	{
		return _0024Fmb._0024cBe();
	}

	public int _0024CBe()
	{
		return _0024Fmb._0024CBe();
	}

	public int _0024dBe()
	{
		return _0024Fmb._0024dBe();
	}

	public int _0024DBe()
	{
		return _0024Fmb._0024DBe();
	}

	public int _0024eBe()
	{
		return _0024Fmb._0024eBe();
	}

	public bool _0024EBe(Dictionary<int, int> p1, out int p2)
	{
		return _0024Fmb._0024EBe(p1, out p2);
	}

	public bool _0024VKD(int p1, out int p2)
	{
		return _0024gmb._0024VKD(p1, out p2);
	}

	public void _0024wKD(int p1)
	{
		_0024gmb._0024wKD(p1);
	}

	public void _0024XUd(bool p1, int p2, int p3, BattleResultStatInfo p4)
	{
		_0024gmb._0024XUd(p1, p2, p3, p4);
	}

	public void _0024WKD(int p1)
	{
		_0024gmb._0024WKD(p1);
	}

	public HashSet<int> _0024xKD(int p1, int p2)
	{
		return _0024gmb._0024xKD(p1, p2);
	}

	public int _0024XKD(int p1)
	{
		return _0024gmb._0024XKD(p1);
	}

	public bool _0024OKD(int p1, out long p2, out int p3)
	{
		return _0024Gmb._0024OKD(p1, out p2, out p3);
	}

	public bool _0024pKD(out List<int> p1, out int p2)
	{
		return _0024Gmb._0024pKD(out p1, out p2);
	}

	public int _0024PKD()
	{
		return _0024Gmb._0024PKD();
	}

	public int _0024qKD()
	{
		return _0024Gmb._0024qKD();
	}

	public int _0024QKD()
	{
		return _0024Gmb._0024QKD();
	}

	public int _0024rKD()
	{
		return _0024Gmb._0024rKD();
	}

	public int _0024RKD()
	{
		return _0024Gmb._0024RKD();
	}

	public bool _0024sKD()
	{
		return _0024Gmb._0024sKD();
	}

	public void _0024SKD(int p1, int p2, int p3, out int p4, out int p5)
	{
		_0024Gmb._0024SKD(p1, p2, p3, out p4, out p5);
	}

	public bool _0024tKD(int p1, int p2, out long p3)
	{
		return _0024Gmb._0024tKD(p1, p2, out p3);
	}

	public List<int> _0024TKD(int p1, int p2, bool p3 = false, int p4 = 0)
	{
		return _0024Gmb._0024TKD(p1, p2, p3, p4);
	}

	public bool _0024cRD(int p1, out int p2)
	{
		return _0024hmb._0024cRD(p1, out p2);
	}

	public bool _0024CRD(int p1, out int p2)
	{
		return _0024hmb._0024CRD(p1, out p2);
	}

	public int _0024dRD()
	{
		return _0024hmb._0024dRD();
	}

	public int _0024DRD()
	{
		return _0024hmb._0024DRD();
	}

	public void _0024eRD(int p1)
	{
		_0024hmb._0024eRD(p1);
	}

	public int _0024ERD()
	{
		return _0024hmb._0024ERD();
	}

	public void _0024fRD(int p1)
	{
		_0024hmb._0024fRD(p1);
	}

	public int _0024FRD()
	{
		return _0024hmb._0024FRD();
	}

	public void _0024gRD(int p1)
	{
		_0024hmb._0024gRD(p1);
	}

	public bool _0024GRD(int p1, out int p2)
	{
		return _0024hmb._0024GRD(p1, out p2);
	}

	public void _0024hRD(int p1)
	{
		_0024hmb._0024hRD(p1);
	}

	public List<int> _0024HRD()
	{
		return _0024hmb._0024HRD();
	}

	public void _0024iRD(int p1, bool p2)
	{
		_0024hmb._0024iRD(p1, p2);
	}

	public List<DiceHistoryInfo> _0024IRD()
	{
		return _0024hmb._0024IRD();
	}

	public void _0024jRD(List<BagItem> p1, long p2)
	{
		_0024hmb._0024jRD(p1, p2);
	}

	public int _0024JRD()
	{
		return _0024hmb._0024JRD();
	}

	public void _0024kRD(int p1)
	{
		_0024hmb._0024kRD(p1);
	}

	public bool _0024KRD(int p1, bool p2, out int p3)
	{
		return _0024hmb._0024KRD(p1, p2, out p3);
	}

	public int _0024lRD()
	{
		return _0024hmb._0024lRD();
	}

	public IEnumerable<int> _0024FpD()
	{
		return _0024Hmb._0024FpD();
	}

	public bool _0024gpD(int p1)
	{
		return _0024Hmb._0024gpD(p1);
	}

	public IClimbTowerGame _0024GpD(int p1)
	{
		return _0024Hmb._0024GpD(p1);
	}

	public IEnumerable<IClimbTowerGame> _0024hpD()
	{
		return _0024Hmb._0024hpD();
	}

	public bool _0024HpD(int p1)
	{
		return _0024Hmb._0024HpD(p1);
	}

	public bool _0024ipD(int p1, List<int> p2, int p3, List<int> p4, out int p5)
	{
		return _0024Hmb._0024ipD(p1, p2, p3, p4, out p5);
	}

	public void _0024IpD(ClimbTowerSingleGameInfo p1)
	{
		_0024Hmb._0024IpD(p1);
	}

	public bool _0024jpD(int p1, out int p2)
	{
		return _0024Hmb._0024jpD(p1, out p2);
	}

	public void _0024JpD(int p1)
	{
		_0024Hmb._0024JpD(p1);
	}

	public bool _0024kpD(int p1, int p2, out int p3)
	{
		return _0024Hmb._0024kpD(p1, p2, out p3);
	}

	public void _0024KpD(int p1, int p2, ClimbTowerEventInfo p3)
	{
		_0024Hmb._0024KpD(p1, p2, p3);
	}

	public bool _0024lpD(int p1, int p2, out int p3)
	{
		return _0024Hmb._0024lpD(p1, p2, out p3);
	}

	public void _0024LpD(int p1, int p2)
	{
		_0024Hmb._0024LpD(p1, p2);
	}

	public bool _0024mpD(int p1, int p2, int p3, out int p4)
	{
		return _0024Hmb._0024mpD(p1, p2, p3, out p4);
	}

	public void _0024MpD(int p1, int p2, int p3)
	{
		_0024Hmb._0024MpD(p1, p2, p3);
	}

	public bool _0024npD(int p1, int p2, out int p3)
	{
		return _0024Hmb._0024npD(p1, p2, out p3);
	}

	public bool _0024NpD(int p1, int p2, ClimbTowerCompletedWayPointEventParam p3, out int p4)
	{
		return _0024Hmb._0024NpD(p1, p2, p3, out p4);
	}

	public void _0024QVd(int p1, int p2, ClimbTowerCompletedWayPointEventResult p3)
	{
		_0024Hmb._0024QVd(p1, p2, p3);
	}

	public bool _0024opD(int p1, int p2)
	{
		return _0024Hmb._0024opD(p1, p2);
	}

	public bool _0024OpD(int p1, out int p2)
	{
		return _0024Hmb._0024OpD(p1, out p2);
	}

	public void _0024ppD(int p1, int p2)
	{
		_0024Hmb._0024ppD(p1, p2);
	}

	public int _0024PpD(int p1)
	{
		return _0024Hmb._0024PpD(p1);
	}

	public int _0024qpD(int p1)
	{
		return _0024Hmb._0024qpD(p1);
	}

	public bool _0024QpD(int p1, out int p2)
	{
		return _0024Hmb._0024QpD(p1, out p2);
	}

	public void _0024rpD(int p1)
	{
		_0024Hmb._0024rpD(p1);
	}

	public bool _0024fBe()
	{
		return _0024imb._0024fBe();
	}

	public bool _0024FBe(JiuruTowerType p1)
	{
		return _0024imb._0024FBe(p1);
	}

	public bool _0024gBe(JiuruTowerType p1, int p2, int p3, out int p4)
	{
		return _0024imb._0024gBe(p1, p2, p3, out p4);
	}

	public bool _0024GBe(int p1, out int p2)
	{
		return _0024imb._0024GBe(p1, out p2);
	}

	public bool _0024hBe(JiuruTowerType p1, int p2, out int p3)
	{
		return _0024imb._0024hBe(p1, p2, out p3);
	}

	public bool _0024HBe(int p1)
	{
		return _0024imb._0024HBe(p1);
	}

	public int _0024iBe(JiuruTowerType p1)
	{
		return _0024imb._0024iBe(p1);
	}

	public int _0024IBe(JiuruTowerType p1)
	{
		return _0024imb._0024IBe(p1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024jBe()
	{
		return _0024imb._0024jBe();
	}

	public int _0024JBe(JiuruTowerType p1)
	{
		return _0024imb._0024JBe(p1);
	}

	public int _0024kBe()
	{
		return _0024imb._0024kBe();
	}

	public bool _0024rXd(LockedGameFunction p1, int p2, string p3 = null)
	{
		return m_compFuncLockBase._0024rXd(p1, p2, p3);
	}

	public List<int> _0024YoD(int p1, int p2)
	{
		return _0024HLb._0024YoD(p1, p2);
	}

	public bool _0024zoD(int p1, int p2, int p3, out int p4)
	{
		return _0024HLb._0024zoD(p1, p2, p3, out p4);
	}

	public bool _0024UoD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024UoD(p1, p2, out p3);
	}

	public bool _0024voD(int p1, int p2, out int p3, out int p4)
	{
		return _0024HLb._0024voD(p1, p2, out p3, out p4);
	}

	public bool _0024VoD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024VoD(p1, p2, out p3);
	}

	public bool _0024woD(int p1, int p2, out int p3)
	{
		return _0024HLb._0024woD(p1, p2, out p3);
	}

	public bool _0024WoD(int p1, int p2, int p3, out int p4)
	{
		return _0024HLb._0024WoD(p1, p2, p3, out p4);
	}

	public bool _0024xoD(int p1, int p2, int p3, IEnumerable<BagItem> p4, out int p5)
	{
		return _0024HLb._0024xoD(p1, p2, p3, p4, out p5);
	}

	public List<int> _0024XoD(int p1, int p2, int p3)
	{
		return _0024HLb._0024XoD(p1, p2, p3);
	}

	public ConfigDataStarCrystalCondense _0024yoD(int p1, StarCrystalSlotType p2, int p3)
	{
		return _0024HLb._0024yoD(p1, p2, p3);
	}

	public IEnumerable<int> _0024eND()
	{
		return _0024HLb._0024eND();
	}

	public bool _0024dND(int p1, out int p2)
	{
		return _0024HLb._0024dND(p1, out p2);
	}

	public bool _0024DND(int p1, out int p2)
	{
		return _0024HLb._0024DND(p1, out p2);
	}

	public IEnumerable<int> _0024OND()
	{
		return _0024HLb._0024OND();
	}

	public bool _0024pND(int p1)
	{
		return _0024HLb._0024pND(p1);
	}

	public bool _0024PND(int p1)
	{
		return _0024HLb._0024PND(p1);
	}

	public bool _0024KBe(Dictionary<int, int> p1, out int p2, int p3)
	{
		return _0024YLb._0024KBe(p1, out p2, p3);
	}

	public void _0024lBe(int p1, int p2, int p3, out int p4, out int p5)
	{
		_0024YLb._0024lBe(p1, p2, p3, out p4, out p5);
	}

	public void _0024LBe(Dictionary<int, int> p1, int p2)
	{
		_0024YLb._0024LBe(p1, p2);
	}

	public bool _0024mBe(OperationalActivityType p1, out int p2, ActivtyOpenLimitFlag p3)
	{
		return _0024YLb._0024mBe(p1, out p2, p3);
	}

	public bool _0024MBe(int p1, out int p2, ActivtyOpenLimitFlag p3)
	{
		return _0024YLb._0024MBe(p1, out p2, p3);
	}

	public GameFunctionType _0024nBe(OperationalActivityType p1)
	{
		return _0024YLb._0024nBe(p1);
	}

	public bool _0024NBe(int p1, out int p2)
	{
		return _0024YLb._0024NBe(p1, out p2);
	}

	public bool _0024oBe(ulong p1, int p2, int p3, out int p4)
	{
		return _0024YLb._0024oBe(p1, p2, p3, out p4);
	}

	public void _0024OBe(ulong p1, int p2, int p3)
	{
		_0024YLb._0024OBe(p1, p2, p3);
	}

	public UTuple<bool, int> _0024pBe(MultiDropFuncType p1)
	{
		return _0024YLb._0024pBe(p1);
	}

	public int _0024PBe(int p1)
	{
		return _0024YLb._0024PBe(p1);
	}

	public List<LinearGiftItem> _0024qBe(ulong p1)
	{
		return _0024YLb._0024qBe(p1);
	}

	public void _0024QBe(int p1, int p2, int p3, int p4, int p5)
	{
		_0024YLb._0024QBe(p1, p2, p3, p4, p5);
	}

	public void _0024rBe()
	{
		_0024YLb._0024rBe();
	}

	public bool _0024eVD(int p1, out int p2)
	{
		return _0024jmb._0024eVD(p1, out p2);
	}

	public FundInfo _0024fVD()
	{
		return _0024jmb._0024fVD();
	}

	public int _0024RBe()
	{
		return _0024Imb._0024RBe();
	}

	public bool _0024sBe(GuildBattleSetDefFormationInfo p1, out int p2)
	{
		return _0024Imb._0024sBe(p1, out p2);
	}

	public bool _0024SBe(GuildBattleAttackBattleInfo p1, out int p2)
	{
		return _0024Imb._0024SBe(p1, out p2);
	}

	public void _0024tBe(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024Imb._0024tBe(p1, p2);
	}

	public bool _0024TBe(GuildBattleAttackBattleInfo p1, out int p2)
	{
		return _0024Imb._0024TBe(p1, out p2);
	}

	public void _0024uBe(int p1, GuildBattleAttackBattleInfo p2)
	{
		_0024Imb._0024uBe(p1, p2);
	}

	public void _0024UBe(ulong p1, bool p2, List<int> p3, int p4)
	{
		_0024Imb._0024UBe(p1, p2, p3, p4);
	}

	public GuildBattleAttackBattleInfo _0024vBe()
	{
		return _0024Imb._0024vBe();
	}

	public bool _0024VBe(GuildBattlePVEBattleInfo p1, out int p2)
	{
		return _0024Imb._0024VBe(p1, out p2);
	}

	public void _0024wBe(int p1, GuildBattlePVEBattleInfo p2)
	{
		_0024Imb._0024wBe(p1, p2);
	}

	public void _0024WBe(bool p1, int p2, int p3, List<int> p4)
	{
		_0024Imb._0024WBe(p1, p2, p3, p4);
	}

	public GuildBattlePVEBattleInfo _0024xBe()
	{
		return _0024Imb._0024xBe();
	}

	public void _0024XBe(GuildBattleSetDefFormationInfo p1)
	{
		_0024Imb._0024XBe(p1);
	}

	public GuildBattleSetDefFormationInfo _0024yBe()
	{
		return _0024Imb._0024yBe();
	}

	public int _0024YBe()
	{
		return _0024Imb._0024YBe();
	}

	public int _0024zBe()
	{
		return _0024Imb._0024zBe();
	}

	public int _0024ZBe(int p1)
	{
		return _0024Imb._0024ZBe(p1);
	}

	public void _0024ace()
	{
		_0024Imb._0024ace();
	}

	public bool _0024Ace(int p1, out int p2, out int p3, out int p4)
	{
		return _0024Imb._0024Ace(p1, out p2, out p3, out p4);
	}

	public T _0024bce<T>(HomeBuildingType p1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024bce<T>(p1);
	}

	public T _0024Bce<T>(int p1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024Bce<T>(p1);
	}

	public bool _0024cce(int p1, out int p2)
	{
		return m_compHomeBase._0024cce(p1, out p2);
	}

	public void _0024Cce(int p1)
	{
		m_compHomeBase._0024Cce(p1);
	}

	public bool _0024dce(int p1, out int p2)
	{
		return m_compHomeBase._0024dce(p1, out p2);
	}

	public bool _0024Dce(int p1, out int p2)
	{
		return m_compHomeBase._0024Dce(p1, out p2);
	}

	public void _0024ece(int p1)
	{
		m_compHomeBase._0024ece(p1);
	}

	public HomeSceneCustsomizeObjectInfo _0024Ece(HomeSceneCustsomizePosType p1)
	{
		return m_compHomeBase._0024Ece(p1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024fce()
	{
		return m_compHomeBase._0024fce();
	}

	public bool _0024Fce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4)
	{
		return m_compHomeBase._0024Fce(p1, p2, p3, out p4);
	}

	public bool _0024gce(HomeSceneCustsomizePosType p1, HomeSceneCustsomizeObjectType p2, long p3, out int p4)
	{
		return m_compHomeBase._0024gce(p1, p2, p3, out p4);
	}

	public bool _0024Gce(HomeSceneCustsomizePosType p1, out int p2)
	{
		return m_compHomeBase._0024Gce(p1, out p2);
	}

	public void _0024hce(IEnumerable<int> p1)
	{
		m_compHomeBase._0024hce(p1);
	}

	public void _0024Hce(HomeSceneCustsomizePosType p1)
	{
		m_compHomeBase._0024Hce(p1);
	}

	public IEnumerable<int> _0024ice()
	{
		return m_compHomeBase._0024ice();
	}

	public IEnumerable<int> _0024Ice()
	{
		return m_compHomeBase._0024Ice();
	}

	public MusicGameSongInfo _0024jce(int p1)
	{
		return m_compHomeBase._0024jce(p1);
	}

	public void _0024Jce(MusicGameSongPlayResult p1)
	{
		m_compHomeBase._0024Jce(p1);
	}

	public int _0024kce()
	{
		return m_compHomeBase._0024kce();
	}

	public bool _0024Kce(int p1, out int p2)
	{
		return m_compHomeBase._0024Kce(p1, out p2);
	}

	public bool _0024lce(out int p1)
	{
		return m_compHomeBase._0024lce(out p1);
	}

	public bool _0024Lce(out int p1)
	{
		return m_compHomeBase._0024Lce(out p1);
	}

	public bool _0024mce(int p1, List<HomeAutoTravelData> p2, out int p3)
	{
		return m_compHomeBase._0024mce(p1, p2, out p3);
	}

	public bool _0024Mce(out int p1)
	{
		return m_compHomeBase._0024Mce(out p1);
	}

	public HomeAutoData _0024nce()
	{
		return m_compHomeBase._0024nce();
	}

	public List<int> _0024Nce()
	{
		return m_compHomeBase._0024Nce();
	}

	public bool _0024oce()
	{
		return m_compHomeBase._0024oce();
	}

	public bool _0024Oce(int p1, out int p2)
	{
		return m_compHomeBase._0024Oce(p1, out p2);
	}

	public int _0024pce()
	{
		return m_compHomeBase._0024pce();
	}

	public bool _0024Pce(int p1, int p2, bool p3)
	{
		return m_compHomeBase._0024Pce(p1, p2, p3);
	}

	public int _0024qce(int p1)
	{
		return m_compHomeBase._0024qce(p1);
	}

	public bool _0024Qce(int p1, BagItem p2, out int p3)
	{
		return m_compHomeBase._0024Qce(p1, p2, out p3);
	}

	public int _0024rce()
	{
		return m_compHomeBase._0024rce();
	}

	public void _0024Rce(int p1, BagItem p2)
	{
		m_compHomeBase._0024Rce(p1, p2);
	}

	public int _0024sce(int p1, BagItem p2)
	{
		return m_compHomeBase._0024sce(p1, p2);
	}

	public bool _0024Sce(int p1, out int p2)
	{
		return m_compHomeBase._0024Sce(p1, out p2);
	}

	public void _0024tce(int p1, int p2)
	{
		m_compHomeBase._0024tce(p1, p2);
	}

	public bool _0024Tce(int p1, out int p2)
	{
		return m_compHomeBase._0024Tce(p1, out p2);
	}

	public void _0024uce(int p1)
	{
		m_compHomeBase._0024uce(p1);
	}

	public void _0024Uce(int p1)
	{
		m_compHomeBase._0024Uce(p1);
	}

	public bool _0024vce(int p1, out int p2)
	{
		return m_compHomeBase._0024vce(p1, out p2);
	}

	public void _0024Vce(out List<BagItem> p1)
	{
		m_compHomeBase._0024Vce(out p1);
	}

	public IEnumerable<int> _0024wce()
	{
		return m_compHomeBase._0024wce();
	}

	public bool _0024Wce(int p1, int p2, IEnumerable<int> p3, out int p4)
	{
		return _0024Wce(p1, p2, p3, out p4);
	}

	public void _0024xce(int p1, int p2, out List<BagItem> p3, List<HomeCookingSeasoningType> p4)
	{
		m_compHomeBase._0024xce(p1, p2, out p3, p4);
	}

	public bool _0024Xce(int p1, int p2, out int p3)
	{
		return m_compHomeBase._0024Xce(p1, p2, out p3);
	}

	public void _0024yce(int p1, int p2, out List<BagItem> p3)
	{
		m_compHomeBase._0024yce(p1, p2, out p3);
	}

	public int _0024Yce(int p1)
	{
		return m_compHomeBase._0024Yce(p1);
	}

	public void _0024zqD(IRectificationFuncParamProvider p1)
	{
		m_rectificationFuncParamContainer._0024zqD(p1);
	}

	public int _0024ZqD(RectificationFunctionType p1, int p2 = 0, int p3 = 0)
	{
		return m_rectificationFuncParamContainer._0024ZqD(p1, p2, p3);
	}

	public void _0024zce(List<PlantInfo> p1)
	{
		m_compHomeBase._0024zce(p1);
	}

	public bool _0024Zce(int p1, int p2, int p3, out int p4)
	{
		return m_compHomeBase._0024Zce(p1, p2, p3, out p4);
	}

	public DateTime _0024aCe(int p1, DateTime p2)
	{
		return m_compHomeBase._0024aCe(p1, p2);
	}

	public PlantInfo _0024ACe(int p1, int p2, int p3, DateTime p4, DateTime p5)
	{
		return m_compHomeBase._0024ACe(p1, p2, p3, p4, p5);
	}

	public bool _0024bCe(int p1, int p2, out int p3)
	{
		return m_compHomeBase._0024bCe(p1, p2, out p3);
	}

	public void _0024BCe(int p1, int p2)
	{
		m_compHomeBase._0024BCe(p1, p2);
	}

	public bool _0024cCe(int p1, int p2, out int p3)
	{
		return m_compHomeBase._0024cCe(p1, p2, out p3);
	}

	public void _0024CCe(int p1, int p2)
	{
		m_compHomeBase._0024CCe(p1, p2);
	}

	public List<ItemInfo> _0024dCe(int p1, int p2)
	{
		return m_compHomeBase._0024dCe(p1, p2);
	}

	public bool _0024DCe(int p1, int p2, out int p3)
	{
		return m_compHomeBase._0024DCe(p1, p2, out p3);
	}

	public void _0024eCe(int p1, int p2)
	{
		m_compHomeBase._0024eCe(p1, p2);
	}

	public List<int> _0024ECe()
	{
		return m_compHomeBase._0024ECe();
	}

	public List<int> _0024fCe(int p1)
	{
		return m_compHomeBase._0024fCe(p1);
	}

	public bool _0024FCe()
	{
		return m_compHomeBase._0024FCe();
	}

	public bool _0024gCe()
	{
		return m_compHomeBase._0024gCe();
	}

	public List<int> _0024GCe()
	{
		return m_compHomeBase._0024GCe();
	}

	public bool _0024hCe(int p1, int p2, out int p3, out List<int> p4)
	{
		return m_compHomeBase._0024hCe(p1, p2, out p3, out p4);
	}

	public bool _0024HCe(out int p1, out List<int> p2, out List<int> p3)
	{
		return m_compHomeBase._0024HCe(out p1, out p2, out p3);
	}

	public bool _0024iCe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		return m_compHomeBase._0024iCe(p1, p2, p3, out p4);
	}

	public bool _0024ICe(int p1, out int p2)
	{
		return m_compHomeBase._0024ICe(p1, out p2);
	}

	public bool _0024jCe(int p1, out int p2)
	{
		return m_compHomeBase._0024jCe(p1, out p2);
	}

	public void _0024JCe(HomeTravelInfo p1, bool p2)
	{
		m_compHomeBase._0024JCe(p1, p2);
	}

	public bool _0024kCe(int p1, out int p2)
	{
		return m_compHomeBase._0024kCe(p1, out p2);
	}

	public void _0024KCe(int p1)
	{
		m_compHomeBase._0024KCe(p1);
	}

	public bool _0024lCe(int p1, out int p2)
	{
		return m_compHomeBase._0024lCe(p1, out p2);
	}

	public void _0024LCe(int p1)
	{
		m_compHomeBase._0024LCe(p1);
	}

	public int _0024mCe(List<int> p1, List<int> p2)
	{
		return m_compHomeBase._0024mCe(p1, p2);
	}

	public List<ItemInfo> _0024MCe(int p1, int p2, List<int> p3)
	{
		return m_compHomeBase._0024MCe(p1, p2, p3);
	}

	public int _0024nCe()
	{
		return m_compHomeBase._0024nCe();
	}

	public List<ItemInfo> _0024NCe(bool p1, HomeTravelInfo p2, DateTime p3)
	{
		return m_compHomeBase._0024NCe(p1, p2, p3);
	}

	public double _0024oCe(int p1, List<int> p2, List<int> p3)
	{
		return m_compHomeBase._0024oCe(p1, p2, p3);
	}

	public int _0024OCe(int p1)
	{
		return m_compHomeBase._0024OCe(p1);
	}

	public bool _0024pCe()
	{
		return m_compHomeBase._0024pCe();
	}

	public bool _0024PCe(List<int> p1, out int p2, out int p3, out int p4)
	{
		return m_compHomeBase._0024PCe(p1, out p2, out p3, out p4);
	}

	public int _0024qCe(List<int> p1)
	{
		return m_compHomeBase._0024qCe(p1);
	}

	public IEnumerable<HomeTravelCharacterInfo> _0024QCe()
	{
		return m_compHomeBase._0024QCe();
	}

	public void _0024zPd(Action<IEnumerable<int>> p1)
	{
		_0024gLb._0024zPd(p1);
	}

	public void _0024ZPd(Action<IEnumerable<int>> p1)
	{
		_0024gLb._0024ZPd(p1);
	}

	public void _0024aqd(Action<IEnumerable<BagItem>> p1)
	{
		_0024gLb._0024aqd(p1);
	}

	public void _0024Aqd(Action<IEnumerable<BagItem>> p1)
	{
		_0024gLb._0024Aqd(p1);
	}

	public void _0024bqd(Action<int, int> p1)
	{
		_0024gLb._0024bqd(p1);
	}

	public void _0024Bqd(Action<int, int> p1)
	{
		_0024gLb._0024Bqd(p1);
	}

	public void _0024cqd(Action p1)
	{
		_0024gLb._0024cqd(p1);
	}

	public void _0024Cqd(Action<AppointCompleteInfo> p1)
	{
		_0024gLb._0024Cqd(p1);
	}

	public void _0024dqd(Action<AppointCompleteInfo> p1)
	{
		_0024gLb._0024dqd(p1);
	}

	public void _0024Dqd(Action<int, bool> p1)
	{
		_0024gLb._0024Dqd(p1);
	}

	public void _0024eqd(Action<int, bool> p1)
	{
		_0024gLb._0024eqd(p1);
	}

	public int _0024pjD()
	{
		return m_compBaoQingTianBase._0024pjD();
	}

	public BaoQingTianCaseInfo _0024PjD(int p1)
	{
		return m_compBaoQingTianBase._0024PjD(p1);
	}

	public bool _0024qjD(int p1, int p2, List<int> p3, out int p4)
	{
		return m_compBaoQingTianBase._0024qjD(p1, p2, p3, out p4);
	}

	public void _0024QjD(int p1, int p2)
	{
		m_compBaoQingTianBase._0024QjD(p1, p2);
	}

	public bool _0024rjD(int p1, out int p2)
	{
		return m_compBaoQingTianBase._0024rjD(p1, out p2);
	}

	public void _0024RjD(int p1, List<int> p2, bool p3)
	{
		m_compBaoQingTianBase._0024RjD(p1, p2, p3);
	}

	public bool _0024sjD(int p1)
	{
		return m_compBaoQingTianBase._0024sjD(p1);
	}

	public bool _0024SjD(int p1, out int p2)
	{
		return m_compBaoQingTianBase._0024SjD(p1, out p2);
	}

	public bool _0024flD(int p1, out int p2)
	{
		return _0024Jmb._0024flD(p1, out p2);
	}

	public void _0024FlD(int p1)
	{
		_0024Jmb._0024FlD(p1);
	}

	public bool _0024glD(int p1, out int p2)
	{
		return _0024Jmb._0024glD(p1, out p2);
	}

	public void _0024GlD(int p1)
	{
		_0024Jmb._0024GlD(p1);
	}

	public void _0024ZUd(bool p1, int p2, bool p3, BattleResultStatInfo p4)
	{
		_0024Jmb._0024ZUd(p1, p2, p3, p4);
	}

	public void _0024HlD(int p1)
	{
		_0024Jmb._0024HlD(p1);
	}

	public BossChallengeExEntryInfo _0024ilD(int p1)
	{
		return _0024Jmb._0024ilD(p1);
	}

	public BossChallengeExResultScoreInfo _0024hlD(int p1, bool p2)
	{
		return _0024Jmb._0024hlD(p1, p2);
	}

	public bool _0024IlD(int p1, bool p2, bool p3, List<int> p4, out int p5)
	{
		return _0024Jmb._0024IlD(p1, p2, p3, p4, out p5);
	}

	public IEnumerable<int> _0024jlD(int p1)
	{
		return _0024Jmb._0024jlD(p1);
	}

	public bool _0024kPD(int p1, out int p2, out bool p3)
	{
		return _0024kmb._0024kPD(p1, out p2, out p3);
	}

	public bool _0024KPD(CliqueChallengeEventInfo p1, out int p2)
	{
		return _0024kmb._0024KPD(p1, out p2);
	}

	public bool _0024lPD(List<CliqueChallengeEventInfo> p1, out int p2)
	{
		return _0024kmb._0024lPD(p1, out p2);
	}

	public bool _0024hPD(int p1, int p2, out int p3)
	{
		return _0024kmb._0024hPD(p1, p2, out p3);
	}

	public bool _0024HPD(List<CliqueChallengeCliqueType> p1, int p2, out int p3)
	{
		return _0024kmb._0024HPD(p1, p2, out p3);
	}

	public bool _0024iPD(out int p1)
	{
		return _0024kmb._0024iPD(out p1);
	}

	public void _0024uVd(int p1, int p2, out bool p3, out List<BagItem> p4)
	{
		_0024kmb._0024uVd(p1, p2, out p3, out p4);
	}

	public int _0024IPD(CliqueChallengeCliqueType p1, bool p2)
	{
		return _0024kmb._0024IPD(p1, p2);
	}

	public bool _0024jPD(int p1, List<int> p2, out int p3)
	{
		return _0024kmb._0024jPD(p1, p2, out p3);
	}

	public bool _0024JPD(int p1, List<int> p2, out int p3)
	{
		return _0024kmb._0024JPD(p1, p2, out p3);
	}

	public int _0024LPD(int p1)
	{
		return _0024kmb._0024LPD(p1);
	}

	public bool _0024mPD(int p1, IList<int> p2, out int p3)
	{
		return _0024kmb._0024mPD(p1, p2, out p3);
	}

	public int _0024MPD(int p1, IList<int> p2)
	{
		return _0024kmb._0024MPD(p1, p2);
	}

	public void _0024nPD()
	{
		_0024kmb._0024nPD();
	}

	public void _0024NPD(int p1)
	{
		_0024kmb._0024NPD(p1);
	}

	public ICliqueChallenge _0024oPD()
	{
		return _0024kmb._0024oPD();
	}

	public int _0024OPD()
	{
		return _0024kmb._0024OPD();
	}

	public int _0024pPD()
	{
		return _0024kmb._0024pPD();
	}

	public int _0024PPD()
	{
		return _0024kmb._0024PPD();
	}

	public int _0024qPD()
	{
		return _0024kmb._0024qPD();
	}

	public ConfigDataCliqueChallengeSMatchInfo _0024QPD()
	{
		return _0024kmb._0024QPD();
	}

	public int _0024rPD(CliqueChallengeCliqueType p1)
	{
		return _0024kmb._0024rPD(p1);
	}

	public int _0024RPD(CliqueChallengeCliqueType p1, int p2)
	{
		return _0024kmb._0024RPD(p1, p2);
	}

	public bool _0024sPD(int p1, int p2, int p3, out int p4)
	{
		return _0024kmb._0024sPD(p1, p2, p3, out p4);
	}

	public List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024SPD()
	{
		return _0024kmb._0024SPD();
	}

	public bool _0024tPD(int p1, int p2, out int p3)
	{
		return _0024kmb._0024tPD(p1, p2, out p3);
	}

	public int _0024TPD()
	{
		return _0024kmb._0024TPD();
	}

	public bool _0024uPD(CliqueChallengeCliqueType p1)
	{
		return _0024kmb._0024uPD(p1);
	}

	public bool _0024UPD(CliqueChallengeCliqueType p1)
	{
		return _0024kmb._0024UPD(p1);
	}

	public bool _0024tGD()
	{
		return _0024Kmb._0024tGD();
	}

	public T _0024TGD<T>(int p1) where T : IAbysslChallengeLevelBase
	{
		return _0024Kmb._0024TGD<T>(p1);
	}

	public IEnumerable<T> _0024uGD<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024Kmb._0024uGD<T>();
	}

	public int _0024UGD()
	{
		return _0024Kmb._0024UGD();
	}

	public int _0024vGD()
	{
		return _0024Kmb._0024vGD();
	}

	public void _0024yGD(AbysslChallengeOpenLevelInfo p1)
	{
		_0024Kmb._0024yGD(p1);
	}

	public bool _0024YGD(int p1, out int p2)
	{
		return _0024Kmb._0024YGD(p1, out p2);
	}

	public bool _0024zGD(int p1, out int p2)
	{
		return _0024Kmb._0024zGD(p1, out p2);
	}

	public void _0024ZGD(int p1)
	{
		_0024Kmb._0024ZGD(p1);
	}

	public void _0024ahD(int p1, BattleRecord p2, BattleResultStatInfo p3)
	{
		_0024Kmb._0024ahD(p1, p2, p3);
	}

	public bool _0024AhD(int p1, int p2, out int p3)
	{
		return _0024Kmb._0024AhD(p1, p2, out p3);
	}

	public void _0024bhD(int p1, int p2)
	{
		_0024Kmb._0024bhD(p1, p2);
	}

	public void _0024ehD(AbyssChallengeRoundGlobalInfo p1)
	{
		_0024Kmb._0024ehD(p1);
	}

	public AbyssChallengeRoundInfo _0024EhD()
	{
		return _0024Kmb._0024EhD();
	}

	public bool _0024fhD(int p1, bool p2, out int p3)
	{
		return _0024Kmb._0024fhD(p1, p2, out p3);
	}

	public bool _0024FhD(int p1, int p2, int p3, out int p4)
	{
		return _0024Kmb._0024FhD(p1, p2, p3, out p4);
	}

	public IEnumerable<int> _0024ihD()
	{
		return _0024Kmb._0024ihD();
	}

	public int _0024ghD()
	{
		return _0024Kmb._0024ghD();
	}

	public int _0024GhD(bool p1)
	{
		return _0024Kmb._0024GhD(p1);
	}

	public bool _0024IhD(int p1, out int p2)
	{
		return _0024Kmb._0024IhD(p1, out p2);
	}

	public int _0024HhD(int p1)
	{
		return _0024Kmb._0024HhD(p1);
	}

	public bool _0024khD(int p1, int p2, out int p3)
	{
		return _0024Kmb._0024khD(p1, p2, out p3);
	}

	public WeekDropInfo _0024jhD(ConfigDataAbysslChallengeSweepInfo p1, DateTime p2)
	{
		return _0024Kmb._0024jhD(p1, p2);
	}

	public int _0024JhD()
	{
		return _0024Kmb._0024JhD();
	}

	public IReadOnlyRaffle GetReadOnlyRaffle()
	{
		return _0024lmb.GetReadOnlyRaffle();
	}

	public Raffle GetRaffle()
	{
		return _0024lmb.GetRaffle();
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int p1)
	{
		return _0024lmb.GetReadOnlyPinBallSlotMachineById(p1);
	}

	public bool CanDrawFromPinBallSlotMachine(int p1, int p2, int p3, out int p4)
	{
		return _0024lmb.CanDrawFromPinBallSlotMachine(p1, p2, p3, out p4);
	}

	public bool _0024rCe(int p1, out int p2)
	{
		return _0024Lmb._0024rCe(p1, out p2);
	}

	public bool _0024RCe(int p1, out int p2)
	{
		return _0024Lmb._0024RCe(p1, out p2);
	}

	public bool _0024sCe(int p1, out int p2)
	{
		return _0024Lmb._0024sCe(p1, out p2);
	}

	public bool _0024SCe(int p1)
	{
		return _0024Lmb._0024SCe(p1);
	}

	public bool _0024tCe(int p1, List<BagItem> p2, out int p3)
	{
		return _0024Lmb._0024tCe(p1, p2, out p3);
	}

	public int _0024TCe()
	{
		return _0024Lmb._0024TCe();
	}

	public List<JewelryPlanInfo> _0024uCe(int p1)
	{
		return _0024mmb._0024uCe(p1);
	}

	public JewelryPlanInfo _0024UCe(int p1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024vCe(int p1, int p2)
	{
		return _0024mmb._0024vCe(p1, p2);
	}

	public bool _0024VCe(JewelryPlanInfo p1, out int p2)
	{
		return _0024mmb._0024VCe(p1, out p2);
	}

	public bool _0024wCe(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public bool _0024WCe(int p1, int p2, out int p3)
	{
		return _0024mmb._0024WCe(p1, p2, out p3);
	}

	public MinBattlePowerCharJewelryInfo _0024xCe(List<InstanceBagItem> p1)
	{
		return _0024mmb._0024xCe(p1);
	}

	public InstanceBagItem _0024XCe(List<InstanceBagItem> p1)
	{
		return _0024mmb._0024XCe(p1);
	}

	public TianDiZhanJiEntryInfo _0024yCe(int p1)
	{
		return _0024Mmb._0024yCe(p1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024YCe(int p1)
	{
		return _0024Mmb._0024YCe(p1);
	}

	public IEnumerable<int> _0024zCe()
	{
		return _0024Mmb._0024zCe();
	}

	public bool _0024ZCe(int p1, int p2, IEnumerable<int> p3, out int p4)
	{
		return _0024Mmb._0024ZCe(p1, p2, p3, out p4);
	}

	public bool _0024ade(int p1, out int p2)
	{
		return _0024Mmb._0024ade(p1, out p2);
	}

	public List<TianDiJourneyMilestoneItem> _0024Ade(DateTime p1, DateTime p2)
	{
		return _0024nmb._0024Ade(p1, p2);
	}

	public int _0024bde(int p1)
	{
		return _0024nmb._0024bde(p1);
	}

	public TearlessGateGridInfo _0024Bde(Grid2D p1)
	{
		return _0024Nmb._0024Bde(p1);
	}

	public bool _0024cde(int p1, List<int> p2, out int p3)
	{
		return _0024Nmb._0024cde(p1, p2, out p3);
	}

	public bool _0024Cde(out int p1)
	{
		return _0024Nmb._0024Cde(out p1);
	}

	public bool _0024dde(Grid2D p1, out int p2)
	{
		return _0024Nmb._0024dde(p1, out p2);
	}

	public bool _0024Dde(Grid2D p1, int p2, int p3, out int p4)
	{
		return _0024Nmb._0024Dde(p1, p2, p3, out p4);
	}

	public bool _0024ede(Grid2D p1, List<int> p2, int p3, out int p4)
	{
		return _0024Nmb._0024ede(p1, p2, p3, out p4);
	}

	public bool _0024Ede(out int p1)
	{
		return _0024Nmb._0024Ede(out p1);
	}

	public bool _0024fde(Grid2D p1, out int p2)
	{
		return _0024Nmb._0024fde(p1, out p2);
	}

	public bool _0024Fde(Grid2D p1, out int p2)
	{
		return _0024Nmb._0024Fde(p1, out p2);
	}

	public HashSet<int> _0024gde()
	{
		return _0024Nmb._0024gde();
	}

	public int _0024Gde()
	{
		return _0024Nmb._0024Gde();
	}

	public int _0024hde()
	{
		return _0024Nmb._0024hde();
	}

	public bool _0024Hde(Grid2D p1, int p2, int p3, out TearlessGateStoreItem p4, out int p5)
	{
		return _0024Nmb._0024Hde(p1, p2, p3, out p4, out p5);
	}

	public bool _0024ide(out int p1)
	{
		return _0024Nmb._0024ide(out p1);
	}

	public bool _0024Ide(out int p1)
	{
		return _0024Nmb._0024Ide(out p1);
	}

	public bool _0024jde(int p1, int p2, out TearlessGateStoreItem p3, out int p4)
	{
		return _0024Nmb._0024jde(p1, p2, out p3, out p4);
	}

	public int _0024Jde(int p1)
	{
		return _0024Nmb._0024Jde(p1);
	}

	public int _0024kde()
	{
		return _0024Nmb._0024kde();
	}

	public bool _0024Kde(int p1)
	{
		return _0024Nmb._0024Kde(p1);
	}

	public TearlessGateMonster _0024lde(Grid2D p1)
	{
		return _0024Nmb._0024lde(p1);
	}

	public bool _0024Lde(int p1, Grid2D p2, out int p3)
	{
		return _0024Nmb._0024Lde(p1, p2, out p3);
	}

	public int _0024mde(int p1)
	{
		return _0024Nmb._0024mde(p1);
	}

	public int _0024Mde()
	{
		return _0024Nmb._0024Mde();
	}

	public List<int> _0024mRD()
	{
		return _0024omb._0024mRD();
	}

	public bool _0024MRD(int p1)
	{
		return _0024omb._0024MRD(p1);
	}

	public bool _0024nRD(int p1, bool p2, out int p3)
	{
		return _0024omb._0024nRD(p1, p2, out p3);
	}

	public List<DunHuangMuralRegionInfo> _0024NRD(int p1)
	{
		return _0024omb._0024NRD(p1);
	}

	public bool _0024oRD(int p1, List<DunHuangMuralRegionInfo> p2, out int p3)
	{
		return _0024omb._0024oRD(p1, p2, out p3);
	}

	public bool _0024ORD(int p1, out int p2)
	{
		return _0024omb._0024ORD(p1, out p2);
	}

	public bool _0024pRD(int p1)
	{
		return _0024omb._0024pRD(p1);
	}

	public bool _0024cvD(int p1, int p2, List<int> p3, out int p4)
	{
		return _0024Omb._0024cvD(p1, p2, p3, out p4);
	}

	public int _0024CvD()
	{
		return _0024Omb._0024CvD();
	}

	public int _0024dvD()
	{
		return _0024Omb._0024dvD();
	}

	public int _0024DvD(int p1)
	{
		return _0024Omb._0024DvD(p1);
	}

	public int _0024evD()
	{
		return _0024Omb._0024evD();
	}

	public Dictionary<int, int> _0024EvD()
	{
		return _0024Omb._0024EvD();
	}

	public bool _0024kiD(int p1, out int p2)
	{
		return _0024qmb._0024kiD(p1, out p2);
	}

	public bool _0024nde(int p1, int p2, out int p3)
	{
		return _0024Qmb._0024nde(p1, p2, out p3);
	}

	public bool _0024Nde(int p1, int p2)
	{
		return _0024Qmb._0024Nde(p1, p2);
	}

	public bool _0024ode(int p1, int p2, out int p3)
	{
		return _0024smb._0024ode(p1, p2, out p3);
	}

	public bool _0024Ode(int p1)
	{
		return _0024smb._0024Ode(p1);
	}

	public bool _0024pde(int p1, out int p2)
	{
		return _0024vmb._0024pde(p1, out p2);
	}

	public bool _0024Pde(int p1, out int p2)
	{
		return _0024vmb._0024Pde(p1, out p2);
	}

	public bool _0024qde(int p1)
	{
		return _0024vmb._0024qde(p1);
	}

	public IEnumerable<int> _0024Qde(RiftChapterDifficult p1, out int p2)
	{
		return _0024vmb._0024Qde(p1, out p2);
	}

	public DateTime _0024rde(int p1)
	{
		return _0024vmb._0024rde(p1);
	}

	public int _0024Rde(int p1)
	{
		return _0024vmb._0024Rde(p1);
	}

	public int _0024sde(int p1)
	{
		return _0024vmb._0024sde(p1);
	}

	public IEnumerable<int> _0024Sde(int p1)
	{
		return _0024vmb._0024Sde(p1);
	}

	public void _0024tde(int p1)
	{
		_0024vmb._0024tde(p1);
	}

	public bool _0024Tde(int p1, out int p2)
	{
		return _0024vmb._0024Tde(p1, out p2);
	}

	public bool _0024GGD(int p1, out int p2)
	{
		return _0024Xmb._0024GGD(p1, out p2);
	}

	public bool _0024hGD(int p1, int p2, out int p3)
	{
		return _0024Xmb._0024hGD(p1, p2, out p3);
	}

	public bool _0024HGD(int p1, out int p2)
	{
		return _0024Xmb._0024HGD(p1, out p2);
	}

	public bool _0024pqD(int p1, out int p2)
	{
		return _0024ymb._0024pqD(p1, out p2);
	}

	public bool _0024PqD(int p1, out int p2)
	{
		return _0024ymb._0024PqD(p1, out p2);
	}

	public bool _0024qqD(int p1, out int p2)
	{
		return _0024ymb._0024qqD(p1, out p2);
	}

	public bool _0024QqD(int p1, out int p2)
	{
		return _0024ymb._0024QqD(p1, out p2);
	}

	public bool _0024rqD(int p1, out int p2)
	{
		return _0024ymb._0024rqD(p1, out p2);
	}

	public int _0024RqD(int p1)
	{
		return _0024ymb._0024RqD(p1);
	}

	public IDictionary<int, int> _0024sqD(int p1)
	{
		return _0024ymb._0024sqD(p1);
	}

	public bool _0024SqD(int p1, out int p2)
	{
		return _0024ymb._0024SqD(p1, out p2);
	}

	public bool _0024HUD(int p1, out int p2)
	{
		return _0024Ymb._0024HUD(p1, out p2);
	}

	public void _0024iUD(int p1)
	{
		_0024Ymb._0024iUD(p1);
	}

	public bool _0024IUD(List<int> p1, int p2, out int p3)
	{
		return _0024Ymb._0024IUD(p1, p2, out p3);
	}

	public IStaticActor _0024QuD(int p1)
	{
		return _0024Ymb._0024QuD(p1);
	}

	public IEnumerable<IStaticActor> _0024ruD()
	{
		return _0024Ymb._0024ruD();
	}

	public int _0024RuD()
	{
		return _0024Ymb._0024RuD();
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024PuD(int p1)
	{
		return _0024Ymb._0024PuD(p1);
	}

	public IEnumerable<int> _0024quD(int p1)
	{
		return _0024Ymb._0024quD(p1);
	}

	public bool _0024GUD(int p1, int p2, int p3, out int p4)
	{
		return _0024Ymb._0024GUD(p1, p2, p3, out p4);
	}

	public void _0024hUD(int p1, int p2, int p3)
	{
		_0024Ymb._0024hUD(p1, p2, p3);
	}

	public bool _0024CQD(IEnumerable<int> p1, out int p2)
	{
		return _0024zmb._0024CQD(p1, out p2);
	}

	public void _0024dQD(IEnumerable<int> p1)
	{
		_0024zmb._0024dQD(p1);
	}

	public bool _0024DQD(int p1, out int p2)
	{
		return _0024zmb._0024DQD(p1, out p2);
	}

	public void _0024eQD(int p1)
	{
		_0024zmb._0024eQD(p1);
	}

	public void _0024EQD(int p1, bool p2, List<int> p3)
	{
		_0024zmb._0024EQD(p1, p2, p3);
	}

	public IEnumerable<int> _0024fQD()
	{
		return _0024zmb._0024fQD();
	}

	public JiuRuProEntryInfo _0024ude()
	{
		return _0024dMb._0024ude();
	}

	public int _0024Ude()
	{
		return _0024dMb._0024Ude();
	}

	public int _0024TlD()
	{
		return _0024cMb._0024TlD();
	}

	public List<CharSimplestInfo> _0024ulD(List<int> p1)
	{
		return _0024cMb._0024ulD(p1);
	}

	public List<CharInstanceInfo> _0024UlD()
	{
		return _0024cMb._0024UlD();
	}

	public bool _0024vlD(List<int> p1, out int p2)
	{
		return _0024cMb._0024vlD(p1, out p2);
	}

	public bool _0024VlD(List<int> p1, out int p2)
	{
		return _0024cMb._0024VlD(p1, out p2);
	}

	public bool _0024wlD(int p1, bool p2, out int p3)
	{
		return _0024cMb._0024wlD(p1, p2, out p3);
	}

	public BotGameGSEntryInfo _0024WlD()
	{
		return _0024cMb._0024WlD();
	}

	public void _0024xlD(BotGameSeasonRedisInfo p1)
	{
		_0024cMb._0024xlD(p1);
	}

	public BotGameSeasonRedisInfo _0024XlD()
	{
		return _0024cMb._0024XlD();
	}

	public void _0024ylD(BotGameBottedInfo p1)
	{
		_0024cMb._0024ylD(p1);
	}

	public BotGameBottedInfo _0024YlD()
	{
		return _0024cMb._0024YlD();
	}

	public bool _0024zlD(int p1, out int p2)
	{
		return _0024cMb._0024zlD(p1, out p2);
	}

	public bool _0024ZlD(out int p1)
	{
		return _0024cMb._0024ZlD(out p1);
	}

	public bool _0024aLD(int p1, out int p2)
	{
		return _0024cMb._0024aLD(p1, out p2);
	}

	public bool _0024ALD(int p1, out int p2)
	{
		return _0024cMb._0024ALD(p1, out p2);
	}

	public bool _0024bLD(out int p1)
	{
		return _0024cMb._0024bLD(out p1);
	}

	public void _0024BLD(BotGameAidLogInfo p1)
	{
		_0024cMb._0024BLD(p1);
	}

	public List<BotGameAidLogInfo> _0024cLD()
	{
		return _0024cMb._0024cLD();
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024emD()
	{
		return _0024BMb._0024emD();
	}

	public CTriditionalStyleEntryInfo _0024EmD(int p1)
	{
		return _0024BMb._0024EmD(p1);
	}

	public bool _0024fmD(int p1, int p2, int p3, out int p4)
	{
		return _0024BMb._0024fmD(p1, p2, p3, out p4);
	}

	public int _0024FmD()
	{
		return _0024MLb._0024KKd(0);
	}

	public int _0024gmD()
	{
		return _0024MLb._0024KKd(1);
	}

	public bool _0024kMD(int p1, List<int> p2, Dictionary<int, int> p3, out int p4)
	{
		return _0024DMb._0024kMD(p1, p2, p3, out p4);
	}

	public bool _0024KMD(int p1, out int p2)
	{
		return _0024DMb._0024KMD(p1, out p2);
	}

	public List<ConfigDataCelebrifyStoryOriginInfo> _0024LMD(int p1)
	{
		return _0024DMb._0024LMD(p1);
	}

	public int _0024mMD(int p1)
	{
		return _0024DMb._0024mMD(p1);
	}

	public int _0024MMD()
	{
		return _0024DMb._0024MMD();
	}

	public CelebrityStoryEntryInfo _0024nMD()
	{
		return _0024DMb._0024nMD();
	}

	public bool _0024gQD()
	{
		return _0024rmb._0024gQD();
	}

	public IStaticActor _0024GQD(int p1)
	{
		return _0024rmb._0024GQD(p1);
	}

	public IEnumerable<IStaticActor> _0024hQD()
	{
		return _0024rmb._0024hQD();
	}

	public bool _0024HQD(out int p1)
	{
		return _0024rmb._0024HQD(out p1);
	}

	public bool _0024iQD(out int p1)
	{
		return _0024rmb._0024iQD(out p1);
	}

	public bool _0024IQD(int p1, int p2, bool p3, out int p4)
	{
		return _0024rmb._0024IQD(p1, p2, p3, out p4);
	}

	public bool _0024jQD(int p1, int p2, bool p3, out int p4)
	{
		return _0024rmb._0024jQD(p1, p2, p3, out p4);
	}

	public bool _0024JQD(int p1, long p2, out int p3)
	{
		return _0024rmb._0024JQD(p1, p2, out p3);
	}

	public bool _0024kQD(int p1, CharacterEquipType p2, out int p3)
	{
		return _0024rmb._0024kQD(p1, p2, out p3);
	}

	public bool _0024KQD(int p1, long p2, int p3, out int p4)
	{
		return _0024rmb._0024KQD(p1, p2, p3, out p4);
	}

	public bool _0024lQD(int p1, long p2, out int p3)
	{
		return _0024rmb._0024lQD(p1, p2, out p3);
	}

	public bool _0024rRD(int p1, bool p2, out int p3)
	{
		return _0024xmb._0024rRD(p1, p2, out p3);
	}

	public bool _0024RRD(int p1, out int p2)
	{
		return _0024xmb._0024RRD(p1, out p2);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024TOE(EquipSeparatorType p1)
	{
		return _0024umb._0024TOE(p1);
	}

	public void _0024uOE(EquipSeparatorType p1, List<PlayerTeamBattleFormationInfo.ReInforceItem> p2)
	{
		_0024umb._0024uOE(p1, p2);
	}

	public bool _0024AtD(EquipSeparatorType p1, out int p2)
	{
		return _0024umb._0024AtD(p1, out p2);
	}

	public bool _0024btD(EquipSeparatorType p1, out int p2)
	{
		return _0024umb._0024btD(p1, out p2);
	}

	public bool _0024BtD(EquipSeparatorType p1, out int p2)
	{
		return _0024umb._0024BtD(p1, out p2);
	}

	public bool _0024ctD(EquipSeparatorType p1, int p2, out int p3)
	{
		return _0024umb._0024ctD(p1, p2, out p3);
	}

	public bool _0024CtD(EquipSeparatorType p1, int p2, int p3, bool p4, bool p5, out int p6)
	{
		return _0024umb._0024CtD(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024dtD(EquipSeparatorType p1, int p2, out int p3, out int p4, out List<int> p5, out List<int> p6)
	{
		return _0024umb._0024dtD(p1, p2, out p3, out p4, out p5, out p6);
	}

	public bool _0024DtD(EquipSeparatorType p1, int p2)
	{
		return _0024umb._0024DtD(p1, p2);
	}

	public bool _0024etD(EquipSeparatorType p1, int p2, int p3, long p4, bool p5, out int p6)
	{
		return _0024umb._0024etD(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024EtD(EquipSeparatorType p1, int p2, long p3, int p4, bool p5, out int p6)
	{
		return _0024umb._0024EtD(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024ftD(EquipSeparatorType p1, int p2, int p3, int p4, bool p5, out int p6)
	{
		return _0024umb._0024ftD(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024FtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		return _0024umb._0024FtD(p1, p2, p3, out p4);
	}

	public bool _0024gtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		return _0024umb._0024gtD(p1, p2, p3, out p4);
	}

	public bool _0024GtD(EquipSeparatorType p1, int p2, int p3, out int p4)
	{
		return _0024umb._0024GtD(p1, p2, p3, out p4);
	}

	public bool _0024htD(EquipSeparatorType p1, int p2, bool p3, ref int p4, int p5, out int p6)
	{
		return _0024umb._0024htD(p1, p2, p3, ref p4, p5, out p6);
	}

	public int _0024HtD(EquipSeparatorType p1, int p2)
	{
		return _0024umb._0024HtD(p1, p2);
	}

	public InstanceBagItem _0024itD(EquipSeparatorType p1, List<InstanceBagItem> p2)
	{
		return _0024umb._0024itD(p1, p2);
	}

	public IStaticActor _0024ItD(EquipSeparatorType p1, int p2)
	{
		return _0024umb._0024ItD(p1, p2);
	}

	public List<int> _0024jtD(EquipSeparatorType p1)
	{
		return _0024umb._0024jtD(p1);
	}

	public bool _0024ITD(IFaBaoActor p1, FaBaoCondInfo p2, out int p3)
	{
		return _0024pmb._0024ITD(p1, p2, out p3);
	}

	public bool _0024jTD(IFaBaoActor p1, List<FaBaoCondInfo> p2, out int p3)
	{
		return _0024pmb._0024jTD(p1, p2, out p3);
	}

	public bool _0024xtD(out int p1)
	{
		return _0024pmb._0024xtD(out p1);
	}

	public bool _0024XtD(out int p1)
	{
		return _0024pmb._0024XtD(out p1);
	}

	public IEnumerable<IFaBaoActor> _0024ytD()
	{
		return _0024pmb._0024ytD();
	}

	public IFaBaoActor _0024YtD(int p1)
	{
		return _0024pmb._0024YtD(p1);
	}

	public bool _0024ztD(int p1, out int p2)
	{
		return _0024pmb._0024ztD(p1, out p2);
	}

	public bool _0024ZtD(int p1, int p2, out int p3)
	{
		return _0024pmb._0024ZtD(p1, p2, out p3);
	}

	public bool _0024aTD(int p1, out int p2)
	{
		return _0024pmb._0024aTD(p1, out p2);
	}

	public bool _0024ATD(int p1, int p2, out int p3)
	{
		return _0024pmb._0024ATD(p1, p2, out p3);
	}

	public bool _0024bTD(int p1, int p2, out int p3)
	{
		return _0024pmb._0024bTD(p1, p2, out p3);
	}

	public bool _0024BTD(int p1, int p2, int p3, out int p4)
	{
		return _0024pmb._0024BTD(p1, p2, p3, out p4);
	}

	public int _0024cTD()
	{
		return _0024pmb._0024cTD();
	}

	public bool _0024CTD(int p1)
	{
		return _0024pmb._0024CTD(p1);
	}

	public bool _0024dTD(int p1, int p2, int p3, out int p4)
	{
		return _0024pmb._0024dTD(p1, p2, p3, out p4);
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024DTD()
	{
		return _0024pmb._0024DTD();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024eTD(FaBaoLinbaoType p1)
	{
		return _0024pmb._0024eTD(p1);
	}

	public IFaBaoActor _0024ETD(int p1)
	{
		return _0024pmb._0024ETD(p1);
	}

	public Dictionary<int, IFaBaoActor> _0024fTD()
	{
		return _0024pmb._0024fTD();
	}

	public int _0024gTD(int p1)
	{
		return _0024pmb._0024gTD(p1);
	}

	public bool _0024FTD(int p1)
	{
		return _0024pmb._0024FTD(p1);
	}

	public bool _0024GTD(int p1)
	{
		return _0024pmb._0024GTD(p1);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024hTD()
	{
		return _0024pmb._0024hTD();
	}

	public bool _0024HTD(int p1, out int p2)
	{
		return _0024pmb._0024HTD(p1, out p2);
	}

	public bool _0024iTD(Dictionary<int, int> p1, out int p2)
	{
		return _0024pmb._0024iTD(p1, out p2);
	}

	public bool _0024tTD(int p1, int p2, out int p3)
	{
		return _0024Wmb._0024tTD(p1, p2, out p3);
	}

	public void _0024TTD(int p1, int p2)
	{
		_0024Wmb._0024TTD(p1, p2);
	}

	public void _0024uTD(int p1, int p2, List<int> p3, List<int> p4)
	{
		_0024Wmb._0024uTD(p1, p2, p3, p4);
	}

	public int _0024UTD(int p1)
	{
		return _0024Wmb._0024UTD(p1);
	}

	public FaBaoChallengeDifficultyInfo _0024vTD(int p1)
	{
		return _0024Wmb._0024vTD(p1);
	}

	public ConfigDataFengShenEntryInfo _0024KuD()
	{
		return _0024Ymb._0024KuD();
	}

	public bool _0024luD(int p1, int p2, out int p3)
	{
		return _0024Ymb._0024luD(p1, p2, out p3);
	}

	public bool _0024LuD(out int p1)
	{
		return _0024Ymb._0024LuD(out p1);
	}

	public bool _0024muD(int p1, out int p2)
	{
		return _0024Ymb._0024muD(p1, out p2);
	}

	public bool _0024MuD(int p1, int p2, bool p3, out int p4)
	{
		return _0024Ymb._0024MuD(p1, p2, p3, out p4);
	}

	public bool _0024nuD(int p1, int p2, bool p3, out int p4)
	{
		return _0024Ymb._0024nuD(p1, p2, p3, out p4);
	}

	public bool _0024NuD(int p1, out int p2)
	{
		return _0024Ymb._0024NuD(p1, out p2);
	}

	public bool _0024ouD(out int p1)
	{
		return _0024Ymb._0024ouD(out p1);
	}

	public bool _0024OuD(List<int> p1, out int p2)
	{
		return _0024Ymb._0024OuD(p1, out p2);
	}

	public bool _0024puD(out int p1)
	{
		return _0024Ymb._0024puD(out p1);
	}

	public ConfigDataGDTribulationEntryInfo _0024gVD()
	{
		return _0024AMb._0024gVD();
	}

	public bool _0024iVD(int p1, int p2, int p3, out int p4)
	{
		return _0024AMb._0024iVD(p1, p2, p3, out p4);
	}

	public bool _0024IVD(int p1, int p2, int p3, out int p4)
	{
		return _0024AMb._0024IVD(p1, p2, p3, out p4);
	}

	public bool _0024jVD(int p1, int p2, int p3, out int p4)
	{
		return _0024AMb._0024jVD(p1, p2, p3, out p4);
	}

	public bool _0024JVD(int p1, int p2, out int p3)
	{
		return _0024AMb._0024JVD(p1, p2, out p3);
	}

	public bool _0024kVD(int p1, int p2, out int p3)
	{
		return _0024AMb._0024kVD(p1, p2, out p3);
	}

	public bool _0024KVD(int p1, int p2, int p3, out int p4)
	{
		return _0024AMb._0024KVD(p1, p2, p3, out p4);
	}

	public IStaticActor _0024lVD(int p1, int p2)
	{
		return _0024AMb._0024lVD(p1, p2);
	}

	public bool _0024GVD(int p1, int p2, out int p3)
	{
		return _0024AMb._0024GVD(p1, p2, out p3);
	}

	public bool _0024hVD(int p1, int p2)
	{
		return _0024AMb._0024hVD(p1, p2);
	}

	public bool _0024LVD(int p1, int p2, out int p3)
	{
		return _0024AMb._0024LVD(p1, p2, out p3);
	}

	public bool _0024mVD(int p1, int p2, int p3, bool p4, out int p5)
	{
		return _0024AMb._0024mVD(p1, p2, p3, p4, out p5);
	}

	public bool _0024MVD(int p1, int p2, int p3, bool p4, out List<int> p5, out int p6)
	{
		return _0024AMb._0024MVD(p1, p2, p3, p4, out p5, out p6);
	}

	public bool _0024nVD(int p1, int p2, out List<int> p3, out int p4)
	{
		return _0024AMb._0024nVD(p1, p2, out p3, out p4);
	}

	public bool _0024NVD(int p1, int p2, out int p3)
	{
		return _0024AMb._0024NVD(p1, p2, out p3);
	}

	public bool _0024HVD(int p1)
	{
		return _0024AMb._0024HVD(p1);
	}

	public ConfigDataHotSpringGameInfo _0024vde()
	{
		return _0024Zmb._0024vde();
	}

	public bool _0024Vde(int p1, out int p2)
	{
		return _0024Zmb._0024Vde(p1, out p2);
	}

	public bool _0024wde(int p1, int p2, HotSpringGameStatisticInfo p3, out int p4)
	{
		return _0024Zmb._0024wde(p1, p2, p3, out p4);
	}

	public bool _0024Wde(out int p1)
	{
		return _0024Zmb._0024Wde(out p1);
	}

	public bool _0024xde(int p1, int p2, out int p3)
	{
		return _0024Zmb._0024xde(p1, p2, out p3);
	}

	public bool _0024Xde(out int p1)
	{
		return _0024Zmb._0024Xde(out p1);
	}

	public int _0024yde(int p1)
	{
		return _0024Zmb._0024yde(p1);
	}

	public int _0024Yde(int p1)
	{
		return _0024Zmb._0024Yde(p1);
	}

	public int _0024zde(int p1)
	{
		return _0024yde(p1);
	}

	public int _0024Zde(int p1, int p2, int p3)
	{
		return _0024bMb._0024nLe(p1, p2, p3);
	}

	public bool _0024aDe(int p1, int p2, int p3, int p4)
	{
		return _0024BMb._0024GmD(p1, p2, p3, p4);
	}

	public int _0024ADe(int p1, int p2)
	{
		return _0024BMb._0024hmD(p1, p2);
	}

	public bool _0024bDe(int p1, int p2)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024BMb._0024EmD(p1);
		if (cTriditionalStyleEntryInfo == null)
		{
			return false;
		}
		if (!cTriditionalStyleEntryInfo.LevelInfos.TryGetValue(p2, out var value))
		{
			return false;
		}
		return value.FirstPass;
	}

	public int _0024BDe(int p1, bool p2)
	{
		return _0024NLb._0024eLe(p1, p2);
	}

	public ConfigDataJiuRuProEntryInfo _0024cDe()
	{
		return _0024dMb._0024cDe();
	}

	public bool _0024CDe(int p1, int p2, List<int> p3, out int p4)
	{
		return _0024dMb._0024CDe(p1, p2, p3, out p4);
	}

	public bool _0024dDe(int p1, out int p2)
	{
		return _0024Vmb._0024dDe(p1, out p2);
	}

	public bool _0024DDe(int p1, out int p2)
	{
		return _0024Vmb._0024DDe(p1, out p2);
	}

	public bool _0024eDe(out int p1)
	{
		return _0024Vmb._0024eDe(out p1);
	}

	public bool _0024fDe(int p1, int p2, out int p3)
	{
		return _0024hMb._0024fDe(p1, p2, out p3);
	}

	public bool _0024FDe(int p1, int p2, List<int> p3, out int p4)
	{
		return _0024hMb._0024FDe(p1, p2, p3, out p4);
	}

	public bool _0024gDe(int p1, out int p2)
	{
		return _0024hMb._0024gDe(p1, out p2);
	}

	public bool _0024GDe(int p1, int p2, List<int> p3, out int p4)
	{
		return _0024hMb._0024GDe(p1, p2, p3, out p4);
	}

	public bool _0024hDe(int p1, int p2, out int p3)
	{
		return _0024hMb._0024hDe(p1, p2, out p3);
	}

	public bool _0024HDe(int p1, int p2, out int p3)
	{
		return _0024hMb._0024HDe(p1, p2, out p3);
	}

	public bool _0024iDe(int p1, out int p2)
	{
		return _0024hMb._0024iDe(p1, out p2);
	}

	public bool _0024IDe(int p1, int p2, List<int> p3, out int p4, out int p5)
	{
		return _0024hMb._0024IDe(p1, p2, p3, out p4, out p5);
	}

	public long _0024jDe(int p1)
	{
		return _0024hMb._0024jDe(p1);
	}

	public bool _0024JDe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		return _0024hMb._0024JDe(p1, p2, p3, out p4);
	}

	public bool _0024kDe(int p1, out MajorBattleFieldMap p2, out int p3)
	{
		return _0024hMb._0024kDe(p1, out p2, out p3);
	}

	public bool _0024KDe(int p1, int p2, out int p3, out int p4)
	{
		return _0024hMb._0024KDe(p1, p2, out p3, out p4);
	}

	public bool _0024lDe(int p1, int p2, out int p3, out int p4)
	{
		return _0024hMb._0024lDe(p1, p2, out p3, out p4);
	}

	public IEnumerable<MajorBattleFieldEntryInfo> _0024LDe()
	{
		return _0024hMb._0024LDe();
	}

	public bool _0024mDe(int p1, int p2, out int p3, out int p4)
	{
		return _0024hMb._0024mDe(p1, p2, out p3, out p4);
	}

	public bool _0024MDe(int p1, int p2, out List<int> p3, out int p4)
	{
		return _0024hMb._0024MDe(p1, p2, out p3, out p4);
	}

	public bool _0024nDe(int p1, int p2, out List<MajorBattleFieldReachableGridInfo> p3, out int p4)
	{
		return _0024hMb._0024nDe(p1, p2, out p3, out p4);
	}

	public bool _0024NDe(int p1, int p2, int p3, out List<MajorBattleFieldReachableGridInfo> p4, out bool p5, out int p6)
	{
		return _0024hMb._0024NDe(p1, p2, p3, out p4, out p5, out p6);
	}

	public MajorBattleFieldEntryInfo _0024ODe(int p1)
	{
		return _0024hMb._0024ODe(p1);
	}

	public MajorBattleFieldRunInfo _0024pDe(int p1)
	{
		return _0024hMb._0024pDe(p1);
	}

	public MajorBattleFieldTeamInfo _0024PDe(int p1, int p2)
	{
		return _0024hMb._0024PDe(p1, p2);
	}

	public MajorBattleFieldGridInfo _0024qDe(int p1, int p2)
	{
		return _0024hMb._0024qDe(p1, p2);
	}

	public bool _0024QDe(int p1, int p2, out int p3, out int p4)
	{
		return _0024hMb._0024QDe(p1, p2, out p3, out p4);
	}

	public bool _0024rDe(int p1, int p2, out List<BattleNpcInitInfo> p3, out int p4)
	{
		return _0024hMb._0024rDe(p1, p2, out p3, out p4);
	}

	public bool _0024RDe()
	{
		return _0024EMb._0024RDe();
	}

	public bool _0024sDe()
	{
		return _0024EMb._0024sDe();
	}

	public void _0024SDe(out List<ItemInfo> p1, out int p2, out int p3)
	{
		_0024EMb._0024SDe(out p1, out p2, out p3);
	}

	public bool _0024tDe(GameFunctionType p1, out int p2)
	{
		return _0024EMb._0024tDe(p1, out p2);
	}

	public bool _0024TDe(out int p1)
	{
		return _0024EMb._0024TDe(out p1);
	}

	public bool _0024uDe()
	{
		return _0024NLb._0024uDe();
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024UDe()
	{
		return _0024NLb._0024UDe();
	}

	public GSPVPLobbyInfo _0024vDe()
	{
		return _0024NLb._0024vDe();
	}

	public bool _0024VDe(int p1, List<int> p2, List<int> p3, out int p4)
	{
		return _0024NLb._0024VDe(p1, p2, p3, out p4);
	}

	public List<CharInstanceInfo> _0024wDe(PVPLobbyBattleModeType p1)
	{
		return _0024NLb._0024wDe(p1);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024WDe(PVPLobbyBattleModeType p1)
	{
		return _0024NLb._0024WDe(p1);
	}

	public void _0024xDe(PVPLobbyRoomBaseInfo p1)
	{
		_0024NLb._0024xDe(p1);
	}

	public void _0024XDe(PVPLobbyRoomBaseInfo p1)
	{
		_0024NLb._0024XDe(p1);
	}

	public bool _0024yDe(PVPLobbyRoomUpdateState p1)
	{
		return _0024NLb._0024yDe(p1);
	}

	public bool _0024YDe(int p1, PVPLobbyRoomInitInfo p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		return _0024NLb._0024YDe(p1, p2, out p3, out p4);
	}

	public bool _0024zDe(int p1, List<int> p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		return _0024NLb._0024zDe(p1, p2, out p3, out p4);
	}

	public bool _0024ZDe(int p1, out PVPLobbyRoomBaseInfo p2, out int p3)
	{
		return _0024NLb._0024ZDe(p1, out p2, out p3);
	}

	public bool _0024aee(int p1, string p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		return _0024NLb._0024aee(p1, p2, out p3, out p4);
	}

	public bool _0024Aee(int p1, bool p2, out PVPLobbyRoomBaseInfo p3, out int p4)
	{
		return _0024NLb._0024Aee(p1, p2, out p3, out p4);
	}

	public bool _0024bee(List<int> p1, List<int> p2, out int p3)
	{
		return _0024NLb._0024bee(p1, p2, out p3);
	}

	public void _0024Bee(PVPLobbyBattleReportInfo p1)
	{
		_0024NLb._0024Bee(p1);
	}

	public int _0024cee()
	{
		return _0024NLb._0024cee();
	}

	public List<PVPLobbyBattleReportInfo> _0024Cee()
	{
		return _0024NLb._0024Cee();
	}

	public bool _0024dee(out PVPLobbyRoomBaseInfo p1, out int p2)
	{
		return _0024NLb._0024dee(out p1, out p2);
	}

	public bool _0024Dee()
	{
		return _0024fMb._0024Dee();
	}

	public RedPointCharSetUpInfo _0024eee()
	{
		return _0024fMb._0024eee();
	}

	public bool _0024Eee(int p1, out bool p2, out bool p3, out Dictionary<int, bool> p4)
	{
		return _0024fMb._0024Eee(p1, out p2, out p3, out p4);
	}

	public bool _0024fee(RedPointCharSetUpInfo p1, out int p2)
	{
		return _0024fMb._0024fee(p1, out p2);
	}

	public void _0024Fee(RedPointCharSetUpInfo p1)
	{
		_0024fMb._0024Fee(p1);
	}

	public RelicBattleEntryInfo _0024gee(int p1)
	{
		return _0024bMb._0024gee(p1);
	}

	public ConfigDataRelicBattleEntryInfo _0024Gee()
	{
		return _0024bMb._0024Gee();
	}

	public bool _0024hee(int p1, int p2, out int p3)
	{
		return _0024bMb._0024hee(p1, p2, out p3);
	}

	public bool _0024Hee(int p1, int p2, out int p3)
	{
		return _0024bMb._0024Hee(p1, p2, out p3);
	}

	public void _0024iee(List<RelicBattleEntryRankInfo> p1)
	{
		_0024bMb._0024iee(p1);
	}

	public ConfigDataWishJewelryOperationalInfo _0024Iee(int p1)
	{
		return _0024aMb._0024Iee(p1);
	}

	public bool _0024jee(int p1, int p2)
	{
		return _0024aMb._0024jee(p1, p2);
	}

	public bool _0024Jee(int p1)
	{
		return _0024aMb._0024Jee(p1);
	}

	public WishJewelryPoolInfo _0024kee(int p1)
	{
		return _0024aMb._0024kee(p1);
	}

	public bool _0024Kee(int p1, int p2, bool p3, out int p4)
	{
		return _0024aMb._0024Kee(p1, p2, p3, out p4);
	}

	public bool _0024lee(int p1, int p2, int p3, out int p4)
	{
		return _0024aMb._0024lee(p1, p2, p3, out p4);
	}

	public int _0024Lee()
	{
		return _0024Rmb._0024Lee();
	}

	public int _0024mee(int p1)
	{
		return _0024Rmb._0024mee(p1);
	}

	public SBSectHuanShouSnapshotInfo _0024Mee(int p1)
	{
		return _0024Rmb._0024Mee(p1);
	}

	public bool _0024nee(int p1, out int p2)
	{
		return _0024Rmb._0024nee(p1, out p2);
	}

	public bool _0024Nee(int p1)
	{
		return _0024Rmb._0024Nee(p1);
	}

	public bool _0024oee(int p1, out int p2)
	{
		return _0024Rmb._0024oee(p1, out p2);
	}

	public void _0024Oee(int p1)
	{
		_0024Rmb._0024Oee(p1);
	}

	public bool _0024pee(int p1, out int p2)
	{
		return _0024Rmb._0024pee(p1, out p2);
	}

	public void _0024Pee(int p1)
	{
		_0024Rmb._0024Pee(p1);
	}

	public int _0024qee(int p1)
	{
		return _0024Rmb._0024qee(p1);
	}

	public int _0024Qee(int p1)
	{
		return _0024Rmb._0024Qee(p1);
	}

	public SBSectOrganSurgeryState _0024ree(int p1)
	{
		return _0024Rmb._0024ree(p1);
	}

	public SBSectOrganInfo _0024Ree(int p1)
	{
		return _0024Rmb._0024Ree(p1);
	}

	public int _0024see(Predicate<SBSectOrganInfo> p1)
	{
		IEnumerable<SBSectOrganInfo> enumerable = _0024Rmb._0024WMe();
		if (p1 == null)
		{
			return enumerable.Count();
		}
		int num = 0;
		foreach (SBSectOrganInfo item in enumerable)
		{
			if (p1(item))
			{
				num++;
			}
		}
		return num;
	}

	private int _0024See(Predicate<SBSectHuanShouCrystalItemInfo> p1)
	{
		return _0024Rmb._0024tMe(p1);
	}

	int IGamePlayerEnvBase._0024LHe(Predicate<SBSectHuanShouCrystalItemInfo> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $See
		return this._0024See(p1);
	}

	private int _0024tee()
	{
		return _0024Rmb._0024TMe();
	}

	int IGamePlayerEnvBase._0024mHe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tee
		return this._0024tee();
	}

	public int _0024Tee(int p1, Predicate<SBSectDefenceOrganInfo> p2)
	{
		return _0024Rmb._0024xMe(p1, p2);
	}

	public int _0024uee()
	{
		Dictionary<int, int> p = new Dictionary<int, int>();
		_0024SEe(ref p);
		return p.Count;
	}

	public int _0024Uee()
	{
		Dictionary<int, int> p = new Dictionary<int, int>();
		_0024REe(ref p);
		return p.Count;
	}

	public void _0024vee(SBSectChallengeReportInfo p1)
	{
		_0024Rmb._0024vee(p1);
	}

	public bool _0024Vee(ulong p1, ulong p2, int p3, out int p4)
	{
		return _0024Rmb._0024Vee(p1, p2, p3, out p4);
	}

	public bool _0024wee(ulong p1, ulong p2, out SBSectChallengeReportInfo p3, out SBSectChallengeReportCityInfo p4)
	{
		return _0024Rmb._0024wee(p1, p2, out p3, out p4);
	}

	public void _0024Wee(ulong p1, ulong p2)
	{
		_0024Rmb._0024Wee(p1, p2);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024xee()
	{
		return _0024Rmb._0024xee();
	}

	public int _0024Xee()
	{
		return _0024Rmb._0024Xee();
	}

	public SBSectHuanShouCrystalInstance _0024yee(long p1)
	{
		return _0024Rmb._0024yee(p1);
	}

	public bool _0024Yee(int p1)
	{
		return _0024Rmb._0024Yee(p1);
	}

	public bool _0024zee(int p1)
	{
		return _0024Rmb._0024zee(p1);
	}

	public bool _0024Zee(long p1, List<ItemInfo> p2, out int p3)
	{
		return _0024Rmb._0024Zee(p1, p2, out p3);
	}

	public bool _0024aEe(long p1, out int p2)
	{
		return _0024Rmb._0024aEe(p1, out p2);
	}

	public bool _0024AEe(long p1, int p2, out int p3)
	{
		return _0024Rmb._0024AEe(p1, p2, out p3);
	}

	public bool _0024bEe(long p1, out int p2)
	{
		return _0024Rmb._0024bEe(p1, out p2);
	}

	public bool _0024BEe(int p1, out int p2)
	{
		return _0024Rmb._0024BEe(p1, out p2);
	}

	public bool _0024cEe(long p1, out int p2)
	{
		return _0024Rmb._0024cEe(p1, out p2);
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024CEe()
	{
		return _0024Rmb._0024CEe();
	}

	public List<SBSectHuanShouPrefabInstance> _0024dEe()
	{
		return _0024Rmb._0024dEe();
	}

	public List<KeyValuePair<int, int>> _0024DEe(int p1)
	{
		return _0024Rmb._0024DEe(p1);
	}

	public bool _0024eEe(int p1, out int p2)
	{
		return _0024Rmb._0024eEe(p1, out p2);
	}

	public bool _0024EEe(int p1, out int p2)
	{
		return _0024Rmb._0024EEe(p1, out p2);
	}

	public bool _0024fEe(int p1)
	{
		return _0024Rmb._0024fEe(p1);
	}

	public bool _0024FEe(int p1)
	{
		return _0024Rmb._0024FEe(p1);
	}

	public bool _0024gEe()
	{
		return _0024Rmb._0024gEe();
	}

	public IStaticActor _0024GEe(int p1)
	{
		return _0024Rmb._0024GEe(p1);
	}

	public IEnumerable<IStaticActor> _0024hEe()
	{
		return _0024Rmb._0024hEe();
	}

	public bool _0024HEe(out int p1)
	{
		return _0024Rmb._0024HEe(out p1);
	}

	public bool _0024iEe(out int p1)
	{
		return _0024Rmb._0024iEe(out p1);
	}

	public bool _0024IEe(out int p1)
	{
		return _0024Rmb._0024IEe(out p1);
	}

	public bool _0024jEe(out int p1)
	{
		return _0024Rmb._0024jEe(out p1);
	}

	public bool _0024JEe(out int p1)
	{
		return _0024Rmb._0024JEe(out p1);
	}

	public bool _0024kEe(int p1, out int p2)
	{
		return _0024Rmb._0024kEe(p1, out p2);
	}

	public bool _0024KEe(int p1, out int p2)
	{
		return _0024Rmb._0024KEe(p1, out p2);
	}

	public bool _0024lEe(out int p1)
	{
		return _0024Rmb._0024lEe(out p1);
	}

	public bool _0024LEe(Dictionary<int, int> p1, out int p2)
	{
		return _0024Rmb._0024LEe(p1, out p2);
	}

	public bool _0024mEe(int p1, int p2, out int p3)
	{
		return _0024Rmb._0024mEe(p1, p2, out p3);
	}

	public bool _0024MEe(int p1, int p2, bool p3, out int p4)
	{
		return _0024Rmb._0024MEe(p1, p2, p3, out p4);
	}

	public bool _0024nEe(int p1, int p2, bool p3, out int p4)
	{
		return _0024Rmb._0024nEe(p1, p2, p3, out p4);
	}

	public bool _0024NEe(int p1, long p2, out int p3)
	{
		return _0024Rmb._0024NEe(p1, p2, out p3);
	}

	public bool _0024oEe(int p1, CharacterEquipType p2, out int p3)
	{
		return _0024Rmb._0024oEe(p1, p2, out p3);
	}

	public bool _0024OEe(int p1, long p2, int p3, out int p4)
	{
		return _0024Rmb._0024OEe(p1, p2, p3, out p4);
	}

	public bool _0024pEe(int p1, long p2, out int p3)
	{
		return _0024Rmb._0024pEe(p1, p2, out p3);
	}

	public int _0024PEe()
	{
		return _0024Rmb._0024PEe();
	}

	public IEnumerable<int> _0024qEe()
	{
		return _0024Rmb._0024qEe();
	}

	public int _0024QEe()
	{
		return _0024Rmb._0024QEe();
	}

	public IEnumerable<int> _0024rEe()
	{
		return _0024Rmb._0024rEe();
	}

	public bool _0024REe(ref Dictionary<int, int> p1)
	{
		return _0024Rmb._0024REe(ref p1);
	}

	public bool _0024sEe(int p1)
	{
		return _0024Rmb._0024sEe(p1);
	}

	public bool _0024SEe(ref Dictionary<int, int> p1)
	{
		return _0024Rmb._0024SEe(ref p1);
	}

	public bool _0024tEe()
	{
		return _0024Rmb._0024tEe();
	}

	public SBSectCustomizedActorInfo _0024TEe()
	{
		return _0024Rmb._0024TEe();
	}

	public bool _0024uEe(IStaticActor p1, out int p2)
	{
		return _0024Rmb._0024uEe(p1, out p2);
	}

	public SBSectCustomizedActorInfo _0024UEe(List<IStaticActor> p1)
	{
		return _0024Rmb._0024UEe(p1);
	}

	public virtual bool _0024vEe()
	{
		return _0024Rmb._0024vEe();
	}

	public bool _0024VEe()
	{
		return _0024Rmb._0024VEe();
	}

	public virtual bool _0024wEe()
	{
		return _0024Rmb._0024wEe();
	}

	public virtual bool _0024WEe()
	{
		return _0024Rmb._0024WEe();
	}

	public virtual bool _0024xEe()
	{
		return _0024Rmb._0024xEe();
	}

	public bool _0024XEe()
	{
		return _0024Rmb._0024XEe();
	}

	public int _0024yEe()
	{
		return _0024Rmb._0024yEe();
	}

	public int _0024YEe()
	{
		return _0024Rmb._0024YEe();
	}

	public int _0024zEe()
	{
		return _0024Rmb._0024zEe();
	}

	public bool _0024ZEe(out int p1, out bool p2)
	{
		return _0024Rmb._0024ZEe(out p1, out p2);
	}

	public bool _0024afe(ulong p1, out int p2)
	{
		return _0024Rmb._0024afe(p1, out p2);
	}

	public bool _0024Afe(ulong p1, out int p2, out SBSectChallengeReportInfo p3)
	{
		return _0024Rmb._0024Afe(p1, out p2, out p3);
	}

	public bool _0024bfe()
	{
		return _0024Rmb._0024bfe();
	}

	public DateTime _0024Bfe()
	{
		return _0024Rmb._0024Bfe();
	}

	public int _0024cfe()
	{
		return _0024Rmb._0024cfe();
	}

	public bool _0024Cfe(out int p1)
	{
		return _0024Rmb._0024Cfe(out p1);
	}

	public int _0024dfe()
	{
		return _0024Rmb._0024dfe();
	}

	public int _0024Dfe()
	{
		return _0024Rmb._0024Dfe();
	}

	public int _0024efe()
	{
		return _0024Rmb._0024efe();
	}

	public void _0024Efe(out int p1, out int p2)
	{
		_0024Rmb._0024Efe(out p1, out p2);
	}

	public int _0024ffe()
	{
		return _0024Rmb._0024ffe();
	}

	public int _0024Ffe()
	{
		return _0024Rmb._0024Ffe();
	}

	public int _0024gfe(int p1)
	{
		return _0024Rmb._0024gfe(p1);
	}

	public bool _0024Gfe(out int p1)
	{
		return _0024Rmb._0024Gfe(out p1);
	}

	public int _0024hfe(int p1)
	{
		return _0024Rmb._0024hfe(p1);
	}

	public bool _0024Hfe(SBSectCityDefenceSimpleInfo p1, out int p2)
	{
		return _0024Rmb._0024Hfe(p1, out p2);
	}

	public SBSectChallengeInfo _0024ife()
	{
		return _0024Rmb._0024ife();
	}

	public bool _0024Ife(int p1, out int p2)
	{
		return _0024Rmb._0024Ife(p1, out p2);
	}

	public bool _0024jfe(out int p1)
	{
		return _0024Rmb._0024jfe(out p1);
	}

	public bool _0024Jfe(int p1, out int p2)
	{
		return _0024Rmb._0024Jfe(p1, out p2);
	}

	public bool _0024kfe(int p1, out int p2)
	{
		return _0024Rmb._0024kfe(p1, out p2);
	}

	public bool _0024Kfe(int p1, out int p2)
	{
		return _0024FMb._0024Kfe(p1, out p2);
	}

	public bool _0024lfe(int p1, int p2, List<int> p3, bool p4, out int p5)
	{
		return _0024FMb._0024lfe(p1, p2, p3, p4, out p5);
	}

	public bool _0024Lfe(int p1, out int p2)
	{
		return _0024FMb._0024Lfe(p1, out p2);
	}

	public bool _0024mfe(int p1, int p2, out int p3)
	{
		return _0024FMb._0024mfe(p1, p2, out p3);
	}

	public bool _0024Mfe(int p1, int p2, out int p3)
	{
		return _0024FMb._0024Mfe(p1, p2, out p3);
	}

	public SimulationGameInfo _0024nfe(int p1)
	{
		return _0024FMb._0024nfe(p1);
	}

	public IEnumerable<int> _0024Nfe(int p1)
	{
		return _0024FMb._0024Nfe(p1);
	}

	public IEnumerable<int> _0024ofe(int p1)
	{
		return _0024FMb._0024ofe(p1);
	}

	public IEnumerable<int> _0024Ofe(int p1)
	{
		return _0024FMb._0024Ofe(p1);
	}

	public IEnumerable<int> _0024pfe(int p1, int p2)
	{
		return _0024FMb._0024pfe(p1, p2);
	}

	public bool _0024Pfe(SimulationGameInfo p1, List<SGUnLockCond> p2, List<int> p3)
	{
		return _0024FMb._0024Pfe(p1, p2, p3);
	}

	public bool _0024qfe(SimulationGameInfo p1, SGUnLockCond p2, List<int> p3)
	{
		return _0024FMb._0024qfe(p1, p2, p3);
	}

	public bool _0024Qfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2)
	{
		return _0024FMb._0024Qfe(p1, p2);
	}

	public bool _0024rfe(List<int> p1, SGShowCond p2)
	{
		return _0024FMb._0024rfe(p1, p2);
	}

	public int _0024Rfe(SimulationGameTuneTitleInfo p1, SimulationGameInfo p2, ConfigDataSimulationGameFameInfo p3)
	{
		return _0024FMb._0024Rfe(p1, p2, p3);
	}

	public int _0024sfe(SimulationGameInfo p1, out List<int> p2)
	{
		return _0024FMb._0024sfe(p1, out p2);
	}

	public int _0024Sfe()
	{
		int p = _0024FMb._0024Loe();
		int num = _0024FMb._0024moe(p);
		if (num <= 0)
		{
			return 0;
		}
		return num - 1;
	}

	public int _0024tfe()
	{
		int p = _0024FMb._0024Loe();
		return _0024FMb._0024Moe(p);
	}

	public int _0024Tfe()
	{
		int p = _0024FMb._0024Loe();
		return _0024FMb._0024noe(p);
	}

	public int _0024ufe()
	{
		int p = _0024FMb._0024Loe();
		return _0024FMb._0024Noe(p);
	}

	public bool _0024Ufe(int p1, out int p2)
	{
		return _0024GMb._0024Ufe(p1, out p2);
	}

	public bool _0024vfe(int p1, IEnumerable<int> p2, out int p3)
	{
		return _0024GMb._0024vfe(p1, p2, out p3);
	}

	public bool _0024Vfe(int p1, int p2, out int p3)
	{
		return _0024GMb._0024Vfe(p1, p2, out p3);
	}

	public bool _0024wfe(int p1, int p2, out int p3)
	{
		return _0024GMb._0024wfe(p1, p2, out p3);
	}

	public bool _0024Wfe(int p1, int p2, out int p3)
	{
		return _0024GMb._0024Wfe(p1, p2, out p3);
	}

	public ConfigDataSixXuanXuEntryInfo _0024xfe(int p1)
	{
		return _0024GMb._0024xfe(p1);
	}

	public bool _0024Xfe(int p1, SixXuanXuCondition p2)
	{
		return _0024GMb._0024Xfe(p1, p2);
	}

	public bool _0024yfe(int p1, IEnumerable<SixXuanXuCondition> p2)
	{
		return _0024GMb._0024yfe(p1, p2);
	}

	public SixXuanXuEntryInfo _0024Yfe(int p1)
	{
		return _0024GMb._0024Yfe(p1);
	}

	public void _0024zfe(int p1)
	{
		_0024GMb._0024zfe(p1);
	}

	public void _0024Zfe(int p1, int p2)
	{
		_0024GMb._0024Zfe(p1, p2);
	}

	public bool _0024aFe(int p1, int p2)
	{
		return _0024GMb._0024Yfe(p2)?.CompletedLevelIds.Contains(p1) ?? false;
	}

	public bool _0024AFe(out int p1)
	{
		return _0024Smb._0024AFe(out p1);
	}

	public bool _0024bFe(out int p1)
	{
		return _0024Smb._0024bFe(out p1);
	}

	public bool _0024BFe(out int p1)
	{
		return _0024Smb._0024BFe(out p1);
	}

	public bool _0024cFe(out int p1)
	{
		return _0024Smb._0024cFe(out p1);
	}

	public bool _0024CFe(out int p1)
	{
		return _0024Smb._0024CFe(out p1);
	}

	public SouShenTimeInfo _0024dFe()
	{
		return _0024Smb._0024dFe();
	}

	public SouShenGuildHallInfo _0024DFe()
	{
		return _0024Smb._0024DFe();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024eFe(int p1)
	{
		return _0024Smb._0024eFe(p1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024EFe()
	{
		return _0024Smb._0024EFe();
	}

	public bool _0024fFe(out int p1)
	{
		return _0024Smb._0024fFe(out p1);
	}

	public bool _0024FFe(int p1, int p2, out int p3)
	{
		return _0024Smb._0024FFe(p1, p2, out p3);
	}

	public bool _0024gFe(bool p1, int p2, int p3, bool p4, out int p5)
	{
		return _0024Smb._0024gFe(p1, p2, p3, p4, out p5);
	}

	public bool _0024GFe(int p1, string p2, out int p3)
	{
		return _0024Smb._0024GFe(p1, p2, out p3);
	}

	public bool _0024hFe(int p1, out int p2)
	{
		return _0024Smb._0024hFe(p1, out p2);
	}

	public bool _0024HFe(List<int> p1, out int p2)
	{
		return _0024Smb._0024HFe(p1, out p2);
	}

	public bool _0024iFe(int p1, int p2, int p3, bool p4, bool p5, out int p6)
	{
		return _0024Smb._0024iFe(p1, p2, p3, p4, p5, out p6);
	}

	public SouShenCardGroupInfo _0024IFe(int p1)
	{
		return _0024Smb._0024IFe(p1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024jFe()
	{
		return _0024Smb._0024jFe();
	}

	public int _0024JFe(SouShenDayPeriod p1)
	{
		return _0024Smb._0024JFe(p1);
	}

	public bool _0024kFe(int p1, out int p2)
	{
		return _0024Smb._0024kFe(p1, out p2);
	}

	public int _0024KFe()
	{
		return _0024Smb._0024KFe();
	}

	public bool _0024lFe(int p1, out int p2)
	{
		return _0024Smb._0024lFe(p1, out p2);
	}

	public bool _0024LFe(List<int> p1, out int p2)
	{
		return _0024Smb._0024LFe(p1, out p2);
	}

	public bool _0024mFe(int p1, out int p2)
	{
		return _0024Smb._0024mFe(p1, out p2);
	}

	public bool _0024MFe(SouShenCardGroupExportInfo p1, out SouShenCardGroupExportInfo p2, out bool p3)
	{
		return _0024Smb._0024MFe(p1, out p2, out p3);
	}

	public bool _0024nFe(int p1, SouShenCardGroupExportInfo p2, out int p3)
	{
		return _0024Smb._0024nFe(p1, p2, out p3);
	}

	public bool _0024NFe(int p1, out int p2)
	{
		return _0024Smb._0024NFe(p1, out p2);
	}

	public SouShenFengYaoLuInfo _0024oFe(int p1)
	{
		return _0024Smb._0024oFe(p1);
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024OFe()
	{
		return _0024Smb._0024OFe();
	}

	public bool _0024pFe(bool p1, int p2, int p3, out int p4)
	{
		return _0024Smb._0024pFe(p1, p2, p3, out p4);
	}

	public bool _0024PFe(BattleRecord p1, out int p2)
	{
		return _0024Smb._0024PFe(p1, out p2);
	}

	public void _0024qFe(int p1)
	{
		_0024Smb._0024qFe(p1);
	}

	public bool _0024QFe(SouShenAchieveType p1, out int p2)
	{
		return _0024Smb._0024QFe(p1, out p2);
	}

	public int _0024rFe(SouShenAchieveType p1)
	{
		return _0024Smb._0024rFe(p1);
	}

	public bool _0024RFe(SouShenAchieveType p1)
	{
		return _0024Smb._0024RFe(p1);
	}

	public bool _0024sFe(int p1, out int p2)
	{
		return _0024Smb._0024sFe(p1, out p2);
	}

	public bool _0024SFe(out int p1)
	{
		return _0024Smb._0024SFe(out p1);
	}

	public bool _0024tFe(out int p1)
	{
		return _0024Smb._0024tFe(out p1);
	}

	public bool _0024TFe(ulong p1, out int p2)
	{
		return _0024Smb._0024TFe(p1, out p2);
	}

	public void _0024uFe(SouShenCardGroupInfo p1)
	{
		_0024Smb._0024uFe(p1);
	}

	public int _0024UFe()
	{
		return _0024Smb._0024UFe();
	}

	public bool _0024vFe(int p1)
	{
		return _0024Smb._0024vFe(p1);
	}

	public bool _0024VFe(int p1, out int p2)
	{
		return _0024Smb._0024VFe(p1, out p2);
	}

	public bool _0024wFe(int p1, out BattleType p2, out int p3, out int p4, out int p5)
	{
		return _0024Smb._0024wFe(p1, out p2, out p3, out p4, out p5);
	}

	public bool _0024WFe(int p1, int p2, out int p3)
	{
		return _0024Smb._0024WFe(p1, p2, out p3);
	}

	public bool _0024xFe(int p1, out int p2)
	{
		return _0024Smb._0024xFe(p1, out p2);
	}

	public bool _0024XFe(int p1, out int p2)
	{
		return _0024Smb._0024XFe(p1, out p2);
	}

	public bool _0024yFe(out int p1)
	{
		return _0024Smb._0024yFe(out p1);
	}

	public bool _0024YFe(int p1)
	{
		return _0024Smb._0024vFe(p1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024zFe()
	{
		return _0024Smb._0024jFe();
	}

	public int _0024ZFe()
	{
		return _0024Smb._0024OFe().Count();
	}

	public bool _0024age(int p1, out int p2)
	{
		return _0024HMb._0024age(p1, out p2);
	}

	public bool _0024Age(int p1, int p2, out int p3)
	{
		return _0024HMb._0024Age(p1, p2, out p3);
	}

	public bool _0024bge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024bge(p1, p2, p3, out p4);
	}

	public bool _0024Bge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024Bge(p1, p2, p3, out p4);
	}

	public bool _0024cge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024cge(p1, p2, p3, out p4);
	}

	public bool _0024Cge(int p1, long p2, int p3, out int p4)
	{
		return _0024HMb._0024Cge(p1, p2, p3, out p4);
	}

	public bool _0024dge(int p1, long p2, int p3, out int p4)
	{
		return _0024HMb._0024dge(p1, p2, p3, out p4);
	}

	public bool _0024Dge(int p1, long p2, out int p3)
	{
		return _0024HMb._0024Dge(p1, p2, out p3);
	}

	public bool _0024ege(int p1, IReadOnlyList<long> p2, out int p3)
	{
		return _0024HMb._0024ege(p1, p2, out p3);
	}

	public bool _0024Ege(int p1, out int p2)
	{
		return _0024HMb._0024Ege(p1, out p2);
	}

	public bool _0024fge(int p1, IReadOnlyList<long> p2, out int p3)
	{
		return _0024HMb._0024fge(p1, p2, out p3);
	}

	public bool _0024Fge(int p1, long p2, out int p3)
	{
		return _0024HMb._0024Fge(p1, p2, out p3);
	}

	public bool _0024gge(int p1, int p2, out int p3)
	{
		return _0024HMb._0024gge(p1, p2, out p3);
	}

	public bool _0024Gge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024Gge(p1, p2, p3, out p4);
	}

	public bool _0024hge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024hge(p1, p2, p3, out p4);
	}

	public bool _0024Hge(int p1, int p2, int p3, out int p4)
	{
		return _0024HMb._0024Hge(p1, p2, p3, out p4);
	}

	public ConfigDataTaiWuXiShuaiEntryInfo _0024ige(int p1)
	{
		return _0024HMb._0024ige(p1);
	}

	public TaiWuXiShuaiEntryInfo _0024Ige(int p1)
	{
		return _0024HMb._0024Ige(p1);
	}

	public IReadOnlyList<long> _0024jge(int p1)
	{
		return _0024HMb._0024jge(p1);
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024Jge(int p1)
	{
		return _0024HMb._0024Jge(p1);
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024kge()
	{
		return _0024HMb._0024kge();
	}

	public int _0024Kge(int p1, int p2, int p3)
	{
		return _0024HMb._0024Kge(p1, p2, p3);
	}

	public int _0024lge(int p1)
	{
		return _0024HMb._0024lge(p1);
	}

	public bool _0024Lge(int p1, int p2)
	{
		return _0024HMb._0024Lge(p1, p2);
	}

	public bool _0024mge(IReadOnlyList<TaiWuXiShuaiCricketInfo> p1, ConfigDataTaiWuXiShuaiMasterNodeInfo p2, out TaiWuXiShuaiBattleCalcResult p3, out int p4)
	{
		return _0024HMb._0024mge(p1, p2, out p3, out p4);
	}

	public bool _0024Mge(int p1, out int p2)
	{
		return _0024HMb._0024Mge(p1, out p2);
	}

	public bool _0024oGe(int p1)
	{
		return _0024CMb._0024oGe(p1);
	}

	public bool _0024OGe(int p1)
	{
		return _0024CMb._0024OGe(p1);
	}

	public bool _0024pGe(int p1, out int p2)
	{
		return _0024CMb._0024pGe(p1, out p2);
	}

	public bool _0024PGe(int p1, Dictionary<int, int> p2, out int p3)
	{
		return _0024CMb._0024PGe(p1, p2, out p3);
	}

	public void _0024qGe(int p1, Dictionary<int, int> p2)
	{
		_0024CMb._0024qGe(p1, p2);
	}

	public VoteEntryInfo _0024QGe(int p1)
	{
		return _0024CMb._0024QGe(p1);
	}

	public bool _0024tyB(int p1, out int p2)
	{
		return _0024gMb._0024cRe(p1, out p2);
	}

	public bool _0024TyB(int p1, int p2, out int p3)
	{
		return _0024gMb._0024CRe(p1, p2, out p3);
	}

	public bool _0024uyB(int p1, int p2, out int p3)
	{
		return _0024gMb._0024dRe(p1, p2, out p3);
	}

	public bool _0024UyB(int p1, out int p2)
	{
		return _0024gMb._0024DRe(p1, out p2);
	}

	public bool _0024vyB(int p1, int p2, int p3, out int p4)
	{
		return _0024gMb._0024eRe(p1, p2, p3, out p4);
	}

	public List<int> _0024VyB(int p1)
	{
		return _0024gMb._0024ERe(p1);
	}

	public bool _0024wyB(int p1, int p2, int p3)
	{
		return _0024gMb._0024fRe(p1, p2, p3);
	}

	public ConfigDataWuDaoCupEntryInfo _0024WyB(int p1)
	{
		return _0024gMb._0024FRe(p1);
	}

	public bool _0024rGe(int p1, out int p2)
	{
		return _0024Tmb._0024rGe(p1, out p2);
	}

	public bool _0024RGe(BattleRecord p1, out int p2)
	{
		return _0024Tmb._0024RGe(p1, out p2);
	}

	public bool _0024sGe(int p1, out int p2)
	{
		return _0024Tmb._0024sGe(p1, out p2);
	}

	public bool _0024SGe(int p1, out int p2)
	{
		return _0024Tmb._0024SGe(p1, out p2);
	}

	public IEnumerable<XiyouGameRecordInfo> _0024tGe()
	{
		return _0024Tmb._0024tGe();
	}

	public XiyouGameRecordInfo _0024TGe(int p1)
	{
		return _0024Tmb._0024TGe(p1);
	}

	public bool _0024uGe()
	{
		return _0024Tmb._0024uGe();
	}

	public bool _0024UGe(int p1)
	{
		return _0024Tmb._0024UGe(p1);
	}

	public IEnumerable<XiyouBossBattleInfo> _0024vGe()
	{
		return _0024Tmb._0024vGe();
	}

	public bool _0024VGe(int p1, int p2, out int p3)
	{
		return _0024Tmb._0024VGe(p1, p2, out p3);
	}

	public bool _0024wGe(BattleRecord p1, out int p2)
	{
		return _0024Tmb._0024wGe(p1, out p2);
	}

	public int _0024WGe(int p1)
	{
		return _0024Tmb._0024WGe(p1);
	}

	public bool _0024xGe(int p1, out int p2)
	{
		return _0024Tmb._0024xGe(p1, out p2);
	}

	public void _0024XGe(int p1)
	{
		_0024Tmb._0024XGe(p1);
	}

	public bool _0024yGe(int p1, out int p2)
	{
		return _0024Tmb._0024yGe(p1, out p2);
	}

	public int _0024YGe()
	{
		return _0024Tmb._0024YGe();
	}

	public bool _0024zGe(int p1)
	{
		return _0024Pmb._0024zGe(p1);
	}

	public bool _0024FGD(int p1, int p2)
	{
		return _0024Pmb._0024FGD(p1, p2);
	}

	public bool _0024ZGe(int p1, out int p2)
	{
		return _0024Pmb._0024ZGe(p1, out p2);
	}

	public IEnumerable<IStaticActor> _0024ahe(int p1)
	{
		return _0024Pmb._0024ahe(p1);
	}

	public bool _0024Ahe(int p1, out int p2)
	{
		return _0024Pmb._0024Ahe(p1, out p2);
	}

	public bool _0024bhe(int p1, YunShanEventBattleParam p2, out int p3)
	{
		return _0024Pmb._0024bhe(p1, p2, out p3);
	}

	public void _0024Bhe(int p1, out int p2, out int p3)
	{
		_0024Pmb._0024Bhe(p1, out p2, out p3);
	}

	public bool _0024che(int p1, int p2, ushort p3, int p4, out int p5)
	{
		return _0024Pmb._0024che(p1, p2, p3, p4, out p5);
	}

	public bool _0024Che(int p1, int p2, ushort p3, out int p4)
	{
		return _0024Pmb._0024Che(p1, p2, p3, out p4);
	}

	public bool _0024dhe(int p1, int p2, bool p3, int p4, out int p5)
	{
		return _0024Pmb._0024dhe(p1, p2, p3, p4, out p5);
	}

	public bool _0024Dhe(int p1, int p2, bool p3, int p4, out int p5)
	{
		return _0024Pmb._0024Dhe(p1, p2, p3, p4, out p5);
	}

	public bool _0024ehe(int p1, out int p2)
	{
		return _0024Pmb._0024ehe(p1, out p2);
	}

	public bool _0024Ehe(int p1, out int p2)
	{
		return _0024Pmb._0024Ehe(p1, out p2);
	}

	public bool _0024fhe(int p1, int p2)
	{
		return _0024Pmb._0024fhe(p1, p2);
	}

	public bool _0024Fhe(int p1, RefineDemonFireLevel p2)
	{
		return _0024Pmb._0024Fhe(p1, p2);
	}

	public List<int> _0024ghe(int p1)
	{
		return _0024Pmb._0024ghe(p1);
	}

	public int _0024Ghe(int p1)
	{
		return _0024Pmb._0024Ghe(p1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024hhe(int p1)
	{
		return _0024Pmb._0024hhe(p1);
	}

	public bool _0024Hhe(int p1, out int p2)
	{
		return _0024Pmb._0024Hhe(p1, out p2);
	}

	public bool _0024ihe(int p1, int p2)
	{
		return _0024Pmb._0024RSe(p1, p2);
	}

	public bool _0024Ihe(int p1)
	{
		return _0024Pmb._0024rSe(p1);
	}
}
