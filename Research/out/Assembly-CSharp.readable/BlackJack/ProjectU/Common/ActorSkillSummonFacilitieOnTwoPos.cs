using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitieOnTwoPos : ActorSkillSummonFacilitie
{
	protected BattleGrid m_summonDestGrid2;

	public ActorSkillSummonFacilitieOnTwoPos(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024jTC(BattleGrid p1)
	{
		if (p1 == null)
		{
			return false;
		}
		return _0024hTC(p1);
	}

	protected override BattleGrid _0024FTC(BattleGrid p1)
	{
		return m_owner._0024oGC();
	}

	protected override bool _0024JuC(BattleGrid p1, BattleActorChar p2)
	{
		return _0024MUC(p1, 1);
	}

	protected override bool _0024hTC(BattleGrid p1)
	{
		BattleActorChar p2 = p1._0024JH();
		if (!_0024GTC(p1, p2))
		{
			return false;
		}
		return _0024MUC(p1, 1);
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (m_summonDestGrid2 == null || !_0024MUC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024XgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024ZfC();
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			battleActorBase = _0024XgA(m_summonDestGrid2, 1);
			if (battleActorBase != null)
			{
				m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024ZfC();
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024wdA()._0024Ngd();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024nUC(int p1)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024nUC(p1);
	}

	protected override bool _0024NUC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4) > 0;
		}
		return true;
	}

	protected override int _0024oUC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5);
		}
		return 0;
	}
}
