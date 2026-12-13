using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonSummonOnTwoPos : ActorSkillSummonBase
{
	protected BattleGrid m_summonDestGrid2;

	protected static int m_paramOffset = 9;

	public ActorSkillSummonSummonOnTwoPos(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override bool _0024nOC(BattleGrid _1, BattleActorChar _1)
	{
		return _0024NpC(_1, 1);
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

	protected override bool _0024LoC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024jH();
		if (!_0024loC(_1, battleActorChar))
		{
			return false;
		}
		return _0024NpC(_1, 1);
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (!_0024NpC(m_summonDestGrid))
		{
			return false;
		}
		if (m_summonDestGrid2 != null && !_0024NpC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024IoC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_owner._0024FcC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024xOC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024xOC();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024jgA(m_summonDestGrid) as BattleActorChar;
		bool flag = _0024QgA(0);
		if (battleActorChar != null)
		{
			m_owner._0024Kab(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024IaC();
			if (flag)
			{
				battleActorChar._0024uEC();
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024jgA(m_summonDestGrid2, 0, 0, 1) is BattleActorChar battleActorChar2)
			{
				m_owner._0024Kab(m_owner, battleActorChar2, actionProcessAttackBase.m_id);
				battleActorChar2._0024IaC();
				if (_0024QgA(1))
				{
					battleActorChar2._0024uEC();
				}
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		if (flag)
		{
			m_charOwner._0024uEC();
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024TdA()._0024JAd();
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024opC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset);
		}
		return base._0024opC(_1);
	}

	protected override int _0024OpC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 1)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 1);
		}
		return base._0024OpC(_1);
	}

	protected override int _0024lpC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 2)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 2);
		}
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024lpC(_1);
	}

	protected override int _0024LpC(int _1 = 0)
	{
		if (_1 == 1 && _0024kgA(m_paramOffset + 4, out var _2))
		{
			return _2;
		}
		_0024kgA(4, out _2);
		return _2;
	}

	protected override int _0024mpC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 5)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 5);
		}
		if (m_conf.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(5);
	}

	protected override int _0024MpC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 6 && m_conf.FuncParams.get_Item(m_paramOffset + 6) >= 0)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 6);
		}
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024kbC();
	}

	protected bool _0024QgA(int _1)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 7)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 7) > 0;
		}
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected override bool _0024npC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 8)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 8) > 0;
		}
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override int _0024ppC()
	{
		return 2;
	}
}
