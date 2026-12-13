using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiJourneyBase(IGamePlayerCompOwner _1) : GamePlayerCompBase(_1), IGamePlayerCompTianDiJourneyBase, IGamePlayerComp, IGamePlayerTianDiJourneyBase, IGameEventPipeListener
{
	private static readonly HashSet<GameEventIdDefine> _0024gqb = new HashSet<GameEventIdDefine>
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

	private ITianDiJourneyDataContainerBase _0024Gqb;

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
		_0024Gqb = _0024fQB()._0024cQd();
		m_compArenaBase = _0024fQB()._0024ypD<GamePlayerCompArenaBase>("Arena");
		m_compBasicCtxBase = _0024fQB()._0024ypD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024fQB()._0024ypD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compCharacter = _0024fQB()._0024ypD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024fQB()._0024ypD<IGamePlayerCompBattleBase>("Battle");
		m_compWorldMapBase = _0024fQB()._0024ypD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compUnrealSeaBase = _0024fQB()._0024ypD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compClimbTowerBase = _0024fQB()._0024ypD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compMotseTheoryBase = _0024fQB()._0024ypD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBossChallenge = _0024fQB()._0024ypD<IGamePlayerCompBossChallengeBase>("BossChallenge");
		m_compBossChallengeEx = _0024fQB()._0024ypD<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		m_compOperationalActivityBase = _0024fQB()._0024ypD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compTianDiZhanJiBase = _0024fQB()._0024ypD<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		m_compRiftBase = _0024fQB()._0024ypD<IGamePlayerCompRiftBase>("Rift");
		m_compSwordCompetitionBase = _0024fQB()._0024ypD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compCliqueChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBagBase = _0024fQB()._0024ypD<IGamePlayerCompBagBase>("Bag");
		m_compAbysslChallengeBase = _0024fQB()._0024ypD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compBuddhaBase = _0024fQB()._0024ypD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compYunShanBase = _0024fQB()._0024ypD<IGamePlayerCompYunShanBase>("YunShan");
		m_compFishBase = _0024fQB()._0024ypD<IGamePlayerCompFishBase>("Fish");
		m_compEventPipeBase = _0024fQB()._0024ypD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024PsD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase iLBOperationalActivityBase) =>
		{
			if (!OperationalActivityHelper._0024vjb(iLBOperationalActivityBase._0024QIe()) && _0024FNc(iLBOperationalActivityBase._0024qIe()))
			{
				_0024Gqb._0024hJE(new TianDiJourneyOperationalActivityHistory
				{
					ActivityId = iLBOperationalActivityBase._0024pIe(),
					StartTime = iLBOperationalActivityBase._0024RIe(),
					EndTime = iLBOperationalActivityBase._0024sIe()
				});
				_0024Gqb._0024kJE(iLBOperationalActivityBase._0024pIe());
				_0024gQB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", iLBOperationalActivityBase._0024pIe());
			}
		};
		return true;
	}

	public override bool _0024VSd()
	{
		if (!base._0024VSd())
		{
			return false;
		}
		_0024Vnc();
		_0024Vpe();
		_0024xnc();
		_0024Wnc();
		_0024wnc();
		_0024CNc();
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024Ehb()._0024ghb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024gqb.ToList();
	}

	public void OnEvent(GameEvent _1)
	{
		if (_0024gqb.Contains(_1.m_eventId))
		{
			switch (_1.m_eventId)
			{
			case GameEventIdDefine.PlayerLogout:
				_0024knc();
				break;
			case GameEventIdDefine.PlayerLevelUp:
			{
				GameEventDefault gameEventDefault9 = (GameEventDefault)_1;
				int p22 = gameEventDefault9.m_p1;
				int p23 = gameEventDefault9.m_p2;
				_0024Knc(p22, p23);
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
				_0024Lnc(p21);
				break;
			}
			case GameEventIdDefine.CharAddSkin:
			{
				GameEventDefault gameEventDefault7 = (GameEventDefault)_1;
				int p19 = gameEventDefault7.m_p1;
				int p20 = gameEventDefault7.m_p2;
				_0024mnc(p19, p20);
				break;
			}
			case GameEventIdDefine.CharacterStarUp:
			{
				GameEventDefault gameEventDefault6 = (GameEventDefault)_1;
				int p17 = gameEventDefault6.m_p1;
				int p18 = gameEventDefault6.m_p2;
				_0024Mnc(p17, p18);
				break;
			}
			case GameEventIdDefine.AddPet:
			{
				int p16 = ((GameEventDefault)_1).m_p1;
				_0024nnc(p16);
				break;
			}
			case GameEventIdDefine.AddTitleId:
			{
				int p15 = ((GameEventDefault)_1).m_p1;
				_0024Nnc(p15);
				break;
			}
			case GameEventIdDefine.AddHeadFrame:
			{
				GameEventDefault gameEventDefault5 = (GameEventDefault)_1;
				_0024onc(gameEventDefault5.m_p1);
				break;
			}
			case GameEventIdDefine.AddItem:
			{
				GameEventDefault gameEventDefault4 = (GameEventDefault)_1;
				int p13 = gameEventDefault4.m_p1;
				int p14 = gameEventDefault4.m_p2;
				_0024Onc(p13, p14);
				break;
			}
			case GameEventIdDefine.RiftSectionPass:
			{
				int p12 = ((EnumableGameEvent)_1).m_p1;
				_0024Qnc(p12);
				break;
			}
			case GameEventIdDefine.CompleteWayPointEvent:
			{
				EnumableGameEvent enumableGameEvent = (EnumableGameEvent)_1;
				int p10 = enumableGameEvent.m_p3;
				int p11 = enumableGameEvent.m_p1;
				_0024pnc(p10, p11);
				break;
			}
			case GameEventIdDefine.SwordCompetitionPointCompleted:
			{
				int p9 = ((GameEventDefault)_1).m_p1;
				_0024Pnc(p9);
				break;
			}
			case GameEventIdDefine.CliqueChallengeVictory:
			{
				int p8 = ((GameEventDefault)_1).m_p1;
				_0024qnc(p8);
				break;
			}
			case GameEventIdDefine.ClimbTowerFinish:
			{
				ObjectGameEvent objectGameEvent = (ObjectGameEvent)_1;
				int num = objectGameEvent._0024Bhb<int>(0);
				int num2 = objectGameEvent._0024Bhb<int>(2);
				_0024rnc(num, num2);
				break;
			}
			case GameEventIdDefine.DivineWeaponEnhance:
			{
				GameEventDefault gameEventDefault3 = (GameEventDefault)_1;
				int p5 = gameEventDefault3.m_p1;
				DivineWeaponEnhanceGroupType p6 = (DivineWeaponEnhanceGroupType)gameEventDefault3.m_p2;
				int p7 = gameEventDefault3.m_p3;
				_0024Rnc(p5, p6, p7);
				break;
			}
			case GameEventIdDefine.AbysslChallengeTopDamage:
			{
				GameEventDefault gameEventDefault2 = (GameEventDefault)_1;
				int p3 = gameEventDefault2.m_p1;
				int p4 = gameEventDefault2.m_p2;
				_0024snc(p3, p4);
				break;
			}
			case GameEventIdDefine.TearlessGateCompleteLevel:
			{
				int p2 = ((EnumableGameEvent)_1).m_p2;
				_0024Snc(p2);
				break;
			}
			case GameEventIdDefine.SouShenExploreEventComplete:
			{
				int p = ((GameEventDefault)_1).m_p1;
				_0024tnc(p);
				break;
			}
			case GameEventIdDefine.GDTribulationChallengeBattleFirstPass:
			{
				GameEventDefault gameEventDefault = (GameEventDefault)_1;
				_0024Unc(gameEventDefault.m_p1, gameEventDefault.m_p2);
				break;
			}
			}
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024YBe(DateTime _1, DateTime _1)
	{
		List<TianDiJourneyMilestoneItem> list = new List<TianDiJourneyMilestoneItem>();
		foreach (TianDiJourneyMilestoneItem item in _0024Gqb._0024KJE())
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
		list.Sort((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem, TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem2) => tianDiJourneyMilestoneItem._0024sid(tianDiJourneyMilestoneItem2));
		return list;
	}

	public int _0024zBe(int _1)
	{
		return _0024Gqb._0024IJE(RankingListType.RankingListType_BossChallengeTotalScore, _1);
	}

	public void _0024vpe(TianDiJourneyMilestoneItem _1)
	{
		_0024Gqb._0024lJE(_1);
	}

	public void _0024knc()
	{
		_0024vnc();
	}

	public void _0024Knc(int _1, int _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(23);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(_1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_ReachLevel;
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem.KeyId = _1;
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024lnc(int _1, int _1, int _1, int _1, int _1)
	{
		if (_1 != 0)
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Round = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.Score = _1;
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024DGD(_1, _1: true, _1);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, _1);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024Gqb._0024LJE(_1, _1);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, _1);
			}
			else
			{
				_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score, _1);
			}
		}
	}

	public void _0024Lnc(int _1)
	{
		IStaticActor staticActor = m_compCharacter._0024qmD(_1);
		if (staticActor == null || staticActor._0024EFC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024QmD())
		{
			if (item._0024EFC() == Rarity.Rarity_SSR)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024mnc(int _1, int _1)
	{
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(_1);
		if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
		{
			int collectCount = _0024hNc();
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
			tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
			tianDiJourneyMilestoneItem_Collect.KeyId = mainSkinIdInGroup;
			tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
			m_gainedSkinSet.Add(mainSkinIdInGroup);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
		}
	}

	public void _0024Mnc(int _1, int _1)
	{
		if (_1 != 6)
		{
			return;
		}
		IStaticActor staticActor = m_compCharacter._0024qmD(_1);
		if (staticActor == null || staticActor._0024EFC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024QmD())
		{
			if (item._0024EFC() == Rarity.Rarity_SSR && item._0024BFC() == 6)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024nnc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = m_compBasicCtxBase._0024dJD().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024Nnc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = Enumerable.Count(m_compBasicCtxBase._0024qjD());
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024onc(int _1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame;
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int collectCount = m_compBasicCtxBase._0024cJD().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024Onc(int _1, int _1)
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
				tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
				tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry;
				tianDiJourneyMilestoneItem_Collect.KeyId = configDataItemInfo.ID;
				tianDiJourneyMilestoneItem_Collect.CollectCount = m_gainedSsrJewelrySet.Count + 1;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_Collect);
				_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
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
					int collectCount = _0024hNc();
					TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect2 = new TianDiJourneyMilestoneItem_Collect();
					tianDiJourneyMilestoneItem_Collect2.ReachTime = m_compBasicCtxBase._0024NTd();
					tianDiJourneyMilestoneItem_Collect2.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
					tianDiJourneyMilestoneItem_Collect2.KeyId = mainSkinIdInGroup;
					tianDiJourneyMilestoneItem_Collect2.CollectCount = collectCount;
					_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect2);
					m_gainedSkinSet.Add(mainSkinIdInGroup);
					_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect2.MilestoneItemType, tianDiJourneyMilestoneItem_Collect2.ReachTime, tianDiJourneyMilestoneItem_Collect2.KeyId);
				}
			}
		}
	}

	public void _0024pnc(int _1, int _1)
	{
		int chapter = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(_1).Chapter;
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(chapter);
		if (configDataWayPointChapterInfo != null && !m_finishedChatperMain.Contains(chapter))
		{
			int worldMapID = configDataWayPointChapterInfo.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024gNc(configDataWorldMapInfo.Type) && _1 == configDataWayPointChapterInfo.EndEventiId && m_compWorldMapBase._0024dWD(configDataWayPointChapterInfo.EndEventiId))
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main;
				tianDiJourneyMilestoneItem.KeyId = chapter;
				_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
				m_finishedChatperMain.Add(chapter);
				_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024Pnc(int _1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(_1);
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo != null && !m_finishedChatperSword.Contains(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID) && _0024iNc(configDataSwordCompetitionPointInfo.BelongChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_YiJianLu;
			tianDiJourneyMilestoneItem.KeyId = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
			m_finishedChatperSword.Add(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024qnc(int _1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(_1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return;
		}
		CliqueChallengeMode modeByLevelType = CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		if (m_compCliqueChallengeBase._0024xOD(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType))
		{
			int item = _0024jNc(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType);
			if (!m_finishedChatperClique.Contains(item))
			{
				TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = new TianDiJourneyMilestoneItem_CliqueChallenge();
				tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime = m_compBasicCtxBase._0024NTd();
				tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique;
				tianDiJourneyMilestoneItem_CliqueChallenge.KeyId = 0;
				tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType = (int)configDataCliqueChallengeLevelInfo.CliqueType;
				tianDiJourneyMilestoneItem_CliqueChallenge.Mode = (int)modeByLevelType;
				_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_CliqueChallenge);
				m_finishedChatperClique.Add(item);
				_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType, tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime, tianDiJourneyMilestoneItem_CliqueChallenge.KeyId);
			}
		}
	}

	public void _0024Qnc(int _1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(_1);
		if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_finishedChatperRift.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && _0024HNc(configDataRiftSectionInfo.ChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Rift;
			tianDiJourneyMilestoneItem.KeyId = configDataRiftSectionInfo.ChapterInfo.ID;
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
			m_finishedChatperRift.Add(configDataRiftSectionInfo.ChapterInfo.ID);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024rnc(int _1, int _1)
	{
		TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024Gqb._0024nJE(_1);
		if (tianDiJourneyClimbTowerRecord == null || tianDiJourneyClimbTowerRecord.MaxDifficulty > _1)
		{
			TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord2 = new TianDiJourneyClimbTowerRecord
			{
				TowerId = _1,
				MaxDifficulty = _1
			};
			_0024Gqb._0024MJE(tianDiJourneyClimbTowerRecord2);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyClimbTowerUpdate, TowerId={0}, MaxDifficulty={1}", _1, _1);
		}
	}

	public void _0024Rnc(int _1, DivineWeaponEnhanceGroupType _1, int _1)
	{
		if (m_compCharacter._0024qmD(_1)._0024coC() <= 0 || m_divinedWeaponCharSet.Contains(_1))
		{
			return;
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance;
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024NTd();
		tianDiJourneyMilestoneItem_Collect.KeyId = _1;
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024QmD())
		{
			if (item._0024coC() >= 1)
			{
				num++;
			}
		}
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024Gqb._0024mJE(tianDiJourneyMilestoneItem_Collect);
		m_divinedWeaponCharSet.Add(_1);
		_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024snc(int _1, int _1)
	{
		if (!m_reachTopDamageAbyssLevelSet.Contains(_1))
		{
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(_1);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && _1 >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage)
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeNormal;
				tianDiJourneyMilestoneItem.KeyId = _1;
				_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
				m_reachTopDamageAbyssLevelSet.Add(_1);
				_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024Snc(int _1)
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
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_TearlessGameReachMax;
				tianDiJourneyMilestoneItem.KeyId = intParam;
				_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
				_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
			}
		}
	}

	public void _0024tnc(int _1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(32);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(_1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent;
			tianDiJourneyMilestoneItem.KeyId = _1;
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
		}
	}

	protected void _0024Tnc()
	{
	}

	protected void _0024unc(ILBOperationalActivityBase _1)
	{
		if (!OperationalActivityHelper._0024vjb(_1._0024QIe()) && _0024FNc(_1._0024qIe()))
		{
			_0024Gqb._0024hJE(new TianDiJourneyOperationalActivityHistory
			{
				ActivityId = _1._0024pIe(),
				StartTime = _1._0024RIe(),
				EndTime = _1._0024sIe()
			});
			_0024Gqb._0024kJE(_1._0024pIe());
			_0024gQB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", _1._0024pIe());
		}
	}

	protected void _0024Unc(int _1, int _1)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(_1);
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(_1);
		if (configDataGDTribulationEntryInfo != null && configDataGDTribulationChallengeBattleInfo != null && !configDataGDTribulationEntryInfo.IsResident)
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024NTd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Challenge;
			tianDiJourneyMilestoneItem.KeyId = _1;
			tianDiJourneyMilestoneItem.Value = _1;
			_0024Gqb._0024mJE(tianDiJourneyMilestoneItem);
			_0024gQB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2} Value={3}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId, tianDiJourneyMilestoneItem.Value);
		}
	}

	protected void _0024vnc()
	{
		if (m_compArenaBase._0024YGD() != 0 && m_compArenaBase._0024IGD())
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = m_compArenaBase._0024YGD();
			tianDiJourneyMilestoneItem_ArenaRecord.Round = m_compArenaBase._0024zGD();
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = m_compArenaBase._0024kGD();
			tianDiJourneyMilestoneItem_ArenaRecord.Score = m_compArenaBase._0024rGD();
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024DGD(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, _1: true, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			_0024Gqb._0024lJE(tianDiJourneyMilestoneItem_ArenaRecord);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024Gqb._0024LJE(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			}
			else
			{
				_0024gQB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score);
			}
		}
	}

	protected void _0024Vnc()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024tYD())
		{
			if (_0024FNc(item._0024QIe().ActivityType))
			{
				_0024Gqb._0024kJE(item._0024pIe());
			}
		}
	}

	protected virtual void _0024Vpe()
	{
	}

	protected void _0024wnc()
	{
		m_divinedWeaponCharSet.Clear();
		foreach (TianDiJourneyMilestoneItem item in _0024Gqb._0024KJE())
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

	protected void _0024Wnc()
	{
		_0024cNc();
		_0024dNc();
		_0024DNc();
		_0024eNc();
		_0024ENc();
		_0024fNc();
	}

	protected void _0024xnc()
	{
		m_referenceMilestoneItems.Clear();
		_0024znc();
		_0024Ync();
		_0024ync();
		_0024Xnc();
		_0024aNc();
		_0024ANc();
		_0024bNc();
		_0024BNc();
	}

	private void _0024Xnc()
	{
		foreach (TianDiJourneyOperationalActivityHistory item in _0024Gqb._0024GJE())
		{
			if (m_compBasicCtxBase._0024cID() > item.EndTime)
			{
				continue;
			}
			ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(item.ActivityId);
			if (configDataTianDiJourneyMilestoneActivityInfo == null)
			{
				continue;
			}
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(item.ActivityId);
			if (configDataOperationalActivityInfo == null || !_0024FNc(configDataOperationalActivityInfo.ActivityType))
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
			if (!_0024Gqb._0024JJE(item.ActivityId))
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Miss,
					ReachTime = item.EndTime,
					KeyId = item.ActivityId
				});
				continue;
			}
			TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = _0024Znc(item.ActivityId);
			if (tianDiJourneyMilestoneItem_ActivityBase != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join;
				tianDiJourneyMilestoneItem_ActivityBase.ReachTime = item.EndTime;
				tianDiJourneyMilestoneItem_ActivityBase.KeyId = item.ActivityId;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_ActivityBase);
			}
		}
	}

	private void _0024ync()
	{
		DateTime reachTime = m_compBasicCtxBase._0024cID();
		m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
		{
			MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_CreateRole,
			ReachTime = reachTime
		});
	}

	private void _0024Ync()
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
				PeakArenaInfo peakArenaInfo = m_compPeakArenaBase._0024Eae(item.Key);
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

	private void _0024znc()
	{
		if (!(m_compBasicCtxBase._0024mID() == DateTime.MinValue))
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			DateTime dateTime = UnnaturalTimeCalculator._0024vMb(m_compBasicCtxBase._0024NTd());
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

	protected TianDiJourneyMilestoneItem_ActivityBase _0024Znc(int _1)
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
				if (m_compUnrealSeaBase._0024pzD(configDataUnrealSeaInfo2.ID))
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
				if (m_compMotseTheoryBase._0024GZD(storyBattleInfo.ID))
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
			tianDiJourneyMilestoneItem_ActivityBase.Score = m_compMotseTheoryBase._0024dZD(moziContentByActivityId.ID);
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
				_0024GNc(value5.WorldMapId, out _2, out _3);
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
			_0024GNc(num11, out _4, out _5);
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
			_0024GNc(num12, out _6, out _7);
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
				TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024Gqb._0024nJE(configDataClimbTowerActivityInfo.TowerID.get_Item(0));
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
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = m_compTianDiZhanJiBase._0024wBe(value2.ID);
			if (tianDiZhanJiEntryInfo != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.Score = tianDiZhanJiEntryInfo.HistoryMaxScore;
			}
			tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024Gqb._0024IJE(RankingListType.RankingListType_TianDiZhanJiTotalScore, value2.ID);
			if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(_1, out var value3))
			{
				break;
			}
			int num3 = 0;
			int num4 = 0;
			for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(value3.StartID); configDataUnrealSeaInfo != null; configDataUnrealSeaInfo = configDataUnrealSeaInfo.Next)
			{
				num3++;
				if (m_compUnrealSeaBase._0024OzD(configDataUnrealSeaInfo.ID))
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
			BossChallengeExEntryInfo bossChallengeExEntryInfo = m_compBossChallengeEx._0024gkD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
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
					if (m_compYunShanBase._0024DFD(p, value.ID))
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
				int score = m_compBossChallenge._0024VJD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024Gqb._0024IJE(RankingListType.RankingListType_BossChallengeTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
			}
			if (configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId != 0)
			{
				BossChallengeExEntryInfo bossChallengeExEntryInfo2 = m_compBossChallengeEx._0024gkD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = bossChallengeExEntryInfo2.ChallengeBestResult.ScoreInfo.Score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024Gqb._0024IJE(RankingListType.RankingListType_BossChallengeExTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
			}
		}
		return tianDiJourneyMilestoneItem_ActivityBase;
	}

	protected void _0024aNc()
	{
		m_gainedSsrJewelrySet.Clear();
		foreach (KeyValuePair<int, DateTime> item in m_compBagBase._0024kHD())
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

	protected void _0024ANc()
	{
	}

	protected void _0024bNc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonInfo())
		{
			ConfigDataSelfBuildSectSeasonInfo value = item.Value;
			if (m_compBasicCtxBase._0024NTd() < value.StartDate)
			{
				continue;
			}
			m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
			{
				MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonStart,
				ReachTime = value.StartDate,
				KeyId = value.ID
			});
			if (!(m_compBasicCtxBase._0024NTd() < value.FinishDate))
			{
				TianDiJourneySBSectSeasonRecord tianDiJourneySBSectSeasonRecord = _0024Gqb._0024OJE(value.ID);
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

	protected void _0024BNc()
	{
		foreach (KeyValuePair<int, ConfigDataGDTribulationEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationEntryInfo())
		{
			TianDiJourneyGDTribulationBossRecord tianDiJourneyGDTribulationBossRecord = _0024Gqb._0024PJE(item.Key);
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

	protected void _0024cNc()
	{
		m_gainedSkinSet.Clear();
		foreach (int item in (from bagItem in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_CharacterSkin)
			select bagItem.ItemConfig.FunParams.First()).ToList())
		{
			int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item);
			if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
			{
				m_gainedSkinSet.Add(mainSkinIdInGroup);
			}
		}
		foreach (IStaticActor item2 in m_compCharacter._0024QmD())
		{
			foreach (int item3 in item2._0024Lld())
			{
				int mainSkinIdInGroup2 = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item3);
				if (!m_gainedSkinSet.Contains(mainSkinIdInGroup2))
				{
					m_gainedSkinSet.Add(mainSkinIdInGroup2);
				}
			}
		}
	}

	protected void _0024CNc()
	{
		foreach (IStaticActor item in m_compCharacter._0024QmD())
		{
			if (item._0024coC() >= 1)
			{
				int characterId = item.GetCharacterId();
				if (!m_divinedWeaponCharSet.Contains(characterId))
				{
					_0024Rnc(characterId, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0);
				}
			}
		}
	}

	protected void _0024dNc()
	{
		m_finishedChatperMain.Clear();
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			int worldMapID = item.Value.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024gNc(configDataWorldMapInfo.Type) && m_compWorldMapBase._0024dWD(item.Value.EndEventiId) && !m_finishedChatperMain.Contains(item.Key))
			{
				m_finishedChatperMain.Add(item.Key);
			}
		}
	}

	protected void _0024DNc()
	{
		m_finishedChatperRift.Clear();
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (_0024HNc(item.Value) && !m_finishedChatperRift.Contains(item.Key))
			{
				m_finishedChatperRift.Add(item.Key);
			}
		}
	}

	protected void _0024eNc()
	{
		m_finishedChatperSword.Clear();
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			if (_0024iNc(item.Value) && !m_finishedChatperSword.Contains(item.Key))
			{
				m_finishedChatperSword.Add(item.Key);
			}
		}
	}

	protected void _0024ENc()
	{
		m_finishedChatperClique.Clear();
		if (m_compCliqueChallengeBase._0024mOD() == null)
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
				if (m_compCliqueChallengeBase._0024xOD(value, cliqueChallengeMode))
				{
					int item = _0024jNc(value, cliqueChallengeMode);
					if (!m_finishedChatperClique.Contains(item))
					{
						m_finishedChatperClique.Add(item);
					}
				}
			}
		}
	}

	protected void _0024fNc()
	{
		m_reachTopDamageAbyssLevelSet.Clear();
		foreach (IAbysslChallengeLevelBase item in m_compAbysslChallengeBase._0024sFD<IAbysslChallengeLevelBase>())
		{
			int num = item._0024YLE();
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(num);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && item._0024bmE() >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage && !m_reachTopDamageAbyssLevelSet.Contains(num))
			{
				m_reachTopDamageAbyssLevelSet.Add(num);
			}
		}
	}

	protected bool _0024FNc(OperationalActivityType _1)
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

	protected bool _0024gNc(WorldMapType _1)
	{
		if ((uint)(_1 - 1) <= 1u || _1 == WorldMapType.WorldMapType_NewNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024GNc(int _1, out int _1, out int _1)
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
					if (m_compWorldMapBase._0024dWD(@event.ID))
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

	protected int _0024hNc()
	{
		List<int> list = (from bagItem in m_compBagBase._0024khD<BagItem>(ItemType.ItemType_CharacterSkin)
			select bagItem.ItemConfig.FunParams.First()).ToList();
		IEnumerable<IStaticActor> enumerable = m_compCharacter._0024QmD();
		List<int>  = new List<int>();
		int num = 0;
		foreach (IStaticActor item in enumerable)
		{
			num++;
			.AddRange(item._0024Lld());
		}
		.AddRange(list);
		ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref );
		return Enumerable.Count() - num + Enumerable.Count(list);
	}

	protected bool _0024HNc(ConfigDataRiftChapterInfo _1)
	{
		bool result = true;
		foreach (int riftSectionId in _1.RiftSectionIds)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionId);
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_compRiftBase._0024RWD(riftSectionId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024iNc(ConfigDataSwordCompetitionChapterInfo _1)
	{
		bool result = true;
		foreach (int swordCompetitionPointId in _1.SwordCompetitionPointIds)
		{
			if (!m_compSwordCompetitionBase._0024QBe(swordCompetitionPointId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024INc(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		ICliqueChallenge cliqueChallenge = m_compCliqueChallengeBase._0024mOD();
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

	protected int _0024jNc(CliqueChallengeCliqueType _1, CliqueChallengeMode _1)
	{
		return ((int)(_1 & (CliqueChallengeCliqueType)0xFF) << 8) | (int)(_1 & (CliqueChallengeMode)0xFF);
	}
}
