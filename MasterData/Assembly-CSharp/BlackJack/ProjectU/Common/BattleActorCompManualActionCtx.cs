using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompManualActionCtx(IBattleActorCompOwner _1) : BattleActorCompOpCtx(_1), IBattleActorCompManualActionCtx, IBattleActorComp, ICommonActorComp, IBattleActorManualActionCtx, IBattleActorCompOpCtx
{
	[CompilerGenerated]
	private Action<BattleActorChar> _0024bN;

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
			Action<BattleActorChar> action = _0024bN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024bN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024bN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024bN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_compBasicCtx = OwnerChar._0024rsC();
		m_compMoveable = OwnerChar._0024msC();
		return true;
	}

	public bool _0024qJC()
	{
		return m_isOpen;
	}

	public bool _0024QJC()
	{
		if (m_env._0024uDd())
		{
			DebugUtility._0024qdb("ManualActionCtxOpen IsAnyCommandPending, actorId:{0}", m_compBasicCtx._0024AFC());
			return false;
		}
		if (m_isOpen)
		{
			return true;
		}
		if (!m_compBasicCtx._0024HFC())
		{
			DebugUtility._0024qdb("ManualActionCtxOpen no action chance, actorId:{0}", m_compBasicCtx._0024AFC());
			return false;
		}
		BattleActorChar battleActorChar = m_compBasicCtx._0024GFC()._0024KHA();
		if (battleActorChar != null && battleActorChar != m_owner)
		{
			DebugUtility._0024rdb("ManualActionCtxOpen fail has team member need complete extra action, but not self, actorId:{0}", m_compBasicCtx._0024AFC());
			return false;
		}
		m_isOpen = true;
		return true;
	}

	public bool _0024rJC()
	{
		if (!m_isOpen)
		{
			return false;
		}
		if (m_compGridCtx._0024SFC() != m_compGridCtx._0024tFC())
		{
			DebugUtility._0024qdb("ManualActionCtxCancel curLocation={0} orgLocation={1} actorId={2}", m_compGridCtx._0024SFC()._0024DH().ToString(), m_compGridCtx._0024tFC()._0024DH().ToString(), m_compBasicCtx._0024AFC());
		}
		_0024jrC();
		if (_0024bN != null)
		{
			_0024bN(OwnerChar as BattleActorChar);
		}
		return true;
	}

	public override List<BattleGridInfo4Move> _0024AjC()
	{
		if (!m_isOpen)
		{
			return base._0024AjC();
		}
		if (m_info4MoveCache.Count != 0)
		{
			return m_info4MoveCache;
		}
		_0024xz();
		return m_info4MoveCache;
	}

	private void _0024xz()
	{
		if (m_compMoveable == null || m_reachableBattleGridsCache.Count != 0)
		{
			return;
		}
		Grid2D value = m_compGridCtx._0024tFC()._0024DH();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024wpC(value))
		{
			m_reachableBattleGrid2Cost.Add(item.Key, item.Value);
		}
		foreach (BattleGridInfo4Move item2 in m_compMoveable._0024upC(value))
		{
			m_reachableBattleGridsCache.Add(item2.m_battleGrid);
			m_info4MoveCache.Add(item2);
		}
	}

	private bool _0024Xz(Grid2D _1)
	{
		if (Grid2D._0024bfb(m_compGridCtx._0024tFC()._0024DH(), _1))
		{
			return true;
		}
		if (Grid2D._0024bfb(m_compGridCtx._0024SFC()._0024DH(), _1))
		{
			return true;
		}
		_0024xz();
		bool flag = false;
		foreach (BattleGrid key in m_reachableBattleGrid2Cost.Keys)
		{
			if (Grid2D._0024bfb(key._0024DH(), _1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			DebugUtility._0024qdb("CanReach failed, cur location:{0}, location:{1}", m_compBasicCtx._0024lFC().ToString(), _1.ToString());
			return false;
		}
		return true;
	}

	public override List<BattleGridInfo4Select> _0024gjC()
	{
		return _0024GjC(m_compSkill._0024QIC());
	}

	public override List<BattleGridInfo4Select> _0024GjC(ActorSkillBase _1)
	{
		if (m_info4SelectCache.Count == 0)
		{
			List<BattleGridInfo4Select> collection = base._0024GjC(_1);
			m_info4SelectCache.AddRange(collection);
		}
		return m_info4SelectCache;
	}

	public bool _0024RJC(Grid2D _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeMove location={0} actorId={1}", _1.ToString(), m_compBasicCtx._0024AFC());
		if (!m_isOpen)
		{
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail action ctx not open");
			return false;
		}
		if (!m_compBasicCtx._0024HFC())
		{
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail dot has action chance");
			return false;
		}
		if (m_compAction._0024mjC())
		{
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail move disable");
			return false;
		}
		_0024xz();
		int num = m_compMoveable._0024zIC();
		if (m_compGridCtx._0024tFC() == null || Grid2D._0024bfb(m_compBasicCtx._0024lFC(), m_compGridCtx._0024tFC()._0024DH()))
		{
			int num2 = m_compMoveable._0024ajC();
			m_compMoveable._0024bjC(num2, $"ManualActionCtxMakeMove movePointMax={num2}");
			if (_0024AZ(_1, _1: true, null, 0, null, _1: true))
			{
				m_oldMovementPointMax = num2;
				return true;
			}
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail MoveImpl fail");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		m_compMoveable._0024bjC(num, $"ManualActionCtxMakeMove oldMovementPoint={num}");
		BattleGrid battleGrid = m_env._0024tEd(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail dest grid not exist");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		if (!m_reachableBattleGrid2Cost.ContainsKey(battleGrid))
		{
			DebugUtility._0024rdb("ManualActionCtxMakeMove fail dest location not reachable");
			throw new Exception("ManualActionCtxMakeMove fail dest location not reachable");
		}
		int num3 = m_reachableBattleGrid2Cost.get_Item(battleGrid);
		bool flag = _0024AZ(_1, _1: false, m_reachableBattleGridsCache, num3, m_oldMovementPointMax);
		if (flag && m_compGridCtx._0024tFC() != null && Grid2D._0024bfb(_1, m_compGridCtx._0024tFC()._0024DH()))
		{
			m_compMoveable._0024ePC();
		}
		return flag;
	}

	public bool _0024sJC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeCastSkill skillId={0} moveLocation={1} param1={2} param2={3} actorId={4}", _1, _1.ToString(), _1, _1, m_compBasicCtx._0024AFC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			_0024Yz(FightCmdType.CastSkill, _1, _1._0024yEb(), _1._0024yEb(), _1, _1);
			return true;
		}
		if (!m_isOpen)
		{
			_1 = 1009;
			DebugUtility._0024rdb("ManualActionCtxMakeCastSkill fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024HFC())
		{
			_1 = 1021;
			DebugUtility._0024rdb("ManualActionCtxMakeCastSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024uDd())
		{
			_1 = 1056;
			DebugUtility._0024rdb("ManualActionCtxMakeCastSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024DkC(FightCmdType.CastSkill, out _1))
		{
			return false;
		}
		if (!m_owner._0024UsC()._0024whC(_1, out _1, _1))
		{
			DebugUtility._0024rdb("ManualActionCtxMakeCastSkill fail can't cast skill");
			return false;
		}
		ActorSkillBase actorSkillBase = m_owner._0024UsC()._0024thC(_1);
		Grid2D grid2D = m_compGridCtx._0024SFC()._0024DH();
		bool flag = false;
		if (Grid2D._0024Bfb(m_compGridCtx._0024SFC()._0024DH(), _1))
		{
			m_compMoveable._0024cjC(_1);
			flag = true;
		}
		try
		{
			if (!actorSkillBase._0024qtC(m_compGridCtx._0024SFC(), _1, _1, out _1))
			{
				DebugUtility._0024rdb("ManualActionCtxMakeCastSkill fail select grid fail errCode:{0} skillId:{1} actorId:{2} moveLocation:{3} param1:{4} param2:{5} oldLocation:{6} currGrid:{7} orgGrid:{8} orgGridCanNotChangeByMoveSlient:{9} isSimulateMove:{10} isForce:{11}", _1, _1, m_compBasicCtx._0024AFC(), _1, _1, _1, grid2D, m_compGridCtx._0024SFC(), m_compGridCtx._0024tFC(), m_compGridCtx._0024TFC(), flag, _1);
				return false;
			}
		}
		finally
		{
			if (flag)
			{
				m_compMoveable._0024cjC(grid2D, _1: false);
			}
		}
		_0024Yz(FightCmdType.CastSkill, _1, _1._0024yEb(), _1._0024yEb(), _1, _1, 0, _1);
		return true;
	}

	public bool _0024SJC(Grid2D _1, bool _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeWait location={0} isForce={1} actorId={2}", _1.ToString(), _1, m_compBasicCtx._0024AFC());
		if (!m_isOpen)
		{
			_1 = 1009;
			DebugUtility._0024rdb("ManualActionCtxMakeWait fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024HFC())
		{
			_1 = 1021;
			DebugUtility._0024rdb("ManualActionCtxMakeWait fail don't has action chance");
			return false;
		}
		if (m_env._0024uDd())
		{
			_1 = 1056;
			DebugUtility._0024rdb("ManualActionCtxMakeWait fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024DkC(FightCmdType.Wait, out _1))
		{
			return false;
		}
		if (!_0024Xz(_1))
		{
			_1 = int.MinValue;
			DebugUtility._0024rdb("ManualActionCtxMakeWait fail CanReach");
			return false;
		}
		_0024Yz(FightCmdType.Wait, _1, 0, 0, 0, _1);
		_1 = 0;
		return true;
	}

	public bool _0024tJC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeCastFaBaoSkill skillId={0} param1={1} param2={2} actorId={3}", _1, _1, _1, m_compBasicCtx._0024AFC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			_0024Yz(FightCmdType.CastFaBaoSkill, Grid2D.Null, _1._0024yEb(), _1._0024yEb(), _1, false);
			return true;
		}
		if (!m_compBasicCtx._0024HFC())
		{
			_1 = 1021;
			DebugUtility._0024rdb("ManualActionCtxMakeCastFaBaoSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024uDd())
		{
			_1 = 1056;
			DebugUtility._0024rdb("ManualActionCtxMakeCastFaBaoSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024DkC(FightCmdType.CastFaBaoSkill, out _1))
		{
			return false;
		}
		if (!m_owner._0024UsC()._0024whC(_1, out _1))
		{
			DebugUtility._0024rdb("ManualActionCtxMakeCastFaBaoSkill fail can't cast skill");
			return false;
		}
		if (!m_owner._0024UsC()._0024thC(_1)._0024jtC(m_compGridCtx._0024SFC())
			.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024bfb(battleGridInfo4Select.m_battleGrid._0024DH(), _1)))
		{
			_1 = 1031;
			DebugUtility._0024rdb("ManualActionCtxMakeCastFaBaoSkill fail select grid fail");
			return false;
		}
		_0024Yz(FightCmdType.CastFaBaoSkill, Grid2D.Null, _1._0024yEb(), _1._0024yEb(), _1, false);
		return true;
	}

	public IEnumerable<BattleGrid> _0024IrC(Grid2D _1)
	{
		Grid2D grid2D = ((m_compGridCtx._0024tFC() != null) ? m_compGridCtx._0024tFC()._0024DH() : ((BattleActorBase)m_owner)._0024lFC());
		return m_compMoveable._0024xpC(grid2D, _1);
	}

	public bool _0024uJC(Grid2D _1, out int _1)
	{
		DebugUtility._0024qdb("ManualActionCtxMakeWaitOnEndTurn location={0} actorId={1}", _1.ToString(), m_compBasicCtx._0024AFC());
		if (!m_compBasicCtx._0024HFC())
		{
			_1 = 1021;
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024DkC(FightCmdType.Wait, out _1))
		{
			return false;
		}
		_0024Yz(FightCmdType.Wait, _1, 0, 0, 0, false);
		_1 = 0;
		return true;
	}

	public void _0024jrC()
	{
		_0024yz();
		_0024zz();
		m_isOpen = false;
	}

	protected override void _0024JrC()
	{
		_0024Zz();
		_0024zz();
	}

	protected void _0024yz()
	{
		bool flag = false;
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		if (battleGrid != null)
		{
			if (m_compMoveable != null)
			{
				m_compMoveable._0024YpC(battleGrid._0024DH());
			}
			flag = true;
		}
		_0024Zz();
		if (m_compMoveable != null)
		{
			int value = m_compMoveable._0024ajC();
			m_compMoveable._0024ePC();
			m_compMoveable._0024bjC(value, "ActionCtxReset-ResetMovement");
		}
		if (flag)
		{
			m_env._0024Cab();
			m_env._0024ked();
		}
	}

	protected void _0024Yz(FightCmdType _1, Grid2D _1, int _1, int _1, int _1, bool _1, int _1 = 0, List<int> _1 = null)
	{
		FightCmd fightCmd = new FightCmd
		{
			m_actorId = m_compBasicCtx._0024AFC(),
			m_moveTo = _1,
			m_cmdType = _1,
			m_param1 = _1,
			m_param2 = _1,
			m_param3 = _1,
			m_param4 = _1
		};
		if (_1 != null && _1.Count > 0)
		{
			fightCmd.m_paramList.AddRange(_1);
		}
		fightCmd.m_extraInfo.m_curTurn = m_env._0024izC();
		fightCmd.m_extraInfo.m_battleTeamType = m_compBasicCtx._0024gFC();
		fightCmd.m_extraInfo.m_isForce = _1;
		if (m_compMoveable != null)
		{
			_0024Zz();
		}
		m_isOpen = false;
		_0024zz();
		m_env._0024UDd(m_compBasicCtx._0024FFC(), fightCmd);
	}

	private void _0024zz()
	{
		m_reachableBattleGridsCache.Clear();
		m_reachableBattleGrid2Cost.Clear();
		m_info4MoveCache.Clear();
		m_info4SelectCache.Clear();
	}

	private void _0024Zz()
	{
		m_oldMovementPointMax = null;
	}
}
