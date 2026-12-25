using System;
using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.CommonDefine.CommonDefine;

namespace BlackJack.ProjectU.Common.Components.Base;

public abstract class GamePlayerCompTianDiJourneyBase(IGamePlayerCompOwner p1) : GamePlayerCompBase(p1), IGamePlayerCompTianDiJourneyBase, IGamePlayerComp, IGamePlayerTianDiJourneyBase, IGameEventPipeListener
{
	private static readonly HashSet<GameEventIdDefine> _0024DQb = new HashSet<GameEventIdDefine>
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

	private ITianDiJourneyDataContainerBase _0024eQb;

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
		_0024eQb = _0024NrB()._0024eRd();
		m_compArenaBase = _0024NrB()._0024aQD<GamePlayerCompArenaBase>("Arena");
		m_compBasicCtxBase = _0024NrB()._0024aQD<IGamePlayerCompBasicCtxBase>("BasicCtx");
		m_compPeakArenaBase = _0024NrB()._0024aQD<IGamePlayerCompPeakArenaBase>("PeakArena");
		m_compCharacter = _0024NrB()._0024aQD<IGamePlayerCompCharacterBase>("Character");
		m_compBattleBase = _0024NrB()._0024aQD<IGamePlayerCompBattleBase>("Battle");
		m_compWorldMapBase = _0024NrB()._0024aQD<GamePlayerCompWorldMapBase>("WorldMap");
		m_compUnrealSeaBase = _0024NrB()._0024aQD<IGamePlayerCompUnrealSeaBase>("UnrealSea");
		m_compClimbTowerBase = _0024NrB()._0024aQD<IGamePlayerCompClimbTowerBase>("ClimbTower");
		m_compMotseTheoryBase = _0024NrB()._0024aQD<IGamePlayerCompMotseTheoryBase>("MotseTheory");
		m_compBossChallenge = _0024NrB()._0024aQD<IGamePlayerCompBossChallengeBase>("BossChallenge");
		m_compBossChallengeEx = _0024NrB()._0024aQD<IGamePlayerCompBossChallengeExBase>("BossChallengeEx");
		m_compOperationalActivityBase = _0024NrB()._0024aQD<IGamePlayerCompOperationalActivityBase>("OperationalActivity");
		m_compTianDiZhanJiBase = _0024NrB()._0024aQD<IGamePlayerCompTianDiZhanJiBase>("TianDiZhanJi");
		m_compRiftBase = _0024NrB()._0024aQD<IGamePlayerCompRiftBase>("Rift");
		m_compSwordCompetitionBase = _0024NrB()._0024aQD<IGamePlayerCompSwordCompetitionBase>("SwordCompetition");
		m_compCliqueChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompCliqueChallengeBase>("CliqueChallenge");
		m_compBagBase = _0024NrB()._0024aQD<IGamePlayerCompBagBase>("Bag");
		m_compAbysslChallengeBase = _0024NrB()._0024aQD<IGamePlayerCompAbysslChallengeBase>("AbysslChallenge");
		m_compBuddhaBase = _0024NrB()._0024aQD<IGamePlayerCompBuddhaBase>("Buddha");
		m_compYunShanBase = _0024NrB()._0024aQD<IGamePlayerCompYunShanBase>("YunShan");
		m_compFishBase = _0024NrB()._0024aQD<IGamePlayerCompFishBase>("Fish");
		m_compEventPipeBase = _0024NrB()._0024aQD<IGamePlayerCompEventPipeBase>("EventPipe");
		m_compEventPipeBase._0024RtD(this);
		m_compOperationalActivityBase.EventOnAddNewOperationActivity += (ILBOperationalActivityBase p1) =>
		{
			if (!OperationalActivityHelper._0024bkb(p1._0024Fke()) && _0024Toc(p1._0024fke()))
			{
				_0024eQb._0024XKE(new TianDiJourneyOperationalActivityHistory
				{
					ActivityId = p1._0024eke(),
					StartTime = p1._0024Gke(),
					EndTime = p1._0024hke()
				});
				_0024eQb._0024AlE(p1._0024eke());
				_0024OrB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", p1._0024eke());
			}
		};
		return true;
	}

	public override bool _0024XTd()
	{
		if (!base._0024XTd())
		{
			return false;
		}
		_0024Joc();
		_0024KQe();
		_0024loc();
		_0024Koc();
		_0024koc();
		_0024Qoc();
		return true;
	}

	public EventCategory GetCategoryMask()
	{
		return EventPipeHelper._0024KHb()._0024mHb(GetSupportEventIds());
	}

	public List<GameEventIdDefine> GetSupportEventIds()
	{
		return _0024DQb.ToList();
	}

	public void OnEvent(GameEvent p1)
	{
		if (_0024DQb.Contains(p1.m_eventId))
		{
			switch (p1.m_eventId)
			{
			case GameEventIdDefine.PlayerLogout:
				_0024yNc();
				break;
			case GameEventIdDefine.PlayerLevelUp:
			{
				GameEventDefault gameEventDefault9 = (GameEventDefault)p1;
				int p25 = gameEventDefault9.m_p1;
				int p26 = gameEventDefault9.m_p2;
				_0024YNc(p25, p26);
				break;
			}
			case GameEventIdDefine.ArenaSeasonRefresh:
			{
				GameEventDefault gameEventDefault8 = (GameEventDefault)p1;
				_ = gameEventDefault8.m_p2;
				_ = gameEventDefault8.m_p3;
				_ = gameEventDefault8.m_p4;
				_ = gameEventDefault8.m_p5;
				_ = gameEventDefault8.m_p6;
				break;
			}
			case GameEventIdDefine.CharacterAdd:
			{
				int p24 = ((GameEventDefault)p1).m_p1;
				_0024ZNc(p24);
				break;
			}
			case GameEventIdDefine.CharAddSkin:
			{
				GameEventDefault gameEventDefault7 = (GameEventDefault)p1;
				int p22 = gameEventDefault7.m_p1;
				int p23 = gameEventDefault7.m_p2;
				_0024aoc(p22, p23);
				break;
			}
			case GameEventIdDefine.CharacterStarUp:
			{
				GameEventDefault gameEventDefault6 = (GameEventDefault)p1;
				int p20 = gameEventDefault6.m_p1;
				int p21 = gameEventDefault6.m_p2;
				_0024Aoc(p20, p21);
				break;
			}
			case GameEventIdDefine.AddPet:
			{
				int p19 = ((GameEventDefault)p1).m_p1;
				_0024boc(p19);
				break;
			}
			case GameEventIdDefine.AddTitleId:
			{
				int p18 = ((GameEventDefault)p1).m_p1;
				_0024Boc(p18);
				break;
			}
			case GameEventIdDefine.AddHeadFrame:
			{
				GameEventDefault gameEventDefault5 = (GameEventDefault)p1;
				_0024coc(gameEventDefault5.m_p1);
				break;
			}
			case GameEventIdDefine.AddItem:
			{
				GameEventDefault gameEventDefault4 = (GameEventDefault)p1;
				int p16 = gameEventDefault4.m_p1;
				int p17 = gameEventDefault4.m_p2;
				_0024Coc(p16, p17);
				break;
			}
			case GameEventIdDefine.RiftSectionPass:
			{
				int p15 = ((EnumableGameEvent)p1).m_p1;
				_0024Eoc(p15);
				break;
			}
			case GameEventIdDefine.CompleteWayPointEvent:
			{
				EnumableGameEvent enumableGameEvent = (EnumableGameEvent)p1;
				int p13 = enumableGameEvent.m_p3;
				int p14 = enumableGameEvent.m_p1;
				_0024doc(p13, p14);
				break;
			}
			case GameEventIdDefine.SwordCompetitionPointCompleted:
			{
				int p12 = ((GameEventDefault)p1).m_p1;
				_0024Doc(p12);
				break;
			}
			case GameEventIdDefine.CliqueChallengeVictory:
			{
				int p11 = ((GameEventDefault)p1).m_p1;
				_0024eoc(p11);
				break;
			}
			case GameEventIdDefine.ClimbTowerFinish:
			{
				ObjectGameEvent objectGameEvent = (ObjectGameEvent)p1;
				int p9 = objectGameEvent._0024HHb<int>(0);
				int p10 = objectGameEvent._0024HHb<int>(2);
				_0024foc(p9, p10);
				break;
			}
			case GameEventIdDefine.DivineWeaponEnhance:
			{
				GameEventDefault gameEventDefault3 = (GameEventDefault)p1;
				int p6 = gameEventDefault3.m_p1;
				DivineWeaponEnhanceGroupType p7 = (DivineWeaponEnhanceGroupType)gameEventDefault3.m_p2;
				int p8 = gameEventDefault3.m_p3;
				_0024Foc(p6, p7, p8);
				break;
			}
			case GameEventIdDefine.AbysslChallengeTopDamage:
			{
				GameEventDefault gameEventDefault2 = (GameEventDefault)p1;
				int p4 = gameEventDefault2.m_p1;
				int p5 = gameEventDefault2.m_p2;
				_0024goc(p4, p5);
				break;
			}
			case GameEventIdDefine.TearlessGateCompleteLevel:
			{
				int p3 = ((EnumableGameEvent)p1).m_p2;
				_0024Goc(p3);
				break;
			}
			case GameEventIdDefine.SouShenExploreEventComplete:
			{
				int p2 = ((GameEventDefault)p1).m_p1;
				_0024hoc(p2);
				break;
			}
			case GameEventIdDefine.GDTribulationChallengeBattleFirstPass:
			{
				GameEventDefault gameEventDefault = (GameEventDefault)p1;
				_0024Ioc(gameEventDefault.m_p1, gameEventDefault.m_p2);
				break;
			}
			}
		}
	}

	public List<TianDiJourneyMilestoneItem> _0024Ade(DateTime p1, DateTime p2)
	{
		List<TianDiJourneyMilestoneItem> list = new List<TianDiJourneyMilestoneItem>();
		foreach (TianDiJourneyMilestoneItem item in _0024eQb._0024blE())
		{
			if (!(item.ReachTime < p1) && !(item.ReachTime > p2))
			{
				list.Add(item);
			}
		}
		foreach (TianDiJourneyMilestoneItem referenceMilestoneItem in m_referenceMilestoneItems)
		{
			if (!(referenceMilestoneItem.ReachTime < p1) && !(referenceMilestoneItem.ReachTime > p2))
			{
				list.Add(referenceMilestoneItem);
			}
		}
		list.Sort((TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem, TianDiJourneyMilestoneItem p3) => tianDiJourneyMilestoneItem._0024ujd(p3));
		return list;
	}

	public int _0024bde(int p1)
	{
		return _0024eQb._0024zKE(RankingListType.RankingListType_BossChallengeTotalScore, p1);
	}

	public void _0024kQe(TianDiJourneyMilestoneItem p1)
	{
		_0024eQb._0024BlE(p1);
	}

	public void _0024yNc()
	{
		_0024joc();
	}

	public void _0024YNc(int p1, int p2)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(23);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(p1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_ReachLevel;
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem.KeyId = p1;
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024zNc(int p1, int p2, int p3, int p4, int p5)
	{
		if (p1 != 0)
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = p1;
			tianDiJourneyMilestoneItem_ArenaRecord.Round = p2;
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = p3;
			tianDiJourneyMilestoneItem_ArenaRecord.Score = p4;
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024FHD(p1, p2: true, p2);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, p5);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024eQb._0024clE(p1, p2);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score, p5);
			}
			else
			{
				_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} from:{6} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score, p5);
			}
		}
	}

	public void _0024ZNc(int p1)
	{
		IStaticActor staticActor = m_compCharacter._0024snD(p1);
		if (staticActor == null || staticActor._0024aGC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024SnD())
		{
			if (item._0024aGC() == Rarity.Rarity_SSR)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_FirstGain;
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024aoc(int p1, int p2)
	{
		int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(p2);
		if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
		{
			int collectCount = _0024voc();
			TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
			tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
			tianDiJourneyMilestoneItem_Collect.KeyId = mainSkinIdInGroup;
			tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
			m_gainedSkinSet.Add(mainSkinIdInGroup);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
		}
	}

	public void _0024Aoc(int p1, int p2)
	{
		if (p2 != 6)
		{
			return;
		}
		IStaticActor staticActor = m_compCharacter._0024snD(p1);
		if (staticActor == null || staticActor._0024aGC() != Rarity.Rarity_SSR)
		{
			return;
		}
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024SnD())
		{
			if (item._0024aGC() == Rarity.Rarity_SSR && item._0024xgC() == 6)
			{
				num++;
			}
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_Star6;
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024boc(int p1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Pet;
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		int collectCount = m_compBasicCtxBase._0024fKD().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024Boc(int p1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_MingPai;
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		int collectCount = Enumerable.Count(m_compBasicCtxBase._0024skD());
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024coc(int p1)
	{
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_HeadFrame;
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		int collectCount = m_compBasicCtxBase._0024eKD().Count();
		tianDiJourneyMilestoneItem_Collect.CollectCount = collectCount;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024Coc(int p1, int p2)
	{
		ConfigDataItemInfo configDataItemInfo = ConfigDataLoader.Instance.GetConfigDataItemInfo(p1);
		if (configDataItemInfo == null)
		{
			return;
		}
		if (configDataItemInfo.ItemType == ItemType.ItemType_EnchantmentScroll)
		{
			if (configDataItemInfo.Rarity == Rarity.Rarity_SSR && !m_gainedSsrJewelrySet.Contains(p1))
			{
				TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
				tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
				tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Collect_Jewelry;
				tianDiJourneyMilestoneItem_Collect.KeyId = configDataItemInfo.ID;
				tianDiJourneyMilestoneItem_Collect.CollectCount = m_gainedSsrJewelrySet.Count + 1;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_Collect);
				_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
				m_gainedSsrJewelrySet.Add(p1);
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
					int collectCount = _0024voc();
					TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect2 = new TianDiJourneyMilestoneItem_Collect();
					tianDiJourneyMilestoneItem_Collect2.ReachTime = m_compBasicCtxBase._0024PUd();
					tianDiJourneyMilestoneItem_Collect2.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_GainSkin;
					tianDiJourneyMilestoneItem_Collect2.KeyId = mainSkinIdInGroup;
					tianDiJourneyMilestoneItem_Collect2.CollectCount = collectCount;
					_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect2);
					m_gainedSkinSet.Add(mainSkinIdInGroup);
					_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect2.MilestoneItemType, tianDiJourneyMilestoneItem_Collect2.ReachTime, tianDiJourneyMilestoneItem_Collect2.KeyId);
				}
			}
		}
	}

	public void _0024doc(int p1, int p2)
	{
		int chapter = ConfigDataLoader.Instance.GetConfigDataWayPointInfo(p1).Chapter;
		ConfigDataWayPointChapterInfo configDataWayPointChapterInfo = ConfigDataLoader.Instance.GetConfigDataWayPointChapterInfo(chapter);
		if (configDataWayPointChapterInfo != null && !m_finishedChatperMain.Contains(chapter))
		{
			int worldMapID = configDataWayPointChapterInfo.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024uoc(configDataWorldMapInfo.Type) && p2 == configDataWayPointChapterInfo.EndEventiId && m_compWorldMapBase._0024fXD(configDataWayPointChapterInfo.EndEventiId))
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Main;
				tianDiJourneyMilestoneItem.KeyId = chapter;
				_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
				m_finishedChatperMain.Add(chapter);
				_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024Doc(int p1)
	{
		ConfigDataSwordCompetitionPointInfo configDataSwordCompetitionPointInfo = ConfigDataLoader.Instance.GetConfigDataSwordCompetitionPointInfo(p1);
		if (configDataSwordCompetitionPointInfo.BelongChapterInfo != null && !m_finishedChatperSword.Contains(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID) && _0024woc(configDataSwordCompetitionPointInfo.BelongChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_YiJianLu;
			tianDiJourneyMilestoneItem.KeyId = configDataSwordCompetitionPointInfo.BelongChapterInfo.ID;
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
			m_finishedChatperSword.Add(configDataSwordCompetitionPointInfo.BelongChapterInfo.ID);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024eoc(int p1)
	{
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(p1);
		if (configDataCliqueChallengeLevelInfo == null)
		{
			return;
		}
		CliqueChallengeMode modeByLevelType = CliqueChallengeHelper.GetModeByLevelType(configDataCliqueChallengeLevelInfo.LevelType);
		if (m_compCliqueChallengeBase._0024zPD(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType))
		{
			int item = _0024xoc(configDataCliqueChallengeLevelInfo.CliqueType, modeByLevelType);
			if (!m_finishedChatperClique.Contains(item))
			{
				TianDiJourneyMilestoneItem_CliqueChallenge tianDiJourneyMilestoneItem_CliqueChallenge = new TianDiJourneyMilestoneItem_CliqueChallenge();
				tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime = m_compBasicCtxBase._0024PUd();
				tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Clique;
				tianDiJourneyMilestoneItem_CliqueChallenge.KeyId = 0;
				tianDiJourneyMilestoneItem_CliqueChallenge.CliqueType = (int)configDataCliqueChallengeLevelInfo.CliqueType;
				tianDiJourneyMilestoneItem_CliqueChallenge.Mode = (int)modeByLevelType;
				_0024eQb._0024ClE(tianDiJourneyMilestoneItem_CliqueChallenge);
				m_finishedChatperClique.Add(item);
				_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_CliqueChallenge.MilestoneItemType, tianDiJourneyMilestoneItem_CliqueChallenge.ReachTime, tianDiJourneyMilestoneItem_CliqueChallenge.KeyId);
			}
		}
	}

	public void _0024Eoc(int p1)
	{
		ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(p1);
		if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.ChapterInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_finishedChatperRift.Contains(configDataRiftSectionInfo.ChapterInfo.ID) && _0024Voc(configDataRiftSectionInfo.ChapterInfo))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GamePlay_Rift;
			tianDiJourneyMilestoneItem.KeyId = configDataRiftSectionInfo.ChapterInfo.ID;
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
			m_finishedChatperRift.Add(configDataRiftSectionInfo.ChapterInfo.ID);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
		}
	}

	public void _0024foc(int p1, int p2)
	{
		TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024eQb._0024DlE(p1);
		if (tianDiJourneyClimbTowerRecord == null || tianDiJourneyClimbTowerRecord.MaxDifficulty > p2)
		{
			TianDiJourneyClimbTowerRecord p3 = new TianDiJourneyClimbTowerRecord
			{
				TowerId = p1,
				MaxDifficulty = p2
			};
			_0024eQb._0024dlE(p3);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyClimbTowerUpdate, TowerId={0}, MaxDifficulty={1}", p1, p2);
		}
	}

	public void _0024Foc(int p1, DivineWeaponEnhanceGroupType p2, int p3)
	{
		if (m_compCharacter._0024snD(p1)._0024ApC() <= 0 || m_divinedWeaponCharSet.Contains(p1))
		{
			return;
		}
		TianDiJourneyMilestoneItem_Collect tianDiJourneyMilestoneItem_Collect = new TianDiJourneyMilestoneItem_Collect();
		tianDiJourneyMilestoneItem_Collect.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Character_DivineWeaponEnhance;
		tianDiJourneyMilestoneItem_Collect.ReachTime = m_compBasicCtxBase._0024PUd();
		tianDiJourneyMilestoneItem_Collect.KeyId = p1;
		int num = 0;
		foreach (IStaticActor item in m_compCharacter._0024SnD())
		{
			if (item._0024ApC() >= 1)
			{
				num++;
			}
		}
		tianDiJourneyMilestoneItem_Collect.CollectCount = num;
		_0024eQb._0024ClE(tianDiJourneyMilestoneItem_Collect);
		m_divinedWeaponCharSet.Add(p1);
		_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem_Collect.MilestoneItemType, tianDiJourneyMilestoneItem_Collect.ReachTime, tianDiJourneyMilestoneItem_Collect.KeyId);
	}

	public void _0024goc(int p1, int p2)
	{
		if (!m_reachTopDamageAbyssLevelSet.Contains(p1))
		{
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(p1);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && p2 >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage)
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_AbyssChallengeNormal;
				tianDiJourneyMilestoneItem.KeyId = p1;
				_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
				m_reachTopDamageAbyssLevelSet.Add(p1);
				_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			}
		}
	}

	public void _0024Goc(int p1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(27);
		if (configDataTianDiJourneyMilestoneTypeInfo == null)
		{
			return;
		}
		foreach (int intParam in configDataTianDiJourneyMilestoneTypeInfo.IntParams)
		{
			if (p1 >= intParam)
			{
				TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
				tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
				tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_TearlessGameReachMax;
				tianDiJourneyMilestoneItem.KeyId = intParam;
				_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
				_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
			}
		}
	}

	public void _0024hoc(int p1)
	{
		ConfigDataTianDiJourneyMilestoneTypeInfo configDataTianDiJourneyMilestoneTypeInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneTypeInfo(32);
		if (configDataTianDiJourneyMilestoneTypeInfo != null && configDataTianDiJourneyMilestoneTypeInfo.IntParams.Contains(p1))
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SouShen_MainEvent;
			tianDiJourneyMilestoneItem.KeyId = p1;
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem AddWhenNotExist, Type={0} ReachTime={1} KeyId={2}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId);
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
		}
	}

	protected void _0024Hoc()
	{
	}

	protected void _0024ioc(ILBOperationalActivityBase p1)
	{
		if (!OperationalActivityHelper._0024bkb(p1._0024Fke()) && _0024Toc(p1._0024fke()))
		{
			_0024eQb._0024XKE(new TianDiJourneyOperationalActivityHistory
			{
				ActivityId = p1._0024eke(),
				StartTime = p1._0024Gke(),
				EndTime = p1._0024hke()
			});
			_0024eQb._0024AlE(p1._0024eke());
			_0024OrB("GamePlayerCompTianDiJourneyBase SetActivityParticipateRecord, ActivityId={0}", p1._0024eke());
		}
	}

	protected void _0024Ioc(int p1, int p2)
	{
		ConfigDataGDTribulationEntryInfo configDataGDTribulationEntryInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationEntryInfo(p1);
		ConfigDataGDTribulationChallengeBattleInfo configDataGDTribulationChallengeBattleInfo = ConfigDataLoader.Instance.GetConfigDataGDTribulationChallengeBattleInfo(p2);
		if (configDataGDTribulationEntryInfo != null && configDataGDTribulationChallengeBattleInfo != null && !configDataGDTribulationEntryInfo.IsResident)
		{
			TianDiJourneyMilestoneItem tianDiJourneyMilestoneItem = new TianDiJourneyMilestoneItem();
			tianDiJourneyMilestoneItem.ReachTime = m_compBasicCtxBase._0024PUd();
			tianDiJourneyMilestoneItem.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_GDTribulation_Challenge;
			tianDiJourneyMilestoneItem.KeyId = p1;
			tianDiJourneyMilestoneItem.Value = p2;
			_0024eQb._0024ClE(tianDiJourneyMilestoneItem);
			_0024OrB("GamePlayerCompTianDiJourneyBase TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} KeyId={2} Value={3}", tianDiJourneyMilestoneItem.MilestoneItemType, tianDiJourneyMilestoneItem.ReachTime, tianDiJourneyMilestoneItem.KeyId, tianDiJourneyMilestoneItem.Value);
		}
	}

	protected void _0024joc()
	{
		if (m_compArenaBase._0024AiD() != 0 && m_compArenaBase._0024KHD())
		{
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord = new TianDiJourneyMilestoneItem_ArenaRecord();
			tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Arena_SeasonRecord;
			tianDiJourneyMilestoneItem_ArenaRecord.SeasonId = m_compArenaBase._0024AiD();
			tianDiJourneyMilestoneItem_ArenaRecord.Round = m_compArenaBase._0024biD();
			tianDiJourneyMilestoneItem_ArenaRecord.Rank = m_compArenaBase._0024mHD();
			tianDiJourneyMilestoneItem_ArenaRecord.Score = m_compArenaBase._0024tHD();
			tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = m_compArenaBase._0024FHD(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, p2: true, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord.ReachTime != DateTime.MinValue)
			{
				tianDiJourneyMilestoneItem_ArenaRecord.ReachTime = tianDiJourneyMilestoneItem_ArenaRecord.ReachTime.AddSeconds(-1.0);
			}
			_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} before", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			_0024eQb._0024BlE(tianDiJourneyMilestoneItem_ArenaRecord);
			TianDiJourneyMilestoneItem_ArenaRecord tianDiJourneyMilestoneItem_ArenaRecord2 = _0024eQb._0024clE(tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round);
			if (tianDiJourneyMilestoneItem_ArenaRecord2 == null)
			{
				_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after not found", tianDiJourneyMilestoneItem_ArenaRecord.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord.Round, tianDiJourneyMilestoneItem_ArenaRecord.Rank, tianDiJourneyMilestoneItem_ArenaRecord.Score);
			}
			else
			{
				_0024OrB("[ArenaRank] TianDiJourneyMilestoneItem Add, Type={0} ReachTime={1} season={2} round={3} rank:{4} score:{5} after", tianDiJourneyMilestoneItem_ArenaRecord2.MilestoneItemType, tianDiJourneyMilestoneItem_ArenaRecord2.ReachTime, tianDiJourneyMilestoneItem_ArenaRecord2.SeasonId, tianDiJourneyMilestoneItem_ArenaRecord2.Round, tianDiJourneyMilestoneItem_ArenaRecord2.Rank, tianDiJourneyMilestoneItem_ArenaRecord2.Score);
			}
		}
	}

	protected void _0024Joc()
	{
		foreach (ILBOperationalActivityBase item in m_compOperationalActivityBase._0024vZD())
		{
			if (_0024Toc(item._0024Fke().ActivityType))
			{
				_0024eQb._0024AlE(item._0024eke());
			}
		}
	}

	protected virtual void _0024KQe()
	{
	}

	protected void _0024koc()
	{
		m_divinedWeaponCharSet.Clear();
		foreach (TianDiJourneyMilestoneItem item in _0024eQb._0024blE())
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

	protected void _0024Koc()
	{
		_0024qoc();
		_0024roc();
		_0024Roc();
		_0024soc();
		_0024Soc();
		_0024toc();
	}

	protected void _0024loc()
	{
		m_referenceMilestoneItems.Clear();
		_0024noc();
		_0024Moc();
		_0024moc();
		_0024Loc();
		_0024ooc();
		_0024Ooc();
		_0024poc();
		_0024Poc();
	}

	private void _0024Loc()
	{
		foreach (TianDiJourneyOperationalActivityHistory item in _0024eQb._0024xKE())
		{
			if (m_compBasicCtxBase._0024eJD() > item.EndTime)
			{
				continue;
			}
			ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(item.ActivityId);
			if (configDataTianDiJourneyMilestoneActivityInfo == null)
			{
				continue;
			}
			ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(item.ActivityId);
			if (configDataOperationalActivityInfo == null || !_0024Toc(configDataOperationalActivityInfo.ActivityType))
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
			if (!_0024eQb._0024alE(item.ActivityId))
			{
				m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
				{
					MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Miss,
					ReachTime = item.EndTime,
					KeyId = item.ActivityId
				});
				continue;
			}
			TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = _0024Noc(item.ActivityId);
			if (tianDiJourneyMilestoneItem_ActivityBase != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_Activity_Join;
				tianDiJourneyMilestoneItem_ActivityBase.ReachTime = item.EndTime;
				tianDiJourneyMilestoneItem_ActivityBase.KeyId = item.ActivityId;
				m_referenceMilestoneItems.Add(tianDiJourneyMilestoneItem_ActivityBase);
			}
		}
	}

	private void _0024moc()
	{
		DateTime reachTime = m_compBasicCtxBase._0024eJD();
		m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
		{
			MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_CreateRole,
			ReachTime = reachTime
		});
	}

	private void _0024Moc()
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
				PeakArenaInfo peakArenaInfo = m_compPeakArenaBase._0024Gbe(item.Key);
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

	private void _0024noc()
	{
		if (!(m_compBasicCtxBase._0024oJD() == DateTime.MinValue))
		{
			DateTime arenaCirculationStartTime = ConfigDataLoader.Instance.GetArenaCirculationStartTime();
			DateTime dateTime = UnnaturalTimeCalculator._0024bNb(m_compBasicCtxBase._0024PUd());
			ConfigableConstId p = ConfigableConstId.ConfigableConstId_ArenaCirculationDurationTime;
			int configDataConfigableConstInt = ConfigDataLoader.Instance.GetConfigDataConfigableConstInt(p);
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

	protected TianDiJourneyMilestoneItem_ActivityBase _0024Noc(int p1)
	{
		TianDiJourneyMilestoneItem_ActivityBase tianDiJourneyMilestoneItem_ActivityBase = new TianDiJourneyMilestoneItem_ActivityBase();
		ConfigDataOperationalActivityInfo configDataOperationalActivityInfo = ConfigDataLoader.Instance.GetConfigDataOperationalActivityInfo(p1);
		ConfigDataTianDiJourneyMilestoneActivityInfo configDataTianDiJourneyMilestoneActivityInfo = ConfigDataLoader.Instance.GetConfigDataTianDiJourneyMilestoneActivityInfo(p1);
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
			if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value4))
			{
				break;
			}
			int num8 = 0;
			int num9 = 0;
			for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo2 = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(value4.StartID); configDataUnrealSeaInfo2 != null; configDataUnrealSeaInfo2 = configDataUnrealSeaInfo2.Next)
			{
				num8++;
				if (m_compUnrealSeaBase._0024rae(configDataUnrealSeaInfo2.ID))
				{
					num9++;
				}
			}
			int completeRate5 = 100;
			if (num8 != 0)
			{
				completeRate5 = (int)((double)num9 * 100.0 / (double)num8);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate5;
			break;
		}
		case OperationalActivityType.OperationalActivityType_MotseTheroy:
		{
			ConfigDataMoziContent moziContentByActivityId = ConfigDataLoader.Instance.GetMoziContentByActivityId(p1);
			if (moziContentByActivityId == null)
			{
				break;
			}
			int num5 = 0;
			int num6 = 0;
			foreach (ConfigDataMoziBattleSectionInfo storyBattleInfo in moziContentByActivityId.StoryBattleInfos)
			{
				num5++;
				if (m_compMotseTheoryBase._0024IAe(storyBattleInfo.ID))
				{
					num6++;
				}
			}
			int completeRate3 = 100;
			if (num5 != 0)
			{
				completeRate3 = (int)((double)num6 * 100.0 / (double)num5);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate3;
			tianDiJourneyMilestoneItem_ActivityBase.Score = m_compMotseTheoryBase._0024fAe(moziContentByActivityId.ID);
			break;
		}
		case OperationalActivityType.OperationalActivityType_StrangeMaze:
		{
			ConfigDataLoader.Instance.GetAllConfigDataStrangeMazeInfo();
			ConfigDataStrangeMazeInfo value5 = null;
			if (ConfigDataStrangeMazeInfo.Activity2Info.TryGetValue(p1, out value5))
			{
				int p4 = 0;
				int p5 = 0;
				_0024Uoc(value5.WorldMapId, out p4, out p5);
				int completeRate6 = 100;
				if (p4 != 0)
				{
					completeRate6 = (int)((double)p5 * 100.0 / (double)p4);
				}
				tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate6;
			}
			break;
		}
		case OperationalActivityType.OperationalActivityType_XianJian:
		{
			int p6 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				p6 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3;
			}
			int p7 = 0;
			int p8 = 0;
			_0024Uoc(p6, out p7, out p8);
			int completeRate7 = 100;
			if (p7 != 0)
			{
				completeRate7 = (int)((double)p8 * 100.0 / (double)p7);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate7;
			break;
		}
		case OperationalActivityType.OperationalActivityType_BaoQingTian:
		{
			int p9 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				p9 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P3;
			}
			int p10 = 0;
			int p11 = 0;
			_0024Uoc(p9, out p10, out p11);
			int completeRate8 = 100;
			if (p10 != 0)
			{
				completeRate8 = (int)((double)p11 * 100.0 / (double)p10);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate8;
			break;
		}
		case OperationalActivityType.OperationalActivityType_ClimbTower:
		{
			int p3 = 0;
			if (configDataOperationalActivityInfo.OperationalActivityParms.Count > 0)
			{
				p3 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
			}
			ConfigDataClimbTowerActivityInfo configDataClimbTowerActivityInfo = ConfigDataLoader.Instance.GetConfigDataClimbTowerActivityInfo(p3);
			if (configDataClimbTowerActivityInfo != null && configDataClimbTowerActivityInfo.TowerID.Count != 0)
			{
				TianDiJourneyClimbTowerRecord tianDiJourneyClimbTowerRecord = _0024eQb._0024DlE(configDataClimbTowerActivityInfo.TowerID.get_Item(0));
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
			if (!ConfigDataTianDiZhanJiEntryInfo.Activity2Info.TryGetValue(p1, out value2))
			{
				break;
			}
			TianDiZhanJiEntryInfo tianDiZhanJiEntryInfo = m_compTianDiZhanJiBase._0024yCe(value2.ID);
			if (tianDiZhanJiEntryInfo != null)
			{
				tianDiJourneyMilestoneItem_ActivityBase.Score = tianDiZhanJiEntryInfo.HistoryMaxScore;
			}
			tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024eQb._0024zKE(RankingListType.RankingListType_TianDiZhanJiTotalScore, value2.ID);
			if (!ConfigDataUnrealSeaSetting.Activity2Setting.TryGetValue(p1, out var value3))
			{
				break;
			}
			int num3 = 0;
			int num4 = 0;
			for (ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(value3.StartID); configDataUnrealSeaInfo != null; configDataUnrealSeaInfo = configDataUnrealSeaInfo.Next)
			{
				num3++;
				if (m_compUnrealSeaBase._0024Qae(configDataUnrealSeaInfo.ID))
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
			BossChallengeExEntryInfo bossChallengeExEntryInfo = m_compBossChallengeEx._0024ilD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
			int count = bossChallengeExEntryInfo.LevelInfos.Count;
			int num7 = 0;
			foreach (KeyValuePair<int, BossChallengeExLevelInfo> levelInfo in bossChallengeExEntryInfo.LevelInfos)
			{
				if (levelInfo.Value.State != BossChallengeExLevelSate.New)
				{
					num7++;
				}
			}
			int completeRate4 = 100;
			if (count != 0)
			{
				completeRate4 = (int)((double)num7 * 100.0 / (double)count);
			}
			tianDiJourneyMilestoneItem_ActivityBase.CompleteRate = completeRate4;
			break;
		}
		case OperationalActivityType.OperationalActivityType_YunShan:
		{
			int p2 = configDataOperationalActivityInfo.OperationalActivityParms.get_Item(0).P1;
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
				if (areaInfo != null && areaInfo.EntryId == p2)
				{
					num++;
					if (m_compYunShanBase._0024FGD(p2, value.ID))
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
				int score = m_compBossChallenge._0024XKD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024eQb._0024zKE(RankingListType.RankingListType_BossChallengeTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeId);
			}
			if (configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId != 0)
			{
				BossChallengeExEntryInfo bossChallengeExEntryInfo2 = m_compBossChallengeEx._0024ilD(configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
				tianDiJourneyMilestoneItem_ActivityBase.Score = bossChallengeExEntryInfo2.ChallengeBestResult.ScoreInfo.Score;
				tianDiJourneyMilestoneItem_ActivityBase.Rank = _0024eQb._0024zKE(RankingListType.RankingListType_BossChallengeExTotalScore, configDataTianDiJourneyMilestoneActivityInfo.BossChallengeExId);
			}
		}
		return tianDiJourneyMilestoneItem_ActivityBase;
	}

	protected void _0024ooc()
	{
		m_gainedSsrJewelrySet.Clear();
		foreach (KeyValuePair<int, DateTime> item in m_compBagBase._0024mID())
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

	protected void _0024Ooc()
	{
	}

	protected void _0024poc()
	{
		foreach (KeyValuePair<int, ConfigDataSelfBuildSectSeasonInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSelfBuildSectSeasonInfo())
		{
			ConfigDataSelfBuildSectSeasonInfo value = item.Value;
			if (m_compBasicCtxBase._0024PUd() < value.StartDate)
			{
				continue;
			}
			m_referenceMilestoneItems.Add(new TianDiJourneyMilestoneItem
			{
				MilestoneItemType = TianDiJourneyMilestoneType.TianDiJourneyMilestoneType_SelfBuildSect_SeasonStart,
				ReachTime = value.StartDate,
				KeyId = value.ID
			});
			if (!(m_compBasicCtxBase._0024PUd() < value.FinishDate))
			{
				TianDiJourneySBSectSeasonRecord tianDiJourneySBSectSeasonRecord = _0024eQb._0024flE(value.ID);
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

	protected void _0024Poc()
	{
		foreach (KeyValuePair<int, ConfigDataGDTribulationEntryInfo> item in ConfigDataLoader.Instance.GetAllConfigDataGDTribulationEntryInfo())
		{
			TianDiJourneyGDTribulationBossRecord tianDiJourneyGDTribulationBossRecord = _0024eQb._0024glE(item.Key);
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

	protected void _0024qoc()
	{
		m_gainedSkinSet.Clear();
		foreach (int item in (from p1 in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_CharacterSkin)
			select p1.ItemConfig.FunParams.First()).ToList())
		{
			int mainSkinIdInGroup = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item);
			if (!m_gainedSkinSet.Contains(mainSkinIdInGroup))
			{
				m_gainedSkinSet.Add(mainSkinIdInGroup);
			}
		}
		foreach (IStaticActor item2 in m_compCharacter._0024SnD())
		{
			foreach (int item3 in item2._0024Nmd())
			{
				int mainSkinIdInGroup2 = ConfigDataLoader.Instance.GetMainSkinIdInGroup(item3);
				if (!m_gainedSkinSet.Contains(mainSkinIdInGroup2))
				{
					m_gainedSkinSet.Add(mainSkinIdInGroup2);
				}
			}
		}
	}

	protected void _0024Qoc()
	{
		foreach (IStaticActor item in m_compCharacter._0024SnD())
		{
			if (item._0024ApC() >= 1)
			{
				int characterId = item.GetCharacterId();
				if (!m_divinedWeaponCharSet.Contains(characterId))
				{
					_0024Foc(characterId, DivineWeaponEnhanceGroupType.DivineWeaponEnhanceGroupType_Skill, 0);
				}
			}
		}
	}

	protected void _0024roc()
	{
		m_finishedChatperMain.Clear();
		foreach (KeyValuePair<int, ConfigDataWayPointChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataWayPointChapterInfo())
		{
			int worldMapID = item.Value.WorldMapID;
			ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(worldMapID);
			if (configDataWorldMapInfo != null && _0024uoc(configDataWorldMapInfo.Type) && m_compWorldMapBase._0024fXD(item.Value.EndEventiId) && !m_finishedChatperMain.Contains(item.Key))
			{
				m_finishedChatperMain.Add(item.Key);
			}
		}
	}

	protected void _0024Roc()
	{
		m_finishedChatperRift.Clear();
		foreach (KeyValuePair<int, ConfigDataRiftChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataRiftChapterInfo())
		{
			if (_0024Voc(item.Value) && !m_finishedChatperRift.Contains(item.Key))
			{
				m_finishedChatperRift.Add(item.Key);
			}
		}
	}

	protected void _0024soc()
	{
		m_finishedChatperSword.Clear();
		foreach (KeyValuePair<int, ConfigDataSwordCompetitionChapterInfo> item in ConfigDataLoader.Instance.GetAllConfigDataSwordCompetitionChapterInfo())
		{
			if (_0024woc(item.Value) && !m_finishedChatperSword.Contains(item.Key))
			{
				m_finishedChatperSword.Add(item.Key);
			}
		}
	}

	protected void _0024Soc()
	{
		m_finishedChatperClique.Clear();
		if (m_compCliqueChallengeBase._0024oPD() == null)
		{
			return;
		}
		CliqueChallengeMode[] array = new CliqueChallengeMode[2]
		{
			CliqueChallengeMode.CliqueChallengeMode_Normal,
			CliqueChallengeMode.CliqueChallengeMode_Challenge
		};
		foreach (CliqueChallengeMode p in array)
		{
			foreach (CliqueChallengeCliqueType value in Enum.GetValues(typeof(CliqueChallengeCliqueType)))
			{
				if (m_compCliqueChallengeBase._0024zPD(value, p))
				{
					int item = _0024xoc(value, p);
					if (!m_finishedChatperClique.Contains(item))
					{
						m_finishedChatperClique.Add(item);
					}
				}
			}
		}
	}

	protected void _0024toc()
	{
		m_reachTopDamageAbyssLevelSet.Clear();
		foreach (IAbysslChallengeLevelBase item in m_compAbysslChallengeBase._0024uGD<IAbysslChallengeLevelBase>())
		{
			int num = item._0024qnE();
			ConfigDataAbysslChallengeLevelInfo configDataAbysslChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataAbysslChallengeLevelInfo(num);
			if (configDataAbysslChallengeLevelInfo.ChallengeType != AbysslChallengeType.AbysslChallengeType_Hard && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos != null && configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count != 0 && item._0024SnE() >= configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.get_Item(configDataAbysslChallengeLevelInfo.ChallengeDamageInfos.Count - 1).StageDamage && !m_reachTopDamageAbyssLevelSet.Contains(num))
			{
				m_reachTopDamageAbyssLevelSet.Add(num);
			}
		}
	}

	protected bool _0024Toc(OperationalActivityType p1)
	{
		switch (p1)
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

	protected bool _0024uoc(WorldMapType p1)
	{
		if ((uint)(p1 - 1) <= 1u || p1 == WorldMapType.WorldMapType_NewNormal)
		{
			return true;
		}
		return false;
	}

	protected void _0024Uoc(int p1, out int p2, out int p3)
	{
		p2 = 0;
		p3 = 0;
		ConfigDataWorldMapInfo configDataWorldMapInfo = ConfigDataLoader.Instance.GetConfigDataWorldMapInfo(p1);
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
				p2++;
				bool flag = false;
				foreach (ConfigDataWayPointEventInfo @event in wayPoint.Events)
				{
					if (m_compWorldMapBase._0024fXD(@event.ID))
					{
						flag = true;
						break;
					}
				}
				if (flag)
				{
					p3++;
				}
			}
		}
	}

	protected int _0024voc()
	{
		List<int> list = (from bagItem in m_compBagBase._0024miD<BagItem>(ItemType.ItemType_CharacterSkin)
			select bagItem.ItemConfig.FunParams.First()).ToList();
		IEnumerable<IStaticActor> enumerable = m_compCharacter._0024SnD();
		List<int> p = new List<int>();
		int num = 0;
		foreach (IStaticActor item in enumerable)
		{
			num++;
			p.AddRange(item._0024Nmd());
		}
		p.AddRange(list);
		ConfigDataLoader.Instance.GetCharacterSkinExcludeGroupSkinIds(ref p);
		return Enumerable.Count(p) - num + Enumerable.Count(list);
	}

	protected bool _0024Voc(ConfigDataRiftChapterInfo p1)
	{
		bool result = true;
		foreach (int riftSectionId in p1.RiftSectionIds)
		{
			ConfigDataRiftSectionInfo configDataRiftSectionInfo = ConfigDataLoader.Instance.GetConfigDataRiftSectionInfo(riftSectionId);
			if (configDataRiftSectionInfo != null && configDataRiftSectionInfo.SectionBehavieType != RiftSectionBehavieType.RiftSectionBehavieType_Hide && !m_compRiftBase._0024TXD(riftSectionId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024woc(ConfigDataSwordCompetitionChapterInfo p1)
	{
		bool result = true;
		foreach (int swordCompetitionPointId in p1.SwordCompetitionPointIds)
		{
			if (!m_compSwordCompetitionBase._0024SCe(swordCompetitionPointId))
			{
				result = false;
				break;
			}
		}
		return result;
	}

	protected bool _0024Woc(CliqueChallengeCliqueType p1, CliqueChallengeMode p2)
	{
		ICliqueChallenge cliqueChallenge = m_compCliqueChallengeBase._0024oPD();
		if (cliqueChallenge == null)
		{
			return false;
		}
		cliqueChallenge.GetPassDictByMode(p2).TryGetValue(p1, out var value);
		int num = 0;
		ConfigDataCliqueChallengeLevelInfo configDataCliqueChallengeLevelInfo = ConfigDataLoader.Instance.GetConfigDataCliqueChallengeLevelInfo(value);
		if (configDataCliqueChallengeLevelInfo != null)
		{
			num = configDataCliqueChallengeLevelInfo.Level;
		}
		bool result = true;
		foreach (KeyValuePair<int, ConfigDataCliqueChallengeLevelInfo> item in ConfigDataLoader.Instance.GetAllConfigDataCliqueChallengeLevelInfo())
		{
			if (item.Value.CliqueType == p1 && CliqueChallengeHelper.GetModeByLevelType(item.Value.LevelType) == p2 && item.Value.Level > num)
			{
				result = false;
			}
		}
		return result;
	}

	protected int _0024xoc(CliqueChallengeCliqueType p1, CliqueChallengeMode p2)
	{
		return ((int)(p1 & (CliqueChallengeCliqueType)0xFF) << 8) | (int)(p2 & (CliqueChallengeMode)0xFF);
	}
}
