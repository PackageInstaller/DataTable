using System;
using System.Collections.Generic;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class BattleActorCompOpCtx(IBattleActorCompOwner p1) : BattleActorCompBase(p1), IBattleActorCompOpCtx, ILogicEventListener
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

	public override bool _0024BoC()
	{
		if (!base._0024BoC())
		{
			return false;
		}
		return true;
	}

	public override bool _0024coC()
	{
		if (!base._0024coC())
		{
			return false;
		}
		m_compGridCtx = OwnerChar._0024QtC();
		m_compMoveable = OwnerChar._0024KtC();
		m_compBasicCtx = OwnerChar._0024PtC();
		m_compAction = OwnerChar._0024ntC();
		m_compSkill = OwnerChar._0024ltC();
		m_compEventPipe = m_owner._0024ptC();
		m_compEventDispatcher = m_owner._0024utC();
		m_compEventPipe._0024MGC(this);
		return true;
	}

	public bool _0024EZ(Grid2D p1, bool p2, List<BattleGrid> p3 = null, int p4 = 0, int? p5 = null, bool p6 = false)
	{
		if (m_compMoveable._0024yqC(p1, p2, p3, p4, p5, p6))
		{
			m_env._0024hAb();
			m_env._0024mfd();
			return true;
		}
		throw new Exception("MoveImpl exception");
	}

	public void _0024rJC(bool p1)
	{
		if (!m_compBasicCtx._0024eGC() && !m_compBasicCtx._0024DGC())
		{
			m_compAction._0024asC();
		}
		m_compAction._0024csC(p1);
		m_compMoveable._0024AQC();
		_0024isC();
		m_compAction._0024yRC(p1: true);
		m_env._0024hAb();
		m_env._0024mfd();
	}

	protected virtual void _0024isC()
	{
	}

	protected bool _0024fZ(int p1, Grid2D p2, Grid2D p3, out int p4, Action<bool> p5, bool p6, List<int> p7 = null)
	{
		ActorSkillBase actorSkillBase = m_compSkill._0024piC(p1);
		if (actorSkillBase == null)
		{
			p4 = 1025;
			return false;
		}
		if (!actorSkillBase._0024vCA(SkillGroup.SkillGroup_ExtraSkill))
		{
			m_compAction._0024BsC();
		}
		m_compAction._0024dsC(p1);
		if (!m_compBasicCtx._0024eGC() && !m_compBasicCtx._0024DGC())
		{
			m_compAction._0024asC();
		}
		if (!m_compSkill._0024SiC(p1, p2, p3, out p4))
		{
			DebugUtility._0024WDb("CastSkillImpl failed skillId:{0} selectGrid1:{1} selectGrid2:{2} errCode:{3}", p1, p2, p3, p4);
			return false;
		}
		BattleActorChar p8 = m_owner as BattleActorChar;
		MirrorSkillCastContext mirrorSkillCastContext = null;
		if (OwnerChar._0024stC()._0024lQC())
		{
			mirrorSkillCastContext = ActorBufMirrorSkill._0024CP(p8, p1, p2, p3, p7);
		}
		m_compAction._0024csC(p6);
		m_env._0024Ngd();
		m_env._0024ogd();
		m_compAction._0024WRC(p1);
		bool flag;
		if (m_compBasicCtx._0024iGC() && !actorSkillBase._0024zdA())
		{
			DebugUtility._0024VDb("BattleActorCompOpCtx::CastSkillImpl actor dead actorId:{0}, skillId:{1}", m_compBasicCtx._0024wgC(), p1);
			flag = true;
		}
		else
		{
			flag = m_compSkill._0024TiC(p1, p2, p3, out p4, p5, p6: false, p7);
			if (!flag)
			{
				DebugUtility._0024WDb("BattleActorCompOpCtx::CastSkillImpl fail errCode:{0}", p4);
				throw new Exception($"BattleActorCompOpCtx::CastSkillImpl fail errCode:{p4}");
			}
			if (mirrorSkillCastContext != null)
			{
				ActorBufMirrorSkill._0024DP(p8, mirrorSkillCastContext);
			}
		}
		m_compAction._0024xRC(p1);
		m_compEventDispatcher._0024hjC(m_owner as BattleActorChar, p1);
		m_compAction._0024yRC(p1: false);
		m_env._0024hAb();
		m_env._0024mfd();
		return flag;
	}

	public virtual List<BattleGridInfo4Move> _0024WJC()
	{
		return m_compMoveable._0024SqC();
	}

	public List<BattleGridInfo4Move> _0024BkC()
	{
		return m_compMoveable._0024tqC();
	}

	public virtual List<BattleGridInfo4Select> _0024ckC()
	{
		return _0024CkC(m_compSkill._0024MJC());
	}

	public virtual List<BattleGridInfo4Select> _0024CkC(ActorSkillBase p1)
	{
		if (m_compBasicCtx._0024iGC() || m_compAction._0024kkC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024WJC();
		BattleGrid p2 = m_compGridCtx._0024OGC();
		BattleGrid p3 = m_compGridCtx._0024oGC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D p4 = item.m_battleGrid._0024DH();
			m_compMoveable._0024yJC(p4);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024oJC(p4, p1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024FZ(p2, p3);
		return grid4selectCacheList;
	}

	private void _0024FZ(BattleGrid p1, BattleGrid p2)
	{
		m_compMoveable._0024yJC(p1._0024DH(), p2: false);
		BattleActorBase battleActorBase = m_owner as BattleActorBase;
		BattleGrid battleGrid = battleActorBase._0024oGC();
		if (battleGrid != p2)
		{
			battleGrid._0024hH(battleActorBase);
			p2._0024GH(battleActorBase);
		}
	}

	public List<BattleGridInfo4Select> _0024dkC()
	{
		return _0024DkC(m_compSkill._0024MJC());
	}

	public virtual List<BattleGridInfo4Select> _0024DkC(ActorSkillBase p1)
	{
		if (m_compBasicCtx._0024iGC() || m_compAction._0024kkC())
		{
			return EnumerableEmptyRefs.Empty4SelGridLst;
		}
		List<BattleGridInfo4Select> grid4selectCacheList = m_grid4selectCacheList;
		grid4selectCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024BkC();
		BattleGrid p2 = m_compGridCtx._0024OGC();
		BattleGrid p3 = m_compGridCtx._0024oGC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D p4 = item.m_battleGrid._0024DH();
			m_compMoveable._0024yJC(p4);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024oJC(p4, p1))
			{
				if (!grid4selectCacheList.Contains(item2))
				{
					grid4selectCacheList.Add(item2);
				}
			}
		}
		_0024FZ(p2, p3);
		return grid4selectCacheList;
	}

	public List<BattleGridInfo4Attack> _0024ekC()
	{
		return _0024EkC(m_compSkill._0024MJC());
	}

	public List<BattleGridInfo4Attack> _0024EkC(ActorSkillBase p1)
	{
		if (m_compBasicCtx._0024iGC() || m_compAction._0024kkC())
		{
			return EnumerableEmptyRefs.Empty4AttGridLst;
		}
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		List<BattleGridInfo4Move> list = _0024WJC();
		BattleGrid p2 = m_compGridCtx._0024OGC();
		BattleGrid p3 = m_compGridCtx._0024oGC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D p4 = item.m_battleGrid._0024DH();
			m_compMoveable._0024yJC(p4);
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024OJC(p4, p1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		_0024FZ(p2, p3);
		return grid4AttackCacheList;
	}

	public List<BattleGridInfo4Attack> _0024pJC()
	{
		return _0024PJC(m_compSkill._0024MJC());
	}

	public List<BattleGridInfo4Attack> _0024PJC(ActorSkillBase p1)
	{
		List<BattleGridInfo4Attack> grid4AttackCacheList = m_grid4AttackCacheList;
		grid4AttackCacheList.Clear();
		foreach (BattleGridInfo4Move item in _0024WJC())
		{
			if (!item.m_stayable)
			{
				continue;
			}
			foreach (BattleGridInfo4Attack item2 in m_compSkill._0024OJC(item.m_battleGrid._0024DH(), p1))
			{
				if (!grid4AttackCacheList.Contains(item2))
				{
					grid4AttackCacheList.Add(item2);
				}
			}
		}
		return grid4AttackCacheList;
	}

	public virtual BattleGrid _0024qJC(BattleGrid p1, Grid2D? p2)
	{
		return _0024QJC(p1, p2, m_compSkill._0024MJC());
	}

	public virtual BattleGrid _0024QJC(BattleGrid p1, Grid2D? p2, ActorSkillBase p3)
	{
		if (m_compBasicCtx._0024iGC() || m_compAction._0024kkC())
		{
			return null;
		}
		List<BattleGridInfo4Move> list = _0024BkC();
		int num = int.MaxValue;
		BattleGrid result = null;
		BattleGrid p4 = m_compGridCtx._0024OGC();
		BattleGrid p5 = m_compGridCtx._0024oGC();
		foreach (BattleGridInfo4Move item in list)
		{
			if (!item.m_stayable)
			{
				continue;
			}
			Grid2D p6 = item.m_battleGrid._0024DH();
			m_compMoveable._0024yJC(p6);
			foreach (BattleGridInfo4Select item2 in m_compSkill._0024oJC(p6, p3))
			{
				if (!item2.m_selectable || !Grid2D._0024hFb(p1._0024DH(), item2.m_battleGrid._0024DH()))
				{
					continue;
				}
				if (!p2.HasValue)
				{
					_0024FZ(p4, p5);
					return item.m_battleGrid;
				}
				int num2 = p6._0024cf(p2.Value);
				if (num2 < num)
				{
					result = item.m_battleGrid;
					num = num2;
				}
				break;
			}
		}
		_0024FZ(p4, p5);
		return result;
	}

	private LogicEventCategory _0024IsC()
	{
		return LogicEventCategory.LogicEventCategory_SkillAndBattle;
	}

	LogicEventCategory ILogicEventListener._0024UPC()
	{
		//ILSpy generated this explicit interface implementation from .override directive in $IsC
		return this._0024IsC();
	}

	private void _0024jsC(LogicEvent p1)
	{
		switch (p1.m_eventId)
		{
		case LogicEventIDDefine.LogicEventIDDefine_CampStart:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024xJC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_PreActionExec:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024XqC();
			}
			break;
		case LogicEventIDDefine.LogicEventIDDefine_ActorActionEnd:
			if (m_compMoveable != null)
			{
				m_compMoveable._0024XqC();
			}
			break;
		}
	}

	void ILogicEventListener._0024vPC(LogicEvent p1)
	{
		//ILSpy generated this explicit interface implementation from .override directive in $jsC
		this._0024jsC(p1);
	}
}
