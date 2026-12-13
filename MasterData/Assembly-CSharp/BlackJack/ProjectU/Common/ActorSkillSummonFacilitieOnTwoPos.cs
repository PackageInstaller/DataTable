using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonFacilitieOnTwoPos : ActorSkillSummonFacilitie
{
	protected BattleGrid m_summonDestGrid2;

	public ActorSkillSummonFacilitieOnTwoPos(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024NoC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024LoC(_1);
	}

	protected override BattleGrid _0024koC(BattleGrid _1)
	{
		return m_owner._0024WbC();
	}

	protected override bool _0024nOC(BattleGrid _1, BattleActorChar _1)
	{
		return _0024PpC(_1, 1);
	}

	protected override bool _0024LoC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (!_0024loC(_1, battleActorChar))
		{
			return false;
		}
		return _0024PpC(_1, 1);
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (m_summonDestGrid2 == null || !_0024PpC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024mgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024IaC();
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			battleActorBase = _0024mgA(m_summonDestGrid2, 1);
			if (battleActorBase != null)
			{
				m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024IaC();
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024TdA()._0024JAd();
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024qpC(int _1)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024qpC(_1);
	}

	protected override bool _0024QpC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4) > 0;
		}
		return true;
	}

	protected override int _0024rpC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5);
		}
		return 0;
	}
}
