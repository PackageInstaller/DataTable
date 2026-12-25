using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilitieInSkillEdgeGridBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4) : ActorBufTriggerable(p1, p2, p3, p4)
{
	protected Grid2D m_centerGrid = Grid2D.Null;

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024FlC()
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024ghC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		List<BattleGrid> list = _0024dNC(actionInitiatorActiveSkill._0024EEA(), actionInitiatorActiveSkill._0024CEA());
		if (list.Count == 0)
		{
			return;
		}
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		bool p = _0024ENC();
		Dictionary<PropertiesId, Fix64> p2 = null;
		PropertyUtil._0024Rf(out p2, m_owner, _0024fNC());
		for (int i = 0; i < list.Count; i++)
		{
			BattleGrid battleGrid = list.get_Item(i);
			if (battleGrid != null && (_0024Gt() || battleGrid._0024JH() == null))
			{
				Grid2D grid2D = battleGrid._0024DH();
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024ggd(_0024eNC(i), 0, 10000, 7, m_owner._0024bGC(), grid2D.m_x, grid2D.m_y, 0, out var p3, out var _, m_owner, p, p2))
				{
					BattleActorFacilitie battleActorFacilitie = p3 as BattleActorFacilitie;
					battleActorFacilitie._0024TBA(m_owner);
					m_owner._0024QAb(m_owner, battleActorFacilitie, 0, 0, _0024DNC(battleGrid));
				}
				m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		_0024El()._0024Ngd();
	}

	protected abstract List<BattleGrid> _0024dNC(List<BattleGrid> p1, BattleGrid p2);

	protected virtual Grid2D _0024DNC(BattleGrid p1)
	{
		if (_0024gt() && Grid2D._0024HFb(m_centerGrid, Grid2D.Null))
		{
			return m_centerGrid;
		}
		return m_owner._0024GGC();
	}

	protected int _0024Ft()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected virtual int _0024eNC(int p1)
	{
		return _0024Ft();
	}

	protected bool _0024gt()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected bool _0024Gt()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	protected virtual bool _0024ENC()
	{
		return false;
	}

	protected virtual int _0024fNC()
	{
		return 0;
	}
}
