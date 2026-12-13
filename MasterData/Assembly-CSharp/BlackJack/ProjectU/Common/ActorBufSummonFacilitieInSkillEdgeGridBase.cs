using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilitieInSkillEdgeGridBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected Grid2D m_centerGrid = Grid2D.Null;

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024LFC()
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024OBC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		List<BattleGrid> list = _0024jiC(actionInitiatorActiveSkill._0024cEA(), actionInitiatorActiveSkill._0024aEA());
		if (list.Count == 0)
		{
			return;
		}
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		bool flag = _0024kiC();
		Dictionary<PropertiesId, Fix64>  = null;
		PropertyUtil._0024rf(out , m_owner, _0024KiC());
		foreach (BattleGrid item in list)
		{
			if (_0024gt() || item._0024jH() == null)
			{
				Grid2D grid2D = item._0024dH();
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024cAd(_0024ft(), 0, 10000, 7, m_owner._0024JbC(), grid2D.m_x, grid2D.m_y, 0, out var _2, out var _, m_owner, flag, ))
				{
					BattleActorFacilitie battleActorFacilitie = _2 as BattleActorFacilitie;
					battleActorFacilitie._0024rBA(m_owner);
					m_owner._0024Kab(m_owner, battleActorFacilitie, 0, 0, _0024JiC(item));
				}
				m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		_0024El()._0024JAd();
	}

	protected abstract List<BattleGrid> _0024jiC(List<BattleGrid> _1, BattleGrid _1);

	protected virtual Grid2D _0024JiC(BattleGrid _1)
	{
		if (_0024Ft() && Grid2D._0024afb(m_centerGrid, Grid2D.Null))
		{
			return m_centerGrid;
		}
		return m_owner._0024pbC();
	}

	protected int _0024ft()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024Ft()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected bool _0024gt()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	protected virtual bool _0024kiC()
	{
		return false;
	}

	protected virtual int _0024KiC()
	{
		return 0;
	}
}
