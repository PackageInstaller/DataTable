using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompOpCtx(IBattleActorCompOwner _1) : BattleActorCompBase(_1), IBattleActorCompOpCtx, ILogicEventListener
{
	protected IBattleActorCompEventPipe m_compEventPipe;

	protected IBattleActorCompEventDispatcher m_compEventDispatcher;

	protected IBattleActorCompGridCtx m_compGridCtx;

	protected IBattleActorCompMoveable m_compMoveable;

	protected IBattleActorCompAction m_compAction;

	protected IBattleActorCompSkill4Char m_compSkill;

	protected List<BattleGridInfo4Select> m_grid4selectCacheList = new List<BattleGridInfo4Select>(32);

	protected List<BattleGridInfo4Attack> m_grid4AttackCacheList = new List<BattleGridInfo4Attack>(32);

	protected IBattleActorCharCompOwner OwnerChar => (IBattleActorCharCompOwner)m_owner;

	public override bool _0024dnC()
	{
		if (!base._0024dnC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024DnC()
	{
		if (!base._0024DnC())
		{
			return false;
		}
		m_compGridCtx = OwnerChar._0024ssC();
		m_compMoveable = OwnerChar._0024msC();
		m_compBasicCtx = OwnerChar._0024rsC();
		m_compAction = OwnerChar._0024OsC();
		m_compSkill = OwnerChar._0024MsC();
		m_compEventPipe = m_owner._0024QsC();
		m_compEventDispatcher = m_owner._0024VsC();
		m_compEventPipe._0024rFC(this);
		return true;
	}

	public bool _0024AZ(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false)
	{
		if (m_compMoveable._0024ZpC(_1, _1, _1, _1, _1, _1))
		{
			m_env._0024Cab();
			m_env._0024ked();
			return true;
		}
		throw new Exception("MoveImpl exception");
	}

	public void _0024vIC(bool _1)
	{
		if (!m_compBasicCtx._0024IFC() && !m_compBasicCtx._0024iFC())
		{
			m_compAction._0024BrC();
		}
		m_compAction._0024DrC(_1);
		m_compMoveable._0024cPC();
		_0024JrC();
		m_compAction._0024ZQC(_1: true);
		m_env._0024Cab();
		m_env._0024ked();
	}

	protected virtual void _0024JrC()
	{
	}

	protected bool _0024bZ(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1, bool _1, List<int> _1 = null)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024thC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (!actorSkillBase._0024qCA(SkillGroup.SkillGroup_ExtraSkill))
		{
			m_compAction._0024drC();
		}
		m_compAction._0024ErC(_1);
		if (!m_compBasicCtx._0024IFC() && !m_compBasicCtx._0024iFC())
		{
			m_compAction._0024BrC();
		}
		if (!m_compSkill._0024WhC(_1, _1, _1, out _1))
		{
			DebugUtility._0024rdb("CastSkillImpl failed skillId:{0} selectGrid1:{1} selectGrid2:{2} errCode:{3}", _1, _1, _1, _1);
			return false;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		MirrorSkillCastContext mirrorSkillCastContext = null;
		if (OwnerChar._0024TsC()._0024MPC())
		{
			mirrorSkillCastContext = ActorBufMirrorSkill._0024CP(battleActorChar, _1, _1, _1, _1);
		}
		m_compAction._0024DrC(_1);
		m_env._0024Lfd();
		m_env._0024mfd();
		m_compAction._0024yQC(_1);
		bool flag;
		if (m_compBasicCtx._0024MFC() && !actorSkillBase._0024udA())
		{
			DebugUtility._0024qdb("BattleActorCompOpCtx::CastSkillImpl actor dead actorId:{0}, skillId:{1}", m_compBasicCtx._0024AFC(), _1);
			flag = true;
		}
		else
		{
			flag = m_compSkill._0024XhC(_1, _1, _1, out _1, _1, _1: false, _1);
			if (!flag)
			{
				DebugUtility._0024rdb("BattleActorCompOpCtx::CastSkillImpl fail errCode:{0}", _1);
				throw new Exception($"BattleActorCompOpCtx::CastSkillImpl fail errCode:{_1}");
			}
			if (mirrorSkillCastContext != null)
			{
				ActorBufMirrorSkill._0024DP(battleActorChar, mirrorSkillCastContext);
			}
		}
		m_compAction._0024YQC(_1);
		m_compEventDispatcher._0024liC(m_owner as BattleActorChar, _1);
		m_compAction._0024ZQC(_1: false);
		m_env._0024Cab();
		m_env._0024ked();
		return flag;
	}

	public virtual List<BattleGridInfo4Move> _0024AjC()
	{
		return m_compMoveable._0024upC();
	}

	public List<BattleGridInfo4Move> _0024FjC()
	{
		return m_compMoveable._0024UpC();
	}

	public virtual List<BattleGridInfo4Select> _0024gjC()
	{
		return _0024GjC(m_compSkill._0024QIC());
	}

	public virtual List<BattleGridInfo4Select> _0024GjC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024MFC() || m_compAction._0024ojC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024AjC();
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		BattleGrid battleGrid2 = m_compGridCtx._0024SFC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024DH();
			m_compMoveable._0024cjC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024sIC(grid2D, _1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024BZ(battleGrid, battleGrid2);
		return grid4selectCacheList;
	}

	private void _0024BZ(BattleGrid _1, BattleGrid _1)
	{
		m_compMoveable._0024cjC(_1._0024DH(), _1: false);
		BattleActorBase battleActorBase = m_owner as BattleActorBase;
		BattleGrid battleGrid = battleActorBase._0024SFC();
		if (battleGrid != _1)
		{
			battleGrid._0024hH(battleActorBase);
			_1._0024GH(battleActorBase);
		}
	}

	public List<BattleGridInfo4Select> _0024hjC()
	{
		return _0024HjC(m_compSkill._0024QIC());
	}

	public virtual List<BattleGridInfo4Select> _0024HjC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024MFC() || m_compAction._0024ojC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024FjC();
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		BattleGrid battleGrid2 = m_compGridCtx._0024SFC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024DH();
			m_compMoveable._0024cjC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024sIC(grid2D, _1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024BZ(battleGrid, battleGrid2);
		return grid4selectCacheList;
	}

	public List<BattleGridInfo4Attack> _0024ijC()
	{
		return _0024IjC(m_compSkill._0024QIC());
	}

	public List<BattleGridInfo4Attack> _0024IjC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024MFC() || m_compAction._0024ojC())
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024AjC();
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		BattleGrid battleGrid2 = m_compGridCtx._0024SFC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024DH();
			m_compMoveable._0024cjC(grid2D);
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024SIC(grid2D, _1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		_0024BZ(battleGrid, battleGrid2);
		return grid4AttackCacheList;
	}

	public List<BattleGridInfo4Attack> _0024tIC()
	{
		return _0024TIC(m_compSkill._0024QIC());
	}

	public List<BattleGridInfo4Attack> _0024TIC(ActorSkillBase _1)
	{
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		foreach (BattleGridInfo4Move item in _0024AjC())
		{
			if (!item.m_stayable)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024SIC(item.m_battleGrid._0024DH(), _1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		return grid4AttackCacheList;
	}

	public virtual BattleGrid _0024uIC(BattleGrid _1, Grid2D? _1)
	{
		return _0024UIC(_1, _1, m_compSkill._0024QIC());
	}

	public virtual BattleGrid _0024UIC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024MFC() || m_compAction._0024ojC())
		{
			return null;
		}
		List<BattleGridInfo4Move> list = _0024FjC();
		int num = int.MaxValue;
		BattleGrid result = null;
		BattleGrid battleGrid = m_compGridCtx._0024tFC();
		BattleGrid battleGrid2 = m_compGridCtx._0024SFC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024DH();
			m_compMoveable._0024cjC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024sIC(grid2D, _1))
			{
				if (!item2.m_selectable || !Grid2D._0024bfb(_1._0024DH(), item2.m_battleGrid._0024DH()))
				{
					continue;
				}
				if (!_1.HasValue)
				{
					_0024BZ(battleGrid, battleGrid2);
					return item.m_battleGrid;
				}
				int num2 = grid2D._0024cf(_1.Value);
				if (num2 < num)
				{
					result = item.m_battleGrid;
					num = num2;
				}
				break;
			}
		}
		_0024BZ(battleGrid, battleGrid2);
		return result;
	}

	private LogicEventCategory _0024krC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	LogicEventCategory ILogicEventListener._0024wOC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $krC
		return this._0024krC();
	}

	private void _0024KrC(LogicEvent _1)
	{
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_CampStart:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024bjC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_PreActionExec:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024zpC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024zpC();
			}
			break;
		}
	}

	void ILogicEventListener._0024WOC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $KrC
		this._0024KrC(_1);
	}
}
