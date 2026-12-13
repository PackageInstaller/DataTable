using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilitieInSkillEdgeGridBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1) : ActorBufTriggerable(_1, _1, _1, _1)
{
	protected Grid2D m_centerGrid = Grid2D.Null;

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected override void _0024ikC()
	{
		ActorSkillBase actionInitiatorActiveSkill = m_owner._0024kgC().ActionInitiatorActiveSkill;
		if (actionInitiatorActiveSkill == null)
		{
			return;
		}
		List<BattleGrid> list = _0024FMC(actionInitiatorActiveSkill._0024aEA(), actionInitiatorActiveSkill._0024yeA());
		if (list.Count == 0)
		{
			return;
		}
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		bool flag = _0024GMC();
		Dictionary<PropertiesId, Fix64>  = null;
		PropertyUtil._0024Rf(out , m_owner, _0024hMC());
		foreach (BattleGrid item in list)
		{
			if (_0024Ft() || item._0024JH() == null)
			{
				Grid2D grid2D = item._0024DH();
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
				if (_0024El()._0024efd(_0024Et(), 0, 10000, 7, m_owner._0024FFC(), grid2D.m_x, grid2D.m_y, 0, out var _2, out var _, m_owner, flag, ))
				{
					BattleActorFacilitie battleActorFacilitie = _2 as BattleActorFacilitie;
					battleActorFacilitie._0024OBA(m_owner);
					m_owner._0024mab(m_owner, battleActorFacilitie, 0, 0, _0024gMC(item));
				}
				m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		_0024El()._0024Lfd();
	}

	protected abstract List<BattleGrid> _0024FMC(List<BattleGrid> _1, BattleGrid _1);

	protected virtual Grid2D _0024gMC(BattleGrid _1)
	{
		if (_0024ft() && Grid2D._0024Bfb(m_centerGrid, Grid2D.Null))
		{
			return m_centerGrid;
		}
		return m_owner._0024lFC();
	}

	protected int _0024Et()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected bool _0024ft()
	{
		if (m_confInfo.FuncParams.Count > 1)
		{
			return m_confInfo.FuncParams.get_Item(1) > 0;
		}
		return false;
	}

	protected bool _0024Ft()
	{
		if (m_confInfo.FuncParams.Count > 2)
		{
			return m_confInfo.FuncParams.get_Item(2) > 0;
		}
		return false;
	}

	protected virtual bool _0024GMC()
	{
		return false;
	}

	protected virtual int _0024hMC()
	{
		return 0;
	}
}
