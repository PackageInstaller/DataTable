using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiJourneyBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompTianDiJourneyBase, IGamePlayerComp, IGamePlayerTianDiJourneyBase, IGameEventPipeListener
{
	private static readonly HashSet<GameEventIdDefine> _0024FNb = new HashSet<GameEventIdDefine>
	{
		GameEventIdDefine.PlayerLogout,
		GameEventIdDefine.PlayerLevelUp,
		GameEventIdDefine.ArenaSeasonRefresh,
		GameEventIdDefine.CharacterAdd,
		GameEventIdDefine.CharAddSkin,
		GameEventIdDefine.CharacterStarUp,
		GameEventIdDefine.AddPet,
		GameEventIdDefine.AddTitleId,
		GameEventIdDefine.AddHeadFrame,
		GameEventIdDefine.AddItem,
		GameEventIdDefine.RiftSectionPass,
		GameEventIdDefine.CompleteWayPointEvent,
		GameEventIdDefine.SwordCompetitionPointCompleted,
		GameEventIdDefine.CliqueChallengeVictory,
		GameEventIdDefine.ClimbTowerFinish,
		GameEventIdDefine.DivineWeaponEnhance,
		GameEventIdDefine.AbysslChallengeTopDamage,
		GameEventIdDefine.TearlessGateCompleteLevel,
		GameEventIdDefine.SouShenExploreEventComplete,
		GameEventIdDefine.GDTribulationChallengeBattleFirstPass
	};

	private ITianDiJourneyDataContainerBase _0024gNb;

	protected IGamePlayerCompArenaBase m_compArenaBase;

	protected IGamePlayerCompBasicCtxBase m_compBasicCtxBase;

	protected IGamePlayerCompPeakArenaBase m_compPeakArenaBase;

	protected IGamePlayerCompCharacterBase m_compCharacter;

	protected IGamePlayerCompMotseTheoryBase m_compMotseTheoryBase;

	protected IGamePlayerCompBattleBase m_compBattleBase;

	protected IGamePlayerCompUnrealSeaBase m_compUnrealSeaBase;

	protected IGamePlayerCompWorldMapBase m_compWorldMapBase;

	protected IGamePlayerCompClimbTowerBase m_compClimbTowerBase;

	protected IGamePlayerCompBossChallengeBase m_compBossChallenge;

	protected IGamePlayerCompCliqueChallengeBase m_compCliqueChallengeBase;

	protected IGamePlayerCompBossChallengeExBase m_compBossChallengeEx;

	protected IGamePlayerCompTianDiZhanJiBase m_compTianDiZhanJiBase;

	protected IGamePlayerCompOperationalActivityBase m_compOperationalActivityBase;

	protected IGamePlayerCompRiftBase m_compRiftBase;

	protected IGamePlayerCompSwordCompetitionBase m_compSwordCompetitionBase;

	protected IGamePlayerCompEventPipeBase m_compEventPipeBase;

	protected IGamePlayerCompBagBase m_compBagBase;

	protected IGamePlayerCompFishBase m_compFishBase;

	protected IGamePlayerCompAbysslChallengeBase m_compAbysslChallengeBase;

	protected IGamePlayerCompBuddhaBase m_compBuddhaBase;

	protected IGamePlayerCompYunShanBase m_compYunShanBase;

	protected List<TianDiJourneyMilestoneItem> m_referenceMilestoneItems = new List<TianDiJourneyMilestoneItem>();

	protected HashSet<int> m_gainedSsrJewelrySet = new HashSet<int>();

	protected HashSet<int> m_gainedSkinSet = new HashSet<int>();

	protected HashSet<int> m_divinedWeaponCharSet = new HashSet<int>();

	protected HashSet<int> m_reachTopDamageAbyssLevelSet = new HashSet<int>();

	protected HashSet<int> m_finishedChatperMain = new HashSet<int>();

	protected HashSet<int> m_finishedChatperRift = new HashSet<int>();

	protected HashSet<int> m_finishedChatperSword = new HashSet<int>();

	protected HashSet<int> m_finishedChatperClique = new HashSet<int>();

	public override string GetName()
	{
		return "TianDiJourney";
	}

	public override bool Init()
	{
		if (!base.Init())
		{
			return false;
		}
		_0024gNb = _0024kPB()._0024zLd();
		m_compArenaBase = _0024kPB()._0024ikD<GamePlayerCompArenaBase>("Arena");
		m_compBasicCtxBase = _0024kPB()._0024ikD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024kPB()._0024ikD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compCharacter = _0024kPB()._0024ikD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024kPB()._0024ikD<IGamePlayerCompBattleBase>("Battle");
		m_compWorldMapBase = _0024kPB()._0024ikD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compUnrealSeaBase = _0024kPB()._0024ikD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compClimbTowerBase = _0024kPB()._0024ikD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compMotseTheoryBase = _0024kPB()._0024ikD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBossChallenge = _0024kPB()._0024ikD<IGamePlayerCompBossChallengeBase>("BossChallenge");
		m_compBossChallengeEx = _0024kPB()._0024ikD<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		m_compOperationalActivityBase = _0024kPB()._0024ikD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compTianDiZhanJiBase = _0024kPB()._0024ikD<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		m_compRiftBase = _0024kPB()._0024ikD<IGamePlayerCompRiftBase>("Rift");
		m_compSwordCompetitionBase = _0024kPB()._0024ikD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compCliqueChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBagBase = _0024kPB()._0024ikD<IGamePlayerCompBagBase>("Bag");
		m_compAbysslChallengeBase = _0024kPB()._0024ikD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compBuddhaBase = _0024kPB()._0024ikD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compYunShanBase = _0024kPB()._0024ikD<IGamePlayerCompYunShanBase>("YunShan");
		m_compFishBase = _0024kPB()._0024ikD<IGamePlayerCompFishBase>("Fish");
		m_compEventPipeBase = _0024kPB()._0024ikD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024ZMD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (!OperationalActivityHelper._0024Rjb(iLBOperationalActivityBase._0024ECe()) && _0024glc(iLBOperationalActivityBase._0024eCe()))
			{
				_0024gNb._0024YCE(new TianDiJourneyOperationalActivityHistory
				{
					ActivityId = iLBOperationalActivityBase._0024dCe(),
					StartTime = iLBOperationalActivityBase._0024FCe(),
					EndTime = iLBOperationalActivityBase._0024gCe()
				});
				_0024gNb._0024BdE(iLBOperationalActivityBase._0024dCe());
				_0024lPB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", iLBOperationalActivityBase._0024dCe());
			}
		};
		return true;
	}

	public override bool _0024Rod()
	{
		if (!base._0024Rod())
		{
			return false;
		}
		_0024wKc();
		_0024Jje();
		_0024XKc();
		_0024xKc();
		_0024WKc();
		_0024dlc();
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024chb()._0024Dhb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024FNb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024FNb.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.PlayerLogout:
				_0024KKc();
				break;
			case GameEventIdDefine.PlayerLevelUp:
			{
				GameEventDefault gameEventDefault9 = (GameEventDefault)_1;
				int p22 = gameEventDefault9.m_p1;
				int p23 = gameEventDefault9.m_p2;
				_0024lKc(p22, p23);
				break;
			}
			case GameEventIdDefine.ArenaSeasonRefresh:
			{
				GameEventDefault gameEventDefault8 = (GameEventDefault)_1;
				_ = gameEventDefault8.m_p2;
				_ = gameEventDefault8.m_p3;
				_ = gameEventDefault8.m_p4;
				_ = gameEventDefault8.m_p5;
				_ = gameEventDefault8.m_p6;
				break;
			}
			case GameEventIdDefine.CharacterAdd:
			{
				int p21 = ((GameEventDefault)_1).m_p1;
				_0024mKc(p21);
				break;
			}
			case GameEventIdDefine.CharAddSkin:
			{
				GameEventDefault gameEventDefault7 = (GameEventDefault)_1;
				int p19 = gameEventDefault7.m_p1;
				int p20 = gameEventDefault7.m_p2;
				_0024MKc(p19, p20);
				break;
			}
			case GameEventIdDefine.CharacterStarUp:
			{
				GameEventDefault gameEventDefault6 = (GameEventDefault)_1;
				int p17 = gameEventDefault6.m_p1;
				int p18 = gameEventDefault6.m_p2;
				_0024nKc(p17, p18);
				break;
			}
			case GameEventIdDefine.AddPet:
			{
				int p16 = ((GameEventDefault)_1).m_p1;
				_0024NKc(p16);
				break;
			}
			case GameEventIdDefine.AddTitleId:
			{
				int p15 = ((GameEventDefault)_1).m_p1;
				_0024oKc(p15);
				break;
			}
			case GameEventIdDefine.AddHeadFrame:
			{
				GameEventDefault gameEventDefault5 = (GameEventDefault)_1;
				_0024OKc(gameEventDefault5.m_p1);
				break;
			}
			case GameEventIdDefine.AddItem:
			{
				GameEventDefault gameEventDefault4 = (GameEventDefault)_1;
				int p13 = gameEventDefault4.m_p1;
				int p14 = gameEventDefault4.m_p2;
				_0024pKc(p13, p14);
				break;
			}
			case GameEventIdDefine.RiftSectionPass:
			{
				int p12 = ((EnumableGameEvent)_1).m_p1;
				_0024rKc(p12);
				break;
			}
			case GameEventIdDefine.CompleteWayPointEvent:
			{
				EnumableGameEvent enumableGameEvent = (EnumableGameEvent)_1;
				int p10 = enumableGameEvent.m_p3;
				int p11 = enumableGameEvent.m_p1;
				_0024PKc(p10, p11);
				break;
			}
			case GameEventIdDefine.SwordCompetitionPointCompleted:
			{
				int p9 = ((GameEventDefault)_1).m_p1;
				_0024qKc(p9);
				break;
			}
			case GameEventIdDefine.CliqueChallengeVictory:
			{
				int p8 = ((GameEventDefault)_1).m_p1;
				_0024QKc(p8);
				break;
			}
			case GameEventIdDefine.ClimbTowerFinish:
			{
				ObjectGameEvent objectGameEvent = (ObjectGameEvent)_1;
				int num = objectGameEvent._0024zGb<int>(0);
				int num2 = objectGameEvent._0024zGb<int>(2);
				_0024RKc(num, num2);
				break;
			}
			case GameEventIdDefine.DivineWeaponEnhance:
			{
				GameEventDefault gameEventDefault3 = (GameEventDefault)_1;
				int p5 = gameEventDefault3.m_p1;
				DivineWeaponEnhanceGroupType p6 = (DivineWeaponEnhanceGroupType)gameEventDefault3.m_p2;
				int p7 = gameEventDefault3.m_p3;
				_0024sKc(p5, p6, p7);
				break;
			}
			case GameEventIdDefine.AbysslChallengeTopDamage:
			{
				GameEventDefault gameEventDefault2 = (GameEventDefault)_1;
				int p3 = gameEventDefault2.m_p1;
				int p4 = gameEventDefault2.m_p2;
				_0024SKc(p3, p4);
				break;
			}
			case GameEventIdDefine.TearlessGateCompleteLevel:
			{
				int p2 = ((EnumableGameEvent)_1).m_p2;
				_0024tKc(p2);
				break;
			}
			case GameEventIdDefine.SouShenExploreEventComplete:
			{
				int p = ((GameEventDefault)_1).m_p1;
				_0024TKc(p);
				break;
			}
			case GameEventIdDefine.GDTribulationChallengeBattleFirstPass:
			{
				GameEventDefault gameEventDefault = (GameEventDefault)_1;
				_0024vKc(gameEventDefault.m_p1, gameEventDefault.m_p2);
				break;
			}
			}
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024hWD(DateTime _1, DateTime _1)
	{
		List<TianDiJourneyMilestoneItem> list = new List<TianDiJourneyMilestoneItem>();
		foreach (TianDiJourneyMilestoneItem item in _0024gNb._0024cdE())
		{
			if (!(item.ReachTime < _1) && !(item.ReachTime > _1))
			{
				list.Add(item);
			}
		}
		foreach (TianDiJourneyMilestoneItem referenceMilestoneItem in m_referenceMilestoneItems)
		{
			if (!(referenceMilestoneItem.ReachTime < _1) && !(referenceMilestoneItem.ReachTime > _1))
			{
				list.Add(referenceMilestoneItem);
			}
		}
		list.Sort((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem, TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2) => tianDiJourneyMilestoneItem._0024qDd(tianDiJourneyMilestoneItem2));
		return list;
	}

	public int _0024HWD(int _1)
	{
		return _0024gNb._0024adE(RankingListType.RankingListType_BossChallengeTotalScore, _1);
	}

	public void _0024jje(TianDiJourneyMilestoneItem _1)
	{
		_0024gNb._0024CdE(_1);
	}

	public void _0024KKc()
	{
		_0024VKc();
	}

	public void _0024lKc(int _1, int _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(23);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(_1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_ReachLevel;
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem.KeyId = _1;
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024LKc(int _1, int _1, int _1, int _1, int _1)
	{
		if (_1 != 0)
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Round = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Score = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024fBD(_1, _1: true, _1);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, _1);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024gNb._0024ddE(_1, _1);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, _1);
			}
			else
			{
				_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score, _1);
			}
		}
	}

	public void _0024mKc(int _1)
	{
		IStaticActor staticActor = m_compCharacter._0024ahD(_1);
		if (staticActor == null || staticActor._0024IbC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024AhD())
		{
			if (item._0024IbC() == Rarity.Rarity_SSR)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024MKc(int _1, int _1)
	{
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(_1);
		if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
		{
			int collectCount = _0024Hlc();
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
			tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
			tianDiJourneyMilestoneItem_Collect.KeyId = mainSkinIdInGroup;
			tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
			m_gainedSkinSet.Add(mainSkinIdInGroup);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
		}
	}

	public void _0024nKc(int _1, int _1)
	{
		if (_1 != 6)
		{
			return;
		}
		IStaticActor staticActor = m_compCharacter._0024ahD(_1);
		if (staticActor == null || staticActor._0024IbC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024AhD())
		{
			if (item._0024IbC() == Rarity.Rarity_SSR && item._0024FbC() == 6)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024NKc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = m_compBasicCtxBase._0024EED().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024oKc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = Enumerable.Count(m_compBasicCtxBase._0024ReD());
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024OKc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = m_compBasicCtxBase._0024DED().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024pKc(int _1, int _1)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(_1);
		if (configDataItemInfo == null)
		{
			return;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			if (configDataItemInfo.Rarity == Rarity.Rarity_SSR && !m_gainedSsrJewelrySet.Contains(_1))
			{
				TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
				tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
				tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry;
				tianDiJourneyMilestoneItem_Collect.KeyId = configDataItemInfo.ID;
				tianDiJourneyMilestoneItem_Collect.CollectCount = m_gainedSsrJewelrySet.Count + 1;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_Collect);
				_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
				m_gainedSsrJewelrySet.Add(_1);
			}
		}
		else
		{
			if (configDataItemInfo.ItemType != ItemType.ItemType_CharacterSkin)
			{
				return;
			}
			int num = configDataItemInfo.FunParams.get_Item(0);
			if (num != 0)
			{
				int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(num);
				if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
				{
					int collectCount = _0024Hlc();
					TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect2 = new TianDiJourneyMilestoneItem_Collect();
					tianDiJourneyMilestoneItem_Collect2.ReachTime = m_compBasicCtxBase._0024Jpd();
					tianDiJourneyMilestoneItem_Collect2.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
					tianDiJourneyMilestoneItem_Collect2.KeyId = mainSkinIdInGroup;
					tianDiJourneyMilestoneItem_Collect2.CollectCount = collectCount;
					_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect2);
					m_gainedSkinSet.Add(mainSkinIdInGroup);
					_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect2.MilestoneItemType, tianDiJourneyMilestoneItem_Collect2.ReachTime, tianDiJourneyMilestoneItem_Collect2.KeyId);
				}
			}
		}
	}

	public void _0024PKc(int _1, int _1)
	{
		int chapter = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1).Chapter;
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(chapter);
		if (configDataWayPointChapterInfo != null && !m_finishedChatperMain.Contains(chapter))
		{
			int worldMapID = configDataWayPointChapterInfo.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024Glc(configDataWorldMapInfo.Type) && _1 == configDataWayPointChapterInfo.EndEventiId && m_compWorldMapBase._0024LrD(configDataWayPointChapterInfo.EndEventiId))
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main;
				tianDiJourneyMilestoneItem.KeyId = chapter;
				_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
				m_finishedChatperMain.Add(chapter);
				_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024qKc(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo != null && !m_finishedChatperSword.Contains(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID) && _0024Ilc(configDataSwordCompetitionPointInfo.BelongChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_YiJianLu;
			tianDiJourneyMilestoneItem.KeyId = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
			m_finishedChatperSword.Add(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024QKc(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return;
		}
		CliqueChallengeMode modeByLevelType = CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		if (m_compCliqueChallengeBase._0024hJD(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType))
		{
			int item = _0024Jlc(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType);
			if (!m_finishedChatperClique.Contains(item))
			{
				TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = new TianDiJourneyMilestoneItem_CliqueChallenge();
				tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime = m_compBasicCtxBase._0024Jpd();
				tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique;
				tianDiJourneyMilestoneItem_CliqueChallenge.KeyId = 0;
				tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType = (int)configDataCliqueChallengeLevelInfo.CliqueType;
				tianDiJourneyMilestoneItem_CliqueChallenge.Mode = (int)modeByLevelType;
				_0024gNb._0024DdE(tianDiJourneyMilestoneItem_CliqueChallenge);
				m_finishedChatperClique.Add(item);
				_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType, tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime, tianDiJourneyMilestoneItem_CliqueChallenge.KeyId);
			}
		}
	}

	public void _0024rKc(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_finishedChatperRift.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && _0024ilc(configDataRiftSectionInfo.ChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Rift;
			tianDiJourneyMilestoneItem.KeyId = configDataRiftSectionInfo.ChapterInfo.ID;
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
			m_finishedChatperRift.Add(configDataRiftSectionInfo.ChapterInfo.ID);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024RKc(int _1, int _1)
	{
		TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024gNb._0024EdE(_1);
		if (tianDiJourneyClimbTowerRecord == null || tianDiJourneyClimbTowerRecord.MaxDifficulty > _1)
		{
			TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord2 = new TianDiJourneyClimbTowerRecord
			{
				TowerId = _1,
				MaxDifficulty = _1
			};
			_0024gNb._0024edE(tianDiJourneyClimbTowerRecord2);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyClimbTowerUpdate, TowerId={0}, MaxDifficulty={1}", _1, _1);
		}
	}

	public void _0024sKc(int _1, DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (m_compCharacter._0024ahD(_1)._0024FJC() <= 0 || m_divinedWeaponCharSet.Contains(_1))
		{
			return;
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance;
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024Jpd();
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024AhD())
		{
			if (item._0024FJC() >= 1)
			{
				num++;
			}
		}
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024gNb._0024DdE(tianDiJourneyMilestoneItem_Collect);
		m_divinedWeaponCharSet.Add(_1);
		_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024SKc(int _1, int _1)
	{
		if (!m_reachTopDamageAbyssLevelSet.Contains(_1))
		{
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && _1 >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage)
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeNormal;
				tianDiJourneyMilestoneItem.KeyId = _1;
				_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
				m_reachTopDamageAbyssLevelSet.Add(_1);
				_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024tKc(int _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(27);
		if (configDataTianDiJourneyMilestoneTypeInfo == null)
		{
			return;
		}
		foreach (int intParam in configDataTianDiJourneyMilestoneTypeInfo.IntParams)
		{
			if (_1 >= intParam)
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_TearlessGameReachMax;
				tianDiJourneyMilestoneItem.KeyId = intParam;
				_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
				_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
			}
		}
	}

	public void _0024TKc(int _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(32);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(_1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent;
			tianDiJourneyMilestoneItem.KeyId = _1;
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
		}
	}

	protected void _0024uKc()
	{
	}

	protected void _0024UKc(ILBOperationalActivityBase _1)
	{
		if (!OperationalActivityHelper._0024Rjb(_1._0024ECe()) && _0024glc(_1._0024eCe()))
		{
			_0024gNb._0024YCE(new TianDiJourneyOperationalActivityHistory
			{
				ActivityId = _1._0024dCe(),
				StartTime = _1._0024FCe(),
				EndTime = _1._0024gCe()
			});
			_0024gNb._0024BdE(_1._0024dCe());
			_0024lPB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", _1._0024dCe());
		}
	}

	protected void _0024vKc(int _1, int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(_1);
		if (configDataGDTribulationEntryInfo != null && configDataGDTribulationChallengeBattleInfo != null && !configDataGDTribulationEntryInfo.IsResident)
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024Jpd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Challenge;
			tianDiJourneyMilestoneItem.KeyId = _1;
			tianDiJourneyMilestoneItem.Value = _1;
			_0024gNb._0024DdE(tianDiJourneyMilestoneItem);
			_0024lPB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2} Value={3}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId, tianDiJourneyMilestoneItem.Value);
		}
	}

	protected void _0024VKc()
	{
		if (m_compArenaBase._0024acD() != 0 && m_compArenaBase._0024kBD())
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = m_compArenaBase._0024acD();
			tianDiJourneyMilestoneItem_ArenaRecord.Round = m_compArenaBase._0024AcD();
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = m_compArenaBase._0024LBD();
			tianDiJourneyMilestoneItem_ArenaRecord.Score = m_compArenaBase._0024SBD();
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024fBD(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, _1: true, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			_0024gNb._0024CdE(tianDiJourneyMilestoneItem_ArenaRecord);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024gNb._0024ddE(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			}
			else
			{
				_0024lPB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score);
			}
		}
	}

	protected void _0024wKc()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024BTD())
		{
			if (_0024glc(item._0024ECe().ActivityType))
			{
				_0024gNb._0024BdE(item._0024dCe());
			}
		}
	}

	protected virtual void _0024Jje()
	{
	}

	protected void _0024WKc()
	{
		m_divinedWeaponCharSet.Clear();
		foreach (TianDiJourneyMilestoneItem item in _0024gNb._0024cdE())
		{
			if (item.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry)
			{
				if (!m_gainedSsrJewelrySet.Contains(item.KeyId))
				{
					m_gainedSsrJewelrySet.Add(item.KeyId);
				}
			}
			else if (item.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin)
			{
				if (!m_gainedSkinSet.Contains(item.KeyId))
				{
					m_gainedSkinSet.Add(item.KeyId);
				}
			}
			else if (item.MilestoneItemType == TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance && !m_divinedWeaponCharSet.Contains(item.KeyId))
			{
				m_divinedWeaponCharSet.Add(item.KeyId);
			}
		}
	}

	protected void _0024xKc()
	{
		_0024Clc();
		_0024Dlc();
		_0024elc();
		_0024Elc();
		_0024flc();
		_0024Flc();
	}

	protected void _0024XKc()
	{
		m_referenceMilestoneItems.Clear();
		_0024ZKc();
		_0024zKc();
		_0024YKc();
		_0024yKc();
		_0024Alc();
		_0024blc();
		_0024Blc();
		_0024clc();
	}

	private void _0024yKc()
	{
		foreach (TianDiJourneyOperationalActivityHistory item in _0024gNb._0024yCE())
		{
			if (m_compBasicCtxBase._0024DDD() > item.EndTime)
			{
				continue;
			}
			ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(item.ActivityId);
			if (configDataTianDiJourneyMilestoneActivityInfo == null)
			{
				continue;
			}
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(item.ActivityId);
			if (configDataOperationalActivityInfo == null || !_0024glc(configDataOperationalActivityInfo.ActivityType))
			{
				continue;
			}
			m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
			{
				MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Open,
				ReachTime = item.StartTime,
				KeyId = item.ActivityId
			});
			if (configDataTianDiJourneyMilestoneActivityInfo.OnlyShowOpen)
			{
				continue;
			}
			if (!_0024gNb._0024bdE(item.ActivityId))
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Miss,
					ReachTime = item.EndTime,
					KeyId = item.ActivityId
				});
				continue;
			}
			TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = _0024alc(item.ActivityId);
			if (tianDiJourneyMilestoneItem_ActivityBase != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join;
				tianDiJourneyMilestoneItem_ActivityBase.ReachTime = item.EndTime;
				tianDiJourneyMilestoneItem_ActivityBase.KeyId = item.ActivityId;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_ActivityBase);
			}
		}
	}

	private void _0024YKc()
	{
		DateTime reachTime = m_compBasicCtxBase._0024DDD();
		m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
		{
			MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_CreateRole,
			ReachTime = reachTime
		});
	}

	private void _0024zKc()
	{
		foreach (KeyValuePair<int, ConfigDataPeakArenaSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataPeakArenaSeasonInfo())
		{
			ConfigDataPeakArenaSeasonInfo value = item.Value;
			if (value.PlayOffSeasonNum > 0)
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonStart,
					ReachTime = value.StartDate,
					KeyId = value.ID
				});
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonStart,
					ReachTime = value.PlayOff256StartDateTime,
					KeyId = value.ID
				});
				PeakArenaInfo peakArenaInfo = m_compPeakArenaBase._0024nUD(item.Key);
				if (peakArenaInfo != null)
				{
					m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem_PeakArenaRank
					{
						MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaRank_SeasonRecord,
						ReachTime = value.FinishDate,
						KeyId = value.ID,
						Grade = peakArenaInfo.Grade,
						Score = peakArenaInfo.Score
					});
					m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem_PeakArenaPlayOff
					{
						MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_PeakArenaPlayOff_SeasonRecord,
						ReachTime = value.FinishDate,
						KeyId = value.ID,
						Rank = peakArenaInfo.PlayOffRank
					});
				}
			}
		}
	}

	private void _0024ZKc()
	{
		if (!(m_compBasicCtxBase._0024NDD() == DateTime.MinValue))
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			DateTime dateTime = UnnaturalTimeCalculator._0024RMb(m_compBasicCtxBase._0024Jpd());
			ConfigableConstId configableConstId = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(configableConstId);
			DateTime dateTime2 = arenaCirculationStartTime;
			while (dateTime2 <= dateTime)
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonStart,
					ReachTime = dateTime2,
					KeyId = 0
				});
				dateTime2 = dateTime2.AddDays(configDataConfigableConstInt);
			}
		}
	}

	protected TianDiJourneyMilestoneItem_ActivityBase _0024alc(int _1)
	{
		TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = new TianDiJourneyMilestoneItem_ActivityBase();
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(_1);
		ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(_1);
		switch (configDataOperationalActivityInfo.ActivityType)
		{
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_QianNv:
		case OperationalActivityType.OperationalActivityType_GreenSnake:
		case OperationalActivityType.OperationalActivityType_DunHuang:
		case OperationalActivityType.OperationalActivityType_XiyouStory:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_FengShenStory:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
		case OperationalActivityType.OperationalActivityType_KongShanLaiKe:
		case OperationalActivityType.OperationalActivityType_NoNameBook:
		{
			if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value4))
			{
				break;
			}
			int num9 = 0;
			int num10 = 0;
			for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(value4.StartID); configDataUnrealSeaInfo2 != null; configDataUnrealSeaInfo2 = configDataUnrealSeaInfo2.Next)
			{
				num9++;
				if (m_compUnrealSeaBase._0024XTD(configDataUnrealSeaInfo2.ID))
				{
					num10++;
				}
			}
			int completeRate5 = 100;
			if (num9 != 0)
			{
				completeRate5 = (int)((double)num10 * 100.0 / (double)num9);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate5;
			break;
		}
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		{
			ConfigDataMoziContent moziContentByActivityId = ConfigDataLoader.Instance.GetMoziContentByActivityId(_1);
			if (moziContentByActivityId == null)
			{
				break;
			}
			int num6 = 0;
			int num7 = 0;
			foreach (ConfigDataMoziBattleSectionInfo storyBattleInfo in moziContentByActivityId.StoryBattleInfos)
			{
				num6++;
				if (m_compMotseTheoryBase._0024puD(storyBattleInfo.ID))
				{
					num7++;
				}
			}
			int completeRate3 = 100;
			if (num6 != 0)
			{
				completeRate3 = (int)((double)num7 * 100.0 / (double)num6);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate3;
			tianDiJourneyMilestoneItem_ActivityBase.Score = m_compMotseTheoryBase._0024LuD(moziContentByActivityId.ID);
			break;
		}
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
		{
			ConfigDataLoader.Instance.GetAllConfigDataStrangeMazeInfo();
			ConfigDataStrangeMazeInfo value5 = null;
			if (ConfigDataStrangeMazeInfo.Activity2Info.TryGetValue(_1, out value5))
			{
				int _2 = 0;
				int _3 = 0;
				_0024hlc(value5.WorldMapId, out _2, out _3);
				int completeRate6 = 100;
				if (_2 != 0)
				{
					completeRate6 = (int)((double)_3 * 100.0 / (double)_2);
				}
				tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate6;
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_XianJian:
		{
			int num11 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				num11 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3;
			}
			int _4 = 0;
			int _5 = 0;
			_0024hlc(num11, out _4, out _5);
			int completeRate7 = 100;
			if (_4 != 0)
			{
				completeRate7 = (int)((double)_5 * 100.0 / (double)_4);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate7;
			break;
		}
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
		{
			int num12 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				num12 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3;
			}
			int _6 = 0;
			int _7 = 0;
			_0024hlc(num12, out _6, out _7);
			int completeRate8 = 100;
			if (_6 != 0)
			{
				completeRate8 = (int)((double)_7 * 100.0 / (double)_6);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate8;
			break;
		}
		case OperationalActivityType.OperationalActivityType_ClimbTower:
		{
			int num5 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				num5 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			}
			ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(num5);
			if (configDataClimbTowerActivityInfo != null && configDataClimbTowerActivityInfo.TowerID.Count != 0)
			{
				TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024gNb._0024EdE(configDataClimbTowerActivityInfo.TowerID.get_Item(0));
				if (tianDiJourneyClimbTowerRecord != null)
				{
					tianDiJourneyMilestoneItem_ActivityBase.Difficulty = tianDiJourneyClimbTowerRecord.MaxDifficulty;
				}
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
		{
			ConfigDataTianDiZhanJiEntryInfo value2 = null;
			if (!ConfigDataTianDiZhanJiEntryInfo.Activity2Info.TryGetValue(_1, out value2))
			{
				break;
			}
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = m_compTianDiZhanJiBase._0024EWD(value2.ID);
			if (tianDiZhanJiEntryInfo != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.Score = tianDiZhanJiEntryInfo.HistoryMaxScore;
			}
			tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024gNb._0024adE(RankingListType.RankingListType_TianDiZhanJiTotalScore, value2.ID);
			if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value3))
			{
				break;
			}
			int num3 = 0;
			int num4 = 0;
			for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(value3.StartID); configDataUnrealSeaInfo != null; configDataUnrealSeaInfo = configDataUnrealSeaInfo.Next)
			{
				num3++;
				if (m_compUnrealSeaBase._0024xTD(configDataUnrealSeaInfo.ID))
				{
					num4++;
				}
			}
			int completeRate2 = 100;
			if (num3 != 0)
			{
				completeRate2 = (int)((double)num4 * 100.0 / (double)num3);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate2;
			break;
		}
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
		{
			if (configDataTianDiJourneyMilestoneActivityInfo == null)
			{
				break;
			}
			BossChallengeExEntryInfo bossChallengeExEntryInfo = m_compBossChallengeEx._0024HfD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
			int count = bossChallengeExEntryInfo.LevelInfos.Count;
			int num8 = 0;
			foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in bossChallengeExEntryInfo.LevelInfos)
			{
				if (levelInfo.Value.State != BossChallengeExLevelSate.New)
				{
					num8++;
				}
			}
			int completeRate4 = 100;
			if (count != 0)
			{
				completeRate4 = (int)((double)num8 * 100.0 / (double)count);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate4;
			break;
		}
		case OperationalActivityType.OperationalActivityType_YunShan:
		{
			int p = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			int num = 0;
			int num2 = 0;
			foreach (KeyValuePair<int, ConfigDataYunShanEventInfo> item in ConfigDataLoader.Instance.GetAllConfigDataYunShanEventInfo())
			{
				ConfigDataYunShanEventInfo value = item.Value;
				if (!value.IsProgress)
				{
					continue;
				}
				ConfigDataYunShanAreaInfo areaInfo = value.GetAreaInfo();
				if (areaInfo != null && areaInfo.EntryId == p)
				{
					num++;
					if (m_compYunShanBase._0024fAD(p, value.ID))
					{
						num2++;
					}
				}
			}
			int completeRate = 0;
			if (num != 0)
			{
				completeRate = (int)((double)num2 * 100.0 / (double)num);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate;
			break;
		}
		}
		if (configDataTianDiJourneyMilestoneActivityInfo != null)
		{
			if (configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId != 0)
			{
				int score = m_compBossChallenge._0024xED(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024gNb._0024adE(RankingListType.RankingListType_BossChallengeTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
			}
			if (configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId != 0)
			{
				BossChallengeExEntryInfo bossChallengeExEntryInfo2 = m_compBossChallengeEx._0024HfD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = bossChallengeExEntryInfo2.ChallengeBestResult.ScoreInfo.Score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024gNb._0024adE(RankingListType.RankingListType_BossChallengeExTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
			}
		}
		return tianDiJourneyMilestoneItem_ActivityBase;
	}

	protected void _0024Alc()
	{
		m_gainedSsrJewelrySet.Clear();
		foreach (KeyValuePair<int, DateTime> item in m_compBagBase._0024LCD())
		{
			ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(item.Key);
			if (configDataItemInfo != null && configDataItemInfo.Rarity == Rarity.Rarity_SSR)
			{
				if (!m_gainedSsrJewelrySet.Contains(item.Key))
				{
					m_gainedSsrJewelrySet.Add(item.Key);
				}
				TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
				tianDiJourneyMilestoneItem_Collect.ReachTime = item.Value;
				tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry;
				tianDiJourneyMilestoneItem_Collect.KeyId = configDataItemInfo.ID;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_Collect);
			}
		}
	}

	protected void _0024blc()
	{
	}

	protected void _0024Blc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonInfo())
		{
			ConfigDataSelfBuildSectSeasonInfo value = item.Value;
			if (m_compBasicCtxBase._0024Jpd() < value.StartDate)
			{
				continue;
			}
			m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
			{
				MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonStart,
				ReachTime = value.StartDate,
				KeyId = value.ID
			});
			if (!(m_compBasicCtxBase._0024Jpd() < value.FinishDate))
			{
				TianDiJourneySBSectSeasonRecord tianDiJourneySBSectSeasonRecord = _0024gNb._0024gdE(value.ID);
				if (tianDiJourneySBSectSeasonRecord != null)
				{
					m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem_SelfBuildSectRecord
					{
						MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonEnd,
						ReachTime = value.FinishDate,
						KeyId = value.ID,
						SeasonId = value.ID,
						Score = tianDiJourneySBSectSeasonRecord.Force,
						Rank = tianDiJourneySBSectSeasonRecord.Rank
					});
				}
			}
		}
	}

	protected void _0024clc()
	{
		foreach (KeyValuePair<int, ConfigDataGDTribulationEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationEntryInfo())
		{
			TianDiJourneyGDTribulationBossRecord tianDiJourneyGDTribulationBossRecord = _0024gNb._0024hdE(item.Key);
			if (tianDiJourneyGDTribulationBossRecord != null)
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem_GDTribulationBoss
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Boss,
					ReachTime = tianDiJourneyGDTribulationBossRecord.EndTime,
					KeyId = tianDiJourneyGDTribulationBossRecord.EntryId,
					Score = tianDiJourneyGDTribulationBossRecord.Score,
					Rank = tianDiJourneyGDTribulationBossRecord.Rank,
					StartTime = tianDiJourneyGDTribulationBossRecord.StartTime
				});
			}
		}
	}

	protected void _0024Clc()
	{
		m_gainedSkinSet.Clear();
		foreach (int item in (from bagItem in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_CharacterSkin)
			select bagItem.ItemConfig.FunParams.First()).ToList())
		{
			int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item);
			if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
			{
				m_gainedSkinSet.Add(mainSkinIdInGroup);
			}
		}
		foreach (IStaticActor item2 in m_compCharacter._0024AhD())
		{
			foreach (int item3 in item2._0024jGd())
			{
				int mainSkinIdInGroup2 = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item3);
				if (!m_gainedSkinSet.Contains(mainSkinIdInGroup2))
				{
					m_gainedSkinSet.Add(mainSkinIdInGroup2);
				}
			}
		}
	}

	protected void _0024dlc()
	{
		foreach (IStaticActor item in m_compCharacter._0024AhD())
		{
			if (item._0024FJC() >= 1)
			{
				int characterId = item.GetCharacterId();
				if (!m_divinedWeaponCharSet.Contains(characterId))
				{
					_0024sKc(characterId, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0);
				}
			}
		}
	}

	protected void _0024Dlc()
	{
		m_finishedChatperMain.Clear();
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			int worldMapID = item.Value.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024Glc(configDataWorldMapInfo.Type) && m_compWorldMapBase._0024LrD(item.Value.EndEventiId) && !m_finishedChatperMain.Contains(item.Key))
			{
				m_finishedChatperMain.Add(item.Key);
			}
		}
	}

	protected void _0024elc()
	{
		m_finishedChatperRift.Clear();
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (_0024ilc(item.Value) && !m_finishedChatperRift.Contains(item.Key))
			{
				m_finishedChatperRift.Add(item.Key);
			}
		}
	}

	protected void _0024Elc()
	{
		m_finishedChatperSword.Clear();
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			if (_0024Ilc(item.Value) && !m_finishedChatperSword.Contains(item.Key))
			{
				m_finishedChatperSword.Add(item.Key);
			}
		}
	}

	protected void _0024flc()
	{
		m_finishedChatperClique.Clear();
		if (m_compCliqueChallengeBase._0024wjD() == null)
		{
			return;
		}
		CliqueChallengeMode[] array = new CliqueChallengeMode[2]
		{
			CliqueChallengeMode.CliqueChallengeMode_Normal,
			CliqueChallengeMode.CliqueChallengeMode_Challenge
		};
		foreach (CliqueChallengeMode cliqueChallengeMode in array)
		{
			foreach (CliqueChallengeCliqueType value in Enum.GetValues(typeof(CliqueChallengeCliqueType)))
			{
				if (m_compCliqueChallengeBase._0024hJD(value, cliqueChallengeMode))
				{
					int item = _0024Jlc(value, cliqueChallengeMode);
					if (!m_finishedChatperClique.Contains(item))
					{
						m_finishedChatperClique.Add(item);
					}
				}
			}
		}
	}

	protected void _0024Flc()
	{
		m_reachTopDamageAbyssLevelSet.Clear();
		foreach (IAbysslChallengeLevelBase item in m_compAbysslChallengeBase._0024TAD<IAbysslChallengeLevelBase>())
		{
			int num = item._0024iEE();
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(num);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && item._0024KEE() >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage && !m_reachTopDamageAbyssLevelSet.Contains(num))
			{
				m_reachTopDamageAbyssLevelSet.Add(num);
			}
		}
	}

	protected bool _0024glc(OperationalActivityType _1)
	{
		switch (_1)
		{
		case OperationalActivityType.OperationalActivityType_UnrealSea:
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		case OperationalActivityType.OperationalActivityType_XianJian:
		case OperationalActivityType.OperationalActivityType_ClimbTower:
		case OperationalActivityType.OperationalActivityType_SpringFestival:
		case OperationalActivityType.OperationalActivityType_QianNv:
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
		case OperationalActivityType.OperationalActivityType_BossChallengeEx:
		case OperationalActivityType.OperationalActivityType_GreenSnake:
		case OperationalActivityType.OperationalActivityType_TianDiZhanJi:
		case OperationalActivityType.OperationalActivityType_DunHuang:
		case OperationalActivityType.OperationalActivityType_YunShan:
		case OperationalActivityType.OperationalActivityType_XiyouStory:
		case OperationalActivityType.OperationalActivityType_DianCang:
		case OperationalActivityType.OperationalActivityType_FengShenStory:
		case OperationalActivityType.OperationalActivityType_LibaiStory:
		case OperationalActivityType.OperationalActivityType_UnrealSeaAnniversary:
		case OperationalActivityType.OperationalActivityType_UnrealSeaSanGuo:
		case OperationalActivityType.OperationalActivityType_TaiWuXiShuai:
		case OperationalActivityType.OperationalActivityType_KongShanLaiKe:
		case OperationalActivityType.OperationalActivityType_NoNameBook:
			return true;
		default:
			return false;
		}
	}

	protected bool _0024Glc(WorldMapType _1)
	{
		if ((uint)(_1 - 1) <= 1u || _1 == WorldMapType.WorldMapType_NewNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024hlc(int _1, out int _1, out int _1)
	{
		_1 = 0;
		_1 = 0;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(_1);
		if (configDataWorldMapInfo == null)
		{
			return;
		}
		foreach (ConfigDataWayPointChapterInfo value in configDataWorldMapInfo.ChapterId2Info.Values)
		{
			foreach (ConfigDataWayPointInfo wayPoint in value.WayPoints)
			{
				if (wayPoint.WayPointType != WayPointType.WayPointType_Event || wayPoint.Events.Count == 0)
				{
					continue;
				}
				_1++;
				bool flag = false;
				foreach (ConfigDataWayPointEventInfo @event in wayPoint.Events)
				{
					if (m_compWorldMapBase._0024LrD(@event.ID))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					_1++;
				}
			}
		}
	}

	protected int _0024Hlc()
	{
		List<int> list = (from bagItem in m_compBagBase._0024LcD<BagItem>(ItemType.ItemType_CharacterSkin)
			select bagItem.ItemConfig.FunParams.First()).ToList();
		IEnumerable<IStaticActor> enumerable = m_compCharacter._0024AhD();
		List<int>  = new List<int>();
		int num = 0;
		foreach (IStaticActor item in enumerable)
		{
			num++;
			.AddRange(item._0024jGd());
		}
		.AddRange(list);
		ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref );
		return Enumerable.Count() - num + Enumerable.Count(list);
	}

	protected bool _0024ilc(ConfigDataRiftChapterInfo _1)
	{
		bool result = true;
		foreach (int riftSectionId in _1.RiftSectionIds)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionId);
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_compRiftBase._0024aRD(riftSectionId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024Ilc(ConfigDataSwordCompetitionChapterInfo _1)
	{
		bool result = true;
		foreach (int swordCompetitionPointId in _1.SwordCompetitionPointIds)
		{
			if (!m_compSwordCompetitionBase._0024zwD(swordCompetitionPointId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024jlc(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		ICliqueChallenge cliqueChallenge = m_compCliqueChallengeBase._0024wjD();
		if (cliqueChallenge == null)
		{
			return false;
		}
		cliqueChallenge.GetPassDictByMode(_1).TryGetValue(_1, out var value);
		int num = 0;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			num = configDataCliqueChallengeLevelInfo.Level;
		}
		bool result = true;
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.CliqueType == _1 && CliqueChallengeHelper.GetModeByLevelType(item.Value.LevelType) == _1 && item.Value.Level > num)
			{
				result = false;
			}
		}
		return result;
	}

	protected int _0024Jlc(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		return ((int)(_1 & (CliqueChallengeCliqueType)0xFF) << 8) | (int)(_1 & (CliqueChallengeMode)0xFF);
	}
}
