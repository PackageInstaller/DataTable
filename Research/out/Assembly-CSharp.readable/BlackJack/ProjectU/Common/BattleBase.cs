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

	private int? _0024sv;

	[CompilerGenerated]
	private Action _0024Sv;

	private readonly List<BattleActorChar> _0024tv = new List<BattleActorChar>(50);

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

	private BattleTrace _0024Tv;

	private readonly ListPool<BattleGrid> _0024uv = new ListPool<BattleGrid>();

	private readonly ListPool<BattleActorBase> _0024Uv = new ListPool<BattleActorBase>();

	private readonly ListPool<BattleActorChar> _0024vv = new ListPool<BattleActorChar>();

	private readonly IPropertiesCalculaterPool _0024Vv;

	public List<int> m_attackCampInitBattleAssist = new List<int>();

	public List<int> m_defendCampInitBattleAssist = new List<int>();

	protected uint m_formationConfirmTimeout;

	protected uint m_playerTeamInputTimeout;

	protected long m_startTime;

	private readonly List<string> _0024wv = new List<string>();

	protected uint m_teamVoteTimeout;

	protected uint m_teamVoteCD;

	private int _0024Wv;

	private readonly List<TriggerGridObjectsOnStayContext> _0024xv = new List<TriggerGridObjectsOnStayContext>();

	private bool _0024Xv;

	public event Action EventBigBloodBossChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Sv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Sv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Sv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Sv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleBase(IPropertiesCalculaterPool p1 = null)
	{
		if (p1 == null)
		{
			_0024Vv = new PropertiesCalculater.PropertiesCalculaterPoolNoCache();
		}
		else
		{
			_0024Vv = p1;
		}
	}

	public bool _0024CDd(BattleInitInfo p1)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("initInfo");
		}
		if (p1.m_playerInitFormations == null)
		{
			throw new ArgumentNullException("playerInitFormations");
		}
		m_battleType = p1.m_battleType;
		m_completedAchievementIds = p1.m_completedAchievementIds;
		m_gainedTreasureBoxIds = p1.m_gainedTreasureBoxIds;
		m_battleSceneInfo = p1.m_battleSceneInfo;
		m_playerTeamInitFormations = p1.m_playerInitFormations;
		m_timeOutTolerance = 0u;
		m_beginInfo = p1.m_beginInfo;
		m_skipPreCutScene = p1.m_skipPreCutScene;
		m_skipPostCutScene = p1.m_skipPostCutScene;
		m_attackCampInitBattleAssist.AddRange(p1.m_attackCampBattleAssist);
		m_defendCampInitBattleAssist.AddRange(p1.m_defendCampBattleAssist);
		m_formationConfirmTimeout = p1.m_formationConfirmTimeOut;
		m_playerTeamInputTimeout = p1.m_playerTeamInputTimeOut;
		m_attackCampParticularBufInfos = p1.m_attackCampParticularBufInfos;
		m_defendCampParticularBufInfos = p1.m_defendCampParticularBufInfos;
		m_playerEnvironmentInfos = p1.m_playerEnvironmentInfos;
		m_eventTriggerIds = p1.m_eventTriggerIds;
		m_teamVoteTimeout = p1.m_teamVoteTimeout;
		m_teamVoteCD = p1.m_teamVoteCD;
		m_ctxParams = p1.m_ctxParams;
		m_actorId2HpRemainPercent = new Dictionary<int, int>(p1.m_actorId2HpRemainPercent);
		m_charId2HpRemainPercent = new Dictionary<int, int>(p1.m_charId2HpRemainPercent);
		m_actorId2HpRemainValue = new Dictionary<int, int>(p1.m_actorId2HpRemainValue);
		m_charId2HpRemainValue = new Dictionary<int, int>(p1.m_charId2HpRemainValue);
		if (!_0024dDd(p1))
		{
			return false;
		}
		return _0024eDd();
	}

	protected virtual bool _0024dDd(BattleInitInfo p1)
	{
		m_compAgent = new BattleCompAgent(this);
		m_compList.Add(m_compAgent);
		m_compBasicCtx = _0024zdd(p1);
		m_compController = _0024mDd();
		m_compProcessQueue = new BattleCompProcessQueue(this);
		m_compMap = _0024iWA();
		m_compActorContainer4Actor = _0024LDd();
		m_compFormationSetup = _0024Zdd();
		m_compCutscene = _0024IWA();
		m_compEventTrigger = _0024jWA();
		m_compEventPipe = _0024MDd();
		m_compFight = _0024aDd();
		m_compRule = _0024bDd();
		m_compReferee = _0024nDd();
		m_compRecord = _0024JWA();
		m_compSceneActionHandler = _0024NDd();
		m_compEventDispatcher = _0024oDd();
		m_compChoose = _0024ODd();
		m_compAchievement = _0024pDd();
		m_compStat = _0024KWA();
		m_compTreasureBox = _0024kWA();
		m_compAssist = _0024lWA();
		m_compParticularBufProvider = _0024PDd();
		m_compPlayerEnv = _0024qDd();
		m_compTeamVote = _0024LWA();
		m_compCondBuf = _0024mWA();
		m_compBanPick = _0024QDd(p1);
		m_compHpInherit = _0024MWA();
		m_compFaBao = _0024ADd();
		m_compStore = _0024nWA();
		m_compMoralPoint = _0024NWA();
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
		_0024DDd();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (comp != null && !comp._0024WeC())
			{
				DebugUtility._0024WDb("BattleComp Init Fail " + comp.GetType());
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024DDd()
	{
	}

	protected virtual bool _0024eDd()
	{
		_0024EDd();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (!comp._0024IVC())
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024EDd()
	{
	}

	public virtual bool _0024fDd(BattleRecord p1, bool p2, bool p3)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("replayRecord");
		}
		m_compReplay = new BattleCompReplay(this, p1, p2, p3);
		m_compList.Add(m_compReplay);
		return true;
	}

	public bool _0024hWA(BattleRecord p1, bool p2 = false, bool p3 = true, bool p4 = true, bool p5 = false)
	{
		if (p1 == null)
		{
			throw new ArgumentNullException("rebuildRecord");
		}
		m_compRebuild = _0024lDd(p1, p2, p3, p4, p5);
		m_compList.Add(m_compRebuild);
		return true;
	}

	public virtual bool _0024FDd(bool p1)
	{
		m_compViewSim4Server = new BattleCompViewSim4Server(this);
		if (!m_compViewSim4Server._0024Hdd(p1))
		{
			return false;
		}
		m_compList.Add(m_compViewSim4Server);
		return true;
	}

	public void _0024gDd()
	{
		m_started = true;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024xeC();
		}
	}

	protected virtual bool _0024GDd()
	{
		return m_compBasicCtx._0024WeC();
	}

	protected virtual bool _0024hDd()
	{
		return m_compFormationSetup._0024WeC();
	}

	public void _0024HDd(uint p1)
	{
		if (!m_started)
		{
			return;
		}
		m_battleDuration += p1;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024XeC(p1);
		}
	}

	public virtual BattleResultStatInfo _0024iDd()
	{
		BattleResultStatInfo battleResultStatInfo = new BattleResultStatInfo();
		battleResultStatInfo.m_completedAchievementIds.AddRange(m_compAchievement._0024idd());
		battleResultStatInfo.m_gainedTreasureBoxIds.AddRange(m_compTreasureBox._0024pHd());
		battleResultStatInfo.m_grade = m_compFight._0024kad();
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024VyC())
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
		battleResultStatInfo.m_attackerKillEnemyList.AddRange(m_compStat._0024aHd());
		battleResultStatInfo.m_userId2BattleStatistics = m_compStat._0024bHd();
		battleResultStatInfo.m_npcCharId2BattleStatistics = m_compStat._0024BHd();
		battleResultStatInfo.m_deadAttackerCharIds.AddRange(m_compStat._0024Uhd(ControllerId.ControllerId_AttackPlayer0));
		battleResultStatInfo.m_actionCount = BattleResultStatInfo._0024qfb(_0024HWA(), BattleTeamType.TeamA);
		battleResultStatInfo.m_battleTurnCount = m_compFight._0024jad() + 1;
		battleResultStatInfo.m_battleSceneId = m_battleSceneInfo.ID;
		battleResultStatInfo.m_actorHpRemainWhenBattleEndInfos.AddRange(m_compStat._0024IHd());
		battleResultStatInfo.m_statWithCondInfos = m_compStat._0024jHd();
		battleResultStatInfo.m_sixXuanXuMaxBattleRate = m_compStat._0024CHd();
		foreach (BattleTeamBase item3 in m_compActorContainer4Actor._0024kVC())
		{
			if (!(item3 is BattleTeamPlayer battleTeamPlayer))
			{
				continue;
			}
			string key = battleTeamPlayer._0024uIA();
			ControllerId controllerId = battleTeamPlayer._0024CiA();
			BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024EVC(controllerId);
			if (battleActorSouShenMonsterRefiner == null)
			{
				continue;
			}
			PlayerSouShenCardStatistics playerSouShenCardStatistics = new PlayerSouShenCardStatistics();
			playerSouShenCardStatistics.RemainLibCardCount = _0024CWC(controllerId);
			playerSouShenCardStatistics.MonsterRefinerId = battleActorSouShenMonsterRefiner._0024mHA();
			playerSouShenCardStatistics.MonsterRefinerCharId = battleActorSouShenMonsterRefiner._0024IJC();
			playerSouShenCardStatistics.MonsterRefinerHpPercent = battleActorSouShenMonsterRefiner.GetHpPercent();
			playerSouShenCardStatistics.SkillId2Damage = m_compStat._0024eHd(controllerId);
			foreach (SouShenCardStat item4 in _0024FWC())
			{
				if (item4.ControllerId == controllerId)
				{
					playerSouShenCardStatistics.CardStats.Add(item4);
				}
			}
			foreach (KeyValuePair<int, int> item5 in battleTeamPlayer._0024iIA())
			{
				playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap.set_Item(item5.Key, item5.Value);
			}
			BattleCamp p = battleTeamPlayer._0024ciA();
			CampBattleStatistics campBattleStatistics = m_compStat._0024HHd((int)p);
			if (campBattleStatistics != null)
			{
				playerSouShenCardStatistics.MaxSummonActorExistCount = campBattleStatistics.MaxSummonActorExistCount;
				playerSouShenCardStatistics.PlaceFacilityCount = Enumerable.Count(campBattleStatistics.PlacedFacilityActorIdSet);
				foreach (KeyValuePair<int, int> item6 in campBattleStatistics.GuardAttackTriggerTimesPerTurn)
				{
					playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = Math.Max(item6.Value, playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn);
				}
				playerSouShenCardStatistics.CoDefendTriggerTimes = campBattleStatistics.GuardTriggerTimes;
				playerSouShenCardStatistics.MonsterRefinerSpellUseCount = battleActorSouShenMonsterRefiner._0024OHA();
				playerSouShenCardStatistics.MillingCardCount = campBattleStatistics.MillingCardCount;
			}
			BattleActorDeadInfo battleActorDeadInfo = m_compStat._0024hHd(battleActorSouShenMonsterRefiner._0024IJC());
			if (battleActorDeadInfo != null && battleActorDeadInfo.m_killSourceInfo != null)
			{
				playerSouShenCardStatistics.MonsterRefinerKillSourceInfo = battleActorDeadInfo.m_killSourceInfo;
			}
			foreach (BattleActorOnHitInfo item7 in m_compStat._0024JHd())
			{
				DamageInfo damageInfo = item7.m_damageInfo;
				if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024cGC()._0024CiA() == controllerId && damageInfo.m_damgeType == DamageInfo.DamageType.Absolute)
				{
					playerSouShenCardStatistics.TotalAbsoluteDamage += (ulong)damageInfo.m_damage;
				}
			}
			foreach (BattleActorOnHealInfo item8 in m_compStat._0024kHd())
			{
				HealInfo healInfo = item8.m_healInfo;
				if (healInfo.m_srcActor != null && healInfo.m_srcActor._0024cGC()._0024CiA() == controllerId)
				{
					playerSouShenCardStatistics.TotalHeal += (ulong)healInfo.m_heal;
				}
			}
			battleResultStatInfo.m_souShenCardStat.set_Item(key, playerSouShenCardStatistics);
		}
		foreach (BattleActorChar item9 in m_compActorContainer4Actor._0024QVC())
		{
			battleResultStatInfo.m_actorSnapshotInfos.Add(item9._0024lGC());
		}
		return battleResultStatInfo;
	}

	public BattleTrace _0024IDd()
	{
		return _0024Tv;
	}

	public void _0024jDd()
	{
		_0024Tv = new BattleTrace();
	}

	public string _0024JDd()
	{
		return m_compFight._0024cAd();
	}

	public BattleRecord _0024HWA()
	{
		return m_compRecord._0024YBd();
	}

	public virtual bool _0024kDd()
	{
		return false;
	}

	public bool _0024KDd()
	{
		return m_started;
	}

	public uint _0024cDd()
	{
		return m_battleDuration;
	}

	protected virtual BattleCompRebuild _0024lDd(BattleRecord p1, bool p2, bool p3, bool p4, bool p5 = false)
	{
		return new BattleCompRebuild(this, p1, p2, p3, p4, p5);
	}

	protected virtual BattleCompBasicCtx _0024zdd(BattleInitInfo p1)
	{
		return new BattleCompBasicCtx(this, m_battleSceneInfo, m_beginInfo, m_timeOutTolerance, m_ctxParams, p1.m_battleParamExts, m_skipPreCutScene, m_skipPostCutScene, m_battleType);
	}

	protected BattleCompMap _0024iWA()
	{
		return new BattleCompMap(this);
	}

	protected virtual BattleCompActorContainer _0024LDd()
	{
		return new BattleCompActorContainer(this);
	}

	protected virtual BattleCompController _0024mDd()
	{
		return new BattleCompController(this);
	}

	protected abstract BattleCompFormationSetupBase _0024Zdd();

	protected BattleCompCutscene _0024IWA()
	{
		return new BattleCompCutscene(this);
	}

	protected BattleCompEventTrigger _0024jWA()
	{
		return new BattleCompEventTrigger(this, m_eventTriggerIds);
	}

	protected virtual BattleCompEventPipe _0024MDd()
	{
		return new BattleCompEventPipe(this);
	}

	protected abstract BattleCompFightBase _0024aDd();

	protected virtual BattleCompRuleBase _0024bDd()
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

	protected virtual BattleCompReferee _0024nDd()
	{
		return new BattleCompReferee(this);
	}

	protected BattleCompRecord _0024JWA()
	{
		return new BattleCompRecord(this);
	}

	protected virtual BattleCompSceneActionHandler _0024NDd()
	{
		return new BattleCompSceneActionHandler(this);
	}

	protected virtual BattleCompEventDispatcher _0024oDd()
	{
		return new BattleCompEventDispatcher(this);
	}

	protected virtual BattleCompChoose _0024ODd()
	{
		return new BattleCompChoose(this);
	}

	protected virtual BattleCompAchievement _0024pDd()
	{
		return new BattleCompAchievement(this, m_completedAchievementIds);
	}

	protected BattleCompTreasureBox _0024kWA()
	{
		return new BattleCompTreasureBox(this, m_gainedTreasureBoxIds);
	}

	protected BattleCompStat _0024KWA()
	{
		return new BattleCompStat(this);
	}

	protected BattleCompAssist _0024lWA()
	{
		return new BattleCompAssist(this, m_attackCampInitBattleAssist, m_defendCampInitBattleAssist);
	}

	protected virtual BattleCompParticularBufProvider _0024PDd()
	{
		return new BattleCompParticularBufProvider(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
	}

	protected virtual BattleCompPlayerEnv _0024qDd()
	{
		return new BattleCompPlayerEnv(this, m_playerEnvironmentInfos);
	}

	protected BattleCompTeamVote _0024LWA()
	{
		return new BattleCompTeamVote(this, m_teamVoteTimeout, m_teamVoteCD, this);
	}

	protected BattleCompCondBuf _0024mWA()
	{
		return new BattleCompCondBuf(this);
	}

	protected virtual IBattleCompBanPick _0024QDd(BattleInitInfo p1)
	{
		return null;
	}

	protected BattleCompHpInherit _0024MWA()
	{
		return new BattleCompHpInherit(this, m_actorId2HpRemainPercent, m_charId2HpRemainPercent, m_actorId2HpRemainValue, m_charId2HpRemainValue);
	}

	protected virtual IBattleCompFaBao _0024ADd()
	{
		return new BattleCompFaBao(this);
	}

	protected IBattleCompStore _0024nWA()
	{
		int p = _0024CEd();
		ConfigDataBattleSceneStoreInfo configDataBattleSceneStoreInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneStoreInfo(p);
		if (configDataBattleSceneStoreInfo == null || configDataBattleSceneStoreInfo.StoreId == 0)
		{
			return new BattleCompStoreFake(this);
		}
		return new BattleCompStore(this, configDataBattleSceneStoreInfo.StoreId);
	}

	protected IBattleCompMoralePoint _0024NWA()
	{
		int p = _0024CEd();
		ConfigDataBattleSceneMoraleInfo moraleInitConfig = ConfigDataLoader.Instance.GetMoraleInitConfig(p);
		if (moraleInitConfig == null)
		{
			return new BattleCompMoralePointFake(this);
		}
		return new BattleCompMoralePoint(this, moraleInitConfig);
	}

	public IBattleCompBasicCtx _0024rDd()
	{
		return m_compBasicCtx;
	}

	public IBattleCompController _0024RDd()
	{
		return m_compController;
	}

	public IBattleCompProcessQueue _0024sDd()
	{
		return m_compProcessQueue;
	}

	public IBattleCompMap _0024SDd()
	{
		return m_compMap;
	}

	public IBattleCompActorContainer _0024tDd()
	{
		return m_compActorContainer4Actor;
	}

	public IBattleCompFormationSetupBase _0024TDd()
	{
		return m_compFormationSetup;
	}

	public IBattleCompCutscene _0024uDd()
	{
		return m_compCutscene;
	}

	public IBattleCompEventTrigger _0024UDd()
	{
		return m_compEventTrigger;
	}

	public IBattleCompEventPipe _0024vDd()
	{
		return m_compEventPipe;
	}

	public IBattleCompFightBase _0024VDd()
	{
		return m_compFight;
	}

	public IBattleCompRule _0024wDd()
	{
		return m_compRule;
	}

	public IBattleCompReferee _0024WDd()
	{
		return m_compReferee;
	}

	public IBattleCompRecord _0024xDd()
	{
		return m_compRecord;
	}

	public IBattleCompSceneActionHandler _0024XDd()
	{
		return m_compSceneActionHandler;
	}

	public IBattleCompEventDispatcher _0024yDd()
	{
		return m_compEventDispatcher;
	}

	public IBattleCompReplay _0024YDd()
	{
		return m_compReplay;
	}

	public IBattleCompRebuild _0024zDd()
	{
		return m_compRebuild;
	}

	public void _0024ZDd()
	{
		m_compRebuild = null;
	}

	public IBattleCompChoose _0024aed()
	{
		return m_compChoose;
	}

	public IBattleCompAchievement _0024Aed()
	{
		return m_compAchievement;
	}

	public IBattleCompTreasureBox _0024bed()
	{
		return m_compTreasureBox;
	}

	public IBattleCompStat _0024Bed()
	{
		return m_compStat;
	}

	public IBattleCompAssist _0024ced()
	{
		return m_compAssist;
	}

	public IBattleCompTeamVote _0024Ced()
	{
		return m_compTeamVote;
	}

	public IBattleCompBanPick _0024ded()
	{
		return m_compBanPick;
	}

	public virtual IBattleCompSouShenCardGroup _0024Ded()
	{
		return null;
	}

	public virtual IBattleCompSouShenBattleEventPipe _0024eed()
	{
		return null;
	}

	public IBattleCompHpInherit _0024Eed()
	{
		return m_compHpInherit;
	}

	public IBattleCompFaBao _0024fed()
	{
		return m_compFaBao;
	}

	public IBattleCompPlayerEnv _0024Fed()
	{
		return m_compPlayerEnv;
	}

	public IBattleCompParticularBufProvider _0024ged()
	{
		return m_compParticularBufProvider;
	}

	public IBattleCompMoralePoint _0024Ged()
	{
		return m_compMoralPoint;
	}

	public virtual IBattleCompExploreLevel _0024hed()
	{
		return null;
	}

	public virtual IBattleCompSelectBuf _0024Hed()
	{
		return null;
	}

	public bool _0024oWA(string[] p1)
	{
		return m_compAgent._0024qdd(p1);
	}

	public ConfigDataBattleSceneInfo _0024ied()
	{
		return m_compBasicCtx._0024yeC();
	}

	public int _0024OWA()
	{
		return _0024sv ?? _0024ied().BigBloodBossId;
	}

	public void _0024pWA(int p1)
	{
		_0024sv = p1;
		if (_0024Sv != null)
		{
			_0024Sv();
		}
	}

	public void _0024Ied(BattleActorChar p1, ActorSkillBase p2, DamageInfo p3, bool p4, bool p5)
	{
		m_compFight._0024lZC(p1, p2, p3, p4, p5);
	}

	public uint _0024PWA()
	{
		return m_compBasicCtx._0024YeC();
	}

	public bool _0024qWA()
	{
		return m_compBasicCtx._0024zeC();
	}

	public int _0024QWA()
	{
		return m_compBasicCtx._0024EEC();
	}

	public int _0024rWA(ControllerId p1)
	{
		return m_compFormationSetup._0024XyC(p1);
	}

	public bool _0024RWA()
	{
		return m_compFight._0024iAd();
	}

	public bool _0024sWA()
	{
		return m_compFight._0024iZC();
	}

	public bool _0024LEC(ControllerId p1)
	{
		return m_compController._0024LEC(p1);
	}

	public void _0024mEC(ControllerId p1, bool p2)
	{
		m_compController._0024mEC(p1, p2);
	}

	private Dijkstra _0024jed()
	{
		return m_compMap._0024zEC();
	}

	Dijkstra IBattleActorEnv._0024UFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jed
		return this._0024jed();
	}

	public BattleGrid _0024eaC(int p1, int p2)
	{
		return m_compMap._0024VEC(p1, p2);
	}

	public BattleGrid _0024SWA(Grid2D p1)
	{
		return m_compMap._0024wEC(p1);
	}

	public IEnumerable<BattleGrid> _0024Jed(Grid2D p1, int p2)
	{
		return m_compMap._0024WEC(p1, p2);
	}

	public BattleGrid[,] _0024ked()
	{
		return m_compMap._0024XEC();
	}

	public IEnumerable<BattleGrid> _0024EaC()
	{
		return m_compMap._0024yEC();
	}

	public ListPool<BattleGrid> _0024faC()
	{
		return _0024pfd();
	}

	public IEnumerable<BattleGrid> _0024Ked(int p1)
	{
		return m_compMap._0024YEC(p1);
	}

	public bool _0024led()
	{
		return m_compMap._0024DfC();
	}

	public List<BattleGrid> _0024Led()
	{
		return m_compMap._0024FfC();
	}

	public BattleFogVisualFieldRuleType _0024med()
	{
		return m_compMap._0024EfC();
	}

	public bool _0024Med(int p1)
	{
		return m_compFight._0024uBd(p1);
	}

	private void _0024ned(IBattleMapChangeObserver p1)
	{
		m_compFight._0024UBd(p1);
	}

	void IBattleActorEnv._0024wFd(IBattleMapChangeObserver p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ned
		this._0024ned(p1);
	}

	private void _0024Ned(IBattleMapChangeObserver p1)
	{
		m_compFight._0024vBd(p1);
	}

	void IBattleActorEnv._0024WFd(IBattleMapChangeObserver p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ned
		this._0024Ned(p1);
	}

	private void _0024oed(BattleActorBase p1, BattleGrid p2)
	{
		m_compMap._0024ufC(p1, p2);
	}

	void IBattleActorEnv._0024xFd(BattleActorBase p1, BattleGrid p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oed
		this._0024oed(p1, p2);
	}

	private bool _0024Oed()
	{
		return _0024Wv <= 0;
	}

	bool IBattleActorEnv._0024XFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Oed
		return this._0024Oed();
	}

	private void _0024ped(bool p1)
	{
		if (p1)
		{
			if (_0024Wv > 0)
			{
				_0024Wv--;
			}
		}
		else
		{
			_0024Wv++;
		}
	}

	void IBattleActorEnv._0024yFd(bool p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ped
		this._0024ped(p1);
	}

	private void _0024Ped(BattleGrid p1, BattleActorChar p2, bool p3)
	{
		if (p1 != null && p2 != null)
		{
			_0024xv.Add(new TriggerGridObjectsOnStayContext
			{
				m_grid = p1,
				m_actor = p2,
				m_actionEnd = p3
			});
		}
	}

	void IBattleActorEnv._0024YFd(BattleGrid p1, BattleActorChar p2, bool p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ped
		this._0024Ped(p1, p2, p3);
	}

	private void _0024qed()
	{
		while (_0024xv.Count > 0 && _0024Wv <= 0)
		{
			TriggerGridObjectsOnStayContext triggerGridObjectsOnStayContext = _0024xv.get_Item(0);
			_0024xv.RemoveAt(0);
			if (_0024tWA(triggerGridObjectsOnStayContext))
			{
				triggerGridObjectsOnStayContext.m_grid._0024jH(triggerGridObjectsOnStayContext.m_actor, triggerGridObjectsOnStayContext.m_actionEnd);
			}
		}
	}

	void IBattleActorEnv._0024zFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qed
		this._0024qed();
	}

	private bool _0024tWA(TriggerGridObjectsOnStayContext p1)
	{
		if (p1 == null || p1.m_grid == null || p1.m_actor == null)
		{
			return false;
		}
		if (p1.m_actor._0024iGC() || p1.m_actor._0024kkC())
		{
			return false;
		}
		return p1.m_actor._0024CI(p1.m_grid);
	}

	private void _0024Qed(BattleActorBase p1)
	{
		m_compMap._0024vfC(p1);
	}

	void IBattleActorEnv._0024agd(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Qed
		this._0024Qed(p1);
	}

	private void _0024red()
	{
		m_compMap._0024VfC();
	}

	void IBattleActorEnv._0024Agd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $red
		this._0024red();
	}

	private void _0024Red(BattleActorBase p1)
	{
		m_compMap._0024WfC(p1);
	}

	void IBattleActorEnv._0024bgd(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Red
		this._0024Red(p1);
	}

	private BattleGrid _0024sed(BattleActorBase p1)
	{
		return m_compMap._0024wfC(p1);
	}

	BattleGrid IBattleActorEnv._0024Bgd(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sed
		return this._0024sed(p1);
	}

	private void _0024Sed(BattleActorBase p1, bool p2)
	{
		m_compMap._0024UfC(p1, p2);
	}

	void IBattleActorEnv._0024ZFd(BattleActorBase p1, bool p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Sed
		this._0024Sed(p1, p2);
	}

	private void _0024ted(IActorBufOnCharacterMove p1)
	{
		m_compMap._0024xfC(p1);
	}

	void IBattleActorEnv._0024cgd(IActorBufOnCharacterMove p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ted
		this._0024ted(p1);
	}

	private void _0024Ted(IActorBufOnCharacterMove p1)
	{
		m_compMap._0024XfC(p1);
	}

	void IBattleActorEnv._0024Cgd(IActorBufOnCharacterMove p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ted
		this._0024Ted(p1);
	}

	private void _0024ued(ActorBufCreateAreaBySelfLocation p1)
	{
		m_compFight._0024zad(p1);
	}

	void IBattleActorEnv._0024dgd(ActorBufCreateAreaBySelfLocation p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ued
		this._0024ued(p1);
	}

	private void _0024Ued(ActorBufCreateAreaBySelfLocation p1)
	{
		m_compFight._0024Zad(p1);
	}

	void IBattleActorEnv._0024Dgd(ActorBufCreateAreaBySelfLocation p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Ued
		this._0024Ued(p1);
	}

	private void _0024ved()
	{
		m_compMap._0024yfC();
	}

	void IBattleActorEnv._0024egd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ved
		this._0024ved();
	}

	public int _0024TWA()
	{
		int num = 0;
		foreach (BattleTeamBase item in m_compActorContainer4Actor._0024kVC())
		{
			if (item is BattleTeamPlayer)
			{
				num++;
			}
		}
		return num;
	}

	public List<BattleTeamBase> _0024kVC()
	{
		return m_compActorContainer4Actor._0024kVC();
	}

	public IEnumerable<BattleTeamBase> _0024KVC(BattleTeamType p1)
	{
		return m_compActorContainer4Actor._0024KVC(p1);
	}

	public BattleActorBase _0024OVC(int p1, bool p2 = false)
	{
		return m_compActorContainer4Actor._0024OVC(p1, p2);
	}

	public BattleActorChar _0024pVC(int p1, bool p2 = false)
	{
		return m_compActorContainer4Actor._0024pVC(p1, p2);
	}

	public BattleActorBase _0024Ved(int p1)
	{
		return m_compActorContainer4Actor._0024OVC(p1);
	}

	public IEnumerable<BattleActorChar> _0024PVC(BattleTeamType p1)
	{
		return m_compActorContainer4Actor._0024PVC(p1);
	}

	public List<int> _0024tyC(ControllerId p1)
	{
		return m_compFormationSetup._0024tyC(p1);
	}

	public IList<int> _0024TyC(string p1)
	{
		return m_compFormationSetup._0024TyC(p1);
	}

	public int _0024uyC(string p1)
	{
		return m_compFormationSetup._0024uyC(p1);
	}

	public int _0024UyC(ControllerId p1)
	{
		return m_compFormationSetup._0024UyC(p1);
	}

	public FormationPlayerInfo _0024vyC(ControllerId p1)
	{
		return m_compFormationSetup._0024vyC(p1);
	}

	public PlayerTeamBattleFormationInfo _0024VYC(ControllerId p1)
	{
		return m_compFormationSetup._0024VYC(p1);
	}

	public IEnumerable<ControllerId> _0024BYC(BattleCamp p1)
	{
		return m_compFormationSetup._0024BYC(p1);
	}

	public string _0024cYC(ControllerId p1)
	{
		return m_compFormationSetup._0024cYC(p1);
	}

	public bool _0024CYC(ControllerId p1, Dictionary<int, int> p2, out int p3)
	{
		return m_compFormationSetup._0024CYC(p1, p2, out p3);
	}

	public List<int> _0024dYC(ControllerId p1)
	{
		return m_compFormationSetup._0024dYC(p1);
	}

	public void _0024uWA(string p1, List<CharInstanceInfo> p2, List<CharInstanceInfo> p3, List<CharInstanceInfo> p4)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>(p2);
		list.AddRange(p3);
		m_compFormationSetup._0024DYC(p1, list, p4);
		if (m_compBanPick != null)
		{
			m_compBanPick._0024KyC(p1, p2, p3, p4);
		}
	}

	public CharInstanceInfo _0024fYC(BattleActorBase p1)
	{
		return m_compFormationSetup._0024fYC(p1);
	}

	public bool _0024CzC(ControllerId p1, int p2)
	{
		return m_compFormationSetup._0024CzC(p1, p2);
	}

	public SBSectHuanShouBattleInstanceInfo _0024dzC(ControllerId p1)
	{
		return m_compFormationSetup._0024dzC(p1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024DzC(ControllerId p1)
	{
		return m_compFormationSetup._0024DzC(p1);
	}

	public bool _0024ezC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3)
	{
		return m_compFormationSetup._0024ezC(p1, p2, out p3);
	}

	public bool _0024EzC(ControllerId p1, PlayerTeamBattleFormationInfo.HuanShouItem p2, out int p3)
	{
		return m_compFormationSetup._0024EzC(p1, p2, out p3);
	}

	public bool _0024fzC(ControllerId p1, out int p2)
	{
		return m_compFormationSetup._0024fzC(p1, out p2);
	}

	public bool _0024FzC(ControllerId p1, out int p2)
	{
		return m_compFormationSetup._0024FzC(p1, out p2);
	}

	public List<BattleActorChar> _0024qVC()
	{
		return m_compActorContainer4Actor._0024qVC();
	}

	public List<BattleActorChar> _0024QVC()
	{
		return m_compActorContainer4Actor._0024QVC();
	}

	public List<BattleActorChar> _0024rVC(bool p1 = false)
	{
		return m_compActorContainer4Actor._0024rVC(p1);
	}

	public List<BattleActorChar> _0024wed(ActorBufAura p1)
	{
		_0024tv.Clear();
		foreach (BattleActorChar item in m_compActorContainer4Actor._0024rVC())
		{
			if (item._0024UHC() && item._0024uhC(p1) != null)
			{
				_0024tv.Add(item);
			}
		}
		return _0024tv;
	}

	public BattleActorChar _0024UVC(Grid2D p1)
	{
		return m_compMap._0024wEC(p1)?._0024JH();
	}

	public BattleActorFacilitie _0024vVC(Grid2D p1)
	{
		return m_compActorContainer4Actor._0024vVC(p1);
	}

	public BattleActorGroundBuf _0024VVC(Grid2D p1)
	{
		return m_compActorContainer4Actor._0024VVC(p1);
	}

	public BattleActorWeatherBuf _0024wVC(Grid2D p1)
	{
		return m_compActorContainer4Actor._0024wVC(p1);
	}

	public BattleTeamBase _0024LVC(ControllerId p1)
	{
		return m_compActorContainer4Actor._0024LVC(p1);
	}

	public BattleTeamBase _0024mVC(BattleTeamType p1)
	{
		return m_compActorContainer4Actor._0024mVC(p1);
	}

	public BattleTeamBase _0024MVC(int p1)
	{
		return m_compActorContainer4Actor._0024MVC(p1);
	}

	public BattleTeamBase _0024nVC(ControllerId p1)
	{
		return m_compActorContainer4Actor._0024nVC(p1);
	}

	public IEnumerable<BattleTeamBase> _0024NVC(ControllerId p1)
	{
		return m_compActorContainer4Actor._0024NVC(p1);
	}

	public int _0024oVC(ControllerId p1)
	{
		return m_compActorContainer4Actor._0024oVC(p1);
	}

	public BattleTeamPlayer _0024ZVC(string p1)
	{
		return m_compActorContainer4Actor._0024ZVC(p1);
	}

	public BattleCamp _0024awC(string p1)
	{
		return m_compActorContainer4Actor._0024awC(p1);
	}

	public BattleActorSouShenMonsterRefiner _0024EVC(ControllerId p1)
	{
		return m_compActorContainer4Actor._0024EVC(p1);
	}

	public bool _0024FYC()
	{
		return m_compFormationSetup._0024FYC();
	}

	public bool _0024gYC()
	{
		return m_compFormationSetup._0024gYC();
	}

	public bool _0024GYC(ControllerId p1)
	{
		return m_compFormationSetup._0024GYC(p1);
	}

	public List<ConfActorPose> _0024hYC()
	{
		return m_compFormationSetup._0024hYC();
	}

	public List<ConfActorPose> _0024HYC()
	{
		return m_compFormationSetup._0024HYC();
	}

	public List<ConfActorPose> _0024iYC(ControllerId p1)
	{
		return m_compFormationSetup._0024iYC(p1);
	}

	public bool _0024UWA()
	{
		return m_compFormationSetup._0024IYC();
	}

	public bool _0024jYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		if (!m_compFormationSetup._0024JYC(p1, p2, p3, out p4))
		{
			return false;
		}
		return m_compFormationSetup._0024jYC(p1, p2, p3, out p4);
	}

	public bool _0024JYC(ControllerId p1, CharInstanceInfo p2, Grid2D p3, out int p4)
	{
		return m_compFormationSetup._0024JYC(p1, p2, p3, out p4);
	}

	public bool _0024lYC(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!m_compFormationSetup._0024LYC(p1, p2, p3, out p4))
		{
			return false;
		}
		return m_compFormationSetup._0024lYC(p1, p2, p3, out p4);
	}

	public bool _0024LYC(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		return m_compFormationSetup._0024LYC(p1, p2, p3, out p4);
	}

	public bool _0024mYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4)
	{
		return m_compFormationSetup._0024mYC(p1, p2, p3, out p4);
	}

	public bool _0024MYC(BattleTeamBase p1, int p2, Grid2D p3, out int p4)
	{
		if (!m_compFormationSetup._0024mYC(p1, p2, p3, out p4))
		{
			return false;
		}
		return m_compFormationSetup._0024MYC(p1, p2, p3, out p4);
	}

	public bool _0024nYC(ControllerId p1, int p2, out int p3)
	{
		if (!_0024NYC(p1, p2, out p3))
		{
			return false;
		}
		return m_compFormationSetup._0024nYC(p1, p2, out p3);
	}

	public bool _0024NYC(ControllerId p1, int p2, out int p3)
	{
		return m_compFormationSetup._0024NYC(p1, p2, out p3);
	}

	public bool _0024vWA(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		return m_compFormationSetup._0024nYC(p1, p2, out p4);
	}

	public bool _0024oYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024oYC(p1, p2, p3, out p4);
	}

	public bool _0024OYC(ControllerId p1, FaBaoInstanceInfo p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024OYC(p1, p2, p3, out p4);
	}

	public bool _0024pYC(ControllerId p1, int p2, out int p3)
	{
		return m_compFormationSetup._0024pYC(p1, p2, out p3);
	}

	public bool _0024PYC(ControllerId p1, int p2, out int p3)
	{
		return m_compFormationSetup._0024PYC(p1, p2, out p3);
	}

	public bool _0024qYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		return m_compFormationSetup._0024qYC(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024QYC(ControllerId p1, int p2, int p3, int p4, int p5, out int p6)
	{
		return m_compFormationSetup._0024QYC(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024rYC(ControllerId p1, int p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024rYC(p1, p2, p3, out p4);
	}

	public bool _0024RYC(ControllerId p1, int p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024RYC(p1, p2, p3, out p4);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024pvC(ControllerId p1)
	{
		return m_compFormationSetup._0024pvC(p1);
	}

	public bool _0024sYC(ControllerId p1, int p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024sYC(p1, p2, p3, out p4);
	}

	public bool _0024SYC(ControllerId p1, int p2, int p3, out int p4)
	{
		return m_compFormationSetup._0024SYC(p1, p2, p3, out p4);
	}

	public bool _0024BzC(IBattleActorChar p1)
	{
		return m_compFormationSetup._0024BzC(p1);
	}

	public bool _0024czC(IBattleActorChar p1)
	{
		return m_compFormationSetup._0024czC(p1);
	}

	public bool _0024VWA(IBattleActorChar p1)
	{
		return m_compBasicCtx._0024yeC().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == p1._0024IJC() && battleSceneActorSetupInfo.ActorId == p1._0024wgC())?.UseCharConfInstanceData ?? false;
	}

	public bool _0024tYC(ControllerId p1, out int p2)
	{
		if (!m_compFormationSetup._0024TYC(p1, out p2))
		{
			return false;
		}
		return m_compFormationSetup._0024tYC(p1, out p2);
	}

	public bool _0024oyC(ControllerId p1, out int p2)
	{
		return m_compFormationSetup._0024oyC(p1, out p2);
	}

	public bool _0024OyC(ControllerId p1, out int p2)
	{
		return m_compFormationSetup._0024OyC(p1, out p2);
	}

	public bool _0024TYC(ControllerId p1, out int p2)
	{
		return m_compFormationSetup._0024TYC(p1, out p2);
	}

	public List<int> _0024uYC(string p1)
	{
		return m_compFormationSetup._0024uYC(p1);
	}

	public bool _0024wWA()
	{
		return m_compReferee._0024mbd();
	}

	public bool _0024WWA()
	{
		return m_compFight._0024iad();
	}

	public bool _0024xWA()
	{
		return m_compFight._0024Iad();
	}

	public FightCtx _0024Wed()
	{
		return m_compFight._0024rad();
	}

	public MovePassThroughInfo _0024xed()
	{
		return m_compFight._0024Rad();
	}

	public BattleActorWeatherBuf _0024Xed()
	{
		return m_compFight._0024sad();
	}

	public void _0024yed(BattleActorWeatherBuf p1)
	{
		m_compFight._0024Sad(p1);
	}

	public BattleActorEnclosureBuf _0024Yed()
	{
		return m_compFight._0024tad();
	}

	public void _0024zed(BattleActorEnclosureBuf p1)
	{
		m_compFight._0024Tad(p1);
	}

	public ActorSkillBase _0024Zed()
	{
		return m_compFight._0024IAd();
	}

	private void _0024aEd(BattleActorBase p1)
	{
		m_compActorContainer4Actor._0024sVC(p1);
	}

	void IBattleActorEnv._0024jgd(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aEd
		this._0024aEd(p1);
	}

	private void _0024AEd(BattleActorBase p1)
	{
		m_compActorContainer4Actor._0024SVC(p1);
	}

	void IBattleActorEnv._0024Jgd(BattleActorBase p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AEd
		this._0024AEd(p1);
	}

	private List<BattleActorBase> _0024bEd()
	{
		return m_compActorContainer4Actor._0024tVC();
	}

	List<BattleActorBase> IBattleActorEnv._0024kgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bEd
		return this._0024bEd();
	}

	private void _0024BEd(List<int> p1)
	{
		m_compSceneActionHandler._0024XBd(p1);
	}

	void IBattleActorEnv._0024wgd(List<int> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $BEd
		this._0024BEd(p1);
	}

	public virtual void _0024cEd(int p1)
	{
	}

	public int _0024CEd()
	{
		return m_battleSceneInfo.ID;
	}

	public BattleTeamType? _0024dEd()
	{
		return m_compReferee._0024Mbd();
	}

	public int _0024jad()
	{
		return m_compFight._0024jad();
	}

	public int _0024Jad()
	{
		return m_compFight._0024Jad();
	}

	public int _0024kad()
	{
		return m_compFight._0024kad();
	}

	public int _0024Kad()
	{
		return m_compFight._0024Kad();
	}

	public int _0024LZC(BattleActorChar p1)
	{
		return m_compFight._0024LZC(p1);
	}

	public int _0024mZC(BattleActorChar p1)
	{
		return m_compFight._0024mZC(p1);
	}

	public int _0024MZC(BattleActorChar p1, out List<int> p2)
	{
		return m_compFight._0024MZC(p1, out p2);
	}

	public int _0024nZC(BattleActorChar p1, ActorSkillBase p2, BattleGrid p3, BattleGrid p4, out List<int> p5)
	{
		return m_compFight._0024nZC(p1, p2, p3, p4, out p5);
	}

	public bool _0024qZC(BattleActorChar p1)
	{
		return m_compFight._0024qZC(p1);
	}

	public int _0024NZC()
	{
		return m_compFight._0024NZC();
	}

	public int _0024OFd()
	{
		return m_compFight._0024OFd();
	}

	public List<LingMaiDamageRateInfo> _0024oZC()
	{
		return m_compFight._0024oZC();
	}

	public List<int> _0024OZC()
	{
		return m_compFight._0024OZC();
	}

	public int _0024RZC(int p1)
	{
		bool p2;
		return _0024sZC(p1, out p2);
	}

	public int _0024sZC(int p1, out bool p2)
	{
		return m_compFight._0024sZC(p1, out p2);
	}

	public bool _0024lad(ControllerId p1, int p2, out int p3)
	{
		return m_compFight._0024lad(p1, p2, out p3);
	}

	public bool _0024Lad(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		return m_compFight._0024Lad(p1, p2, p3, out p4);
	}

	public IEnumerable<BattleGrid> _0024mad(ControllerId p1, int p2)
	{
		return m_compFight._0024mad(p1, p2);
	}

	public int _0024Mad(ControllerId p1)
	{
		return m_compFight._0024Mad(p1);
	}

	public bool _0024UZC(ControllerId p1, int p2, out int p3, out List<Grid2D> p4)
	{
		return m_compFight._0024UZC(p1, p2, out p3, out p4);
	}

	public bool _0024vZC(ControllerId p1, int p2, Grid2D p3, out int p4, out List<Grid2D> p5)
	{
		return m_compFight._0024vZC(p1, p2, p3, out p4, out p5);
	}

	public IEnumerable<Grid2D> _0024VZC(ControllerId p1, int p2, Grid2D p3)
	{
		return m_compFight._0024VZC(p1, p2, p3);
	}

	public bool _0024wZC(ControllerId p1, out int p2, out List<Grid2D> p3)
	{
		return m_compFight._0024wZC(p1, out p2, out p3);
	}

	public bool _0024WZC(ControllerId p1, Grid2D p2, out int p3, out List<Grid2D> p4)
	{
		return m_compFight._0024WZC(p1, p2, out p3, out p4);
	}

	public bool _0024Cad(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		return m_compFight._0024Cad(p1, p2, p3, out p4);
	}

	public IEnumerable<Grid2D> _0024xZC(ControllerId p1, Grid2D p2)
	{
		return m_compFight._0024xZC(p1, p2);
	}

	public bool _0024XZC(ControllerId p1, Grid2D p2, Grid2D p3, out int p4)
	{
		return m_compFight._0024XZC(p1, p2, p3, out p4);
	}

	public int _0024yZC(ControllerId p1, int p2)
	{
		return m_compFight._0024yZC(p1, p2);
	}

	public int _0024YZC(ControllerId p1)
	{
		return m_compFight._0024YZC(p1);
	}

	public FightCmd _0024zZC(ControllerId p1, BattleActorChar p2)
	{
		return m_compFight._0024zZC(p1, p2);
	}

	public virtual void _0024DEd(ControllerId p1, IEnumerable<int> p2)
	{
	}

	private bool _0024eEd(BattleTeamBase p1, int p2, out int p3)
	{
		return m_compFight._0024tZC(p1, p2, out p3);
	}

	bool IBattleActorEnv._0024Tgd(BattleTeamBase p1, int p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eEd
		return this._0024eEd(p1, p2, out p3);
	}

	public virtual void _0024EEd(ControllerId p1)
	{
	}

	private IBattlePlayerCardGroupEnv _0024fEd()
	{
		return _0024Ded();
	}

	IBattlePlayerCardGroupEnv IBattleActorEnv._0024ugd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fEd
		return this._0024fEd();
	}

	public virtual List<int> _0024FEd(ControllerId p1, int p2, ConfigDataSouShenEffectInfo p3)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private IEnumerable<int> _0024gEd(ControllerId p1)
	{
		return m_compPlayerEnv._0024wGd(p1);
	}

	IEnumerable<int> IBattleActorEnv._0024Ugd(ControllerId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gEd
		return this._0024gEd(p1);
	}

	public int _0024ovC(ControllerId p1)
	{
		return m_compFormationSetup._0024ovC(p1);
	}

	public int _0024OvC(ControllerId p1, FaBaoCustomizeType p2)
	{
		return m_compFormationSetup._0024OvC(p1, p2);
	}

	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024GEd(ControllerId p1)
	{
		return m_compFormationSetup._0024pvC(p1);
	}

	List<PlayerTeamBattleFormationInfo.ReInforceItem> IBattleTeamEnv._0024pvC(ControllerId p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $GEd
		return this._0024GEd(p1);
	}

	private void _0024hEd(BattleCamp p1, List<int> p2, bool p3)
	{
		m_compAssist._0024vdd(p1, p2, p3);
	}

	void IBattleTeamEnv._0024PvC(BattleCamp p1, List<int> p2, bool p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hEd
		this._0024hEd(p1, p2, p3);
	}

	public void _0024XYC(List<CharInstanceInfo> p1, int p2)
	{
		m_compFormationSetup._0024XYC(p1, p2);
	}

	public List<CharInstanceInfo> _0024yYC()
	{
		return m_compFormationSetup._0024yYC();
	}

	public CharInstanceInfo _0024YYC(int p1)
	{
		return m_compFormationSetup._0024YYC(p1);
	}

	public int _0024zYC()
	{
		return m_compFormationSetup._0024zYC();
	}

	public int _0024ZYC()
	{
		return m_compFormationSetup._0024ZYC();
	}

	public int _0024azC()
	{
		return m_compFormationSetup._0024azC();
	}

	private bool _0024HEd(BattleActorBase p1, List<int> p2, out int p3)
	{
		return m_compStore._0024NHd(p1, p2, out p3);
	}

	bool IBattleActorEnv._0024vgd(BattleActorBase p1, List<int> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HEd
		return this._0024HEd(p1, p2, out p3);
	}

	private bool _0024iEd(BattleActorBase p1, List<int> p2, out int p3)
	{
		return m_compStore._0024oHd(p1, p2, out p3);
	}

	bool IBattleActorEnv._0024Vgd(BattleActorBase p1, List<int> p2, out int p3)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $iEd
		return this._0024iEd(p1, p2, out p3);
	}

	public int _0024IEd(ControllerId p1)
	{
		return _0024DWC(p1);
	}

	public void _0024jEd(ControllerId p1, int p2)
	{
		_0024eWC(p1, p2);
	}

	public BattleTeamBase _0024JEd()
	{
		return m_compFight._0024Nad();
	}

	public BattleActorBase _0024kEd()
	{
		return m_compFight._0024oad();
	}

	public void _0024KEd(BattleActorChar p1)
	{
		m_compFight._0024Oad(p1);
	}

	public void _0024lEd(BattleActorBase p1, SkillTypeEnum p2, int p3, bool p4)
	{
		m_compFight._0024vad(p1, p2, p3, p4);
	}

	public void _0024LEd(BattleActorBase p1, CharacterEquipType p2, int p3)
	{
		m_compFight._0024Vad(p1, p2, p3);
	}

	public void _0024mEd(BattleActorBase p1, CharacterEquipType p2)
	{
		m_compFight._0024wad(p1, p2);
	}

	public void _0024MEd(BattleActorBase p1)
	{
		m_compFight._0024Wad(p1);
	}

	public bool _0024nEd()
	{
		if (m_compRebuild != null)
		{
			return m_compBasicCtx._0024fEC();
		}
		return false;
	}

	public bool _0024NEd()
	{
		if (m_compRebuild != null)
		{
			return m_compRebuild._0024yCd();
		}
		return true;
	}

	public bool _0024XWA()
	{
		return m_compReplay != null;
	}

	private BattleActorChar _0024oEd()
	{
		return m_compFight._0024sBd();
	}

	BattleActorChar IBattleActorEnv._0024Kgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oEd
		return this._0024oEd();
	}

	private void _0024OEd(BattleActorChar p1)
	{
		m_compFight._0024SBd(p1);
	}

	void IBattleActorEnv._0024lgd(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OEd
		this._0024OEd(p1);
	}

	private BattleActorChar _0024pEd()
	{
		return m_compFight._0024tBd();
	}

	BattleActorChar IBattleActorEnv._0024Lgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pEd
		return this._0024pEd();
	}

	private void _0024PEd(BattleActorChar p1)
	{
		m_compFight._0024TBd(p1);
	}

	void IBattleActorEnv._0024mgd(BattleActorChar p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PEd
		this._0024PEd(p1);
	}

	public void _0024qEd(BattleActorChar p1)
	{
		m_compFight._0024uad(p1);
	}

	public void _0024OOD(BattleActorChar p1)
	{
		m_compFight._0024pFd(p1);
	}

	public void _0024QEd(BattleActorChar p1)
	{
		m_compFight._0024Uad(p1);
	}

	public void _0024rEd(BattleActorChar p1)
	{
		m_compFight._0024xad(p1);
	}

	private void _0024REd()
	{
		m_compFight._0024Xad();
	}

	void IBattleActorEnv._0024Mgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $REd
		this._0024REd();
	}

	private void _0024sEd()
	{
		m_compFight._0024yad();
	}

	void IBattleActorEnv._0024ngd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $sEd
		this._0024sEd();
	}

	private void _0024SEd()
	{
		m_compFight._0024Yad();
	}

	void IBattleActorEnv._0024Ngd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $SEd
		this._0024SEd();
	}

	private void _0024tEd()
	{
		m_compFight._0024aAd();
	}

	void IBattleActorEnv._0024ogd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $tEd
		this._0024tEd();
	}

	private SkillCastPreview _0024TEd()
	{
		return m_compFight._0024hAd();
	}

	SkillCastPreview IBattleActorEnv._0024Ogd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $TEd
		return this._0024TEd();
	}

	private void _0024uEd(SkillCastPreview p1)
	{
		m_compFight._0024HAd(p1);
	}

	void IBattleActorEnv._0024pgd(SkillCastPreview p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $uEd
		this._0024uEd(p1);
	}

	private void _0024UEd(int p1, IEnumerable<BattleGrid> p2, BattleActorChar p3, ActorSkillBase p4, BattleDir? p5, bool p6)
	{
		m_compMap._0024JfC(p1, p2, p3, p4, p5, p6);
	}

	void IBattleActorEnv._0024Pgd(int p1, IEnumerable<BattleGrid> p2, BattleActorChar p3, ActorSkillBase p4, BattleDir? p5, bool p6)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $UEd
		this._0024UEd(p1, p2, p3, p4, p5, p6);
	}

	private void _0024vEd()
	{
		foreach (BattleActorChar item in _0024qVC())
		{
			item._0024ZGC();
		}
	}

	void IBattleActorEnv._0024qgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vEd
		this._0024vEd();
	}

	private bool _0024VEd(ControllerId p1, BattleActorBase p2)
	{
		return m_compPlayerEnv._0024vGd(p1, p2);
	}

	bool IBattleActorEnv._0024Qgd(ControllerId p1, BattleActorBase p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VEd
		return this._0024VEd(p1, p2);
	}

	public void _0024yWA(BattleViewProcessType p1)
	{
		m_compFight._0024jAd(p1);
	}

	public bool _0024wEd()
	{
		return m_compFight._0024Bad();
	}

	public void _0024WEd(int p1, FightCmd p2)
	{
		m_compFight._0024JAd(p2);
	}

	public void _0024YWA(ActionProcess p1)
	{
		m_compProcessQueue._0024TEC(p1);
	}

	public bool _0024zWA()
	{
		return m_compProcessQueue._0024SEC();
	}

	public BattleActorChar _0024ZWA()
	{
		return m_compFight._0024KAd();
	}

	public bool _0024axA(ControllerId p1, int p2, out int p3)
	{
		if (!_0024bxA())
		{
			p3 = 1009;
			return false;
		}
		return m_compFight._0024lAd(p1, p2, out p3);
	}

	public bool _0024AxA(ControllerId p1, int p2)
	{
		if (!_0024bxA())
		{
			return false;
		}
		return m_compFight._0024LAd(p1, p2);
	}

	private bool _0024bxA()
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		if (m_compChoose._0024iGd())
		{
			return false;
		}
		if (_0024qWA())
		{
			return false;
		}
		return true;
	}

	public bool _0024BxA(ControllerId p1, int p2)
	{
		return m_compFight._0024mAd(p1, p2);
	}

	public bool _0024cxA(ControllerId p1, int p2, Grid2D p3)
	{
		return m_compFight._0024MAd(p1, p2, p3);
	}

	public bool _0024CxA(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, Grid2D p6, out int p7, List<int> p8 = null, bool p9 = false)
	{
		return m_compFight._0024nAd(p1, p2, p3, p4, p5, p6, out p7, p8, p9);
	}

	public bool _0024dxA(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		return m_compFight._0024oAd(p1, p2, p3, p4: false, out p4);
	}

	public bool _0024DxA(ControllerId p1, int p2, Grid2D p3, bool p4, out int p5)
	{
		return m_compFight._0024oAd(p1, p2, p3, p4, out p5);
	}

	public bool _0024exA(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		return m_compFight._0024OAd(p1, p2, p3, p4, p5, out p6);
	}

	public void _0024ExA(ControllerId p1, bool p2)
	{
		m_compFight._0024PAd(p1, p2);
	}

	public bool _0024fxA(ControllerId p1, int p2, int p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (!_0024FxA(battleActorBase, p2: true, p3, out p4))
		{
			return false;
		}
		battleActorBase._0024GiC(p3);
		p4 = 0;
		return true;
	}

	private bool _0024FxA(BattleActorBase p1, bool p2, int p3, out int p4)
	{
		if (!p1._0024niC(p2, p3, out p4))
		{
			return false;
		}
		return true;
	}

	public bool _0024gxA(ControllerId p1, int p2, int p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (battleActorBase._0024giC().FirstOrDefault((int num) => num == p3) == 0)
		{
			p4 = 3207;
			return false;
		}
		battleActorBase._0024HiC(p3);
		p4 = 0;
		return true;
	}

	public bool _0024GxA(ControllerId p1, int p2, int p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (!_0024FxA(battleActorBase, p2: false, p3, out p4))
		{
			return false;
		}
		battleActorBase._0024kiC(p3);
		p4 = 0;
		return true;
	}

	public bool _0024hxA(ControllerId p1, int p2, int p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (battleActorBase._0024JiC().FirstOrDefault((int num) => num == p3) == 0)
		{
			p4 = 3207;
			return false;
		}
		battleActorBase._0024liC(p3);
		p4 = 0;
		return true;
	}

	public bool _0024HxA(ControllerId p1, int p2, CharacterEquipType p3, InstanceBagItem p4, out int p5)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p5 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p5 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p5 = 1046;
			return false;
		}
		if (!_0024ixA(battleActorBase, p3, p4, out p5))
		{
			return false;
		}
		if (!_0024jxA(p1, p3, p4, out p5))
		{
			return false;
		}
		battleActorBase._0024Ti(p3, p4);
		p5 = 0;
		return true;
	}

	private bool _0024ixA(BattleActorBase p1, CharacterEquipType p2, InstanceBagItem p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	public bool _0024IxA(ControllerId p1, int p2, CharacterEquipType p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (_0024JxA(battleActorBase))
		{
			p4 = 1044;
			return false;
		}
		battleActorBase._0024ui(p3);
		p4 = 0;
		return true;
	}

	public bool _0024jxA(ControllerId p1, CharacterEquipType p2, InstanceBagItem p3, out int p4)
	{
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024NVC(p1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024yHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024JxA(item2) && item2._0024Ui(p2, p3))
			{
				item2._0024ui(p2);
			}
		}
		p4 = 0;
		return true;
	}

	private bool _0024JxA(BattleActorBase p1)
	{
		if (!(p1 is BattleActorChar battleActorChar))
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

	public bool _0024kxA(ControllerId p1, int p2, long p3, out int p4)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p4 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p4 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p4 = 1046;
			return false;
		}
		if (_0024JxA(battleActorBase))
		{
			p4 = 1044;
			return false;
		}
		battleActorBase._0024Vi(p3);
		p4 = 0;
		return true;
	}

	public bool _0024KxA(ControllerId p1, int p2, int p3, SoulItemInfo p4, out int p5)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024OVC(p2);
		if (battleActorBase == null)
		{
			p5 = 1026;
			return false;
		}
		if (battleActorBase._0024cGC()._0024CiA() != p1)
		{
			p5 = 1044;
			return false;
		}
		if (_0024gYC())
		{
			p5 = 1046;
			return false;
		}
		if (!_0024pxA(battleActorBase, p3, p4, out p5))
		{
			return false;
		}
		battleActorBase._0024vi(p4, p3);
		p5 = 0;
		return true;
	}

	public bool _0024lxA(ControllerId p1, long p2, out int p3)
	{
		if (_0024gYC())
		{
			p3 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024NVC(p1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024yHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024JxA(item2) && item2._0024wi(p2) != null)
			{
				item2._0024Vi(p2);
			}
		}
		p3 = 0;
		return true;
	}

	public bool _0024LxA(ControllerId p1, int p2, Grid2D p3, out int p4)
	{
		if (!_0024bxA())
		{
			p4 = 1009;
			return false;
		}
		return m_compFight._0024qAd(p1, p2, p3, out p4);
	}

	public virtual bool _0024xEd(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		return m_compFormationSetup._0024eYC(p1, p2, p3, out p4);
	}

	public bool _0024mxA(ControllerId p1, int p2, int p3, Grid2D p4, Grid2D p5, out int p6)
	{
		return m_compFight._0024ZZC(p1, p2, p3, p4, p5, out p6);
	}

	public bool _0024MxA(ControllerId p1, int p2, out int p3)
	{
		return m_compFight._0024aad(p1, p2, out p3);
	}

	public bool _0024nxA(ControllerId p1, int p2, Grid2D p3, Grid2D p4, out int p5)
	{
		return m_compFight._0024Aad(p1, p2, p3, p4, out p5);
	}

	public bool _0024NxA(ControllerId p1, int p2, out int p3)
	{
		return m_compFight._0024bad(p1, p2, out p3);
	}

	public bool _0024oxA(ControllerId p1, Grid2D p2, Grid2D p3, int p4, out int p5)
	{
		return m_compFight._0024cad(p1, p2, p3, p4, out p5);
	}

	public bool _0024OxA(ControllerId p1, string p2, out int p3)
	{
		return m_compFight._0024WAd(p1, p2, out p3);
	}

	private bool _0024pxA(BattleActorBase p1, int p2, SoulItemInfo p3, out int p4)
	{
		p4 = 0;
		return true;
	}

	public void _0024PxA(IBattleEventListener p1)
	{
		m_compEventDispatcher._0024VCd(p1);
	}

	public void _0024qxA(IBattleEventListener p1)
	{
		m_compEventDispatcher._0024wCd(p1);
	}

	public void _0024QxA(Action<Battle4CutScene> p1)
	{
		m_compEventDispatcher._0024Ccd(p1);
	}

	public void _0024rxA(Action<Battle4CutScene> p1)
	{
		m_compEventDispatcher._0024dcd(p1);
	}

	public void _0024RxA(Action p1)
	{
		m_compEventDispatcher._0024Dcd(p1);
	}

	public void _0024sxA(Action p1)
	{
		m_compEventDispatcher._0024ecd(p1);
	}

	public void _0024SxA(Action<Battle4CutScene> p1)
	{
		m_compEventDispatcher._0024Ecd(p1);
	}

	public void _0024txA(Action<Battle4CutScene> p1)
	{
		m_compEventDispatcher._0024fcd(p1);
	}

	public void _0024TxA(Action p1)
	{
		m_compEventDispatcher._0024Fcd(p1);
	}

	public void _0024uxA(Action p1)
	{
		m_compEventDispatcher._0024gcd(p1);
	}

	public void _0024UxA(Action<BattleRecord> p1)
	{
		m_compEventDispatcher._0024Gcd(p1);
	}

	public void _0024vxA(Action<BattleRecord> p1)
	{
		m_compEventDispatcher._0024hcd(p1);
	}

	public void _0024VxA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1)
	{
		m_compEventDispatcher._0024Hcd(p1);
	}

	public void _0024wxA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> p1)
	{
		m_compEventDispatcher._0024icd(p1);
	}

	public void _0024WxA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024Icd(p1);
	}

	public void _0024xxA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024jcd(p1);
	}

	public void _0024XxA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024FCd(p1);
	}

	public void _0024yxA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024gCd(p1);
	}

	public void _0024YxA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024HCd(p1);
	}

	public void _0024zxA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024ICd(p1);
	}

	public void _0024ZxA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024iCd(p1);
	}

	public void _0024aXA(Action<BattleTeamBase> p1)
	{
		m_compEventDispatcher._0024JCd(p1);
	}

	public void _0024AXA(Action<BattleTeamBase> p1)
	{
		m_compEventDispatcher._0024kCd(p1);
	}

	public void _0024bXA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024KCd(p1);
	}

	public void _0024BXA(Action<BattleTeamPlayer> p1)
	{
		m_compEventDispatcher._0024lCd(p1);
	}

	public void _0024cXA(Action p1)
	{
		m_compEventDispatcher._0024LCd(p1);
	}

	public void _0024CXA(Action p1)
	{
		m_compEventDispatcher._0024mCd(p1);
	}

	public void _0024dXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024MCd(p1);
	}

	public void _0024DXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024nCd(p1);
	}

	public void _0024eXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024NCd(p1);
	}

	public void _0024EXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024oCd(p1);
	}

	public void _0024fXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024OCd(p1);
	}

	public void _0024FXA(Action<bool> p1)
	{
		m_compEventDispatcher._0024pCd(p1);
	}

	public void _0024gXA(Action<BattleTeamBase, BattleTeamType, bool> p1)
	{
		m_compEventDispatcher._0024PCd(p1);
	}

	public void _0024GXA(Action<BattleTeamBase, BattleTeamType, bool> p1)
	{
		m_compEventDispatcher._0024qCd(p1);
	}

	public void _0024hXA(Action<BattleTeamBase, bool> p1)
	{
		m_compEventDispatcher._0024QCd(p1);
	}

	public void _0024HXA(Action<BattleTeamBase, bool> p1)
	{
		m_compEventDispatcher._0024rCd(p1);
	}

	public void _0024iXA(Action<BattleRecord, bool> p1)
	{
		m_compEventDispatcher._0024RCd(p1);
	}

	public void _0024IXA(Action<BattleRecord, bool> p1)
	{
		m_compEventDispatcher._0024sCd(p1);
	}

	public void _0024jXA(Action<BattleRecord> p1)
	{
		m_compEventDispatcher._0024SCd(p1);
	}

	public void _0024JXA(Action<BattleRecord> p1)
	{
		m_compEventDispatcher._0024tCd(p1);
	}

	public void _0024kXA(Action<BattleActorBase, List<ActionProcess>> p1)
	{
		m_compEventDispatcher._0024TCd(p1);
	}

	public void _0024KXA(Action<BattleActorBase, List<ActionProcess>> p1)
	{
		m_compEventDispatcher._0024uCd(p1);
	}

	public void _0024lXA(Action<ControllerId, bool> p1)
	{
		m_compEventDispatcher._0024Ncd(p1);
	}

	public void _0024LXA(Action<ControllerId, bool> p1)
	{
		m_compEventDispatcher._0024ocd(p1);
	}

	public void _0024mXA(Action<TeamQuitVoteInfo> p1)
	{
		m_compEventDispatcher._0024Rcd(p1);
	}

	public void _0024MXA(Action<TeamQuitVoteInfo> p1)
	{
		m_compEventDispatcher._0024scd(p1);
	}

	public void _0024nXA(Action<ControllerId, GiveUpType> p1)
	{
		m_compEventDispatcher._0024Scd(p1);
	}

	public void _0024NXA(Action<ControllerId, GiveUpType> p1)
	{
		m_compEventDispatcher._0024tcd(p1);
	}

	public void _0024oXA(Action p1)
	{
		m_compEventDispatcher._0024Tcd(p1);
	}

	public void _0024OXA(Action p1)
	{
		m_compEventDispatcher._0024ucd(p1);
	}

	public void _0024pXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024Ucd(p1);
	}

	public void _0024PXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024vcd(p1);
	}

	public void _0024qXA(Action p1)
	{
		m_compEventDispatcher._0024Vcd(p1);
	}

	public void _0024QXA(Action p1)
	{
		m_compEventDispatcher._0024wcd(p1);
	}

	public void _0024rXA(Action<ControllerId, bool> p1)
	{
		m_compEventDispatcher._0024Wcd(p1);
	}

	public void _0024RXA(Action<ControllerId, bool> p1)
	{
		m_compEventDispatcher._0024xcd(p1);
	}

	public void _0024sXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024Xcd(p1);
	}

	public void _0024SXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024ycd(p1);
	}

	public void _0024tXA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1)
	{
		m_compEventDispatcher._0024Ycd(p1);
	}

	public void _0024TXA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> p1)
	{
		m_compEventDispatcher._0024zcd(p1);
	}

	public void _0024uXA(Action<long, uint> p1)
	{
		m_compEventDispatcher._0024Zcd(p1);
	}

	public void _0024UXA(Action<long, uint> p1)
	{
		m_compEventDispatcher._0024aCd(p1);
	}

	public void _0024vXA(Action<ControllerId, long> p1)
	{
		m_compEventDispatcher._0024ACd(p1);
	}

	public void _0024VXA(Action<ControllerId, long> p1)
	{
		m_compEventDispatcher._0024bCd(p1);
	}

	public void _0024wXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024BCd(p1);
	}

	public void _0024WXA(Action<ControllerId> p1)
	{
		m_compEventDispatcher._0024cCd(p1);
	}

	public void _0024xXA(Action p1)
	{
		m_compEventDispatcher._0024CCd(p1);
	}

	public void _0024XXA(Action p1)
	{
		m_compEventDispatcher._0024dCd(p1);
	}

	public void _0024yXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1)
	{
		m_compEventDispatcher._0024DCd(p1);
	}

	public void _0024YXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> p1)
	{
		m_compEventDispatcher._0024eCd(p1);
	}

	public bool _0024zXA(int p1, int p2, int p3 = 0)
	{
		return m_compChoose._0024hGd(p1, p2, p3);
	}

	public bool _0024ZXA(ControllerId p1, out int p2)
	{
		p2 = 0;
		return true;
	}

	public virtual bool _0024XEd(ControllerId p1, GiveUpType p2, out int p3)
	{
		return m_compFight._0024TzC(p1, p2, out p3);
	}

	public bool _0024ayA()
	{
		return m_compChoose._0024iGd();
	}

	public IEnumerable<int> _0024AyA()
	{
		return m_compAchievement._0024idd();
	}

	public IEnumerable<int> _0024byA()
	{
		return m_compTreasureBox._0024OHd();
	}

	public IEnumerable<int> _0024ByA()
	{
		return m_compTreasureBox._0024pHd();
	}

	public IEnumerable<int> _0024cyA()
	{
		return m_compTreasureBox._0024PHd();
	}

	public bool _0024CyA()
	{
		return m_compReferee._0024mbd();
	}

	public BattleTeamType? _0024dyA()
	{
		return m_compReferee._0024Mbd();
	}

	public virtual void _0024yEd(bool p1)
	{
		throw new NotImplementedException();
	}

	public void _0024GEC(int p1, bool p2)
	{
		m_compBasicCtx._0024GEC(p1, p2);
	}

	public bool _0024hEC(int p1)
	{
		return m_compBasicCtx._0024hEC(p1);
	}

	public virtual void _0024YEd(int p1, int p2, int p3, int p4, int p5)
	{
		if (m_compFight._0024dAd(p1, (p5 > 0) ? p5 : m_compBasicCtx._0024yeC().DefaultNpcLevel, 0, p4, 0, p2, p3, null, out var p6, out var _))
		{
			m_compProcessQueue._0024QAb(null, p6);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
			m_compFight._0024Yad();
			m_compFight._0024aAd();
		}
	}

	public void _0024DyA(int p1, int p2, int p3, int p4 = 1, int p5 = -1)
	{
		if (m_compFight._0024EAd(p1, 0, 10000, 7, p4, p2, p3, p5, out var p6, out var _, null))
		{
			m_compFight._0024Yad();
			m_compFight._0024aAd();
			m_compProcessQueue._0024QAb(null, p6, 0, 0, null, 0);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
	}

	public void _0024eyA(int p1, int p2, int p3, int p4 = 1, int p5 = -1)
	{
		if (m_compFight._0024fAd(p1, 7, p4, p2, p3, p5, out var p6, out var _, null))
		{
			m_compProcessQueue._0024QAb(null, p6, 0, 0, null, 0);
			m_compProcessQueue._0024hAb();
			m_compProcessQueue._0024REC();
		}
	}

	public void _0024EyA(int p1, int p2, int p3, int p4, int p5, BattleActorChar p6)
	{
		BattleGrid battleGrid = m_compMap._0024VEC(p1, p2);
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
		if (p6 == null)
		{
			p6 = battleActorChar;
		}
		battleActorChar._0024AHC(p3, p5, p4, BufSrcType.None, p6, null, null, null);
		m_compProcessQueue._0024hAb();
		m_compProcessQueue._0024REC();
	}

	private void _0024zEd(Action p1)
	{
		throw new NotImplementedException();
	}

	void IBattleActorEnv._0024TFd(Action p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $zEd
		this._0024zEd(p1);
	}

	private int _0024ZEd()
	{
		return m_compMap._0024vEC();
	}

	int IBattleActorEnv._0024uFd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZEd
		return this._0024ZEd();
	}

	private BattleGrid _0024afd(Grid2D p1)
	{
		return m_compMap._0024wEC(p1);
	}

	BattleGrid IBattleActorEnv._0024vFd(Grid2D p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $afd
		return this._0024afd(p1);
	}

	private void _0024Afd(Action<BattleGrid> p1)
	{
		m_compMap._0024ZEC(p1);
	}

	void IBattleActorEnv._0024VFd(Action<BattleGrid> p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Afd
		this._0024Afd(p1);
	}

	public void _0024bfd()
	{
		m_compActorContainer4Actor._0024EwC();
	}

	private void _0024Bfd(FightCmd p1)
	{
		m_compRecord._0024zBd(p1);
	}

	void IBattleActorEnv._0024Egd(FightCmd p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Bfd
		this._0024Bfd(p1);
	}

	private bool _0024cfd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, Dictionary<PropertiesId, Fix64> p8, out BattleActorBase p9, out int p10, BattleActorBase p11, bool p12)
	{
		return m_compFight._0024dAd(p1, (p2 > 0) ? p2 : m_compBasicCtx._0024yeC().DefaultNpcLevel, p3, p4, p5, p6, p7, p8, out p9, out p10, p11, p12);
	}

	bool IBattleActorEnv._0024fgd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, Dictionary<PropertiesId, Fix64> p8, out BattleActorBase p9, out int p10, BattleActorBase p11, bool p12)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cfd
		return this._0024cfd(p1, p2, p3, p4, p5, p6, p7, p8, out p9, out p10, p11, p12);
	}

	private bool _0024Cfd(CharInstanceInfo p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9, Dictionary<PropertiesId, Fix64> p10, bool p11)
	{
		return m_compFight._0024DAd(p1, p2, p3, p4, p5, p6, out p7, out p8, p9, p10, p11);
	}

	bool IBattleActorEnv._0024Fgd(CharInstanceInfo p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9, Dictionary<PropertiesId, Fix64> p10, bool p11)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Cfd
		return this._0024Cfd(p1, p2, p3, p4, p5, p6, out p7, out p8, p9, p10, p11);
	}

	public void _0024dfd(BattleActorBase p1)
	{
		m_compActorContainer4Actor._0024DwC(p1);
	}

	private bool _0024Dfd(int p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9)
	{
		return m_compFight._0024fAd(p1, p2, p3, p4, p5, p6, out p7, out p8, p9);
	}

	bool IBattleActorEnv._0024Ggd(int p1, int p2, int p3, int p4, int p5, int p6, out BattleActorBase p7, out int p8, BattleActorBase p9)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Dfd
		return this._0024Dfd(p1, p2, p3, p4, p5, p6, out p7, out p8, p9);
	}

	private bool _0024efd(BattleDir p1, Grid2D p2, int p3, BattleActorBase p4, BattleActorGroundBuf p5)
	{
		return m_compActorContainer4Actor._0024DVC(p1, p2, p3, p4, p5);
	}

	bool IBattleActorEnv._0024hgd(BattleDir p1, Grid2D p2, int p3, BattleActorBase p4, BattleActorGroundBuf p5)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $efd
		return this._0024efd(p1, p2, p3, p4, p5);
	}

	private bool _0024Efd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		return m_compFight._0024gAd(p1, p2, p3, p4, p5, p6, p7, out p8, out p9);
	}

	bool IBattleActorEnv._0024Hgd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Efd
		return this._0024Efd(p1, p2, p3, p4, p5, p6, p7, out p8, out p9);
	}

	private bool _0024ffd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		return m_compFight._0024FAd(p1, p2, p3, p4, p5, p6, p7, out p8, out p9);
	}

	bool IBattleActorEnv._0024igd(BattleActorBase p1, int p2, int p3, int p4, int p5, int p6, int p7, out BattleActorBase p8, out int p9)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ffd
		return this._0024ffd(p1, p2, p3, p4, p5, p6, p7, out p8, out p9);
	}

	public bool _0024Ffd(int p1, BattleTeamBase p2, Grid2D p3, out BattleActorBase p4, out int p5)
	{
		return m_compFight._0024GAd(p1, p2, p3, out p4, out p5);
	}

	private bool _0024gfd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, out BattleActorBase p9, out int p10, BattleActorChar p11, bool p12, Dictionary<PropertiesId, Fix64> p13)
	{
		return m_compFight._0024EAd(p1, p2, p3, p4, p5, p6, p7, p8, out p9, out p10, p11, p12, p13);
	}

	bool IBattleActorEnv._0024ggd(int p1, int p2, int p3, int p4, int p5, int p6, int p7, int p8, out BattleActorBase p9, out int p10, BattleActorChar p11, bool p12, Dictionary<PropertiesId, Fix64> p13)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gfd
		return this._0024gfd(p1, p2, p3, p4, p5, p6, p7, p8, out p9, out p10, p11, p12, p13);
	}

	private void _0024Gfd(BattleActorBase p1, IEnumerable<BattleGrid> p2)
	{
		m_compMap._0024BfC(p1, p2);
	}

	void IBattleActorEnv._0024Igd(BattleActorBase p1, IEnumerable<BattleGrid> p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gfd
		this._0024Gfd(p1, p2);
	}

	public void _0024hfd(BattleActorChar p1, Grid2D p2, BattleDir? p3 = null, bool p4 = false, bool p5 = false)
	{
		m_compMap._0024CfC(p1, p2, p3, p4, p5);
	}

	private void _0024Hfd(IEnumerator p1)
	{
		m_compFight._0024RBd(p1);
	}

	void IBattleActorEnv._0024rgd(IEnumerator p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Hfd
		this._0024Hfd(p1);
	}

	private int _0024ifd(int p1)
	{
		return m_compBasicCtx._0024aEC(p1);
	}

	int IBattleActorEnv._0024Rgd(int p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ifd
		return this._0024ifd(p1);
	}

	public int _0024Ifd()
	{
		return m_compBasicCtx._0024AEC();
	}

	public int _0024jfd()
	{
		return m_compBasicCtx._0024CEC();
	}

	public void _0024fyA(ulong p1)
	{
		m_gameSessionId = p1;
	}

	public ulong _0024Jfd()
	{
		return m_gameSessionId;
	}

	public Func<int, int> _0024kfd()
	{
		return m_compBasicCtx._0024BEC();
	}

	public string _0024Kfd()
	{
		return m_compBasicCtx._0024cEC();
	}

	private void _0024lfd(bool p1)
	{
		m_compBasicCtx._0024DEC(p1);
	}

	void IBattleActorEnv._0024sgd(bool p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lfd
		this._0024lfd(p1);
	}

	private bool _0024Lfd()
	{
		return m_compBasicCtx._0024eEC();
	}

	bool IBattleActorEnv._0024Sgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Lfd
		return this._0024Lfd();
	}

	public void _0024uEC(ActionProcess p1)
	{
		m_compProcessQueue._0024uEC(p1);
	}

	public void _0024mfd()
	{
		m_compProcessQueue._0024REC();
	}

	public void _0024FyA()
	{
		m_compProcessQueue._0024sEC();
	}

	private void _0024Mfd(BattleEvent p1)
	{
		m_compFight._0024wAd(p1);
	}

	void IBattleActorEnv._0024tgd(BattleEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Mfd
		this._0024Mfd(p1);
	}

	public void _0024nfd(string p1, bool p2 = false)
	{
		BattleLogManager.Instance.WriteLog(p1);
		if (p2)
		{
			DebugUtility._0024VDb(p1);
		}
	}

	public void _0024Nfd(string p1)
	{
		DebugUtility._0024VDb(p1);
	}

	public List<IBufProvider> _0024ofd(BattleActorChar p1)
	{
		List<IBufProvider> list = null;
		List<IBufProvider> list2 = _0024Ofd(p1);
		if (list2.Count > 0)
		{
			list = new List<IBufProvider>();
			list.AddRange(list2);
		}
		List<IBufProvider> list3 = m_compParticularBufProvider._0024sGd(p1);
		if (list3.Count > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(list3);
		}
		IEnumerable<IBufProvider> enumerable = m_compPlayerEnv._0024TGd(p1);
		if (enumerable.Count() > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(enumerable);
		}
		List<IBufProvider> list4 = m_compCondBuf._0024mGd(p1);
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

	public List<IBufProvider> _0024Ofd(BattleActorChar p1)
	{
		return m_compAssist._0024Udd(p1);
	}

	public ListPool<BattleGrid> _0024pfd()
	{
		return _0024uv;
	}

	public ListPool<BattleActorChar> _0024Pfd()
	{
		return _0024vv;
	}

	public IPropertiesCalculaterPool _0024qfd()
	{
		return _0024Vv;
	}

	public List<int> _0024rdd(BattleCamp p1)
	{
		return m_compAssist._0024rdd(p1);
	}

	public int _0024Rdd(BattleCamp p1)
	{
		return m_compAssist._0024Rdd(p1);
	}

	public bool _0024sdd(BattleCamp p1, int p2, ControllerId p3, out int p4)
	{
		return m_compAssist._0024sdd(p1, p2, p3, out p4);
	}

	public bool _0024Sdd(ControllerId p1, int p2, out int p3)
	{
		return m_compAssist._0024Sdd(p1, p2, out p3);
	}

	public bool _0024tdd(BattleCamp p1, int p2)
	{
		return m_compAssist._0024tdd(p1, p2);
	}

	public bool _0024Tdd(BattleCamp p1, int p2, out int p3, out List<int> p4)
	{
		return m_compAssist._0024Tdd(p1, p2, out p3, out p4);
	}

	public int _0024udd(ControllerId p1)
	{
		return m_compAssist._0024udd(p1);
	}

	public bool _0024Qfd()
	{
		return m_compTeamVote._0024Qfd();
	}

	public TeamQuitVoteInfo _0024rfd()
	{
		return m_compTeamVote._0024rfd();
	}

	public bool _0024Rfd(ControllerId p1, out int p2)
	{
		return m_compTeamVote._0024Rfd(p1, out p2);
	}

	public bool _0024sfd(ControllerId p1, out int p2)
	{
		return m_compTeamVote._0024sfd(p1, out p2);
	}

	public bool _0024Sfd(ControllerId p1, TeamVoteStatus p2, out int p3)
	{
		return m_compTeamVote._0024Sfd(p1, p2, out p3);
	}

	public bool _0024tfd(ControllerId p1, out int p2)
	{
		return m_compTeamVote._0024tfd(p1, out p2);
	}

	public bool _0024Tfd()
	{
		return m_compTeamVote._0024Tfd();
	}

	public bool _0024gyA(ControllerId p1)
	{
		return m_compReferee._0024Obd(p1);
	}

	public string _0024GyA()
	{
		return m_compReferee._0024Qbd();
	}

	public string _0024hyA()
	{
		return m_compReferee._0024Rbd();
	}

	public virtual void _0024ufd()
	{
	}

	public uint _0024HyA(ControllerId p1)
	{
		return m_compController._0024NEC(p1);
	}

	public void _0024iyA(ControllerId p1, uint p2)
	{
		m_compController._0024pEC(p1, p2);
	}

	public uint _0024IyA(ControllerId p1)
	{
		return m_compController._0024oEC(p1);
	}

	public uint _0024jyA()
	{
		return m_compController._0024OEC();
	}

	public uint _0024JyA(ControllerId p1)
	{
		return m_compController._0024PEC(p1);
	}

	public void _0024kyA(ControllerId p1, uint p2)
	{
		m_compController._0024QEC(p1, p2);
	}

	public uint _0024KyA(ControllerId p1)
	{
		return m_compController._0024qEC(p1);
	}

	public void _0024lyA(int p1)
	{
		m_compFight._0024IZC(p1);
	}

	public int _0024LyA(ControllerId p1)
	{
		return m_compFight._0024jZC(p1);
	}

	public virtual BattleType _0024HEC()
	{
		return m_compBasicCtx._0024HEC();
	}

	public int _0024iEC(GameInitParamType p1)
	{
		return m_compBasicCtx._0024iEC(p1);
	}

	public Dictionary<GameInitParamType, int> _0024IEC()
	{
		return m_compBasicCtx._0024IEC();
	}

	public virtual int _0024Ufd()
	{
		return 0;
	}

	public bool _0024myA()
	{
		return (_0024Ufd() & 4) > 0;
	}

	public uint _0024MyA()
	{
		return m_playerTeamInputTimeout;
	}

	public DateTime _0024JZC()
	{
		return m_compFight._0024JZC();
	}

	public int _0024nad()
	{
		return m_compFight._0024nad();
	}

	public bool _0024nyA(ControllerId p1, long p2, out int p3)
	{
		if (_0024qWA())
		{
			p3 = 1035;
			return false;
		}
		return m_compFormationSetup._0024wyC(p1, p2, out p3);
	}

	public bool _0024NyA()
	{
		return m_compFormationSetup._0024WyC();
	}

	public List<ControllerId> _0024oyA()
	{
		return m_compFormationSetup._0024xyC();
	}

	public void _0024OyA(long p1)
	{
		m_startTime = p1;
	}

	public long _0024pyA()
	{
		return m_startTime;
	}

	public virtual long _0024vfd()
	{
		return m_startTime;
	}

	public string _0024PyA()
	{
		return m_compRule._0024ubd();
	}

	public BattleCamp _0024qyA()
	{
		return m_compRule._0024Ubd();
	}

	public void _0024QyA(BattleCamp p1)
	{
		m_compRule._0024vbd(p1);
	}

	public bool _0024ryA()
	{
		return m_compBanPick != null;
	}

	public virtual void _0024Vfd(string p1, List<CharInstanceInfo> p2)
	{
	}

	public void _0024RyA(string p1)
	{
		_0024wv.Add(p1);
		_ = BattleStaticVar.isSkippingBattlePerformance;
	}

	public void _0024syA()
	{
		_0024wv.Clear();
	}

	public IEnumerable<string> _0024SyA()
	{
		foreach (string item in _0024wv)
		{
			yield return item;
		}
	}

	public abstract bool _0024BDd();

	public void _0024tyA(int p1, int p2)
	{
		m_compReplay._0024Fdd(p1, p2);
	}

	public int _0024TyA()
	{
		return m_compReplay._0024gdd();
	}

	public int _0024uyA()
	{
		return m_compReplay._0024Gdd();
	}

	public int _0024UyA()
	{
		return m_compReplay._0024hdd();
	}

	public void _0024vyA(int p1, int p2)
	{
		throw new NotImplementedException();
	}

	public int _0024VyA(int p1)
	{
		throw new NotImplementedException();
	}

	public bool _0024cyC(ControllerId p1, int p2, List<int> p3, out int p4)
	{
		if (m_compBanPick == null)
		{
			p4 = 8930;
			return false;
		}
		if (_0024qWA())
		{
			p4 = 1035;
			return false;
		}
		return m_compBanPick._0024cyC(p1, p2, p3, out p4);
	}

	public bool _0024CyC(ControllerId p1, int p2, List<int> p3, long p4, out int p5, ref List<CharInstanceInfo> p6)
	{
		if (m_compBanPick == null)
		{
			p5 = 8930;
			return false;
		}
		if (_0024qWA())
		{
			p5 = 1035;
			return false;
		}
		return m_compBanPick._0024CyC(p1, p2, p3, p4, out p5, ref p6);
	}

	public bool _0024dyC(out ControllerId p1, out int p2, out List<int> p3, out List<CharInstanceInfo> p4)
	{
		if (m_compBanPick == null)
		{
			p1 = ControllerId.ControllerId_None;
			p2 = 0;
			p3 = new List<int>();
			p4 = new List<CharInstanceInfo>();
			return false;
		}
		return m_compBanPick._0024dyC(out p1, out p2, out p3, out p4);
	}

	public int _0024DyC()
	{
		if (m_compBanPick == null)
		{
			return -1;
		}
		return m_compBanPick._0024DyC();
	}

	public IEnumerable<BanPickInfo> _0024eyC(string p1)
	{
		if (m_compBanPick == null)
		{
			yield break;
		}
		foreach (BanPickInfo item in m_compBanPick._0024eyC(p1))
		{
			yield return item;
		}
	}

	public bool _0024EyC(ControllerId p1, bool p2, out int p3)
	{
		if (m_compBanPick == null)
		{
			p3 = 1080;
			return false;
		}
		return m_compBanPick._0024EyC(p1, p2, out p3);
	}

	public bool _0024fyC(ControllerId p1, bool p2, long p3, out int p4)
	{
		if (m_compBanPick == null)
		{
			p4 = 1080;
			return false;
		}
		if (_0024qWA())
		{
			p4 = 1035;
			return false;
		}
		return m_compBanPick._0024fyC(p1, p2, p3, out p4);
	}

	public bool _0024FyC(ControllerId p1, List<int> p2, out int p3)
	{
		if (m_compBanPick == null)
		{
			p3 = 8930;
			return false;
		}
		if (_0024qWA())
		{
			p3 = 1035;
			return false;
		}
		return m_compBanPick._0024FyC(p1, p2, out p3);
	}

	public bool _0024gyC(ControllerId p1, List<int> p2, long p3, out int p4)
	{
		if (m_compBanPick == null)
		{
			p4 = 8930;
			return false;
		}
		if (_0024qWA())
		{
			p4 = 1035;
			return false;
		}
		return m_compBanPick._0024gyC(p1, p2, p3, out p4);
	}

	public string _0024GyC()
	{
		if (m_compBanPick == null)
		{
			return string.Empty;
		}
		return m_compBanPick._0024GyC();
	}

	public bool _0024hyC()
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024hyC();
	}

	public int _0024HyC(ControllerId p1)
	{
		if (m_compBanPick == null)
		{
			return 0;
		}
		return m_compBanPick._0024HyC(p1);
	}

	public bool _0024iyC(ControllerId p1)
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024iyC(p1);
	}

	public Dictionary<int, int> _0024wfd()
	{
		return m_actorId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024Wfd()
	{
		return m_charId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024xfd()
	{
		return m_actorId2HpRemainValue;
	}

	public Dictionary<int, int> _0024wyA()
	{
		return m_charId2HpRemainValue;
	}

	public int _0024Xfd()
	{
		return m_compReferee._0024Kbd();
	}

	public int _0024yfd(string p1)
	{
		return m_compStat._0024yfd(p1);
	}

	public int _0024Yfd(string p1)
	{
		return m_compStat._0024Yfd(p1);
	}

	public IEnumerable<BattleActorChar> _0024zfd()
	{
		return m_compStat._0024zfd();
	}

	public void _0024FEC(bool p1)
	{
		m_compBasicCtx._0024FEC(p1);
	}

	public virtual IEnumerable<CardRecord> _0024EWC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<CardRecord> _0024fWC(int p1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<SouShenCardStat> _0024FWC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardStatList;
	}

	public virtual bool _0024gWC(ControllerId p1, int p2, out int p3)
	{
		p3 = 13851;
		return false;
	}

	public virtual void _0024GWC(ControllerId p1, int p2)
	{
	}

	public virtual void _0024hWC(ControllerId p1, int p2)
	{
	}

	public virtual void _0024HWC(ControllerId p1, int p2)
	{
	}

	public virtual void _0024Zfd(ControllerId p1, int p2)
	{
	}

	public virtual int _0024iWC(ControllerId p1, BattleSouShenCard p2)
	{
		return (int)(long)p2._0024LmA();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024IWC(ControllerId p1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024jWC(ControllerId p1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<int> _0024JWC(ControllerId p1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual List<int> _0024kWC(ControllerId p1, BattleSouShenCard p2)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual IEnumerable<XiyouRelicInfo> _0024KWC()
	{
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	public virtual List<BattleSouShenCard> _0024AWC(ControllerId p1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardList;
	}

	public virtual BattleSouShenCard _0024bWC(ControllerId p1, int p2)
	{
		return null;
	}

	public virtual BattleSouShenCard _0024BWC(ControllerId p1, int p2)
	{
		return null;
	}

	public virtual BattleActorBase _0024cWC(ControllerId p1, int p2)
	{
		return null;
	}

	public virtual int _0024CWC(ControllerId p1)
	{
		return 0;
	}

	public virtual int _0024dWC(ControllerId p1)
	{
		return 0;
	}

	public virtual int _0024DWC(ControllerId p1)
	{
		return 0;
	}

	public virtual void _0024eWC(ControllerId p1, int p2)
	{
	}

	public IEnumerable<int> _0024aFd(string p1, BufSrcType p2)
	{
		return m_compPlayerEnv._0024aFd(p1, p2);
	}

	public ListPool<BattleActorBase> _0024NvC()
	{
		return _0024Uv;
	}

	public void _0024AFd(out List<int> p1)
	{
		m_compStore._0024AFd(out p1);
	}

	public int _0024bFd(int p1)
	{
		return m_compStore._0024bFd(p1);
	}

	public bool _0024BFd(int p1)
	{
		return m_compStore._0024BFd(p1);
	}

	public int _0024cFd()
	{
		return m_compMoralPoint._0024cFd();
	}

	public int _0024CFd()
	{
		return m_compMoralPoint._0024CFd();
	}

	public int _0024dFd()
	{
		return m_compMoralPoint._0024dFd();
	}

	public void _0024DFd(int p1)
	{
		m_compMoralPoint._0024DFd(p1);
	}

	public void _0024eFd(int p1)
	{
		m_compMoralPoint._0024eFd(p1);
	}

	public void _0024EFd(int p1, bool p2)
	{
		m_compMoralPoint._0024RGd(p1, p2);
	}

	public bool _0024fFd()
	{
		return m_compMoralPoint._0024fFd();
	}

	public int _0024FFd()
	{
		return m_compMoralPoint._0024FFd();
	}

	public virtual int _0024gFd()
	{
		return 0;
	}

	public virtual int _0024GFd()
	{
		return 0;
	}

	public virtual int _0024hFd()
	{
		return 0;
	}

	public virtual int _0024HFd()
	{
		return 0;
	}

	public virtual void _0024iFd(bool p1)
	{
	}

	public virtual int _0024IFd(CTriditionalStyleBufType p1)
	{
		return 0;
	}

	public virtual int _0024jFd()
	{
		return 0;
	}

	public virtual List<ConfigDataCTriditionalStyleBufInfo> _0024JFd()
	{
		return null;
	}

	private void _0024kFd()
	{
		_0024Xv = true;
	}

	void IBattleActorEnv._0024Wgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kFd
		this._0024kFd();
	}

	private bool _0024KFd()
	{
		return _0024Xv;
	}

	bool IBattleActorEnv._0024xgd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KFd
		return this._0024KFd();
	}

	private int _0024lFd(string p1, PlayerEnvExtType p2)
	{
		return m_compPlayerEnv._0024VGd(p1, p2);
	}

	int IBattleActorEnv._0024Xgd(string p1, PlayerEnvExtType p2)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lFd
		return this._0024lFd(p1, p2);
	}

	private void _0024LFd(int p1, int p2, int p3, int p4)
	{
		m_compStat._0024yhd(p1, p3, p4);
		m_compStat._0024zhd(p2, p3, p4);
	}

	void IBattleActorEnv._0024ygd(int p1, int p2, int p3, int p4)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LFd
		this._0024LFd(p1, p2, p3, p4);
	}

	public bool _0024WyA()
	{
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_0024HEC());
	}

	public List<ActorSkillBase> _0024xyA(ControllerId p1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer4Actor._0024LVC(p1);
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024KIA();
		}
		return EnumerableEmptyRefs.EmptySkills;
	}
}
