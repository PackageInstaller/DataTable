using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
using BlackJack.ProjectU.Battle;

namespace BlackJack.ProjectU.Common;

public class BattleActorCompManualActionCtx(IBattleActorCompOwner _1) : BattleActorCompOpCtx(_1), IBattleActorCompManualActionCtx, IBattleActorComp, ICommonActorComp, IBattleActorManualActionCtx, IBattleActorCompOpCtx
{
	[CompilerGenerated]
	private Action<BattleActorChar> _0024FN;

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
			Action<BattleActorChar> action = _0024FN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Combine(action2, value);
				action = Interlocked.CompareExchange(ref _0024FN, value2, action2);
			}
			while ((object)action != action2);
		}
		[CompilerGenerated]
		remove
		{
			Action<BattleActorChar> action = _0024FN;
			Action<BattleActorChar> action2;
			do
			{
				action2 = action;
				Action<BattleActorChar> value2 = (Action<BattleActorChar>)Delegate.Remove(action2, value);
				action = Interlocked.CompareExchange(ref _0024FN, value2, action2);
			}
			while ((object)action != action2);
		}
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_compBasicCtx = OwnerChar._0024uNC();
		m_compMoveable = OwnerChar._0024pNC();
		return true;
	}

	public bool _0024TfC()
	{
		return m_isOpen;
	}

	public bool _0024ufC()
	{
		if (m_env._0024szC())
		{
			DebugUtility._0024Odb("ManualActionCtxOpen IsAnyCommandPending, actorId:{0}", m_compBasicCtx._0024EbC());
			return false;
		}
		if (m_isOpen)
		{
			return true;
		}
		if (!m_compBasicCtx._0024LbC())
		{
			DebugUtility._0024Odb("ManualActionCtxOpen no action chance, actorId:{0}", m_compBasicCtx._0024EbC());
			return false;
		}
		BattleActorChar battleActorChar = m_compBasicCtx._0024KbC()._0024NHA();
		if (battleActorChar != null && battleActorChar != m_owner)
		{
			DebugUtility._0024Pdb("ManualActionCtxOpen fail has team member need complete extra action, but not self, actorId:{0}", m_compBasicCtx._0024EbC());
			return false;
		}
		m_isOpen = true;
		return true;
	}

	public bool _0024UfC()
	{
		if (!m_isOpen)
		{
			return false;
		}
		if (m_compGridCtx._0024WbC() != m_compGridCtx._0024xbC())
		{
			DebugUtility._0024Odb("ManualActionCtxCancel curLocation={0} orgLocation={1} actorId={2}", m_compGridCtx._0024WbC()._0024dH().ToString(), m_compGridCtx._0024xbC()._0024dH().ToString(), m_compBasicCtx._0024EbC());
		}
		_0024MMC();
		if (_0024FN != null)
		{
			_0024FN(OwnerChar as BattleActorChar);
		}
		return true;
	}

	public override List<BattleGridInfo4Move> _0024EEC()
	{
		if (!m_isOpen)
		{
			return base._0024EEC();
		}
		if (m_info4MoveCache.Count != 0)
		{
			return m_info4MoveCache;
		}
		_0024Yz();
		return m_info4MoveCache;
	}

	private void _0024Yz()
	{
		if (m_compMoveable == null || m_reachableBattleGridsCache.Count != 0)
		{
			return;
		}
		Grid2D value = m_compGridCtx._0024xbC()._0024dH();
		foreach (KeyValuePair<BattleGrid, int> item in m_compMoveable._0024ZKC(value))
		{
			m_reachableBattleGrid2Cost.Add(item.Key, item.Value);
		}
		foreach (BattleGridInfo4Move item2 in m_compMoveable._0024XKC(value))
		{
			m_reachableBattleGridsCache.Add(item2.m_battleGrid);
			m_info4MoveCache.Add(item2);
		}
	}

	private bool _0024zz(Grid2D _1)
	{
		if (Grid2D._0024ZEb(m_compGridCtx._0024xbC()._0024dH(), _1))
		{
			return true;
		}
		if (Grid2D._0024ZEb(m_compGridCtx._0024WbC()._0024dH(), _1))
		{
			return true;
		}
		_0024Yz();
		bool flag = false;
		foreach (BattleGrid key in m_reachableBattleGrid2Cost.Keys)
		{
			if (Grid2D._0024ZEb(key._0024dH(), _1))
			{
				flag = true;
				break;
			}
		}
		if (!flag)
		{
			DebugUtility._0024Odb("CanReach failed, cur location:{0}, location:{1}", m_compBasicCtx._0024pbC().ToString(), _1.ToString());
			return false;
		}
		return true;
	}

	public override List<BattleGridInfo4Select> _0024kEC()
	{
		return _0024KEC(m_compSkill._0024UeC());
	}

	public override List<BattleGridInfo4Select> _0024KEC(ActorSkillBase _1)
	{
		if (m_info4SelectCache.Count == 0)
		{
			List<BattleGridInfo4Select> collection = base._0024KEC(_1);
			m_info4SelectCache.AddRange(collection);
		}
		return m_info4SelectCache;
	}

	public bool _0024vfC(Grid2D _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeMove location={0} actorId={1}", _1.ToString(), m_compBasicCtx._0024EbC());
		if (!m_isOpen)
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail action ctx not open");
			return false;
		}
		if (!m_compBasicCtx._0024LbC())
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail dot has action chance");
			return false;
		}
		if (m_compAction._0024qEC())
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail move disable");
			return false;
		}
		_0024Yz();
		int num = m_compMoveable._0024dEC();
		if (m_compGridCtx._0024xbC() == null || Grid2D._0024ZEb(m_compBasicCtx._0024pbC(), m_compGridCtx._0024xbC()._0024dH()))
		{
			int num2 = m_compMoveable._0024eEC();
			m_compMoveable._0024fEC(num2, $"ManualActionCtxMakeMove movePointMax={num2}");
			if (_0024cZ(_1, _1: true, null, 0, null, _1: true))
			{
				m_oldMovementPointMax = num2;
				return true;
			}
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail MoveImpl fail");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		m_compMoveable._0024fEC(num, $"ManualActionCtxMakeMove oldMovementPoint={num}");
		BattleGrid battleGrid = m_env._0024rad(_1);
		if (battleGrid == null)
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail dest grid not exist");
			throw new Exception("ManualActionCtxMakeMove fail dest grid not exist");
		}
		if (!m_reachableBattleGrid2Cost.ContainsKey(battleGrid))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeMove fail dest location not reachable");
			throw new Exception("ManualActionCtxMakeMove fail dest location not reachable");
		}
		int num3 = m_reachableBattleGrid2Cost.get_Item(battleGrid);
		bool flag = _0024cZ(_1, _1: false, m_reachableBattleGridsCache, num3, m_oldMovementPointMax);
		if (flag && m_compGridCtx._0024xbC() != null && Grid2D._0024ZEb(_1, m_compGridCtx._0024xbC()._0024dH()))
		{
			m_compMoveable._0024HlC();
		}
		return flag;
	}

	public bool _0024VfC(int _1, Grid2D _1, Grid2D _1, Grid2D _1, out int _1, List<int> _1 = null, bool _1 = false)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeCastSkill skillId={0} moveLocation={1} param1={2} param2={3} actorId={4}", _1, _1.ToString(), _1, _1, m_compBasicCtx._0024EbC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			_0024aZ(FightCmdType.CastSkill, _1, _1._0024WEb(), _1._0024WEb(), _1, _1);
			return true;
		}
		if (!m_isOpen)
		{
			_1 = 1009;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastSkill fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024LbC())
		{
			_1 = 1021;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024szC())
		{
			_1 = 1056;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024hFC(FightCmdType.CastSkill, out _1))
		{
			return false;
		}
		if (!m_owner._0024XNC()._0024AdC(_1, out _1, _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeCastSkill fail can't cast skill");
			return false;
		}
		ActorSkillBase actorSkillBase = m_owner._0024XNC()._0024XCC(_1);
		Grid2D grid2D = m_compGridCtx._0024WbC()._0024dH();
		bool flag = false;
		if (Grid2D._0024afb(m_compGridCtx._0024WbC()._0024dH(), _1))
		{
			m_compMoveable._0024gEC(_1);
			flag = true;
		}
		try
		{
			if (!actorSkillBase._0024TOC(m_compGridCtx._0024WbC(), _1, _1, out _1))
			{
				DebugUtility._0024Pdb("ManualActionCtxMakeCastSkill fail select grid fail errCode:{0} skillId:{1} actorId:{2} moveLocation:{3} param1:{4} param2:{5} oldLocation:{6} currGrid:{7} orgGrid:{8} orgGridCanNotChangeByMoveSlient:{9} isSimulateMove:{10} isForce:{11}", _1, _1, m_compBasicCtx._0024EbC(), _1, _1, _1, grid2D, m_compGridCtx._0024WbC(), m_compGridCtx._0024xbC(), m_compGridCtx._0024XbC(), flag, _1);
				return false;
			}
		}
		finally
		{
			if (flag)
			{
				m_compMoveable._0024gEC(grid2D, _1: false);
			}
		}
		_0024aZ(FightCmdType.CastSkill, _1, _1._0024WEb(), _1._0024WEb(), _1, _1, 0, _1);
		return true;
	}

	public bool _0024wfC(Grid2D _1, bool _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeWait location={0} isForce={1} actorId={2}", _1.ToString(), _1, m_compBasicCtx._0024EbC());
		if (!m_isOpen)
		{
			_1 = 1009;
			DebugUtility._0024Pdb("ManualActionCtxMakeWait fail action ctx is not open");
			return false;
		}
		if (!m_compBasicCtx._0024LbC())
		{
			_1 = 1021;
			DebugUtility._0024Pdb("ManualActionCtxMakeWait fail don't has action chance");
			return false;
		}
		if (m_env._0024szC())
		{
			_1 = 1056;
			DebugUtility._0024Pdb("ManualActionCtxMakeWait fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024hFC(FightCmdType.Wait, out _1))
		{
			return false;
		}
		if (!_0024zz(_1))
		{
			_1 = int.MinValue;
			DebugUtility._0024Pdb("ManualActionCtxMakeWait fail CanReach");
			return false;
		}
		_0024aZ(FightCmdType.Wait, _1, 0, 0, 0, _1);
		_1 = 0;
		return true;
	}

	public bool _0024WfC(int _1, Grid2D _1, Grid2D _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeCastFaBaoSkill skillId={0} param1={1} param2={2} actorId={3}", _1, _1, _1, m_compBasicCtx._0024EbC());
		if (BattleAutoCastSkillManager.IsInAutoPlaying())
		{
			_1 = 0;
			_0024aZ(FightCmdType.CastFaBaoSkill, Grid2D.Null, _1._0024WEb(), _1._0024WEb(), _1, false);
			return true;
		}
		if (!m_compBasicCtx._0024LbC())
		{
			_1 = 1021;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastFaBaoSkill fail don't has action chance");
			return false;
		}
		if (m_env._0024szC())
		{
			_1 = 1056;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastFaBaoSkill fail BattleExistCommandPending");
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024hFC(FightCmdType.CastFaBaoSkill, out _1))
		{
			return false;
		}
		if (!m_owner._0024XNC()._0024AdC(_1, out _1))
		{
			DebugUtility._0024Pdb("ManualActionCtxMakeCastFaBaoSkill fail can't cast skill");
			return false;
		}
		if (!m_owner._0024XNC()._0024XCC(_1)._0024MOC(m_compGridCtx._0024WbC())
			.Exists((BattleGridInfo4Select battleGridInfo4Select) => battleGridInfo4Select.m_selectable && Grid2D._0024ZEb(battleGridInfo4Select.m_battleGrid._0024dH(), _1)))
		{
			_1 = 1031;
			DebugUtility._0024Pdb("ManualActionCtxMakeCastFaBaoSkill fail select grid fail");
			return false;
		}
		_0024aZ(FightCmdType.CastFaBaoSkill, Grid2D.Null, _1._0024WEb(), _1._0024WEb(), _1, false);
		return true;
	}

	public IEnumerable<BattleGrid> _0024mMC(Grid2D _1)
	{
		Grid2D grid2D = ((m_compGridCtx._0024xbC() != null) ? m_compGridCtx._0024xbC()._0024dH() : ((BattleActorBase)m_owner)._0024pbC());
		return m_compMoveable._0024AlC(grid2D, _1);
	}

	public bool _0024XfC(Grid2D _1, out int _1)
	{
		DebugUtility._0024Odb("ManualActionCtxMakeWaitOnEndTurn location={0} actorId={1}", _1.ToString(), m_compBasicCtx._0024EbC());
		if (!m_compBasicCtx._0024LbC())
		{
			_1 = 1021;
			return false;
		}
		if (!((BattleActorChar)m_owner)._0024hFC(FightCmdType.Wait, out _1))
		{
			return false;
		}
		_0024aZ(FightCmdType.Wait, _1, 0, 0, 0, false);
		_1 = 0;
		return true;
	}

	public void _0024MMC()
	{
		_0024Zz();
		_0024AZ();
		m_isOpen = false;
	}

	protected override void _0024nMC()
	{
		_0024bZ();
		_0024AZ();
	}

	protected void _0024Zz()
	{
		bool flag = false;
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		if (battleGrid != null)
		{
			if (m_compMoveable != null)
			{
				m_compMoveable._0024clC(battleGrid._0024dH());
			}
			flag = true;
		}
		_0024bZ();
		if (m_compMoveable != null)
		{
			int value = m_compMoveable._0024eEC();
			m_compMoveable._0024HlC();
			m_compMoveable._0024fEC(value, "ActionCtxReset-ResetMovement");
		}
		if (flag)
		{
			m_env._0024bab();
			m_env._0024iZC();
		}
	}

	protected void _0024aZ(FightCmdType _1, Grid2D _1, int _1, int _1, int _1, bool _1, int _1 = 0, List<int> _1 = null)
	{
		FightCmd fightCmd = new FightCmd
		{
			m_actorId = m_compBasicCtx._0024EbC(),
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
		fightCmd.m_extraInfo.m_curTurn = m_env._0024gUC();
		fightCmd.m_extraInfo.m_battleTeamType = m_compBasicCtx._0024kbC();
		fightCmd.m_extraInfo.m_isForce = _1;
		if (m_compMoveable != null)
		{
			_0024bZ();
		}
		m_isOpen = false;
		_0024AZ();
		m_env._0024SzC(m_compBasicCtx._0024JbC(), fightCmd);
	}

	private void _0024AZ()
	{
		m_reachableBattleGridsCache.Clear();
		m_reachableBattleGrid2Cost.Clear();
		m_info4MoveCache.Clear();
		m_info4SelectCache.Clear();
	}

	private void _0024bZ()
	{
		m_oldMovementPointMax = null;
	}
}
