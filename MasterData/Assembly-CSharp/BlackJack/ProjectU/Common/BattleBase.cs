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

	private int? _0024dv;

	[CompilerGenerated]
	private Action _0024Dv;

	private readonly List<BattleActorChar> _0024ev = new List<BattleActorChar>(50);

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

	private BattleTrace _0024Ev;

	private readonly ListPool<BattleGrid> _0024fv = new ListPool<BattleGrid>();

	private readonly ListPool<BattleActorBase> _0024Fv = new ListPool<BattleActorBase>();

	private readonly ListPool<BattleActorChar> _0024gv = new ListPool<BattleActorChar>();

	private readonly IPropertiesCalculaterPool _0024Gv;

	public List<int> m_attackCampInitBattleAssist = new List<int>();

	public List<int> m_defendCampInitBattleAssist = new List<int>();

	protected uint m_formationConfirmTimeout;

	protected uint m_playerTeamInputTimeout;

	protected long m_startTime;

	private readonly List<string> _0024hv = new List<string>();

	protected uint m_teamVoteTimeout;

	protected uint m_teamVoteCD;

	private int _0024Hv;

	private readonly List<TriggerGridObjectsOnStayContext> _0024iv = new List<TriggerGridObjectsOnStayContext>();

	private bool _0024Iv;

	public event Action EventBigBloodBossChanged
	{
		[CompilerGenerated]
		add
		{
			Action action = _0024Dv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dv, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action action = _0024Dv;
			Action action2;
			do
			{
				action2 = action;
				Action value2 = (Action)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024Dv, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	protected BattleBase(IPropertiesCalculaterPool _1 = null)
	{
		if (_1 == null)
		{
			_0024Gv = new PropertiesCalculater.PropertiesCalculaterPoolNoCache();
		}
		else
		{
			_0024Gv = _1;
		}
	}

	public bool _0024YXC(BattleInitInfo _1)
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
		if (!_0024zXC(_1))
		{
			return false;
		}
		return _0024ayC();
	}

	protected virtual bool _0024zXC(BattleInitInfo _1)
	{
		m_compAgent = new BattleCompAgent(this);
		m_compList.Add(m_compAgent);
		m_compBasicCtx = _0024vXC(_1);
		m_compController = _0024iyC();
		m_compProcessQueue = new BattleCompProcessQueue(this);
		m_compMap = _0024MwA();
		m_compActorContainer4Actor = _0024HyC();
		m_compFormationSetup = _0024VXC();
		m_compCutscene = _0024nwA();
		m_compEventTrigger = _0024NwA();
		m_compEventPipe = _0024IyC();
		m_compFight = _0024wXC();
		m_compRule = _0024xXC();
		m_compReferee = _0024jyC();
		m_compRecord = _0024owA();
		m_compSceneActionHandler = _0024JyC();
		m_compEventDispatcher = _0024kyC();
		m_compChoose = _0024KyC();
		m_compAchievement = _0024lyC();
		m_compStat = _0024pwA();
		m_compTreasureBox = _0024OwA();
		m_compAssist = _0024PwA();
		m_compParticularBufProvider = _0024LyC();
		m_compPlayerEnv = _0024myC();
		m_compTeamVote = _0024qwA();
		m_compCondBuf = _0024QwA();
		m_compBanPick = _0024MyC(_1);
		m_compHpInherit = _0024rwA();
		m_compFaBao = _0024WXC();
		m_compStore = _0024RwA();
		m_compMoralPoint = _0024swA();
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
		_0024ZXC();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (comp != null && !comp._0024Fzc())
			{
				DebugUtility._0024Pdb("BattleComp Init Fail " + comp.GetType());
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024ZXC()
	{
	}

	protected virtual bool _0024ayC()
	{
		_0024AyC();
		foreach (IBattleCompBase comp in m_compList)
		{
			if (!comp._0024FqC())
			{
				return false;
			}
		}
		return true;
	}

	protected virtual void _0024AyC()
	{
	}

	public virtual bool _0024byC(BattleRecord _1, bool _1, bool _1)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("replayRecord");
		}
		m_compReplay = new BattleCompReplay(this, _1, _1, _1);
		m_compList.Add(m_compReplay);
		return true;
	}

	public bool _0024LwA(BattleRecord _1, bool _1 = false, bool _1 = true, bool _1 = true, bool _1 = false)
	{
		if (_1 == null)
		{
			throw new ArgumentNullException("rebuildRecord");
		}
		m_compRebuild = _0024hyC(_1, _1, _1, _1, _1);
		m_compList.Add(m_compRebuild);
		return true;
	}

	public virtual bool _0024ByC(bool _1)
	{
		m_compViewSim4Server = new BattleCompViewSim4Server(this);
		if (!m_compViewSim4Server._0024EXC(_1))
		{
			return false;
		}
		m_compList.Add(m_compViewSim4Server);
		return true;
	}

	public void _0024cyC()
	{
		m_started = true;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024gzc();
		}
	}

	protected virtual bool _0024CyC()
	{
		return m_compBasicCtx._0024Fzc();
	}

	protected virtual bool _0024dyC()
	{
		return m_compFormationSetup._0024Fzc();
	}

	public void _0024DyC(uint _1)
	{
		if (!m_started)
		{
			return;
		}
		m_battleDuration += _1;
		foreach (IBattleCompBase comp in m_compList)
		{
			comp._0024Gzc(_1);
		}
	}

	public virtual BattleResultStatInfo _0024eyC()
	{
		BattleResultStatInfo battleResultStatInfo = new BattleResultStatInfo();
		battleResultStatInfo.m_completedAchievementIds.AddRange(m_compAchievement._0024fXC());
		battleResultStatInfo.m_gainedTreasureBoxIds.AddRange(m_compTreasureBox._0024lcd());
		battleResultStatInfo.m_grade = m_compFight._0024hUC();
		foreach (KeyValuePair<string, List<int>> item in m_compFormationSetup._0024SSC())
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
		battleResultStatInfo.m_attackerKillEnemyList.AddRange(m_compStat._0024wBd());
		battleResultStatInfo.m_userId2BattleStatistics = m_compStat._0024xBd();
		battleResultStatInfo.m_npcCharId2BattleStatistics = m_compStat._0024XBd();
		battleResultStatInfo.m_deadAttackerCharIds.AddRange(m_compStat._0024QBd(ControllerId.ControllerId_AttackPlayer0));
		battleResultStatInfo.m_actionCount = BattleResultStatInfo._0024IEb(_0024mwA(), BattleTeamType.TeamA);
		battleResultStatInfo.m_battleTurnCount = m_compFight._0024gUC() + 1;
		battleResultStatInfo.m_battleSceneId = m_battleSceneInfo.ID;
		battleResultStatInfo.m_actorHpRemainWhenBattleEndInfos.AddRange(m_compStat._0024Ecd());
		battleResultStatInfo.m_statWithCondInfos = m_compStat._0024fcd();
		battleResultStatInfo.m_sixXuanXuMaxBattleRate = m_compStat._0024YBd();
		foreach (BattleTeamBase item3 in m_compActorContainer4Actor._0024hqC())
		{
			if (!(item3 is BattleTeamPlayer battleTeamPlayer))
			{
				continue;
			}
			string key = battleTeamPlayer._0024IIA();
			ControllerId controllerId = battleTeamPlayer._0024rHA();
			BattleActorSouShenMonsterRefiner battleActorSouShenMonsterRefiner = _0024BqC(controllerId);
			if (battleActorSouShenMonsterRefiner == null)
			{
				continue;
			}
			PlayerSouShenCardStatistics playerSouShenCardStatistics = new PlayerSouShenCardStatistics();
			playerSouShenCardStatistics.RemainLibCardCount = _0024ZQC(controllerId);
			playerSouShenCardStatistics.MonsterRefinerId = battleActorSouShenMonsterRefiner._0024AHA();
			playerSouShenCardStatistics.MonsterRefinerCharId = battleActorSouShenMonsterRefiner._0024QeC();
			playerSouShenCardStatistics.MonsterRefinerHpPercent = battleActorSouShenMonsterRefiner.GetHpPercent();
			playerSouShenCardStatistics.SkillId2Damage = m_compStat._0024acd(controllerId);
			foreach (SouShenCardStat item4 in _0024CrC())
			{
				if (item4.ControllerId == controllerId)
				{
					playerSouShenCardStatistics.CardStats.Add(item4);
				}
			}
			foreach (KeyValuePair<int, int> item5 in battleTeamPlayer._0024WiA())
			{
				playerSouShenCardStatistics.TeammateAccBuffTotalLayerMap.set_Item(item5.Key, item5.Value);
			}
			BattleCamp battleCamp = battleTeamPlayer._0024QHA();
			CampBattleStatistics campBattleStatistics = m_compStat._0024Dcd((int)battleCamp);
			if (campBattleStatistics != null)
			{
				playerSouShenCardStatistics.MaxSummonActorExistCount = campBattleStatistics.MaxSummonActorExistCount;
				playerSouShenCardStatistics.PlaceFacilityCount = Enumerable.Count(campBattleStatistics.PlacedFacilityActorIdSet);
				foreach (KeyValuePair<int, int> item6 in campBattleStatistics.GuardAttackTriggerTimesPerTurn)
				{
					playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn = Math.Max(item6.Value, playerSouShenCardStatistics.GuardAttackTriggerTimesOneTurn);
				}
				playerSouShenCardStatistics.CoDefendTriggerTimes = campBattleStatistics.GuardTriggerTimes;
				playerSouShenCardStatistics.MonsterRefinerSpellUseCount = battleActorSouShenMonsterRefiner._0024dHA();
				playerSouShenCardStatistics.MillingCardCount = campBattleStatistics.MillingCardCount;
			}
			BattleActorDeadInfo battleActorDeadInfo = m_compStat._0024dcd(battleActorSouShenMonsterRefiner._0024QeC());
			if (battleActorDeadInfo != null && battleActorDeadInfo.m_killSourceInfo != null)
			{
				playerSouShenCardStatistics.MonsterRefinerKillSourceInfo = battleActorDeadInfo.m_killSourceInfo;
			}
			foreach (BattleActorOnHitInfo item7 in m_compStat._0024Fcd())
			{
				DamageInfo damageInfo = item7.m_damageInfo;
				if (damageInfo.m_srcActor != null && damageInfo.m_srcActor._0024KbC()._0024rHA() == controllerId && damageInfo.m_damgeType == DamageInfo.DamageType.Absolute)
				{
					playerSouShenCardStatistics.TotalAbsoluteDamage += (ulong)damageInfo.m_damage;
				}
			}
			foreach (BattleActorOnHealInfo item8 in m_compStat._0024gcd())
			{
				HealInfo healInfo = item8.m_healInfo;
				if (healInfo.m_srcActor != null && healInfo.m_srcActor._0024KbC()._0024rHA() == controllerId)
				{
					playerSouShenCardStatistics.TotalHeal += (ulong)healInfo.m_heal;
				}
			}
			battleResultStatInfo.m_souShenCardStat.set_Item(key, playerSouShenCardStatistics);
		}
		foreach (BattleActorChar item9 in m_compActorContainer4Actor._0024NqC())
		{
			battleResultStatInfo.m_actorSnapshotInfos.Add(item9._0024TbC());
		}
		return battleResultStatInfo;
	}

	public BattleTrace _0024EyC()
	{
		return _0024Ev;
	}

	public void _0024fyC()
	{
		_0024Ev = new BattleTrace();
	}

	public string _0024FyC()
	{
		return m_compFight._0024zUC();
	}

	public BattleRecord _0024mwA()
	{
		return m_compRecord._0024VwC();
	}

	public virtual bool _0024gyC()
	{
		return false;
	}

	public bool _0024GyC()
	{
		return m_started;
	}

	public uint _0024yXC()
	{
		return m_battleDuration;
	}

	protected virtual BattleCompRebuild _0024hyC(BattleRecord _1, bool _1, bool _1, bool _1, bool _1 = false)
	{
		return new BattleCompRebuild(this, _1, _1, _1, _1, _1);
	}

	protected virtual BattleCompBasicCtx _0024vXC(BattleInitInfo _1)
	{
		return new BattleCompBasicCtx(this, m_battleSceneInfo, m_beginInfo, m_timeOutTolerance, m_ctxParams, _1.m_battleParamExts, m_skipPreCutScene, m_skipPostCutScene, m_battleType);
	}

	protected BattleCompMap _0024MwA()
	{
		return new BattleCompMap(this);
	}

	protected virtual BattleCompActorContainer _0024HyC()
	{
		return new BattleCompActorContainer(this);
	}

	protected virtual BattleCompController _0024iyC()
	{
		return new BattleCompController(this);
	}

	protected abstract BattleCompFormationSetupBase _0024VXC();

	protected BattleCompCutscene _0024nwA()
	{
		return new BattleCompCutscene(this);
	}

	protected BattleCompEventTrigger _0024NwA()
	{
		return new BattleCompEventTrigger(this, m_eventTriggerIds);
	}

	protected virtual BattleCompEventPipe _0024IyC()
	{
		return new BattleCompEventPipe(this);
	}

	protected abstract BattleCompFightBase _0024wXC();

	protected virtual BattleCompRuleBase _0024xXC()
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

	protected virtual BattleCompReferee _0024jyC()
	{
		return new BattleCompReferee(this);
	}

	protected BattleCompRecord _0024owA()
	{
		return new BattleCompRecord(this);
	}

	protected virtual BattleCompSceneActionHandler _0024JyC()
	{
		return new BattleCompSceneActionHandler(this);
	}

	protected virtual BattleCompEventDispatcher _0024kyC()
	{
		return new BattleCompEventDispatcher(this);
	}

	protected virtual BattleCompChoose _0024KyC()
	{
		return new BattleCompChoose(this);
	}

	protected virtual BattleCompAchievement _0024lyC()
	{
		return new BattleCompAchievement(this, m_completedAchievementIds);
	}

	protected BattleCompTreasureBox _0024OwA()
	{
		return new BattleCompTreasureBox(this, m_gainedTreasureBoxIds);
	}

	protected BattleCompStat _0024pwA()
	{
		return new BattleCompStat(this);
	}

	protected BattleCompAssist _0024PwA()
	{
		return new BattleCompAssist(this, m_attackCampInitBattleAssist, m_defendCampInitBattleAssist);
	}

	protected virtual BattleCompParticularBufProvider _0024LyC()
	{
		return new BattleCompParticularBufProvider(this, m_attackCampParticularBufInfos, m_defendCampParticularBufInfos);
	}

	protected virtual BattleCompPlayerEnv _0024myC()
	{
		return new BattleCompPlayerEnv(this, m_playerEnvironmentInfos);
	}

	protected BattleCompTeamVote _0024qwA()
	{
		return new BattleCompTeamVote(this, m_teamVoteTimeout, m_teamVoteCD, this);
	}

	protected BattleCompCondBuf _0024QwA()
	{
		return new BattleCompCondBuf(this);
	}

	protected virtual IBattleCompBanPick _0024MyC(BattleInitInfo _1)
	{
		return null;
	}

	protected BattleCompHpInherit _0024rwA()
	{
		return new BattleCompHpInherit(this, m_actorId2HpRemainPercent, m_charId2HpRemainPercent, m_actorId2HpRemainValue, m_charId2HpRemainValue);
	}

	protected virtual IBattleCompFaBao _0024WXC()
	{
		return new BattleCompFaBao(this);
	}

	protected IBattleCompStore _0024RwA()
	{
		int num = _0024YYC();
		ConfigDataBattleSceneStoreInfo configDataBattleSceneStoreInfo = ConfigDataLoader.Instance.GetConfigDataBattleSceneStoreInfo(num);
		if (configDataBattleSceneStoreInfo == null || configDataBattleSceneStoreInfo.StoreId == 0)
		{
			return new BattleCompStoreFake(this);
		}
		return new BattleCompStore(this, configDataBattleSceneStoreInfo.StoreId);
	}

	protected IBattleCompMoralePoint _0024swA()
	{
		int num = _0024YYC();
		ConfigDataBattleSceneMoraleInfo moraleInitConfig = ConfigDataLoader.Instance.GetMoraleInitConfig(num);
		if (moraleInitConfig == null)
		{
			return new BattleCompMoralePointFake(this);
		}
		return new BattleCompMoralePoint(this, moraleInitConfig);
	}

	public IBattleCompBasicCtx _0024nyC()
	{
		return m_compBasicCtx;
	}

	public IBattleCompController _0024NyC()
	{
		return m_compController;
	}

	public IBattleCompProcessQueue _0024oyC()
	{
		return m_compProcessQueue;
	}

	public IBattleCompMap _0024OyC()
	{
		return m_compMap;
	}

	public IBattleCompActorContainer _0024pyC()
	{
		return m_compActorContainer4Actor;
	}

	public IBattleCompFormationSetupBase _0024PyC()
	{
		return m_compFormationSetup;
	}

	public IBattleCompCutscene _0024qyC()
	{
		return m_compCutscene;
	}

	public IBattleCompEventTrigger _0024QyC()
	{
		return m_compEventTrigger;
	}

	public IBattleCompEventPipe _0024ryC()
	{
		return m_compEventPipe;
	}

	public IBattleCompFightBase _0024RyC()
	{
		return m_compFight;
	}

	public IBattleCompRule _0024syC()
	{
		return m_compRule;
	}

	public IBattleCompReferee _0024SyC()
	{
		return m_compReferee;
	}

	public IBattleCompRecord _0024tyC()
	{
		return m_compRecord;
	}

	public IBattleCompSceneActionHandler _0024TyC()
	{
		return m_compSceneActionHandler;
	}

	public IBattleCompEventDispatcher _0024uyC()
	{
		return m_compEventDispatcher;
	}

	public IBattleCompReplay _0024UyC()
	{
		return m_compReplay;
	}

	public IBattleCompRebuild _0024vyC()
	{
		return m_compRebuild;
	}

	public void _0024VyC()
	{
		m_compRebuild = null;
	}

	public IBattleCompChoose _0024wyC()
	{
		return m_compChoose;
	}

	public IBattleCompAchievement _0024WyC()
	{
		return m_compAchievement;
	}

	public IBattleCompTreasureBox _0024xyC()
	{
		return m_compTreasureBox;
	}

	public IBattleCompStat _0024XyC()
	{
		return m_compStat;
	}

	public IBattleCompAssist _0024yyC()
	{
		return m_compAssist;
	}

	public IBattleCompTeamVote _0024YyC()
	{
		return m_compTeamVote;
	}

	public IBattleCompBanPick _0024zyC()
	{
		return m_compBanPick;
	}

	public virtual IBattleCompSouShenCardGroup _0024ZyC()
	{
		return null;
	}

	public virtual IBattleCompSouShenBattleEventPipe _0024aYC()
	{
		return null;
	}

	public IBattleCompHpInherit _0024AYC()
	{
		return m_compHpInherit;
	}

	public IBattleCompFaBao _0024bYC()
	{
		return m_compFaBao;
	}

	public IBattleCompPlayerEnv _0024BYC()
	{
		return m_compPlayerEnv;
	}

	public IBattleCompParticularBufProvider _0024cYC()
	{
		return m_compParticularBufProvider;
	}

	public IBattleCompMoralePoint _0024CYC()
	{
		return m_compMoralPoint;
	}

	public virtual IBattleCompExploreLevel _0024dYC()
	{
		return null;
	}

	public virtual IBattleCompSelectBuf _0024DYC()
	{
		return null;
	}

	public bool _0024SwA(string[] _1)
	{
		return m_compAgent._0024nXC(_1);
	}

	public ConfigDataBattleSceneInfo _0024eYC()
	{
		return m_compBasicCtx._0024hzc();
	}

	public int _0024twA()
	{
		return _0024dv ?? _0024eYC().BigBloodBossId;
	}

	public void _0024TwA(int _1)
	{
		_0024dv = _1;
		if (_0024Dv != null)
		{
			_0024Dv();
		}
	}

	public void _0024EYC(BattleActorChar _1, ActorSkillBase _1, DamageInfo _1, bool _1, bool _1)
	{
		m_compFight._0024iuC(_1, _1, _1, _1, _1);
	}

	public uint _0024uwA()
	{
		return m_compBasicCtx._0024Hzc();
	}

	public bool _0024UwA()
	{
		return m_compBasicCtx._0024izc();
	}

	public int _0024vwA()
	{
		return m_compBasicCtx._0024Nzc();
	}

	public int _0024VwA(ControllerId _1)
	{
		return m_compFormationSetup._0024USC(_1);
	}

	public bool _0024wwA()
	{
		return m_compFight._0024fvC();
	}

	public bool _0024WwA()
	{
		return m_compFight._0024fuC();
	}

	public bool _0024Uzc(ControllerId _1)
	{
		return m_compController._0024Uzc(_1);
	}

	public void _0024vzc(ControllerId _1, bool _1)
	{
		m_compController._0024vzc(_1, _1);
	}

	private Dijkstra _0024fYC()
	{
		return m_compMap._0024iZc();
	}

	Dijkstra IBattleActorEnv._0024Qad()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $fYC
		return this._0024fYC();
	}

	public BattleGrid _0024nUc(int _1, int _1)
	{
		return m_compMap._0024EZc(_1, _1);
	}

	public BattleGrid _0024xwA(Grid2D _1)
	{
		return m_compMap._0024fZc(_1);
	}

	public IEnumerable<BattleGrid> _0024FYC(Grid2D _1, int _1)
	{
		return m_compMap._0024FZc(_1, _1);
	}

	public BattleGrid[,] _0024gYC()
	{
		return m_compMap._0024GZc();
	}

	public IEnumerable<BattleGrid> _0024NUc()
	{
		return m_compMap._0024hZc();
	}

	public ListPool<BattleGrid> _0024oUc()
	{
		return _0024lZC();
	}

	public IEnumerable<BattleGrid> _0024GYC(int _1)
	{
		return m_compMap._0024HZc(_1);
	}

	public bool _0024hYC()
	{
		return m_compMap._0024MZc();
	}

	public List<BattleGrid> _0024HYC()
	{
		return m_compMap._0024OZc();
	}

	public BattleFogVisualFieldRuleType _0024iYC()
	{
		return m_compMap._0024NZc();
	}

	public bool _0024IYC(int _1)
	{
		return m_compFight._0024rwC(_1);
	}

	private void _0024jYC(IBattleMapChangeObserver _1)
	{
		m_compFight._0024RwC(_1);
	}

	void IBattleActorEnv._0024sad(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jYC
		this._0024jYC(_1);
	}

	private void _0024JYC(IBattleMapChangeObserver _1)
	{
		m_compFight._0024swC(_1);
	}

	void IBattleActorEnv._0024Sad(IBattleMapChangeObserver _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $JYC
		this._0024JYC(_1);
	}

	private void _0024kYC(BattleActorBase _1, BattleGrid _1)
	{
		m_compMap._0024daC(_1, _1);
	}

	void IBattleActorEnv._0024tad(BattleActorBase _1, BattleGrid _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kYC
		this._0024kYC(_1, _1);
	}

	private bool _0024KYC()
	{
		return _0024Hv <= 0;
	}

	bool IBattleActorEnv._0024Tad()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KYC
		return this._0024KYC();
	}

	private void _0024lYC(bool _1)
	{
		if (_1)
		{
			if (_0024Hv > 0)
			{
				_0024Hv--;
			}
		}
		else
		{
			_0024Hv++;
		}
	}

	void IBattleActorEnv._0024uad(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lYC
		this._0024lYC(_1);
	}

	private void _0024LYC(BattleGrid _1, BattleActorChar _1, bool _1)
	{
		if (_1 != null && _1 != null)
		{
			_0024iv.Add(new TriggerGridObjectsOnStayContext
			{
				m_grid = _1,
				m_actor = _1,
				m_actionEnd = _1
			});
		}
	}

	void IBattleActorEnv._0024Uad(BattleGrid _1, BattleActorChar _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LYC
		this._0024LYC(_1, _1, _1);
	}

	private void _0024mYC()
	{
		while (_0024iv.Count > 0 && _0024Hv <= 0)
		{
			TriggerGridObjectsOnStayContext triggerGridObjectsOnStayContext = _0024iv.get_Item(0);
			_0024iv.RemoveAt(0);
			if (_0024XwA(triggerGridObjectsOnStayContext))
			{
				triggerGridObjectsOnStayContext.m_grid._0024IH(triggerGridObjectsOnStayContext.m_actor, triggerGridObjectsOnStayContext.m_actionEnd);
			}
		}
	}

	void IBattleActorEnv._0024vad()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $mYC
		this._0024mYC();
	}

	private bool _0024XwA(TriggerGridObjectsOnStayContext _1)
	{
		if (_1 == null || _1.m_grid == null || _1.m_actor == null)
		{
			return false;
		}
		if (_1.m_actor._0024QbC() || _1.m_actor._0024sEC())
		{
			return false;
		}
		return _1.m_actor._0024CI(_1.m_grid);
	}

	private void _0024MYC(BattleActorBase _1)
	{
		m_compMap._0024eaC(_1);
	}

	void IBattleActorEnv._0024wad(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $MYC
		this._0024MYC(_1);
	}

	private void _0024nYC()
	{
		m_compMap._0024EaC();
	}

	void IBattleActorEnv._0024Wad()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $nYC
		this._0024nYC();
	}

	private void _0024NYC(BattleActorBase _1)
	{
		m_compMap._0024FaC(_1);
	}

	void IBattleActorEnv._0024xad(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NYC
		this._0024NYC(_1);
	}

	private BattleGrid _0024oYC(BattleActorBase _1)
	{
		return m_compMap._0024faC(_1);
	}

	BattleGrid IBattleActorEnv._0024Xad(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oYC
		return this._0024oYC(_1);
	}

	private void _0024OYC(BattleActorBase _1, bool _1)
	{
		m_compMap._0024DaC(_1, _1);
	}

	void IBattleActorEnv._0024Vad(BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OYC
		this._0024OYC(_1, _1);
	}

	private void _0024pYC(IActorBufOnCharacterMove _1)
	{
		m_compMap._0024gaC(_1);
	}

	void IBattleActorEnv._0024yad(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pYC
		this._0024pYC(_1);
	}

	private void _0024PYC(IActorBufOnCharacterMove _1)
	{
		m_compMap._0024GaC(_1);
	}

	void IBattleActorEnv._0024Yad(IActorBufOnCharacterMove _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PYC
		this._0024PYC(_1);
	}

	private void _0024qYC(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compFight._0024wUC(_1);
	}

	void IBattleActorEnv._0024zad(ActorBufCreateAreaBySelfLocation _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qYC
		this._0024qYC(_1);
	}

	private void _0024QYC(ActorBufCreateAreaBySelfLocation _1)
	{
		m_compFight._0024WUC(_1);
	}

	void IBattleActorEnv._0024Zad(ActorBufCreateAreaBySelfLocation _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QYC
		this._0024QYC(_1);
	}

	private void _0024rYC()
	{
		m_compMap._0024haC();
	}

	void IBattleActorEnv._0024aAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rYC
		this._0024rYC();
	}

	public int _0024ywA()
	{
		int num = 0;
		foreach (BattleTeamBase item in m_compActorContainer4Actor._0024hqC())
		{
			if (item is BattleTeamPlayer)
			{
				num++;
			}
		}
		return num;
	}

	public List<BattleTeamBase> _0024hqC()
	{
		return m_compActorContainer4Actor._0024hqC();
	}

	public IEnumerable<BattleTeamBase> _0024HqC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024HqC(_1);
	}

	public BattleActorBase _0024LqC(int _1, bool _1 = false)
	{
		return m_compActorContainer4Actor._0024LqC(_1, _1);
	}

	public BattleActorChar _0024mqC(int _1, bool _1 = false)
	{
		return m_compActorContainer4Actor._0024mqC(_1, _1);
	}

	public BattleActorBase _0024RYC(int _1)
	{
		return m_compActorContainer4Actor._0024LqC(_1);
	}

	public IEnumerable<BattleActorChar> _0024MqC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024MqC(_1);
	}

	public List<int> _0024qSC(ControllerId _1)
	{
		return m_compFormationSetup._0024qSC(_1);
	}

	public IList<int> _0024QSC(string _1)
	{
		return m_compFormationSetup._0024QSC(_1);
	}

	public int _0024rSC(string _1)
	{
		return m_compFormationSetup._0024rSC(_1);
	}

	public int _0024RSC(ControllerId _1)
	{
		return m_compFormationSetup._0024RSC(_1);
	}

	public FormationPlayerInfo _0024sSC(ControllerId _1)
	{
		return m_compFormationSetup._0024sSC(_1);
	}

	public PlayerTeamBattleFormationInfo _0024StC(ControllerId _1)
	{
		return m_compFormationSetup._0024StC(_1);
	}

	public IEnumerable<ControllerId> _0024YSC(BattleCamp _1)
	{
		return m_compFormationSetup._0024YSC(_1);
	}

	public string _0024zSC(ControllerId _1)
	{
		return m_compFormationSetup._0024zSC(_1);
	}

	public bool _0024ZSC(ControllerId _1, Dictionary<int, int> _1, out int _1)
	{
		return m_compFormationSetup._0024ZSC(_1, _1, out _1);
	}

	public List<int> _0024atC(ControllerId _1)
	{
		return m_compFormationSetup._0024atC(_1);
	}

	public void _0024YwA(string _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1, List<CharInstanceInfo> _1)
	{
		List<CharInstanceInfo> list = new List<CharInstanceInfo>(_1);
		list.AddRange(_1);
		m_compFormationSetup._0024AtC(_1, list, _1);
		if (m_compBanPick != null)
		{
			m_compBanPick._0024HSC(_1, _1, _1, _1);
		}
	}

	public CharInstanceInfo _0024ctC(BattleActorBase _1)
	{
		return m_compFormationSetup._0024ctC(_1);
	}

	public bool _0024ZtC(ControllerId _1, int _1)
	{
		return m_compFormationSetup._0024ZtC(_1, _1);
	}

	public SBSectHuanShouBattleInstanceInfo _0024aTC(ControllerId _1)
	{
		return m_compFormationSetup._0024aTC(_1);
	}

	public PlayerTeamBattleFormationInfo.HuanShouItem _0024ATC(ControllerId _1)
	{
		return m_compFormationSetup._0024ATC(_1);
	}

	public bool _0024bTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		return m_compFormationSetup._0024bTC(_1, _1, out _1);
	}

	public bool _0024BTC(ControllerId _1, PlayerTeamBattleFormationInfo.HuanShouItem _1, out int _1)
	{
		return m_compFormationSetup._0024BTC(_1, _1, out _1);
	}

	public bool _0024cTC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024cTC(_1, out _1);
	}

	public bool _0024CTC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024CTC(_1, out _1);
	}

	public List<BattleActorChar> _0024nqC()
	{
		return m_compActorContainer4Actor._0024nqC();
	}

	public List<BattleActorChar> _0024NqC()
	{
		return m_compActorContainer4Actor._0024NqC();
	}

	public List<BattleActorChar> _0024oqC(bool _1 = false)
	{
		return m_compActorContainer4Actor._0024oqC(_1);
	}

	public List<BattleActorChar> _0024sYC(ActorBufAura _1)
	{
		_0024ev.Clear();
		foreach (BattleActorChar item in m_compActorContainer4Actor._0024oqC())
		{
			if (item._0024dCC() && item._0024CcC(_1) != null)
			{
				_0024ev.Add(item);
			}
		}
		return _0024ev;
	}

	public BattleActorChar _0024RqC(Grid2D _1)
	{
		return m_compMap._0024fZc(_1)?._0024jH();
	}

	public BattleActorFacilitie _0024sqC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024sqC(_1);
	}

	public BattleActorGroundBuf _0024SqC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024SqC(_1);
	}

	public BattleActorWeatherBuf _0024tqC(Grid2D _1)
	{
		return m_compActorContainer4Actor._0024tqC(_1);
	}

	public BattleTeamBase _0024IqC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024IqC(_1);
	}

	public BattleTeamBase _0024jqC(BattleTeamType _1)
	{
		return m_compActorContainer4Actor._0024jqC(_1);
	}

	public BattleTeamBase _0024JqC(int _1)
	{
		return m_compActorContainer4Actor._0024JqC(_1);
	}

	public BattleTeamBase _0024kqC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024kqC(_1);
	}

	public IEnumerable<BattleTeamBase> _0024KqC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024KqC(_1);
	}

	public int _0024lqC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024lqC(_1);
	}

	public BattleTeamPlayer _0024WqC(string _1)
	{
		return m_compActorContainer4Actor._0024WqC(_1);
	}

	public BattleCamp _0024xqC(string _1)
	{
		return m_compActorContainer4Actor._0024xqC(_1);
	}

	public BattleActorSouShenMonsterRefiner _0024BqC(ControllerId _1)
	{
		return m_compActorContainer4Actor._0024BqC(_1);
	}

	public bool _0024CtC()
	{
		return m_compFormationSetup._0024CtC();
	}

	public bool _0024dtC()
	{
		return m_compFormationSetup._0024dtC();
	}

	public bool _0024DtC(ControllerId _1)
	{
		return m_compFormationSetup._0024DtC(_1);
	}

	public List<ConfActorPose> _0024etC()
	{
		return m_compFormationSetup._0024etC();
	}

	public List<ConfActorPose> _0024EtC()
	{
		return m_compFormationSetup._0024EtC();
	}

	public List<ConfActorPose> _0024ftC(ControllerId _1)
	{
		return m_compFormationSetup._0024ftC(_1);
	}

	public bool _0024zwA()
	{
		return m_compFormationSetup._0024FtC();
	}

	public bool _0024gtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024GtC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024gtC(_1, _1, _1, out _1);
	}

	public bool _0024GtC(ControllerId _1, CharInstanceInfo _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024GtC(_1, _1, _1, out _1);
	}

	public bool _0024itC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024ItC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024itC(_1, _1, _1, out _1);
	}

	public bool _0024ItC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024ItC(_1, _1, _1, out _1);
	}

	public bool _0024jtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024jtC(_1, _1, _1, out _1);
	}

	public bool _0024JtC(BattleTeamBase _1, int _1, Grid2D _1, out int _1)
	{
		if (!m_compFormationSetup._0024jtC(_1, _1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024JtC(_1, _1, _1, out _1);
	}

	public bool _0024ktC(ControllerId _1, int _1, out int _1)
	{
		if (!_0024KtC(_1, _1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024ktC(_1, _1, out _1);
	}

	public bool _0024KtC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024KtC(_1, _1, out _1);
	}

	public bool _0024ZwA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFormationSetup._0024ktC(_1, _1, out _1);
	}

	public bool _0024ltC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024ltC(_1, _1, _1, out _1);
	}

	public bool _0024LtC(ControllerId _1, FaBaoInstanceInfo _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024LtC(_1, _1, _1, out _1);
	}

	public bool _0024mtC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024mtC(_1, _1, out _1);
	}

	public bool _0024MtC(ControllerId _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024MtC(_1, _1, out _1);
	}

	public bool _0024ntC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024ntC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024NtC(ControllerId _1, int _1, int _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024NtC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024otC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024otC(_1, _1, _1, out _1);
	}

	public bool _0024OtC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024OtC(_1, _1, _1, out _1);
	}

	public List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024rPC(ControllerId _1)
	{
		return m_compFormationSetup._0024rPC(_1);
	}

	public bool _0024ptC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024ptC(_1, _1, _1, out _1);
	}

	public bool _0024PtC(ControllerId _1, int _1, int _1, out int _1)
	{
		return m_compFormationSetup._0024PtC(_1, _1, _1, out _1);
	}

	public bool _0024YtC(IBattleActorChar _1)
	{
		return m_compFormationSetup._0024YtC(_1);
	}

	public bool _0024ztC(IBattleActorChar _1)
	{
		return m_compFormationSetup._0024ztC(_1);
	}

	public bool _0024aWA(IBattleActorChar _1)
	{
		return m_compBasicCtx._0024hzc().CharActorSetups.Find((BattleSceneActorSetupInfo battleSceneActorSetupInfo) => battleSceneActorSetupInfo.CharacterId == _1._0024QeC() && battleSceneActorSetupInfo.ActorId == _1._0024EbC())?.UseCharConfInstanceData ?? false;
	}

	public bool _0024qtC(ControllerId _1, out int _1)
	{
		if (!m_compFormationSetup._0024QtC(_1, out _1))
		{
			return false;
		}
		return m_compFormationSetup._0024qtC(_1, out _1);
	}

	public bool _0024lSC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024lSC(_1, out _1);
	}

	public bool _0024LSC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024LSC(_1, out _1);
	}

	public bool _0024QtC(ControllerId _1, out int _1)
	{
		return m_compFormationSetup._0024QtC(_1, out _1);
	}

	public List<int> _0024rtC(string _1)
	{
		return m_compFormationSetup._0024rtC(_1);
	}

	public bool _0024AWA()
	{
		return m_compReferee._0024jVC();
	}

	public bool _0024bWA()
	{
		return m_compFight._0024fUC();
	}

	public bool _0024BWA()
	{
		return m_compFight._0024FUC();
	}

	public FightCtx _0024SYC()
	{
		return m_compFight._0024oUC();
	}

	public MovePassThroughInfo _0024tYC()
	{
		return m_compFight._0024OUC();
	}

	public BattleActorWeatherBuf _0024TYC()
	{
		return m_compFight._0024pUC();
	}

	public void _0024uYC(BattleActorWeatherBuf _1)
	{
		m_compFight._0024PUC(_1);
	}

	public BattleActorEnclosureBuf _0024UYC()
	{
		return m_compFight._0024qUC();
	}

	public void _0024vYC(BattleActorEnclosureBuf _1)
	{
		m_compFight._0024QUC(_1);
	}

	public ActorSkillBase _0024VYC()
	{
		return m_compFight._0024FvC();
	}

	private void _0024wYC(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024pqC(_1);
	}

	void IBattleActorEnv._0024fAd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wYC
		this._0024wYC(_1);
	}

	private void _0024WYC(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024PqC(_1);
	}

	void IBattleActorEnv._0024FAd(BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WYC
		this._0024WYC(_1);
	}

	private List<BattleActorBase> _0024xYC()
	{
		return m_compActorContainer4Actor._0024qqC();
	}

	List<BattleActorBase> IBattleActorEnv._0024gAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $xYC
		return this._0024xYC();
	}

	private void _0024XYC(List<int> _1)
	{
		m_compSceneActionHandler._0024UwC(_1);
	}

	void IBattleActorEnv._0024sAd(List<int> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XYC
		this._0024XYC(_1);
	}

	public virtual void _0024yYC(int _1)
	{
	}

	public int _0024YYC()
	{
		return m_battleSceneInfo.ID;
	}

	public BattleTeamType? _0024zYC()
	{
		return m_compReferee._0024JVC();
	}

	public int _0024gUC()
	{
		return m_compFight._0024gUC();
	}

	public int _0024GUC()
	{
		return m_compFight._0024GUC();
	}

	public int _0024hUC()
	{
		return m_compFight._0024hUC();
	}

	public int _0024HUC()
	{
		return m_compFight._0024HUC();
	}

	public int _0024IuC(BattleActorChar _1)
	{
		return m_compFight._0024IuC(_1);
	}

	public int _0024juC(BattleActorChar _1)
	{
		return m_compFight._0024juC(_1);
	}

	public int _0024JuC(BattleActorChar _1, out List<int> _1)
	{
		return m_compFight._0024JuC(_1, out _1);
	}

	public int _0024kuC(BattleActorChar _1, ActorSkillBase _1, BattleGrid _1, BattleGrid _1, out List<int> _1)
	{
		return m_compFight._0024kuC(_1, _1, _1, _1, out _1);
	}

	public bool _0024nuC(BattleActorChar _1)
	{
		return m_compFight._0024nuC(_1);
	}

	public int _0024KuC()
	{
		return m_compFight._0024KuC();
	}

	public List<LingMaiDamageRateInfo> _0024luC()
	{
		return m_compFight._0024luC();
	}

	public List<int> _0024LuC()
	{
		return m_compFight._0024LuC();
	}

	public int _0024OuC(int _1)
	{
		bool _2;
		return _0024puC(_1, out _2);
	}

	public int _0024puC(int _1, out bool _1)
	{
		return m_compFight._0024puC(_1, out _1);
	}

	public bool _0024iUC(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024iUC(_1, _1, out _1);
	}

	public bool _0024IUC(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024IUC(_1, _1, _1, out _1);
	}

	public IEnumerable<BattleGrid> _0024jUC(ControllerId _1, int _1)
	{
		return m_compFight._0024jUC(_1, _1);
	}

	public int _0024JUC(ControllerId _1)
	{
		return m_compFight._0024JUC(_1);
	}

	public bool _0024RuC(ControllerId _1, int _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024RuC(_1, _1, out _1, out _1);
	}

	public bool _0024suC(ControllerId _1, int _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024suC(_1, _1, _1, out _1, out _1);
	}

	public IEnumerable<Grid2D> _0024SuC(ControllerId _1, int _1, Grid2D _1)
	{
		return m_compFight._0024SuC(_1, _1, _1);
	}

	public bool _0024tuC(ControllerId _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024tuC(_1, out _1, out _1);
	}

	public bool _0024TuC(ControllerId _1, Grid2D _1, out int _1, out List<Grid2D> _1)
	{
		return m_compFight._0024TuC(_1, _1, out _1, out _1);
	}

	public bool _0024ZuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024ZuC(_1, _1, _1, out _1);
	}

	public IEnumerable<Grid2D> _0024uuC(ControllerId _1, Grid2D _1)
	{
		return m_compFight._0024uuC(_1, _1);
	}

	public bool _0024UuC(ControllerId _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024UuC(_1, _1, _1, out _1);
	}

	public int _0024vuC(ControllerId _1, int _1)
	{
		return m_compFight._0024vuC(_1, _1);
	}

	public int _0024VuC(ControllerId _1)
	{
		return m_compFight._0024VuC(_1);
	}

	public FightCmd _0024wuC(ControllerId _1, BattleActorChar _1)
	{
		return m_compFight._0024wuC(_1, _1);
	}

	public virtual void _0024ZYC(ControllerId _1, IEnumerable<int> _1)
	{
	}

	private bool _0024azC(BattleTeamBase _1, int _1, out int _1)
	{
		return m_compFight._0024quC(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024PAd(BattleTeamBase _1, int _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $azC
		return this._0024azC(_1, _1, out _1);
	}

	public virtual void _0024AzC(ControllerId _1)
	{
	}

	private IBattlePlayerCardGroupEnv _0024bzC()
	{
		return _0024ZyC();
	}

	IBattlePlayerCardGroupEnv IBattleActorEnv._0024qAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bzC
		return this._0024bzC();
	}

	public virtual List<int> _0024BzC(ControllerId _1, int _1, ConfigDataSouShenEffectInfo _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	private IEnumerable<int> _0024czC(ControllerId _1)
	{
		return m_compPlayerEnv._0024sbd(_1);
	}

	IEnumerable<int> IBattleActorEnv._0024QAd(ControllerId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $czC
		return this._0024czC(_1);
	}

	public int _0024qPC(ControllerId _1)
	{
		return m_compFormationSetup._0024qPC(_1);
	}

	public int _0024QPC(ControllerId _1, FaBaoCustomizeType _1)
	{
		return m_compFormationSetup._0024QPC(_1, _1);
	}

	private List<PlayerTeamBattleFormationInfo.ReInforceItem> _0024CzC(ControllerId _1)
	{
		return m_compFormationSetup._0024rPC(_1);
	}

	List<PlayerTeamBattleFormationInfo.ReInforceItem> IBattleTeamEnv._0024rPC(ControllerId _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CzC
		return this._0024CzC(_1);
	}

	private void _0024dzC(BattleCamp _1, List<int> _1, bool _1)
	{
		m_compAssist._0024sXC(_1, _1, _1);
	}

	void IBattleTeamEnv._0024RPC(BattleCamp _1, List<int> _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $dzC
		this._0024dzC(_1, _1, _1);
	}

	public void _0024UtC(List<CharInstanceInfo> _1, int _1)
	{
		m_compFormationSetup._0024UtC(_1, _1);
	}

	public List<CharInstanceInfo> _0024vtC()
	{
		return m_compFormationSetup._0024vtC();
	}

	public CharInstanceInfo _0024VtC(int _1)
	{
		return m_compFormationSetup._0024VtC(_1);
	}

	public int _0024wtC()
	{
		return m_compFormationSetup._0024wtC();
	}

	public int _0024WtC()
	{
		return m_compFormationSetup._0024WtC();
	}

	public int _0024xtC()
	{
		return m_compFormationSetup._0024xtC();
	}

	private bool _0024DzC(BattleActorBase _1, List<int> _1, out int _1)
	{
		return m_compStore._0024Jcd(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024rAd(BattleActorBase _1, List<int> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DzC
		return this._0024DzC(_1, _1, out _1);
	}

	private bool _0024ezC(BattleActorBase _1, List<int> _1, out int _1)
	{
		return m_compStore._0024kcd(_1, _1, out _1);
	}

	bool IBattleActorEnv._0024RAd(BattleActorBase _1, List<int> _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ezC
		return this._0024ezC(_1, _1, out _1);
	}

	public int _0024EzC(ControllerId _1)
	{
		return _0024ArC(_1);
	}

	public void _0024fzC(ControllerId _1, int _1)
	{
		_0024brC(_1, _1);
	}

	public BattleTeamBase _0024FzC()
	{
		return m_compFight._0024KUC();
	}

	public BattleActorBase _0024gzC()
	{
		return m_compFight._0024lUC();
	}

	public void _0024GzC(BattleActorChar _1)
	{
		m_compFight._0024LUC(_1);
	}

	public void _0024hzC(BattleActorBase _1, SkillTypeEnum _1, int _1, bool _1)
	{
		m_compFight._0024sUC(_1, _1, _1, _1);
	}

	public void _0024HzC(BattleActorBase _1, CharacterEquipType _1, int _1)
	{
		m_compFight._0024SUC(_1, _1, _1);
	}

	public void _0024izC(BattleActorBase _1, CharacterEquipType _1)
	{
		m_compFight._0024tUC(_1, _1);
	}

	public void _0024IzC(BattleActorBase _1)
	{
		m_compFight._0024TUC(_1);
	}

	public bool _0024jzC()
	{
		if (m_compRebuild != null)
		{
			return m_compBasicCtx._0024ozc();
		}
		return false;
	}

	public bool _0024JzC()
	{
		if (m_compRebuild != null)
		{
			return m_compRebuild._0024vxC();
		}
		return true;
	}

	public bool _0024cWA()
	{
		return m_compReplay != null;
	}

	private BattleActorChar _0024kzC()
	{
		return m_compFight._0024pwC();
	}

	BattleActorChar IBattleActorEnv._0024GAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $kzC
		return this._0024kzC();
	}

	private void _0024KzC(BattleActorChar _1)
	{
		m_compFight._0024PwC(_1);
	}

	void IBattleActorEnv._0024hAd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KzC
		this._0024KzC(_1);
	}

	private BattleActorChar _0024lzC()
	{
		return m_compFight._0024qwC();
	}

	BattleActorChar IBattleActorEnv._0024HAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $lzC
		return this._0024lzC();
	}

	private void _0024LzC(BattleActorChar _1)
	{
		m_compFight._0024QwC(_1);
	}

	void IBattleActorEnv._0024iAd(BattleActorChar _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $LzC
		this._0024LzC(_1);
	}

	public void _0024mzC(BattleActorChar _1)
	{
		m_compFight._0024rUC(_1);
	}

	public void _0024MzC(BattleActorChar _1)
	{
		m_compFight._0024RUC(_1);
	}

	public void _0024nzC(BattleActorChar _1)
	{
		m_compFight._0024uUC(_1);
	}

	private void _0024NzC()
	{
		m_compFight._0024UUC();
	}

	void IBattleActorEnv._0024IAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NzC
		this._0024NzC();
	}

	private void _0024ozC()
	{
		m_compFight._0024vUC();
	}

	void IBattleActorEnv._0024jAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ozC
		this._0024ozC();
	}

	private void _0024OzC()
	{
		m_compFight._0024VUC();
	}

	void IBattleActorEnv._0024JAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $OzC
		this._0024OzC();
	}

	private void _0024pzC()
	{
		m_compFight._0024xUC();
	}

	void IBattleActorEnv._0024kAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $pzC
		this._0024pzC();
	}

	private SkillCastPreview _0024PzC()
	{
		return m_compFight._0024evC();
	}

	SkillCastPreview IBattleActorEnv._0024KAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $PzC
		return this._0024PzC();
	}

	private void _0024qzC(SkillCastPreview _1)
	{
		m_compFight._0024EvC(_1);
	}

	void IBattleActorEnv._0024lAd(SkillCastPreview _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $qzC
		this._0024qzC(_1);
	}

	private void _0024QzC(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
	{
		m_compMap._0024SZc(_1, _1, _1, _1, _1, _1);
	}

	void IBattleActorEnv._0024LAd(int _1, IEnumerable<BattleGrid> _1, BattleActorChar _1, ActorSkillBase _1, BattleDir? _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $QzC
		this._0024QzC(_1, _1, _1, _1, _1, _1);
	}

	private void _0024rzC()
	{
		foreach (BattleActorChar item in _0024nqC())
		{
			item._0024iBC();
		}
	}

	void IBattleActorEnv._0024mAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $rzC
		this._0024rzC();
	}

	private bool _0024RzC(ControllerId _1, BattleActorBase _1)
	{
		return m_compPlayerEnv._0024rbd(_1, _1);
	}

	bool IBattleActorEnv._0024MAd(ControllerId _1, BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $RzC
		return this._0024RzC(_1, _1);
	}

	public void _0024CWA(BattleViewProcessType _1)
	{
		m_compFight._0024gvC(_1);
	}

	public bool _0024szC()
	{
		return m_compFight._0024YuC();
	}

	public void _0024SzC(int _1, FightCmd _1)
	{
		m_compFight._0024GvC(_1);
	}

	public void _0024dWA(ActionProcess _1)
	{
		m_compProcessQueue._0024CZc(_1);
	}

	public bool _0024DWA()
	{
		return m_compProcessQueue._0024BZc();
	}

	public BattleActorChar _0024eWA()
	{
		return m_compFight._0024HvC();
	}

	public bool _0024EWA(ControllerId _1, int _1, out int _1)
	{
		if (!_0024FWA())
		{
			_1 = 1009;
			return false;
		}
		return m_compFight._0024ivC(_1, _1, out _1);
	}

	public bool _0024fWA(ControllerId _1, int _1)
	{
		if (!_0024FWA())
		{
			return false;
		}
		return m_compFight._0024IvC(_1, _1);
	}

	private bool _0024FWA()
	{
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			return true;
		}
		if (m_compChoose._0024ebd())
		{
			return false;
		}
		if (_0024UwA())
		{
			return false;
		}
		return true;
	}

	public bool _0024gWA(ControllerId _1, int _1)
	{
		return m_compFight._0024jvC(_1, _1);
	}

	public bool _0024GWA(ControllerId _1, int _1, Grid2D _1)
	{
		return m_compFight._0024JvC(_1, _1, _1);
	}

	public bool _0024hWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		return m_compFight._0024kvC(_1, _1, _1, _1, _1, _1, out _1, _1, _1);
	}

	public bool _0024HWA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024lvC(_1, _1, _1, _1: false, out _1);
	}

	public bool _0024iWA(ControllerId _1, int _1, Grid2D _1, bool _1, out int _1)
	{
		return m_compFight._0024lvC(_1, _1, _1, _1, out _1);
	}

	public bool _0024IWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024LvC(_1, _1, _1, _1, _1, out _1);
	}

	public void _0024jWA(ControllerId _1, bool _1)
	{
		m_compFight._0024MvC(_1, _1);
	}

	public bool _0024JWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024kWA(battleActorBase, _1: true, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024pCC(_1);
		_1 = 0;
		return true;
	}

	private bool _0024kWA(BattleActorBase _1, bool _1, int _1, out int _1)
	{
		if (!_1._0024VCC(_1, _1, out _1))
		{
			return false;
		}
		return true;
	}

	public bool _0024KWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (battleActorBase._0024OCC().FirstOrDefault((int num) => num == _1) == 0)
		{
			_1 = 3207;
			return false;
		}
		battleActorBase._0024qCC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024lWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024kWA(battleActorBase, _1: false, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024SCC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024LWA(ControllerId _1, int _1, int _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (battleActorBase._0024sCC().FirstOrDefault((int num) => num == _1) == 0)
		{
			_1 = 3207;
			return false;
		}
		battleActorBase._0024TCC(_1);
		_1 = 0;
		return true;
	}

	public bool _0024mWA(ControllerId _1, int _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024MWA(battleActorBase, _1, _1, out _1))
		{
			return false;
		}
		if (!_0024NWA(_1, _1, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024Ti(_1, _1);
		_1 = 0;
		return true;
	}

	private bool _0024MWA(BattleActorBase _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public bool _0024nWA(ControllerId _1, int _1, CharacterEquipType _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (_0024oWA(battleActorBase))
		{
			_1 = 1044;
			return false;
		}
		battleActorBase._0024ui(_1);
		_1 = 0;
		return true;
	}

	public bool _0024NWA(ControllerId _1, CharacterEquipType _1, InstanceBagItem _1, out int _1)
	{
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024KqC(_1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024MHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024oWA(item2) && item2._0024Ui(_1, _1))
			{
				item2._0024ui(_1);
			}
		}
		_1 = 0;
		return true;
	}

	private bool _0024oWA(BattleActorBase _1)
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

	public bool _0024OWA(ControllerId _1, int _1, long _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (_0024oWA(battleActorBase))
		{
			_1 = 1044;
			return false;
		}
		battleActorBase._0024Vi(_1);
		_1 = 0;
		return true;
	}

	public bool _0024pWA(ControllerId _1, int _1, int _1, SoulItemInfo _1, out int _1)
	{
		BattleActorBase battleActorBase = m_compActorContainer4Actor._0024LqC(_1);
		if (battleActorBase == null)
		{
			_1 = 1026;
			return false;
		}
		if (battleActorBase._0024KbC()._0024rHA() != _1)
		{
			_1 = 1044;
			return false;
		}
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		if (!_0024TWA(battleActorBase, _1, _1, out _1))
		{
			return false;
		}
		battleActorBase._0024vi(_1, _1);
		_1 = 0;
		return true;
	}

	public bool _0024PWA(ControllerId _1, long _1, out int _1)
	{
		if (_0024dtC())
		{
			_1 = 1046;
			return false;
		}
		IEnumerable<BattleTeamBase> enumerable = m_compActorContainer4Actor._0024KqC(_1);
		List<BattleActorBase> list = new List<BattleActorBase>();
		foreach (BattleTeamBase item in enumerable)
		{
			list.AddRange(item._0024MHA());
		}
		foreach (BattleActorBase item2 in list)
		{
			if (!_0024oWA(item2) && item2._0024wi(_1) != null)
			{
				item2._0024Vi(_1);
			}
		}
		_1 = 0;
		return true;
	}

	public bool _0024qWA(ControllerId _1, int _1, Grid2D _1, out int _1)
	{
		if (!_0024FWA())
		{
			_1 = 1009;
			return false;
		}
		return m_compFight._0024nvC(_1, _1, _1, out _1);
	}

	public virtual bool _0024tzC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		return m_compFormationSetup._0024btC(_1, _1, _1, out _1);
	}

	public bool _0024QWA(ControllerId _1, int _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024WuC(_1, _1, _1, _1, _1, out _1);
	}

	public bool _0024rWA(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024xuC(_1, _1, out _1);
	}

	public bool _0024RWA(ControllerId _1, int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		return m_compFight._0024XuC(_1, _1, _1, _1, out _1);
	}

	public bool _0024sWA(ControllerId _1, int _1, out int _1)
	{
		return m_compFight._0024yuC(_1, _1, out _1);
	}

	public bool _0024SWA(ControllerId _1, Grid2D _1, Grid2D _1, int _1, out int _1)
	{
		return m_compFight._0024zuC(_1, _1, _1, _1, out _1);
	}

	public bool _0024tWA(ControllerId _1, string _1, out int _1)
	{
		return m_compFight._0024TvC(_1, _1, out _1);
	}

	private bool _0024TWA(BattleActorBase _1, int _1, SoulItemInfo _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public void _0024uWA(IBattleEventListener _1)
	{
		m_compEventDispatcher._0024SxC(_1);
	}

	public void _0024UWA(IBattleEventListener _1)
	{
		m_compEventDispatcher._0024txC(_1);
	}

	public void _0024vWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024ZwC(_1);
	}

	public void _0024VWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024aWC(_1);
	}

	public void _0024wWA(Action _1)
	{
		m_compEventDispatcher._0024AWC(_1);
	}

	public void _0024WWA(Action _1)
	{
		m_compEventDispatcher._0024bWC(_1);
	}

	public void _0024xWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024BWC(_1);
	}

	public void _0024XWA(Action<Battle4CutScene> _1)
	{
		m_compEventDispatcher._0024cWC(_1);
	}

	public void _0024yWA(Action _1)
	{
		m_compEventDispatcher._0024CWC(_1);
	}

	public void _0024YWA(Action _1)
	{
		m_compEventDispatcher._0024dWC(_1);
	}

	public void _0024zWA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024DWC(_1);
	}

	public void _0024ZWA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024eWC(_1);
	}

	public void _0024axA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compEventDispatcher._0024EWC(_1);
	}

	public void _0024AxA(Action<List<BattleCompFormationSetupBase.PlayerAndTeam>> _1)
	{
		m_compEventDispatcher._0024fWC(_1);
	}

	public void _0024bxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024FWC(_1);
	}

	public void _0024BxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024gWC(_1);
	}

	public void _0024cxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024CxC(_1);
	}

	public void _0024CxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024dxC(_1);
	}

	public void _0024dxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024ExC(_1);
	}

	public void _0024DxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024FxC(_1);
	}

	public void _0024exA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024fxC(_1);
	}

	public void _0024ExA(Action<BattleTeamBase> _1)
	{
		m_compEventDispatcher._0024GxC(_1);
	}

	public void _0024fxA(Action<BattleTeamBase> _1)
	{
		m_compEventDispatcher._0024hxC(_1);
	}

	public void _0024FxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024HxC(_1);
	}

	public void _0024gxA(Action<BattleTeamPlayer> _1)
	{
		m_compEventDispatcher._0024ixC(_1);
	}

	public void _0024GxA(Action _1)
	{
		m_compEventDispatcher._0024IxC(_1);
	}

	public void _0024hxA(Action _1)
	{
		m_compEventDispatcher._0024jxC(_1);
	}

	public void _0024HxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024JxC(_1);
	}

	public void _0024ixA(Action<bool> _1)
	{
		m_compEventDispatcher._0024kxC(_1);
	}

	public void _0024IxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024KxC(_1);
	}

	public void _0024jxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024lxC(_1);
	}

	public void _0024JxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024LxC(_1);
	}

	public void _0024kxA(Action<bool> _1)
	{
		m_compEventDispatcher._0024mxC(_1);
	}

	public void _0024KxA(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		m_compEventDispatcher._0024MxC(_1);
	}

	public void _0024lxA(Action<BattleTeamBase, BattleTeamType, bool> _1)
	{
		m_compEventDispatcher._0024nxC(_1);
	}

	public void _0024LxA(Action<BattleTeamBase, bool> _1)
	{
		m_compEventDispatcher._0024NxC(_1);
	}

	public void _0024mxA(Action<BattleTeamBase, bool> _1)
	{
		m_compEventDispatcher._0024oxC(_1);
	}

	public void _0024MxA(Action<BattleRecord, bool> _1)
	{
		m_compEventDispatcher._0024OxC(_1);
	}

	public void _0024nxA(Action<BattleRecord, bool> _1)
	{
		m_compEventDispatcher._0024pxC(_1);
	}

	public void _0024NxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024PxC(_1);
	}

	public void _0024oxA(Action<BattleRecord> _1)
	{
		m_compEventDispatcher._0024qxC(_1);
	}

	public void _0024OxA(Action<BattleActorBase, List<ActionProcess>> _1)
	{
		m_compEventDispatcher._0024QxC(_1);
	}

	public void _0024pxA(Action<BattleActorBase, List<ActionProcess>> _1)
	{
		m_compEventDispatcher._0024rxC(_1);
	}

	public void _0024PxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024KWC(_1);
	}

	public void _0024qxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024lWC(_1);
	}

	public void _0024QxA(Action<TeamQuitVoteInfo> _1)
	{
		m_compEventDispatcher._0024OWC(_1);
	}

	public void _0024rxA(Action<TeamQuitVoteInfo> _1)
	{
		m_compEventDispatcher._0024pWC(_1);
	}

	public void _0024RxA(Action<ControllerId, GiveUpType> _1)
	{
		m_compEventDispatcher._0024PWC(_1);
	}

	public void _0024sxA(Action<ControllerId, GiveUpType> _1)
	{
		m_compEventDispatcher._0024qWC(_1);
	}

	public void _0024SxA(Action _1)
	{
		m_compEventDispatcher._0024QWC(_1);
	}

	public void _0024txA(Action _1)
	{
		m_compEventDispatcher._0024rWC(_1);
	}

	public void _0024TxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024RWC(_1);
	}

	public void _0024uxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024sWC(_1);
	}

	public void _0024UxA(Action _1)
	{
		m_compEventDispatcher._0024SWC(_1);
	}

	public void _0024vxA(Action _1)
	{
		m_compEventDispatcher._0024tWC(_1);
	}

	public void _0024VxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024TWC(_1);
	}

	public void _0024wxA(Action<ControllerId, bool> _1)
	{
		m_compEventDispatcher._0024uWC(_1);
	}

	public void _0024WxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024UWC(_1);
	}

	public void _0024xxA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024vWC(_1);
	}

	public void _0024XxA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024VWC(_1);
	}

	public void _0024yxA(Action<ControllerId, BattleType, List<CharInstanceInfo>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024wWC(_1);
	}

	public void _0024YxA(Action<long, uint> _1)
	{
		m_compEventDispatcher._0024WWC(_1);
	}

	public void _0024zxA(Action<long, uint> _1)
	{
		m_compEventDispatcher._0024xWC(_1);
	}

	public void _0024ZxA(Action<ControllerId, long> _1)
	{
		m_compEventDispatcher._0024XWC(_1);
	}

	public void _0024aXA(Action<ControllerId, long> _1)
	{
		m_compEventDispatcher._0024yWC(_1);
	}

	public void _0024AXA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024YWC(_1);
	}

	public void _0024bXA(Action<ControllerId> _1)
	{
		m_compEventDispatcher._0024zWC(_1);
	}

	public void _0024BXA(Action _1)
	{
		m_compEventDispatcher._0024ZWC(_1);
	}

	public void _0024cXA(Action _1)
	{
		m_compEventDispatcher._0024axC(_1);
	}

	public void _0024CXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024AxC(_1);
	}

	public void _0024dXA(Action<ControllerId, List<int>, List<CharInstanceInfo>> _1)
	{
		m_compEventDispatcher._0024bxC(_1);
	}

	public bool _0024DXA(int _1, int _1, int _1 = 0)
	{
		return m_compChoose._0024dbd(_1, _1, _1);
	}

	public bool _0024eXA(ControllerId _1, out int _1)
	{
		_1 = 0;
		return true;
	}

	public virtual bool _0024TzC(ControllerId _1, GiveUpType _1, out int _1)
	{
		return m_compFight._0024QTC(_1, _1, out _1);
	}

	public bool _0024EXA()
	{
		return m_compChoose._0024ebd();
	}

	public IEnumerable<int> _0024fXA()
	{
		return m_compAchievement._0024fXC();
	}

	public IEnumerable<int> _0024FXA()
	{
		return m_compTreasureBox._0024Kcd();
	}

	public IEnumerable<int> _0024gXA()
	{
		return m_compTreasureBox._0024lcd();
	}

	public IEnumerable<int> _0024GXA()
	{
		return m_compTreasureBox._0024Lcd();
	}

	public bool _0024hXA()
	{
		return m_compReferee._0024jVC();
	}

	public BattleTeamType? _0024HXA()
	{
		return m_compReferee._0024JVC();
	}

	public virtual void _0024uzC(bool _1)
	{
		throw new NotImplementedException();
	}

	public void _0024Pzc(int _1, bool _1)
	{
		m_compBasicCtx._0024Pzc(_1, _1);
	}

	public bool _0024qzc(int _1)
	{
		return m_compBasicCtx._0024qzc(_1);
	}

	public virtual void _0024UzC(int _1, int _1, int _1, int _1, int _1)
	{
		if (m_compFight._0024avC(_1, (_1 > 0) ? _1 : m_compBasicCtx._0024hzc().DefaultNpcLevel, 0, _1, 0, _1, _1, null, out var _2, out var _))
		{
			m_compProcessQueue._0024Kab(null, _2);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
			m_compFight._0024VUC();
			m_compFight._0024xUC();
		}
	}

	public void _0024iXA(int _1, int _1, int _1, int _1 = 1, int _1 = -1)
	{
		if (m_compFight._0024BvC(_1, 0, 10000, 7, _1, _1, _1, _1, out var _2, out var _, null))
		{
			m_compFight._0024VUC();
			m_compFight._0024xUC();
			m_compProcessQueue._0024Kab(null, _2, 0, 0, null, 0);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
	}

	public void _0024IXA(int _1, int _1, int _1, int _1 = 1, int _1 = -1)
	{
		if (m_compFight._0024cvC(_1, 7, _1, _1, _1, _1, out var _2, out var _, null))
		{
			m_compProcessQueue._0024Kab(null, _2, 0, 0, null, 0);
			m_compProcessQueue._0024bab();
			m_compProcessQueue._0024AZc();
		}
	}

	public void _0024jXA(int _1, int _1, int _1, int _1, int _1, BattleActorChar _1)
	{
		BattleGrid battleGrid = m_compMap._0024EZc(_1, _1);
		if (battleGrid == null)
		{
			return;
		}
		BattleActorChar battleActorChar = battleGrid._0024jH();
		if (battleActorChar == null)
		{
			battleActorChar = battleGrid._0024NH();
			if (battleActorChar == null)
			{
				return;
			}
		}
		if (_1 == null)
		{
			_1 = battleActorChar;
		}
		battleActorChar._0024jcC(_1, _1, _1, BufSrcType.None, _1, null, null, null);
		m_compProcessQueue._0024bab();
		m_compProcessQueue._0024AZc();
	}

	private void _0024vzC(Action _1)
	{
		throw new NotImplementedException();
	}

	void IBattleActorEnv._0024Pad(Action _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $vzC
		this._0024vzC(_1);
	}

	private int _0024VzC()
	{
		return m_compMap._0024eZc();
	}

	int IBattleActorEnv._0024qad()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $VzC
		return this._0024VzC();
	}

	private BattleGrid _0024wzC(Grid2D _1)
	{
		return m_compMap._0024fZc(_1);
	}

	BattleGrid IBattleActorEnv._0024rad(Grid2D _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $wzC
		return this._0024wzC(_1);
	}

	private void _0024WzC(Action<BattleGrid> _1)
	{
		m_compMap._0024IZc(_1);
	}

	void IBattleActorEnv._0024Rad(Action<BattleGrid> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $WzC
		this._0024WzC(_1);
	}

	public void _0024xzC()
	{
		m_compActorContainer4Actor._0024BQC();
	}

	private void _0024XzC(FightCmd _1)
	{
		m_compRecord._0024wwC(_1);
	}

	void IBattleActorEnv._0024AAd(FightCmd _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $XzC
		this._0024XzC(_1);
	}

	private bool _0024yzC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1, bool _1)
	{
		return m_compFight._0024avC(_1, (_1 > 0) ? _1 : m_compBasicCtx._0024hzc().DefaultNpcLevel, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1);
	}

	bool IBattleActorEnv._0024bAd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, Dictionary<PropertiesId, Fix64> _1, out BattleActorBase _1, out int _1, BattleActorBase _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $yzC
		return this._0024yzC(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1);
	}

	private bool _0024YzC(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1, Dictionary<PropertiesId, Fix64> _1, bool _1)
	{
		return m_compFight._0024AvC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024BAd(CharInstanceInfo _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1, Dictionary<PropertiesId, Fix64> _1, bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $YzC
		return this._0024YzC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	public void _0024zzC(BattleActorBase _1)
	{
		m_compActorContainer4Actor._0024AQC(_1);
	}

	private bool _0024ZzC(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		return m_compFight._0024cvC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1);
	}

	bool IBattleActorEnv._0024CAd(int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorBase _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $ZzC
		return this._0024ZzC(_1, _1, _1, _1, _1, _1, out _1, out _1, _1);
	}

	private bool _0024aZC(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		return m_compActorContainer4Actor._0024AqC(_1, _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024dAd(BattleDir _1, Grid2D _1, int _1, BattleActorBase _1, BattleActorGroundBuf _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $aZC
		return this._0024aZC(_1, _1, _1, _1, _1);
	}

	private bool _0024AZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024dvC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	bool IBattleActorEnv._0024DAd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $AZC
		return this._0024AZC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	private bool _0024bZC(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024CvC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	bool IBattleActorEnv._0024eAd(BattleActorBase _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $bZC
		return this._0024bZC(_1, _1, _1, _1, _1, _1, _1, out _1, out _1);
	}

	public bool _0024BZC(int _1, BattleTeamBase _1, Grid2D _1, out BattleActorBase _1, out int _1)
	{
		return m_compFight._0024DvC(_1, _1, _1, out _1, out _1);
	}

	private bool _0024cZC(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1, Dictionary<PropertiesId, Fix64> _1)
	{
		return m_compFight._0024BvC(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	bool IBattleActorEnv._0024cAd(int _1, int _1, int _1, int _1, int _1, int _1, int _1, int _1, out BattleActorBase _1, out int _1, BattleActorChar _1, bool _1, Dictionary<PropertiesId, Fix64> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $cZC
		return this._0024cZC(_1, _1, _1, _1, _1, _1, _1, _1, out _1, out _1, _1, _1, _1);
	}

	private void _0024CZC(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		m_compMap._0024KZc(_1, _1);
	}

	void IBattleActorEnv._0024EAd(BattleActorBase _1, IEnumerable<BattleGrid> _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $CZC
		this._0024CZC(_1, _1);
	}

	public void _0024dZC(BattleActorChar _1, Grid2D _1, BattleDir? _1 = null, bool _1 = false, bool _1 = false)
	{
		m_compMap._0024LZc(_1, _1, _1, _1, _1);
	}

	private void _0024DZC(IEnumerator _1)
	{
		m_compFight._0024OwC(_1);
	}

	void IBattleActorEnv._0024nAd(IEnumerator _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $DZC
		this._0024DZC(_1);
	}

	private int _0024eZC(int _1)
	{
		return m_compBasicCtx._0024jzc(_1);
	}

	int IBattleActorEnv._0024NAd(int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $eZC
		return this._0024eZC(_1);
	}

	public int _0024EZC()
	{
		return m_compBasicCtx._0024Jzc();
	}

	public int _0024fZC()
	{
		return m_compBasicCtx._0024Lzc();
	}

	public void _0024JXA(ulong _1)
	{
		m_gameSessionId = _1;
	}

	public ulong _0024FZC()
	{
		return m_gameSessionId;
	}

	public Func<int, int> _0024gZC()
	{
		return m_compBasicCtx._0024Kzc();
	}

	public string _0024GZC()
	{
		return m_compBasicCtx._0024lzc();
	}

	private void _0024hZC(bool _1)
	{
		m_compBasicCtx._0024Mzc(_1);
	}

	void IBattleActorEnv._0024oAd(bool _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $hZC
		this._0024hZC(_1);
	}

	private bool _0024HZC()
	{
		return m_compBasicCtx._0024nzc();
	}

	bool IBattleActorEnv._0024OAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $HZC
		return this._0024HZC();
	}

	public void _0024dZc(ActionProcess _1)
	{
		m_compProcessQueue._0024dZc(_1);
	}

	public void _0024iZC()
	{
		m_compProcessQueue._0024AZc();
	}

	public void _0024kXA()
	{
		m_compProcessQueue._0024bZc();
	}

	private void _0024IZC(BattleEvent _1)
	{
		m_compFight._0024tvC(_1);
	}

	void IBattleActorEnv._0024pAd(BattleEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IZC
		this._0024IZC(_1);
	}

	public void _0024jZC(string _1, bool _1 = false)
	{
		BattleLogManager.Instance.WriteLog(_1);
		if (_1)
		{
			DebugUtility._0024Odb(_1);
		}
	}

	public void _0024JZC(string _1)
	{
		DebugUtility._0024Odb(_1);
	}

	public List<IBufProvider> _0024kZC(BattleActorChar _1)
	{
		List<IBufProvider> list = null;
		List<IBufProvider> list2 = _0024KZC(_1);
		if (list2.Count > 0)
		{
			list = new List<IBufProvider>();
			list.AddRange(list2);
		}
		List<IBufProvider> list3 = m_compParticularBufProvider._0024obd(_1);
		if (list3.Count > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(list3);
		}
		IEnumerable<IBufProvider> enumerable = m_compPlayerEnv._0024Pbd(_1);
		if (enumerable.Count() > 0)
		{
			if (list == null)
			{
				list = new List<IBufProvider>();
			}
			list.AddRange(enumerable);
		}
		List<IBufProvider> list4 = m_compCondBuf._0024ibd(_1);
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

	public List<IBufProvider> _0024KZC(BattleActorChar _1)
	{
		return m_compAssist._0024RXC(_1);
	}

	public ListPool<BattleGrid> _0024lZC()
	{
		return _0024fv;
	}

	public ListPool<BattleActorChar> _0024LZC()
	{
		return _0024gv;
	}

	public IPropertiesCalculaterPool _0024mZC()
	{
		return _0024Gv;
	}

	public List<int> _0024oXC(BattleCamp _1)
	{
		return m_compAssist._0024oXC(_1);
	}

	public int _0024OXC(BattleCamp _1)
	{
		return m_compAssist._0024OXC(_1);
	}

	public bool _0024pXC(BattleCamp _1, int _1, ControllerId _1, out int _1)
	{
		return m_compAssist._0024pXC(_1, _1, _1, out _1);
	}

	public bool _0024PXC(ControllerId _1, int _1, out int _1)
	{
		return m_compAssist._0024PXC(_1, _1, out _1);
	}

	public bool _0024qXC(BattleCamp _1, int _1)
	{
		return m_compAssist._0024qXC(_1, _1);
	}

	public bool _0024QXC(BattleCamp _1, int _1, out int _1, out List<int> _1)
	{
		return m_compAssist._0024QXC(_1, _1, out _1, out _1);
	}

	public int _0024rXC(ControllerId _1)
	{
		return m_compAssist._0024rXC(_1);
	}

	public bool _0024MZC()
	{
		return m_compTeamVote._0024MZC();
	}

	public TeamQuitVoteInfo _0024nZC()
	{
		return m_compTeamVote._0024nZC();
	}

	public bool _0024NZC(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024NZC(_1, out _1);
	}

	public bool _0024oZC(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024oZC(_1, out _1);
	}

	public bool _0024OZC(ControllerId _1, TeamVoteStatus _1, out int _1)
	{
		return m_compTeamVote._0024OZC(_1, _1, out _1);
	}

	public bool _0024pZC(ControllerId _1, out int _1)
	{
		return m_compTeamVote._0024pZC(_1, out _1);
	}

	public bool _0024PZC()
	{
		return m_compTeamVote._0024PZC();
	}

	public bool _0024KXA(ControllerId _1)
	{
		return m_compReferee._0024LVC(_1);
	}

	public string _0024lXA()
	{
		return m_compReferee._0024NVC();
	}

	public string _0024LXA()
	{
		return m_compReferee._0024OVC();
	}

	public virtual void _0024qZC()
	{
	}

	public uint _0024mXA(ControllerId _1)
	{
		return m_compController._0024Wzc(_1);
	}

	public void _0024MXA(ControllerId _1, uint _1)
	{
		m_compController._0024yzc(_1, _1);
	}

	public uint _0024nXA(ControllerId _1)
	{
		return m_compController._0024xzc(_1);
	}

	public uint _0024NXA()
	{
		return m_compController._0024Xzc();
	}

	public uint _0024oXA(ControllerId _1)
	{
		return m_compController._0024Yzc(_1);
	}

	public void _0024OXA(ControllerId _1, uint _1)
	{
		m_compController._0024Zzc(_1, _1);
	}

	public uint _0024pXA(ControllerId _1)
	{
		return m_compController._0024zzc(_1);
	}

	public void _0024PXA(int _1)
	{
		m_compFight._0024FuC(_1);
	}

	public int _0024qXA(ControllerId _1)
	{
		return m_compFight._0024guC(_1);
	}

	public virtual BattleType _0024Qzc()
	{
		return m_compBasicCtx._0024Qzc();
	}

	public int _0024rzc(GameInitParamType _1)
	{
		return m_compBasicCtx._0024rzc(_1);
	}

	public Dictionary<GameInitParamType, int> _0024Rzc()
	{
		return m_compBasicCtx._0024Rzc();
	}

	public virtual int _0024QZC()
	{
		return 0;
	}

	public bool _0024QXA()
	{
		return (_0024QZC() & 4) > 0;
	}

	public uint _0024rXA()
	{
		return m_playerTeamInputTimeout;
	}

	public DateTime _0024GuC()
	{
		return m_compFight._0024GuC();
	}

	public int _0024kUC()
	{
		return m_compFight._0024kUC();
	}

	public bool _0024RXA(ControllerId _1, long _1, out int _1)
	{
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compFormationSetup._0024tSC(_1, _1, out _1);
	}

	public bool _0024sXA()
	{
		return m_compFormationSetup._0024TSC();
	}

	public List<ControllerId> _0024SXA()
	{
		return m_compFormationSetup._0024uSC();
	}

	public void _0024tXA(long _1)
	{
		m_startTime = _1;
	}

	public long _0024TXA()
	{
		return m_startTime;
	}

	public virtual long _0024rZC()
	{
		return m_startTime;
	}

	public string _0024uXA()
	{
		return m_compRule._0024rVC();
	}

	public BattleCamp _0024UXA()
	{
		return m_compRule._0024RVC();
	}

	public void _0024vXA(BattleCamp _1)
	{
		m_compRule._0024sVC(_1);
	}

	public bool _0024VXA()
	{
		return m_compBanPick != null;
	}

	public virtual void _0024RZC(string _1, List<CharInstanceInfo> _1)
	{
	}

	public void _0024wXA(string _1)
	{
		_0024hv.Add(_1);
		_ = BattleStaticVar.isSkippingBattlePerformance;
	}

	public void _0024WXA()
	{
		_0024hv.Clear();
	}

	public IEnumerable<string> _0024xXA()
	{
		foreach (string item in _0024hv)
		{
			yield return item;
		}
	}

	public abstract bool _0024XXC();

	public void _0024XXA(int _1, int _1)
	{
		m_compReplay._0024CXC(_1, _1);
	}

	public int _0024yXA()
	{
		return m_compReplay._0024dXC();
	}

	public int _0024YXA()
	{
		return m_compReplay._0024DXC();
	}

	public int _0024zXA()
	{
		return m_compReplay._0024eXC();
	}

	public void _0024ZXA(int _1, int _1)
	{
		throw new NotImplementedException();
	}

	public int _0024ayA(int _1)
	{
		throw new NotImplementedException();
	}

	public bool _0024zsC(ControllerId _1, int _1, List<int> _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024zsC(_1, _1, _1, out _1);
	}

	public bool _0024ZsC(ControllerId _1, int _1, List<int> _1, long _1, out int _1, ref List<CharInstanceInfo> _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024ZsC(_1, _1, _1, _1, out _1, ref _1);
	}

	public bool _0024aSC(out ControllerId _1, out int _1, out List<int> _1, out List<CharInstanceInfo> _1)
	{
		if (m_compBanPick == null)
		{
			_1 = ControllerId.ControllerId_None;
			_1 = 0;
			_1 = new List<int>();
			_1 = new List<CharInstanceInfo>();
			return false;
		}
		return m_compBanPick._0024aSC(out _1, out _1, out _1, out _1);
	}

	public int _0024ASC()
	{
		if (m_compBanPick == null)
		{
			return -1;
		}
		return m_compBanPick._0024ASC();
	}

	public IEnumerable<BanPickInfo> _0024bSC(string _1)
	{
		if (m_compBanPick == null)
		{
			yield break;
		}
		foreach (BanPickInfo item in m_compBanPick._0024bSC(_1))
		{
			yield return item;
		}
	}

	public bool _0024BSC(ControllerId _1, bool _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 1080;
			return false;
		}
		return m_compBanPick._0024BSC(_1, _1, out _1);
	}

	public bool _0024cSC(ControllerId _1, bool _1, long _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 1080;
			return false;
		}
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024cSC(_1, _1, _1, out _1);
	}

	public bool _0024CSC(ControllerId _1, List<int> _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024CSC(_1, _1, out _1);
	}

	public bool _0024dSC(ControllerId _1, List<int> _1, long _1, out int _1)
	{
		if (m_compBanPick == null)
		{
			_1 = 8930;
			return false;
		}
		if (_0024UwA())
		{
			_1 = 1035;
			return false;
		}
		return m_compBanPick._0024dSC(_1, _1, _1, out _1);
	}

	public string _0024DSC()
	{
		if (m_compBanPick == null)
		{
			return string.Empty;
		}
		return m_compBanPick._0024DSC();
	}

	public bool _0024eSC()
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024eSC();
	}

	public int _0024ESC(ControllerId _1)
	{
		if (m_compBanPick == null)
		{
			return 0;
		}
		return m_compBanPick._0024ESC(_1);
	}

	public bool _0024fSC(ControllerId _1)
	{
		if (m_compBanPick == null)
		{
			return false;
		}
		return m_compBanPick._0024fSC(_1);
	}

	public Dictionary<int, int> _0024sZC()
	{
		return m_actorId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024SZC()
	{
		return m_charId2HpRemainPercent;
	}

	public Dictionary<int, int> _0024tZC()
	{
		return m_actorId2HpRemainValue;
	}

	public Dictionary<int, int> _0024AyA()
	{
		return m_charId2HpRemainValue;
	}

	public int _0024TZC()
	{
		return m_compReferee._0024HVC();
	}

	public int _0024uZC(string _1)
	{
		return m_compStat._0024uZC(_1);
	}

	public int _0024UZC(string _1)
	{
		return m_compStat._0024UZC(_1);
	}

	public IEnumerable<BattleActorChar> _0024vZC()
	{
		return m_compStat._0024vZC();
	}

	public void _0024Ozc(bool _1)
	{
		m_compBasicCtx._0024Ozc(_1);
	}

	public virtual IEnumerable<CardRecord> _0024BrC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<CardRecord> _0024crC(int _1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardRecordList;
	}

	public virtual IEnumerable<SouShenCardStat> _0024CrC()
	{
		return EnumerableEmptyRefs.EmptySouShenCardStatList;
	}

	public virtual bool _0024drC(ControllerId _1, int _1, out int _1)
	{
		_1 = 13851;
		return false;
	}

	public virtual void _0024DrC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024erC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024ErC(ControllerId _1, int _1)
	{
	}

	public virtual void _0024VZC(ControllerId _1, int _1)
	{
	}

	public virtual int _0024frC(ControllerId _1, BattleSouShenCard _1)
	{
		return (int)(long)_1._0024rLA();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024FrC(ControllerId _1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<SouShenCardDebugInfo> _0024grC(ControllerId _1)
	{
		return Enumerable.Empty<SouShenCardDebugInfo>();
	}

	public virtual IEnumerable<int> _0024GrC(ControllerId _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual List<int> _0024hrC(ControllerId _1, BattleSouShenCard _1)
	{
		return EnumerableEmptyRefs.EmptyListInts;
	}

	public virtual IEnumerable<XiyouRelicInfo> _0024HrC()
	{
		return Enumerable.Empty<XiyouRelicInfo>();
	}

	public virtual List<BattleSouShenCard> _0024XQC(ControllerId _1)
	{
		return EnumerableEmptyRefs.EmptySouShenCardList;
	}

	public virtual BattleSouShenCard _0024yQC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual BattleSouShenCard _0024YQC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual BattleActorBase _0024zQC(ControllerId _1, int _1)
	{
		return null;
	}

	public virtual int _0024ZQC(ControllerId _1)
	{
		return 0;
	}

	public virtual int _0024arC(ControllerId _1)
	{
		return 0;
	}

	public virtual int _0024ArC(ControllerId _1)
	{
		return 0;
	}

	public virtual void _0024brC(ControllerId _1, int _1)
	{
	}

	public IEnumerable<int> _0024wZC(string _1, BufSrcType _1)
	{
		return m_compPlayerEnv._0024wZC(_1, _1);
	}

	public ListPool<BattleActorBase> _0024PPC()
	{
		return _0024Fv;
	}

	public void _0024WZC(out List<int> _1)
	{
		m_compStore._0024WZC(out _1);
	}

	public int _0024xZC(int _1)
	{
		return m_compStore._0024xZC(_1);
	}

	public bool _0024XZC(int _1)
	{
		return m_compStore._0024XZC(_1);
	}

	public int _0024yZC()
	{
		return m_compMoralPoint._0024yZC();
	}

	public int _0024YZC()
	{
		return m_compMoralPoint._0024YZC();
	}

	public int _0024zZC()
	{
		return m_compMoralPoint._0024zZC();
	}

	public void _0024ZZC(int _1)
	{
		m_compMoralPoint._0024ZZC(_1);
	}

	public void _0024aad(int _1)
	{
		m_compMoralPoint._0024aad(_1);
	}

	public void _0024Aad(int _1, bool _1)
	{
		m_compMoralPoint._0024Nbd(_1, _1);
	}

	public bool _0024bad()
	{
		return m_compMoralPoint._0024bad();
	}

	public int _0024Bad()
	{
		return m_compMoralPoint._0024Bad();
	}

	public virtual int _0024cad()
	{
		return 0;
	}

	public virtual int _0024Cad()
	{
		return 0;
	}

	public virtual int _0024dad()
	{
		return 0;
	}

	public virtual int _0024Dad()
	{
		return 0;
	}

	public virtual void _0024ead(bool _1)
	{
	}

	public virtual int _0024Ead(CTriditionalStyleBufType _1)
	{
		return 0;
	}

	public virtual int _0024fad()
	{
		return 0;
	}

	public virtual List<ConfigDataCTriditionalStyleBufInfo> _0024Fad()
	{
		return null;
	}

	private void _0024gad()
	{
		_0024Iv = true;
	}

	void IBattleActorEnv._0024SAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $gad
		this._0024gad();
	}

	private bool _0024Gad()
	{
		return _0024Iv;
	}

	bool IBattleActorEnv._0024tAd()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Gad
		return this._0024Gad();
	}

	private int _0024had(string _1, PlayerEnvExtType _1)
	{
		return m_compPlayerEnv._0024Rbd(_1, _1);
	}

	int IBattleActorEnv._0024TAd(string _1, PlayerEnvExtType _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $had
		return this._0024had(_1, _1);
	}

	private void _0024Had(int _1, int _1, int _1, int _1)
	{
		m_compStat._0024uBd(_1, _1, _1);
		m_compStat._0024vBd(_1, _1, _1);
	}

	void IBattleActorEnv._0024uAd(int _1, int _1, int _1, int _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $Had
		this._0024Had(_1, _1, _1, _1);
	}

	public bool _0024byA()
	{
		return ConfigDataCharacterReInforceInfo.BattleIsSupportReInforce(_0024Qzc());
	}

	public List<ActorSkillBase> _0024ByA(ControllerId _1)
	{
		BattleTeamBase battleTeamBase = m_compActorContainer4Actor._0024IqC(_1);
		if (battleTeamBase != null)
		{
			return battleTeamBase._0024ziA();
		}
		return EnumerableEmptyRefs.EmptySkills;
	}
}
