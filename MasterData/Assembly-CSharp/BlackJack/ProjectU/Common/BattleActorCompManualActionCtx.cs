using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompManualActionCtx(IBattleActorCompOwner p1) : BattleActorCompOpCtx(p1), IBattleActorCompManualActionCtx, IBattleActorComp, ICommonActorComp, IBattleActorManualActionCtx, IBattleActorCompOpCtx
{
	[CompilerGenerated]
	private Action<BattleActorChar> _0024GN;

	protected bool m_isOpen;

	protected int? m_oldMovementPointMax;

	protected List<BattleGrid> m_reachableBattleGridsCache = new List<BattleGrid>();

	protected Dictionary<BattleGrid, int> m_reachableBattleGrid2Cost = new Dictionary<BattleGrid, int>();

	protected List<BattleGridInfo4Move> m_info4MoveCache = new List<BattleGridInfo4Move>();

	protected List<BattleGridInfo4Select> m_info4SelectCache = new List<BattleGridInfo4Select>();

	public event Action<BattleActorChar> EventOnManualActionCtxCancel
	{
		[CompilerGenerated]
		add
		{
			Action<BattleActorChar> action = _0024GN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024GN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024GN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024GN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_compBasicCtx = OwnerChar._0024PtC();
		m_compMoveable = OwnerChar._0024KtC();
		return true;
	}

	public bool _0024NKC()
	{
		return m_isOpen;
	}

	public bool _0024oKC()
	{
		if (m_env._0024wEd())
		{
			DebugUtility._0024VDb("ManualActionCtxOpen IsAnyCommandPending, actorId:{0}", m_compBasicCtx._0024wgC());
			return false;
		}
		if (m_isOpen)
		{
			return true;
		}
		if (!m_compBasicCtx._0024dGC())
		{
			DebugUtility._0024VDb("ManualActionCtxOpen no action chance, actorId:{0}", m_compBasicCtx._0024wgC());
			return false;
		}
		BattleActorChar battleActorChar = m_compBasicCtx._0024cGC()._0024zHA();
		if (battleActorChar != null && battleActorChar != m_owner)
		{
			DebugUtility._0024WDb("ManualActionCtxOpen fail has team member need complete extra action, but not self, actorId:{0}", m_compBasicCtx._0024wgC());
			return false;
		}
		m_isOpen = true;
		return true;
	}

	public bool _0024OKC()
	{
		if (!m_isOpen)
		{
			return false;
		}
		if (m_compGridCtx._0024oGC() != m_compGridCtx._0024OGC())
		{
			DebugUtility._0024VDb("ManualActionCtxCancel curLocation={0} orgLocation={1} actorId={2}", m_compGridCtx._0024oGC()._0024DH().ToString(), m_compGridCtx._0024OGC()._0024DH().ToString(), m_compBasicCtx._0024wgC());
		}
		_0024HsC();
		if (_0024GN != null)
		{
			_0024GN(OwnerChar as BattleActorChar);
		}
		return true;
	}

	public override List<BattleGridInfo4Move> _0024WJC()
	{
		if (!m_isOpen)
		{
			return base._0024WJC();
		}
		if (m_info4MoveCache.Count != 0)
		{
			return m_info4MoveCache;
		}
		_0024bZ();
		return m_info4MoveCache;
	}

	private void _0024bZ()
	{
		if (m_compMoveable == null || m_reachableBattleGridsCache.Count != 0)
		{
			return;
		}
		Grid2D value = m_compGridCtx._0024OGC()._0024DH();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024UqC(value))
		{
			m_reachableBattleGrid2Cost.Add(item.Key, item.Value);
		}
		foreach (BattleGridInfo4Move item2 in m_compMoveable._0024SqC(value))
		{
			m_reachableBattleGridsCache.Add(item2.m_battleGrid);
			m_info4MoveCache.Add(item2);
		}
	}

	private bool _0024BZ(Grid2D p1)
	{
		if (Grid2D._0024hFb(m_compGridCtx._0024OGC()._0024DH(), p1))
		{
			return true;
		}
		if (Grid2D._0024hFb(m_compGridCtx._0024oGC()._0024DH(), p1))
		{
			return true;
		}
		_0024bZ();
		bool flag = false;
		foreach (BattleGrid key in m_reachableBattleGrid2Cost.Keys)
		{
			if (Grid2D._0024hFb(key._0024DH(), p1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			DebugUtility._0024VDb("CanReach failed, cur location:{0}, location:{1}", m_compBasicCtx._0024GGC().ToString(), p1.ToString());
			return false;
		}
		return true;
	}

	public override List<BattleGridInfo4Select> _0024ckC()
	{
		return _0024CkC(m_compSkill._0024MJC());
	}

	public override List<BattleGridInfo4Select> _0024CkC(ActorSkillBase p1)
	{
		if (m_info4SelectCache.Count == 0)
		{
			List<BattleGridInfo4Select> collection = base._0024CkC(p1);
			m_info4SelectCache.AddRange(collection);
		}
		return m_info4SelectCache;
	}

	public bool _0024pKC(Grid2D p1)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeMove location={0} actorId={1}", p1.ToString(), m_compBasicCtx._0024wgC());
		if (!m_isOpen)
		{
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail action ctx not open");
			return false;
		}
		if (!m_compBasicCtx._0024dGC())
		{
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail dot has action chance");
			return false;
		}
		if (m_compAction._0024ikC())
		{
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail move disable");
			return false;
		}
		_0024bZ();
		int num = m_compMoveable._0024vJC();
		if (m_compGridCtx._0024OGC() == null || Grid2D._0024hFb(m_compBasicCtx._0024GGC(), m_compGridCtx._0024OGC()._0024DH()))
		{
			int num2 = m_compMoveable._0024wJC();
			m_compMoveable._0024xJC(num2, $"ManualActionCtxMakeMove movePointMax={num2}");
			if (_0024EZ(p1, p2: true, null, 0, null, p6: true))
			{
				m_oldMovementPointMax = num2;
				return true;
			}
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail MoveImpl fail");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		m_compMoveable._0024xJC(num, $"ManualActionCtxMakeMove oldMovementPoint={num}");
		BattleGrid battleGrid = m_env._0024vFd(p1);
		if (battleGrid == null)
		{
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail dest grid not exist");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		if (!m_reachableBattleGrid2Cost.ContainsKey(battleGrid))
		{
			DebugUtility._0024WDb("ManualActionCtxMakeMove fail dest location not reachable");
			throw new Exception("ManualActionCtxMakeMove fail dest location not reachable");
		}
		int p2 = m_reachableBattleGrid2Cost.get_Item(battleGrid);
		bool flag = _0024EZ(p1, p2: false, m_reachableBattleGridsCache, p2, m_oldMovementPointMax);
		if (flag && m_compGridCtx._0024OGC() != null && Grid2D._0024hFb(p1, m_compGridCtx._0024OGC()._0024DH()))
		{
			m_compMoveable._0024CQC();
		}
		return flag;
	}

	public bool _0024PKC(int p1, Grid2D p2, Grid2D p3, Grid2D p4, out int p5, List<int> p6 = null, bool p7 = false)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeCastSkill skillId={0} moveLocation={1} param1={2} param2={3} actorId={4}", p1, p2.ToString(), p3, p4, m_compBasicCtx._0024wgC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p5 = 0;
			_0024CZ(FightCmdType.CastSkill, p2, p3._0024eFb(), p4._0024eFb(), p1, p7);
			return true;
		}
		if (!m_isOpen)
		{
			p5 = 1009;
			DebugUtility._0024WDb("ManualActionCtxMakeCastSkill fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024dGC())
		{
			p5 = 1021;
			DebugUtility._0024WDb("ManualActionCtxMakeCastSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024wEd())
		{
			p5 = 1056;
			DebugUtility._0024WDb("ManualActionCtxMakeCastSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024blC(FightCmdType.CastSkill, out p5))
		{
			return false;
		}
		if (!m_owner._0024ttC()._0024siC(p1, out p5, p6))
		{
			DebugUtility._0024WDb("ManualActionCtxMakeCastSkill fail can't cast skill");
			return false;
		}
		ActorSkillBase actorSkillBase = m_owner._0024ttC()._0024piC(p1);
		Grid2D grid2D = m_compGridCtx._0024oGC()._0024DH();
		bool flag = false;
		if (Grid2D._0024HFb(m_compGridCtx._0024oGC()._0024DH(), p2))
		{
			m_compMoveable._0024yJC(p2);
			flag = true;
		}
		try
		{
			if (!actorSkillBase._0024quC(m_compGridCtx._0024oGC(), p3, p4, out p5))
			{
				DebugUtility._0024WDb("ManualActionCtxMakeCastSkill fail select grid fail errCode:{0} skillId:{1} actorId:{2} moveLocation:{3} param1:{4} param2:{5} oldLocation:{6} currGrid:{7} orgGrid:{8} orgGridCanNotChangeByMoveSlient:{9} isSimulateMove:{10} isForce:{11}", p5, p1, m_compBasicCtx._0024wgC(), p2, p3, p4, grid2D, m_compGridCtx._0024oGC(), m_compGridCtx._0024OGC(), m_compGridCtx._0024pGC(), flag, p7);
				return false;
			}
		}
		finally
		{
			if (flag)
			{
				m_compMoveable._0024yJC(grid2D, p2: false);
			}
		}
		_0024CZ(FightCmdType.CastSkill, p2, p3._0024eFb(), p4._0024eFb(), p1, p7, 0, p6);
		return true;
	}

	public bool _0024qKC(Grid2D p1, bool p2, out int p3)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeWait location={0} isForce={1} actorId={2}", p1.ToString(), p2, m_compBasicCtx._0024wgC());
		if (!m_isOpen)
		{
			p3 = 1009;
			DebugUtility._0024WDb("ManualActionCtxMakeWait fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024dGC())
		{
			p3 = 1021;
			DebugUtility._0024WDb("ManualActionCtxMakeWait fail don't has action chance");
			return false;
		}
		if (m_env._0024wEd())
		{
			p3 = 1056;
			DebugUtility._0024WDb("ManualActionCtxMakeWait fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024blC(FightCmdType.Wait, out p3))
		{
			return false;
		}
		if (!_0024BZ(p1))
		{
			p3 = int.MinValue;
			DebugUtility._0024WDb("ManualActionCtxMakeWait fail CanReach");
			return false;
		}
		_0024CZ(FightCmdType.Wait, p1, 0, 0, 0, p2);
		p3 = 0;
		return true;
	}

	public bool _0024QKC(int p1, Grid2D p2, Grid2D p3, out int p4)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeCastFaBaoSkill skillId={0} param1={1} param2={2} actorId={3}", p1, p2, p3, m_compBasicCtx._0024wgC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			p4 = 0;
			_0024CZ(FightCmdType.CastFaBaoSkill, Grid2D.Null, p2._0024eFb(), p3._0024eFb(), p1, p6: false);
			return true;
		}
		if (!m_compBasicCtx._0024dGC())
		{
			p4 = 1021;
			DebugUtility._0024WDb("ManualActionCtxMakeCastFaBaoSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024wEd())
		{
			p4 = 1056;
			DebugUtility._0024WDb("ManualActionCtxMakeCastFaBaoSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024blC(FightCmdType.CastFaBaoSkill, out p4))
		{
			return false;
		}
		if (!m_owner._0024ttC()._0024siC(p1, out p4))
		{
			DebugUtility._0024WDb("ManualActionCtxMakeCastFaBaoSkill fail can't cast skill");
			return false;
		}
		if (!m_owner._0024ttC()._0024piC(p1)._0024juC(m_compGridCtx._0024oGC())
			.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024hFb(battleGridInfo4Select.m_battleGrid._0024DH(), p2)))
		{
			p4 = 1031;
			DebugUtility._0024WDb("ManualActionCtxMakeCastFaBaoSkill fail select grid fail");
			return false;
		}
		_0024CZ(FightCmdType.CastFaBaoSkill, Grid2D.Null, p2._0024eFb(), p3._0024eFb(), p1, p6: false);
		return true;
	}

	public IEnumerable<BattleGrid> _0024hsC(Grid2D p1)
	{
		Grid2D p2 = ((m_compGridCtx._0024OGC() != null) ? m_compGridCtx._0024OGC()._0024DH() : ((BattleActorBase)m_owner)._0024GGC());
		return m_compMoveable._0024VqC(p2, p1);
	}

	public bool _0024RKC(Grid2D p1, out int p2)
	{
		DebugUtility._0024VDb("ManualActionCtxMakeWaitOnEndTurn location={0} actorId={1}", p1.ToString(), m_compBasicCtx._0024wgC());
		if (!m_compBasicCtx._0024dGC())
		{
			p2 = 1021;
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024blC(FightCmdType.Wait, out p2))
		{
			return false;
		}
		_0024CZ(FightCmdType.Wait, p1, 0, 0, 0, p6: false);
		p2 = 0;
		return true;
	}

	public void _0024HsC()
	{
		_0024cZ();
		_0024dZ();
		m_isOpen = false;
	}

	protected override void _0024isC()
	{
		_0024DZ();
		_0024dZ();
	}

	protected void _0024cZ()
	{
		bool flag = false;
		BattleGrid battleGrid = m_compGridCtx._0024OGC();
		if (battleGrid != null)
		{
			if (m_compMoveable != null)
			{
				m_compMoveable._0024xqC(battleGrid._0024DH());
			}
			flag = true;
		}
		_0024DZ();
		if (m_compMoveable != null)
		{
			int value = m_compMoveable._0024wJC();
			m_compMoveable._0024CQC();
			m_compMoveable._0024xJC(value, "ActionCtxReset-ResetMovement");
		}
		if (flag)
		{
			m_env._0024hAb();
			m_env._0024mfd();
		}
	}

	protected void _0024CZ(FightCmdType p1, Grid2D p2, int p3, int p4, int p5, bool p6, int p7 = 0, List<int> p8 = null)
	{
		FightCmd fightCmd = new FightCmd
		{
			m_actorId = m_compBasicCtx._0024wgC(),
			m_moveTo = p2,
			m_cmdType = p1,
			m_param1 = p3,
			m_param2 = p4,
			m_param3 = p5,
			m_param4 = p7
		};
		if (p8 != null && p8.Count > 0)
		{
			fightCmd.m_paramList.AddRange(p8);
		}
		fightCmd.m_extraInfo.m_curTurn = m_env._0024jad();
		fightCmd.m_extraInfo.m_battleTeamType = m_compBasicCtx._0024BGC();
		fightCmd.m_extraInfo.m_isForce = p6;
		if (m_compMoveable != null)
		{
			_0024DZ();
		}
		m_isOpen = false;
		_0024dZ();
		m_env._0024WEd(m_compBasicCtx._0024bGC(), fightCmd);
	}

	private void _0024dZ()
	{
		m_reachableBattleGridsCache.Clear();
		m_reachableBattleGrid2Cost.Clear();
		m_info4MoveCache.Clear();
		m_info4SelectCache.Clear();
	}

	private void _0024DZ()
	{
		m_oldMovementPointMax = null;
	}
}
