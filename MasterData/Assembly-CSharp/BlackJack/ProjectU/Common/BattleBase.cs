using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ConfigData;
using BlackJack.PathFinding;
using BlackJack.ProjectU.Battle;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleBase : IBattleBase, IBattleBasicCtx, IBattleFormationSetupBase, IBattleFightBase, IBattleActorContainer, IBattleController, IBattleAssist, IBattleTeamVote, IBattleBanPick, IBattleStat, IBattleSouShenCardGroup, IBattlePlayerEnv, IBattleFaBao, IBattleStore, IBattleMoralPoint, IBattleExploreLevel, IBattleSelectBuf, IBattleCompOwner, IBattleActorEnv, IProcessQueue, IGridEnv<BattleGrid>, IBattleBaseEnv, IBattleTeamEnv
{
	private class TriggerGridObjectsOnStayContext
	{
		public BattleGrid m_grid;

		public BattleActorChar m_actor;

		public bool m_actionEnd;
	}

	private int? _0024Gv;

	[CompilerGenerated]
	private Action _0024hv;

	private readonly List<BattleActorChar> _0024Hv = new List<BattleActorChar>(50);

	protected bool m_started;

	protected uint m_battleDuration;

	protected List<IBattleCompBase> m_compList = new List<IBattleCompBase>();

	protected IBattleCompAgent m_compAgent;

	protected IBattleCompBasicCtx m_compBasicCtx;

	protected ulong m_gameSessionId;

	protected IBattleCompController m_compController;

	protected IBattleCompProcessQueue m_compProcessQueue;

	protected IBattleCompMap m_compMap;

	protected IBattleCompActorContainer m_compActorContainer4Actor;

	protected IBattleCompFormationSetupBase m_compFormationSetup;

	protected IBattleCompCutscene m_compCutscene;

	protected IBattleCompEventTrigger m_compEventTrigger;

	protected IBattleCompEventPipe m_compEventPipe;

	protected IBattleCompFightBase m_compFight;

	protected IBattleCompRule m_compRule;

	protected IBattleCompReferee m_compReferee;

	protected IBattleCompRecord m_compRecord;

	protected IBattleCompSceneActionHandler m_compSceneActionHandler;

	protected IBattleCompEventDispatcher m_compEventDispatcher;

	protected IBattleCompReplay m_compReplay;

	protected IBattleCompRebuild m_compRebuild;

	protected IBattleCompViewSim4Server m_compViewSim4Server;

	protected IBattleCompChoose m_compChoose;

	protected IBattleCompAchievement m_compAchievement;

	protected IBattleCompTreasureBox m_compTreasureBox;

	protected IBattleCompStat m_compStat;

	protected IBattleCompAssist m_compAssist;

	protected IBattleCompTeamVote m_compTeamVote;

	protected IBattleCompBanPick m_compBanPick;

	protected IBattleCompStore m_compStore;

	protected IBattleCompMoralePoint m_compMoralPoint;

	protected IList<ParticularBufInfo> m_attackCampParticularBufInfos;

	protected IList<ParticularBufInfo> m_defendCampParticularBufInfos;

	protected IBattleCompParticularBufProvider m_compParticularBufProvider;

	protected IBattleCompPlayerEnv m_compPlayerEnv;

	protected IBattleCompHpInherit m_compHpInherit;

	protected IBattleCompFaBao m_compFaBao;

	protected List<PlayerEnvironmentInfo> m_playerEnvironmentInfos = new List<PlayerEnvironmentInfo>();

	protected List<int> m_eventTriggerIds = new List<int>();

	protected IBattleCompCondBuf m_compCondBuf;

	protected ConfigDataBattleSceneInfo m_battleSceneInfo;

	protected List<PlayerTeamBattleFormationInfo> m_playerTeamInitFormations;

	protected List<int> m_completedAchievementIds;

	protected List<int> m_gainedTreasureBoxIds;

	protected List<int> m_ctxParams;

	protected Dictionary<int, int> m_actorId2HpRemainPercent = new Dictionary<int, int>();

	protected Dictionary<int, int> m_charId2HpRemainPercent = new Dictionary<int, int>();

	public Dictionary<int, int> m_actorId2HpRemainValue = new Dictionary<int, int>();

	public Dictionary<int, int> m_charId2HpRemainValue = new Dictionary<int, int>();

	protected uint m_timeOutTolerance;

	protected BattleBeginInfo m_beginInfo;

	protected bool m_skipPreCutScene;

	protected bool m_skipPostCutScene;

	protected BattleType m_battleType;

	private BattleTrace _0024iv;

	private readonly ListPool<BattleGrid> _0024Iv = new ListPool<BattleGrid>();

	private readonly ListPool<BattleActorBase> _0024jv = new ListPool<BattleActorBase>();

	private readonly ListPool<BattleActorChar> _0024Jv = new ListPool<BattleActorChar>();

	private readonly IPropertiesCalculaterPool _0024kv;

	public List<int> m_attackCampInitBattleAssist = new List<int>();

	public List<int> m_defendCampInitBattleAssist = new List<int>();

	protected uint m_formationConfirmTimeout;

	protected uint m_playerTeamInputTimeout;

	protected long m_startTime;

	private readonly List<string> _0024Kv = new List<string>();

	protected uint m_teamVoteTimeout;

	protected uint m_teamVoteCD;

	private int _0024lv;

	private readonly List<TriggerGridObjectsOnStayContext> _0024Lv = new List<TriggerGridObjectsOnStayContext>();

	private bool _0024mv;

	public event Action EventBigBloodBossChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024hv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024hv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024hv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024hv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleBase(IPropertiesCalculaterPool _1 = null)
	{
		if (_1 == null)
		{
			_0024kv = new PropertiesCalculater.PropertiesCalculaterPoolNoCache();
		}
		else
		{
			_0024kv = _1;
		}
	}

	public bool _0024ACd(BattleInitInfo _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("initInfo");
		}
		if (_1.m_playerInitFormations == null)
		{
			throw new ArgumentNullException("playerInitFormations");
		}
		m_battleType = _1.m_battleType;
		m_completedAchievementIds = _1.m_completedAchievementIds;
		m_gainedTreasureBoxIds = _1.m_gainedTreasureBoxIds;
		m_battleSceneInfo = _1.m_battleSceneInfo;
		m_playerTeamInitFormations = _1.m_playerInitFormations;
		m_timeOutTolerance = 0u;
		m_beginInfo = _1.m_beginInfo;
		m_skipPreCutScene = _1.m_skipPreCutScene;
		m_skipPostCutScene = _1.m_skipPostCutScene;
		m_attackCampInitBattleAssist.AddRange(_1.m_attackCampBattleAssist);
		m_defendCampInitBattleAssist.AddRange(_1.m_defendCampBattleAssist);
		m_formationConfirmTimeout = _1.m_formationConfirmTimeOut;
		m_playerTeamInputTimeout = _1.m_playerTeamInputTimeOut;
		m_attackCampParticularBufInfos = _1.m_attackCampParticularBufInfos;
		m_defendCampParticularBufInfos = _1.m_defendCampParticularBufInfos;
		m_playerEnvironmentInfos = _1.m_playerEnvironmentInfos;
		m_eventTriggerIds = _1.m_eventTriggerIds;
		m_teamVoteTimeout = _1.m_teamVoteTimeout;
		m_teamVoteCD = _1.m_teamVoteCD;
		m_ctxParams = _1.m_ctxParams;
		m_actorId2HpRemainPercent = new Dictionary<int, int>(_1.m_actorId2HpRemainPercent);
		m_charId2HpRemainPercent = new Dictionary<int, int>(_1.m_charId2HpRemainPercent);
		m_actorId2HpRemainValue = new Dictionary<int, int>(_1.m_actorId2HpRemainValue);
		m_charId2HpRemainValue = new Dictionary<int, int>(_1.m_charId2HpRemainValue);
		if (!_0024bCd(_1))
		{
			return false;
		}
		return _0024cCd();
	}

	protected virtual bool _0024bCd(BattleInitInfo _1)
	{
		m_compAgent = new BattleCompAgent(this);
		m_compList.Add(m_compAgent);
		m_compBasicCtx = _0024xcd(_1);
		m_compController = _0024kCd();
		m_compProcessQueue = new BattleCompProcessQueue(this);
		m_compMap = _0024owA();
		m_compActorContainer4Actor = _0024JCd();
		m_compFormationSetup = _0024Xcd();
		m_compCutscene = _0024OwA();
		m_compEventTrigger = _0024pwA();
		m_compEventPipe = _0024KCd();
		m_compFight = _0024ycd();
		m_compRule = _0024zcd();
		m_compReferee = _0024lCd();
		m_compRecord = _0024PwA();
		m_compSceneActionHandler = _0024LCd();
		m_compEventDispatcher = _0024mCd();
		m_compChoose = _0024MCd();
		m_compAchievement = _0024nCd();
		m_compStat = _0024QwA();
		m_compTreasureBox = _0024qwA();
		m_compAssist = _0024rwA();
		m_compParticularBufProvider = _0024NCd();
		m_compPlayerEnv = _0024oCd();
		m_compTeamVote = _0024RwA();
		m_compCondBuf = _0024swA();
		m_compBanPick = _0024OCd(_1);
		m_compHpInherit = _0024SwA();
		m_compFaBao = _0024Ycd();
		m_compStore = _0024twA();
		m_compMoralPoint = _0024TwA();
		m_compList.Add(m_compBasicCtx);
		m_compList.Add(m_compController);
		m_compList.Add(m_compProcessQueue);
		m_compList.Add(m_compMap);
		m_compList.Add(m_compActorContainer4Actor);
		m_compList.Add(m_compFormationSetup);
		m_compList.Add(m_compCutscene);
		m_compList.Add(m_compEventTrigger);
		m_compList.Add(m_compEventPipe);
		m_compList.Add(m_compFight);
		m_compList.Add(m_compRule);
		m_compList.Add(m_compReferee);
		m_compList.Add(m_compRecord);
		m_compList.Add(m_compSceneActionHandler);
		m_compList.Add(m_compEventDispatcher);
		m_compList.Add(m_compChoose);
		m_compList.Add(m_compAchievement);
		m_compList.Add(m_compStat);
		m_compList.Add(m_compTreasureBox);
		m_compList.Add(m_compAssist);
		m_compList.Add(m_compParticularBufProvider);
		m_compList.Add(m_compPlayerEnv);
		m_compList.Add(m_compTeamVote);
		m_compList.Add(m_compCondBuf);
		m_compList.Add(m_compHpInherit);
		m_compList.Add(m_compFaBao);
		if (m_compBanPick != null)
		{
			m_compList.Add(m_compBanPick);
		}
		m_compList.Add(m_compStore);
		m_compList.Add(m_compMoralPoint);
		_0024BCd();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (comp != null && !comp._0024BDC())
			{
				DebugUtility._0024rdb("BattleComp Init Fail " + comp.GetType());
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024BCd()
	{
	}

	protected virtual bool _0024cCd()
	{
		_0024CCd();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (!comp._0024iUC())
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024CCd()
	{
	}

	public virtual bool _0024dCd(BattleRecord _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("replayRecord");
		}
		m_compReplay = new BattleCompReplay(this, _1, _1, _1);
		m_compList.Add(m_compReplay);
		return true;
	}

	public bool _0024nwA(BattleRecord _1, bool _1 = false, bool _1 = true, bool _1 = true, bool _1 = false)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("rebuildRecord");
		}
		m_compRebuild = _0024jCd(_1, _1, _1, _1, _1);
		m_compList.Add(m_compRebuild);
		return true;
	}

	public virtual bool _0024DCd(bool _1)
	{
		m_compViewSim4Server = new BattleCompViewSim4Server(this);
		if (!m_compViewSim4Server._0024Gcd(_1))
		{
			return false;
		}
		m_compList.Add(m_compViewSim4Server);
		return true;
	}

	public void _0024eCd()
	{
		m_started = true;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024cDC();
		}
	}

	protected virtual bool _0024ECd()
	{
		return m_compBasicCtx._0024BDC();
	}

	protected virtual bool _0024fCd()
	{
		return m_compFormationSetup._0024BDC();
	}

	public void _0024FCd(uint _1)
	{
		if (!m_started)
		{
			return;
		}
		m_battleDuration += _1;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024CDC(_1);
		}
	}

	public virtual BattleResultStatInfo _0024gCd()
	{
		BattleResultStatInfo battleResultStatInfo = new BattleResultStatInfo();
		battleResultStatInfo.m_completedAchievementIds.AddRange(m_compAchievement._0024hcd());
		battleResultStatInfo.m_gainedTreasureBoxIds.AddRange(m_compTreasureBox._0024nGd());
		battleResultStatInfo.m_grade = m_compFight._0024jzC();
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024vxC())
		{
			List<int> list = new List<int>();
			foreach (int item2 in item.Value)
			{
				if (item2 != 0)
				{
					list.Add(item2);
				}
			}
			battleResultStatInfo.m_userId2FormationCharIds.Add(item.Key, list);
		}
		battleResultStatInfo.m_attackerKillEnemyList.AddRange(m_compStat._0024ygd());
		battleResultStatInfo.m_userId2BattleStatistics = m_compStat._0024zgd();
		battleResultStatInfo.m_npcCharId2BattleStatistics = m_compStat._0024Zgd();
		battleResultStatInfo.m_deadAttackerCharIds.AddRange(m_compStat._0024Sgd(ControllerId.ControllerId_AttackPlayer0));
		battleResultStatInfo.m_actionCount = BattleResultStatInfo._0024kEb(_0024NwA(), BattleTeamType.TeamA);
		battleResultStatInfo.m_battleTurnCount = m_compFight._0024izC() + 1;
		battleResultStatInfo.m_battleSceneId = m_battleSceneInfo.ID;
		battleResultStatInfo.m_actorHpRemainWhenBattleEndInfos.AddRange(m_compStat._0024GGd());
		battleResultStatInfo.m_statWithCondInfos = m_compStat._0024hGd();
		battleResultStatInfo.m_sixXuanXuMaxBattleRate = m_compStat._0024AGd();
		foreach (BattleTeamBase item3 in m_compActorContainer4Actor._0024JUC())
		{
			if (!(item3 is BattleTeamPlayer battleTeamPlayer))
			{
				continue;
			}
			string key = battleTeamPlayer._0024EIA();
			ControllerId controllerId = battleTeamPlayer._0024oHA();
			BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024eUC(controllerId);
			if (battleActorSouShenMonsterRefiner == null)
			{
				continue;
			}
			PlayerSouShenCardStatistics playerSouShenCardStatistics = new PlayerSouShenCardStatistics();
			playerSouShenCardStatistics.RemainLibCardCount = _0024cVC(controllerId);
			playerSouShenCardStatistics.MonsterRefinerId = battleActorSouShenMonsterRefiner._0024XhA();
			playerSouShenCardStatistics.MonsterRefinerCharId = battleActorSouShenMonsterRefiner._0024MIC();
			playerSouShenCardStatistics.MonsterRefinerHpPercent = battleActorSouShenMonsterRefiner.GetHpPercent();
			playerSouShenCardStatistics.SkillId2Damage = m_compStat._0024cGd(controllerId);
			foreach (SouShenCardStat item4 in _0024fVC())
			{
				if (item4.ControllerId == controllerId)
				{
					playerSouShenCardStatistics.CardStats.Add(item4);
				}
			}
			foreach (KeyValuePair<int, int> item5 in battleTeamPlayer._0024tiA())
			{
				playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap.set_Item(item5.Key, item5.Value);
			}
			BattleCamp battleCamp = battleTeamPlayer._0024NHA();
			CampBattleStatistics campBattleStatistics = m_compStat._0024FGd((int)battleCamp);
			if (campBattleStatistics != null)
			{
				playerSouShenCardStatistics.MaxSummonActorExistCount = campBattleStatistics.MaxSummonActorExistCount;
				playerSouShenCardStatistics.PlaceFacilityCount = Enumerable.Count(campBattleStatistics.PlacedFacilityActorIdSet);
				foreach (KeyValuePair<int, int> item6 in campBattleStatistics.GuardAttackTriggerTimesPerTurn)
				{
					playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = Math.Max(item6.Value, playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn);
				}
				playerSouShenCardStatistics.CoDefendTriggerTimes = campBattleStatistics.GuardTriggerTimes;
				playerSouShenCardStatistics.MonsterRefinerSpellUseCount = battleActorSouShenMonsterRefiner._0024aHA();
				playerSouShenCardStatistics.MillingCardCount = campBattleStatistics.MillingCardCount;
			}
			BattleActorDeadInfo battleActorDeadInfo = m_compStat._0024fGd(battleActorSouShenMonsterRefiner._0024MIC());
			if (battleActorDeadInfo != null && battleActorDeadInfo.m_killSourceInfo != null)
			{
				playerSouShenCardStatistics.MonsterRefinerKillSourceInfo = battleActorDeadInfo.m_killSourceInfo;
			}
			foreach (BattleActorOnHitInfo item7 in m_compStat._0024HGd())
			{
				DamageInfo damageInfo = item7.m_damageInfo;
				if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024GFC()._0024oHA() == controllerId && damageInfo.m_damgeType == DamageInfo.DamageType.Absolute)
				{
					playerSouShenCardStatistics.TotalAbsoluteDamage += (ulong)damageInfo.m_damage;
				}
			}
			foreach (BattleActorOnHealInfo item8 in m_compStat._0024iGd())
			{
				HealInfo healInfo = item8.m_healInfo;
				if (healInfo.m_srcActor != null && healInfo.m_srcActor._0024GFC()._0024oHA() == controllerId)
				{
					playerSouShenCardStatistics.TotalHeal += (ulong)healInfo.m_heal;
				}
			}
			battleResultStatInfo.m_souShenCardStat.set_Item(key, playerSouShenCardStatistics);
		}
		foreach (BattleActorChar item9 in m_compActorContainer4Actor._0024qUC())
		{
			battleResultStatInfo.m_actorSnapshotInfos.Add(item9._0024PFC());
		}
		return battleResultStatInfo;
	}

	public BattleTrace _0024GCd()
	{
		return _0024iv;
	}

	public void _0024hCd()
	{
		_0024iv = new BattleTrace();
	}

	public string _0024HCd()
	{
		return m_compFight._0024bZC();
	}

	public BattleRecord _0024NwA()
	{
		return m_compRecord._0024XAd();
	}

	public virtual bool _0024iCd()
	{
		return false;
	}

	public bool _0024ICd()
	{
		return m_started;
	}

	public uint _0024aCd()
	{
		return m_battleDuration;
	}

	protected virtual BattleCompRebuild _0024jCd(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuild(this, _1, _1, _1, _1, _1);
	}

	protected virtual BattleCompBasicCtx _0024xcd(BattleInitInfo _1)
	{
		return new BattleCompBasicCtx(this, m_battleSceneInfo, m_beginInfo, m_timeOutTolerance, m_ctxParams, _1.m_battleParamExts, m_skipPreCutScene, m_skipPostCutScene, m_battleType);
	}

	protected BattleCompMap _0024owA()
	{
		return new BattleCompMap(this);
	}

	protected virtual BattleCompActorContainer _0024JCd()
	{
		return new BattleCompActorContainer(this);
	}

	protected virtual BattleCompController _0024kCd()
	{
		return new BattleCompController(this);
	}

	protected abstract BattleCompFormationSetupBase _0024Xcd();

	protected BattleCompCutscene _0024OwA()
	{
		return new BattleCompCutscene(this);
	}

	protected BattleCompEventTrigger _0024pwA()
	{
		return new BattleCompEventTrigger(this, m_eventTriggerIds);
	}

	protected virtual BattleCompEventPipe _0024KCd()
	{
		return new BattleCompEventPipe(this);
	}

	protected abstract BattleCompFightBase _0024ycd();

	protected virtual BattleCompRuleBase _0024zcd()
	{
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_Normal)
		{
			return new BattleCompRuleNormal(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_Rotation)
		{
			return new BattleCompRuleRotation(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_NormalTeamBNpcFirst)
		{
			return new BattleCompRuleNormalTeamBNpcFirst(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_NormalTeamBPlayerFirst)
		{
			return new BattleCompRuleNormalTeamBPlayerFirst(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_NormalTeamAPlayerFirst)
		{
			return new BattleCompRuleNormalTeamAPlayerFirst(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_RotationTeamAFirst)
		{
			return new BattleCompRuleRotationTeamAFirst(this);
		}
		if (m_battleSceneInfo.BattleRule == BattleRuleType.BattleRuleType_RotationTeamBFirst)
		{
			return new BattleCompRuleRotationTeamBFirst(this);
		}
		throw new Exception("Invalid BattleRule");
	}

	protected virtual BattleCompReferee _0024lCd()
	{
		return new BattleCompReferee(this);
	}

	protected BattleCompRecord _0024PwA()
	{
		return new BattleCompRecord(this);
	}

	protected virtual BattleCompSceneActionHandler _0024LCd()
	{
		return new BattleCompSceneActionHandler(this);
	}

	protected virtual BattleCompEventDispatcher _0024mCd()
	{
		return new BattleCompEventDispatcher(this);
	}

	protected virtual BattleCompChoose _0024MCd()
	{
		return new BattleCompChoose(this);
	}

	protected virtual BattleCompAchievement _0024nCd()
	{
		return new BattleCompAchievement(this, m_completedAchievementIds);
	}

	protected BattleCompTreasureBox _0024qwA()
	{
		return new BattleCompTreasureBox(this, m_gainedTreasureBoxIds);
	}

	protected BattleCompStat _0024QwA()
	{
		return new BattleCompStat(this);
	}

	protected BattleCompAssist _0024rwA()
	{
		return new BattleCompAssist(this, m_attackCampInitBattleAssist, m_defendCampInitBattleAssist);
	}

	protected virtual BattleCompParticularBufProvider _0024NCd()
	{
		return new BattleCompParticularBufProvider(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
	}

	protected virtual BattleCompPlayerEnv _0024oCd()
	{
		return new BattleCompPlayerEnv(this, m_playerEnvironmentInfos);
	}

	protected BattleCompTeamVote _0024RwA()
	{
		return new BattleCompTeamVote(this, m_teamVoteTimeout, m_teamVoteCD, this);
	}

	protected BattleCompCondBuf _0024swA()
	{
		return new BattleCompCondBuf(this);
	}

	protected virtual IBattleCompBanPick _0024OCd(BattleInitInfo _1)
	{
		return null;
	}

	protected BattleCompHpInherit _0024SwA()
	{
		return new BattleCompHpInherit(this, m_actorId2HpRemainPercent, m_charId2HpRemainPercent, m_actorId2HpRemainValue, m_charId2HpRemainValue);
	}

	protected virtual IBattleCompFaBao _0024Ycd()
	{
		return new BattleCompFaBao(this);
	}

	protected IBattleCompStore _0024twA()
	{
		int num = _0024ADd();
		ConfigDataBattleSceneStoreInfo configDataBattleSceneStoreInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneStoreInfo(num);
		if (configDataBattleSceneStoreInfo == null || configDataBattleSceneStoreInfo.StoreId == 0)
		{
			return new BattleCompStoreFake(this);
		}
		return new BattleCompStore(this, configDataBattleSceneStoreInfo.StoreId);
	}

	protected IBattleCompMoralePoint _0024TwA()
	{
		int num = _0024ADd();
		ConfigDataBattleSceneMoraleInfo moraleInitConfig = ConfigDataLoader.Instance.GetMoraleInitConfig(num);
		if (moraleInitConfig == null)
		{
			return new BattleCompMoralePointFake(this);
		}
		return new BattleCompMoralePoint(this, moraleInitConfig);
	}

	public IBattleCompBasicCtx _0024pCd()
	{
		return m_compBasicCtx;
	}

	public IBattleCompController _0024PCd()
	{
		return m_compController;
	}

	public IBattleCompProcessQueue _0024qCd()
	{
		return m_compProcessQueue;
	}

	public IBattleCompMap _0024QCd()
	{
		return m_compMap;
	}

	public IBattleCompActorContainer _0024rCd()
	{
		return m_compActorContainer4Actor;
	}

	public IBattleCompFormationSetupBase _0024RCd()
	{
		return m_compFormationSetup;
	}

	public IBattleCompCutscene _0024sCd()
	{
		return m_compCutscene;
	}

	public IBattleCompEventTrigger _0024SCd()
	{
		return m_compEventTrigger;
	}

	public IBattleCompEventPipe _0024tCd()
	{
		return m_compEventPipe;
	}

	public IBattleCompFightBase _0024TCd()
	{
		return m_compFight;
	}

	public IBattleCompRule _0024uCd()
	{
		return m_compRule;
	}

	public IBattleCompReferee _0024UCd()
	{
		return m_compReferee;
	}

	public IBattleCompRecord _0024vCd()
	{
		return m_compRecord;
	}

	public IBattleCompSceneActionHandler _0024VCd()
	{
		return m_compSceneActionHandler;
	}

	public IBattleCompEventDispatcher _0024wCd()
	{
		return m_compEventDispatcher;
	}

	public IBattleCompReplay _0024WCd()
	{
		return m_compReplay;
	}

	public IBattleCompRebuild _0024xCd()
	{
		return m_compRebuild;
	}

	public void _0024XCd()
	{
		m_compRebuild = null;
	}

	public IBattleCompChoose _0024yCd()
	{
		return m_compChoose;
	}

	public IBattleCompAchievement _0024YCd()
	{
		return m_compAchievement;
	}

	public IBattleCompTreasureBox _0024zCd()
	{
		return m_compTreasureBox;
	}

	public IBattleCompStat _0024ZCd()
	{
		return m_compStat;
	}

	public IBattleCompAssist _0024add()
	{
		return m_compAssist;
	}

	public IBattleCompTeamVote _0024Add()
	{
		return m_compTeamVote;
	}

	public IBattleCompBanPick _0024bdd()
	{
		return m_compBanPick;
	}

	public virtual IBattleCompSouShenCardGroup _0024Bdd()
	{
		return null;
	}

	public virtual IBattleCompSouShenBattleEventPipe _0024cdd()
	{
		return null;
	}

	public IBattleCompHpInherit _0024Cdd()
	{
		return m_compHpInherit;
	}

	public IBattleCompFaBao _0024ddd()
	{
		return m_compFaBao;
	}

	public IBattleCompPlayerEnv _0024Ddd()
	{
		return m_compPlayerEnv;
	}

	public IBattleCompParticularBufProvider _0024edd()
	{
		return m_compParticularBufProvider;
	}

	public IBattleCompMoralePoint _0024Edd()
	{
		return m_compMoralPoint;
	}

	public virtual IBattleCompExploreLevel _0024fdd()
	{
		return null;
	}

	public virtual IBattleCompSelectBuf _0024Fdd()
	{
		return null;
	}

	public bool _0024uwA(string[] _1)
	{
		return m_compAgent._0024pcd(_1);
	}

	public ConfigDataBattleSceneInfo _0024gdd()
	{
		return m_compBasicCtx._0024dDC();
	}

	public int _0024UwA()
	{
		return _0024Gv ?? _0024gdd().BigBloodBossId;
	}

	public void _0024vwA(int _1)
	{
		_0024Gv = _1;
		if (_0024hv != null)
		{
			_0024hv();
		}
	}

	public void _0024Gdd(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
		m_compFight._0024kYC(_1, _1, _1, _1, _1);
	}

	public uint _0024VwA()
	{
		return m_compBasicCtx._0024DDC();
	}

	public bool _0024wwA()
	{
		return m_compBasicCtx._0024eDC();
	}

	public int _0024WwA()
	{
		return m_compBasicCtx._0024JDC();
	}

	public int _0024xwA(ControllerId _1)
	{
		return m_compFormationSetup._0024xxC(_1);
	}

	public bool _0024XwA()
	{
		return m_compFight._0024hZC();
	}

	public bool _0024ywA()
	{
		return m_compFight._0024hYC();
	}

	public bool _0024QDC(ControllerId _1)
	{
		return m_compController._0024QDC(_1);
	}

	public void _0024rDC(ControllerId _1, bool _1)
	{
		m_compController._0024rDC(_1, _1);
	}

	private Dijkstra _0024hdd()
	{
		return m_compMap._0024DeC();
	}

	Dijkstra IBattleActorEnv._0024SEd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hdd
		return this._0024hdd();
	}

	public BattleGrid _0024jzc(int _1, int _1)
	{
		return m_compMap._0024aeC(_1, _1);
	}

	public BattleGrid _0024YwA(Grid2D _1)
	{
		return m_compMap._0024AeC(_1);
	}

	public IEnumerable<BattleGrid> _0024Hdd(Grid2D _1, int _1)
	{
		return m_compMap._0024beC(_1, _1);
	}

	public BattleGrid[,] _0024idd()
	{
		return m_compMap._0024ceC();
	}

	public IEnumerable<BattleGrid> _0024Jzc()
	{
		return m_compMap._0024CeC();
	}

	public ListPool<BattleGrid> _0024kzc()
	{
		return _0024ned();
	}

	public IEnumerable<BattleGrid> _0024Idd(int _1)
	{
		return m_compMap._0024deC(_1);
	}

	public bool _0024jdd()
	{
		return m_compMap._0024ieC();
	}

	public List<BattleGrid> _0024Jdd()
	{
		return m_compMap._0024keC();
	}

	public BattleFogVisualFieldRuleType _0024kdd()
	{
		return m_compMap._0024jeC();
	}

	public bool _0024Kdd(int _1)
	{
		return m_compFight._0024tAd(_1);
	}

	private void _0024ldd(IBattleMapChangeObserver _1)
	{
		m_compFight._0024TAd(_1);
	}

	void IBattleActorEnv._0024uEd(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ldd
		this._0024ldd(_1);
	}

	private void _0024Ldd(IBattleMapChangeObserver _1)
	{
		m_compFight._0024uAd(_1);
	}

	void IBattleActorEnv._0024UEd(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ldd
		this._0024Ldd(_1);
	}

	private void _0024mdd(BattleActorBase _1, BattleGrid _1)
	{
		m_compMap._0024YeC(_1, _1);
	}

	void IBattleActorEnv._0024vEd(BattleActorBase _1, BattleGrid _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mdd
		this._0024mdd(_1, _1);
	}

	private bool _0024Mdd()
	{
		return _0024lv <= 0;
	}

	bool IBattleActorEnv._0024VEd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mdd
		return this._0024Mdd();
	}

	private void _0024ndd(bool _1)
	{
		if (_1)
		{
			if (_0024lv > 0)
			{
				_0024lv--;
			}
		}
		else
		{
			_0024lv++;
		}
	}

	void IBattleActorEnv._0024wEd(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ndd
		this._0024ndd(_1);
	}

	private void _0024Ndd(BattleGrid _1, BattleActorChar _1, bool _1)
	{
		if (_1 != null && _1 != null)
		{
			_0024Lv.Add(new TriggerGridObjectsOnStayContext
			{
				m_grid = _1,
				m_actor = _1,
				m_actionEnd = _1
			});
		}
	}

	void IBattleActorEnv._0024WEd(BattleGrid _1, BattleActorChar _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ndd
		this._0024Ndd(_1, _1, _1);
	}

	private void _0024odd()
	{
		while (_0024Lv.Count > 0 && _0024lv <= 0)
		{
			TriggerGridObjectsOnStayContext triggerGridObjectsOnStayContext = _0024Lv.get_Item(0);
			_0024Lv.RemoveAt(0);
			if (_0024zwA(triggerGridObjectsOnStayContext))
			{
				triggerGridObjectsOnStayContext.m_grid._0024jH(triggerGridObjectsOnStayContext.m_actor, triggerGridObjectsOnStayContext.m_actionEnd);
			}
		}
	}

	void IBattleActorEnv._0024xEd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $odd
		this._0024odd();
	}

	private bool _0024zwA(TriggerGridObjectsOnStayContext _1)
	{
		if (_1 == null || _1.m_grid == null || _1.m_actor == null)
		{
			return false;
		}
		if (_1.m_actor._0024MFC() || _1.m_actor._0024ojC())
		{
			return false;
		}
		return _1.m_actor._0024CI(_1.m_grid);
	}

	private void _0024Odd(BattleActorBase _1)
	{
		m_compMap._0024ZeC(_1);
	}

	void IBattleActorEnv._0024yEd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Odd
		this._0024Odd(_1);
	}

	private void _0024pdd()
	{
		m_compMap._0024aEC();
	}

	void IBattleActorEnv._0024YEd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pdd
		this._0024pdd();
	}

	private void _0024Pdd(BattleActorBase _1)
	{
		m_compMap._0024bEC(_1);
	}

	void IBattleActorEnv._0024zEd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Pdd
		this._0024Pdd(_1);
	}

	private BattleGrid _0024qdd(BattleActorBase _1)
	{
		return m_compMap._0024AEC(_1);
	}

	BattleGrid IBattleActorEnv._0024ZEd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qdd
		return this._0024qdd(_1);
	}

	private void _0024Qdd(BattleActorBase _1, bool _1)
	{
		m_compMap._0024zeC(_1, _1);
	}

	void IBattleActorEnv._0024XEd(BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qdd
		this._0024Qdd(_1, _1);
	}

	private void _0024rdd(IActorBufOnCharacterMove _1)
	{
		m_compMap._0024BEC(_1);
	}

	void IBattleActorEnv._0024afd(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rdd
		this._0024rdd(_1);
	}

	private void _0024Rdd(IActorBufOnCharacterMove _1)
	{
		m_compMap._0024cEC(_1);
	}

	void IBattleActorEnv._0024Afd(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Rdd
		this._0024Rdd(_1);
	}

	private void _0024sdd(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compFight._0024yzC(_1);
	}

	void IBattleActorEnv._0024bfd(ActorBufCreateAreaBySelfLocation _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sdd
		this._0024sdd(_1);
	}

	private void _0024Sdd(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compFight._0024YzC(_1);
	}

	void IBattleActorEnv._0024Bfd(ActorBufCreateAreaBySelfLocation _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sdd
		this._0024Sdd(_1);
	}

	private void _0024tdd()
	{
		m_compMap._0024CEC();
	}

	void IBattleActorEnv._0024cfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tdd
		this._0024tdd();
	}

	public int _0024ZwA()
	{
		int num = 0;
		foreach (BattleTeamBase item in m_compActorContainer4Actor._0024JUC())
		{
			if (item is BattleTeamPlayer)
			{
				num++;
			}
		}
		return num;
	}

	public List<BattleTeamBase> _0024JUC()
	{
		return m_compActorContainer4Actor._0024JUC();
	}

	public IEnumerable<BattleTeamBase> _0024kUC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024kUC(_1);
	}

	public BattleActorBase _0024oUC(int _1, bool _1 = false)
	{
		return m_compActorContainer4Actor._0024oUC(_1, _1);
	}

	public BattleActorChar _0024OUC(int _1, bool _1 = false)
	{
		return m_compActorContainer4Actor._0024OUC(_1, _1);
	}

	public BattleActorBase _0024Tdd(int _1)
	{
		return m_compActorContainer4Actor._0024oUC(_1);
	}

	public IEnumerable<BattleActorChar> _0024pUC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024pUC(_1);
	}

	public List<int> _0024SxC(ControllerId _1)
	{
		return m_compFormationSetup._0024SxC(_1);
	}

	public IList<int> _0024txC(string _1)
	{
		return m_compFormationSetup._0024txC(_1);
	}

	public int _0024TxC(string _1)
	{
		return m_compFormationSetup._0024TxC(_1);
	}

	public int _0024uxC(ControllerId _1)
	{
		return m_compFormationSetup._0024uxC(_1);
	}

	public FormationPlayerInfo _0024UxC(ControllerId _1)
	{
		return m_compFormationSetup._0024UxC(_1);
	}

	public PlayerTeamBattleFormationInfo _0024vXC(ControllerId _1)
	{
		return m_compFormationSetup._0024vXC(_1);
	}

	public IEnumerable<ControllerId> _0024bXC(BattleCamp _1)
	{
		return m_compFormationSetup._0024bXC(_1);
	}

	public string _0024BXC(ControllerId _1)
	{
		return m_compFormationSetup._0024BXC(_1);
	}

	public bool _0024cXC(ControllerId _1, Dictionary<int, int> _1, out int _1)
	{
		return m_compFormationSetup._0024cXC(_1, _1, out _1);
	}

	public List<int> _0024CXC(ControllerId _1)
	{
		return m_compFormationSetup._0024CXC(_1);
	}

	public void _0024aWA(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>(_1);
		list.AddRange(_1);
		m_compFormationSetup._0024dXC(_1, list, _1);
		if (m_compBanPick != null)
		{
			m_compBanPick._0024kxC(_1, _1, _1, _1);
		}
	}

	public CharInstanceInfo _0024EXC(BattleActorBase _1)
	{
		return m_compFormationSetup._0024EXC(_1);
	}

	public bool _0024cyC(ControllerId _1, int _1)
	{
		return m_compFormationSetup._0024cyC(_1, _1);
	}

	public SBSectHuanShouBattleInstanceInfo _0024CyC(ControllerId _1)
	{
		return m_compFormationSetup._0024CyC(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024dyC(ControllerId _1)
	{
		return m_compFormationSetup._0024dyC(_1);
	}

	public bool _0024DyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		return m_compFormationSetup._0024DyC(_1, _1, out _1);
	}

	public bool _0024eyC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		return m_compFormationSetup._0024eyC(_1, _1, out _1);
	}

	public bool _0024EyC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024EyC(_1, out _1);
	}

	public bool _0024fyC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024fyC(_1, out _1);
	}

	public List<BattleActorChar> _0024PUC()
	{
		return m_compActorContainer4Actor._0024PUC();
	}

	public List<BattleActorChar> _0024qUC()
	{
		return m_compActorContainer4Actor._0024qUC();
	}

	public List<BattleActorChar> _0024QUC(bool _1 = false)
	{
		return m_compActorContainer4Actor._0024QUC(_1);
	}

	public List<BattleActorChar> _0024udd(ActorBufAura _1)
	{
		_0024Hv.Clear();
		foreach (BattleActorChar item in m_compActorContainer4Actor._0024QUC())
		{
			if (item._0024YGC() && item._0024ygC(_1) != null)
			{
				_0024Hv.Add(item);
			}
		}
		return _0024Hv;
	}

	public BattleActorChar _0024uUC(Grid2D _1)
	{
		return m_compMap._0024AeC(_1)?._0024JH();
	}

	public BattleActorFacilitie _0024UUC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024UUC(_1);
	}

	public BattleActorGroundBuf _0024vUC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024vUC(_1);
	}

	public BattleActorWeatherBuf _0024VUC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024VUC(_1);
	}

	public BattleTeamBase _0024lUC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024lUC(_1);
	}

	public BattleTeamBase _0024LUC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024LUC(_1);
	}

	public BattleTeamBase _0024mUC(int _1)
	{
		return m_compActorContainer4Actor._0024mUC(_1);
	}

	public BattleTeamBase _0024MUC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024MUC(_1);
	}

	public IEnumerable<BattleTeamBase> _0024nUC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024nUC(_1);
	}

	public int _0024NUC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024NUC(_1);
	}

	public BattleTeamPlayer _0024zUC(string _1)
	{
		return m_compActorContainer4Actor._0024zUC(_1);
	}

	public BattleCamp _0024ZUC(string _1)
	{
		return m_compActorContainer4Actor._0024ZUC(_1);
	}

	public BattleActorSouShenMonsterRefiner _0024eUC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024eUC(_1);
	}

	public bool _0024fXC()
	{
		return m_compFormationSetup._0024fXC();
	}

	public bool _0024FXC()
	{
		return m_compFormationSetup._0024FXC();
	}

	public bool _0024gXC(ControllerId _1)
	{
		return m_compFormationSetup._0024gXC(_1);
	}

	public List<ConfActorPose> _0024GXC()
	{
		return m_compFormationSetup._0024GXC();
	}

	public List<ConfActorPose> _0024hXC()
	{
		return m_compFormationSetup._0024hXC();
	}

	public List<ConfActorPose> _0024HXC(ControllerId _1)
	{
		return m_compFormationSetup._0024HXC(_1);
	}

	public bool _0024AWA()
	{
		return m_compFormationSetup._0024iXC();
	}

	public bool _0024IXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024jXC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024IXC(_1, _1, _1, out _1);
	}

	public bool _0024jXC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024jXC(_1, _1, _1, out _1);
	}

	public bool _0024KXC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024lXC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024KXC(_1, _1, _1, out _1);
	}

	public bool _0024lXC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024lXC(_1, _1, _1, out _1);
	}

	public bool _0024LXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024LXC(_1, _1, _1, out _1);
	}

	public bool _0024mXC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024LXC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024mXC(_1, _1, _1, out _1);
	}

	public bool _0024MXC(ControllerId _1, int _1, out int _1)
	{
		if (!_0024nXC(_1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024MXC(_1, _1, out _1);
	}

	public bool _0024nXC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024nXC(_1, _1, out _1);
	}

	public bool _0024bWA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024MXC(_1, _1, out _1);
	}

	public bool _0024NXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024NXC(_1, _1, _1, out _1);
	}

	public bool _0024oXC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024oXC(_1, _1, _1, out _1);
	}

	public bool _0024OXC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024OXC(_1, _1, out _1);
	}

	public bool _0024pXC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024pXC(_1, _1, out _1);
	}

	public bool _0024PXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024PXC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024qXC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024qXC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024QXC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024QXC(_1, _1, _1, out _1);
	}

	public bool _0024rXC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024rXC(_1, _1, _1, out _1);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024OuC(ControllerId _1)
	{
		return m_compFormationSetup._0024OuC(_1);
	}

	public bool _0024RXC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024RXC(_1, _1, _1, out _1);
	}

	public bool _0024sXC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024sXC(_1, _1, _1, out _1);
	}

	public bool _0024byC(IBattleActorChar _1)
	{
		return m_compFormationSetup._0024byC(_1);
	}

	public bool _0024ByC(IBattleActorChar _1)
	{
		return m_compFormationSetup._0024ByC(_1);
	}

	public bool _0024BWA(IBattleActorChar _1)
	{
		return m_compBasicCtx._0024dDC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024MIC() && battleSceneActorSetupInfo.ActorId == _1._0024AFC())?.UseCharConfInstanceData ?? false;
	}

	public bool _0024SXC(ControllerId _1, out int _1)
	{
		if (!m_compFormationSetup._0024tXC(_1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024SXC(_1, out _1);
	}

	public bool _0024NxC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024NxC(_1, out _1);
	}

	public bool _0024oxC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024oxC(_1, out _1);
	}

	public bool _0024tXC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024tXC(_1, out _1);
	}

	public List<int> _0024TXC(string _1)
	{
		return m_compFormationSetup._0024TXC(_1);
	}

	public bool _0024cWA()
	{
		return m_compReferee._0024lad();
	}

	public bool _0024CWA()
	{
		return m_compFight._0024hzC();
	}

	public bool _0024dWA()
	{
		return m_compFight._0024HzC();
	}

	public FightCtx _0024Udd()
	{
		return m_compFight._0024qzC();
	}

	public MovePassThroughInfo _0024vdd()
	{
		return m_compFight._0024QzC();
	}

	public BattleActorWeatherBuf _0024Vdd()
	{
		return m_compFight._0024rzC();
	}

	public void _0024wdd(BattleActorWeatherBuf _1)
	{
		m_compFight._0024RzC(_1);
	}

	public BattleActorEnclosureBuf _0024Wdd()
	{
		return m_compFight._0024szC();
	}

	public void _0024xdd(BattleActorEnclosureBuf _1)
	{
		m_compFight._0024SzC(_1);
	}

	public ActorSkillBase _0024Xdd()
	{
		return m_compFight._0024HZC();
	}

	private void _0024ydd(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024RUC(_1);
	}

	void IBattleActorEnv._0024hfd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ydd
		this._0024ydd(_1);
	}

	private void _0024Ydd(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024sUC(_1);
	}

	void IBattleActorEnv._0024Hfd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ydd
		this._0024Ydd(_1);
	}

	private List<BattleActorBase> _0024zdd()
	{
		return m_compActorContainer4Actor._0024SUC();
	}

	List<BattleActorBase> IBattleActorEnv._0024ifd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zdd
		return this._0024zdd();
	}

	private void _0024Zdd(List<int> _1)
	{
		m_compSceneActionHandler._0024WAd(_1);
	}

	void IBattleActorEnv._0024ufd(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Zdd
		this._0024Zdd(_1);
	}

	public virtual void _0024aDd(int _1)
	{
	}

	public int _0024ADd()
	{
		return m_battleSceneInfo.ID;
	}

	public BattleTeamType? _0024bDd()
	{
		return m_compReferee._0024Lad();
	}

	public int _0024izC()
	{
		return m_compFight._0024izC();
	}

	public int _0024IzC()
	{
		return m_compFight._0024IzC();
	}

	public int _0024jzC()
	{
		return m_compFight._0024jzC();
	}

	public int _0024JzC()
	{
		return m_compFight._0024JzC();
	}

	public int _0024KYC(BattleActorChar _1)
	{
		return m_compFight._0024KYC(_1);
	}

	public int _0024lYC(BattleActorChar _1)
	{
		return m_compFight._0024lYC(_1);
	}

	public int _0024LYC(BattleActorChar _1, out List<int> _1)
	{
		return m_compFight._0024LYC(_1, out _1);
	}

	public int _0024mYC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return m_compFight._0024mYC(_1, _1, _1, _1, out _1);
	}

	public bool _0024pYC(BattleActorChar _1)
	{
		return m_compFight._0024pYC(_1);
	}

	public int _0024MYC()
	{
		return m_compFight._0024MYC();
	}

	public List<LingMaiDamageRateInfo> _0024nYC()
	{
		return m_compFight._0024nYC();
	}

	public List<int> _0024NYC()
	{
		return m_compFight._0024NYC();
	}

	public int _0024QYC(int _1)
	{
		bool _2;
		return _0024rYC(_1, out _2);
	}

	public int _0024rYC(int _1, out bool _1)
	{
		return m_compFight._0024rYC(_1, out _1);
	}

	public bool _0024kzC(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024kzC(_1, _1, out _1);
	}

	public bool _0024KzC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024KzC(_1, _1, _1, out _1);
	}

	public IEnumerable<BattleGrid> _0024lzC(ControllerId _1, int _1)
	{
		return m_compFight._0024lzC(_1, _1);
	}

	public int _0024LzC(ControllerId _1)
	{
		return m_compFight._0024LzC(_1);
	}

	public bool _0024TYC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024TYC(_1, _1, out _1, out _1);
	}

	public bool _0024uYC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024uYC(_1, _1, _1, out _1, out _1);
	}

	public IEnumerable<Grid2D> _0024UYC(ControllerId _1, int _1, Grid2D _1)
	{
		return m_compFight._0024UYC(_1, _1, _1);
	}

	public bool _0024vYC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024vYC(_1, out _1, out _1);
	}

	public bool _0024VYC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024VYC(_1, _1, out _1, out _1);
	}

	public bool _0024BzC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024BzC(_1, _1, _1, out _1);
	}

	public IEnumerable<Grid2D> _0024wYC(ControllerId _1, Grid2D _1)
	{
		return m_compFight._0024wYC(_1, _1);
	}

	public bool _0024WYC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024WYC(_1, _1, _1, out _1);
	}

	public int _0024xYC(ControllerId _1, int _1)
	{
		return m_compFight._0024xYC(_1, _1);
	}

	public int _0024XYC(ControllerId _1)
	{
		return m_compFight._0024XYC(_1);
	}

	public FightCmd _0024yYC(ControllerId _1, BattleActorChar _1)
	{
		return m_compFight._0024yYC(_1, _1);
	}

	public virtual void _0024BDd(ControllerId _1, IEnumerable<int> _1)
	{
	}

	private bool _0024cDd(BattleTeamBase _1, int _1, out int _1)
	{
		return m_compFight._0024sYC(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024Rfd(BattleTeamBase _1, int _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cDd
		return this._0024cDd(_1, _1, out _1);
	}

	public virtual void _0024CDd(ControllerId _1)
	{
	}

	private IBattlePlayerCardGroupEnv _0024dDd()
	{
		return _0024Bdd();
	}

	IBattlePlayerCardGroupEnv IBattleActorEnv._0024sfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dDd
		return this._0024dDd();
	}

	public virtual List<int> _0024DDd(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private IEnumerable<int> _0024eDd(ControllerId _1)
	{
		return m_compPlayerEnv._0024uFd(_1);
	}

	IEnumerable<int> IBattleActorEnv._0024Sfd(ControllerId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eDd
		return this._0024eDd(_1);
	}

	public int _0024NuC(ControllerId _1)
	{
		return m_compFormationSetup._0024NuC(_1);
	}

	public int _0024ouC(ControllerId _1, FaBaoCustomizeType _1)
	{
		return m_compFormationSetup._0024ouC(_1, _1);
	}

	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024EDd(ControllerId _1)
	{
		return m_compFormationSetup._0024OuC(_1);
	}

	List<PlayerTeamBattleFormationInfo.ReInforceItem> IBattleTeamEnv._0024OuC(ControllerId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $EDd
		return this._0024EDd(_1);
	}

	private void _0024fDd(BattleCamp _1, List<int> _1, bool _1)
	{
		m_compAssist._0024ucd(_1, _1, _1);
	}

	void IBattleTeamEnv._0024puC(BattleCamp _1, List<int> _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fDd
		this._0024fDd(_1, _1, _1);
	}

	public void _0024xXC(List<CharInstanceInfo> _1, int _1)
	{
		m_compFormationSetup._0024xXC(_1, _1);
	}

	public List<CharInstanceInfo> _0024XXC()
	{
		return m_compFormationSetup._0024XXC();
	}

	public CharInstanceInfo _0024yXC(int _1)
	{
		return m_compFormationSetup._0024yXC(_1);
	}

	public int _0024YXC()
	{
		return m_compFormationSetup._0024YXC();
	}

	public int _0024zXC()
	{
		return m_compFormationSetup._0024zXC();
	}

	public int _0024ZXC()
	{
		return m_compFormationSetup._0024ZXC();
	}

	private bool _0024FDd(BattleActorBase _1, List<int> _1, out int _1)
	{
		return m_compStore._0024LGd(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024tfd(BattleActorBase _1, List<int> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $FDd
		return this._0024FDd(_1, _1, out _1);
	}

	private bool _0024gDd(BattleActorBase _1, List<int> _1, out int _1)
	{
		return m_compStore._0024mGd(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024Tfd(BattleActorBase _1, List<int> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gDd
		return this._0024gDd(_1, _1, out _1);
	}

	public int _0024GDd(ControllerId _1)
	{
		return _0024dVC(_1);
	}

	public void _0024hDd(ControllerId _1, int _1)
	{
		_0024DVC(_1, _1);
	}

	public BattleTeamBase _0024HDd()
	{
		return m_compFight._0024MzC();
	}

	public BattleActorBase _0024iDd()
	{
		return m_compFight._0024nzC();
	}

	public void _0024IDd(BattleActorChar _1)
	{
		m_compFight._0024NzC(_1);
	}

	public void _0024jDd(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1)
	{
		m_compFight._0024uzC(_1, _1, _1, _1);
	}

	public void _0024JDd(BattleActorBase _1, CharacterEquipType _1, int _1)
	{
		m_compFight._0024UzC(_1, _1, _1);
	}

	public void _0024kDd(BattleActorBase _1, CharacterEquipType _1)
	{
		m_compFight._0024vzC(_1, _1);
	}

	public void _0024KDd(BattleActorBase _1)
	{
		m_compFight._0024VzC(_1);
	}

	public bool _0024lDd()
	{
		if (m_compRebuild != null)
		{
			return m_compBasicCtx._0024kDC();
		}
		return false;
	}

	public bool _0024LDd()
	{
		if (m_compRebuild != null)
		{
			return m_compRebuild._0024xBd();
		}
		return true;
	}

	public bool _0024DWA()
	{
		return m_compReplay != null;
	}

	private BattleActorChar _0024mDd()
	{
		return m_compFight._0024rAd();
	}

	BattleActorChar IBattleActorEnv._0024Ifd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mDd
		return this._0024mDd();
	}

	private void _0024MDd(BattleActorChar _1)
	{
		m_compFight._0024RAd(_1);
	}

	void IBattleActorEnv._0024jfd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MDd
		this._0024MDd(_1);
	}

	private BattleActorChar _0024nDd()
	{
		return m_compFight._0024sAd();
	}

	BattleActorChar IBattleActorEnv._0024Jfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nDd
		return this._0024nDd();
	}

	private void _0024NDd(BattleActorChar _1)
	{
		m_compFight._0024SAd(_1);
	}

	void IBattleActorEnv._0024kfd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NDd
		this._0024NDd(_1);
	}

	public void _0024oDd(BattleActorChar _1)
	{
		m_compFight._0024tzC(_1);
	}

	public void _0024ODd(BattleActorChar _1)
	{
		m_compFight._0024TzC(_1);
	}

	public void _0024pDd(BattleActorChar _1)
	{
		m_compFight._0024wzC(_1);
	}

	private void _0024PDd()
	{
		m_compFight._0024WzC();
	}

	void IBattleActorEnv._0024Kfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PDd
		this._0024PDd();
	}

	private void _0024qDd()
	{
		m_compFight._0024xzC();
	}

	void IBattleActorEnv._0024lfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qDd
		this._0024qDd();
	}

	private void _0024QDd()
	{
		m_compFight._0024XzC();
	}

	void IBattleActorEnv._0024Lfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QDd
		this._0024QDd();
	}

	private void _0024rDd()
	{
		m_compFight._0024zzC();
	}

	void IBattleActorEnv._0024mfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rDd
		this._0024rDd();
	}

	private SkillCastPreview _0024RDd()
	{
		return m_compFight._0024gZC();
	}

	SkillCastPreview IBattleActorEnv._0024Mfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RDd
		return this._0024RDd();
	}

	private void _0024sDd(SkillCastPreview _1)
	{
		m_compFight._0024GZC(_1);
	}

	void IBattleActorEnv._0024nfd(SkillCastPreview _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sDd
		this._0024sDd(_1);
	}

	private void _0024SDd(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
	{
		m_compMap._0024oeC(_1, _1, _1, _1, _1, _1);
	}

	void IBattleActorEnv._0024Nfd(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SDd
		this._0024SDd(_1, _1, _1, _1, _1, _1);
	}

	private void _0024tDd()
	{
		foreach (BattleActorChar item in _0024PUC())
		{
			item._0024CJC();
		}
	}

	void IBattleActorEnv._0024ofd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tDd
		this._0024tDd();
	}

	private bool _0024TDd(ControllerId _1, BattleActorBase _1)
	{
		return m_compPlayerEnv._0024tFd(_1, _1);
	}

	bool IBattleActorEnv._0024Ofd(ControllerId _1, BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TDd
		return this._0024TDd(_1, _1);
	}

	public void _0024eWA(BattleViewProcessType _1)
	{
		m_compFight._0024iZC(_1);
	}

	public bool _0024uDd()
	{
		return m_compFight._0024AzC();
	}

	public void _0024UDd(int _1, FightCmd _1)
	{
		m_compFight._0024IZC(_1);
	}

	public void _0024EWA(ActionProcess _1)
	{
		m_compProcessQueue._0024yDC(_1);
	}

	public bool _0024fWA()
	{
		return m_compProcessQueue._0024XDC();
	}

	public BattleActorChar _0024FWA()
	{
		return m_compFight._0024JZC();
	}

	public bool _0024gWA(ControllerId _1, int _1, out int _1)
	{
		if (!_0024hWA())
		{
			_1 = 1009;
			return false;
		}
		return m_compFight._0024kZC(_1, _1, out _1);
	}

	public bool _0024GWA(ControllerId _1, int _1)
	{
		if (!_0024hWA())
		{
			return false;
		}
		return m_compFight._0024KZC(_1, _1);
	}

	private bool _0024hWA()
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		if (m_compChoose._0024gFd())
		{
			return false;
		}
		if (_0024wwA())
		{
			return false;
		}
		return true;
	}

	public bool _0024HWA(ControllerId _1, int _1)
	{
		return m_compFight._0024lZC(_1, _1);
	}

	public bool _0024iWA(ControllerId _1, int _1, Grid2D _1)
	{
		return m_compFight._0024LZC(_1, _1, _1);
	}

	public bool _0024IWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		return m_compFight._0024mZC(_1, _1, _1, _1, _1, _1, out _1, _1, _1);
	}

	public bool _0024jWA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024nZC(_1, _1, _1, _1: false, out _1);
	}

	public bool _0024JWA(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1)
	{
		return m_compFight._0024nZC(_1, _1, _1, _1, out _1);
	}

	public bool _0024kWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024NZC(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024KWA(ControllerId _1, bool _1)
	{
		m_compFight._0024OZC(_1, _1);
	}

	public bool _0024lWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024LWA(battleActorBase, _1: true, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024KhC(_1);
		_1 = 0;
		return true;
	}

	private bool _0024LWA(BattleActorBase _1, bool _1, int _1, out int _1)
	{
		if (!_1._0024rhC(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024mWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (battleActorBase._0024khC().FirstOrDefault((int num) => num == _1) == 0)
		{
			_1 = 3207;
			return false;
		}
		battleActorBase._0024LhC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024MWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024LWA(battleActorBase, _1: false, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024ohC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024nWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (battleActorBase._0024NhC().FirstOrDefault((int num) => num == _1) == 0)
		{
			_1 = 3207;
			return false;
		}
		battleActorBase._0024phC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024NWA(ControllerId _1, int _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024oWA(battleActorBase, _1, _1, out _1))
		{
			return false;
		}
		if (!_0024pWA(_1, _1, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024Ti(_1, _1);
		_1 = 0;
		return true;
	}

	private bool _0024oWA(BattleActorBase _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024OWA(ControllerId _1, int _1, CharacterEquipType _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (_0024PWA(battleActorBase))
		{
			_1 = 1044;
			return false;
		}
		battleActorBase._0024ui(_1);
		_1 = 0;
		return true;
	}

	public bool _0024pWA(ControllerId _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024nUC(_1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024JHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024PWA(item2) && item2._0024Ui(_1, _1))
			{
				item2._0024ui(_1);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024PWA(BattleActorBase _1)
	{
		if (!(_1 is BattleActorChar battleActorChar))
		{
			return false;
		}
		CharInstanceInfo charInstanceInfo = battleActorChar._0024mI();
		if (charInstanceInfo == null)
		{
			return false;
		}
		CharInstanceSourceFrom sourceFrom = charInstanceInfo.SourceFrom;
		if (sourceFrom != CharInstanceSourceFrom.SourceFrom_FriendAid && sourceFrom != CharInstanceSourceFrom.SourceFrom_BotGameAid)
		{
			return sourceFrom == CharInstanceSourceFrom.SourceFrom_PeakArenaPublicBox;
		}
		return true;
	}

	public bool _0024qWA(ControllerId _1, int _1, long _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (_0024PWA(battleActorBase))
		{
			_1 = 1044;
			return false;
		}
		battleActorBase._0024Vi(_1);
		_1 = 0;
		return true;
	}

	public bool _0024QWA(ControllerId _1, int _1, int _1, SoulItemInfo _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024oUC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024GFC()._0024oHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024vWA(battleActorBase, _1, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024vi(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024rWA(ControllerId _1, long _1, out int _1)
	{
		if (_0024FXC())
		{
			_1 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024nUC(_1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024JHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024PWA(item2) && item2._0024wi(_1) != null)
			{
				item2._0024Vi(_1);
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024RWA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024hWA())
		{
			_1 = 1009;
			return false;
		}
		return m_compFight._0024pZC(_1, _1, _1, out _1);
	}

	public virtual bool _0024vDd(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		return m_compFormationSetup._0024DXC(_1, _1, _1, out _1);
	}

	public bool _0024sWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024YYC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024SWA(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024zYC(_1, _1, out _1);
	}

	public bool _0024tWA(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024ZYC(_1, _1, _1, _1, out _1);
	}

	public bool _0024TWA(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024azC(_1, _1, out _1);
	}

	public bool _0024uWA(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		return m_compFight._0024bzC(_1, _1, _1, _1, out _1);
	}

	public bool _0024UWA(ControllerId _1, string _1, out int _1)
	{
		return m_compFight._0024VZC(_1, _1, out _1);
	}

	private bool _0024vWA(BattleActorBase _1, int _1, SoulItemInfo _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024VWA(IBattleEventListener _1)
	{
		m_compEventDispatcher._0024UBd(_1);
	}

	public void _0024wWA(IBattleEventListener _1)
	{
		m_compEventDispatcher._0024vBd(_1);
	}

	public void _0024WWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024Bbd(_1);
	}

	public void _0024xWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024cbd(_1);
	}

	public void _0024XWA(Action _1)
	{
		m_compEventDispatcher._0024Cbd(_1);
	}

	public void _0024yWA(Action _1)
	{
		m_compEventDispatcher._0024dbd(_1);
	}

	public void _0024YWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024Dbd(_1);
	}

	public void _0024zWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024ebd(_1);
	}

	public void _0024ZWA(Action _1)
	{
		m_compEventDispatcher._0024Ebd(_1);
	}

	public void _0024axA(Action _1)
	{
		m_compEventDispatcher._0024fbd(_1);
	}

	public void _0024AxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024Fbd(_1);
	}

	public void _0024bxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024gbd(_1);
	}

	public void _0024BxA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compEventDispatcher._0024Gbd(_1);
	}

	public void _0024cxA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compEventDispatcher._0024hbd(_1);
	}

	public void _0024CxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024Hbd(_1);
	}

	public void _0024dxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024ibd(_1);
	}

	public void _0024DxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024EBd(_1);
	}

	public void _0024exA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024fBd(_1);
	}

	public void _0024ExA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024GBd(_1);
	}

	public void _0024fxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024HBd(_1);
	}

	public void _0024FxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024hBd(_1);
	}

	public void _0024gxA(Action<BattleTeamBase> _1)
	{
		m_compEventDispatcher._0024IBd(_1);
	}

	public void _0024GxA(Action<BattleTeamBase> _1)
	{
		m_compEventDispatcher._0024jBd(_1);
	}

	public void _0024hxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024JBd(_1);
	}

	public void _0024HxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024kBd(_1);
	}

	public void _0024ixA(Action _1)
	{
		m_compEventDispatcher._0024KBd(_1);
	}

	public void _0024IxA(Action _1)
	{
		m_compEventDispatcher._0024lBd(_1);
	}

	public void _0024jxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024LBd(_1);
	}

	public void _0024JxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024mBd(_1);
	}

	public void _0024kxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024MBd(_1);
	}

	public void _0024KxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024nBd(_1);
	}

	public void _0024lxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024NBd(_1);
	}

	public void _0024LxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024oBd(_1);
	}

	public void _0024mxA(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		m_compEventDispatcher._0024OBd(_1);
	}

	public void _0024MxA(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		m_compEventDispatcher._0024pBd(_1);
	}

	public void _0024nxA(Action<BattleTeamBase, bool> _1)
	{
		m_compEventDispatcher._0024PBd(_1);
	}

	public void _0024NxA(Action<BattleTeamBase, bool> _1)
	{
		m_compEventDispatcher._0024qBd(_1);
	}

	public void _0024oxA(Action<BattleRecord, bool> _1)
	{
		m_compEventDispatcher._0024QBd(_1);
	}

	public void _0024OxA(Action<BattleRecord, bool> _1)
	{
		m_compEventDispatcher._0024rBd(_1);
	}

	public void _0024pxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024RBd(_1);
	}

	public void _0024PxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024sBd(_1);
	}

	public void _0024qxA(Action<BattleActorBase, List<ActionProcess>> _1)
	{
		m_compEventDispatcher._0024SBd(_1);
	}

	public void _0024QxA(Action<BattleActorBase, List<ActionProcess>> _1)
	{
		m_compEventDispatcher._0024tBd(_1);
	}

	public void _0024rxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024Mbd(_1);
	}

	public void _0024RxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024nbd(_1);
	}

	public void _0024sxA(Action<TeamQuitVoteInfo> _1)
	{
		m_compEventDispatcher._0024Qbd(_1);
	}

	public void _0024SxA(Action<TeamQuitVoteInfo> _1)
	{
		m_compEventDispatcher._0024rbd(_1);
	}

	public void _0024txA(Action<ControllerId, GiveUpType> _1)
	{
		m_compEventDispatcher._0024Rbd(_1);
	}

	public void _0024TxA(Action<ControllerId, GiveUpType> _1)
	{
		m_compEventDispatcher._0024sbd(_1);
	}

	public void _0024uxA(Action _1)
	{
		m_compEventDispatcher._0024Sbd(_1);
	}

	public void _0024UxA(Action _1)
	{
		m_compEventDispatcher._0024tbd(_1);
	}

	public void _0024vxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024Tbd(_1);
	}

	public void _0024VxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024ubd(_1);
	}

	public void _0024wxA(Action _1)
	{
		m_compEventDispatcher._0024Ubd(_1);
	}

	public void _0024WxA(Action _1)
	{
		m_compEventDispatcher._0024vbd(_1);
	}

	public void _0024xxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024Vbd(_1);
	}

	public void _0024XxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024wbd(_1);
	}

	public void _0024yxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024Wbd(_1);
	}

	public void _0024YxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024xbd(_1);
	}

	public void _0024zxA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024Xbd(_1);
	}

	public void _0024ZxA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024ybd(_1);
	}

	public void _0024aXA(Action<long, uint> _1)
	{
		m_compEventDispatcher._0024Ybd(_1);
	}

	public void _0024AXA(Action<long, uint> _1)
	{
		m_compEventDispatcher._0024zbd(_1);
	}

	public void _0024bXA(Action<ControllerId, long> _1)
	{
		m_compEventDispatcher._0024Zbd(_1);
	}

	public void _0024BXA(Action<ControllerId, long> _1)
	{
		m_compEventDispatcher._0024aBd(_1);
	}

	public void _0024cXA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024ABd(_1);
	}

	public void _0024CXA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024bBd(_1);
	}

	public void _0024dXA(Action _1)
	{
		m_compEventDispatcher._0024BBd(_1);
	}

	public void _0024DXA(Action _1)
	{
		m_compEventDispatcher._0024cBd(_1);
	}

	public void _0024eXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024CBd(_1);
	}

	public void _0024EXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024dBd(_1);
	}

	public bool _0024fXA(int _1, int _1, int _1 = 0)
	{
		return m_compChoose._0024fFd(_1, _1, _1);
	}

	public bool _0024FXA(ControllerId _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual bool _0024VDd(ControllerId _1, GiveUpType _1, out int _1)
	{
		return m_compFight._0024SyC(_1, _1, out _1);
	}

	public bool _0024gXA()
	{
		return m_compChoose._0024gFd();
	}

	public IEnumerable<int> _0024GXA()
	{
		return m_compAchievement._0024hcd();
	}

	public IEnumerable<int> _0024hXA()
	{
		return m_compTreasureBox._0024MGd();
	}

	public IEnumerable<int> _0024HXA()
	{
		return m_compTreasureBox._0024nGd();
	}

	public IEnumerable<int> _0024iXA()
	{
		return m_compTreasureBox._0024NGd();
	}

	public bool _0024IXA()
	{
		return m_compReferee._0024lad();
	}

	public BattleTeamType? _0024jXA()
	{
		return m_compReferee._0024Lad();
	}

	public virtual void _0024wDd(bool _1)
	{
		throw new NotImplementedException();
	}

	public void _0024LDC(int _1, bool _1)
	{
		m_compBasicCtx._0024LDC(_1, _1);
	}

	public bool _0024mDC(int _1)
	{
		return m_compBasicCtx._0024mDC(_1);
	}

	public virtual void _0024WDd(int _1, int _1, int _1, int _1, int _1)
	{
		if (m_compFight._0024cZC(_1, (_1 > 0) ? _1 : m_compBasicCtx._0024dDC().DefaultNpcLevel, 0, _1, 0, _1, _1, null, out var _2, out var _))
		{
			m_compProcessQueue._0024mab(null, _2);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
			m_compFight._0024XzC();
			m_compFight._0024zzC();
		}
	}

	public void _0024JXA(int _1, int _1, int _1, int _1 = 1, int _1 = -1)
	{
		if (m_compFight._0024DZC(_1, 0, 10000, 7, _1, _1, _1, _1, out var _2, out var _, null))
		{
			m_compFight._0024XzC();
			m_compFight._0024zzC();
			m_compProcessQueue._0024mab(null, _2, 0, 0, null, 0);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
	}

	public void _0024kXA(int _1, int _1, int _1, int _1 = 1, int _1 = -1)
	{
		if (m_compFight._0024eZC(_1, 7, _1, _1, _1, _1, out var _2, out var _, null))
		{
			m_compProcessQueue._0024mab(null, _2, 0, 0, null, 0);
			m_compProcessQueue._0024Cab();
			m_compProcessQueue._0024WDC();
		}
	}

	public void _0024KXA(int _1, int _1, int _1, int _1, int _1, BattleActorChar _1)
	{
		BattleGrid battleGrid = m_compMap._0024aeC(_1, _1);
		if (battleGrid == null)
		{
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024JH();
		if (battleActorChar == null)
		{
			battleActorChar = battleGrid._0024oH();
			if (battleActorChar == null)
			{
				return;
			}
		}
		if (_1 == null)
		{
			_1 = battleActorChar;
		}
		battleActorChar._0024EGC(_1, _1, _1, BufSrcType.None, _1, null, null, null);
		m_compProcessQueue._0024Cab();
		m_compProcessQueue._0024WDC();
	}

	private void _0024xDd(Action _1)
	{
		throw new NotImplementedException();
	}

	void IBattleActorEnv._0024REd(Action _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xDd
		this._0024xDd(_1);
	}

	private int _0024XDd()
	{
		return m_compMap._0024ZDC();
	}

	int IBattleActorEnv._0024sEd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XDd
		return this._0024XDd();
	}

	private BattleGrid _0024yDd(Grid2D _1)
	{
		return m_compMap._0024AeC(_1);
	}

	BattleGrid IBattleActorEnv._0024tEd(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yDd
		return this._0024yDd(_1);
	}

	private void _0024YDd(Action<BattleGrid> _1)
	{
		m_compMap._0024eeC(_1);
	}

	void IBattleActorEnv._0024TEd(Action<BattleGrid> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YDd
		this._0024YDd(_1);
	}

	public void _0024zDd()
	{
		m_compActorContainer4Actor._0024evC();
	}

	private void _0024ZDd(FightCmd _1)
	{
		m_compRecord._0024yAd(_1);
	}

	void IBattleActorEnv._0024Cfd(FightCmd _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZDd
		this._0024ZDd(_1);
	}

	private bool _0024aed(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1, bool _1)
	{
		return m_compFight._0024cZC(_1, (_1 > 0) ? _1 : m_compBasicCtx._0024dDC().DefaultNpcLevel, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1);
	}

	bool IBattleActorEnv._0024dfd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aed
		return this._0024aed(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1);
	}

	private bool _0024Aed(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1, Dictionary<PropertiesId, Fix64> _1, bool _1)
	{
		return m_compFight._0024CZC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024Dfd(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1, Dictionary<PropertiesId, Fix64> _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Aed
		return this._0024Aed(_1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	public void _0024bed(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024dvC(_1);
	}

	private bool _0024Bed(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		return m_compFight._0024eZC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1);
	}

	bool IBattleActorEnv._0024Efd(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bed
		return this._0024Bed(_1, _1, _1, _1, _1, _1, out _1, out _1, _1);
	}

	private bool _0024ced(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		return m_compActorContainer4Actor._0024dUC(_1, _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024ffd(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ced
		return this._0024ced(_1, _1, _1, _1, _1);
	}

	private bool _0024Ced(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024fZC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	bool IBattleActorEnv._0024Ffd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ced
		return this._0024Ced(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	private bool _0024ded(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024EZC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	bool IBattleActorEnv._0024gfd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ded
		return this._0024ded(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024Ded(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024FZC(_1, _1, _1, out _1, out _1);
	}

	private bool _0024eed(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1, Dictionary<PropertiesId, Fix64> _1)
	{
		return m_compFight._0024DZC(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024efd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1, Dictionary<PropertiesId, Fix64> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eed
		return this._0024eed(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	private void _0024Eed(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		m_compMap._0024geC(_1, _1);
	}

	void IBattleActorEnv._0024Gfd(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Eed
		this._0024Eed(_1, _1);
	}

	public void _0024fed(BattleActorChar _1, Grid2D _1, BattleDir? _1 = null, bool _1 = false, bool _1 = false)
	{
		m_compMap._0024heC(_1, _1, _1, _1, _1);
	}

	private void _0024Fed(IEnumerator _1)
	{
		m_compFight._0024QAd(_1);
	}

	void IBattleActorEnv._0024pfd(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Fed
		this._0024Fed(_1);
	}

	private int _0024ged(int _1)
	{
		return m_compBasicCtx._0024fDC(_1);
	}

	int IBattleActorEnv._0024Pfd(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ged
		return this._0024ged(_1);
	}

	public int _0024Ged()
	{
		return m_compBasicCtx._0024FDC();
	}

	public int _0024hed()
	{
		return m_compBasicCtx._0024HDC();
	}

	public void _0024lXA(ulong _1)
	{
		m_gameSessionId = _1;
	}

	public ulong _0024Hed()
	{
		return m_gameSessionId;
	}

	public Func<int, int> _0024ied()
	{
		return m_compBasicCtx._0024GDC();
	}

	public string _0024Ied()
	{
		return m_compBasicCtx._0024hDC();
	}

	private void _0024jed(bool _1)
	{
		m_compBasicCtx._0024IDC(_1);
	}

	void IBattleActorEnv._0024qfd(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jed
		this._0024jed(_1);
	}

	private bool _0024Jed()
	{
		return m_compBasicCtx._0024jDC();
	}

	bool IBattleActorEnv._0024Qfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Jed
		return this._0024Jed();
	}

	public void _0024YDC(ActionProcess _1)
	{
		m_compProcessQueue._0024YDC(_1);
	}

	public void _0024ked()
	{
		m_compProcessQueue._0024WDC();
	}

	public void _0024LXA()
	{
		m_compProcessQueue._0024xDC();
	}

	private void _0024Ked(BattleEvent _1)
	{
		m_compFight._0024vZC(_1);
	}

	void IBattleActorEnv._0024rfd(BattleEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ked
		this._0024Ked(_1);
	}

	public void _0024led(string _1, bool _1 = false)
	{
		BattleLogManager.Instance.WriteLog(_1);
		if (_1)
		{
			DebugUtility._0024qdb(_1);
		}
	}

	public void _0024Led(string _1)
	{
		DebugUtility._0024qdb(_1);
	}

	public List<IBufProvider> _0024med(BattleActorChar _1)
	{
		List<IBufProvider> list = null;
		List<IBufProvider> list2 = _0024Med(_1);
		if (list2.Count > 0)
		{
			list = new List<IBufProvider>();
			list.AddRange(list2);
		}
		List<IBufProvider> list3 = m_compParticularBufProvider._0024qFd(_1);
		if (list3.Count > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(list3);
		}
		IEnumerable<IBufProvider> enumerable = m_compPlayerEnv._0024RFd(_1);
		if (enumerable.Count() > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(enumerable);
		}
		List<IBufProvider> list4 = m_compCondBuf._0024kFd(_1);
		if (list4.Count > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(list4);
		}
		if (list == null)
		{
			list = EnumerableEmptyRefs.EmptyBufProvidersList;
		}
		return list;
	}

	public List<IBufProvider> _0024Med(BattleActorChar _1)
	{
		return m_compAssist._0024Tcd(_1);
	}

	public ListPool<BattleGrid> _0024ned()
	{
		return _0024Iv;
	}

	public ListPool<BattleActorChar> _0024Ned()
	{
		return _0024Jv;
	}

	public IPropertiesCalculaterPool _0024oed()
	{
		return _0024kv;
	}

	public List<int> _0024qcd(BattleCamp _1)
	{
		return m_compAssist._0024qcd(_1);
	}

	public int _0024Qcd(BattleCamp _1)
	{
		return m_compAssist._0024Qcd(_1);
	}

	public bool _0024rcd(BattleCamp _1, int _1, ControllerId _1, out int _1)
	{
		return m_compAssist._0024rcd(_1, _1, _1, out _1);
	}

	public bool _0024Rcd(ControllerId _1, int _1, out int _1)
	{
		return m_compAssist._0024Rcd(_1, _1, out _1);
	}

	public bool _0024scd(BattleCamp _1, int _1)
	{
		return m_compAssist._0024scd(_1, _1);
	}

	public bool _0024Scd(BattleCamp _1, int _1, out int _1, out List<int> _1)
	{
		return m_compAssist._0024Scd(_1, _1, out _1, out _1);
	}

	public int _0024tcd(ControllerId _1)
	{
		return m_compAssist._0024tcd(_1);
	}

	public bool _0024Oed()
	{
		return m_compTeamVote._0024Oed();
	}

	public TeamQuitVoteInfo _0024ped()
	{
		return m_compTeamVote._0024ped();
	}

	public bool _0024Ped(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024Ped(_1, out _1);
	}

	public bool _0024qed(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024qed(_1, out _1);
	}

	public bool _0024Qed(ControllerId _1, TeamVoteStatus _1, out int _1)
	{
		return m_compTeamVote._0024Qed(_1, _1, out _1);
	}

	public bool _0024red(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024red(_1, out _1);
	}

	public bool _0024Red()
	{
		return m_compTeamVote._0024Red();
	}

	public bool _0024mXA(ControllerId _1)
	{
		return m_compReferee._0024Nad(_1);
	}

	public string _0024MXA()
	{
		return m_compReferee._0024Pad();
	}

	public string _0024nXA()
	{
		return m_compReferee._0024Qad();
	}

	public virtual void _0024sed()
	{
	}

	public uint _0024NXA(ControllerId _1)
	{
		return m_compController._0024SDC(_1);
	}

	public void _0024oXA(ControllerId _1, uint _1)
	{
		m_compController._0024uDC(_1, _1);
	}

	public uint _0024OXA(ControllerId _1)
	{
		return m_compController._0024tDC(_1);
	}

	public uint _0024pXA()
	{
		return m_compController._0024TDC();
	}

	public uint _0024PXA(ControllerId _1)
	{
		return m_compController._0024UDC(_1);
	}

	public void _0024qXA(ControllerId _1, uint _1)
	{
		m_compController._0024VDC(_1, _1);
	}

	public uint _0024QXA(ControllerId _1)
	{
		return m_compController._0024vDC(_1);
	}

	public void _0024rXA(int _1)
	{
		m_compFight._0024HYC(_1);
	}

	public int _0024RXA(ControllerId _1)
	{
		return m_compFight._0024iYC(_1);
	}

	public virtual BattleType _0024MDC()
	{
		return m_compBasicCtx._0024MDC();
	}

	public int _0024nDC(GameInitParamType _1)
	{
		return m_compBasicCtx._0024nDC(_1);
	}

	public Dictionary<GameInitParamType, int> _0024NDC()
	{
		return m_compBasicCtx._0024NDC();
	}

	public virtual int _0024Sed()
	{
		return 0;
	}

	public bool _0024sXA()
	{
		return (_0024Sed() & 4) > 0;
	}

	public uint _0024SXA()
	{
		return m_playerTeamInputTimeout;
	}

	public DateTime _0024IYC()
	{
		return m_compFight._0024IYC();
	}

	public int _0024mzC()
	{
		return m_compFight._0024mzC();
	}

	public bool _0024tXA(ControllerId _1, long _1, out int _1)
	{
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compFormationSetup._0024VxC(_1, _1, out _1);
	}

	public bool _0024TXA()
	{
		return m_compFormationSetup._0024wxC();
	}

	public List<ControllerId> _0024uXA()
	{
		return m_compFormationSetup._0024WxC();
	}

	public void _0024UXA(long _1)
	{
		m_startTime = _1;
	}

	public long _0024vXA()
	{
		return m_startTime;
	}

	public virtual long _0024ted()
	{
		return m_startTime;
	}

	public string _0024VXA()
	{
		return m_compRule._0024tad();
	}

	public BattleCamp _0024wXA()
	{
		return m_compRule._0024Tad();
	}

	public void _0024WXA(BattleCamp _1)
	{
		m_compRule._0024uad(_1);
	}

	public bool _0024xXA()
	{
		return m_compBanPick != null;
	}

	public virtual void _0024Ted(string _1, List<CharInstanceInfo> _1)
	{
	}

	public void _0024XXA(string _1)
	{
		_0024Kv.Add(_1);
		_ = BattleStaticVar.isSkippingBattlePerformance;
	}

	public void _0024yXA()
	{
		_0024Kv.Clear();
	}

	public IEnumerable<string> _0024YXA()
	{
		foreach (string item in _0024Kv)
		{
			yield return item;
		}
	}

	public abstract bool _0024Zcd();

	public void _0024zXA(int _1, int _1)
	{
		m_compReplay._0024Ecd(_1, _1);
	}

	public int _0024ZXA()
	{
		return m_compReplay._0024fcd();
	}

	public int _0024ayA()
	{
		return m_compReplay._0024Fcd();
	}

	public int _0024AyA()
	{
		return m_compReplay._0024gcd();
	}

	public void _0024byA(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public int _0024ByA(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024BxC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024BxC(_1, _1, _1, out _1);
	}

	public bool _0024cxC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024cxC(_1, _1, _1, _1, out _1, ref _1);
	}

	public bool _0024CxC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		if (m_compBanPick == null)
		{
			_1 = ControllerId.ControllerId_None;
			_1 = 0;
			_1 = new List<int>();
			_1 = new List<CharInstanceInfo>();
			return false;
		}
		return m_compBanPick._0024CxC(out _1, out _1, out _1, out _1);
	}

	public int _0024dxC()
	{
		if (m_compBanPick == null)
		{
			return -1;
		}
		return m_compBanPick._0024dxC();
	}

	public IEnumerable<BanPickInfo> _0024DxC(string _1)
	{
		if (m_compBanPick == null)
		{
			yield break;
		}
		foreach (BanPickInfo item in m_compBanPick._0024DxC(_1))
		{
			yield return item;
		}
	}

	public bool _0024exC(ControllerId _1, bool _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 1080;
			return false;
		}
		return m_compBanPick._0024exC(_1, _1, out _1);
	}

	public bool _0024ExC(ControllerId _1, bool _1, long _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 1080;
			return false;
		}
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024ExC(_1, _1, _1, out _1);
	}

	public bool _0024fxC(ControllerId _1, List<int> _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024fxC(_1, _1, out _1);
	}

	public bool _0024FxC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024wwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024FxC(_1, _1, _1, out _1);
	}

	public string _0024gxC()
	{
		if (m_compBanPick == null)
		{
			return string.Empty;
		}
		return m_compBanPick._0024gxC();
	}

	public bool _0024GxC()
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024GxC();
	}

	public int _0024hxC(ControllerId _1)
	{
		if (m_compBanPick == null)
		{
			return 0;
		}
		return m_compBanPick._0024hxC(_1);
	}

	public bool _0024HxC(ControllerId _1)
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024HxC(_1);
	}

	public Dictionary<int, int> _0024ued()
	{
		return m_actorId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024Ued()
	{
		return m_charId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024ved()
	{
		return m_actorId2HpRemainValue;
	}

	public Dictionary<int, int> _0024cyA()
	{
		return m_charId2HpRemainValue;
	}

	public int _0024Ved()
	{
		return m_compReferee._0024Jad();
	}

	public int _0024wed(string _1)
	{
		return m_compStat._0024wed(_1);
	}

	public int _0024Wed(string _1)
	{
		return m_compStat._0024Wed(_1);
	}

	public IEnumerable<BattleActorChar> _0024xed()
	{
		return m_compStat._0024xed();
	}

	public void _0024KDC(bool _1)
	{
		m_compBasicCtx._0024KDC(_1);
	}

	public virtual IEnumerable<CardRecord> _0024eVC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<CardRecord> _0024EVC(int _1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<SouShenCardStat> _0024fVC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardStatList;
	}

	public virtual bool _0024FVC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual void _0024gVC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024GVC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024hVC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024Xed(ControllerId _1, int _1)
	{
	}

	public virtual int _0024HVC(ControllerId _1, BattleSouShenCard _1)
	{
		return (int)(long)_1._0024VLA();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024iVC(ControllerId _1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024IVC(ControllerId _1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<int> _0024jVC(ControllerId _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual List<int> _0024JVC(ControllerId _1, BattleSouShenCard _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual IEnumerable<XiyouRelicInfo> _0024kVC()
	{
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	public virtual List<BattleSouShenCard> _0024aVC(ControllerId _1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardList;
	}

	public virtual BattleSouShenCard _0024AVC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual BattleSouShenCard _0024bVC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual BattleActorBase _0024BVC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual int _0024cVC(ControllerId _1)
	{
		return 0;
	}

	public virtual int _0024CVC(ControllerId _1)
	{
		return 0;
	}

	public virtual int _0024dVC(ControllerId _1)
	{
		return 0;
	}

	public virtual void _0024DVC(ControllerId _1, int _1)
	{
	}

	public IEnumerable<int> _0024yed(string _1, BufSrcType _1)
	{
		return m_compPlayerEnv._0024yed(_1, _1);
	}

	public ListPool<BattleActorBase> _0024nuC()
	{
		return _0024jv;
	}

	public void _0024Yed(out List<int> _1)
	{
		m_compStore._0024Yed(out _1);
	}

	public int _0024zed(int _1)
	{
		return m_compStore._0024zed(_1);
	}

	public bool _0024Zed(int _1)
	{
		return m_compStore._0024Zed(_1);
	}

	public int _0024aEd()
	{
		return m_compMoralPoint._0024aEd();
	}

	public int _0024AEd()
	{
		return m_compMoralPoint._0024AEd();
	}

	public int _0024bEd()
	{
		return m_compMoralPoint._0024bEd();
	}

	public void _0024BEd(int _1)
	{
		m_compMoralPoint._0024BEd(_1);
	}

	public void _0024cEd(int _1)
	{
		m_compMoralPoint._0024cEd(_1);
	}

	public void _0024CEd(int _1, bool _1)
	{
		m_compMoralPoint._0024PFd(_1, _1);
	}

	public bool _0024dEd()
	{
		return m_compMoralPoint._0024dEd();
	}

	public int _0024DEd()
	{
		return m_compMoralPoint._0024DEd();
	}

	public virtual int _0024eEd()
	{
		return 0;
	}

	public virtual int _0024EEd()
	{
		return 0;
	}

	public virtual int _0024fEd()
	{
		return 0;
	}

	public virtual int _0024FEd()
	{
		return 0;
	}

	public virtual void _0024gEd(bool _1)
	{
	}

	public virtual int _0024GEd(CTriditionalStyleBufType _1)
	{
		return 0;
	}

	public virtual int _0024hEd()
	{
		return 0;
	}

	public virtual List<ConfigDataCTriditionalStyleBufInfo> _0024HEd()
	{
		return null;
	}

	private void _0024iEd()
	{
		_0024mv = true;
	}

	void IBattleActorEnv._0024Ufd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iEd
		this._0024iEd();
	}

	private bool _0024IEd()
	{
		return _0024mv;
	}

	bool IBattleActorEnv._0024vfd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IEd
		return this._0024IEd();
	}

	private int _0024jEd(string _1, PlayerEnvExtType _1)
	{
		return m_compPlayerEnv._0024TFd(_1, _1);
	}

	int IBattleActorEnv._0024Vfd(string _1, PlayerEnvExtType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jEd
		return this._0024jEd(_1, _1);
	}

	private void _0024JEd(int _1, int _1, int _1, int _1)
	{
		m_compStat._0024wgd(_1, _1, _1);
		m_compStat._0024xgd(_1, _1, _1);
	}

	void IBattleActorEnv._0024wfd(int _1, int _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JEd
		this._0024JEd(_1, _1, _1, _1);
	}

	public bool _0024CyA()
	{
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_0024MDC());
	}

	public List<ActorSkillBase> _0024dyA(ControllerId _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer4Actor._0024lUC(_1);
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024ViA();
		}
		return EnumerableEmptyRefs.EmptySkills;
	}
}
