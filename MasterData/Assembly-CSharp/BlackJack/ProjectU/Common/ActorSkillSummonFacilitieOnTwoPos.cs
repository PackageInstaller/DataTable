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

	protected override bool _0024KSC(BattleGrid _1)
	{
		if (_1 == null)
		{
			return false;
		}
		return _0024ISC(_1);
	}

	protected override BattleGrid _0024hSC(BattleGrid _1)
	{
		return m_owner._0024SFC();
	}

	protected override bool _0024JtC(BattleGrid _1, BattleActorChar _1)
	{
		return _0024mTC(_1, 1);
	}

	protected override bool _0024ISC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024JH();
		if (!_0024iSC(_1, battleActorChar))
		{
			return false;
		}
		return _0024mTC(_1, 1);
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (m_summonDestGrid2 == null || !_0024mTC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorBase battleActorBase = _0024jgA(m_summonDestGrid);
		if (battleActorBase != null)
		{
			m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
			battleActorBase._0024eEC();
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			battleActorBase = _0024jgA(m_summonDestGrid2, 1);
			if (battleActorBase != null)
			{
				m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024eEC();
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024rdA()._0024Lfd();
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024MTC(int _1)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024MTC(_1);
	}

	protected override bool _0024nTC()
	{
		if (m_conf.FuncParams.Count > 4)
		{
			return m_conf.FuncParams.get_Item(4) > 0;
		}
		return true;
	}

	protected override int _0024NTC()
	{
		if (m_conf.FuncParams.Count > 5)
		{
			return m_conf.FuncParams.get_Item(5);
		}
		return 0;
	}
}
