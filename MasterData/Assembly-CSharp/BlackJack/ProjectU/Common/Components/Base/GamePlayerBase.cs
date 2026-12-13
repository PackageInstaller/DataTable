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
	private IDataContainerProvider _0024Gjb;

	protected readonly IGamePlayerContextEnv m_env;

	protected HashSet<IGamePlayerComp> m_comps = new HashSet<IGamePlayerComp>();

	protected Dictionary<string, IGamePlayerComp> m_name2Comp = new Dictionary<string, IGamePlayerComp>();

	private bool _0024hjb;

	protected RectificationFuncParamContainer m_rectificationFuncParamContainer = new RectificationFuncParamContainer();

	private IGamePlayerCompBasicCtxBase _0024Hjb;

	private IGamePlayerEventDispatcherBase _0024ijb;

	private IGamePlayerCompWorldMapBase _0024Ijb;

	private IGamePlayerCompEventPipeBase _0024jjb;

	private IGamePlayerCompCharacterBase _0024Jjb;

	private IGamePlayerCompRiftBase _0024kjb;

	private IGamePlayerCompSelectCardBase _0024Kjb;

	private IGamePlayerCompBagBase _0024ljb;

	private IGamePlayerCompMailBase _0024Ljb;

	private IGamePlayerCompChatBase _0024mjb;

	private IGamePlayerCompFriendBase _0024Mjb;

	private IGamePlayerCompDelegateMissionBase _0024njb;

	private IGamePlayerCompPrestigeBase _0024Njb;

	private IGamePlayerCompEveryDaySignBase _0024ojb;

	private IGamePlayerCompBattleBase _0024Ojb;

	private IGamePlayerCompArenaBase _0024pjb;

	private IGamePlayerCompPeakArenaBase _0024Pjb;

	private IGamePlayerCompPushBase _0024qjb;

	private IGamePlayerCompMissionBase _0024Qjb;

	private IGamePlayerCompDataStatisticsBase _0024rjb;

	private IGamePlayerCompGMCmdBase _0024Rjb;

	private IGamePlayerCompFixedStoreBase _0024sjb;

	private IGamePlayerCompRandomStoreBase _0024Sjb;

	private IGamePlayerCompFuncOpenBase _0024tjb;

	private IGamePlayerCompSecretsDailyCopyBase _0024Tjb;

	private IGamePlayerCompSummaryBase _0024ujb;

	private IGamePlayerCompComposeBase _0024Ujb;

	private IGamePlayerCompTeamBase _0024vjb;

	private IGamePlayerCompCampsiteBase _0024Vjb;

	private IGamePlayerCompConditionBase _0024wjb;

	private IGamePlayerCompSurveyBase _0024Wjb;

	private IGamePlayerCompDanmakuBase _0024xjb;

	private IGamePlayerCompGuildBase _0024Xjb;

	private IGamePlayerCompCommentBase _0024yjb;

	private IGamePlayerCompMountainBase _0024Yjb;

	private IGamePlayerCompCliqueManualBase _0024zjb;

	private IGamePlayerCompShrineBase _0024Zjb;

	private IGamePlayerCompHalloweenBase _0024aJb;

	private IGamePlayerCompOperationalActivityBase _0024AJb;

	private IGamePlayerCompShareBookBase _0024bJb;

	private IGamePlayerCompUseItemBase _0024BJb;

	private IGamePlayerCompResourceBase _0024cJb;

	private IGamePlayerCompRechargeStoreBase _0024CJb;

	private IGamePlayerCompGiftStoreBase _0024dJb;

	private IGamePlayerCompUnrealSeaBase _0024DJb;

	private IGamePlayerCompMotseTheoryBase _0024eJb;

	private IGamePlayerCompExchangeStoreBase _0024EJb;

	private IGamePlayerCompChasmBase _0024fJb;

	private IGamePlayerCompOldRegionBase _0024FJb;

	private IGamePlayerCompBuddhaBase _0024gJb;

	private IGamePlayerCompSoulPlanBase _0024GJb;

	private IGamePlayerCompActivityCampBase _0024hJb;

	private IGamePlayerCompShilipoGameBase _0024HJb;

	private IGamePlayerCompBossChallengeBase _0024iJb;

	private IGamePlayerCompBattlePassBase _0024IJb;

	private IGamePlayerCompDiceBase _0024jJb;

	private IGamePlayerCompClimbTowerBase _0024JJb;

	private IGamePlayerCompJiuruTowerBase _0024kJb;

	private IGamePlayerCompGuildBattleBase _0024KJb;

	protected IGamePlayerCompFuncLockBase m_compFuncLockBase;

	private IGamePlayerCompFundBase _0024lJb;

	protected IGamePlayerCompHomeBase m_compHomeBase;

	protected IGamePlayerCompBaoQingTianBase m_compBaoQingTianBase;

	private IGamePlayerCompBossChallengeExBase _0024LJb;

	private IGamePlayerCompCliqueChallengeBase _0024mJb;

	private IGamePlayerCompAbysslChallengeBase _0024MJb;

	private IGamePlayerRaffleBase _0024nJb;

	private IGamePlayerCompSwordCompetitionBase _0024NJb;

	private IGamePlayerCompJewelryPlanBase _0024oJb;

	private IGamePlayerCompTianDiZhanJiBase _0024OJb;

	private IGamePlayerCompTianDiJourneyBase _0024pJb;

	private IGamePlayerCompTearlessGateBase _0024PJb;

	private IGamePlayerCompDunHuangMuralBase _0024qJb;

	private IGamePlayerCompFishBase _0024QJb;

	private IGamePlayerCompFaBaoBase _0024rJb;

	private IGamePlayerCompYunShanBase _0024RJb;

	private IGamePlayerCompBackFlowBase _0024sJb;

	private IGamePlayerCompProgressRewardBase _0024SJb;

	private IGamePlayerCompCustomizedCharacterBase _0024tJb;

	private IGamePlayerCompSelfBuildSectBase _0024TJb;

	private IGamePlayerCompPreviewLevelBase _0024uJb;

	private IGamePlayerCompSouShenBase _0024UJb;

	private IGamePlayerCompAppointBase _0024vJb;

	private IGamePlayerCompXiyouBase _0024VJb;

	private IGamePlayerCompEquipSeparatorBase _0024wJb;

	private IGamePlayerCompStarShiftBase _0024WJb;

	private IGamePlayerCompRiftReviewBase _0024xJb;

	private IGamePlayerCompJiuruCompanionBase _0024XJb;

	private IGamePlayerCompULRBoxBase _0024yJb;

	private IGamePlayerCompFaBaoChallengeBase _0024YJb;

	private IGamePlayerCompEightDiagramBase _0024zJb;

	private IGamePlayerCompAbyssReappearBase _0024ZJb;

	private IGamePlayerCompCloudGalleryBase _0024akb;

	private IGamePlayerCompFengShenBase _0024Akb;

	private IGamePlayerCompCrosswordBase _0024bkb;

	private IGamePlayerCompHotSpringBase _0024Bkb;

	private IGamePlayerCompSelectWishJewelryBase _0024ckb;

	private IGamePlayerCompGDTribulationBase _0024Ckb;

	private IGamePlayerCompRelicBattleBase _0024dkb;

	private IGamePlayerCompCTriditionalStyleBase _0024Dkb;

	private IGamePlayerCompBotGameBase _0024ekb;

	private IGamePlayerCompVoteBase _0024Ekb;

	private IGamePlayerCompJiuRuProBase _0024fkb;

	private IGamePlayerCompCelebrityStoryBase _0024Fkb;

	private IGamePlayerCompStorySummaryBase _0024gkb;

	private IGamePlayerCompOldWorldClassicBase _0024Gkb;

	private IGamePlayerCompRedPointBase _0024hkb;

	private IGamePlayerCompSimulationGameBase _0024Hkb;

	private IGamePlayerCompWuDaoCupBase _0024ikb;

	private IGamePlayerCompSixXuanXuBase _0024Ikb;

	private IGamePlayerCompTaiWuXiShuaiBase _0024jkb;

	protected GamePlayerBase(IDataContainerProvider _1, IGamePlayerContextEnv _1)
	{
		_0024Gjb = _1;
		m_env = _1;
	}

	public bool _0024AWB()
	{
		if (!_0024hjb)
		{
			_0024AAD();
			_0024DrD();
			_0024hjb = true;
		}
		m_rectificationFuncParamContainer._0024YBc();
		_0024cWB();
		if (!_0024CWB())
		{
			return false;
		}
		if (!_0024dWB())
		{
			return false;
		}
		if (!_0024DWB())
		{
			return false;
		}
		_0024bAD();
		return true;
	}

	protected virtual void _0024DrD()
	{
		_0024Hjb = _0024BWB<IGamePlayerCompBasicCtxBase>("BasicCtx");
		_0024ijb = _0024BWB<IGamePlayerCompEventDispatcherBase>("EventDispatcher");
		_0024Ijb = _0024BWB<IGamePlayerCompWorldMapBase>("WorldMap");
		_0024jjb = _0024BWB<IGamePlayerCompEventPipeBase>("EventPipe");
		_0024Jjb = _0024BWB<IGamePlayerCompCharacterBase>("Character");
		_0024kjb = _0024BWB<IGamePlayerCompRiftBase>("Rift");
		_0024Ojb = _0024BWB<IGamePlayerCompBattleBase>("Battle");
		_0024Kjb = _0024BWB<IGamePlayerCompSelectCardBase>("SelectCard");
		_0024ljb = _0024BWB<IGamePlayerCompBagBase>("Bag");
		_0024Ljb = _0024BWB<IGamePlayerCompMailBase>("Mail");
		_0024mjb = _0024BWB<IGamePlayerCompChatBase>("Chat");
		_0024Mjb = _0024BWB<IGamePlayerCompFriendBase>("Friend");
		_0024njb = _0024BWB<IGamePlayerCompDelegateMissionBase>("DelegateMission");
		_0024Njb = _0024BWB<IGamePlayerCompPrestigeBase>("Prestige");
		_0024ojb = _0024BWB<IGamePlayerCompEveryDaySignBase>("EveryDaySign");
		_0024qjb = _0024BWB<IGamePlayerCompPushBase>("Push");
		_0024pjb = _0024BWB<IGamePlayerCompArenaBase>("Arena");
		_0024Pjb = _0024BWB<IGamePlayerCompPeakArenaBase>("PeakArena");
		_0024Qjb = _0024BWB<IGamePlayerCompMissionBase>("Mission");
		_0024rjb = _0024BWB<IGamePlayerCompDataStatisticsBase>("DataStatistics");
		_0024Rjb = _0024BWB<IGamePlayerCompGMCmdBase>("GMCmd");
		_0024sjb = _0024BWB<IGamePlayerCompFixedStoreBase>("FixedStore");
		_0024Sjb = _0024BWB<IGamePlayerCompRandomStoreBase>("RandomStore");
		_0024Tjb = _0024BWB<IGamePlayerCompSecretsDailyCopyBase>("SecretsDailyCopy");
		_0024tjb = _0024BWB<IGamePlayerCompFuncOpenBase>("FuncOpen");
		_0024ujb = _0024BWB<IGamePlayerCompSummaryBase>("Summary");
		_0024Ujb = _0024BWB<IGamePlayerCompComposeBase>("Compose");
		_0024vjb = _0024BWB<IGamePlayerCompTeamBase>("Team");
		_0024Vjb = _0024BWB<IGamePlayerCompCampsiteBase>("Campsite");
		_0024wjb = _0024BWB<IGamePlayerCompConditionBase>("Condition");
		_0024Wjb = _0024BWB<IGamePlayerCompSurveyBase>("Survey");
		_0024xjb = _0024BWB<IGamePlayerCompDanmakuBase>("Danmaku");
		_0024Xjb = _0024BWB<IGamePlayerCompGuildBase>("Guild");
		_0024yjb = _0024BWB<IGamePlayerCompCommentBase>("Comment");
		_0024Yjb = _0024BWB<IGamePlayerCompMountainBase>("Mountain");
		_0024zjb = _0024BWB<IGamePlayerCompCliqueManualBase>("CliqueManual");
		_0024Zjb = _0024BWB<IGamePlayerCompShrineBase>("Shrine");
		_0024aJb = _0024BWB<IGamePlayerCompHalloweenBase>("Halloween");
		_0024AJb = _0024BWB<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		_0024bJb = _0024BWB<IGamePlayerCompShareBookBase>("ShareBook");
		_0024BJb = _0024BWB<IGamePlayerCompUseItemBase>("UserItem");
		_0024cJb = _0024BWB<IGamePlayerCompResourceBase>("Resource");
		_0024CJb = _0024BWB<IGamePlayerCompRechargeStoreBase>("RechargeStore");
		_0024dJb = _0024BWB<IGamePlayerCompGiftStoreBase>("GiftStore");
		_0024DJb = _0024BWB<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		_0024eJb = _0024BWB<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		_0024EJb = _0024BWB<IGamePlayerCompExchangeStoreBase>("ExchangeStore");
		_0024fJb = _0024BWB<IGamePlayerCompChasmBase>("Chasm");
		_0024FJb = _0024BWB<IGamePlayerCompOldRegionBase>("OldRegion");
		_0024gJb = _0024BWB<IGamePlayerCompBuddhaBase>("Buddha");
		_0024GJb = _0024BWB<IGamePlayerCompSoulPlanBase>("SoulPlan");
		_0024hJb = _0024BWB<IGamePlayerCompActivityCampBase>("ActivityCamp");
		_0024HJb = _0024BWB<IGamePlayerCompShilipoGameBase>("ShilipoGame");
		_0024iJb = _0024BWB<IGamePlayerCompBossChallengeBase>("BossChallenge");
		_0024IJb = _0024BWB<IGamePlayerCompBattlePassBase>("BattlePass");
		_0024jJb = _0024BWB<IGamePlayerCompDiceBase>("Dice");
		_0024JJb = _0024BWB<IGamePlayerCompClimbTowerBase>("ClimbTower");
		_0024kJb = _0024BWB<IGamePlayerCompJiuruTowerBase>("JiuruTower");
		_0024KJb = _0024BWB<IGamePlayerCompGuildBattleBase>("GuildBattle");
		m_compFuncLockBase = _0024BWB<IGamePlayerCompFuncLockBase>("FuncLock");
		_0024lJb = _0024BWB<IGamePlayerCompFundBase>("Fund");
		m_compHomeBase = _0024BWB<IGamePlayerCompHomeBase>("Home");
		m_compBaoQingTianBase = _0024BWB<IGamePlayerCompBaoQingTianBase>("BaoQingTian");
		_0024LJb = _0024BWB<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		_0024mJb = _0024BWB<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		_0024MJb = _0024BWB<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		_0024nJb = _0024BWB<IGamePlayerCompRaffleBase>("Raffle");
		_0024NJb = _0024BWB<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		_0024oJb = _0024BWB<IGamePlayerCompJewelryPlanBase>("JewelryPlan");
		_0024OJb = _0024BWB<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		_0024pJb = _0024BWB<IGamePlayerCompTianDiJourneyBase>("TianDiJourney");
		_0024PJb = _0024BWB<IGamePlayerCompTearlessGateBase>("TearlessGate");
		_0024qJb = _0024BWB<IGamePlayerCompDunHuangMuralBase>("DunHuangMural");
		_0024QJb = _0024BWB<IGamePlayerCompFishBase>("Fish");
		_0024rJb = _0024BWB<IGamePlayerCompFaBaoBase>("FaBao");
		_0024RJb = _0024BWB<IGamePlayerCompYunShanBase>("YunShan");
		_0024sJb = _0024BWB<IGamePlayerCompBackFlowBase>("BackFlow");
		_0024SJb = _0024BWB<IGamePlayerCompProgressRewardBase>("ProgressReward");
		_0024tJb = _0024BWB<IGamePlayerCompCustomizedCharacterBase>("CustomizedCharacter");
		_0024TJb = _0024BWB<IGamePlayerCompSelfBuildSectBase>("SelfBuildSect");
		_0024uJb = _0024BWB<IGamePlayerCompPreviewLevelBase>("PreviewLevel");
		_0024UJb = _0024BWB<IGamePlayerCompSouShenBase>("SouShen");
		_0024vJb = _0024BWB<IGamePlayerCompAppointBase>("Appoint");
		_0024VJb = _0024BWB<IGamePlayerCompXiyouBase>("Xiyou");
		_0024wJb = _0024BWB<IGamePlayerCompEquipSeparatorBase>("EquipSeparator");
		_0024WJb = _0024BWB<IGamePlayerCompStarShiftBase>("StarShift");
		_0024xJb = _0024BWB<IGamePlayerCompRiftReviewBase>("RiftReview");
		_0024XJb = _0024BWB<IGamePlayerCompJiuruCompanionBase>("JiuruCompanion");
		_0024yJb = _0024BWB<IGamePlayerCompULRBoxBase>("ULRBox");
		_0024YJb = _0024BWB<IGamePlayerCompFaBaoChallengeBase>("FaBaoChallenge");
		_0024zJb = _0024BWB<IGamePlayerCompEightDiagramBase>("EightDiagram");
		_0024ZJb = _0024BWB<IGamePlayerCompAbyssReappearBase>("AbyssReappear");
		_0024akb = _0024BWB<IGamePlayerCompCloudGalleryBase>("CloudGallery");
		_0024Akb = _0024BWB<IGamePlayerCompFengShenBase>("FengShen");
		_0024bkb = _0024BWB<IGamePlayerCompCrosswordBase>("Crossword");
		_0024Bkb = _0024BWB<IGamePlayerCompHotSpringBase>("HotSpring");
		_0024ckb = _0024BWB<IGamePlayerCompSelectWishJewelryBase>("SelectWishJewelry");
		_0024Ckb = _0024BWB<IGamePlayerCompGDTribulationBase>("GDTribulation");
		_0024dkb = _0024BWB<IGamePlayerCompRelicBattleBase>("RelicBattle");
		_0024Dkb = _0024BWB<IGamePlayerCompCTriditionalStyleBase>("CTriditionalStyle");
		_0024ekb = _0024BWB<IGamePlayerCompBotGameBase>("BotGame");
		_0024Ekb = _0024BWB<IGamePlayerCompVoteBase>("Vote");
		_0024fkb = _0024BWB<IGamePlayerCompJiuRuProBase>("JiuRuPro");
		_0024Fkb = _0024BWB<IGamePlayerCompCelebrityStoryBase>("CelebrityStory");
		_0024gkb = _0024BWB<IGamePlayerCompStorySummaryBase>("StorySummary");
		_0024Gkb = _0024BWB<IGamePlayerCompOldWorldClassicBase>("OldWorldClassic");
		_0024hkb = _0024BWB<IGamePlayerCompRedPointBase>("RedPoint");
		_0024Hkb = _0024BWB<IGamePlayerCompSimulationGameBase>("SimulationGame");
		_0024ikb = _0024BWB<IGamePlayerCompWuDaoCupBase>("WuDaoCup");
		_0024Ikb = _0024BWB<IGamePlayerCompSixXuanXuBase>("SixXuanXu");
		_0024jkb = _0024BWB<IGamePlayerCompTaiWuXiShuaiBase>("TaiWuXiShuai");
	}

	protected virtual void _0024bAD()
	{
		_0024Ijb._0024AJe();
	}

	protected abstract void _0024AAD();

	protected T _0024bWB<T>() where T : class, IGamePlayerComp
	{
		T val = (T)Activator.CreateInstance(typeof(T), this);
		m_comps.Add(val);
		m_name2Comp.Add(val.GetName(), val);
		return val;
	}

	private T _0024erD<T>(string _1) where T : class, IGamePlayerComp
	{
		return _0024BWB<T>(_1);
	}

	T IGamePlayerCompOwner._0024ikD<T>(string _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $erD
		return this._0024erD<T>(_1);
	}

	public IGamePlayerEnvBase _0024IkD()
	{
		return this;
	}

	protected T _0024BWB<T>(string _1) where T : class, IGamePlayerComp
	{
		if (m_name2Comp.TryGetValue(_1, out var value))
		{
			return value as T;
		}
		return null;
	}

	private void _0024cWB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			comp._0024Vrd();
		}
	}

	private bool _0024CWB()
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

	private bool _0024dWB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024Rod())
			{
				m_env.LogErrorFormatEx("comp post init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	private bool _0024DWB()
	{
		foreach (IGamePlayerComp comp in m_comps)
		{
			if (!comp._0024GQd())
			{
				m_env.LogErrorFormatEx("comp final init fail {0}", comp.GetName());
				return false;
			}
		}
		return true;
	}

	public IGamePlayerContextEnv _0024jkD()
	{
		return m_env;
	}

	public bool _0024eWB(GameFunctionType _1, out int _1)
	{
		return _0024tjb._0024lpD(_1, out _1);
	}

	public int _0024ErD(int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024Jjb._0024AhD())
		{
			if (_0024rjb._0024zkD(item._0024QeC(), CharStatisticalDataType.InnerGradeUp) >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public int _0024frD(Predicate<IStaticActor> _1 = null)
	{
		if (_1 == null)
		{
			return _0024Jjb._0024AhD().Count();
		}
		int num = 0;
		foreach (IStaticActor item in _0024Jjb._0024AhD())
		{
			if (_1(item))
			{
				num++;
			}
		}
		return num;
	}

	public int _0024FrD(int _1, int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024Jjb._0024AhD())
		{
			int num2 = 0;
			foreach (CharacterStargazingStepInfo item2 in item._0024hjC())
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

	public int _0024grD(int _1)
	{
		int num = 0;
		foreach (IStaticActor item in _0024Jjb._0024AhD())
		{
			bool flag = true;
			foreach (CharacterEquipInfo item2 in item._0024Bhd())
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

	public bool _0024GrD(JiuruTowerType _1, int _1)
	{
		return _0024kJb._0024OvD(_1) >= _1;
	}

	public int _0024hrD(JiuruTowerType _1)
	{
		return _0024kJb._0024OvD(_1);
	}

	private long _0024HrD(int _1)
	{
		return _0024ljb._0024FCD(_1);
	}

	long IGamePlayerEnvBase._0024dAe(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HrD
		return this._0024HrD(_1);
	}

	public string _0024jpd()
	{
		return _0024Hjb._0024jpd();
	}

	public string _0024UdD()
	{
		return _0024Hjb._0024UdD();
	}

	public int _0024vdD()
	{
		return _0024Hjb._0024vdD();
	}

	public void _0024irD(IGameEventPipeListener _1)
	{
		_0024jjb._0024ZMD(_1);
	}

	public void _0024IrD(IGameEventPipeListener _1)
	{
		_0024jjb._0024anD(_1);
	}

	public void _0024jrD(GameEvent _1)
	{
		_0024jjb._0024AnD(_1);
	}

	public int _0024VdD()
	{
		return _0024Hjb._0024VdD();
	}

	public int _0024wdD()
	{
		return _0024Hjb._0024wdD();
	}

	public int _0024WdD()
	{
		return _0024Hjb._0024WdD();
	}

	public int _0024xdD()
	{
		return _0024Hjb._0024xdD();
	}

	public long _0024XdD()
	{
		return _0024Hjb._0024XdD();
	}

	public long _0024zdD()
	{
		return _0024Hjb._0024zdD();
	}

	public int _0024ZdD()
	{
		return _0024Hjb._0024ZdD();
	}

	public int _0024ueD()
	{
		return _0024Hjb._0024ueD();
	}

	public HashSet<int> _0024VeD()
	{
		return _0024Hjb._0024VeD();
	}

	public int _0024JED()
	{
		return _0024Hjb._0024JED();
	}

	public int _0024ydD()
	{
		return _0024Hjb._0024ydD();
	}

	public int _0024YdD()
	{
		return _0024Hjb._0024YdD();
	}

	public IEnumerable<int> _0024dED()
	{
		return _0024Hjb._0024dED();
	}

	public IEnumerable<int> _0024DED()
	{
		return _0024Hjb._0024DED();
	}

	public IEnumerable<int> _0024eED()
	{
		return _0024Hjb._0024eED();
	}

	public IEnumerable<int> _0024EED()
	{
		return _0024Hjb._0024EED();
	}

	public DateTime _0024aeD()
	{
		return _0024Hjb._0024aeD();
	}

	public PlayerBasicRedPointInfo _0024weD()
	{
		return _0024Hjb._0024weD();
	}

	public void _0024WeD(List<int> _1, out int _1)
	{
		_0024Hjb._0024WeD(_1, out _1);
	}

	public long _0024BeD(CurrencyType _1)
	{
		return _0024Hjb._0024BeD(_1);
	}

	public Dictionary<CurrencyType, long> _0024ceD()
	{
		return _0024Hjb._0024ceD();
	}

	public DateTime _0024Jpd()
	{
		return _0024Hjb._0024Jpd();
	}

	public DayOfWeek _0024EDD()
	{
		return _0024Hjb._0024EDD();
	}

	public DateTime _0024fDD(DateTime _1)
	{
		return _0024Hjb._0024fDD(_1);
	}

	public int _0024aDD()
	{
		return _0024Hjb._0024aDD();
	}

	public int _0024ADD()
	{
		return _0024Hjb._0024ADD();
	}

	public bool _0024bDD(int _1)
	{
		return _0024Hjb._0024bDD(_1);
	}

	public int _0024BDD()
	{
		return _0024Hjb._0024BDD();
	}

	public int _0024cDD()
	{
		return _0024Hjb._0024cDD();
	}

	public DateTime _0024zDD()
	{
		return _0024Hjb._0024zDD();
	}

	public DateTime _0024ZDD()
	{
		return _0024Hjb._0024ZDD();
	}

	public bool _0024dDD()
	{
		return _0024Hjb._0024dDD();
	}

	public DateTime _0024CDD()
	{
		return _0024Hjb._0024CDD();
	}

	public string _0024PeD()
	{
		return _0024Hjb._0024PeD();
	}

	public void _0024qeD()
	{
		_0024Hjb._0024qeD();
	}

	public DateTime _0024QeD()
	{
		return _0024Hjb._0024QeD();
	}

	public DateTime _0024eDD()
	{
		return _0024Hjb._0024eDD();
	}

	public DateTime _0024DDD()
	{
		return _0024Hjb._0024DDD();
	}

	public long _0024FDD(CurrencyType _1, long _1, GameFunctionType _1, string _1 = null, bool _1 = false, string _1 = null)
	{
		return _0024Hjb._0024FDD(_1, _1, _1, _1, _1, _1);
	}

	public long _0024GDD(CurrencyType _1)
	{
		return _0024Hjb._0024GDD(_1);
	}

	public long _0024hDD(CurrencyType _1)
	{
		return _0024Hjb._0024hDD(_1);
	}

	public void _0024HDD(int _1)
	{
		_0024Hjb._0024HDD(_1);
	}

	public long _0024iDD()
	{
		return _0024Hjb._0024iDD();
	}

	public bool _0024IDD(int _1, int _1, out int _1)
	{
		return _0024Hjb._0024IDD(_1, _1, out _1);
	}

	public bool _0024jDD(int _1, out int _1)
	{
		return _0024Hjb._0024jDD(_1, out _1);
	}

	public bool _0024JDD(int _1, out int _1)
	{
		return _0024Hjb._0024JDD(_1, out _1);
	}

	public bool _0024kDD(int _1, out int _1)
	{
		return _0024Hjb._0024kDD(_1, out _1);
	}

	public bool _0024KDD(int _1, out int _1)
	{
		return _0024Hjb._0024KDD(_1, out _1);
	}

	public int _0024lDD()
	{
		return _0024Hjb._0024lDD();
	}

	public bool _0024LDD(int _1, out int _1)
	{
		return _0024Hjb._0024LDD(_1, out _1);
	}

	public bool _0024XDD(int _1)
	{
		return _0024Hjb._0024XDD(_1);
	}

	public IEnumerable<int> _0024sDD()
	{
		return _0024Hjb._0024sDD();
	}

	public bool _0024SDD(List<int> _1, out int _1)
	{
		return _0024Hjb._0024SDD(_1, out _1);
	}

	public void _0024oeD(IEnumerable<GameFunctionType> _1)
	{
		_0024Hjb._0024oeD(_1);
	}

	public void _0024OeD(IEnumerable<GameFunctionType> _1)
	{
		_0024Hjb._0024OeD(_1);
	}

	public bool _0024tDD(GameFunctionType _1)
	{
		return _0024Hjb._0024tDD(_1);
	}

	public IEnumerable<int> _0024TDD()
	{
		return _0024Hjb._0024TDD();
	}

	public DateTime _0024vDD()
	{
		return _0024Hjb._0024vDD();
	}

	public int _0024VDD()
	{
		return _0024Hjb._0024VDD();
	}

	public bool _0024wDD(out int _1)
	{
		return _0024Hjb._0024wDD(out _1);
	}

	public bool _0024WDD(out int _1)
	{
		return _0024Hjb._0024WDD(out _1);
	}

	public int _0024xDD()
	{
		return _0024Hjb._0024xDD();
	}

	public bool _0024FED(string _1, bool _1, out int _1)
	{
		return _0024Hjb._0024FED(_1, _1, out _1);
	}

	public bool _0024YDD()
	{
		return _0024Hjb._0024YDD();
	}

	public bool _0024gED()
	{
		return _0024Hjb._0024gED();
	}

	public bool _0024GED()
	{
		return _0024Hjb._0024GED();
	}

	public void _0024hED()
	{
		_0024Hjb._0024hED();
	}

	public int _0024HED()
	{
		return _0024Hjb._0024HED();
	}

	public void _0024qDD(DateTime _1)
	{
		_0024Hjb._0024qDD(_1);
	}

	public DateTime _0024QDD()
	{
		return _0024Hjb._0024QDD();
	}

	public void _0024rDD(DateTime _1)
	{
		_0024Hjb._0024rDD(_1);
	}

	public DateTime _0024RDD()
	{
		return _0024Hjb._0024RDD();
	}

	public long _0024iED(CurrencyType _1)
	{
		return _0024Hjb._0024iED(_1);
	}

	public long _0024IED(CurrencyType _1)
	{
		return _0024Hjb._0024IED(_1);
	}

	public int _0024gDD(CurrencyType _1)
	{
		return _0024Hjb._0024gDD(_1);
	}

	public void _0024FeD(DateTime _1, bool _1)
	{
		_0024Hjb._0024FeD(_1, _1);
	}

	public void _0024geD(bool _1)
	{
		_0024Hjb._0024geD(_1);
	}

	public bool _0024GeD()
	{
		return _0024Hjb._0024GeD();
	}

	public int _0024heD()
	{
		return _0024Hjb._0024heD();
	}

	public BattleType _0024HeD()
	{
		return _0024Hjb._0024HeD();
	}

	public int _0024ieD()
	{
		return _0024Hjb._0024ieD();
	}

	public void _0024IeD(BattleType _1, int _1, int _1)
	{
		_0024Hjb._0024IeD(_1, _1, _1);
	}

	public void _0024jeD(DateTime _1)
	{
		_0024Hjb._0024jeD(_1);
	}

	public void _0024JeD()
	{
		_0024Hjb._0024JeD();
	}

	public NoviceSpeedBuffInfo _0024keD()
	{
		return _0024Hjb._0024keD();
	}

	public bool _0024KeD()
	{
		return _0024Hjb._0024KeD();
	}

	public bool _0024leD(PeakArenaFlag _1, out int _1)
	{
		return _0024Hjb._0024leD(_1, out _1);
	}

	public bool _0024LeD(PeakArenaFlag _1, out int _1)
	{
		return _0024Hjb._0024LeD(_1, out _1);
	}

	public bool _0024meD(PeakArenaFlag _1)
	{
		return _0024Hjb._0024meD(_1);
	}

	public IEnumerable<int> _0024MeD()
	{
		return _0024Hjb._0024MeD();
	}

	public bool _0024reD(CurrencyType _1, long _1)
	{
		return _0024Hjb._0024reD(_1, _1);
	}

	public IList<int> _0024ReD()
	{
		return _0024Hjb._0024ReD();
	}

	public IDictionary<int, DateTime> _0024seD()
	{
		return _0024Hjb._0024seD();
	}

	public IDictionary<Rarity, int> _0024aED()
	{
		return _0024Hjb._0024aED();
	}

	public IList<KeyValuePair<int, DateTime>> _0024AED()
	{
		return _0024Hjb._0024AED();
	}

	public bool _0024bED(bool _1, out int _1)
	{
		return _0024Hjb._0024bED(_1, out _1);
	}

	public PlayerLostRewardRetrievalInfo _0024BED()
	{
		return _0024Hjb._0024BED();
	}

	public void _0024deD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		_0024Hjb._0024deD(_1, _1, _1, _1);
	}

	public void _0024DeD(int _1, GameFunctionType _1, bool _1 = false, string _1 = null)
	{
		_0024Hjb._0024DeD(_1, _1, _1, _1);
	}

	public void _0024eeD(List<KeyValuePair<CharacterShowSwitchType, bool>> _1)
	{
		_0024Hjb._0024eeD(_1);
	}

	public bool _0024ZeD(CharacterShowSwitchType _1)
	{
		return _0024Hjb._0024ZeD(_1);
	}

	public void _0024EWB(int _1)
	{
		_0024Hjb._0024SeD(_1);
	}

	public void _0024fWB(int _1, DateTime _1)
	{
		_0024Hjb._0024teD(_1, _1);
	}

	public void _0024dJd(IGamePlayerEventListener _1)
	{
		_0024ijb._0024dJd(_1);
	}

	public void _0024DJd(IGamePlayerEventListener _1)
	{
		_0024ijb._0024DJd(_1);
	}

	public void _0024eJd(Action<int> _1)
	{
		_0024ijb._0024eJd(_1);
	}

	public void _0024EJd(Action<int> _1)
	{
		_0024ijb._0024EJd(_1);
	}

	public void _0024fJd(Action<int, int> _1)
	{
		_0024ijb._0024fJd(_1);
	}

	public void _0024FJd(Action<int, int> _1)
	{
		_0024ijb._0024FJd(_1);
	}

	public void _0024gJd(Action<CurrencyType, long> _1)
	{
		_0024ijb._0024gJd(_1);
	}

	public void _0024GJd(Action<CurrencyType, long> _1)
	{
		_0024ijb._0024GJd(_1);
	}

	public void _0024hJd(Action<CurrencyType, long> _1)
	{
		_0024ijb._0024hJd(_1);
	}

	public void _0024HJd(Action<CurrencyType, long> _1)
	{
		_0024ijb._0024HJd(_1);
	}

	public void _0024iJd(Action<int, int> _1)
	{
		_0024ijb._0024iJd(_1);
	}

	public void _0024IJd(Action<int, int> _1)
	{
		_0024ijb._0024IJd(_1);
	}

	public void _0024jJd(Action<DistrictType, PrestigeLevel> _1)
	{
		_0024ijb._0024jJd(_1);
	}

	public void _0024JJd(Action<DistrictType, PrestigeLevel> _1)
	{
		_0024ijb._0024JJd(_1);
	}

	public void _0024kJd(Action<DistrictType> _1)
	{
		_0024ijb._0024kJd(_1);
	}

	public void _0024KJd(Action<DistrictType> _1)
	{
		_0024ijb._0024KJd(_1);
	}

	public void _0024lJd(Action<DistrictType> _1)
	{
		_0024ijb._0024lJd(_1);
	}

	public void _0024LJd(Action<DistrictType> _1)
	{
		_0024ijb._0024LJd(_1);
	}

	public void _0024mJd(Action _1)
	{
		_0024ijb._0024mJd(_1);
	}

	public void _0024MJd(Action _1)
	{
		_0024ijb._0024MJd(_1);
	}

	public void _0024nJd(Action _1)
	{
		_0024ijb._0024nJd(_1);
	}

	public void _0024NJd(Action _1)
	{
		_0024ijb._0024NJd(_1);
	}

	public void _0024oJd(Action<int> _1)
	{
		_0024ijb._0024oJd(_1);
	}

	public void _0024OJd(Action<int> _1)
	{
		_0024ijb._0024OJd(_1);
	}

	public void _0024pJd(Action _1)
	{
		_0024ijb._0024pJd(_1);
	}

	public void _0024PJd(Action _1)
	{
		_0024ijb._0024PJd(_1);
	}

	public void _0024qJd(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024ijb._0024qJd(_1);
	}

	public void _0024QJd(Action<ILBProcessingDelegateMissionBase> _1)
	{
		_0024ijb._0024QJd(_1);
	}

	public void _0024rJd(Action<int, int, int> _1)
	{
		_0024ijb._0024rJd(_1);
	}

	public void _0024RJd(Action<int, int, int> _1)
	{
		_0024ijb._0024RJd(_1);
	}

	public void _0024sJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024ijb._0024sJd(_1);
	}

	public void _0024SJd(Action<ILBGamePlayerProcessingMissionBase, bool> _1)
	{
		_0024ijb._0024SJd(_1);
	}

	public void _0024tJd(Action _1)
	{
		_0024ijb._0024tJd(_1);
	}

	public void _0024TJd(Action _1)
	{
		_0024ijb._0024TJd(_1);
	}

	public void _0024uJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024ijb._0024uJd(_1);
	}

	public void _0024UJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024ijb._0024UJd(_1);
	}

	public void _0024vJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024ijb._0024vJd(_1);
	}

	public void _0024VJd(Action<ILBGamePlayerProcessingMissionBase, int, int> _1)
	{
		_0024ijb._0024VJd(_1);
	}

	public void _0024wJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024ijb._0024wJd(_1);
	}

	public void _0024WJd(Action<ILBGamePlayerProcessingMissionBase> _1)
	{
		_0024ijb._0024WJd(_1);
	}

	public void _0024xJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024ijb._0024xJd(_1);
	}

	public void _0024XJd(Action<ILBGamePlayerProcessingMissionBase, List<BagItem>> _1)
	{
		_0024ijb._0024XJd(_1);
	}

	public void _0024yJd(Action<List<RandomEvent>> _1)
	{
		_0024ijb._0024yJd(_1);
	}

	public void _0024YJd(Action<List<RandomEvent>> _1)
	{
		_0024ijb._0024YJd(_1);
	}

	public void _0024zJd(Action<GameFunctionType> _1)
	{
		_0024ijb._0024zJd(_1);
	}

	public void _0024ZJd(Action<GameFunctionType> _1)
	{
		_0024ijb._0024ZJd(_1);
	}

	public void _0024akd(Action _1)
	{
		_0024ijb._0024akd(_1);
	}

	public void _0024Akd(Action _1)
	{
		_0024ijb._0024Akd(_1);
	}

	public void _0024bkd(Action _1)
	{
		_0024ijb._0024bkd(_1);
	}

	public void _0024Bkd(Action _1)
	{
		_0024ijb._0024Bkd(_1);
	}

	public void _0024ckd(Action<List<int>> _1)
	{
		_0024ijb._0024ckd(_1);
	}

	public void _0024Ckd(Action<List<int>> _1)
	{
		_0024ijb._0024Ckd(_1);
	}

	public void _0024dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		_0024ijb._0024dkd(_1);
	}

	public void _0024Dkd(Action<List<BlackJack.UtilityTools.Tuple<int, WorldChapterState, WorldChapterState>>> _1)
	{
		_0024ijb._0024Dkd(_1);
	}

	public void _0024ekd(Action _1)
	{
		_0024ijb._0024ekd(_1);
	}

	public void _0024Ekd(Action _1)
	{
		_0024ijb._0024Ekd(_1);
	}

	public void _0024fkd(Action<UserSummary, bool> _1)
	{
		_0024ijb._0024fkd(_1);
	}

	public void _0024Fkd(Action<UserSummary, bool> _1)
	{
		_0024ijb._0024Fkd(_1);
	}

	public void _0024gkd(Action<List<ulong>> _1)
	{
		_0024ijb._0024gkd(_1);
	}

	public void _0024Gkd(Action<List<ulong>> _1)
	{
		_0024ijb._0024Gkd(_1);
	}

	public void _0024hkd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024ijb._0024hkd(_1, _1, _1);
	}

	public void _0024Hkd(Action<BagItem> _1, ItemType _1, int _1)
	{
		_0024ijb._0024Hkd(_1, _1, _1);
	}

	public void _0024ikd(Action<int> _1)
	{
		_0024ijb._0024ikd(_1);
	}

	public void _0024Ikd(Action<int> _1)
	{
		_0024ijb._0024Ikd(_1);
	}

	public void _0024jkd(Action<DateTime> _1)
	{
		_0024ijb._0024jkd(_1);
	}

	public void _0024Jkd(Action<DateTime> _1)
	{
		_0024ijb._0024Jkd(_1);
	}

	public void _0024kkd(Action<int, bool> _1)
	{
		_0024ijb._0024kkd(_1);
	}

	public void _0024Kkd(Action<int, bool> _1)
	{
		_0024ijb._0024Kkd(_1);
	}

	public void _0024lkd(Action<int> _1)
	{
		_0024ijb._0024lkd(_1);
	}

	public void _0024Lkd(Action<int> _1)
	{
		_0024ijb._0024Lkd(_1);
	}

	public void _0024mkd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024mkd(_1);
	}

	public void _0024Mkd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024Mkd(_1);
	}

	public void _0024nkd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024nkd(_1);
	}

	public void _0024Nkd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024Nkd(_1);
	}

	public void _0024okd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024okd(_1);
	}

	public void _0024Okd(Action<ILBOperationalActivityBase> _1)
	{
		_0024ijb._0024Okd(_1);
	}

	public void _0024pkd(Action<int, int> _1)
	{
		_0024ijb._0024pkd(_1);
	}

	public void _0024Pkd(Action<int, int> _1)
	{
		_0024ijb._0024Pkd(_1);
	}

	public void _0024qkd(Action<int, int, int> _1)
	{
		_0024ijb._0024qkd(_1);
	}

	public void _0024Qkd(Action<int, int, int> _1)
	{
		_0024ijb._0024Qkd(_1);
	}

	public void _0024rkd(Action<int> _1)
	{
		m_compHomeBase._0024rae(_1);
	}

	public void _0024Rkd(Action<int> _1)
	{
		m_compHomeBase._0024Rae(_1);
	}

	public void _0024skd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ijb._0024skd(_1);
	}

	public void _0024Skd(Action<HomeTravelEventTextProcess> _1)
	{
		_0024ijb._0024Skd(_1);
	}

	public void _0024tkd(Action<int> _1)
	{
		_0024ijb._0024tkd(_1);
	}

	public void _0024Tkd(Action<int> _1)
	{
		_0024ijb._0024Tkd(_1);
	}

	public IPlayerBasicInfoDataContainerBase _0024Rld()
	{
		return _0024Gjb._0024Rld();
	}

	public IWorldMapDataContainerBase _0024sld()
	{
		return _0024Gjb._0024sld();
	}

	public ICharacterDataContainerBase _0024Sld()
	{
		return _0024Gjb._0024Sld();
	}

	public IBagDataContainerBase _0024tld()
	{
		return _0024Gjb._0024tld();
	}

	public IRiftDataContainerBase _0024Tld()
	{
		return _0024Gjb._0024Tld();
	}

	public IBattleDataContainerBase _0024uld()
	{
		return _0024Gjb._0024uld();
	}

	public ISelectCardDataContainerBase _0024Uld()
	{
		return _0024Gjb._0024Uld();
	}

	public IMailDataContainerBase _0024vld()
	{
		return _0024Gjb._0024vld();
	}

	public IChatDataContainerBase _0024Vld()
	{
		return _0024Gjb._0024Vld();
	}

	public IFriendDataContainerBase _0024wld()
	{
		return _0024Gjb._0024wld();
	}

	public IDelegateMissionDataContainerBase _0024Wld()
	{
		return _0024Gjb._0024Wld();
	}

	public IPrestigeDataContainerBase _0024xld()
	{
		return _0024Gjb._0024xld();
	}

	public IEveryDaySignDataContainerBase _0024Xld()
	{
		return _0024Gjb._0024Xld();
	}

	public IArenaDataContainerBase _0024yld()
	{
		return _0024Gjb._0024yld();
	}

	public IPeakArenaDataContainerBase _0024Yld()
	{
		return _0024Gjb._0024Yld();
	}

	public IPushDataContainerBase _0024zld()
	{
		return _0024Gjb._0024zld();
	}

	public IMissionDataContainerBase _0024Zld()
	{
		return _0024Gjb._0024Zld();
	}

	public IDataStatisticsDataContainerBase _0024aLd()
	{
		return _0024Gjb._0024aLd();
	}

	public IFixedStoresDataContainerBase _0024ALd()
	{
		return _0024Gjb._0024ALd();
	}

	public IRandomStoresDataContainerBase _0024bLd()
	{
		return _0024Gjb._0024bLd();
	}

	public ISecretsDailyCopyDataContainerBase _0024BLd()
	{
		return _0024Gjb._0024BLd();
	}

	public ISummaryDataContainerBase _0024cLd()
	{
		return _0024Gjb._0024cLd();
	}

	public IBusinessCardDataContainerBase _0024CLd()
	{
		return _0024Gjb._0024CLd();
	}

	public IUserSimpleInfoDataContainerBase _0024dLd()
	{
		return _0024Gjb._0024dLd();
	}

	public ICharSimpleInfoDataContainerBase _0024DLd()
	{
		return _0024Gjb._0024DLd();
	}

	public IComposeDataContainerBase _0024eLd()
	{
		return _0024Gjb._0024eLd();
	}

	public ISurveyDataContainerBase _0024ELd()
	{
		return _0024Gjb._0024ELd();
	}

	public ICampsiteDataContainerBase _0024fLd()
	{
		return _0024Gjb._0024fLd();
	}

	public IDanmakuDataContainerBase _0024FLd()
	{
		return _0024Gjb._0024FLd();
	}

	public IGuildDataContainerBase _0024gLd()
	{
		return _0024Gjb._0024gLd();
	}

	public ICommentDataContainerBase _0024GLd()
	{
		return _0024Gjb._0024GLd();
	}

	public IMountainDataContainerBase _0024hLd()
	{
		return _0024Gjb._0024hLd();
	}

	public ICliqueManualDataContainerBase _0024HLd()
	{
		return _0024Gjb._0024HLd();
	}

	public IAbysslChallengeDataContainerBase _0024WLd()
	{
		return _0024Gjb._0024WLd();
	}

	public ISwordCompetitionDataContainerBase _0024xLd()
	{
		return _0024Gjb._0024xLd();
	}

	public IRaffleDataContainerBase _0024XLd()
	{
		return _0024Gjb._0024XLd();
	}

	public IShrineDataContainerBase _0024iLd()
	{
		return _0024Gjb._0024iLd();
	}

	public IHalloweenDataContainerBase _0024ILd()
	{
		return _0024Gjb._0024ILd();
	}

	public IOperationalActivityDataContainerBase _0024jLd()
	{
		return _0024Gjb._0024jLd();
	}

	public IShareBookDataContainerBase _0024JLd()
	{
		return _0024Gjb._0024JLd();
	}

	public IRankingListDataContainerBase _0024kLd()
	{
		return _0024Gjb._0024kLd();
	}

	public IResourceDataContainerBase _0024KLd()
	{
		return _0024Gjb._0024KLd();
	}

	public IGiftStoreDataContainerBase _0024lLd()
	{
		return _0024Gjb._0024lLd();
	}

	public IRechargeStoreDataContainerBase _0024LLd()
	{
		return _0024Gjb._0024LLd();
	}

	public IUnrealSeaDataContainerBase _0024mLd()
	{
		return _0024Gjb._0024mLd();
	}

	public ITeamDataContainerBase _0024MLd()
	{
		return _0024Gjb._0024MLd();
	}

	public IMotseTheoryDataContainerBase _0024nLd()
	{
		return _0024Gjb._0024nLd();
	}

	public IExchangeStoreDataContainerBase _0024NLd()
	{
		return _0024Gjb._0024NLd();
	}

	public IChasmDataContainerBase _0024oLd()
	{
		return _0024Gjb._0024oLd();
	}

	public IOldRegionDataContainerBase _0024OLd()
	{
		return _0024Gjb._0024OLd();
	}

	public IBuddhaDataContainerBase _0024pLd()
	{
		return _0024Gjb._0024pLd();
	}

	public ISoulPlanDataContainerBase _0024PLd()
	{
		return _0024Gjb._0024PLd();
	}

	public IActivityCampDataContainerBase _0024qLd()
	{
		return _0024Gjb._0024qLd();
	}

	public IShilipoGameDataContainerBase _0024QLd()
	{
		return _0024Gjb._0024QLd();
	}

	public IBossChallengeDataContainerBase _0024rLd()
	{
		return _0024Gjb._0024rLd();
	}

	public IBattlePassDataContainerBase _0024RLd()
	{
		return _0024Gjb._0024RLd();
	}

	public IDiceDataContainerBase _0024sLd()
	{
		return _0024Gjb._0024sLd();
	}

	public IClimbTowerDataContainerBase _0024SLd()
	{
		return _0024Gjb._0024SLd();
	}

	public IJiuruTowerDataContainerBase _0024tLd()
	{
		return _0024Gjb._0024tLd();
	}

	public IFundDataContainerBase _0024TLd()
	{
		return _0024Gjb._0024TLd();
	}

	public IGuildBattleDataContainerBase _0024uLd()
	{
		return _0024Gjb._0024uLd();
	}

	public IHomeDataContainerBase _0024ULd()
	{
		return _0024Gjb._0024ULd();
	}

	public IBaoQingTianDataContainerBase _0024vLd()
	{
		return _0024Gjb._0024vLd();
	}

	public IBossChallengeExDataContainerBase _0024VLd()
	{
		return _0024Gjb._0024VLd();
	}

	public ICliqueChallengeDataContainerBase _0024wLd()
	{
		return _0024Gjb._0024wLd();
	}

	public IJewelryPlanDataContainerBase _0024yLd()
	{
		return _0024Gjb._0024yLd();
	}

	public ITianDiZhanJiDataContainerBase _0024YLd()
	{
		return _0024Gjb._0024YLd();
	}

	public ITianDiJourneyDataContainerBase _0024zLd()
	{
		return _0024Gjb._0024zLd();
	}

	public ITearlessGateDataContainerBase _0024ZLd()
	{
		return _0024Gjb._0024ZLd();
	}

	public IDunHuangMuralDataContainerBase _0024amd()
	{
		return _0024Gjb._0024amd();
	}

	public IFaBaoDataContainerBase _0024bmd()
	{
		return _0024Gjb._0024bmd();
	}

	public IFishDataContainerBase _0024Amd()
	{
		return _0024Gjb._0024Amd();
	}

	public IYunShanDataContainerBase _0024Bmd()
	{
		return _0024Gjb._0024Bmd();
	}

	public IBackFlowDataContainerBase _0024cmd()
	{
		return _0024Gjb._0024cmd();
	}

	public IProgressRewardDataContainerBase _0024Cmd()
	{
		return _0024Gjb._0024Cmd();
	}

	public ICustomizedCharacterDataContainerBase _0024dmd()
	{
		return _0024Gjb._0024dmd();
	}

	public ISelfBuildSectDataContainerBase _0024Dmd()
	{
		return _0024Gjb._0024Dmd();
	}

	public IPreviewLevelDataContainerBase _0024emd()
	{
		return _0024Gjb._0024emd();
	}

	public ISouShenDataContainerBase _0024Emd()
	{
		return _0024Gjb._0024Emd();
	}

	public IAppointDataContainerBase _0024fmd()
	{
		return _0024Gjb._0024fmd();
	}

	public IXiyouDataContainerBase _0024Fmd()
	{
		return _0024Gjb._0024Fmd();
	}

	public IEquipSeparatorDataContainerBase _0024gmd()
	{
		return _0024Gjb._0024gmd();
	}

	public IStarShiftDataContainerBase _0024Gmd()
	{
		return _0024Gjb._0024Gmd();
	}

	public IRiftReviewDataContainerBase _0024hmd()
	{
		return _0024Gjb._0024hmd();
	}

	public IJiuruCompanionDataContainerBase _0024Hmd()
	{
		return _0024Gjb._0024Hmd();
	}

	public IULRBoxDataContainerBase _0024imd()
	{
		return _0024Gjb._0024imd();
	}

	public IFaBaoChallengeDataContainerBase _0024Imd()
	{
		return _0024Gjb._0024Imd();
	}

	public IEightDiagramDataContainerBase _0024jmd()
	{
		return _0024Gjb._0024jmd();
	}

	public IAbyssReappearDataContainerBase _0024Jmd()
	{
		return _0024Gjb._0024Jmd();
	}

	public ICloudGalleryDataContainerBase _0024kmd()
	{
		return _0024Gjb._0024kmd();
	}

	public IFengShenDataContainerBase _0024Kmd()
	{
		return _0024Gjb._0024Kmd();
	}

	public ICrosswordDataContainerBase _0024lmd()
	{
		return _0024Gjb._0024lmd();
	}

	public IHotSpringDataContainerBase _0024Lmd()
	{
		return _0024Gjb._0024Lmd();
	}

	public ISelectWishJewelryDataContainerBase _0024mmd()
	{
		return _0024Gjb._0024mmd();
	}

	public IGDTribulationDataContainerBase _0024Mmd()
	{
		return _0024Gjb._0024Mmd();
	}

	public IRelicBattleDataContainerBase _0024nmd()
	{
		return _0024Gjb._0024nmd();
	}

	public ICTriditionalStyleDataContainerBase _0024Nmd()
	{
		return _0024Gjb._0024Nmd();
	}

	public IBotGameDataContainerBase _0024omd()
	{
		return _0024Gjb._0024omd();
	}

	public IVoteDataContainerBase _0024Omd()
	{
		return _0024Gjb._0024Omd();
	}

	public IJiuRuProDataContainerBase _0024pmd()
	{
		return _0024Gjb._0024pmd();
	}

	public ICelebrityStoryDataContainerBase _0024Pmd()
	{
		return _0024Gjb._0024Pmd();
	}

	public IStorySummaryDataContainerBase _0024qmd()
	{
		return _0024Gjb._0024qmd();
	}

	public IOldWorldClassicDataContainerBase _0024Qmd()
	{
		return _0024Gjb._0024Qmd();
	}

	public IRedPointDataContainerBase _0024rmd()
	{
		return _0024Gjb._0024rmd();
	}

	public ISimulationGameDataContainerBase _0024Rmd()
	{
		return _0024Gjb._0024Rmd();
	}

	public IWuDaoCupDataContainerBase _0024smd()
	{
		return _0024Gjb._0024smd();
	}

	public ISixXuanXuDataContainerBase _0024Smd()
	{
		return _0024Gjb._0024Smd();
	}

	public ITaiWuXiShuaiDataContainerBase _0024tmd()
	{
		return _0024Gjb._0024tmd();
	}

	public int _0024JrD()
	{
		return _0024Ijb._0024JrD();
	}

	public void _0024krD(int _1, ConfigDataWorldMapInfo _1)
	{
		_0024Ijb._0024krD(_1, _1);
	}

	public WayPointInfo _0024KrD(int _1)
	{
		return _0024Ijb._0024KrD(_1);
	}

	public bool _0024lrD(int _1, out int _1)
	{
		return _0024Ijb._0024lrD(_1, out _1);
	}

	public bool _0024LrD(int _1, int _1 = 0)
	{
		return _0024Ijb._0024LrD(_1, _1);
	}

	public List<int> _0024mrD(int _1)
	{
		return _0024Ijb._0024mrD(_1);
	}

	public List<int> _0024MrD(int _1)
	{
		return _0024Ijb._0024MrD(_1);
	}

	public void _0024nrD(int _1)
	{
		_0024Ijb._0024nrD(_1);
	}

	public bool _0024NrD(int _1, out int _1, out int _1)
	{
		return _0024Ijb._0024NrD(_1, out _1, out _1);
	}

	public void _0024orD(int _1, int _1)
	{
		_0024Ijb._0024orD(_1, _1);
	}

	public IChapter _0024OrD(int _1)
	{
		return _0024Ijb._0024OrD(_1);
	}

	public bool _0024prD(int _1, out int _1)
	{
		return _0024Ijb._0024prD(_1, out _1);
	}

	public void _0024PrD(int _1)
	{
		_0024Ijb._0024PrD(_1);
	}

	public bool _0024qrD(int _1)
	{
		return _0024Ijb._0024qrD(_1);
	}

	public WorldInfo _0024QrD(int _1)
	{
		return _0024Ijb._0024QrD(_1);
	}

	public bool _0024rrD(int _1)
	{
		return _0024Ijb._0024rrD(_1);
	}

	public IPointNode _0024RrD(int _1)
	{
		return _0024Ijb._0024RrD(_1);
	}

	public bool _0024ugD(out int _1)
	{
		return _0024Vjb._0024ugD(out _1);
	}

	public bool _0024UgD(List<BagItem> _1, out int _1)
	{
		return _0024Vjb._0024UgD(_1, out _1);
	}

	public int _0024VgD()
	{
		return _0024Vjb._0024VgD();
	}

	public int _0024wgD()
	{
		return _0024Vjb._0024wgD();
	}

	public int _0024WgD()
	{
		return _0024Vjb._0024WgD();
	}

	public int _0024xgD(CampType _1)
	{
		return _0024Vjb._0024xgD(_1);
	}

	public bool _0024XgD(int _1, int _1, out int _1, int _1 = -1)
	{
		return _0024Vjb._0024XgD(_1, _1, out _1, _1);
	}

	public bool _0024ygD(int _1, int _1, out int _1)
	{
		return _0024Vjb._0024ygD(_1, _1, out _1);
	}

	public bool _0024YgD(int _1, out int _1)
	{
		return _0024Vjb._0024YgD(_1, out _1);
	}

	public bool _0024cGD(int _1)
	{
		return _0024Vjb._0024cGD(_1);
	}

	public bool _0024CGD(int _1)
	{
		return _0024Vjb._0024CGD(_1);
	}

	public bool _0024dGD(int _1, out int _1)
	{
		return _0024Vjb._0024dGD(_1, out _1);
	}

	public bool _0024DGD(int _1)
	{
		return _0024Vjb._0024DGD(_1);
	}

	public bool _0024eGD(int _1)
	{
		return _0024Vjb._0024eGD(_1);
	}

	public bool _0024EGD(int _1)
	{
		return _0024Vjb._0024EGD(_1);
	}

	public bool _0024fGD(int _1, out int _1)
	{
		return _0024Vjb._0024fGD(_1, out _1);
	}

	public void _0024FGD(int _1)
	{
		_0024Vjb._0024FGD(_1);
	}

	public bool _0024zgD(int _1)
	{
		return _0024Vjb._0024zgD(_1);
	}

	public bool _0024ZgD(int _1, out int _1)
	{
		return _0024Vjb._0024ZgD(_1, out _1);
	}

	public int _0024aGD()
	{
		return _0024Vjb._0024aGD();
	}

	public void _0024AGD(int _1)
	{
		_0024Vjb._0024AGD(_1);
	}

	public bool _0024bGD(int _1)
	{
		return _0024Vjb._0024bGD(_1);
	}

	public int _0024BGD()
	{
		return _0024Vjb._0024BGD();
	}

	public bool _0024srD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ijb._0024srD(_1, _1, _1, out _1);
	}

	public bool _0024SrD(int _1, int _1)
	{
		return _0024Ijb._0024SrD(_1, _1);
	}

	public void _0024trD(RandomEvent _1)
	{
		_0024Ijb._0024trD(_1);
	}

	public bool _0024TrD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ijb._0024TrD(_1, _1, _1, out _1);
	}

	public bool _0024urD(int _1, out int _1)
	{
		return _0024Ijb._0024urD(_1, out _1);
	}

	public bool _0024UrD(IDictionary<int, int> _1, out int _1)
	{
		return _0024Ijb._0024UrD(_1, out _1);
	}

	public bool _0024khD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024khD(_1, _1, out _1);
	}

	public bool _0024piD(int _1, int _1, int _1, out int _1)
	{
		return _0024Jjb._0024piD(_1, _1, _1, out _1);
	}

	public int _0024PiD(int _1, int _1, int _1)
	{
		return _0024Jjb._0024PiD(_1, _1, _1);
	}

	public IList<ItemInfo> _0024qiD(int _1, int _1, int _1)
	{
		return _0024Jjb._0024qiD(_1, _1, _1);
	}

	public void _0024QiD(int _1, int _1, int _1)
	{
		_0024Jjb._0024QiD(_1, _1, _1);
	}

	public bool _0024yhD(int _1, int _1, bool _1, out int _1, out int _1, out int _1)
	{
		return _0024Jjb._0024yhD(_1, _1, _1, out _1, out _1, out _1);
	}

	public bool _0024VHD(int _1, int _1, int _1, out int _1)
	{
		return _0024Jjb._0024VHD(_1, _1, _1, out _1);
	}

	public bool _0024wHD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024wHD(_1, _1, out _1);
	}

	public void _0024WHD(int _1, int _1, int _1)
	{
		_0024Jjb._0024WHD(_1, _1, _1);
	}

	public void _0024xHD(int _1, int _1)
	{
		_0024Jjb._0024xHD(_1, _1);
	}

	public IEnumerable<KillEffectInfo> _0024XHD()
	{
		return _0024Jjb._0024XHD();
	}

	public KillEffectInfo _0024yHD(int _1)
	{
		return _0024Jjb._0024yHD(_1);
	}

	public void _0024YHD(int _1, int _1)
	{
		_0024Jjb._0024YHD(_1, _1);
	}

	public void _0024zHD(int _1, int _1)
	{
		_0024Jjb._0024zHD(_1, _1);
	}

	public bool _0024pHD(int _1, bool _1, ref int _1, int _1, out int _1)
	{
		return _0024Jjb._0024pHD(_1, _1, ref _1, _1, out _1);
	}

	public int _0024OHD(int _1)
	{
		return _0024Jjb._0024OHD(_1);
	}

	public bool _0024vHD(int _1, out int _1)
	{
		return _0024Jjb._0024vHD(_1, out _1);
	}

	public bool _0024PHD(int _1, out int _1)
	{
		return _0024Jjb._0024PHD(_1, out _1);
	}

	public void _0024qHD(int _1, InnerForceRefinedInfo _1)
	{
		_0024Jjb._0024qHD(_1, _1);
	}

	public bool _0024QHD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024QHD(_1, _1, out _1);
	}

	public void _0024rHD(int _1, int _1, bool _1)
	{
		_0024Jjb._0024rHD(_1, _1, _1);
	}

	public bool _0024RHD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024RHD(_1, _1, out _1);
	}

	public bool _0024sHD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024sHD(_1, _1, out _1);
	}

	public void _0024SHD(int _1, int _1)
	{
		_0024Jjb._0024SHD(_1, _1);
	}

	public CharacterInfo _0024yGD(int _1)
	{
		return _0024Jjb._0024yGD(_1);
	}

	public IStaticActor _0024ahD(int _1)
	{
		return _0024Jjb._0024ahD(_1);
	}

	public IEnumerable<IStaticActor> _0024AhD()
	{
		return _0024Jjb._0024AhD();
	}

	public IEnumerable<IStaticActor> _0024bhD(IEnumerable<int> _1)
	{
		return _0024Jjb._0024bhD(_1);
	}

	public bool _0024BhD(Predicate<IStaticActor> _1, out List<IStaticActor> _1, bool _1 = false, IEnumerable<int> _1 = null)
	{
		return _0024Jjb._0024BhD(_1, out _1, _1, _1);
	}

	public bool _0024dhD(int _1, out int _1)
	{
		return _0024Jjb._0024dhD(_1, out _1);
	}

	public bool _0024DhD(int _1, out int _1)
	{
		return _0024Jjb._0024DhD(_1, out _1);
	}

	public bool _0024VhD(int _1, out int _1)
	{
		return _0024Jjb._0024VhD(_1, out _1);
	}

	public bool _0024whD(int _1, out int _1)
	{
		return _0024Jjb._0024whD(_1, out _1);
	}

	public bool _0024BiD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Jjb._0024BiD(_1, _1, _1, out _1);
	}

	public bool _0024ciD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Jjb._0024ciD(_1, _1, _1, out _1);
	}

	public bool _0024AiD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Jjb._0024AiD(_1, _1, _1, out _1);
	}

	public bool _0024biD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Jjb._0024biD(_1, _1, _1, out _1);
	}

	public RiftBattleLevelInfo _0024vrD(int _1)
	{
		return _0024kjb._0024vrD(_1);
	}

	public bool _0024VrD(int _1, out int _1)
	{
		return _0024kjb._0024VrD(_1, out _1);
	}

	public bool _0024wrD(int _1, int _1, out int _1)
	{
		return _0024kjb._0024wrD(_1, _1, out _1);
	}

	public bool _0024WrD(int _1, int _1)
	{
		return _0024kjb._0024WrD(_1, _1);
	}

	public bool _0024xrD(int _1, int _1, out int _1)
	{
		return _0024kjb._0024xrD(_1, _1, out _1);
	}

	public bool _0024XrD(int _1, out int _1)
	{
		return _0024kjb._0024XrD(_1, out _1);
	}

	public bool _0024yrD(int _1, out int _1)
	{
		return _0024kjb._0024yrD(_1, out _1);
	}

	public bool _0024YrD(int _1)
	{
		return _0024kjb._0024YrD(_1);
	}

	public int _0024zrD(int _1)
	{
		return _0024kjb._0024zrD(_1);
	}

	public bool _0024ZrD(int _1, List<BagItem> _1, out int _1)
	{
		return _0024kjb._0024ZrD(_1, _1, out _1);
	}

	public bool _0024aRD(int _1)
	{
		return _0024kjb._0024aRD(_1);
	}

	public int _0024ARD()
	{
		return _0024kjb._0024ARD();
	}

	public int _0024bRD()
	{
		return _0024kjb._0024bRD();
	}

	public int _0024BRD()
	{
		return _0024kjb._0024BRD();
	}

	public int _0024cRD()
	{
		return _0024kjb._0024cRD();
	}

	public ConfigDataRiftUnrealSeaInfo _0024CRD()
	{
		return _0024kjb._0024CRD();
	}

	public bool _0024dRD(int _1)
	{
		return _0024kjb._0024dRD(_1);
	}

	public bool _0024DRD(int _1, out int _1)
	{
		return _0024kjb._0024DRD(_1, out _1);
	}

	public bool _0024GHD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024Jjb._0024GHD(_1, _1, out _1);
	}

	public bool _0024hHD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024Jjb._0024hHD(_1, _1, out _1);
	}

	public bool _0024HHD(int _1, long _1, bool _1, out int _1)
	{
		return _0024Jjb._0024HHD(_1, _1, _1, out _1);
	}

	public bool _0024iHD(int _1, long _1, bool _1, out int _1)
	{
		return _0024Jjb._0024iHD(_1, _1, _1, out _1);
	}

	public bool _0024IHD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024Jjb._0024IHD(_1, _1, out _1);
	}

	public void _0024jHD(int _1, CharacterEquipType _1)
	{
		_0024Jjb._0024jHD(_1, _1);
	}

	public bool _0024JHD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		return _0024Jjb._0024JHD(_1, _1, _1, out _1);
	}

	public void _0024kHD(int _1, CharacterEquipType _1, int _1)
	{
		_0024Jjb._0024kHD(_1, _1, _1);
	}

	public Dictionary<int, int> _0024KHD(int _1, CharacterEquipType _1, int _1)
	{
		return _0024Jjb._0024KHD(_1, _1, _1);
	}

	public bool _0024lHD(int _1, CharacterEquipType _1, int _1, out int _1)
	{
		return _0024Jjb._0024lHD(_1, _1, _1, out _1);
	}

	public bool _0024eRD(int _1, bool _1, DateTime _1, out SelectCardCostTypeResult _1, out int _1)
	{
		return _0024Kjb._0024eRD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024ERD(int _1, IReadOnlyList<int> _1, out int _1)
	{
		return _0024Kjb._0024ERD(_1, _1, out _1);
	}

	public bool _0024fRD(int _1, out int _1)
	{
		return _0024Kjb._0024fRD(_1, out _1);
	}

	public SelectCardCostTypeResult _0024FRD(int _1, bool _1, DateTime _1)
	{
		return _0024Kjb._0024FRD(_1, _1, _1);
	}

	public bool _0024gRD(int _1)
	{
		return _0024Kjb._0024gRD(_1);
	}

	public void _0024GRD(int _1)
	{
		_0024Kjb._0024GRD(_1);
	}

	public DateTime _0024hRD(int _1)
	{
		return _0024Kjb._0024hRD(_1);
	}

	public DateTime _0024HRD(int _1)
	{
		return _0024Kjb._0024HRD(_1);
	}

	public bool _0024iRD(int _1)
	{
		return _0024Kjb._0024iRD(_1);
	}

	public CardPoolInfo _0024IRD(int _1)
	{
		return _0024Kjb._0024IRD(_1);
	}

	public bool _0024jRD(int _1, bool _1, int _1, int _1, out int _1)
	{
		return _0024Kjb._0024jRD(_1, _1, _1, _1, out _1);
	}

	public int _0024JRD(int _1)
	{
		return _0024Kjb._0024JRD(_1);
	}

	public int _0024kRD(int _1, int _1, int _1)
	{
		return _0024Kjb._0024kRD(_1, _1, _1);
	}

	public void _0024KRD(int _1)
	{
		_0024Kjb._0024KRD(_1);
	}

	public void _0024lRD(int _1, int _1, int _1)
	{
		_0024Kjb._0024lRD(_1, _1, _1);
	}

	public bool _0024LRD(int _1, out int _1)
	{
		return _0024Kjb._0024LRD(_1, out _1);
	}

	public bool _0024riD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024riD(_1, _1, out _1);
	}

	public bool _0024RiD(int _1, int _1, ref int _1, out int _1)
	{
		return _0024Jjb._0024RiD(_1, _1, ref _1, out _1);
	}

	public bool _0024siD(int _1, out int _1)
	{
		return _0024Jjb._0024siD(_1, out _1);
	}

	public bool _0024SiD(int _1, out int _1)
	{
		return _0024Jjb._0024SiD(_1, out _1);
	}

	public bool _0024tiD(int _1, long _1, int _1, out int _1)
	{
		return _0024Jjb._0024tiD(_1, _1, _1, out _1);
	}

	public bool _0024TiD(int _1, long _1, int _1, out int _1, out IStaticActor _1, out SoulItemInfo _1)
	{
		return _0024Jjb._0024TiD(_1, _1, _1, out _1, out _1, out _1);
	}

	public bool _0024uiD(int _1, long _1, int _1, out int _1)
	{
		return _0024Jjb._0024uiD(_1, _1, _1, out _1);
	}

	public bool _0024UiD(int _1, long _1, out int _1)
	{
		return _0024Jjb._0024UiD(_1, _1, out _1);
	}

	public bool _0024viD(int _1, long _1, out int _1)
	{
		return _0024Jjb._0024viD(_1, _1, out _1);
	}

	public int _0024ehD()
	{
		return _0024Jjb._0024ehD();
	}

	public bool _0024EhD(int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024Jjb._0024EhD(_1, _1, out _1);
	}

	public bool _0024fhD(int _1, int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024Jjb._0024fhD(_1, _1, _1, out _1);
	}

	public bool _0024FhD(int _1, InnerPowerBranch _1, out int _1)
	{
		return _0024Jjb._0024FhD(_1, _1, out _1);
	}

	public void _0024ghD(int _1, InnerPowerBranch _1, int _1, bool _1 = false)
	{
		_0024Jjb._0024ghD(_1, _1, _1, _1);
	}

	public Dictionary<int, int> _0024GhD(int _1, InnerPowerBranch _1, int _1, int _1)
	{
		return _0024Jjb._0024GhD(_1, _1, _1, _1);
	}

	public bool _0024LHD(int _1, out int _1, out int _1)
	{
		return _0024Jjb._0024LHD(_1, out _1, out _1);
	}

	public List<CharacterFastUpgradeInfo> _0024mHD(int _1)
	{
		return _0024Jjb._0024mHD(_1);
	}

	public bool _0024MHD(int _1, int _1, out CharacterFastUpgradeInfo _1)
	{
		return _0024Jjb._0024MHD(_1, _1, out _1);
	}

	public bool _0024nHD(int _1, int _1, out CharacterFastUpgradeInfo _1, out int _1)
	{
		return _0024Jjb._0024nHD(_1, _1, out _1, out _1);
	}

	public bool _0024NHD(int _1, int _1, CharacterFastUpgradeInfo _1 = null)
	{
		return _0024Jjb._0024NHD(_1, _1, _1);
	}

	public bool _0024oHD(CharacterFastUpgradeInfo _1, IStaticActor _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		return _0024Jjb._0024oHD(_1, _1, out _1, out _1);
	}

	public bool _0024hhD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024hhD(_1, _1, out _1);
	}

	public bool _0024HhD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024HhD(_1, _1, out _1);
	}

	public bool _0024ihD(int _1, int _1)
	{
		return _0024Jjb._0024ihD(_1, _1);
	}

	public bool _0024HiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024HiD(_1, _1, out _1);
	}

	public void _0024iiD(int _1, int _1)
	{
		_0024Jjb._0024iiD(_1, _1);
	}

	public IEnumerable<CharacterStargazingStepInfo> _0024IiD(int _1)
	{
		return _0024Jjb._0024IiD(_1);
	}

	public bool _0024jiD(int _1, out int _1)
	{
		return _0024Jjb._0024jiD(_1, out _1);
	}

	public void _0024JiD(int _1)
	{
		_0024Jjb._0024JiD(_1);
	}

	public bool _0024kiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024kiD(_1, _1, out _1);
	}

	public void _0024KiD(int _1, int _1)
	{
		_0024Jjb._0024KiD(_1, _1);
	}

	public bool _0024liD(int _1, out int _1)
	{
		return _0024Jjb._0024liD(_1, out _1);
	}

	public List<CharacterFetterInfo> _0024vhD()
	{
		return _0024Jjb._0024vhD();
	}

	public bool _0024LiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024LiD(_1, _1, out _1);
	}

	public bool _0024miD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024miD(_1, _1, out _1);
	}

	public bool _0024MiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024MiD(_1, _1, out _1);
	}

	public bool _0024niD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024niD(_1, _1, out _1);
	}

	public bool _0024zhD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024zhD(_1, _1, out _1);
	}

	public bool _0024ZhD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024ZhD(_1, _1, out _1);
	}

	public IEnumerable<CharacterInfo> _0024ChD()
	{
		return _0024Jjb._0024ChD();
	}

	public List<IStaticActor> _0024ShD(int _1)
	{
		return _0024Jjb._0024ShD(_1);
	}

	public bool _0024thD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024thD(_1, _1, out _1);
	}

	public bool _0024ThD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024ThD(_1, _1, out _1);
	}

	public HashSet<int> _0024uhD(int _1)
	{
		return _0024Jjb._0024uhD(_1);
	}

	public bool _0024MhD(int _1)
	{
		return _0024Jjb._0024MhD(_1);
	}

	public bool _0024nhD(int _1)
	{
		return _0024Jjb._0024nhD(_1);
	}

	public bool _0024NhD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024NhD(_1, _1, out _1);
	}

	public void _0024ohD(int _1, out int _1, out int _1)
	{
		_0024Jjb._0024ohD(_1, out _1, out _1);
	}

	public int _0024mRD(int _1)
	{
		return _0024Jjb._0024NiD(_1);
	}

	public int _0024MRD(int _1)
	{
		return _0024Jjb._0024oiD(_1);
	}

	public IStaticActorPool _0024OhD(int _1, int _1, BattleType _1 = BattleType.BattleType_None)
	{
		return _0024Jjb._0024OhD(_1, _1, _1);
	}

	public bool _0024phD(int _1)
	{
		return _0024Jjb._0024phD(_1);
	}

	public int _0024PhD(int _1)
	{
		return _0024Jjb._0024PhD(_1);
	}

	public int _0024qhD()
	{
		return _0024Jjb._0024qhD();
	}

	public int _0024QhD()
	{
		return _0024Jjb._0024QhD();
	}

	public int _0024rhD()
	{
		return _0024Jjb._0024rhD();
	}

	public int _0024RhD()
	{
		return _0024Jjb._0024RhD();
	}

	public int _0024shD()
	{
		return _0024Jjb._0024shD();
	}

	public CharacterFetterInfo _0024UhD(int _1)
	{
		return _0024Jjb._0024UhD(_1);
	}

	public bool _0024bHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return _0024Jjb._0024bHD(_1, _1, _1, out _1);
	}

	public bool _0024BHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, out int _1)
	{
		return _0024Jjb._0024BHD(_1, _1, _1, out _1);
	}

	public bool _0024cHD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024cHD(_1, _1, out _1);
	}

	public void _0024CHD(int _1, int _1, List<int> _1, bool _1)
	{
		_0024Jjb._0024CHD(_1, _1, _1, _1);
	}

	public void _0024dHD(int _1, int _1)
	{
		_0024Jjb._0024dHD(_1, _1);
	}

	public bool _0024DHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1, out int _1)
	{
		return _0024Jjb._0024DHD(_1, _1, _1, _1, out _1);
	}

	public void _0024eHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		_0024Jjb._0024eHD(_1, _1, _1, _1);
	}

	public List<ItemInfo> _0024EHD(int _1, DivineWeaponEnhanceGroupType _1, int _1, int _1)
	{
		return _0024Jjb._0024EHD(_1, _1, _1, _1);
	}

	public bool _0024MCD(long _1, List<long> _1, List<BagItem> _1)
	{
		return _0024ljb._0024MCD(_1, _1, _1);
	}

	public bool _0024wCD(List<long> _1, out int _1)
	{
		return _0024ljb._0024wCD(_1, out _1);
	}

	public bool _0024WCD(List<long> _1, out int _1)
	{
		return _0024ljb._0024WCD(_1, out _1);
	}

	public bool _0024zCD(long _1)
	{
		return _0024ljb._0024zCD(_1);
	}

	public int _0024ZCD(long _1)
	{
		return _0024ljb._0024ZCD(_1);
	}

	public int _0024XcD(long _1)
	{
		return _0024ljb._0024XcD(_1);
	}

	public bool _0024gCD(IEnumerable<long> _1, bool _1)
	{
		return _0024ljb._0024gCD(_1, _1);
	}

	public bool _0024GCD(IEnumerable<long> _1, bool _1, out int _1)
	{
		return _0024ljb._0024GCD(_1, _1, out _1);
	}

	public bool _0024adD(Rarity _1, int _1, out int _1)
	{
		return _0024ljb._0024adD(_1, _1, out _1);
	}

	public void _0024AdD(Rarity _1, int _1)
	{
		_0024ljb._0024AdD(_1, _1);
	}

	public int _0024vCD(List<long> _1)
	{
		return _0024ljb._0024vCD(_1);
	}

	public int _0024TCD(List<long> _1)
	{
		return _0024ljb._0024TCD(_1);
	}

	public int _0024uCD(List<BagItem> _1)
	{
		return _0024ljb._0024uCD(_1);
	}

	public T _0024KcD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024ljb._0024KcD<T>(_1, _1);
	}

	public T _0024lcD<T>(long _1) where T : BagItem
	{
		return _0024ljb._0024lcD<T>(_1);
	}

	public IEnumerable<T> _0024LcD<T>(ItemType _1) where T : BagItem
	{
		return _0024ljb._0024LcD<T>(_1);
	}

	public IEnumerable<T> _0024mcD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024ljb._0024mcD<T>(_1, _1);
	}

	public IEnumerable<T> _0024McD<T>() where T : BagItem
	{
		return _0024ljb._0024McD<T>();
	}

	public IEnumerable<T> _0024ncD<T>(ItemFunType _1) where T : BagItem
	{
		return _0024ljb._0024ncD<T>(_1);
	}

	public bool _0024ucD(IEnumerable<ItemInfo> _1)
	{
		return _0024ljb._0024ucD(_1);
	}

	public bool _0024UcD(ItemInfo _1)
	{
		return _0024ljb._0024UcD(_1);
	}

	public T _0024vcD<T>(ItemType _1, int _1) where T : BagItem
	{
		return _0024ljb._0024vcD<T>(_1, _1);
	}

	public IEnumerable<T> _0024VcD<T>() where T : BagItem
	{
		return _0024ljb._0024VcD<T>();
	}

	public bool _0024nCD(SoulItemInfo _1, out int _1)
	{
		return _0024ljb._0024nCD(_1, out _1);
	}

	public int _0024NCD(SoulItemInfo _1, int _1, bool _1 = false)
	{
		return _0024ljb._0024NCD(_1, _1, _1);
	}

	public bool _0024ZcD(List<int> _1, out List<BagItem> _1, out long _1, out int _1)
	{
		return _0024ljb._0024ZcD(_1, out _1, out _1, out _1);
	}

	public bool _0024tcD()
	{
		return _0024ljb._0024tcD();
	}

	public void _0024OcD(long _1, GameFunctionType _1, string _1 = null)
	{
		_0024ljb._0024OcD(_1, _1, _1);
	}

	public void _0024qcD(ItemInfo _1, GameFunctionType _1, string _1 = null)
	{
		_0024ljb._0024qcD(_1, _1, _1);
	}

	public void _0024pcD(BagItem _1, GameFunctionType _1, string _1 = null, Dictionary<string, object> _1 = null)
	{
		_0024ljb._0024pcD(_1, _1, _1, _1);
	}

	public bool _0024sCD(long _1, int _1, out int _1)
	{
		return _0024ljb._0024sCD(_1, _1, out _1);
	}

	public bool _0024SCD(long _1, out int _1)
	{
		return _0024ljb._0024SCD(_1, out _1);
	}

	public bool _0024tCD(List<long> _1, int _1, out int _1)
	{
		return _0024ljb._0024tCD(_1, _1, out _1);
	}

	public IEnumerable<SoulRemakeWaitSelectItemInfo> _0024rCD()
	{
		return _0024ljb._0024rCD();
	}

	public void _0024RCD()
	{
		_0024ljb._0024RCD();
	}

	public void _0024oCD(List<SoulRemakeWaitSelectItemInfo> _1)
	{
		_0024ljb._0024oCD(_1);
	}

	public bool _0024OCD(long _1, out int _1)
	{
		return _0024ljb._0024OCD(_1, out _1);
	}

	public int _0024pCD()
	{
		return _0024ljb._0024pCD();
	}

	public void _0024PCD(int _1)
	{
		_0024ljb._0024PCD(_1);
	}

	public void _0024qCD(long _1, int _1)
	{
		_0024ljb._0024qCD(_1, _1);
	}

	public void _0024QCD(long _1)
	{
		_0024ljb._0024QCD(_1);
	}

	public bool _0024hCD(ItemType _1, int _1, int _1)
	{
		return _0024ljb._0024hCD(_1, _1, _1);
	}

	public bool _0024HCD(ItemType _1, int _1, int _1, out int _1, out int _1)
	{
		return _0024ljb._0024HCD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024bdD(long _1, bool _1, out int _1)
	{
		return _0024ljb._0024bdD(_1, _1, out _1);
	}

	public bool _0024BdD(IEnumerable<long> _1, bool _1)
	{
		return _0024ljb._0024BdD(_1, _1);
	}

	public bool _0024CdD(IEnumerable<long> _1, bool _1, out int _1)
	{
		return _0024ljb._0024CdD(_1, _1, out _1);
	}

	public int _0024iCD(ItemType _1, int _1)
	{
		return _0024ljb._0024iCD(_1, _1);
	}

	public bool _0024ICD(int _1, out int _1)
	{
		return _0024ljb._0024ICD(_1, out _1);
	}

	public void _0024jCD(int _1)
	{
		_0024ljb._0024jCD(_1);
	}

	public bool _0024JCD(int _1, int _1, out int _1)
	{
		return _0024ljb._0024JCD(_1, _1, out _1);
	}

	public void _0024kCD(int _1, DateTime _1, int _1)
	{
		_0024ljb._0024kCD(_1, _1, _1);
	}

	public int _0024KCD()
	{
		return _0024ljb._0024KCD();
	}

	public DateTime _0024lCD(int _1)
	{
		return _0024ljb._0024lCD(_1);
	}

	public IEnumerable<KeyValuePair<int, DateTime>> _0024LCD()
	{
		return _0024ljb._0024LCD();
	}

	public int _0024ddD(SoulItemInfo _1, int _1)
	{
		return _0024ljb._0024ddD(_1, _1);
	}

	public bool _0024aCD(int _1, bool _1, out int _1)
	{
		return _0024ljb._0024aCD(_1, _1, out _1);
	}

	public void _0024NdD(out List<BagItem> _1, out List<ItemInfo> _1)
	{
		_0024ljb._0024NdD(out _1, out _1);
	}

	public List<ItemInfo> _0024DdD(int _1, int _1, bool _1, out int _1)
	{
		return _0024ljb._0024DdD(_1, _1, _1, out _1);
	}

	public bool _0024edD(List<long> _1, List<int> _1, bool _1, out int _1, out List<ItemInfo> _1, out int _1)
	{
		return _0024ljb._0024edD(_1, _1, _1, out _1, out _1, out _1);
	}

	public List<SoulItemInfo> _0024odD(int _1, List<PropertiesId> _1, bool _1, bool _1 = false)
	{
		return _0024ljb._0024odD(_1, _1, _1, _1);
	}

	public bool _0024ACD(int _1, int _1, out int _1)
	{
		return _0024ljb._0024ACD(_1, _1, out _1);
	}

	public bool _0024nRD(Mail _1, out int _1)
	{
		return _0024Ljb._0024nRD(_1, out _1);
	}

	public List<Mail> _0024NRD()
	{
		return _0024Ljb._0024NRD();
	}

	public Mail _0024oRD(ulong _1)
	{
		return _0024Ljb._0024oRD(_1);
	}

	public bool _0024ORD(ulong _1, out int _1)
	{
		return _0024Ljb._0024ORD(_1, out _1);
	}

	public bool _0024pRD(ulong _1, out int _1, bool _1 = true)
	{
		return _0024Ljb._0024pRD(_1, out _1, _1);
	}

	public void _0024PRD(ulong _1)
	{
		_0024Ljb._0024PRD(_1);
	}

	public bool _0024qRD(out int _1)
	{
		return _0024Ljb._0024qRD(out _1);
	}

	public bool _0024HID(ChatChannelType _1, out int _1)
	{
		return _0024mjb._0024HID(_1, out _1);
	}

	public void _0024iID(ChatChannelType _1, string _1 = null, string _1 = null)
	{
		_0024mjb._0024iID(_1, _1, _1);
	}

	public DateTime _0024IID()
	{
		return _0024mjb._0024IID();
	}

	public string _0024jID()
	{
		return _0024mjb._0024jID();
	}

	public bool _0024JID()
	{
		return _0024mjb._0024JID();
	}

	public bool _0024kID()
	{
		return _0024mjb._0024kID();
	}

	public void _0024KID(int _1, DateTime _1, string _1 = "")
	{
		_0024mjb._0024KID(_1, _1, _1);
	}

	public void _0024lID()
	{
		_0024mjb._0024lID();
	}

	public string _0024LID()
	{
		return _0024mjb._0024LID();
	}

	public void _0024mID(string _1, int _1, string _1)
	{
		_0024mjb._0024mID(_1, _1, _1);
	}

	public List<string> _0024MID()
	{
		return _0024mjb._0024MID();
	}

	public void _0024nID(string _1)
	{
		_0024mjb._0024nID(_1);
	}

	public bool _0024Asd(string _1)
	{
		return _0024Mjb._0024Asd(_1);
	}

	public uint _0024rOD()
	{
		return _0024Mjb._0024rOD();
	}

	public uint _0024ROD(uint _1)
	{
		return _0024Mjb._0024ROD(_1);
	}

	public void _0024sOD(string _1)
	{
		_0024Mjb._0024sOD(_1);
	}

	public BusinessCardInfoSet _0024SOD()
	{
		return _0024Mjb._0024SOD();
	}

	public void _0024OOD(string _1)
	{
		_0024Mjb._0024OOD(_1);
	}

	public bool _0024pOD(string _1, out int _1)
	{
		return _0024Mjb._0024pOD(_1, out _1);
	}

	public bool _0024POD(string _1)
	{
		return _0024Mjb._0024POD(_1);
	}

	public bool _0024qOD(string _1)
	{
		return _0024Mjb._0024qOD(_1);
	}

	public bool _0024QOD(string _1, out int _1)
	{
		return _0024Mjb._0024QOD(_1, out _1);
	}

	public bool _0024tOD(Dictionary<BusinessCardDisPlayCharacterSite, int> _1, out int _1)
	{
		return _0024Mjb._0024tOD(_1, out _1);
	}

	public bool _0024TOD(string _1, out int _1)
	{
		return _0024Mjb._0024TOD(_1, out _1);
	}

	public void _0024uOD(string _1)
	{
		_0024Mjb._0024uOD(_1);
	}

	public void _0024Jsd(int _1)
	{
		_0024Mjb._0024Jsd(_1);
	}

	public bool _0024UOD(string _1, out int _1)
	{
		return _0024Mjb._0024UOD(_1, out _1);
	}

	public bool _0024vOD(string _1)
	{
		return _0024Mjb._0024vOD(_1);
	}

	public void _0024VOD(string _1)
	{
		_0024Mjb._0024VOD(_1);
	}

	public bool _0024wOD(out int _1)
	{
		return _0024Mjb._0024wOD(out _1);
	}

	public bool _0024xOD(CoupletsScrollType _1, int _1, int _1, out int _1)
	{
		return _0024Mjb._0024xOD(_1, _1, _1, out _1);
	}

	public bool _0024XOD(out int _1)
	{
		return _0024Mjb._0024XOD(out _1);
	}

	public bool _0024yOD(int _1, out int _1)
	{
		return _0024Mjb._0024yOD(_1, out _1);
	}

	public bool _0024YOD(out int _1)
	{
		return _0024Mjb._0024YOD(out _1);
	}

	public bool _0024zOD(string _1, int _1, out int _1)
	{
		return _0024Mjb._0024zOD(_1, _1, out _1);
	}

	public CoupletsInfo _0024ZOD()
	{
		return _0024Mjb._0024ZOD();
	}

	public IEnumerable<int> _0024apD()
	{
		return _0024Mjb._0024apD();
	}

	public IEnumerable<KeyValuePair<int, int>> _0024ApD()
	{
		return _0024Mjb._0024ApD();
	}

	public int _0024bpD()
	{
		return _0024Mjb._0024bpD();
	}

	public IEnumerable<ReceiveWordInfo> _0024BpD()
	{
		return _0024Mjb._0024BpD();
	}

	public IEnumerable<int> _0024cpD()
	{
		return _0024Mjb._0024cpD();
	}

	public IEnumerable<string> _0024CpD()
	{
		return _0024Mjb._0024CpD();
	}

	public bool _0024dpD(string _1)
	{
		return _0024Mjb._0024dpD(_1);
	}

	public int _0024DpD()
	{
		return _0024Mjb._0024DpD();
	}

	public void _0024epD(int _1)
	{
		_0024Mjb._0024epD(_1);
	}

	public void _0024EpD(List<ReceiveWordInfo> _1)
	{
		_0024Mjb._0024EpD(_1);
	}

	public void _0024fpD(int _1, List<ReceiveWordInfo> _1)
	{
		_0024Mjb._0024fpD(_1, _1);
	}

	public int _0024FpD()
	{
		return _0024Mjb._0024FpD();
	}

	public List<int> _0024gpD()
	{
		return _0024Mjb._0024gpD();
	}

	public bool _0024GpD(List<int> _1, out int _1)
	{
		return _0024Mjb._0024GpD(_1, out _1);
	}

	public bool _0024hpD(string _1, int _1, out int _1)
	{
		return _0024Mjb._0024hpD(_1, _1, out _1);
	}

	public bool _0024HpD(string _1, int _1, out int _1)
	{
		return _0024Mjb._0024HpD(_1, _1, out _1);
	}

	public long _0024ipD(long _1)
	{
		return _0024Mjb._0024ipD(_1);
	}

	public int _0024IpD()
	{
		return _0024Mjb._0024IpD();
	}

	public int _0024fKD()
	{
		return _0024njb._0024fKD();
	}

	public int _0024EKD()
	{
		return _0024njb._0024EKD();
	}

	public IEnumerable<ILBProcessingDelegateMissionBase> _0024gKD()
	{
		return _0024njb._0024gKD();
	}

	public ILBProcessingDelegateMissionBase _0024GKD(int _1)
	{
		return _0024njb._0024GKD(_1);
	}

	public int _0024clD()
	{
		return _0024njb._0024clD();
	}

	public IEnumerable<PendingDelegateMissionInfo> _0024ClD()
	{
		return _0024njb._0024ClD();
	}

	public PendingDelegateMissionInfo _0024hKD(int _1)
	{
		return _0024njb._0024hKD(_1);
	}

	public bool _0024MKD(int _1, bool _1, List<int> _1, out bool _1, out int _1)
	{
		return _0024njb._0024MKD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024QKD(int _1, out int _1)
	{
		return _0024njb._0024QKD(_1, out _1);
	}

	public bool _0024nKD(int _1, out int _1)
	{
		return _0024njb._0024nKD(_1, out _1);
	}

	public List<int> _0024NKD(int _1)
	{
		return _0024njb._0024NKD(_1);
	}

	public bool _0024oKD(int _1, out int _1)
	{
		return _0024njb._0024oKD(_1, out _1);
	}

	public bool _0024OKD(int _1, out int _1)
	{
		return _0024njb._0024OKD(_1, out _1);
	}

	public bool _0024mKD(int _1)
	{
		return _0024njb._0024mKD(_1);
	}

	public bool _0024KKD(int _1)
	{
		return _0024njb._0024KKD(_1);
	}

	public bool _0024FWB(int _1, out int _1)
	{
		return _0024njb._0024zKD(_1, out _1);
	}

	public void _0024lKD(int _1)
	{
		_0024njb._0024lKD(_1);
	}

	public bool _0024pKD(List<DelegateAcceptCondInfo> _1, List<int> _1)
	{
		return _0024njb._0024pKD(_1, _1);
	}

	public List<WaitCooperateDelegateMissionInfo> _0024PKD()
	{
		return _0024njb._0024PKD();
	}

	public WaitCooperateDelegateMissionInfo _0024qKD(int _1)
	{
		return _0024njb._0024qKD(_1);
	}

	public bool _0024rKD(int _1, out int _1)
	{
		return _0024njb._0024rKD(_1, out _1);
	}

	public void _0024RKD(int _1)
	{
		_0024njb._0024RKD(_1);
	}

	public bool _0024sKD(string _1, int _1, out int _1)
	{
		return _0024njb._0024sKD(_1, _1, out _1);
	}

	public bool _0024SKD(int _1, out int _1)
	{
		return _0024njb._0024SKD(_1, out _1);
	}

	public void _0024tKD(int _1, ulong _1)
	{
		_0024njb._0024tKD(_1, _1);
	}

	public bool _0024TKD(int _1, out int _1)
	{
		return _0024njb._0024TKD(_1, out _1);
	}

	public void _0024uKD(int _1, ulong _1)
	{
		_0024njb._0024uKD(_1, _1);
	}

	public bool _0024UKD(int _1, out int _1)
	{
		return _0024njb._0024UKD(_1, out _1);
	}

	public bool _0024vKD(int _1)
	{
		return _0024njb._0024vKD(_1);
	}

	public int _0024VKD()
	{
		return _0024njb._0024VKD();
	}

	public int _0024wKD()
	{
		return _0024njb._0024wKD();
	}

	public bool _0024alD(int _1, int _1, out int _1)
	{
		return _0024njb._0024alD(_1, _1, out _1);
	}

	public int _0024AlD(ConfigDataDelegateMissionInfo _1, List<int> _1)
	{
		return _0024njb._0024AlD(_1, _1);
	}

	public bool _0024JKD(int _1)
	{
		return _0024njb._0024JKD(_1);
	}

	public List<int> _0024kKD(int _1)
	{
		return _0024njb._0024kKD(_1);
	}

	public int _0024QRD(DistrictType _1)
	{
		return _0024Njb._0024QRD(_1);
	}

	public PrestigeLevel _0024rRD(DistrictType _1)
	{
		return _0024Njb._0024rRD(_1);
	}

	public bool _0024RRD(DistrictType _1)
	{
		return _0024Njb._0024RRD(_1);
	}

	public IEnumerable<DistrictPrestigeInfo> _0024sRD()
	{
		return _0024Njb._0024sRD();
	}

	public DateTime _0024bnD()
	{
		return _0024ojb._0024bnD();
	}

	public int _0024BnD()
	{
		return _0024ojb._0024BnD();
	}

	public bool _0024cnD()
	{
		return _0024ojb._0024cnD();
	}

	public bool _0024MBD(out int _1)
	{
		return _0024pjb._0024MBD(out _1);
	}

	public ArenaPlayerInfo _0024KBD()
	{
		return _0024pjb._0024KBD();
	}

	public ArenaBattleInfo _0024RBD()
	{
		return _0024pjb._0024RBD();
	}

	public ArenaBattleInfo _0024GBD()
	{
		return _0024pjb._0024GBD();
	}

	public bool _0024sBD()
	{
		return _0024pjb._0024sBD();
	}

	public bool _0024lBD(out int _1)
	{
		return _0024pjb._0024lBD(out _1);
	}

	public int _0024LBD()
	{
		return _0024pjb._0024LBD();
	}

	public void _0024mBD(int _1)
	{
		_0024pjb._0024mBD(_1);
	}

	public bool _0024CBD(ArenaDefensiveInfo _1, out int _1)
	{
		return _0024pjb._0024CBD(_1, out _1);
	}

	public List<ArenaBattleReportInfo> _0024dBD()
	{
		return _0024pjb._0024dBD();
	}

	public int _0024DBD()
	{
		return _0024pjb._0024DBD();
	}

	public DateTime _0024eBD()
	{
		return _0024pjb._0024eBD();
	}

	public void _0024NBD(ArenaDefensiveInfo _1)
	{
		_0024pjb._0024NBD(_1);
	}

	public void _0024FBD(int _1)
	{
		_0024pjb._0024FBD(_1);
	}

	public int _0024oBD()
	{
		return _0024pjb._0024oBD();
	}

	public int _0024SBD()
	{
		return _0024pjb._0024SBD();
	}

	public int _0024tBD()
	{
		return _0024pjb._0024tBD();
	}

	public bool _0024TBD(out int _1)
	{
		return _0024pjb._0024TBD(out _1);
	}

	public ConfigDataArenaTicketPriceInfo _0024vBD()
	{
		return _0024pjb._0024vBD();
	}

	public bool _0024HBD()
	{
		return _0024pjb._0024HBD();
	}

	public void _0024VBD(int _1, int _1, List<int> _1)
	{
		_0024pjb._0024VBD(_1, _1, _1);
	}

	public void _0024wBD()
	{
		_0024pjb._0024wBD();
	}

	public ArenaDefensiveInfo _0024UBD()
	{
		return _0024pjb._0024UBD();
	}

	public void _0024iBD(int _1)
	{
		_0024pjb._0024iBD(_1);
	}

	public void _0024xBD(int _1)
	{
		_0024pjb._0024xBD(_1);
	}

	public void _0024XBD(int _1)
	{
		_0024pjb._0024XBD(_1);
	}

	public int _0024OBD()
	{
		return _0024pjb._0024OBD();
	}

	public bool _0024pBD(ulong _1, out int _1)
	{
		return _0024pjb._0024pBD(_1, out _1);
	}

	public void _0024PBD(ulong _1)
	{
		_0024pjb._0024PBD(_1);
	}

	public int _0024WBD()
	{
		return _0024pjb._0024WBD();
	}

	public void _0024bcD(ArenaBattleReportInfo _1, int _1, ushort _1)
	{
		_0024pjb._0024bcD(_1, _1, _1);
	}

	public ArenaBattleReportInfo _0024IBD(ulong _1)
	{
		return _0024pjb._0024IBD(_1);
	}

	public bool _0024BcD(ulong _1, out int _1)
	{
		return _0024pjb._0024BcD(_1, out _1);
	}

	public void _0024ccD(ulong _1)
	{
		_0024pjb._0024ccD(_1);
	}

	public DateTime _0024JBD()
	{
		return _0024pjb._0024JBD();
	}

	public DateTime _0024EBD()
	{
		return _0024pjb._0024EBD();
	}

	public bool _0024jBD()
	{
		return _0024pjb._0024jBD();
	}

	public bool _0024SRD(bool _1, SystemPushType _1, out int _1)
	{
		return _0024qjb._0024SRD(_1, _1, out _1);
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024tRD()
	{
		return _0024Qjb._0024tRD();
	}

	public IEnumerable<ILBGamePlayerProcessingMissionBase> _0024TRD(MissionType _1)
	{
		return _0024Qjb._0024TRD(_1);
	}

	public IEnumerable<int> _0024uRD()
	{
		return _0024Qjb._0024uRD();
	}

	public ILBGamePlayerProcessingMissionBase _0024URD(int _1)
	{
		return _0024Qjb._0024URD(_1);
	}

	public void _0024vRD(IEnumerable<GlobalMissionInfo> _1)
	{
		_0024Qjb._0024vRD(_1);
	}

	public DateTime _0024VRD()
	{
		return _0024Qjb._0024VRD();
	}

	public bool _0024wRD()
	{
		return _0024Qjb._0024wRD();
	}

	public bool _0024WRD(int _1, bool _1, out int _1)
	{
		return _0024Qjb._0024WRD(_1, _1, out _1);
	}

	public bool _0024xRD(out int _1)
	{
		return _0024Qjb._0024xRD(out _1);
	}

	public bool _0024XRD(int _1, out int _1)
	{
		return _0024Qjb._0024XRD(_1, out _1);
	}

	public GameFunctionType _0024Qtd(MissionType _1)
	{
		return _0024Qjb._0024Qtd(_1);
	}

	public bool _0024yRD(int _1, out int _1)
	{
		return _0024Qjb._0024yRD(_1, out _1);
	}

	public void _0024YRD(int _1)
	{
		_0024Qjb._0024YRD(_1);
	}

	public virtual int _0024BAD()
	{
		throw new NotImplementedException("GetFriendNums");
	}

	public int _0024zRD(PrestigeLevel _1)
	{
		int num = 0;
		foreach (DistrictPrestigeInfo item in _0024Njb._0024sRD())
		{
			if (_0024Njb._0024rRD(item.m_districtType) >= _1)
			{
				num++;
			}
		}
		return num;
	}

	public bool _0024ZRD(int _1)
	{
		return _0024Qjb._0024ZRD(_1);
	}

	public bool _0024asD(int _1)
	{
		return _0024Qjb._0024asD(_1);
	}

	public bool _0024AsD(int _1)
	{
		return _0024Qjb._0024URD(_1)?._0024hBe() ?? false;
	}

	public bool _0024bsD(int _1, out int _1)
	{
		return _0024Qjb._0024jbe(_1, out _1);
	}

	public bool _0024BsD(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo != null)
		{
			return _0024ljb._0024ycD(configDataItemInfo.ItemType, _1, _1);
		}
		return false;
	}

	public int _0024csD(Rarity _1, int _1)
	{
		int num = 0;
		foreach (SoulItemInfo item in _0024ljb._0024McD<SoulItemInfo>())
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

	public IEnumerable<BagItem> _0024CsD(Predicate<BagItem> _1)
	{
		IEnumerable<BagItem> enumerable = _0024ljb._0024McD<BagItem>();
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

	public int _0024dsD(int _1)
	{
		return (from keyValuePair in _0024ljb._0024LCD()
			select ConfigDataLoader.Instance.GetConfigDataItemInfo(keyValuePair.Key)).Count((ConfigDataItemInfo configDataItemInfo) => configDataItemInfo.Rarity == (Rarity)_1);
	}

	public IEnumerable<WayPointChapterInfo> _0024DsD(Predicate<WayPointChapterInfo> _1)
	{
		IEnumerable<WayPointChapterInfo> enumerable = _0024Ijb._0024CJe();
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

	public int _0024esD(int _1)
	{
		return _0024kjb._0024fEe(_1);
	}

	public int _0024EsD()
	{
		return _0024Hjb._0024DED().Count();
	}

	public int _0024fsD()
	{
		return _0024Hjb._0024EED().Count();
	}

	public IEnumerable<IStaticActor> _0024FsD(Predicate<IStaticActor> _1)
	{
		IEnumerable<IStaticActor> enumerable = _0024Jjb._0024AhD();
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

	public int _0024gsD()
	{
		return _0024Pjb._0024gsD();
	}

	public int _0024GsD()
	{
		return _0024Pjb._0024GsD();
	}

	public bool _0024hsD(int _1, out int _1)
	{
		return _0024Pjb._0024hsD(_1, out _1);
	}

	public void _0024HsD()
	{
		_0024Pjb._0024HsD();
	}

	public void _0024isD()
	{
		_0024Pjb._0024isD();
	}

	public bool _0024IsD()
	{
		return _0024Pjb._0024IsD();
	}

	public void _0024jsD(int _1)
	{
		_0024Pjb._0024jsD(_1);
	}

	public int _0024JsD()
	{
		return _0024Pjb._0024JsD();
	}

	public int _0024ksD()
	{
		return _0024Pjb._0024ksD();
	}

	public void _0024KsD(int _1)
	{
		_0024Pjb._0024KsD(_1);
	}

	public int _0024lsD()
	{
		return _0024Pjb._0024lsD();
	}

	public int _0024LsD()
	{
		return _0024Pjb._0024LsD();
	}

	public int _0024msD()
	{
		return _0024Pjb._0024msD();
	}

	public bool _0024MsD(ulong _1)
	{
		return _0024Pjb._0024MsD(_1);
	}

	public ConfigDataPeakArenaProtectStarActivityInfo _0024nsD()
	{
		return _0024Pjb._0024nsD();
	}

	public void _0024NsD(PeakArenaBattleDataInfo _1)
	{
		_0024Pjb._0024NsD(_1);
	}

	public bool _0024osD(int _1, int _1, out int _1)
	{
		return _0024Pjb._0024osD(_1, _1, out _1);
	}

	public bool _0024OsD(List<int> _1, out int _1)
	{
		return _0024Pjb._0024OsD(_1, out _1);
	}

	public IEnumerable<PeakArenaPlayerSeasonInfo> _0024psD()
	{
		return _0024Pjb._0024psD();
	}

	public PeakArenaPlayerSeasonInfo _0024PsD(int _1)
	{
		return _0024Pjb._0024PsD(_1);
	}

	public IEnumerable<PeakArenaCharacterTotalInfo> _0024qsD()
	{
		return _0024Pjb._0024qsD();
	}

	public PeakArenaCharacterTotalInfo _0024QsD(int _1)
	{
		return _0024Pjb._0024QsD(_1);
	}

	public PeakArenaAchieveInfo _0024rsD()
	{
		return _0024Pjb._0024rsD();
	}

	public int _0024RsD(int _1)
	{
		return _0024kjb._0024FEe(_1);
	}

	public int _0024ssD()
	{
		return _0024kjb._0024gEe();
	}

	public int _0024SsD()
	{
		return _0024NJb._0024DHe();
	}

	public int _0024tsD(int _1, int _1)
	{
		ICliqueChallenge cliqueChallenge = _0024mJb._0024wjD();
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

	public int _0024TsD(MissionType _1)
	{
		int num = (from num2 in _0024Qjb._0024uRD()
			select ConfigDataLoader.Instance.GetConfigDataMissionInfo(num2) into configDataMissionInfo
			where configDataMissionInfo != null
			select configDataMissionInfo).Count((ConfigDataMissionInfo configDataMissionInfo) => configDataMissionInfo.MissionType == _1);
		IEnumerable<ILBGamePlayerProcessingMissionBase> source = _0024Qjb._0024TRD(_1);
		return num + source.Count((ILBGamePlayerProcessingMissionBase iLBGamePlayerProcessingMissionBase) => iLBGamePlayerProcessingMissionBase._0024hBe());
	}

	public bool _0024usD(SecretsCopyType _1, int _1)
	{
		switch (_1)
		{
		case SecretsCopyType.SecretsCopyType_CreateLife:
			foreach (KeyValuePair<int, ConfigDataCreateLifeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCreateLifeLevelInfo())
			{
				ConfigDataCreateLifeLevelInfo value2 = item.Value;
				if (value2.MonsterLevel == _1 && !_0024Tjb._0024hSD(SecretsCopyType.SecretsCopyType_CreateLife, value2.ID))
				{
					return false;
				}
			}
			break;
		case SecretsCopyType.SecretsCopyType_SpiritLight:
			foreach (KeyValuePair<int, ConfigDataSpiritLightLevelInfo> item2 in ConfigDataLoader.Instance.GetAllConfigDataSpiritLightLevelInfo())
			{
				ConfigDataSpiritLightLevelInfo value = item2.Value;
				if (value.MonsterLevel == _1 && !_0024Tjb._0024hSD(SecretsCopyType.SecretsCopyType_SpiritLight, value.ID))
				{
					return false;
				}
			}
			break;
		}
		return true;
	}

	public int _0024UsD()
	{
		return Enumerable.Count(_0024Ojb._0024ofd());
	}

	public bool _0024vsD(int _1)
	{
		return _0024Qjb._0024vsD(_1);
	}

	public bool _0024VsD(ILBGamePlayerProcessingMissionBase _1)
	{
		return _0024Qjb._0024VsD(_1);
	}

	public int _0024wsD(int _1)
	{
		return _0024Qjb._0024wsD(_1);
	}

	public NoviceStageStatus _0024WsD(int _1, int _1)
	{
		return _0024Qjb._0024WsD(_1, _1);
	}

	public List<ILBGamePlayerProcessingMissionBase> _0024xsD(int _1)
	{
		return _0024Qjb._0024xsD(_1);
	}

	public List<int> _0024XsD(int _1)
	{
		return _0024Qjb._0024XsD(_1);
	}

	public DateTime _0024ysD()
	{
		return _0024Qjb._0024ysD();
	}

	public bool _0024YsD()
	{
		return _0024Qjb._0024YsD();
	}

	public int _0024zsD()
	{
		return _0024Qjb._0024zsD();
	}

	public bool _0024ZsD(int _1, int _1, out int _1)
	{
		return _0024Qjb._0024ZsD(_1, _1, out _1);
	}

	public int _0024aSD()
	{
		return _0024Qjb._0024aSD();
	}

	public int _0024ASD()
	{
		return _0024Qjb._0024ASD();
	}

	public int _0024bSD(int _1)
	{
		return _0024Qjb._0024bSD(_1);
	}

	public DateTime _0024BSD()
	{
		return _0024Qjb._0024BSD();
	}

	public bool _0024cSD(int _1, out ILBGamePlayerProcessingMissionBase _1, out int _1, bool _1 = true, bool _1 = false)
	{
		return _0024Qjb._0024cSD(_1, out _1, out _1, _1, _1);
	}

	public long _0024wkD(StatisticalDataType _1)
	{
		return _0024rjb._0024wkD(_1);
	}

	public long _0024WkD(StatisticalDataType _1, int _1)
	{
		return _0024rjb._0024WkD(_1, _1);
	}

	public void _0024xkD(StatisticalDataType _1, long _1)
	{
		_0024rjb._0024xkD(_1, _1);
	}

	public void _0024XkD(StatisticalDataType _1, int _1, long _1)
	{
		_0024rjb._0024XkD(_1, _1, _1);
	}

	public void _0024dKD(StatisticalDataType _1)
	{
		_0024rjb._0024dKD(_1);
	}

	public void _0024DKD(StatisticalDataType _1)
	{
		_0024rjb._0024DKD(_1);
	}

	public long _0024ykD(StatisticalDataType _1)
	{
		return _0024rjb._0024ykD(_1);
	}

	public long _0024YkD(StatisticalDataType _1, int _1)
	{
		return _0024rjb._0024YkD(_1, _1);
	}

	public long _0024zkD(int _1, CharStatisticalDataType _1)
	{
		return _0024rjb._0024zkD(_1, _1);
	}

	public long _0024ZkD(int _1, CharStatisticalDataType _1, int _1)
	{
		return _0024rjb._0024ZkD(_1, _1, _1);
	}

	public void _0024aKD(int _1, CharStatisticalDataType _1, long _1)
	{
		_0024rjb._0024aKD(_1, _1, _1);
	}

	public void _0024AKD(int _1, CharStatisticalDataType _1, int _1, long _1)
	{
		_0024rjb._0024AKD(_1, _1, _1, _1);
	}

	public void _0024bKD(int _1)
	{
		_0024rjb._0024bKD(_1);
	}

	public FixedStore _0024nOD(int _1)
	{
		return _0024sjb._0024nOD(_1);
	}

	public bool _0024gWB(FixedStore _1, FixedStoreItem _1, int _1, DateTime _1, out int _1, int _1 = 0)
	{
		return _0024sjb._0024NOD(_1, _1, _1, _1, out _1);
	}

	public BattleType _0024gfd()
	{
		return _0024Ojb._0024gfd();
	}

	public int _0024Gfd(int _1)
	{
		return _0024Ojb._0024Gfd(_1);
	}

	public int[] _0024hfd()
	{
		return _0024Ojb._0024hfd();
	}

	public void _0024Hfd(BattleType _1, params int[] _1)
	{
		_0024Ojb._0024Hfd(_1, _1);
	}

	public int _0024ifd()
	{
		return _0024Ojb._0024ifd();
	}

	public void _0024Ifd(int _1)
	{
		_0024Ojb._0024Ifd(_1);
	}

	public ControllerId _0024jfd()
	{
		return _0024Ojb._0024jfd();
	}

	public bool _0024Jfd(ControllerId _1)
	{
		return _0024Ojb._0024Jfd(_1);
	}

	public void _0024kfd(ControllerId _1)
	{
		_0024Ojb._0024kfd(_1);
	}

	public virtual void _0024Kfd(string _1, string _1, bool _1, CharInstanceInfo _1, long _1)
	{
		_0024Ojb._0024Kfd(_1, _1, _1, _1, _1);
	}

	public bool _0024Mfd(out int _1)
	{
		return _0024Ojb._0024Mfd(out _1);
	}

	public void _0024Nfd()
	{
		_0024Ojb._0024Nfd();
	}

	public List<int> _0024ofd()
	{
		return _0024Ojb._0024ofd();
	}

	public List<int> _0024Ofd()
	{
		return _0024Ojb._0024Ofd();
	}

	public BattleFormationArchiveInfo _0024pfd(BattleFormationArchiveType _1)
	{
		return _0024Ojb._0024pfd(_1);
	}

	public void _0024Pfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1)
	{
		_0024Ojb._0024Pfd(_1, _1, _1, _1, _1);
	}

	public int _0024qfd()
	{
		return _0024Ojb._0024qfd();
	}

	public bool _0024Qfd(BattleFormationArchiveType _1, IEnumerable<int> _1, int _1, IEnumerable<int> _1, IEnumerable<PlayerTeamBattleFormationInfo.ReInforceItem> _1, out int _1)
	{
		return _0024Ojb._0024Qfd(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024rfd(BattleRecord _1, out int _1, out BattleResultStatInfo _1)
	{
		return _0024Ojb._0024rfd(_1, out _1, out _1);
	}

	public BattleBase _0024jFd(BattleType _1, IPropertiesCalculaterPool _1 = null)
	{
		return _0024Ojb._0024jFd(_1, _1);
	}

	public ulong _0024Rfd()
	{
		return _0024Ojb._0024Rfd();
	}

	public void _0024sfd(ulong _1)
	{
		_0024Ojb._0024sfd(_1);
	}

	public bool _0024Sfd()
	{
		return _0024Ojb._0024Sfd();
	}

	public void _0024tfd(bool _1)
	{
		_0024Ojb._0024tfd(_1);
	}

	public PlayerEnvironmentInfo _0024BFd(BattleType _1, params int[] _1)
	{
		return _0024Ojb._0024BFd(_1, _1);
	}

	public IEnumerable<int> _0024cFd(BattleType _1, params int[] _1)
	{
		return _0024Ojb._0024cFd(_1, _1);
	}

	public void _0024CFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<int> _1, out List<int> _1)
	{
		_0024Ojb._0024CFd(_1, _1, out _1, out _1);
	}

	public void _0024dFd(BattleType _1, List<PlayerTeamBattleFormationInfo> _1, out List<ParticularBufInfo> _1, out List<ParticularBufInfo> _1)
	{
		_0024Ojb._0024dFd(_1, _1, out _1, out _1);
	}

	public void _0024DFd(BattleType _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1, out Dictionary<int, int> _1)
	{
		_0024Ojb._0024DFd(_1, out _1, out _1, out _1, out _1);
	}

	public IEnumerable<int> _0024Tfd(BattleType _1)
	{
		return _0024Ojb._0024Tfd(_1);
	}

	public ISouShenProviderForBattle _0024HFd(BattleType _1)
	{
		return _0024Ojb._0024HFd(_1);
	}

	public ICustomizedFaBaoProviderForBattle _0024IFd(BattleType _1)
	{
		return _0024Ojb._0024IFd(_1);
	}

	public bool _0024aUd(int _1, out RandomStore _1, out int _1)
	{
		return _0024Sjb._0024aUd(_1, out _1, out _1);
	}

	public bool _0024CSD(RandomStore _1, out int _1)
	{
		return _0024Sjb._0024CSD(_1, out _1);
	}

	public bool _0024dSD(RandomStoreItem _1, out int _1)
	{
		return _0024Sjb._0024dSD(_1, out _1);
	}

	public int _0024DSD()
	{
		return _0024Sjb._0024DSD();
	}

	public bool _0024lpD(GameFunctionType _1, out int _1)
	{
		return _0024tjb._0024lpD(_1, out _1);
	}

	public bool _0024LpD(GameFunctionType _1)
	{
		return _0024tjb._0024LpD(_1);
	}

	public bool _0024qPD(string _1, out int _1, out List<BagItem> _1)
	{
		return _0024Rjb._0024qPD(_1, out _1, out _1);
	}

	public bool _0024eSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024eSD(_1);
	}

	public List<int> _0024ESD(SecretsCopyType _1)
	{
		return _0024Tjb._0024ESD(_1);
	}

	public bool _0024fSD(SecretsCopyType _1, int _1)
	{
		return _0024Tjb._0024fSD(_1, _1);
	}

	public List<int> _0024FSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024FSD(_1);
	}

	public bool _0024gSD(SecretsCopyType _1, int _1, out int _1, int _1 = 0)
	{
		return _0024Tjb._0024gSD(_1, _1, out _1, _1);
	}

	public bool _0024GSD(SecretsCopyType _1, int _1, bool _1, out int _1)
	{
		return _0024Tjb._0024GSD(_1, _1, _1, out _1);
	}

	public bool _0024hSD(SecretsCopyType _1, int _1)
	{
		return _0024Tjb._0024hSD(_1, _1);
	}

	public int _0024HSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024HSD(_1);
	}

	public int _0024iSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024iSD(_1);
	}

	public int _0024ISD()
	{
		return _0024Tjb._0024ISD();
	}

	public int _0024jSD()
	{
		return _0024Tjb._0024jSD();
	}

	public int _0024JSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024JSD(_1);
	}

	public int _0024kSD(SecretsCopyType _1)
	{
		return _0024Tjb._0024kSD(_1);
	}

	public bool _0024KSD(SecretsCopyType _1, int _1)
	{
		return _0024Tjb._0024KSD(_1, _1);
	}

	public int _0024lSD(int _1)
	{
		return _0024Tjb._0024lSD(_1);
	}

	public SecretsDailyCopyCalcConfigInfo _0024LSD(SecretsCopyType _1, int _1)
	{
		return _0024Tjb._0024LSD(_1, _1);
	}

	public void _0024mSD(SecretsCopyType _1)
	{
		_0024Tjb._0024mSD(_1);
	}

	public bool _0024MSD(int _1, int _1, out int _1)
	{
		return _0024Tjb._0024MSD(_1, _1, out _1);
	}

	public bool _0024nSD(out int _1, out int _1)
	{
		return _0024Tjb._0024nSD(out _1, out _1);
	}

	public bool _0024NSD(out int _1, out int _1)
	{
		return _0024Tjb._0024NSD(out _1, out _1);
	}

	public BusinessCard _0024oSD()
	{
		return _0024ujb._0024oSD();
	}

	public UserSummary _0024OSD()
	{
		return _0024ujb._0024OSD();
	}

	public PlayerBusinessCardInfo _0024pSD()
	{
		return _0024ujb._0024pSD();
	}

	public void _0024PSD(string _1)
	{
		_0024ujb._0024PSD(_1);
	}

	public void _0024qSD(List<int> _1)
	{
		_0024ujb._0024qSD(_1);
	}

	public void _0024GWB(int _1)
	{
		_0024ujb._0024AHe(_1);
	}

	public int _0024QSD()
	{
		return _0024ujb._0024QSD();
	}

	public void _0024rSD(IList<KeyValuePair<int, DateTime>> _1)
	{
		_0024ujb._0024rSD(_1);
	}

	public void _0024RSD(IDictionary<Rarity, int> _1)
	{
		_0024ujb._0024RSD(_1);
	}

	public void _0024sSD(BusinessCard _1)
	{
		_0024ujb._0024sSD(_1);
	}

	public bool CanComposeItem(int _1, int _1, out int _1)
	{
		return _0024Ujb.CanComposeItem(_1, _1, out _1);
	}

	public bool ComposeItem(int _1, int _1, List<BagItem> _1, out int _1)
	{
		return _0024Ujb.ComposeItem(_1, _1, _1, out _1);
	}

	public bool CanTripodSelect(int _1, bool _1, out int _1)
	{
		return _0024Ujb.CanTripodSelect(_1, _1, out _1);
	}

	public int GetWakanCount()
	{
		return _0024Ujb.GetWakanCount();
	}

	public int GetSelectedTimes()
	{
		return _0024Ujb.GetSelectedTimes();
	}

	public bool CanSoulDecompose(List<Rarity> _1, bool _1, out int _1)
	{
		return _0024Ujb.CanSoulDecompose(_1, _1, out _1);
	}

	public List<BagItem> OnSoulDecompose(List<Rarity> _1, bool _1)
	{
		return _0024Ujb.OnSoulDecompose(_1, _1);
	}

	public List<SoulItemInfo> GetCanDecomposeSouls(List<Rarity> _1, bool _1)
	{
		return _0024Ujb.GetCanDecomposeSouls(_1, _1);
	}

	public List<BagItem> CalcSoulDecomposeOutput(List<Rarity> _1, bool _1)
	{
		return _0024Ujb.CalcSoulDecomposeOutput(_1, _1);
	}

	public bool _0024SSD(GameFunctionType _1, int _1, TeamSetting _1, out int _1)
	{
		return _0024vjb._0024SSD(_1, _1, _1, out _1);
	}

	public virtual bool _0024tSD(GameFunctionType _1, int _1, out int _1)
	{
		return _0024vjb._0024tSD(_1, _1, out _1);
	}

	public bool _0024TSD(GameFunctionType _1, int _1, int _1, out int _1)
	{
		return _0024vjb._0024TSD(_1, _1, _1, out _1);
	}

	public List<TeamViewInfo> _0024uSD(GameFunctionType _1, int _1, int _1)
	{
		return _0024vjb._0024uSD(_1, _1, _1);
	}

	public TeamSimpleInfo _0024USD()
	{
		return _0024vjb._0024USD();
	}

	public void _0024YXd()
	{
		_0024vjb._0024YXd();
	}

	public int _0024vSD()
	{
		return _0024vjb._0024vSD();
	}

	public bool _0024VSD()
	{
		return _0024vjb._0024VSD();
	}

	public TeamSummary _0024wSD(GameFunctionType _1, int _1)
	{
		return _0024vjb._0024wSD(_1, _1);
	}

	public bool _0024WSD()
	{
		return _0024vjb._0024WSD();
	}

	public void _0024xSD(bool _1)
	{
		_0024vjb._0024xSD(_1);
	}

	public bool _0024JkD(ConditionInfo _1, out int _1)
	{
		return _0024wjb._0024JkD(_1, out _1);
	}

	public bool _0024kkD(List<ConditionInfo> _1, out int _1)
	{
		return _0024wjb._0024kkD(_1, out _1);
	}

	public bool _0024XSD(int _1, out int _1)
	{
		return _0024Wjb._0024XSD(_1, out _1);
	}

	public void _0024ySD(int _1, bool _1)
	{
		_0024Wjb._0024ySD(_1, _1);
	}

	public bool _0024UkD()
	{
		return _0024xjb._0024UkD();
	}

	public bool _0024vkD(BattleType _1, int _1, out int _1)
	{
		return _0024xjb._0024vkD(_1, _1, out _1);
	}

	public bool _0024VkD(BattleType _1, int _1, PostDanmakuEntry _1, out int _1)
	{
		return _0024xjb._0024VkD(_1, _1, _1, out _1);
	}

	public bool _0024YSD()
	{
		return _0024Xjb._0024YSD();
	}

	public ulong _0024zSD()
	{
		return _0024Xjb._0024zSD();
	}

	public void _0024ZSD(ulong _1)
	{
		_0024Xjb._0024ZSD(_1);
	}

	public void _0024atD()
	{
		_0024Xjb._0024atD();
	}

	public void _0024AtD()
	{
		_0024Xjb._0024AtD();
	}

	public bool _0024btD(out int _1)
	{
		return _0024Xjb._0024btD(out _1);
	}

	public void _0024BtD()
	{
		_0024Xjb._0024BtD();
	}

	public bool _0024ctD(out int _1)
	{
		return _0024Xjb._0024ctD(out _1);
	}

	public DateTime _0024CtD()
	{
		return _0024Xjb._0024CtD();
	}

	public bool _0024dtD(int _1, int _1, out int _1)
	{
		return _0024Xjb._0024dtD(_1, _1, out _1);
	}

	public bool _0024DtD(int _1, List<int> _1, out int _1)
	{
		return _0024Xjb._0024DtD(_1, _1, out _1);
	}

	public bool _0024etD(int _1, List<int> _1, out int _1, out int _1)
	{
		return _0024Xjb._0024etD(_1, _1, out _1, out _1);
	}

	public int _0024EtD(int _1, List<int> _1)
	{
		return _0024Xjb._0024EtD(_1, _1);
	}

	public bool _0024ftD(out int _1)
	{
		return _0024Xjb._0024ftD(out _1);
	}

	public void _0024FtD()
	{
		_0024Xjb._0024FtD();
	}

	public void _0024gtD()
	{
		_0024Xjb._0024gtD();
	}

	public void _0024GtD()
	{
		_0024Xjb._0024GtD();
	}

	public void _0024htD()
	{
		_0024Xjb._0024htD();
	}

	public IEnumerable<GuildInviteInfo> _0024HtD()
	{
		return _0024Xjb._0024HtD();
	}

	public GuildInviteInfo _0024itD(ulong _1)
	{
		return _0024Xjb._0024itD(_1);
	}

	public bool _0024ItD(ulong _1, out int _1)
	{
		return _0024Xjb._0024ItD(_1, out _1);
	}

	public bool _0024jtD(GuildInviteInfo _1)
	{
		return _0024Xjb._0024jtD(_1);
	}

	public bool _0024JtD(ulong _1, out int _1)
	{
		return _0024Xjb._0024JtD(_1, out _1);
	}

	public bool _0024ktD(out int _1)
	{
		return _0024Xjb._0024ktD(out _1);
	}

	public bool _0024KtD(ulong _1, out int _1)
	{
		return _0024Xjb._0024KtD(_1, out _1);
	}

	public void _0024ltD(bool _1, ulong _1)
	{
		_0024Xjb._0024ltD(_1, _1);
	}

	public void _0024LtD(ulong _1)
	{
		_0024Xjb._0024LtD(_1);
	}

	public bool _0024mtD(out int _1)
	{
		return _0024Xjb._0024mtD(out _1);
	}

	public bool _0024EkD(int _1, out int _1)
	{
		return _0024yjb._0024EkD(_1, out _1);
	}

	public bool _0024fkD(int _1, ulong _1, out int _1)
	{
		return _0024yjb._0024fkD(_1, _1, out _1);
	}

	public bool _0024FkD(int _1, out int _1)
	{
		return _0024yjb._0024FkD(_1, out _1);
	}

	public bool _0024gkD()
	{
		return _0024yjb._0024gkD();
	}

	public bool _0024tJD(int _1)
	{
		return _0024zjb._0024tJD(_1);
	}

	public void _0024VJD(int _1)
	{
		_0024zjb._0024VJD(_1);
	}

	public void _0024MtD(int _1)
	{
		_0024Yjb._0024MtD(_1);
	}

	public void _0024ntD(int _1, List<BagItem> _1)
	{
		_0024Yjb._0024ntD(_1, _1);
	}

	public void _0024NtD(int _1)
	{
		_0024Yjb._0024NtD(_1);
	}

	public void _0024otD(List<BagItem> _1)
	{
		_0024Yjb._0024otD(_1);
	}

	public void _0024OtD(int _1)
	{
		_0024Yjb._0024OtD(_1);
	}

	public void _0024ptD(List<BagItem> _1)
	{
		_0024Yjb._0024ptD(_1);
	}

	public void _0024PtD(MountainBattleBeforeChoice _1, bool _1, List<BagItem> _1)
	{
		_0024Yjb._0024PtD(_1, _1, _1);
	}

	public void _0024qtD(int _1)
	{
		_0024Yjb._0024qtD(_1);
	}

	public void _0024QtD()
	{
		_0024Yjb._0024QtD();
	}

	public bool _0024rtD()
	{
		return _0024Yjb._0024rtD();
	}

	public DateTime _0024RtD()
	{
		return _0024Yjb._0024RtD();
	}

	public void _0024eAD(DateTime _1)
	{
		_0024Yjb._0024eAD(_1);
	}

	public IEnumerable<int> _0024stD()
	{
		return _0024Yjb._0024stD();
	}

	public List<int> _0024StD()
	{
		return _0024Yjb._0024StD();
	}

	public bool _0024ttD()
	{
		return _0024Yjb._0024ttD();
	}

	public bool _0024TtD(out int _1, out int _1, out List<int> _1)
	{
		return _0024Yjb._0024TtD(out _1, out _1, out _1);
	}

	public int _0024utD()
	{
		return _0024Zjb._0024utD();
	}

	public int _0024UtD()
	{
		return _0024Zjb._0024UtD();
	}

	public bool _0024vtD(out int _1)
	{
		return _0024Zjb._0024vtD(out _1);
	}

	public bool _0024VtD(out int _1)
	{
		return _0024Zjb._0024VtD(out _1);
	}

	public bool _0024wtD(out int _1)
	{
		return _0024Zjb._0024wtD(out _1);
	}

	public bool _0024WtD(out int _1)
	{
		return _0024Zjb._0024WtD(out _1);
	}

	public void _0024xtD()
	{
		_0024Zjb._0024xtD();
	}

	public bool _0024XtD(int _1, out int _1)
	{
		return _0024Zjb._0024XtD(_1, out _1);
	}

	public List<int> _0024ytD()
	{
		return _0024Zjb._0024ytD();
	}

	public int _0024YtD()
	{
		return _0024Zjb._0024YtD();
	}

	public bool _0024ztD(int _1, out int _1)
	{
		return _0024aJb._0024ztD(_1, out _1);
	}

	public void _0024ZtD(int _1)
	{
		_0024aJb._0024ZtD(_1);
	}

	public void _0024aTD(bool _1, int _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024aJb._0024aTD(_1, _1, _1, _1);
	}

	public bool _0024ATD(int _1, out int _1)
	{
		return _0024aJb._0024ATD(_1, out _1);
	}

	public void _0024bTD(int _1)
	{
		_0024aJb._0024bTD(_1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024BTD()
	{
		return _0024AJb._0024BTD();
	}

	public IEnumerable<ILBOperationalActivityBase> _0024cTD(OperationalActivityType _1)
	{
		return _0024AJb._0024cTD(_1);
	}

	public IEnumerable<ILBOperationalActivityBase> _0024CTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		return _0024AJb._0024CTD(_1, _1);
	}

	public ILBOperationalActivityBase _0024dTD(OperationalActivityType _1, ActivtyOpenLimitFlag _1)
	{
		return _0024AJb._0024dTD(_1, _1);
	}

	public ILBOperationalActivityBase _0024DTD(ulong _1)
	{
		return _0024AJb._0024DTD(_1);
	}

	public ILBOperationalActivityBase _0024eTD(int _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		return _0024AJb._0024eTD(_1, _1);
	}

	public ILBOperationalActivityBase _0024ETD(int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024AJb._0024ETD(_1, _1);
	}

	public T _0024fTD<T>(OperationalActivityType _1) where T : class, ILBOperationalActivityBase
	{
		return _0024AJb._0024fTD<T>(_1);
	}

	public ILBOperationalActivityBase _0024FTD(OperationalActivityType _1, Predicate<ILBOperationalActivityBase> _1 = null)
	{
		return _0024AJb._0024FTD(_1, _1);
	}

	public bool _0024gTD()
	{
		return _0024AJb._0024gTD();
	}

	public bool _0024GTD()
	{
		return _0024AJb._0024GTD();
	}

	public bool _0024hTD()
	{
		return _0024AJb._0024hTD();
	}

	public bool _0024HTD(int _1, out int _1)
	{
		return _0024AJb._0024HTD(_1, out _1);
	}

	public void _0024iTD(bool _1)
	{
		_0024AJb._0024iTD(_1);
	}

	public bool _0024ITD()
	{
		return _0024AJb._0024ITD();
	}

	public bool _0024jTD(ulong _1, int _1, List<ProDictionary> _1, out int _1)
	{
		return _0024AJb._0024jTD(_1, _1, _1, out _1);
	}

	public bool _0024JTD(ulong _1, int _1)
	{
		return _0024AJb._0024JTD(_1, _1);
	}

	public bool _0024kTD(int _1, out int _1)
	{
		return _0024AJb._0024kTD(_1, out _1);
	}

	public bool _0024KTD(out int _1)
	{
		return _0024AJb._0024KTD(out _1);
	}

	public bool _0024lTD(int _1, out int _1)
	{
		return _0024AJb._0024lTD(_1, out _1);
	}

	public bool _0024LTD(int _1, int _1, out int _1)
	{
		return _0024AJb._0024LTD(_1, _1, out _1);
	}

	public bool _0024mTD(int _1, bool _1, DateTime _1, out int _1)
	{
		return _0024AJb._0024mTD(_1, _1, _1, out _1);
	}

	public DateTime _0024MTD(int _1, DateTime _1)
	{
		return _0024AJb._0024MTD(_1, _1);
	}

	public void _0024nTD()
	{
		_0024AJb._0024nTD();
	}

	public bool _0024NTD(out int _1)
	{
		return _0024AJb._0024NTD(out _1);
	}

	public bool _0024oTD(int _1, int _1, out int _1)
	{
		return _0024AJb._0024oTD(_1, _1, out _1);
	}

	public bool _0024OTD(out int _1)
	{
		return _0024AJb._0024OTD(out _1);
	}

	public bool _0024pTD(out int _1)
	{
		return _0024AJb._0024pTD(out _1);
	}

	public void _0024PTD(bool _1)
	{
		_0024AJb._0024PTD(_1);
	}

	public void _0024qTD(int _1, int _1)
	{
		_0024AJb._0024qTD(_1, _1);
	}

	public IEnumerable<int> _0024QTD()
	{
		return _0024bJb._0024QTD();
	}

	public IEnumerable<int> _0024rTD()
	{
		return _0024bJb._0024rTD();
	}

	public bool _0024RTD(int _1)
	{
		return _0024bJb._0024RTD(_1);
	}

	public int _0024sTD(int _1)
	{
		return _0024bJb._0024sTD(_1);
	}

	public bool _0024ufd(int _1)
	{
		return _0024Ojb._0024ufd(_1);
	}

	public bool _0024Wfd(int _1)
	{
		return _0024Ojb._0024Wfd(_1);
	}

	public int _0024eFd(int _1)
	{
		return _0024Ojb._0024eFd(_1);
	}

	public int _0024EFd(ConfigDataBattleSceneInfo _1)
	{
		return _0024Ojb._0024EFd(_1);
	}

	public bool _0024JFd()
	{
		return _0024Ojb._0024JFd();
	}

	public List<BotGameAidBattleInfo> _0024kFd(bool _1)
	{
		return _0024Ojb._0024kFd(_1);
	}

	public bool _0024KFd(string _1, CharInstanceInfo _1, out int _1)
	{
		return _0024Ojb._0024KFd(_1, _1, out _1);
	}

	public bool _0024lFd(List<string> _1, out int _1)
	{
		return _0024Ojb._0024lFd(_1, out _1);
	}

	public bool _0024LFd(List<string> _1, out int _1)
	{
		return _0024Ojb._0024LFd(_1, out _1);
	}

	public List<Dictionary<string, object>> _0024mFd()
	{
		return _0024Ojb._0024mFd();
	}

	public bool _0024MFd(BattleType _1)
	{
		return _0024Ojb._0024MFd(_1);
	}

	public bool _0024STD(int _1)
	{
		return _0024CJb._0024STD(_1);
	}

	public void _0024tTD()
	{
		_0024CJb._0024tTD();
	}

	public GiftStoreItem _0024TTD(int _1)
	{
		return _0024dJb._0024TTD(_1);
	}

	public bool _0024uTD(int _1, out int _1)
	{
		return _0024dJb._0024uTD(_1, out _1);
	}

	public int _0024UTD(int _1)
	{
		return _0024dJb._0024UTD(_1);
	}

	public void _0024vTD(int _1)
	{
		_0024dJb._0024vTD(_1);
	}

	public bool _0024VTD(int _1, out int _1)
	{
		return _0024dJb._0024VTD(_1, out _1);
	}

	public bool _0024wTD(int _1, out int _1)
	{
		return _0024DJb._0024wTD(_1, out _1);
	}

	public bool _0024WTD(int _1)
	{
		return _0024DJb._0024WTD(_1);
	}

	public bool _0024xTD(int _1)
	{
		return _0024DJb._0024xTD(_1);
	}

	public bool _0024XTD(int _1)
	{
		return _0024DJb._0024XTD(_1);
	}

	public bool _0024yTD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024yTD(_1, _1, out _1);
	}

	public bool _0024YTD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024YTD(_1, _1, out _1);
	}

	public bool _0024zTD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024zTD(_1, _1, out _1);
	}

	public IEnumerable<int> _0024ZTD(int _1)
	{
		return _0024DJb._0024ZTD(_1);
	}

	public void _0024auD(int _1, int _1)
	{
		_0024DJb._0024auD(_1, _1);
	}

	public void _0024AuD(int _1, bool _1, List<int> _1, List<int> _1, BattleRecord _1, BattleStatisticsInfo _1)
	{
		_0024DJb._0024AuD(_1, _1, _1, _1, _1, _1);
	}

	public void _0024buD(int _1)
	{
		_0024DJb._0024buD(_1);
	}

	public void _0024BuD(int _1)
	{
		_0024DJb._0024BuD(_1);
	}

	public bool _0024cuD(int _1)
	{
		return _0024DJb._0024cuD(_1);
	}

	public void _0024CuD(int _1)
	{
		_0024DJb._0024CuD(_1);
	}

	public int _0024duD(int _1)
	{
		return _0024DJb._0024duD(_1);
	}

	public bool _0024DuD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024DuD(_1, _1, out _1);
	}

	public void _0024euD(int _1)
	{
		_0024DJb._0024euD(_1);
	}

	public bool _0024EuD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024EuD(_1, _1, out _1);
	}

	public bool _0024fuD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024fuD(_1, _1, out _1);
	}

	public bool _0024FuD(int _1, int _1, out int _1)
	{
		return _0024DJb._0024FuD(_1, _1, out _1);
	}

	public Dictionary<LineSectionInfo, bool> _0024guD(int _1)
	{
		return _0024DJb._0024guD(_1);
	}

	public bool _0024GuD(UnrealSeaLineSectionType _1, int _1)
	{
		return _0024DJb._0024GuD(_1, _1);
	}

	public bool _0024huD(int _1, out bool _1, out bool _1)
	{
		return _0024DJb._0024huD(_1, out _1, out _1);
	}

	public bool _0024HuD(int _1)
	{
		return _0024DJb._0024HuD(_1);
	}

	public bool _0024iuD(int _1)
	{
		return _0024DJb._0024iuD(_1);
	}

	public bool _0024EAD(int _1, int _1, out int _1)
	{
		return _0024BJb._0024EAD(_1, _1, out _1);
	}

	public MonthCard _0024IuD(int _1)
	{
		return _0024cJb._0024IuD(_1);
	}

	public bool _0024juD(int _1)
	{
		return _0024cJb._0024juD(_1);
	}

	public int _0024JuD(MonthCardEffectType _1)
	{
		return _0024cJb._0024JuD(_1);
	}

	public bool _0024kuD(OperationalActivityType _1)
	{
		int _2;
		return _0024AJb._0024SvD(_1, out _2, ActivtyOpenLimitFlag.InOperation);
	}

	public bool _0024KuD(int _1)
	{
		int _2;
		return _0024AJb._0024tvD(_1, out _2, ActivtyOpenLimitFlag.InOperation);
	}

	public ILBOperationalActivityBase _0024fTD(OperationalActivityType _1)
	{
		return _0024AJb._0024FTD(_1);
	}

	public ILBSpringFestivalOperationalBase _0024hWB()
	{
		return _0024AJb._0024FTD(OperationalActivityType.OperationalActivityType_SpringFestival) as ILBSpringFestivalOperationalBase;
	}

	public bool _0024luD()
	{
		return _0024Yjb._0024YBe();
	}

	public int _0024LuD(int _1)
	{
		return _0024eJb._0024LuD(_1);
	}

	public int _0024muD(int _1)
	{
		return _0024eJb._0024muD(_1);
	}

	public int _0024MuD(int _1)
	{
		return _0024eJb._0024MuD(_1);
	}

	public int _0024nuD(int _1)
	{
		return _0024eJb._0024nuD(_1);
	}

	public List<MoziBossUnitUnlockInfo> _0024NuD(int _1)
	{
		return _0024eJb._0024NuD(_1);
	}

	public IEnumerable<int> _0024ouD(int _1)
	{
		return _0024eJb._0024ouD(_1);
	}

	public IEnumerable<int> _0024OuD(int _1)
	{
		return _0024eJb._0024OuD(_1);
	}

	public bool _0024puD(int _1)
	{
		return _0024eJb._0024puD(_1);
	}

	public bool _0024PuD(int _1, out int _1)
	{
		return _0024eJb._0024PuD(_1, out _1);
	}

	public void _0024quD(int _1)
	{
		_0024eJb._0024quD(_1);
	}

	public void _0024QuD(int _1, bool _1, List<int> _1)
	{
		_0024eJb._0024QuD(_1, _1, _1);
	}

	public bool _0024ruD(int _1, out int _1)
	{
		return _0024eJb._0024ruD(_1, out _1);
	}

	public void _0024RuD(int _1)
	{
		_0024eJb._0024RuD(_1);
	}

	public void _0024suD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		_0024eJb._0024suD(_1, _1, _1, _1);
	}

	public bool _0024SuD(int _1, out int _1)
	{
		return _0024eJb._0024SuD(_1, out _1);
	}

	public bool _0024tuD(int _1, int _1)
	{
		return _0024eJb._0024tuD(_1, _1);
	}

	public void _0024TuD(int _1)
	{
		_0024eJb._0024TuD(_1);
	}

	public bool _0024uuD(int _1, out int _1)
	{
		return _0024eJb._0024uuD(_1, out _1);
	}

	public bool _0024UuD(int _1, int _1)
	{
		return _0024eJb._0024UuD(_1, _1);
	}

	public void _0024vuD(int _1)
	{
		_0024eJb._0024vuD(_1);
	}

	public int _0024VuD(int _1)
	{
		return _0024eJb._0024VuD(_1);
	}

	public bool _0024wuD(int _1)
	{
		return _0024eJb._0024wuD(_1);
	}

	public IEnumerable<ConfigDataMoziBossRecommendCharacterInfo> _0024WuD(int _1)
	{
		return _0024eJb._0024WuD(_1);
	}

	public bool _0024CnD(int _1, int _1, int _1, out ExchangeStoreItem _1, out int _1)
	{
		return _0024EJb._0024CnD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024dnD(int _1, Dictionary<int, int> _1, out Dictionary<int, ItemInfo> _1, out Dictionary<int, ItemInfo> _1, out int _1)
	{
		return _0024EJb._0024dnD(_1, _1, out _1, out _1, out _1);
	}

	public bool _0024DnD(int _1, out int _1)
	{
		return _0024EJb._0024DnD(_1, out _1);
	}

	public int _0024xuD()
	{
		return _0024Pjb._0024xuD();
	}

	public PeakArenaPlayerInfo _0024cAD()
	{
		return _0024Pjb._0024cAD();
	}

	public PeakArenaSeasonInfo _0024CAD()
	{
		return _0024Pjb._0024CAD();
	}

	public bool _0024DAD()
	{
		return _0024Pjb._0024DAD();
	}

	public TimeSpan _0024XuD()
	{
		return _0024Pjb._0024XuD();
	}

	public void _0024yuD(DateTime _1)
	{
		_0024Pjb._0024yuD(_1);
	}

	public void _0024dAD(PeakArenaBattleReportInfo _1)
	{
		_0024Pjb._0024dAD(_1);
	}

	public int _0024YuD()
	{
		return _0024Pjb._0024YuD();
	}

	public List<PeakArenaBattleReportInfo> _0024zuD()
	{
		return _0024Pjb._0024zuD();
	}

	public bool _0024ZuD(ulong _1, int _1, out int _1)
	{
		return _0024Pjb._0024ZuD(_1, _1, out _1);
	}

	public PeakArenaBattleReportInfo _0024aUD(ulong _1)
	{
		return _0024Pjb._0024aUD(_1);
	}

	public void _0024AUD(ulong _1)
	{
		_0024Pjb._0024AUD(_1);
	}

	public bool _0024bUD(out int _1)
	{
		return _0024Pjb._0024bUD(out _1);
	}

	public bool _0024BUD(int _1, int _1)
	{
		return _0024Pjb._0024BUD(_1, _1);
	}

	public void _0024cUD(BattleType _1, List<int> _1, List<int> _1, List<int> _1, List<int> _1)
	{
		_0024Pjb._0024cUD(_1, _1, _1, _1, _1);
	}

	public bool _0024CUD(int _1)
	{
		return _0024Pjb._0024CUD(_1);
	}

	public bool _0024dUD(int _1)
	{
		return _0024Pjb._0024dUD(_1);
	}

	public bool _0024DUD(int _1)
	{
		return _0024Pjb._0024DUD(_1);
	}

	public bool _0024eUD(int _1)
	{
		return _0024Pjb._0024eUD(_1);
	}

	public void _0024EUD(out List<int> _1, out List<int> _1, out List<int> _1, out List<int> _1)
	{
		_0024Pjb._0024EUD(out _1, out _1, out _1, out _1);
	}

	public void _0024fUD(out List<int> _1, out List<int> _1)
	{
		_0024Pjb._0024fUD(out _1, out _1);
	}

	public void _0024FUD(out List<int> _1)
	{
		_0024Pjb._0024FUD(out _1);
	}

	public bool _0024gUD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Pjb._0024gUD(_1, _1, _1, out _1);
	}

	public bool _0024GUD(int _1, bool _1, int _1, out int _1)
	{
		return _0024Pjb._0024GUD(_1, _1, _1, out _1);
	}

	public IStaticActor _0024hUD(int _1)
	{
		return _0024Pjb._0024hUD(_1);
	}

	public bool _0024HUD(int _1, out int _1)
	{
		return _0024Pjb._0024HUD(_1, out _1);
	}

	public void _0024iUD()
	{
		_0024Pjb._0024iUD();
	}

	public bool _0024IUD(string _1 = null)
	{
		return _0024Pjb._0024IUD(_1);
	}

	public PeakArenaPlayOffMatchupInfo _0024Kud(string _1)
	{
		return _0024Pjb._0024Kud(_1);
	}

	public void _0024jUD(ulong _1)
	{
		_0024Pjb._0024jUD(_1);
	}

	public ulong _0024JUD()
	{
		return _0024Pjb._0024JUD();
	}

	public int _0024kUD(int _1)
	{
		return _0024Pjb._0024kUD(_1);
	}

	public int _0024KUD(int _1)
	{
		return _0024Pjb._0024KUD(_1);
	}

	public bool _0024lUD(int _1, out int _1)
	{
		return _0024Pjb._0024lUD(_1, out _1);
	}

	public bool _0024lud(int _1, string _1, int _1, out int _1)
	{
		return _0024Pjb._0024lud(_1, _1, _1, out _1);
	}

	public void _0024Lud(int _1, int _1, string _1, int _1)
	{
		_0024Pjb._0024Lud(_1, _1, _1, _1);
	}

	public int _0024LUD(int _1, string _1)
	{
		return _0024Pjb._0024LUD(_1, _1);
	}

	public bool _0024mUD(int _1)
	{
		return _0024Pjb._0024mUD(_1);
	}

	public void _0024MUD(int _1)
	{
		_0024Pjb._0024MUD(_1);
	}

	public PeakArenaInfo _0024nUD(int _1)
	{
		return _0024Pjb._0024nUD(_1);
	}

	public IEnumerable<PeakArenaInfo> _0024NUD()
	{
		return _0024Pjb._0024NUD();
	}

	public bool _0024oUD(int _1, out int _1)
	{
		return _0024Pjb._0024oUD(_1, out _1);
	}

	public int _0024OUD()
	{
		return _0024Pjb._0024OUD();
	}

	public PeakArenaInfo _0024pUD()
	{
		return _0024Pjb._0024pUD();
	}

	public bool _0024tbD(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024vJb._0024tbD(_1, _1, _1, out _1);
	}

	public bool _0024TbD(out int _1)
	{
		return _0024vJb._0024TbD(out _1);
	}

	public bool _0024ubD(GameFunctionType _1, bool _1, out int _1)
	{
		return _0024vJb._0024ubD(_1, _1, out _1);
	}

	public bool _0024UbD(GameFunctionType _1, out int _1)
	{
		return _0024vJb._0024UbD(_1, out _1);
	}

	public bool _0024vbD(int _1, out int _1)
	{
		return _0024vJb._0024vbD(_1, out _1);
	}

	public bool _0024VbD(int _1, out int _1)
	{
		return _0024vJb._0024VbD(_1, out _1);
	}

	public GameFunctionType _0024wbD(GameFunctionType _1)
	{
		return _0024vJb._0024wbD(_1);
	}

	public int _0024WbD(GameFunctionType _1)
	{
		return _0024vJb._0024WbD(_1);
	}

	public int _0024xbD(GameFunctionType _1)
	{
		return _0024vJb._0024xbD(_1);
	}

	public int _0024XbD(int _1)
	{
		return _0024vJb._0024XbD(_1);
	}

	public bool _0024PUD(int _1, int _1, int _1, int _1, out int _1)
	{
		return _0024VJb._0024PUD(_1, _1, _1, _1, out _1);
	}

	public bool _0024qUD(out int _1)
	{
		return _0024VJb._0024qUD(out _1);
	}

	public bool _0024QUD(int _1, out int _1)
	{
		return _0024VJb._0024QUD(_1, out _1);
	}

	public bool _0024rUD(int _1, List<int> _1, out int _1)
	{
		return _0024VJb._0024rUD(_1, _1, out _1);
	}

	public bool _0024RUD(List<XiyouGetRewardReqParam> _1, out int _1)
	{
		return _0024VJb._0024RUD(_1, out _1);
	}

	public bool _0024sUD(int _1, List<int> _1, out int _1)
	{
		return _0024VJb._0024sUD(_1, _1, out _1);
	}

	public bool _0024SUD(int _1, out int _1)
	{
		return _0024VJb._0024SUD(_1, out _1);
	}

	public bool _0024tUD(List<int> _1, out int _1)
	{
		return _0024VJb._0024tUD(_1, out _1);
	}

	public XiyouGameInfo _0024TUD()
	{
		return _0024VJb._0024TUD();
	}

	public XiyouGlobalInfo _0024uUD(int _1)
	{
		return _0024VJb._0024uUD(_1);
	}

	public IEnumerable<int> _0024UUD(int _1)
	{
		return _0024VJb._0024UUD(_1);
	}

	public IEnumerable<int> _0024vUD(int _1)
	{
		return _0024VJb._0024vUD(_1);
	}

	public IEnumerable<int> _0024VUD(int _1)
	{
		return _0024VJb._0024VUD(_1);
	}

	public bool _0024EID(int _1, int _1, out int _1)
	{
		return _0024fJb._0024EID(_1, _1, out _1);
	}

	public void _0024fID(int _1, int _1)
	{
		_0024fJb._0024fID(_1, _1);
	}

	public bool _0024FID(int _1, int _1, out int _1, out int _1)
	{
		return _0024fJb._0024FID(_1, _1, out _1, out _1);
	}

	public void _0024gID(int _1, int _1)
	{
		_0024fJb._0024gID(_1, _1);
	}

	public IEnumerable<int> _0024TPd()
	{
		return _0024fJb._0024TPd();
	}

	public void _0024uPd(int _1, int _1, bool _1, DateTime _1)
	{
		_0024fJb._0024uPd(_1, _1, _1, _1);
	}

	public void _0024UPd(ProChasmInfo _1)
	{
		_0024fJb._0024UPd(_1);
	}

	public void _0024GID(int _1)
	{
		_0024fJb._0024GID(_1);
	}

	public void _0024hID()
	{
		_0024fJb._0024hID();
	}

	public bool _0024vPd()
	{
		return _0024fJb._0024vPd();
	}

	public bool _0024wUD(int _1)
	{
		return _0024FJb._0024wUD(_1);
	}

	public bool _0024WUD(int _1, bool _1, out int _1)
	{
		return _0024FJb._0024WUD(_1, _1, out _1);
	}

	public bool _0024xUD(int _1, bool _1, out int _1)
	{
		return _0024FJb._0024xUD(_1, _1, out _1);
	}

	public void _0024XUD(int _1)
	{
		_0024FJb._0024XUD(_1);
	}

	public void _0024yUD(bool _1, int _1, int _1, int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024FJb._0024yUD(_1, _1, _1, _1, _1, _1);
	}

	public bool _0024YUD(int _1, out int _1)
	{
		return _0024FJb._0024YUD(_1, out _1);
	}

	public bool _0024zUD(int _1, out int _1, out int _1)
	{
		return _0024FJb._0024zUD(_1, out _1, out _1);
	}

	public bool _0024lFD(int _1, int _1, out int _1)
	{
		return _0024gJb._0024lFD(_1, _1, out _1);
	}

	public void _0024LFD(int _1, int _1)
	{
		_0024gJb._0024LFD(_1, _1);
	}

	public bool _0024mFD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return _0024gJb._0024mFD(_1, _1, _1, out _1);
	}

	public void _0024MFD(int _1, List<int> _1, List<int> _1)
	{
		_0024gJb._0024MFD(_1, _1, _1);
	}

	public void _0024nFD(int _1, bool _1, BattleResultStatInfo _1, int _1)
	{
		_0024gJb._0024nFD(_1, _1, _1, _1);
	}

	public ILBOperationalActivityBase _0024TFD(int _1)
	{
		return _0024gJb._0024TFD(_1);
	}

	public int _0024uFD(int _1)
	{
		return _0024gJb._0024uFD(_1);
	}

	public List<int> _0024VFD(int _1)
	{
		return _0024gJb._0024VFD(_1);
	}

	public List<int> _0024wFD(int _1)
	{
		return _0024gJb._0024wFD(_1);
	}

	public int _0024RFD(int _1)
	{
		return _0024gJb._0024RFD(_1);
	}

	public int _0024rFD(int _1)
	{
		return _0024gJb._0024rFD(_1);
	}

	public int _0024pFD(int _1)
	{
		return _0024gJb._0024pFD(_1);
	}

	public int _0024QFD(int _1)
	{
		return _0024gJb._0024QFD(_1);
	}

	public BuddhaUnitInfo _0024PFD(int _1)
	{
		return _0024gJb._0024PFD(_1);
	}

	public BuddhaLevelInfo _0024qFD(int _1)
	{
		return _0024gJb._0024qFD(_1);
	}

	public bool _0024SFD(int _1, out int _1)
	{
		return _0024gJb._0024SFD(_1, out _1);
	}

	public BuddhaHighestInfo _0024tFD(OldRegionCopyBattleType _1)
	{
		return _0024gJb._0024tFD(_1);
	}

	public List<SoulPlanInfo> _0024ZUD()
	{
		return _0024GJb._0024ZUD();
	}

	public SoulPlanInfo _0024avD(int _1)
	{
		return _0024GJb._0024avD(_1);
	}

	public SoulPlanInfo _0024AvD(int _1)
	{
		return _0024GJb._0024AvD(_1);
	}

	public List<SoulPlanInfo> _0024bvD(long _1)
	{
		return _0024GJb._0024bvD(_1);
	}

	public SoulPlanInfo _0024BvD(long[] _1, List<int> _1 = null)
	{
		return _0024GJb._0024BvD(_1, _1);
	}

	public int _0024cvD()
	{
		return _0024GJb._0024cvD();
	}

	public bool _0024CvD(SoulPlanInfo _1, out int _1)
	{
		return _0024GJb._0024CvD(_1, out _1);
	}

	public bool _0024dvD(int _1, out int _1)
	{
		return _0024GJb._0024dvD(_1, out _1);
	}

	public bool _0024DvD(int _1, int _1, out int _1)
	{
		return _0024GJb._0024DvD(_1, _1, out _1);
	}

	public bool _0024evD(int _1, bool _1, out int _1)
	{
		return _0024GJb._0024evD(_1, _1, out _1);
	}

	public bool _0024EvD(SoulFilterPlanInfo _1, out int _1)
	{
		return _0024GJb._0024EvD(_1, out _1);
	}

	public bool _0024fvD(int _1, SoulFilterPlanInfo _1, out int _1)
	{
		return _0024GJb._0024fvD(_1, _1, out _1);
	}

	public bool _0024FvD(int _1, string _1, out int _1)
	{
		return _0024GJb._0024FvD(_1, _1, out _1);
	}

	public bool _0024gvD(int _1, out int _1)
	{
		return _0024GJb._0024gvD(_1, out _1);
	}

	public bool _0024GvD(List<SoulFilterPlanInfo> _1, out int _1)
	{
		return _0024GJb._0024GvD(_1, out _1);
	}

	public bool _0024obD(int _1, out int _1)
	{
		return _0024hJb._0024obD(_1, out _1);
	}

	public void _0024ObD(int _1)
	{
		_0024hJb._0024ObD(_1);
	}

	public ILBOperationalActivityBase _0024hvD(int _1)
	{
		return _0024AJb._0024hvD(_1);
	}

	public bool _0024HvD(ulong _1, int _1, AccumulateSelectCardReceiveRewardType _1, out int _1)
	{
		return _0024AJb._0024HvD(_1, _1, _1, out _1);
	}

	public bool _0024ivD(ulong _1, out int _1)
	{
		return _0024AJb._0024ivD(_1, out _1);
	}

	public bool _0024pbD(int _1, int _1, out int _1)
	{
		return _0024hJb._0024pbD(_1, _1, out _1);
	}

	public bool _0024PbD(int _1, out int _1)
	{
		return _0024hJb._0024PbD(_1, out _1);
	}

	public bool _0024qbD(int _1)
	{
		return _0024hJb._0024qbD(_1);
	}

	public void _0024SbD(int _1, int _1, sbyte _1, bool _1 = true)
	{
		_0024hJb._0024SbD(_1, _1, _1, _1);
	}

	public void _0024QbD(int _1)
	{
		_0024hJb._0024QbD(_1);
	}

	public bool _0024rbD(int _1, out int _1)
	{
		return _0024hJb._0024rbD(_1, out _1);
	}

	public void _0024RbD(int _1)
	{
		_0024hJb._0024RbD(_1);
	}

	public int _0024IvD()
	{
		return _0024HJb._0024IvD();
	}

	public int _0024jvD()
	{
		return _0024HJb._0024jvD();
	}

	public int _0024JvD()
	{
		return _0024HJb._0024JvD();
	}

	public int _0024kvD()
	{
		return _0024HJb._0024kvD();
	}

	public int _0024KvD()
	{
		return _0024HJb._0024KvD();
	}

	public bool _0024lvD(Dictionary<int, int> _1, out int _1)
	{
		return _0024HJb._0024lvD(_1, out _1);
	}

	public bool _0024vED(int _1, out int _1)
	{
		return _0024iJb._0024vED(_1, out _1);
	}

	public void _0024VED(int _1)
	{
		_0024iJb._0024VED(_1);
	}

	public void _0024Rpd(bool _1, int _1, int _1, BattleResultStatInfo _1)
	{
		_0024iJb._0024Rpd(_1, _1, _1, _1);
	}

	public void _0024wED(int _1)
	{
		_0024iJb._0024wED(_1);
	}

	public HashSet<int> _0024WED(int _1, int _1)
	{
		return _0024iJb._0024WED(_1, _1);
	}

	public int _0024xED(int _1)
	{
		return _0024iJb._0024xED(_1);
	}

	public bool _0024oED(int _1, out long _1, out int _1)
	{
		return _0024IJb._0024oED(_1, out _1, out _1);
	}

	public bool _0024OED(out List<int> _1, out int _1)
	{
		return _0024IJb._0024OED(out _1, out _1);
	}

	public int _0024pED()
	{
		return _0024IJb._0024pED();
	}

	public int _0024PED()
	{
		return _0024IJb._0024PED();
	}

	public int _0024qED()
	{
		return _0024IJb._0024qED();
	}

	public int _0024QED()
	{
		return _0024IJb._0024QED();
	}

	public int _0024rED()
	{
		return _0024IJb._0024rED();
	}

	public bool _0024RED()
	{
		return _0024IJb._0024RED();
	}

	public void _0024sED(int _1, int _1, int _1, out int _1, out int _1)
	{
		_0024IJb._0024sED(_1, _1, _1, out _1, out _1);
	}

	public bool _0024SED(int _1, int _1, out long _1)
	{
		return _0024IJb._0024SED(_1, _1, out _1);
	}

	public List<int> _0024tED(int _1, int _1, bool _1 = false, int _1 = 0)
	{
		return _0024IJb._0024tED(_1, _1, _1, _1);
	}

	public bool _0024klD(int _1, out int _1)
	{
		return _0024jJb._0024klD(_1, out _1);
	}

	public bool _0024KlD(int _1, out int _1)
	{
		return _0024jJb._0024KlD(_1, out _1);
	}

	public int _0024llD()
	{
		return _0024jJb._0024llD();
	}

	public int _0024LlD()
	{
		return _0024jJb._0024LlD();
	}

	public void _0024mlD(int _1)
	{
		_0024jJb._0024mlD(_1);
	}

	public int _0024MlD()
	{
		return _0024jJb._0024MlD();
	}

	public void _0024nlD(int _1)
	{
		_0024jJb._0024nlD(_1);
	}

	public int _0024NlD()
	{
		return _0024jJb._0024NlD();
	}

	public void _0024olD(int _1)
	{
		_0024jJb._0024olD(_1);
	}

	public bool _0024OlD(int _1, out int _1)
	{
		return _0024jJb._0024OlD(_1, out _1);
	}

	public void _0024plD(int _1)
	{
		_0024jJb._0024plD(_1);
	}

	public List<int> _0024PlD()
	{
		return _0024jJb._0024PlD();
	}

	public void _0024qlD(int _1, bool _1)
	{
		_0024jJb._0024qlD(_1, _1);
	}

	public List<DiceHistoryInfo> _0024QlD()
	{
		return _0024jJb._0024QlD();
	}

	public void _0024rlD(List<BagItem> _1, long _1)
	{
		_0024jJb._0024rlD(_1, _1);
	}

	public int _0024RlD()
	{
		return _0024jJb._0024RlD();
	}

	public void _0024slD(int _1)
	{
		_0024jJb._0024slD(_1);
	}

	public bool _0024SlD(int _1, bool _1, out int _1)
	{
		return _0024jJb._0024SlD(_1, _1, out _1);
	}

	public int _0024tlD()
	{
		return _0024jJb._0024tlD();
	}

	public IEnumerable<int> _0024NID()
	{
		return _0024JJb._0024NID();
	}

	public bool _0024oID(int _1)
	{
		return _0024JJb._0024oID(_1);
	}

	public IClimbTowerGame _0024OID(int _1)
	{
		return _0024JJb._0024OID(_1);
	}

	public IEnumerable<IClimbTowerGame> _0024pID()
	{
		return _0024JJb._0024pID();
	}

	public bool _0024PID(int _1)
	{
		return _0024JJb._0024PID(_1);
	}

	public bool _0024qID(int _1, List<int> _1, int _1, List<int> _1, out int _1)
	{
		return _0024JJb._0024qID(_1, _1, _1, _1, out _1);
	}

	public void _0024QID(ClimbTowerSingleGameInfo _1)
	{
		_0024JJb._0024QID(_1);
	}

	public bool _0024rID(int _1, out int _1)
	{
		return _0024JJb._0024rID(_1, out _1);
	}

	public void _0024RID(int _1)
	{
		_0024JJb._0024RID(_1);
	}

	public bool _0024sID(int _1, int _1, out int _1)
	{
		return _0024JJb._0024sID(_1, _1, out _1);
	}

	public void _0024SID(int _1, int _1, ClimbTowerEventInfo _1)
	{
		_0024JJb._0024SID(_1, _1, _1);
	}

	public bool _0024tID(int _1, int _1, out int _1)
	{
		return _0024JJb._0024tID(_1, _1, out _1);
	}

	public void _0024TID(int _1, int _1)
	{
		_0024JJb._0024TID(_1, _1);
	}

	public bool _0024uID(int _1, int _1, int _1, out int _1)
	{
		return _0024JJb._0024uID(_1, _1, _1, out _1);
	}

	public void _0024UID(int _1, int _1, int _1)
	{
		_0024JJb._0024UID(_1, _1, _1);
	}

	public bool _0024vID(int _1, int _1, out int _1)
	{
		return _0024JJb._0024vID(_1, _1, out _1);
	}

	public bool _0024VID(int _1, int _1, ClimbTowerCompletedWayPointEventParam _1, out int _1)
	{
		return _0024JJb._0024VID(_1, _1, _1, out _1);
	}

	public void _0024Kqd(int _1, int _1, ClimbTowerCompletedWayPointEventResult _1)
	{
		_0024JJb._0024Kqd(_1, _1, _1);
	}

	public bool _0024wID(int _1, int _1)
	{
		return _0024JJb._0024wID(_1, _1);
	}

	public bool _0024WID(int _1, out int _1)
	{
		return _0024JJb._0024WID(_1, out _1);
	}

	public void _0024xID(int _1, int _1)
	{
		_0024JJb._0024xID(_1, _1);
	}

	public int _0024XID(int _1)
	{
		return _0024JJb._0024XID(_1);
	}

	public int _0024yID(int _1)
	{
		return _0024JJb._0024yID(_1);
	}

	public bool _0024YID(int _1, out int _1)
	{
		return _0024JJb._0024YID(_1, out _1);
	}

	public void _0024zID(int _1)
	{
		_0024JJb._0024zID(_1);
	}

	public bool _0024LvD()
	{
		return _0024kJb._0024LvD();
	}

	public bool _0024mvD(JiuruTowerType _1)
	{
		return _0024kJb._0024mvD(_1);
	}

	public bool _0024MvD(JiuruTowerType _1, int _1, int _1, out int _1)
	{
		return _0024kJb._0024MvD(_1, _1, _1, out _1);
	}

	public bool _0024nvD(int _1, out int _1)
	{
		return _0024kJb._0024nvD(_1, out _1);
	}

	public bool _0024NvD(JiuruTowerType _1, int _1, out int _1)
	{
		return _0024kJb._0024NvD(_1, _1, out _1);
	}

	public bool _0024ovD(int _1)
	{
		return _0024kJb._0024ovD(_1);
	}

	public int _0024OvD(JiuruTowerType _1)
	{
		return _0024kJb._0024OvD(_1);
	}

	public int _0024pvD(JiuruTowerType _1)
	{
		return _0024kJb._0024pvD(_1);
	}

	public Dictionary<int, JiuruTowerFormationInfo> _0024PvD()
	{
		return _0024kJb._0024PvD();
	}

	public int _0024qvD(JiuruTowerType _1)
	{
		return _0024kJb._0024qvD(_1);
	}

	public int _0024QvD()
	{
		return _0024kJb._0024QvD();
	}

	public bool _0024lsd(LockedGameFunction _1, int _1, string _1 = null)
	{
		return m_compFuncLockBase._0024lsd(_1, _1, _1);
	}

	public List<int> _0024GiD(int _1, int _1)
	{
		return _0024Jjb._0024GiD(_1, _1);
	}

	public bool _0024hiD(int _1, int _1, int _1, out int _1)
	{
		return _0024Jjb._0024hiD(_1, _1, _1, out _1);
	}

	public bool _0024CiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024CiD(_1, _1, out _1);
	}

	public bool _0024diD(int _1, int _1, out int _1, out int _1)
	{
		return _0024Jjb._0024diD(_1, _1, out _1, out _1);
	}

	public bool _0024DiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024DiD(_1, _1, out _1);
	}

	public bool _0024eiD(int _1, int _1, out int _1)
	{
		return _0024Jjb._0024eiD(_1, _1, out _1);
	}

	public bool _0024EiD(int _1, int _1, int _1, out int _1)
	{
		return _0024Jjb._0024EiD(_1, _1, _1, out _1);
	}

	public bool _0024fiD(int _1, int _1, int _1, IEnumerable<BagItem> _1, out int _1)
	{
		return _0024Jjb._0024fiD(_1, _1, _1, _1, out _1);
	}

	public List<int> _0024FiD(int _1, int _1, int _1)
	{
		return _0024Jjb._0024FiD(_1, _1, _1);
	}

	public ConfigDataStarCrystalCondense _0024giD(int _1, StarCrystalSlotType _1, int _1)
	{
		return _0024Jjb._0024giD(_1, _1, _1);
	}

	public IEnumerable<int> _0024mhD()
	{
		return _0024Jjb._0024mhD();
	}

	public bool _0024lhD(int _1, out int _1)
	{
		return _0024Jjb._0024lhD(_1, out _1);
	}

	public bool _0024LhD(int _1, out int _1)
	{
		return _0024Jjb._0024LhD(_1, out _1);
	}

	public IEnumerable<int> _0024WhD()
	{
		return _0024Jjb._0024WhD();
	}

	public bool _0024xhD(int _1)
	{
		return _0024Jjb._0024xhD(_1);
	}

	public bool _0024XhD(int _1)
	{
		return _0024Jjb._0024XhD(_1);
	}

	public bool _0024rvD(Dictionary<int, int> _1, out int _1, int _1)
	{
		return _0024AJb._0024rvD(_1, out _1, _1);
	}

	public void _0024RvD(int _1, int _1, int _1, out int _1, out int _1)
	{
		_0024AJb._0024RvD(_1, _1, _1, out _1, out _1);
	}

	public void _0024svD(Dictionary<int, int> _1, int _1)
	{
		_0024AJb._0024svD(_1, _1);
	}

	public bool _0024SvD(OperationalActivityType _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024AJb._0024SvD(_1, out _1, _1);
	}

	public bool _0024tvD(int _1, out int _1, ActivtyOpenLimitFlag _1)
	{
		return _0024AJb._0024tvD(_1, out _1, _1);
	}

	public GameFunctionType _0024TvD(OperationalActivityType _1)
	{
		return _0024AJb._0024TvD(_1);
	}

	public bool _0024uvD(int _1, out int _1)
	{
		return _0024AJb._0024uvD(_1, out _1);
	}

	public bool _0024UvD(ulong _1, int _1, int _1, out int _1)
	{
		return _0024AJb._0024UvD(_1, _1, _1, out _1);
	}

	public void _0024vvD(ulong _1, int _1, int _1)
	{
		_0024AJb._0024vvD(_1, _1, _1);
	}

	public UTuple<bool, int> _0024VvD(MultiDropFuncType _1)
	{
		return _0024AJb._0024VvD(_1);
	}

	public int _0024wvD(int _1)
	{
		return _0024AJb._0024wvD(_1);
	}

	public List<LinearGiftItem> _0024WvD(ulong _1)
	{
		return _0024AJb._0024WvD(_1);
	}

	public void _0024xvD(int _1, int _1, int _1, int _1, int _1)
	{
		_0024AJb._0024xvD(_1, _1, _1, _1, _1);
	}

	public void _0024XvD()
	{
		_0024AJb._0024XvD();
	}

	public bool _0024mpD(int _1, out int _1)
	{
		return _0024lJb._0024mpD(_1, out _1);
	}

	public FundInfo _0024npD()
	{
		return _0024lJb._0024npD();
	}

	public int _0024yvD()
	{
		return _0024KJb._0024yvD();
	}

	public bool _0024YvD(GuildBattleSetDefFormationInfo _1, out int _1)
	{
		return _0024KJb._0024YvD(_1, out _1);
	}

	public bool _0024zvD(GuildBattleAttackBattleInfo _1, out int _1)
	{
		return _0024KJb._0024zvD(_1, out _1);
	}

	public void _0024ZvD(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024KJb._0024ZvD(_1, _1);
	}

	public bool _0024aVD(GuildBattleAttackBattleInfo _1, out int _1)
	{
		return _0024KJb._0024aVD(_1, out _1);
	}

	public void _0024AVD(int _1, GuildBattleAttackBattleInfo _1)
	{
		_0024KJb._0024AVD(_1, _1);
	}

	public void _0024bVD(ulong _1, bool _1, List<int> _1, int _1)
	{
		_0024KJb._0024bVD(_1, _1, _1, _1);
	}

	public GuildBattleAttackBattleInfo _0024BVD()
	{
		return _0024KJb._0024BVD();
	}

	public bool _0024cVD(GuildBattlePVEBattleInfo _1, out int _1)
	{
		return _0024KJb._0024cVD(_1, out _1);
	}

	public void _0024CVD(int _1, GuildBattlePVEBattleInfo _1)
	{
		_0024KJb._0024CVD(_1, _1);
	}

	public void _0024dVD(bool _1, int _1, int _1, List<int> _1)
	{
		_0024KJb._0024dVD(_1, _1, _1, _1);
	}

	public GuildBattlePVEBattleInfo _0024DVD()
	{
		return _0024KJb._0024DVD();
	}

	public void _0024eVD(GuildBattleSetDefFormationInfo _1)
	{
		_0024KJb._0024eVD(_1);
	}

	public GuildBattleSetDefFormationInfo _0024EVD()
	{
		return _0024KJb._0024EVD();
	}

	public int _0024fVD()
	{
		return _0024KJb._0024fVD();
	}

	public int _0024FVD()
	{
		return _0024KJb._0024FVD();
	}

	public int _0024gVD(int _1)
	{
		return _0024KJb._0024gVD(_1);
	}

	public void _0024GVD()
	{
		_0024KJb._0024GVD();
	}

	public bool _0024hVD(int _1, out int _1, out int _1, out int _1)
	{
		return _0024KJb._0024hVD(_1, out _1, out _1, out _1);
	}

	public T _0024HVD<T>(HomeBuildingType _1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024HVD<T>(_1);
	}

	public T _0024iVD<T>(int _1) where T : class, IHomeBuilding
	{
		return m_compHomeBase._0024iVD<T>(_1);
	}

	public bool _0024IVD(int _1, out int _1)
	{
		return m_compHomeBase._0024IVD(_1, out _1);
	}

	public void _0024jVD(int _1)
	{
		m_compHomeBase._0024jVD(_1);
	}

	public bool _0024JVD(int _1, out int _1)
	{
		return m_compHomeBase._0024JVD(_1, out _1);
	}

	public bool _0024kVD(int _1, out int _1)
	{
		return m_compHomeBase._0024kVD(_1, out _1);
	}

	public void _0024KVD(int _1)
	{
		m_compHomeBase._0024KVD(_1);
	}

	public HomeSceneCustsomizeObjectInfo _0024lVD(HomeSceneCustsomizePosType _1)
	{
		return m_compHomeBase._0024lVD(_1);
	}

	public IEnumerable<KeyValuePair<HomeSceneCustsomizePosType, HomeSceneCustsomizeObjectInfo>> _0024LVD()
	{
		return m_compHomeBase._0024LVD();
	}

	public bool _0024mVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		return m_compHomeBase._0024mVD(_1, _1, _1, out _1);
	}

	public bool _0024MVD(HomeSceneCustsomizePosType _1, HomeSceneCustsomizeObjectType _1, long _1, out int _1)
	{
		return m_compHomeBase._0024MVD(_1, _1, _1, out _1);
	}

	public bool _0024nVD(HomeSceneCustsomizePosType _1, out int _1)
	{
		return m_compHomeBase._0024nVD(_1, out _1);
	}

	public void _0024NVD(IEnumerable<int> _1)
	{
		m_compHomeBase._0024NVD(_1);
	}

	public void _0024oVD(HomeSceneCustsomizePosType _1)
	{
		m_compHomeBase._0024oVD(_1);
	}

	public IEnumerable<int> _0024OVD()
	{
		return m_compHomeBase._0024OVD();
	}

	public IEnumerable<int> _0024pVD()
	{
		return m_compHomeBase._0024pVD();
	}

	public MusicGameSongInfo _0024PVD(int _1)
	{
		return m_compHomeBase._0024PVD(_1);
	}

	public void _0024qVD(MusicGameSongPlayResult _1)
	{
		m_compHomeBase._0024qVD(_1);
	}

	public int _0024QVD()
	{
		return m_compHomeBase._0024QVD();
	}

	public bool _0024rVD(int _1, out int _1)
	{
		return m_compHomeBase._0024rVD(_1, out _1);
	}

	public bool _0024RVD(out int _1)
	{
		return m_compHomeBase._0024RVD(out _1);
	}

	public bool _0024sVD(out int _1)
	{
		return m_compHomeBase._0024sVD(out _1);
	}

	public bool _0024SVD(int _1, List<HomeAutoTravelData> _1, out int _1)
	{
		return m_compHomeBase._0024SVD(_1, _1, out _1);
	}

	public bool _0024tVD(out int _1)
	{
		return m_compHomeBase._0024tVD(out _1);
	}

	public HomeAutoData _0024TVD()
	{
		return m_compHomeBase._0024TVD();
	}

	public List<int> _0024uVD()
	{
		return m_compHomeBase._0024uVD();
	}

	public bool _0024UVD()
	{
		return m_compHomeBase._0024UVD();
	}

	public bool _0024vVD(int _1, out int _1)
	{
		return m_compHomeBase._0024vVD(_1, out _1);
	}

	public int _0024VVD()
	{
		return m_compHomeBase._0024VVD();
	}

	public bool _0024wVD(int _1, int _1, bool _1)
	{
		return m_compHomeBase._0024wVD(_1, _1, _1);
	}

	public int _0024WVD(int _1)
	{
		return m_compHomeBase._0024WVD(_1);
	}

	public bool _0024xVD(int _1, BagItem _1, out int _1)
	{
		return m_compHomeBase._0024xVD(_1, _1, out _1);
	}

	public int _0024XVD()
	{
		return m_compHomeBase._0024XVD();
	}

	public void _0024yVD(int _1, BagItem _1)
	{
		m_compHomeBase._0024yVD(_1, _1);
	}

	public int _0024YVD(int _1, BagItem _1)
	{
		return m_compHomeBase._0024YVD(_1, _1);
	}

	public bool _0024zVD(int _1, out int _1)
	{
		return m_compHomeBase._0024zVD(_1, out _1);
	}

	public void _0024ZVD(int _1, int _1)
	{
		m_compHomeBase._0024ZVD(_1, _1);
	}

	public bool _0024awD(int _1, out int _1)
	{
		return m_compHomeBase._0024awD(_1, out _1);
	}

	public void _0024AwD(int _1)
	{
		m_compHomeBase._0024AwD(_1);
	}

	public void _0024bwD(int _1)
	{
		m_compHomeBase._0024bwD(_1);
	}

	public bool _0024BwD(int _1, out int _1)
	{
		return m_compHomeBase._0024BwD(_1, out _1);
	}

	public void _0024cwD(out List<BagItem> _1)
	{
		m_compHomeBase._0024cwD(out _1);
	}

	public IEnumerable<int> _0024CwD()
	{
		return m_compHomeBase._0024CwD();
	}

	public bool _0024dwD(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024dwD(_1, _1, _1, out _1);
	}

	public void _0024DwD(int _1, int _1, out List<BagItem> _1, List<HomeCookingSeasoningType> _1)
	{
		m_compHomeBase._0024DwD(_1, _1, out _1, _1);
	}

	public bool _0024ewD(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024ewD(_1, _1, out _1);
	}

	public void _0024EwD(int _1, int _1, out List<BagItem> _1)
	{
		m_compHomeBase._0024EwD(_1, _1, out _1);
	}

	public int _0024fwD(int _1)
	{
		return m_compHomeBase._0024fwD(_1);
	}

	public void _0024hkD(IRectificationFuncParamProvider _1)
	{
		m_rectificationFuncParamContainer._0024hkD(_1);
	}

	public int _0024HkD(RectificationFunctionType _1, int _1 = 0, int _1 = 0)
	{
		return m_rectificationFuncParamContainer._0024HkD(_1, _1, _1);
	}

	public void _0024FwD(List<PlantInfo> _1)
	{
		m_compHomeBase._0024FwD(_1);
	}

	public bool _0024gwD(int _1, int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024gwD(_1, _1, _1, out _1);
	}

	public DateTime _0024GwD(int _1, DateTime _1)
	{
		return m_compHomeBase._0024GwD(_1, _1);
	}

	public PlantInfo _0024hwD(int _1, int _1, int _1, DateTime _1, DateTime _1)
	{
		return m_compHomeBase._0024hwD(_1, _1, _1, _1, _1);
	}

	public bool _0024HwD(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024HwD(_1, _1, out _1);
	}

	public void _0024iwD(int _1, int _1)
	{
		m_compHomeBase._0024iwD(_1, _1);
	}

	public bool _0024IwD(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024IwD(_1, _1, out _1);
	}

	public void _0024jwD(int _1, int _1)
	{
		m_compHomeBase._0024jwD(_1, _1);
	}

	public List<ItemInfo> _0024JwD(int _1, int _1)
	{
		return m_compHomeBase._0024JwD(_1, _1);
	}

	public bool _0024kwD(int _1, int _1, out int _1)
	{
		return m_compHomeBase._0024kwD(_1, _1, out _1);
	}

	public void _0024KwD(int _1, int _1)
	{
		m_compHomeBase._0024KwD(_1, _1);
	}

	public List<int> _0024lwD()
	{
		return m_compHomeBase._0024lwD();
	}

	public List<int> _0024LwD(int _1)
	{
		return m_compHomeBase._0024LwD(_1);
	}

	public bool _0024mwD()
	{
		return m_compHomeBase._0024mwD();
	}

	public bool _0024MwD()
	{
		return m_compHomeBase._0024MwD();
	}

	public List<int> _0024nwD()
	{
		return m_compHomeBase._0024nwD();
	}

	public bool _0024NwD(int _1, int _1, out int _1, out List<int> _1)
	{
		return m_compHomeBase._0024NwD(_1, _1, out _1, out _1);
	}

	public bool _0024owD(out int _1, out List<int> _1, out List<int> _1)
	{
		return m_compHomeBase._0024owD(out _1, out _1, out _1);
	}

	public bool _0024OwD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return m_compHomeBase._0024OwD(_1, _1, _1, out _1);
	}

	public bool _0024pwD(int _1, out int _1)
	{
		return m_compHomeBase._0024pwD(_1, out _1);
	}

	public bool _0024PwD(int _1, out int _1)
	{
		return m_compHomeBase._0024PwD(_1, out _1);
	}

	public void _0024qwD(HomeTravelInfo _1, bool _1)
	{
		m_compHomeBase._0024qwD(_1, _1);
	}

	public bool _0024QwD(int _1, out int _1)
	{
		return m_compHomeBase._0024QwD(_1, out _1);
	}

	public void _0024rwD(int _1)
	{
		m_compHomeBase._0024rwD(_1);
	}

	public bool _0024RwD(int _1, out int _1)
	{
		return m_compHomeBase._0024RwD(_1, out _1);
	}

	public void _0024swD(int _1)
	{
		m_compHomeBase._0024swD(_1);
	}

	public int _0024SwD(List<int> _1, List<int> _1)
	{
		return m_compHomeBase._0024SwD(_1, _1);
	}

	public List<ItemInfo> _0024twD(int _1, int _1, List<int> _1)
	{
		return m_compHomeBase._0024twD(_1, _1, _1);
	}

	public int _0024TwD()
	{
		return m_compHomeBase._0024TwD();
	}

	public List<ItemInfo> _0024uwD(bool _1, HomeTravelInfo _1, DateTime _1)
	{
		return m_compHomeBase._0024uwD(_1, _1, _1);
	}

	public double _0024UwD(int _1, List<int> _1, List<int> _1)
	{
		return m_compHomeBase._0024UwD(_1, _1, _1);
	}

	public int _0024vwD(int _1)
	{
		return m_compHomeBase._0024vwD(_1);
	}

	public bool _0024VwD()
	{
		return m_compHomeBase._0024VwD();
	}

	public bool _0024wwD(List<int> _1, out int _1, out int _1, out int _1)
	{
		return m_compHomeBase._0024wwD(_1, out _1, out _1, out _1);
	}

	public int _0024WwD(List<int> _1)
	{
		return m_compHomeBase._0024WwD(_1);
	}

	public IEnumerable<HomeTravelCharacterInfo> _0024xwD()
	{
		return m_compHomeBase._0024xwD();
	}

	public void _0024ukd(Action<IEnumerable<int>> _1)
	{
		_0024ijb._0024ukd(_1);
	}

	public void _0024Ukd(Action<IEnumerable<int>> _1)
	{
		_0024ijb._0024Ukd(_1);
	}

	public void _0024vkd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ijb._0024vkd(_1);
	}

	public void _0024Vkd(Action<IEnumerable<BagItem>> _1)
	{
		_0024ijb._0024Vkd(_1);
	}

	public void _0024wkd(Action<int, int> _1)
	{
		_0024ijb._0024wkd(_1);
	}

	public void _0024Wkd(Action<int, int> _1)
	{
		_0024ijb._0024Wkd(_1);
	}

	public void _0024xkd(Action _1)
	{
		_0024ijb._0024xkd(_1);
	}

	public void _0024Xkd(Action<AppointCompleteInfo> _1)
	{
		_0024ijb._0024Xkd(_1);
	}

	public void _0024ykd(Action<AppointCompleteInfo> _1)
	{
		_0024ijb._0024ykd(_1);
	}

	public void _0024Ykd(Action<int, bool> _1)
	{
		_0024ijb._0024Ykd(_1);
	}

	public void _0024zkd(Action<int, bool> _1)
	{
		_0024ijb._0024zkd(_1);
	}

	public int _0024OdD()
	{
		return m_compBaoQingTianBase._0024OdD();
	}

	public BaoQingTianCaseInfo _0024pdD(int _1)
	{
		return m_compBaoQingTianBase._0024pdD(_1);
	}

	public bool _0024PdD(int _1, int _1, List<int> _1, out int _1)
	{
		return m_compBaoQingTianBase._0024PdD(_1, _1, _1, out _1);
	}

	public void _0024qdD(int _1, int _1)
	{
		m_compBaoQingTianBase._0024qdD(_1, _1);
	}

	public bool _0024QdD(int _1, out int _1)
	{
		return m_compBaoQingTianBase._0024QdD(_1, out _1);
	}

	public void _0024rdD(int _1, List<int> _1, bool _1)
	{
		m_compBaoQingTianBase._0024rdD(_1, _1, _1);
	}

	public bool _0024RdD(int _1)
	{
		return m_compBaoQingTianBase._0024RdD(_1);
	}

	public bool _0024sdD(int _1, out int _1)
	{
		return m_compBaoQingTianBase._0024sdD(_1, out _1);
	}

	public bool _0024EfD(int _1, out int _1)
	{
		return _0024LJb._0024EfD(_1, out _1);
	}

	public void _0024ffD(int _1)
	{
		_0024LJb._0024ffD(_1);
	}

	public bool _0024FfD(int _1, out int _1)
	{
		return _0024LJb._0024FfD(_1, out _1);
	}

	public void _0024gfD(int _1)
	{
		_0024LJb._0024gfD(_1);
	}

	public void _0024Tpd(bool _1, int _1, bool _1, BattleResultStatInfo _1)
	{
		_0024LJb._0024Tpd(_1, _1, _1, _1);
	}

	public void _0024hfD(int _1)
	{
		_0024LJb._0024hfD(_1);
	}

	public BossChallengeExEntryInfo _0024HfD(int _1)
	{
		return _0024LJb._0024HfD(_1);
	}

	public BossChallengeExResultScoreInfo _0024GfD(int _1, bool _1)
	{
		return _0024LJb._0024GfD(_1, _1);
	}

	public bool _0024ifD(int _1, bool _1, bool _1, List<int> _1, out int _1)
	{
		return _0024LJb._0024ifD(_1, _1, _1, _1, out _1);
	}

	public IEnumerable<int> _0024IfD(int _1)
	{
		return _0024LJb._0024IfD(_1);
	}

	public bool _0024sjD(int _1, out int _1, out bool _1)
	{
		return _0024mJb._0024sjD(_1, out _1, out _1);
	}

	public bool _0024SjD(CliqueChallengeEventInfo _1, out int _1)
	{
		return _0024mJb._0024SjD(_1, out _1);
	}

	public bool _0024tjD(List<CliqueChallengeEventInfo> _1, out int _1)
	{
		return _0024mJb._0024tjD(_1, out _1);
	}

	public bool _0024pjD(int _1, int _1, out int _1)
	{
		return _0024mJb._0024pjD(_1, _1, out _1);
	}

	public bool _0024PjD(List<CliqueChallengeCliqueType> _1, int _1, out int _1)
	{
		return _0024mJb._0024PjD(_1, _1, out _1);
	}

	public bool _0024qjD(out int _1)
	{
		return _0024mJb._0024qjD(out _1);
	}

	public void _0024oqd(int _1, int _1, out bool _1, out List<BagItem> _1)
	{
		_0024mJb._0024oqd(_1, _1, out _1, out _1);
	}

	public int _0024QjD(CliqueChallengeCliqueType _1, bool _1)
	{
		return _0024mJb._0024QjD(_1, _1);
	}

	public bool _0024rjD(int _1, List<int> _1, out int _1)
	{
		return _0024mJb._0024rjD(_1, _1, out _1);
	}

	public bool _0024RjD(int _1, List<int> _1, out int _1)
	{
		return _0024mJb._0024RjD(_1, _1, out _1);
	}

	public int _0024TjD(int _1)
	{
		return _0024mJb._0024TjD(_1);
	}

	public bool _0024ujD(int _1, IList<int> _1, out int _1)
	{
		return _0024mJb._0024ujD(_1, _1, out _1);
	}

	public int _0024UjD(int _1, IList<int> _1)
	{
		return _0024mJb._0024UjD(_1, _1);
	}

	public void _0024vjD()
	{
		_0024mJb._0024vjD();
	}

	public void _0024VjD(int _1)
	{
		_0024mJb._0024VjD(_1);
	}

	public ICliqueChallenge _0024wjD()
	{
		return _0024mJb._0024wjD();
	}

	public int _0024WjD()
	{
		return _0024mJb._0024WjD();
	}

	public int _0024xjD()
	{
		return _0024mJb._0024xjD();
	}

	public int _0024XjD()
	{
		return _0024mJb._0024XjD();
	}

	public int _0024yjD()
	{
		return _0024mJb._0024yjD();
	}

	public ConfigDataCliqueChallengeSMatchInfo _0024YjD()
	{
		return _0024mJb._0024YjD();
	}

	public int _0024zjD(CliqueChallengeCliqueType _1)
	{
		return _0024mJb._0024zjD(_1);
	}

	public int _0024ZjD(CliqueChallengeCliqueType _1, int _1)
	{
		return _0024mJb._0024ZjD(_1, _1);
	}

	public bool _0024aJD(int _1, int _1, int _1, out int _1)
	{
		return _0024mJb._0024aJD(_1, _1, _1, out _1);
	}

	public List<ConfigDataCliqueChallengeSMatchChallengeInfo> _0024AJD()
	{
		return _0024mJb._0024AJD();
	}

	public bool _0024bJD(int _1, int _1, out int _1)
	{
		return _0024mJb._0024bJD(_1, _1, out _1);
	}

	public int _0024BJD()
	{
		return _0024mJb._0024BJD();
	}

	public bool _0024cJD(CliqueChallengeCliqueType _1)
	{
		return _0024mJb._0024cJD(_1);
	}

	public bool _0024CJD(CliqueChallengeCliqueType _1)
	{
		return _0024mJb._0024CJD(_1);
	}

	public bool _0024SAD()
	{
		return _0024MJb._0024SAD();
	}

	public T _0024tAD<T>(int _1) where T : IAbysslChallengeLevelBase
	{
		return _0024MJb._0024tAD<T>(_1);
	}

	public IEnumerable<T> _0024TAD<T>() where T : IAbysslChallengeLevelBase
	{
		return _0024MJb._0024TAD<T>();
	}

	public int _0024uAD()
	{
		return _0024MJb._0024uAD();
	}

	public int _0024UAD()
	{
		return _0024MJb._0024UAD();
	}

	public void _0024XAD(AbysslChallengeOpenLevelInfo _1)
	{
		_0024MJb._0024XAD(_1);
	}

	public bool _0024yAD(int _1, out int _1)
	{
		return _0024MJb._0024yAD(_1, out _1);
	}

	public bool _0024YAD(int _1, out int _1)
	{
		return _0024MJb._0024YAD(_1, out _1);
	}

	public void _0024zAD(int _1)
	{
		_0024MJb._0024zAD(_1);
	}

	public void _0024ZAD(int _1, BattleRecord _1, BattleResultStatInfo _1)
	{
		_0024MJb._0024ZAD(_1, _1, _1);
	}

	public bool _0024abD(int _1, int _1, out int _1)
	{
		return _0024MJb._0024abD(_1, _1, out _1);
	}

	public void _0024AbD(int _1, int _1)
	{
		_0024MJb._0024AbD(_1, _1);
	}

	public void _0024DbD(AbyssChallengeRoundGlobalInfo _1)
	{
		_0024MJb._0024DbD(_1);
	}

	public AbyssChallengeRoundInfo _0024ebD()
	{
		return _0024MJb._0024ebD();
	}

	public bool _0024EbD(int _1, bool _1, out int _1)
	{
		return _0024MJb._0024EbD(_1, _1, out _1);
	}

	public bool _0024fbD(int _1, int _1, int _1, out int _1)
	{
		return _0024MJb._0024fbD(_1, _1, _1, out _1);
	}

	public IEnumerable<int> _0024HbD()
	{
		return _0024MJb._0024HbD();
	}

	public int _0024FbD()
	{
		return _0024MJb._0024FbD();
	}

	public int _0024gbD(bool _1)
	{
		return _0024MJb._0024gbD(_1);
	}

	public bool _0024ibD(int _1, out int _1)
	{
		return _0024MJb._0024ibD(_1, out _1);
	}

	public int _0024hbD(int _1)
	{
		return _0024MJb._0024hbD(_1);
	}

	public bool _0024JbD(int _1, int _1, out int _1)
	{
		return _0024MJb._0024JbD(_1, _1, out _1);
	}

	public WeekDropInfo _0024IbD(ConfigDataAbysslChallengeSweepInfo _1, DateTime _1)
	{
		return _0024MJb._0024IbD(_1, _1);
	}

	public int _0024jbD()
	{
		return _0024MJb._0024jbD();
	}

	public IReadOnlyRaffle GetReadOnlyRaffle()
	{
		return _0024nJb.GetReadOnlyRaffle();
	}

	public Raffle GetRaffle()
	{
		return _0024nJb.GetRaffle();
	}

	public IReadOnlyPinBallSlotMachine GetReadOnlyPinBallSlotMachineById(int _1)
	{
		return _0024nJb.GetReadOnlyPinBallSlotMachineById(_1);
	}

	public bool CanDrawFromPinBallSlotMachine(int _1, int _1, int _1, out int _1)
	{
		return _0024nJb.CanDrawFromPinBallSlotMachine(_1, _1, _1, out _1);
	}

	public bool _0024XwD(int _1, out int _1)
	{
		return _0024NJb._0024XwD(_1, out _1);
	}

	public bool _0024ywD(int _1, out int _1)
	{
		return _0024NJb._0024ywD(_1, out _1);
	}

	public bool _0024YwD(int _1, out int _1)
	{
		return _0024NJb._0024YwD(_1, out _1);
	}

	public bool _0024zwD(int _1)
	{
		return _0024NJb._0024zwD(_1);
	}

	public bool _0024ZwD(int _1, List<BagItem> _1, out int _1)
	{
		return _0024NJb._0024ZwD(_1, _1, out _1);
	}

	public int _0024aWD()
	{
		return _0024NJb._0024aWD();
	}

	public List<JewelryPlanInfo> _0024AWD(int _1)
	{
		return _0024oJb._0024AWD(_1);
	}

	public JewelryPlanInfo _0024bWD(int _1)
	{
		throw new NotImplementedException();
	}

	public JewelryPlanInfo _0024BWD(int _1, int _1)
	{
		return _0024oJb._0024BWD(_1, _1);
	}

	public bool _0024cWD(JewelryPlanInfo _1, out int _1)
	{
		return _0024oJb._0024cWD(_1, out _1);
	}

	public bool _0024CWD(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024dWD(int _1, int _1, out int _1)
	{
		return _0024oJb._0024dWD(_1, _1, out _1);
	}

	public MinBattlePowerCharJewelryInfo _0024DWD(List<InstanceBagItem> _1)
	{
		return _0024oJb._0024DWD(_1);
	}

	public InstanceBagItem _0024eWD(List<InstanceBagItem> _1)
	{
		return _0024oJb._0024eWD(_1);
	}

	public TianDiZhanJiEntryInfo _0024EWD(int _1)
	{
		return _0024OJb._0024EWD(_1);
	}

	public TianDiZhanJiChallengeLevelInfo _0024fWD(int _1)
	{
		return _0024OJb._0024fWD(_1);
	}

	public IEnumerable<int> _0024FWD()
	{
		return _0024OJb._0024FWD();
	}

	public bool _0024gWD(int _1, int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024OJb._0024gWD(_1, _1, _1, out _1);
	}

	public bool _0024GWD(int _1, out int _1)
	{
		return _0024OJb._0024GWD(_1, out _1);
	}

	public List<TianDiJourneyMilestoneItem> _0024hWD(DateTime _1, DateTime _1)
	{
		return _0024pJb._0024hWD(_1, _1);
	}

	public int _0024HWD(int _1)
	{
		return _0024pJb._0024HWD(_1);
	}

	public TearlessGateGridInfo _0024iWD(Grid2D _1)
	{
		return _0024PJb._0024iWD(_1);
	}

	public bool _0024IWD(int _1, List<int> _1, out int _1)
	{
		return _0024PJb._0024IWD(_1, _1, out _1);
	}

	public bool _0024jWD(out int _1)
	{
		return _0024PJb._0024jWD(out _1);
	}

	public bool _0024JWD(Grid2D _1, out int _1)
	{
		return _0024PJb._0024JWD(_1, out _1);
	}

	public bool _0024kWD(Grid2D _1, int _1, int _1, out int _1)
	{
		return _0024PJb._0024kWD(_1, _1, _1, out _1);
	}

	public bool _0024KWD(Grid2D _1, List<int> _1, int _1, out int _1)
	{
		return _0024PJb._0024KWD(_1, _1, _1, out _1);
	}

	public bool _0024lWD(out int _1)
	{
		return _0024PJb._0024lWD(out _1);
	}

	public bool _0024LWD(Grid2D _1, out int _1)
	{
		return _0024PJb._0024LWD(_1, out _1);
	}

	public bool _0024mWD(Grid2D _1, out int _1)
	{
		return _0024PJb._0024mWD(_1, out _1);
	}

	public HashSet<int> _0024MWD()
	{
		return _0024PJb._0024MWD();
	}

	public int _0024nWD()
	{
		return _0024PJb._0024nWD();
	}

	public int _0024NWD()
	{
		return _0024PJb._0024NWD();
	}

	public bool _0024oWD(Grid2D _1, int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		return _0024PJb._0024oWD(_1, _1, _1, out _1, out _1);
	}

	public bool _0024OWD(out int _1)
	{
		return _0024PJb._0024OWD(out _1);
	}

	public bool _0024pWD(out int _1)
	{
		return _0024PJb._0024pWD(out _1);
	}

	public bool _0024PWD(int _1, int _1, out TearlessGateStoreItem _1, out int _1)
	{
		return _0024PJb._0024PWD(_1, _1, out _1, out _1);
	}

	public int _0024qWD(int _1)
	{
		return _0024PJb._0024qWD(_1);
	}

	public int _0024QWD()
	{
		return _0024PJb._0024QWD();
	}

	public bool _0024rWD(int _1)
	{
		return _0024PJb._0024rWD(_1);
	}

	public TearlessGateMonster _0024RWD(Grid2D _1)
	{
		return _0024PJb._0024RWD(_1);
	}

	public bool _0024sWD(int _1, Grid2D _1, out int _1)
	{
		return _0024PJb._0024sWD(_1, _1, out _1);
	}

	public int _0024SWD(int _1)
	{
		return _0024PJb._0024SWD(_1);
	}

	public int _0024tWD()
	{
		return _0024PJb._0024tWD();
	}

	public List<int> _0024ulD()
	{
		return _0024qJb._0024ulD();
	}

	public bool _0024UlD(int _1)
	{
		return _0024qJb._0024UlD(_1);
	}

	public bool _0024vlD(int _1, bool _1, out int _1)
	{
		return _0024qJb._0024vlD(_1, _1, out _1);
	}

	public List<DunHuangMuralRegionInfo> _0024VlD(int _1)
	{
		return _0024qJb._0024VlD(_1);
	}

	public bool _0024wlD(int _1, List<DunHuangMuralRegionInfo> _1, out int _1)
	{
		return _0024qJb._0024wlD(_1, _1, out _1);
	}

	public bool _0024WlD(int _1, out int _1)
	{
		return _0024qJb._0024WlD(_1, out _1);
	}

	public bool _0024xlD(int _1)
	{
		return _0024qJb._0024xlD(_1);
	}

	public bool _0024kOD(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024QJb._0024kOD(_1, _1, _1, out _1);
	}

	public int _0024KOD()
	{
		return _0024QJb._0024KOD();
	}

	public int _0024lOD()
	{
		return _0024QJb._0024lOD();
	}

	public int _0024LOD(int _1)
	{
		return _0024QJb._0024LOD(_1);
	}

	public int _0024mOD()
	{
		return _0024QJb._0024mOD();
	}

	public Dictionary<int, int> _0024MOD()
	{
		return _0024QJb._0024MOD();
	}

	public bool _0024JcD(int _1, out int _1)
	{
		return _0024sJb._0024JcD(_1, out _1);
	}

	public bool _0024TWD(int _1, int _1, out int _1)
	{
		return _0024SJb._0024TWD(_1, _1, out _1);
	}

	public bool _0024uWD(int _1, int _1)
	{
		return _0024SJb._0024uWD(_1, _1);
	}

	public bool _0024UWD(int _1, int _1, out int _1)
	{
		return _0024uJb._0024UWD(_1, _1, out _1);
	}

	public bool _0024vWD(int _1)
	{
		return _0024uJb._0024vWD(_1);
	}

	public bool _0024VWD(int _1, out int _1)
	{
		return _0024xJb._0024VWD(_1, out _1);
	}

	public bool _0024wWD(int _1, out int _1)
	{
		return _0024xJb._0024wWD(_1, out _1);
	}

	public bool _0024WWD(int _1)
	{
		return _0024xJb._0024WWD(_1);
	}

	public IEnumerable<int> _0024xWD(RiftChapterDifficult _1, out int _1)
	{
		return _0024xJb._0024xWD(_1, out _1);
	}

	public DateTime _0024XWD(int _1)
	{
		return _0024xJb._0024XWD(_1);
	}

	public int _0024yWD(int _1)
	{
		return _0024xJb._0024yWD(_1);
	}

	public int _0024YWD(int _1)
	{
		return _0024xJb._0024YWD(_1);
	}

	public IEnumerable<int> _0024zWD(int _1)
	{
		return _0024xJb._0024zWD(_1);
	}

	public void _0024ZWD(int _1)
	{
		_0024xJb._0024ZWD(_1);
	}

	public bool _0024axD(int _1, out int _1)
	{
		return _0024xJb._0024axD(_1, out _1);
	}

	public bool _0024gAD(int _1, out int _1)
	{
		return _0024ZJb._0024gAD(_1, out _1);
	}

	public bool _0024GAD(int _1, int _1, out int _1)
	{
		return _0024ZJb._0024GAD(_1, _1, out _1);
	}

	public bool _0024hAD(int _1, out int _1)
	{
		return _0024ZJb._0024hAD(_1, out _1);
	}

	public bool _0024xJD(int _1, out int _1)
	{
		return _0024akb._0024xJD(_1, out _1);
	}

	public bool _0024XJD(int _1, out int _1)
	{
		return _0024akb._0024XJD(_1, out _1);
	}

	public bool _0024yJD(int _1, out int _1)
	{
		return _0024akb._0024yJD(_1, out _1);
	}

	public bool _0024YJD(int _1, out int _1)
	{
		return _0024akb._0024YJD(_1, out _1);
	}

	public bool _0024zJD(int _1, out int _1)
	{
		return _0024akb._0024zJD(_1, out _1);
	}

	public int _0024ZJD(int _1)
	{
		return _0024akb._0024ZJD(_1);
	}

	public IDictionary<int, int> _0024akD(int _1)
	{
		return _0024akb._0024akD(_1);
	}

	public bool _0024AkD(int _1, out int _1)
	{
		return _0024akb._0024AkD(_1, out _1);
	}

	public bool _0024PoD(int _1, out int _1)
	{
		return _0024Akb._0024PoD(_1, out _1);
	}

	public void _0024qoD(int _1)
	{
		_0024Akb._0024qoD(_1);
	}

	public bool _0024QoD(List<int> _1, int _1, out int _1)
	{
		return _0024Akb._0024QoD(_1, _1, out _1);
	}

	public IStaticActor _0024YND(int _1)
	{
		return _0024Akb._0024YND(_1);
	}

	public IEnumerable<IStaticActor> _0024zND()
	{
		return _0024Akb._0024zND();
	}

	public int _0024ZND()
	{
		return _0024Akb._0024ZND();
	}

	public IEnumerable<FengShenTrainingPropertyType> _0024XND(int _1)
	{
		return _0024Akb._0024XND(_1);
	}

	public IEnumerable<int> _0024yND(int _1)
	{
		return _0024Akb._0024yND(_1);
	}

	public bool _0024OoD(int _1, int _1, int _1, out int _1)
	{
		return _0024Akb._0024OoD(_1, _1, _1, out _1);
	}

	public void _0024poD(int _1, int _1, int _1)
	{
		_0024Akb._0024poD(_1, _1, _1);
	}

	public bool _0024KkD(IEnumerable<int> _1, out int _1)
	{
		return _0024bkb._0024KkD(_1, out _1);
	}

	public void _0024lkD(IEnumerable<int> _1)
	{
		_0024bkb._0024lkD(_1);
	}

	public bool _0024LkD(int _1, out int _1)
	{
		return _0024bkb._0024LkD(_1, out _1);
	}

	public void _0024mkD(int _1)
	{
		_0024bkb._0024mkD(_1);
	}

	public void _0024MkD(int _1, bool _1, List<int> _1)
	{
		_0024bkb._0024MkD(_1, _1, _1);
	}

	public IEnumerable<int> _0024nkD()
	{
		return _0024bkb._0024nkD();
	}

	public JiuRuProEntryInfo _0024AxD()
	{
		return _0024fkb._0024AxD();
	}

	public int _0024bxD()
	{
		return _0024fkb._0024bxD();
	}

	public int _0024tfD()
	{
		return _0024ekb._0024tfD();
	}

	public List<CharSimplestInfo> _0024TfD(List<int> _1)
	{
		return _0024ekb._0024TfD(_1);
	}

	public List<CharInstanceInfo> _0024ufD()
	{
		return _0024ekb._0024ufD();
	}

	public bool _0024UfD(List<int> _1, out int _1)
	{
		return _0024ekb._0024UfD(_1, out _1);
	}

	public bool _0024vfD(List<int> _1, out int _1)
	{
		return _0024ekb._0024vfD(_1, out _1);
	}

	public bool _0024VfD(int _1, bool _1, out int _1)
	{
		return _0024ekb._0024VfD(_1, _1, out _1);
	}

	public BotGameGSEntryInfo _0024wfD()
	{
		return _0024ekb._0024wfD();
	}

	public void _0024WfD(BotGameSeasonRedisInfo _1)
	{
		_0024ekb._0024WfD(_1);
	}

	public BotGameSeasonRedisInfo _0024xfD()
	{
		return _0024ekb._0024xfD();
	}

	public void _0024XfD(BotGameBottedInfo _1)
	{
		_0024ekb._0024XfD(_1);
	}

	public BotGameBottedInfo _0024yfD()
	{
		return _0024ekb._0024yfD();
	}

	public bool _0024YfD(int _1, out int _1)
	{
		return _0024ekb._0024YfD(_1, out _1);
	}

	public bool _0024zfD(out int _1)
	{
		return _0024ekb._0024zfD(out _1);
	}

	public bool _0024ZfD(int _1, out int _1)
	{
		return _0024ekb._0024ZfD(_1, out _1);
	}

	public bool _0024aFD(int _1, out int _1)
	{
		return _0024ekb._0024aFD(_1, out _1);
	}

	public bool _0024AFD(out int _1)
	{
		return _0024ekb._0024AFD(out _1);
	}

	public void _0024bFD(BotGameAidLogInfo _1)
	{
		_0024ekb._0024bFD(_1);
	}

	public List<BotGameAidLogInfo> _0024BFD()
	{
		return _0024ekb._0024BFD();
	}

	public ConfigDataCTriditionalStyleEntryInfo _0024DgD()
	{
		return _0024Dkb._0024DgD();
	}

	public CTriditionalStyleEntryInfo _0024egD(int _1)
	{
		return _0024Dkb._0024egD(_1);
	}

	public bool _0024EgD(int _1, int _1, int _1, out int _1)
	{
		return _0024Dkb._0024EgD(_1, _1, _1, out _1);
	}

	public int _0024fgD()
	{
		return _0024Ojb._0024Gfd(0);
	}

	public int _0024FgD()
	{
		return _0024Ojb._0024Gfd(1);
	}

	public bool _0024JGD(int _1, List<int> _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024Fkb._0024JGD(_1, _1, _1, out _1);
	}

	public bool _0024kGD(int _1, out int _1)
	{
		return _0024Fkb._0024kGD(_1, out _1);
	}

	public List<ConfigDataCelebrifyStoryOriginInfo> _0024lGD(int _1)
	{
		return _0024Fkb._0024lGD(_1);
	}

	public int _0024LGD(int _1)
	{
		return _0024Fkb._0024LGD(_1);
	}

	public int _0024mGD()
	{
		return _0024Fkb._0024mGD();
	}

	public CelebrityStoryEntryInfo _0024MGD()
	{
		return _0024Fkb._0024MGD();
	}

	public bool _0024okD()
	{
		return _0024tJb._0024okD();
	}

	public IStaticActor _0024OkD(int _1)
	{
		return _0024tJb._0024OkD(_1);
	}

	public IEnumerable<IStaticActor> _0024pkD()
	{
		return _0024tJb._0024pkD();
	}

	public bool _0024PkD(out int _1)
	{
		return _0024tJb._0024PkD(out _1);
	}

	public bool _0024qkD(out int _1)
	{
		return _0024tJb._0024qkD(out _1);
	}

	public bool _0024QkD(int _1, int _1, bool _1, out int _1)
	{
		return _0024tJb._0024QkD(_1, _1, _1, out _1);
	}

	public bool _0024rkD(int _1, int _1, bool _1, out int _1)
	{
		return _0024tJb._0024rkD(_1, _1, _1, out _1);
	}

	public bool _0024RkD(int _1, long _1, out int _1)
	{
		return _0024tJb._0024RkD(_1, _1, out _1);
	}

	public bool _0024skD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024tJb._0024skD(_1, _1, out _1);
	}

	public bool _0024SkD(int _1, long _1, int _1, out int _1)
	{
		return _0024tJb._0024SkD(_1, _1, _1, out _1);
	}

	public bool _0024tkD(int _1, long _1, out int _1)
	{
		return _0024tJb._0024tkD(_1, _1, out _1);
	}

	public bool _0024zlD(int _1, bool _1, out int _1)
	{
		return _0024zJb._0024zlD(_1, _1, out _1);
	}

	public bool _0024ZlD(int _1, out int _1)
	{
		return _0024zJb._0024ZlD(_1, out _1);
	}

	public bool _0024IMD(EquipSeparatorType _1, out int _1)
	{
		return _0024wJb._0024IMD(_1, out _1);
	}

	public bool _0024jMD(EquipSeparatorType _1, out int _1)
	{
		return _0024wJb._0024jMD(_1, out _1);
	}

	public bool _0024JMD(EquipSeparatorType _1, out int _1)
	{
		return _0024wJb._0024JMD(_1, out _1);
	}

	public bool _0024kMD(EquipSeparatorType _1, int _1, out int _1)
	{
		return _0024wJb._0024kMD(_1, _1, out _1);
	}

	public bool _0024KMD(EquipSeparatorType _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024wJb._0024KMD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024lMD(EquipSeparatorType _1, int _1, out int _1, out int _1, out List<int> _1, out List<int> _1)
	{
		return _0024wJb._0024lMD(_1, _1, out _1, out _1, out _1, out _1);
	}

	public bool _0024LMD(EquipSeparatorType _1, int _1)
	{
		return _0024wJb._0024LMD(_1, _1);
	}

	public bool _0024mMD(EquipSeparatorType _1, int _1, int _1, long _1, bool _1, out int _1)
	{
		return _0024wJb._0024mMD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024MMD(EquipSeparatorType _1, int _1, long _1, int _1, bool _1, out int _1)
	{
		return _0024wJb._0024MMD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024nMD(EquipSeparatorType _1, int _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024wJb._0024nMD(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024NMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024wJb._0024NMD(_1, _1, _1, out _1);
	}

	public bool _0024oMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024wJb._0024oMD(_1, _1, _1, out _1);
	}

	public bool _0024OMD(EquipSeparatorType _1, int _1, int _1, out int _1)
	{
		return _0024wJb._0024OMD(_1, _1, _1, out _1);
	}

	public bool _0024pMD(EquipSeparatorType _1, int _1, bool _1, ref int _1, int _1, out int _1)
	{
		return _0024wJb._0024pMD(_1, _1, _1, ref _1, _1, out _1);
	}

	public int _0024PMD(EquipSeparatorType _1, int _1)
	{
		return _0024wJb._0024PMD(_1, _1);
	}

	public InstanceBagItem _0024qMD(EquipSeparatorType _1, List<InstanceBagItem> _1)
	{
		return _0024wJb._0024qMD(_1, _1);
	}

	public IStaticActor _0024QMD(EquipSeparatorType _1, int _1)
	{
		return _0024wJb._0024QMD(_1, _1);
	}

	public List<int> _0024rMD(EquipSeparatorType _1)
	{
		return _0024wJb._0024rMD(_1);
	}

	public bool _0024QnD(IFaBaoActor _1, FaBaoCondInfo _1, out int _1)
	{
		return _0024rJb._0024QnD(_1, _1, out _1);
	}

	public bool _0024rnD(IFaBaoActor _1, List<FaBaoCondInfo> _1, out int _1)
	{
		return _0024rJb._0024rnD(_1, _1, out _1);
	}

	public bool _0024fnD(out int _1)
	{
		return _0024rJb._0024fnD(out _1);
	}

	public bool _0024FnD(out int _1)
	{
		return _0024rJb._0024FnD(out _1);
	}

	public IEnumerable<IFaBaoActor> _0024gnD()
	{
		return _0024rJb._0024gnD();
	}

	public IFaBaoActor _0024GnD(int _1)
	{
		return _0024rJb._0024GnD(_1);
	}

	public bool _0024hnD(int _1, out int _1)
	{
		return _0024rJb._0024hnD(_1, out _1);
	}

	public bool _0024HnD(int _1, int _1, out int _1)
	{
		return _0024rJb._0024HnD(_1, _1, out _1);
	}

	public bool _0024inD(int _1, out int _1)
	{
		return _0024rJb._0024inD(_1, out _1);
	}

	public bool _0024InD(int _1, int _1, out int _1)
	{
		return _0024rJb._0024InD(_1, _1, out _1);
	}

	public bool _0024jnD(int _1, int _1, out int _1)
	{
		return _0024rJb._0024jnD(_1, _1, out _1);
	}

	public bool _0024JnD(int _1, int _1, int _1, out int _1)
	{
		return _0024rJb._0024JnD(_1, _1, _1, out _1);
	}

	public int _0024knD()
	{
		return _0024rJb._0024knD();
	}

	public bool _0024KnD(int _1)
	{
		return _0024rJb._0024KnD(_1);
	}

	public bool _0024lnD(int _1, int _1, int _1, out int _1)
	{
		return _0024rJb._0024lnD(_1, _1, _1, out _1);
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024LnD()
	{
		return _0024rJb._0024LnD();
	}

	public IEnumerable<FaBaoLinbaoHandBookInfo> _0024mnD(FaBaoLinbaoType _1)
	{
		return _0024rJb._0024mnD(_1);
	}

	public IFaBaoActor _0024MnD(int _1)
	{
		return _0024rJb._0024MnD(_1);
	}

	public Dictionary<int, IFaBaoActor> _0024nnD()
	{
		return _0024rJb._0024nnD();
	}

	public int _0024onD(int _1)
	{
		return _0024rJb._0024onD(_1);
	}

	public bool _0024NnD(int _1)
	{
		return _0024rJb._0024NnD(_1);
	}

	public bool _0024OnD(int _1)
	{
		return _0024rJb._0024OnD(_1);
	}

	public IEnumerable<FaBaoModeLimitOpenInfo> _0024pnD()
	{
		return _0024rJb._0024pnD();
	}

	public bool _0024PnD(int _1, out int _1)
	{
		return _0024rJb._0024PnD(_1, out _1);
	}

	public bool _0024qnD(Dictionary<int, int> _1, out int _1)
	{
		return _0024rJb._0024qnD(_1, out _1);
	}

	public bool _0024bND(int _1, int _1, out int _1)
	{
		return _0024YJb._0024bND(_1, _1, out _1);
	}

	public void _0024BND(int _1, int _1)
	{
		_0024YJb._0024BND(_1, _1);
	}

	public void _0024cND(int _1, int _1, List<int> _1, List<int> _1)
	{
		_0024YJb._0024cND(_1, _1, _1, _1);
	}

	public int _0024CND(int _1)
	{
		return _0024YJb._0024CND(_1);
	}

	public FaBaoChallengeDifficultyInfo _0024dND(int _1)
	{
		return _0024YJb._0024dND(_1);
	}

	public ConfigDataFengShenEntryInfo _0024SND()
	{
		return _0024Akb._0024SND();
	}

	public bool _0024tND(int _1, int _1, out int _1)
	{
		return _0024Akb._0024tND(_1, _1, out _1);
	}

	public bool _0024TND(out int _1)
	{
		return _0024Akb._0024TND(out _1);
	}

	public bool _0024uND(int _1, out int _1)
	{
		return _0024Akb._0024uND(_1, out _1);
	}

	public bool _0024UND(int _1, int _1, bool _1, out int _1)
	{
		return _0024Akb._0024UND(_1, _1, _1, out _1);
	}

	public bool _0024vND(int _1, int _1, bool _1, out int _1)
	{
		return _0024Akb._0024vND(_1, _1, _1, out _1);
	}

	public bool _0024VND(int _1, out int _1)
	{
		return _0024Akb._0024VND(_1, out _1);
	}

	public bool _0024wND(out int _1)
	{
		return _0024Akb._0024wND(out _1);
	}

	public bool _0024WND(List<int> _1, out int _1)
	{
		return _0024Akb._0024WND(_1, out _1);
	}

	public bool _0024xND(out int _1)
	{
		return _0024Akb._0024xND(out _1);
	}

	public ConfigDataGDTribulationEntryInfo _0024opD()
	{
		return _0024Ckb._0024opD();
	}

	public bool _0024qpD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ckb._0024qpD(_1, _1, _1, out _1);
	}

	public bool _0024QpD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ckb._0024QpD(_1, _1, _1, out _1);
	}

	public bool _0024rpD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ckb._0024rpD(_1, _1, _1, out _1);
	}

	public bool _0024RpD(int _1, int _1, out int _1)
	{
		return _0024Ckb._0024RpD(_1, _1, out _1);
	}

	public bool _0024spD(int _1, int _1, out int _1)
	{
		return _0024Ckb._0024spD(_1, _1, out _1);
	}

	public bool _0024SpD(int _1, int _1, int _1, out int _1)
	{
		return _0024Ckb._0024SpD(_1, _1, _1, out _1);
	}

	public IStaticActor _0024tpD(int _1, int _1)
	{
		return _0024Ckb._0024tpD(_1, _1);
	}

	public bool _0024OpD(int _1, int _1, out int _1)
	{
		return _0024Ckb._0024OpD(_1, _1, out _1);
	}

	public bool _0024ppD(int _1, int _1)
	{
		return _0024Ckb._0024ppD(_1, _1);
	}

	public bool _0024TpD(int _1, int _1, out int _1)
	{
		return _0024Ckb._0024TpD(_1, _1, out _1);
	}

	public bool _0024upD(int _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024Ckb._0024upD(_1, _1, _1, _1, out _1);
	}

	public bool _0024UpD(int _1, int _1, int _1, bool _1, out List<int> _1, out int _1)
	{
		return _0024Ckb._0024UpD(_1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024vpD(int _1, int _1, out List<int> _1, out int _1)
	{
		return _0024Ckb._0024vpD(_1, _1, out _1, out _1);
	}

	public bool _0024VpD(int _1, int _1, out int _1)
	{
		return _0024Ckb._0024VpD(_1, _1, out _1);
	}

	public bool _0024PpD(int _1)
	{
		return _0024Ckb._0024PpD(_1);
	}

	public ConfigDataHotSpringGameInfo _0024BxD()
	{
		return _0024Bkb._0024BxD();
	}

	public bool _0024cxD(int _1, out int _1)
	{
		return _0024Bkb._0024cxD(_1, out _1);
	}

	public bool _0024CxD(int _1, int _1, HotSpringGameStatisticInfo _1, out int _1)
	{
		return _0024Bkb._0024CxD(_1, _1, _1, out _1);
	}

	public bool _0024dxD(out int _1)
	{
		return _0024Bkb._0024dxD(out _1);
	}

	public bool _0024DxD(int _1, int _1, out int _1)
	{
		return _0024Bkb._0024DxD(_1, _1, out _1);
	}

	public bool _0024exD(out int _1)
	{
		return _0024Bkb._0024exD(out _1);
	}

	public int _0024ExD(int _1)
	{
		return _0024Bkb._0024ExD(_1);
	}

	public int _0024fxD(int _1)
	{
		return _0024Bkb._0024fxD(_1);
	}

	public int _0024FxD(int _1)
	{
		return _0024ExD(_1);
	}

	public int _0024gxD(int _1, int _1, int _1)
	{
		return _0024dkb._0024mee(_1, _1, _1);
	}

	public bool _0024GxD(int _1, int _1, int _1, int _1)
	{
		return _0024Dkb._0024ggD(_1, _1, _1, _1);
	}

	public int _0024hxD(int _1, int _1)
	{
		return _0024Dkb._0024GgD(_1, _1);
	}

	public bool _0024HxD(int _1, int _1)
	{
		CTriditionalStyleEntryInfo cTriditionalStyleEntryInfo = _0024Dkb._0024egD(_1);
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

	public int _0024ixD(int _1, bool _1)
	{
		return _0024Pjb._0024dee(_1, _1);
	}

	public ConfigDataJiuRuProEntryInfo _0024IxD()
	{
		return _0024fkb._0024IxD();
	}

	public bool _0024jxD(int _1, int _1, List<int> _1, out int _1)
	{
		return _0024fkb._0024jxD(_1, _1, _1, out _1);
	}

	public bool _0024JxD(int _1, out int _1)
	{
		return _0024XJb._0024JxD(_1, out _1);
	}

	public bool _0024kxD(int _1, out int _1)
	{
		return _0024XJb._0024kxD(_1, out _1);
	}

	public bool _0024KxD(out int _1)
	{
		return _0024XJb._0024KxD(out _1);
	}

	public bool _0024lxD()
	{
		return _0024Gkb._0024lxD();
	}

	public bool _0024LxD()
	{
		return _0024Gkb._0024LxD();
	}

	public void _0024mxD(out List<ItemInfo> _1, out int _1, out int _1)
	{
		_0024Gkb._0024mxD(out _1, out _1, out _1);
	}

	public bool _0024MxD(GameFunctionType _1, out int _1)
	{
		return _0024Gkb._0024MxD(_1, out _1);
	}

	public bool _0024nxD(out int _1)
	{
		return _0024Gkb._0024nxD(out _1);
	}

	public bool _0024NxD()
	{
		return _0024Pjb._0024NxD();
	}

	public List<ConfigDataPVPLobbyBattleTeamInfo> _0024oxD()
	{
		return _0024Pjb._0024oxD();
	}

	public GSPVPLobbyInfo _0024OxD()
	{
		return _0024Pjb._0024OxD();
	}

	public bool _0024pxD(int _1, List<int> _1, List<int> _1, out int _1)
	{
		return _0024Pjb._0024pxD(_1, _1, _1, out _1);
	}

	public List<CharInstanceInfo> _0024PxD(PVPLobbyBattleModeType _1)
	{
		return _0024Pjb._0024PxD(_1);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024qxD(PVPLobbyBattleModeType _1)
	{
		return _0024Pjb._0024qxD(_1);
	}

	public void _0024QxD(PVPLobbyRoomBaseInfo _1)
	{
		_0024Pjb._0024QxD(_1);
	}

	public void _0024rxD(PVPLobbyRoomBaseInfo _1)
	{
		_0024Pjb._0024rxD(_1);
	}

	public bool _0024RxD(PVPLobbyRoomUpdateState _1)
	{
		return _0024Pjb._0024RxD(_1);
	}

	public bool _0024sxD(int _1, PVPLobbyRoomInitInfo _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024sxD(_1, _1, out _1, out _1);
	}

	public bool _0024SxD(int _1, List<int> _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024SxD(_1, _1, out _1, out _1);
	}

	public bool _0024txD(int _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024txD(_1, out _1, out _1);
	}

	public bool _0024TxD(int _1, string _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024TxD(_1, _1, out _1, out _1);
	}

	public bool _0024uxD(int _1, bool _1, out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024uxD(_1, _1, out _1, out _1);
	}

	public bool _0024UxD(List<int> _1, List<int> _1, out int _1)
	{
		return _0024Pjb._0024UxD(_1, _1, out _1);
	}

	public void _0024vxD(PVPLobbyBattleReportInfo _1)
	{
		_0024Pjb._0024vxD(_1);
	}

	public int _0024VxD()
	{
		return _0024Pjb._0024VxD();
	}

	public List<PVPLobbyBattleReportInfo> _0024wxD()
	{
		return _0024Pjb._0024wxD();
	}

	public bool _0024WxD(out PVPLobbyRoomBaseInfo _1, out int _1)
	{
		return _0024Pjb._0024WxD(out _1, out _1);
	}

	public bool _0024xxD()
	{
		return _0024hkb._0024xxD();
	}

	public RedPointCharSetUpInfo _0024XxD()
	{
		return _0024hkb._0024XxD();
	}

	public bool _0024yxD(int _1, out bool _1, out bool _1, out Dictionary<int, bool> _1)
	{
		return _0024hkb._0024yxD(_1, out _1, out _1, out _1);
	}

	public bool _0024YxD(RedPointCharSetUpInfo _1, out int _1)
	{
		return _0024hkb._0024YxD(_1, out _1);
	}

	public void _0024zxD(RedPointCharSetUpInfo _1)
	{
		_0024hkb._0024zxD(_1);
	}

	public RelicBattleEntryInfo _0024ZxD(int _1)
	{
		return _0024dkb._0024ZxD(_1);
	}

	public ConfigDataRelicBattleEntryInfo _0024aXD()
	{
		return _0024dkb._0024aXD();
	}

	public bool _0024AXD(int _1, int _1, out int _1)
	{
		return _0024dkb._0024AXD(_1, _1, out _1);
	}

	public bool _0024bXD(int _1, int _1, out int _1)
	{
		return _0024dkb._0024bXD(_1, _1, out _1);
	}

	public void _0024BXD(List<RelicBattleEntryRankInfo> _1)
	{
		_0024dkb._0024BXD(_1);
	}

	public ConfigDataWishJewelryOperationalInfo _0024cXD(int _1)
	{
		return _0024ckb._0024cXD(_1);
	}

	public bool _0024CXD(int _1, int _1)
	{
		return _0024ckb._0024CXD(_1, _1);
	}

	public bool _0024dXD(int _1)
	{
		return _0024ckb._0024dXD(_1);
	}

	public WishJewelryPoolInfo _0024DXD(int _1)
	{
		return _0024ckb._0024DXD(_1);
	}

	public bool _0024eXD(int _1, int _1, bool _1, out int _1)
	{
		return _0024ckb._0024eXD(_1, _1, _1, out _1);
	}

	public bool _0024EXD(int _1, int _1, int _1, out int _1)
	{
		return _0024ckb._0024EXD(_1, _1, _1, out _1);
	}

	public int _0024fXD()
	{
		return _0024TJb._0024fXD();
	}

	public int _0024FXD(int _1)
	{
		return _0024TJb._0024FXD(_1);
	}

	public SBSectHuanShouSnapshotInfo _0024gXD(int _1)
	{
		return _0024TJb._0024gXD(_1);
	}

	public bool _0024GXD(int _1, out int _1)
	{
		return _0024TJb._0024GXD(_1, out _1);
	}

	public bool _0024hXD(int _1)
	{
		return _0024TJb._0024hXD(_1);
	}

	public bool _0024HXD(int _1, out int _1)
	{
		return _0024TJb._0024HXD(_1, out _1);
	}

	public void _0024iXD(int _1)
	{
		_0024TJb._0024iXD(_1);
	}

	public bool _0024IXD(int _1, out int _1)
	{
		return _0024TJb._0024IXD(_1, out _1);
	}

	public void _0024jXD(int _1)
	{
		_0024TJb._0024jXD(_1);
	}

	public int _0024JXD(int _1)
	{
		return _0024TJb._0024JXD(_1);
	}

	public int _0024kXD(int _1)
	{
		return _0024TJb._0024kXD(_1);
	}

	public SBSectOrganSurgeryState _0024KXD(int _1)
	{
		return _0024TJb._0024KXD(_1);
	}

	public SBSectOrganInfo _0024lXD(int _1)
	{
		return _0024TJb._0024lXD(_1);
	}

	public int _0024LXD(Predicate<SBSectOrganInfo> _1)
	{
		IEnumerable<SBSectOrganInfo> enumerable = _0024TJb._0024Vfe();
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

	private int _0024mXD(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		return _0024TJb._0024sfe(_1);
	}

	int IGamePlayerEnvBase._0024DAe(Predicate<SBSectHuanShouCrystalItemInfo> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mXD
		return this._0024mXD(_1);
	}

	private int _0024MXD()
	{
		return _0024TJb._0024Sfe();
	}

	int IGamePlayerEnvBase._0024eAe()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MXD
		return this._0024MXD();
	}

	public int _0024nXD(int _1, Predicate<SBSectDefenceOrganInfo> _1)
	{
		return _0024TJb._0024wfe(_1, _1);
	}

	public int _0024NXD()
	{
		Dictionary<int, int>  = new Dictionary<int, int>();
		_0024myD(ref );
		return .Count;
	}

	public int _0024oXD()
	{
		Dictionary<int, int>  = new Dictionary<int, int>();
		_0024lyD(ref );
		return .Count;
	}

	public void _0024OXD(SBSectChallengeReportInfo _1)
	{
		_0024TJb._0024OXD(_1);
	}

	public bool _0024pXD(ulong _1, ulong _1, int _1, out int _1)
	{
		return _0024TJb._0024pXD(_1, _1, _1, out _1);
	}

	public bool _0024PXD(ulong _1, ulong _1, out SBSectChallengeReportInfo _1, out SBSectChallengeReportCityInfo _1)
	{
		return _0024TJb._0024PXD(_1, _1, out _1, out _1);
	}

	public void _0024qXD(ulong _1, ulong _1)
	{
		_0024TJb._0024qXD(_1, _1);
	}

	public IEnumerable<SBSectChallengeReportInfo> _0024QXD()
	{
		return _0024TJb._0024QXD();
	}

	public int _0024rXD()
	{
		return _0024TJb._0024rXD();
	}

	public SBSectHuanShouCrystalInstance _0024RXD(long _1)
	{
		return _0024TJb._0024RXD(_1);
	}

	public bool _0024sXD(int _1)
	{
		return _0024TJb._0024sXD(_1);
	}

	public bool _0024SXD(int _1)
	{
		return _0024TJb._0024SXD(_1);
	}

	public bool _0024tXD(long _1, List<ItemInfo> _1, out int _1)
	{
		return _0024TJb._0024tXD(_1, _1, out _1);
	}

	public bool _0024TXD(long _1, out int _1)
	{
		return _0024TJb._0024TXD(_1, out _1);
	}

	public bool _0024uXD(long _1, int _1, out int _1)
	{
		return _0024TJb._0024uXD(_1, _1, out _1);
	}

	public bool _0024UXD(long _1, out int _1)
	{
		return _0024TJb._0024UXD(_1, out _1);
	}

	public bool _0024vXD(int _1, out int _1)
	{
		return _0024TJb._0024vXD(_1, out _1);
	}

	public bool _0024VXD(long _1, out int _1)
	{
		return _0024TJb._0024VXD(_1, out _1);
	}

	public List<SBSectHuanShouCrystalPlanInfo> _0024wXD()
	{
		return _0024TJb._0024wXD();
	}

	public List<SBSectHuanShouPrefabInstance> _0024WXD()
	{
		return _0024TJb._0024WXD();
	}

	public List<KeyValuePair<int, int>> _0024xXD(int _1)
	{
		return _0024TJb._0024xXD(_1);
	}

	public bool _0024XXD(int _1, out int _1)
	{
		return _0024TJb._0024XXD(_1, out _1);
	}

	public bool _0024yXD(int _1, out int _1)
	{
		return _0024TJb._0024yXD(_1, out _1);
	}

	public bool _0024YXD(int _1)
	{
		return _0024TJb._0024YXD(_1);
	}

	public bool _0024zXD(int _1)
	{
		return _0024TJb._0024zXD(_1);
	}

	public bool _0024ZXD()
	{
		return _0024TJb._0024ZXD();
	}

	public IStaticActor _0024ayD(int _1)
	{
		return _0024TJb._0024ayD(_1);
	}

	public IEnumerable<IStaticActor> _0024AyD()
	{
		return _0024TJb._0024AyD();
	}

	public bool _0024byD(out int _1)
	{
		return _0024TJb._0024byD(out _1);
	}

	public bool _0024ByD(out int _1)
	{
		return _0024TJb._0024ByD(out _1);
	}

	public bool _0024cyD(out int _1)
	{
		return _0024TJb._0024cyD(out _1);
	}

	public bool _0024CyD(out int _1)
	{
		return _0024TJb._0024CyD(out _1);
	}

	public bool _0024dyD(out int _1)
	{
		return _0024TJb._0024dyD(out _1);
	}

	public bool _0024DyD(int _1, out int _1)
	{
		return _0024TJb._0024DyD(_1, out _1);
	}

	public bool _0024eyD(int _1, out int _1)
	{
		return _0024TJb._0024eyD(_1, out _1);
	}

	public bool _0024EyD(out int _1)
	{
		return _0024TJb._0024EyD(out _1);
	}

	public bool _0024fyD(Dictionary<int, int> _1, out int _1)
	{
		return _0024TJb._0024fyD(_1, out _1);
	}

	public bool _0024FyD(int _1, int _1, out int _1)
	{
		return _0024TJb._0024FyD(_1, _1, out _1);
	}

	public bool _0024gyD(int _1, int _1, bool _1, out int _1)
	{
		return _0024TJb._0024gyD(_1, _1, _1, out _1);
	}

	public bool _0024GyD(int _1, int _1, bool _1, out int _1)
	{
		return _0024TJb._0024GyD(_1, _1, _1, out _1);
	}

	public bool _0024hyD(int _1, long _1, out int _1)
	{
		return _0024TJb._0024hyD(_1, _1, out _1);
	}

	public bool _0024HyD(int _1, CharacterEquipType _1, out int _1)
	{
		return _0024TJb._0024HyD(_1, _1, out _1);
	}

	public bool _0024iyD(int _1, long _1, int _1, out int _1)
	{
		return _0024TJb._0024iyD(_1, _1, _1, out _1);
	}

	public bool _0024IyD(int _1, long _1, out int _1)
	{
		return _0024TJb._0024IyD(_1, _1, out _1);
	}

	public int _0024jyD()
	{
		return _0024TJb._0024jyD();
	}

	public IEnumerable<int> _0024JyD()
	{
		return _0024TJb._0024JyD();
	}

	public int _0024kyD()
	{
		return _0024TJb._0024kyD();
	}

	public IEnumerable<int> _0024KyD()
	{
		return _0024TJb._0024KyD();
	}

	public bool _0024lyD(ref Dictionary<int, int> _1)
	{
		return _0024TJb._0024lyD(ref _1);
	}

	public bool _0024LyD(int _1)
	{
		return _0024TJb._0024LyD(_1);
	}

	public bool _0024myD(ref Dictionary<int, int> _1)
	{
		return _0024TJb._0024myD(ref _1);
	}

	public bool _0024MyD()
	{
		return _0024TJb._0024MyD();
	}

	public SBSectCustomizedActorInfo _0024nyD()
	{
		return _0024TJb._0024nyD();
	}

	public bool _0024NyD(IStaticActor _1, out int _1)
	{
		return _0024TJb._0024NyD(_1, out _1);
	}

	public SBSectCustomizedActorInfo _0024oyD(List<IStaticActor> _1)
	{
		return _0024TJb._0024oyD(_1);
	}

	public virtual bool _0024OyD()
	{
		return _0024TJb._0024OyD();
	}

	public bool _0024pyD()
	{
		return _0024TJb._0024pyD();
	}

	public virtual bool _0024PyD()
	{
		return _0024TJb._0024PyD();
	}

	public virtual bool _0024qyD()
	{
		return _0024TJb._0024qyD();
	}

	public virtual bool _0024QyD()
	{
		return _0024TJb._0024QyD();
	}

	public bool _0024ryD()
	{
		return _0024TJb._0024ryD();
	}

	public int _0024RyD()
	{
		return _0024TJb._0024RyD();
	}

	public int _0024syD()
	{
		return _0024TJb._0024syD();
	}

	public int _0024SyD()
	{
		return _0024TJb._0024SyD();
	}

	public bool _0024tyD(out int _1, out bool _1)
	{
		return _0024TJb._0024tyD(out _1, out _1);
	}

	public bool _0024TyD(ulong _1, out int _1)
	{
		return _0024TJb._0024TyD(_1, out _1);
	}

	public bool _0024uyD(ulong _1, out int _1, out SBSectChallengeReportInfo _1)
	{
		return _0024TJb._0024uyD(_1, out _1, out _1);
	}

	public bool _0024UyD()
	{
		return _0024TJb._0024UyD();
	}

	public DateTime _0024vyD()
	{
		return _0024TJb._0024vyD();
	}

	public int _0024VyD()
	{
		return _0024TJb._0024VyD();
	}

	public bool _0024wyD(out int _1)
	{
		return _0024TJb._0024wyD(out _1);
	}

	public int _0024WyD()
	{
		return _0024TJb._0024WyD();
	}

	public int _0024xyD()
	{
		return _0024TJb._0024xyD();
	}

	public int _0024XyD()
	{
		return _0024TJb._0024XyD();
	}

	public void _0024yyD(out int _1, out int _1)
	{
		_0024TJb._0024yyD(out _1, out _1);
	}

	public int _0024YyD()
	{
		return _0024TJb._0024YyD();
	}

	public int _0024zyD()
	{
		return _0024TJb._0024zyD();
	}

	public int _0024ZyD(int _1)
	{
		return _0024TJb._0024ZyD(_1);
	}

	public bool _0024aYD(out int _1)
	{
		return _0024TJb._0024aYD(out _1);
	}

	public int _0024AYD(int _1)
	{
		return _0024TJb._0024AYD(_1);
	}

	public bool _0024bYD(SBSectCityDefenceSimpleInfo _1, out int _1)
	{
		return _0024TJb._0024bYD(_1, out _1);
	}

	public SBSectChallengeInfo _0024BYD()
	{
		return _0024TJb._0024BYD();
	}

	public bool _0024cYD(int _1, out int _1)
	{
		return _0024TJb._0024cYD(_1, out _1);
	}

	public bool _0024CYD(out int _1)
	{
		return _0024TJb._0024CYD(out _1);
	}

	public bool _0024dYD(int _1, out int _1)
	{
		return _0024TJb._0024dYD(_1, out _1);
	}

	public bool _0024DYD(int _1, out int _1)
	{
		return _0024TJb._0024DYD(_1, out _1);
	}

	public bool _0024eYD(int _1, out int _1)
	{
		return _0024Hkb._0024eYD(_1, out _1);
	}

	public bool _0024EYD(int _1, int _1, List<int> _1, bool _1, out int _1)
	{
		return _0024Hkb._0024EYD(_1, _1, _1, _1, out _1);
	}

	public bool _0024fYD(int _1, out int _1)
	{
		return _0024Hkb._0024fYD(_1, out _1);
	}

	public bool _0024FYD(int _1, int _1, out int _1)
	{
		return _0024Hkb._0024FYD(_1, _1, out _1);
	}

	public bool _0024gYD(int _1, int _1, out int _1)
	{
		return _0024Hkb._0024gYD(_1, _1, out _1);
	}

	public SimulationGameInfo _0024GYD(int _1)
	{
		return _0024Hkb._0024GYD(_1);
	}

	public IEnumerable<int> _0024hYD(int _1)
	{
		return _0024Hkb._0024hYD(_1);
	}

	public IEnumerable<int> _0024HYD(int _1)
	{
		return _0024Hkb._0024HYD(_1);
	}

	public IEnumerable<int> _0024iYD(int _1)
	{
		return _0024Hkb._0024iYD(_1);
	}

	public IEnumerable<int> _0024IYD(int _1, int _1)
	{
		return _0024Hkb._0024IYD(_1, _1);
	}

	public bool _0024jYD(SimulationGameInfo _1, List<SGUnLockCond> _1, List<int> _1)
	{
		return _0024Hkb._0024jYD(_1, _1, _1);
	}

	public bool _0024JYD(SimulationGameInfo _1, SGUnLockCond _1, List<int> _1)
	{
		return _0024Hkb._0024JYD(_1, _1, _1);
	}

	public bool _0024kYD(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1)
	{
		return _0024Hkb._0024kYD(_1, _1);
	}

	public bool _0024KYD(List<int> _1, SGShowCond _1)
	{
		return _0024Hkb._0024KYD(_1, _1);
	}

	public int _0024lYD(SimulationGameTuneTitleInfo _1, SimulationGameInfo _1, ConfigDataSimulationGameFameInfo _1)
	{
		return _0024Hkb._0024lYD(_1, _1, _1);
	}

	public int _0024LYD(SimulationGameInfo _1, out List<int> _1)
	{
		return _0024Hkb._0024LYD(_1, out _1);
	}

	public int _0024mYD()
	{
		int num = _0024Hkb._0024KGe();
		int num2 = _0024Hkb._0024lGe(num);
		if (num2 <= 0)
		{
			return 0;
		}
		return num2 - 1;
	}

	public int _0024MYD()
	{
		int num = _0024Hkb._0024KGe();
		return _0024Hkb._0024LGe(num);
	}

	public int _0024nYD()
	{
		int num = _0024Hkb._0024KGe();
		return _0024Hkb._0024mGe(num);
	}

	public int _0024NYD()
	{
		int num = _0024Hkb._0024KGe();
		return _0024Hkb._0024MGe(num);
	}

	public bool _0024oYD(int _1, out int _1)
	{
		return _0024Ikb._0024oYD(_1, out _1);
	}

	public bool _0024OYD(int _1, IEnumerable<int> _1, out int _1)
	{
		return _0024Ikb._0024OYD(_1, _1, out _1);
	}

	public bool _0024pYD(int _1, int _1, out int _1)
	{
		return _0024Ikb._0024pYD(_1, _1, out _1);
	}

	public bool _0024PYD(int _1, int _1, out int _1)
	{
		return _0024Ikb._0024PYD(_1, _1, out _1);
	}

	public bool _0024qYD(int _1, int _1, out int _1)
	{
		return _0024Ikb._0024qYD(_1, _1, out _1);
	}

	public ConfigDataSixXuanXuEntryInfo _0024QYD(int _1)
	{
		return _0024Ikb._0024QYD(_1);
	}

	public bool _0024rYD(int _1, SixXuanXuCondition _1)
	{
		return _0024Ikb._0024rYD(_1, _1);
	}

	public bool _0024RYD(int _1, IEnumerable<SixXuanXuCondition> _1)
	{
		return _0024Ikb._0024RYD(_1, _1);
	}

	public SixXuanXuEntryInfo _0024sYD(int _1)
	{
		return _0024Ikb._0024sYD(_1);
	}

	public void _0024SYD(int _1)
	{
		_0024Ikb._0024SYD(_1);
	}

	public void _0024tYD(int _1, int _1)
	{
		_0024Ikb._0024tYD(_1, _1);
	}

	public bool _0024TYD(int _1, int _1)
	{
		return _0024Ikb._0024sYD(_1)?.CompletedLevelIds.Contains(_1) ?? false;
	}

	public bool _0024uYD(out int _1)
	{
		return _0024UJb._0024uYD(out _1);
	}

	public bool _0024UYD(out int _1)
	{
		return _0024UJb._0024UYD(out _1);
	}

	public bool _0024vYD(out int _1)
	{
		return _0024UJb._0024vYD(out _1);
	}

	public bool _0024VYD(out int _1)
	{
		return _0024UJb._0024VYD(out _1);
	}

	public bool _0024wYD(out int _1)
	{
		return _0024UJb._0024wYD(out _1);
	}

	public SouShenTimeInfo _0024WYD()
	{
		return _0024UJb._0024WYD();
	}

	public SouShenGuildHallInfo _0024xYD()
	{
		return _0024UJb._0024xYD();
	}

	public SouShenGuildHallMonsterRefinerInfo _0024XYD(int _1)
	{
		return _0024UJb._0024XYD(_1);
	}

	public IEnumerable<SouShenGuildHallMonsterRefinerInfo> _0024yYD()
	{
		return _0024UJb._0024yYD();
	}

	public bool _0024YYD(out int _1)
	{
		return _0024UJb._0024YYD(out _1);
	}

	public bool _0024zYD(int _1, int _1, out int _1)
	{
		return _0024UJb._0024zYD(_1, _1, out _1);
	}

	public bool _0024ZYD(bool _1, int _1, int _1, bool _1, out int _1)
	{
		return _0024UJb._0024ZYD(_1, _1, _1, _1, out _1);
	}

	public bool _0024azD(int _1, string _1, out int _1)
	{
		return _0024UJb._0024azD(_1, _1, out _1);
	}

	public bool _0024AzD(int _1, out int _1)
	{
		return _0024UJb._0024AzD(_1, out _1);
	}

	public bool _0024bzD(List<int> _1, out int _1)
	{
		return _0024UJb._0024bzD(_1, out _1);
	}

	public bool _0024BzD(int _1, int _1, int _1, bool _1, bool _1, out int _1)
	{
		return _0024UJb._0024BzD(_1, _1, _1, _1, _1, out _1);
	}

	public SouShenCardGroupInfo _0024czD(int _1)
	{
		return _0024UJb._0024czD(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024CzD()
	{
		return _0024UJb._0024CzD();
	}

	public int _0024dzD(SouShenDayPeriod _1)
	{
		return _0024UJb._0024dzD(_1);
	}

	public bool _0024DzD(int _1, out int _1)
	{
		return _0024UJb._0024DzD(_1, out _1);
	}

	public int _0024ezD()
	{
		return _0024UJb._0024ezD();
	}

	public bool _0024EzD(int _1, out int _1)
	{
		return _0024UJb._0024EzD(_1, out _1);
	}

	public bool _0024fzD(List<int> _1, out int _1)
	{
		return _0024UJb._0024fzD(_1, out _1);
	}

	public bool _0024FzD(int _1, out int _1)
	{
		return _0024UJb._0024FzD(_1, out _1);
	}

	public bool _0024gzD(SouShenCardGroupExportInfo _1, out SouShenCardGroupExportInfo _1, out bool _1)
	{
		return _0024UJb._0024gzD(_1, out _1, out _1);
	}

	public bool _0024GzD(int _1, SouShenCardGroupExportInfo _1, out int _1)
	{
		return _0024UJb._0024GzD(_1, _1, out _1);
	}

	public bool _0024hzD(int _1, out int _1)
	{
		return _0024UJb._0024hzD(_1, out _1);
	}

	public SouShenFengYaoLuInfo _0024HzD(int _1)
	{
		return _0024UJb._0024HzD(_1);
	}

	public IEnumerable<SouShenFengYaoLuInfo> _0024izD()
	{
		return _0024UJb._0024izD();
	}

	public bool _0024IzD(bool _1, int _1, int _1, out int _1)
	{
		return _0024UJb._0024IzD(_1, _1, _1, out _1);
	}

	public bool _0024jzD(BattleRecord _1, out int _1)
	{
		return _0024UJb._0024jzD(_1, out _1);
	}

	public void _0024JzD(int _1)
	{
		_0024UJb._0024JzD(_1);
	}

	public bool _0024kzD(SouShenAchieveType _1, out int _1)
	{
		return _0024UJb._0024kzD(_1, out _1);
	}

	public int _0024KzD(SouShenAchieveType _1)
	{
		return _0024UJb._0024KzD(_1);
	}

	public bool _0024lzD(SouShenAchieveType _1)
	{
		return _0024UJb._0024lzD(_1);
	}

	public bool _0024LzD(int _1, out int _1)
	{
		return _0024UJb._0024LzD(_1, out _1);
	}

	public bool _0024mzD(out int _1)
	{
		return _0024UJb._0024mzD(out _1);
	}

	public bool _0024MzD(out int _1)
	{
		return _0024UJb._0024MzD(out _1);
	}

	public bool _0024nzD(ulong _1, out int _1)
	{
		return _0024UJb._0024nzD(_1, out _1);
	}

	public void _0024NzD(SouShenCardGroupInfo _1)
	{
		_0024UJb._0024NzD(_1);
	}

	public int _0024ozD()
	{
		return _0024UJb._0024ozD();
	}

	public bool _0024OzD(int _1)
	{
		return _0024UJb._0024OzD(_1);
	}

	public bool _0024pzD(int _1, out int _1)
	{
		return _0024UJb._0024pzD(_1, out _1);
	}

	public bool _0024PzD(int _1, out BattleType _1, out int _1, out int _1, out int _1)
	{
		return _0024UJb._0024PzD(_1, out _1, out _1, out _1, out _1);
	}

	public bool _0024qzD(int _1, int _1, out int _1)
	{
		return _0024UJb._0024qzD(_1, _1, out _1);
	}

	public bool _0024QzD(int _1, out int _1)
	{
		return _0024UJb._0024QzD(_1, out _1);
	}

	public bool _0024rzD(int _1, out int _1)
	{
		return _0024UJb._0024rzD(_1, out _1);
	}

	public bool _0024RzD(out int _1)
	{
		return _0024UJb._0024RzD(out _1);
	}

	public bool _0024szD(int _1)
	{
		return _0024UJb._0024OzD(_1);
	}

	public IEnumerable<SouShenCardGroupInfo> _0024SzD()
	{
		return _0024UJb._0024CzD();
	}

	public int _0024tzD()
	{
		return _0024UJb._0024izD().Count();
	}

	public bool _0024TzD(int _1, out int _1)
	{
		return _0024jkb._0024TzD(_1, out _1);
	}

	public bool _0024uzD(int _1, int _1, out int _1)
	{
		return _0024jkb._0024uzD(_1, _1, out _1);
	}

	public bool _0024UzD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024UzD(_1, _1, _1, out _1);
	}

	public bool _0024vzD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024vzD(_1, _1, _1, out _1);
	}

	public bool _0024VzD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024VzD(_1, _1, _1, out _1);
	}

	public bool _0024wzD(int _1, long _1, int _1, out int _1)
	{
		return _0024jkb._0024wzD(_1, _1, _1, out _1);
	}

	public bool _0024WzD(int _1, long _1, int _1, out int _1)
	{
		return _0024jkb._0024WzD(_1, _1, _1, out _1);
	}

	public bool _0024xzD(int _1, long _1, out int _1)
	{
		return _0024jkb._0024xzD(_1, _1, out _1);
	}

	public bool _0024XzD(int _1, IReadOnlyList<long> _1, out int _1)
	{
		return _0024jkb._0024XzD(_1, _1, out _1);
	}

	public bool _0024yzD(int _1, out int _1)
	{
		return _0024jkb._0024yzD(_1, out _1);
	}

	public bool _0024YzD(int _1, IReadOnlyList<long> _1, out int _1)
	{
		return _0024jkb._0024YzD(_1, _1, out _1);
	}

	public bool _0024zzD(int _1, long _1, out int _1)
	{
		return _0024jkb._0024zzD(_1, _1, out _1);
	}

	public bool _0024ZzD(int _1, int _1, out int _1)
	{
		return _0024jkb._0024ZzD(_1, _1, out _1);
	}

	public bool _0024aZD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024aZD(_1, _1, _1, out _1);
	}

	public bool _0024AZD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024AZD(_1, _1, _1, out _1);
	}

	public bool _0024bZD(int _1, int _1, int _1, out int _1)
	{
		return _0024jkb._0024bZD(_1, _1, _1, out _1);
	}

	public ConfigDataTaiWuXiShuaiEntryInfo _0024BZD(int _1)
	{
		return _0024jkb._0024BZD(_1);
	}

	public TaiWuXiShuaiEntryInfo _0024cZD(int _1)
	{
		return _0024jkb._0024cZD(_1);
	}

	public IReadOnlyList<long> _0024CZD(int _1)
	{
		return _0024jkb._0024CZD(_1);
	}

	public TaiWuXiShuaiCaptureSessionInfo _0024dZD(int _1)
	{
		return _0024jkb._0024dZD(_1);
	}

	public IEnumerable<TaiWuXiShuaiEntryInfo> _0024DZD()
	{
		return _0024jkb._0024DZD();
	}

	public int _0024eZD(int _1, int _1, int _1)
	{
		return _0024jkb._0024eZD(_1, _1, _1);
	}

	public int _0024EZD(int _1)
	{
		return _0024jkb._0024EZD(_1);
	}

	public bool _0024fZD(int _1, int _1)
	{
		return _0024jkb._0024fZD(_1, _1);
	}

	public bool _0024FZD(IReadOnlyList<TaiWuXiShuaiCricketInfo> _1, ConfigDataTaiWuXiShuaiMasterNodeInfo _1, out TaiWuXiShuaiBattleCalcResult _1, out int _1)
	{
		return _0024jkb._0024FZD(_1, _1, out _1, out _1);
	}

	public bool _0024gZD(int _1, out int _1)
	{
		return _0024jkb._0024gZD(_1, out _1);
	}

	public bool _0024GZD(int _1)
	{
		return _0024Ekb._0024GZD(_1);
	}

	public bool _0024hZD(int _1)
	{
		return _0024Ekb._0024hZD(_1);
	}

	public bool _0024HZD(int _1, out int _1)
	{
		return _0024Ekb._0024HZD(_1, out _1);
	}

	public bool _0024iZD(int _1, Dictionary<int, int> _1, out int _1)
	{
		return _0024Ekb._0024iZD(_1, _1, out _1);
	}

	public void _0024IZD(int _1, Dictionary<int, int> _1)
	{
		_0024Ekb._0024IZD(_1, _1);
	}

	public VoteEntryInfo _0024jZD(int _1)
	{
		return _0024Ekb._0024jZD(_1);
	}

	public bool _0024HWB(int _1, out int _1)
	{
		return _0024ikb._0024tJe(_1, out _1);
	}

	public bool _0024iWB(int _1, int _1, out int _1)
	{
		return _0024ikb._0024TJe(_1, _1, out _1);
	}

	public bool _0024IWB(int _1, int _1, out int _1)
	{
		return _0024ikb._0024uJe(_1, _1, out _1);
	}

	public bool _0024jWB(int _1, out int _1)
	{
		return _0024ikb._0024UJe(_1, out _1);
	}

	public bool _0024JWB(int _1, int _1, int _1, out int _1)
	{
		return _0024ikb._0024vJe(_1, _1, _1, out _1);
	}

	public List<int> _0024kWB(int _1)
	{
		return _0024ikb._0024VJe(_1);
	}

	public bool _0024KWB(int _1, int _1, int _1)
	{
		return _0024ikb._0024wJe(_1, _1, _1);
	}

	public ConfigDataWuDaoCupEntryInfo _0024lWB(int _1)
	{
		return _0024ikb._0024WJe(_1);
	}

	public bool _0024JZD(int _1, out int _1)
	{
		return _0024VJb._0024JZD(_1, out _1);
	}

	public bool _0024kZD(BattleRecord _1, out int _1)
	{
		return _0024VJb._0024kZD(_1, out _1);
	}

	public bool _0024KZD(int _1, out int _1)
	{
		return _0024VJb._0024KZD(_1, out _1);
	}

	public bool _0024lZD(int _1, out int _1)
	{
		return _0024VJb._0024lZD(_1, out _1);
	}

	public IEnumerable<XiyouGameRecordInfo> _0024LZD()
	{
		return _0024VJb._0024LZD();
	}

	public XiyouGameRecordInfo _0024mZD(int _1)
	{
		return _0024VJb._0024mZD(_1);
	}

	public bool _0024MZD()
	{
		return _0024VJb._0024MZD();
	}

	public bool _0024nZD(int _1)
	{
		return _0024VJb._0024nZD(_1);
	}

	public IEnumerable<XiyouBossBattleInfo> _0024NZD()
	{
		return _0024VJb._0024NZD();
	}

	public bool _0024oZD(int _1, int _1, out int _1)
	{
		return _0024VJb._0024oZD(_1, _1, out _1);
	}

	public bool _0024OZD(BattleRecord _1, out int _1)
	{
		return _0024VJb._0024OZD(_1, out _1);
	}

	public int _0024pZD(int _1)
	{
		return _0024VJb._0024pZD(_1);
	}

	public bool _0024PZD(int _1, out int _1)
	{
		return _0024VJb._0024PZD(_1, out _1);
	}

	public void _0024qZD(int _1)
	{
		_0024VJb._0024qZD(_1);
	}

	public bool _0024QZD(int _1, out int _1)
	{
		return _0024VJb._0024QZD(_1, out _1);
	}

	public int _0024rZD()
	{
		return _0024VJb._0024rZD();
	}

	public bool _0024RZD(int _1)
	{
		return _0024RJb._0024RZD(_1);
	}

	public bool _0024fAD(int _1, int _1)
	{
		return _0024RJb._0024fAD(_1, _1);
	}

	public bool _0024sZD(int _1, out int _1)
	{
		return _0024RJb._0024sZD(_1, out _1);
	}

	public IEnumerable<IStaticActor> _0024SZD(int _1)
	{
		return _0024RJb._0024SZD(_1);
	}

	public bool _0024tZD(int _1, out int _1)
	{
		return _0024RJb._0024tZD(_1, out _1);
	}

	public bool _0024TZD(int _1, YunShanEventBattleParam _1, out int _1)
	{
		return _0024RJb._0024TZD(_1, _1, out _1);
	}

	public void _0024uZD(int _1, out int _1, out int _1)
	{
		_0024RJb._0024uZD(_1, out _1, out _1);
	}

	public bool _0024UZD(int _1, int _1, ushort _1, int _1, out int _1)
	{
		return _0024RJb._0024UZD(_1, _1, _1, _1, out _1);
	}

	public bool _0024vZD(int _1, int _1, ushort _1, out int _1)
	{
		return _0024RJb._0024vZD(_1, _1, _1, out _1);
	}

	public bool _0024VZD(int _1, int _1, bool _1, int _1, out int _1)
	{
		return _0024RJb._0024VZD(_1, _1, _1, _1, out _1);
	}

	public bool _0024wZD(int _1, int _1, bool _1, int _1, out int _1)
	{
		return _0024RJb._0024wZD(_1, _1, _1, _1, out _1);
	}

	public bool _0024WZD(int _1, out int _1)
	{
		return _0024RJb._0024WZD(_1, out _1);
	}

	public bool _0024xZD(int _1, out int _1)
	{
		return _0024RJb._0024xZD(_1, out _1);
	}

	public bool _0024XZD(int _1, int _1)
	{
		return _0024RJb._0024XZD(_1, _1);
	}

	public bool _0024yZD(int _1, RefineDemonFireLevel _1)
	{
		return _0024RJb._0024yZD(_1, _1);
	}

	public List<int> _0024YZD(int _1)
	{
		return _0024RJb._0024YZD(_1);
	}

	public int _0024zZD(int _1)
	{
		return _0024RJb._0024zZD(_1);
	}

	public ConfigDataRefineDemonOrderDispatchInfo _0024ZZD(int _1)
	{
		return _0024RJb._0024ZZD(_1);
	}

	public bool _0024aae(int _1, out int _1)
	{
		return _0024RJb._0024aae(_1, out _1);
	}

	public bool _0024Aae(int _1, int _1)
	{
		return _0024RJb._0024Ile(_1, _1);
	}

	public bool _0024bae(int _1)
	{
		return _0024RJb._0024ile(_1);
	}
}
