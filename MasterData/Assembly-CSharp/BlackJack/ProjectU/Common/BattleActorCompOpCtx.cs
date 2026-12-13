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

	public override bool _0024GIC()
	{
		if (!base._0024GIC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024hIC()
	{
		if (!base._0024hIC())
		{
			return false;
		}
		m_compGridCtx = OwnerChar._0024vNC();
		m_compMoveable = OwnerChar._0024pNC();
		m_compBasicCtx = OwnerChar._0024uNC();
		m_compAction = OwnerChar._0024RNC();
		m_compSkill = OwnerChar._0024PNC();
		m_compEventPipe = m_owner._0024TNC();
		m_compEventDispatcher = m_owner._0024YNC();
		m_compEventPipe._0024vbC(this);
		return true;
	}

	public bool _0024cZ(Grid2D _1, bool _1, List<BattleGrid> _1 = null, int _1 = 0, int? _1 = null, bool _1 = false)
	{
		if (m_compMoveable._0024dlC(_1, _1, _1, _1, _1, _1))
		{
			m_env._0024bab();
			m_env._0024iZC();
			return true;
		}
		throw new Exception("MoveImpl exception");
	}

	public void _0024zeC(bool _1)
	{
		if (!m_compBasicCtx._0024MbC() && !m_compBasicCtx._0024mbC())
		{
			m_compAction._0024fMC();
		}
		m_compAction._0024hMC(_1);
		m_compMoveable._0024FlC();
		_0024nMC();
		m_compAction._0024dMC(_1: true);
		m_env._0024bab();
		m_env._0024iZC();
	}

	protected virtual void _0024nMC()
	{
	}

	protected bool _0024CZ(int _1, Grid2D _1, Grid2D _1, out int _1, Action<bool> _1, bool _1, List<int> _1 = null)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024XCC(_1);
		if (actorSkillBase == null)
		{
			_1 = 1025;
			return false;
		}
		if (!actorSkillBase._0024SCA(SkillGroup.SkillGroup_ExtraSkill))
		{
			m_compAction._0024GMC();
		}
		m_compAction._0024iMC(_1);
		if (!m_compBasicCtx._0024MbC() && !m_compBasicCtx._0024mbC())
		{
			m_compAction._0024fMC();
		}
		if (!m_compSkill._0024bdC(_1, _1, _1, out _1))
		{
			DebugUtility._0024Pdb("CastSkillImpl failed skillId:{0} selectGrid1:{1} selectGrid2:{2} errCode:{3}", _1, _1, _1, _1);
			return false;
		}
		BattleActorChar battleActorChar = m_owner as BattleActorChar;
		MirrorSkillCastContext mirrorSkillCastContext = null;
		if (OwnerChar._0024WNC()._0024qlC())
		{
			mirrorSkillCastContext = ActorBufMirrorSkill._0024CP(battleActorChar, _1, _1, _1, _1);
		}
		m_compAction._0024hMC(_1);
		m_env._0024JAd();
		m_env._0024kAd();
		m_compAction._0024BMC(_1);
		bool flag;
		if (m_compBasicCtx._0024QbC() && !actorSkillBase._0024WdA())
		{
			DebugUtility._0024Odb("BattleActorCompOpCtx::CastSkillImpl actor dead actorId:{0}, skillId:{1}", m_compBasicCtx._0024EbC(), _1);
			flag = true;
		}
		else
		{
			flag = m_compSkill._0024cdC(_1, _1, _1, out _1, _1, _1: false, _1);
			if (!flag)
			{
				DebugUtility._0024Pdb("BattleActorCompOpCtx::CastSkillImpl fail errCode:{0}", _1);
				throw new Exception($"BattleActorCompOpCtx::CastSkillImpl fail errCode:{_1}");
			}
			if (mirrorSkillCastContext != null)
			{
				ActorBufMirrorSkill._0024DP(battleActorChar, mirrorSkillCastContext);
			}
		}
		m_compAction._0024cMC(_1);
		m_compEventDispatcher._0024PDC(m_owner as BattleActorChar, _1);
		m_compAction._0024dMC(_1: false);
		m_env._0024bab();
		m_env._0024iZC();
		return flag;
	}

	public virtual List<BattleGridInfo4Move> _0024EEC()
	{
		return m_compMoveable._0024XKC();
	}

	public List<BattleGridInfo4Move> _0024JEC()
	{
		return m_compMoveable._0024yKC();
	}

	public virtual List<BattleGridInfo4Select> _0024kEC()
	{
		return _0024KEC(m_compSkill._0024UeC());
	}

	public virtual List<BattleGridInfo4Select> _0024KEC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024QbC() || m_compAction._0024sEC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024EEC();
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		BattleGrid battleGrid2 = m_compGridCtx._0024WbC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024dH();
			m_compMoveable._0024gEC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024weC(grid2D, _1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024dZ(battleGrid, battleGrid2);
		return grid4selectCacheList;
	}

	private void _0024dZ(BattleGrid _1, BattleGrid _1)
	{
		m_compMoveable._0024gEC(_1._0024dH(), _1: false);
		BattleActorBase battleActorBase = m_owner as BattleActorBase;
		BattleGrid battleGrid = battleActorBase._0024WbC();
		if (battleGrid != _1)
		{
			battleGrid._0024GH(battleActorBase);
			_1._0024gH(battleActorBase);
		}
	}

	public List<BattleGridInfo4Select> _0024lEC()
	{
		return _0024LEC(m_compSkill._0024UeC());
	}

	public virtual List<BattleGridInfo4Select> _0024LEC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024QbC() || m_compAction._0024sEC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024JEC();
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		BattleGrid battleGrid2 = m_compGridCtx._0024WbC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024dH();
			m_compMoveable._0024gEC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024weC(grid2D, _1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024dZ(battleGrid, battleGrid2);
		return grid4selectCacheList;
	}

	public List<BattleGridInfo4Attack> _0024mEC()
	{
		return _0024MEC(m_compSkill._0024UeC());
	}

	public List<BattleGridInfo4Attack> _0024MEC(ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024QbC() || m_compAction._0024sEC())
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024EEC();
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		BattleGrid battleGrid2 = m_compGridCtx._0024WbC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024dH();
			m_compMoveable._0024gEC(grid2D);
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024WeC(grid2D, _1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		_0024dZ(battleGrid, battleGrid2);
		return grid4AttackCacheList;
	}

	public List<BattleGridInfo4Attack> _0024xeC()
	{
		return _0024XeC(m_compSkill._0024UeC());
	}

	public List<BattleGridInfo4Attack> _0024XeC(ActorSkillBase _1)
	{
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		foreach (BattleGridInfo4Move item in _0024EEC())
		{
			if (!item.m_stayable)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024WeC(item.m_battleGrid._0024dH(), _1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		return grid4AttackCacheList;
	}

	public virtual BattleGrid _0024yeC(BattleGrid _1, Grid2D? _1)
	{
		return _0024YeC(_1, _1, m_compSkill._0024UeC());
	}

	public virtual BattleGrid _0024YeC(BattleGrid _1, Grid2D? _1, ActorSkillBase _1)
	{
		if (m_compBasicCtx._0024QbC() || m_compAction._0024sEC())
		{
			return null;
		}
		List<BattleGridInfo4Move> list = _0024JEC();
		int num = int.MaxValue;
		BattleGrid result = null;
		BattleGrid battleGrid = m_compGridCtx._0024xbC();
		BattleGrid battleGrid2 = m_compGridCtx._0024WbC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D grid2D = item.m_battleGrid._0024dH();
			m_compMoveable._0024gEC(grid2D);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024weC(grid2D, _1))
			{
				if (!item2.m_selectable || !Grid2D._0024ZEb(_1._0024dH(), item2.m_battleGrid._0024dH()))
				{
					continue;
				}
				if (!_1.HasValue)
				{
					_0024dZ(battleGrid, battleGrid2);
					return item.m_battleGrid;
				}
				int num2 = grid2D._0024Bf(_1.Value);
				if (num2 < num)
				{
					result = item.m_battleGrid;
					num = num2;
				}
				break;
			}
		}
		_0024dZ(battleGrid, battleGrid2);
		return result;
	}

	private LogicEventCategory _0024NMC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	LogicEventCategory ILogicEventListener._0024ZkC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $NMC
		return this._0024NMC();
	}

	private void _0024oMC(LogicEvent _1)
	{
		switch (_1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_CampStart:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024fEC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_PreActionExec:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024ClC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024ClC();
			}
			break;
		}
	}

	void ILogicEventListener._0024aKC(LogicEvent _1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $oMC
		this._0024oMC(_1);
	}
}
