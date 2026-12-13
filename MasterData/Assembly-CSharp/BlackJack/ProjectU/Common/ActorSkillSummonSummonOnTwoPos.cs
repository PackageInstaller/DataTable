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

	protected override bool _0024JtC(BattleGrid _1, BattleActorChar _1)
	{
		return _0024kTC(_1, 1);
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

	protected override bool _0024ISC(BattleGrid _1)
	{
		BattleActorChar battleActorChar = _1._0024JH();
		if (!_0024iSC(_1, battleActorChar))
		{
			return false;
		}
		return _0024kTC(_1, 1);
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (!_0024kTC(m_summonDestGrid))
		{
			return false;
		}
		if (m_summonDestGrid2 != null && !_0024kTC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024FSC(BattleGrid _1, bool _1 = false, List<int> _1 = null)
	{
		if (m_owner._0024bGC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024TtC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TtC();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024ggA(m_summonDestGrid) as BattleActorChar;
		bool flag = _0024NgA(0);
		if (battleActorChar != null)
		{
			m_owner._0024mab(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024eEC();
			if (flag)
			{
				battleActorChar._0024qjC();
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024ggA(m_summonDestGrid2, 0, 0, 1) is BattleActorChar battleActorChar2)
			{
				m_owner._0024mab(m_owner, battleActorChar2, actionProcessAttackBase.m_id);
				battleActorChar2._0024eEC();
				if (_0024NgA(1))
				{
					battleActorChar2._0024qjC();
				}
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		if (flag)
		{
			m_charOwner._0024qjC();
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024rdA()._0024Lfd();
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024KTC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset);
		}
		return base._0024KTC(_1);
	}

	protected override int _0024lTC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 1)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 1);
		}
		return base._0024lTC(_1);
	}

	protected override int _0024HTC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 2)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 2);
		}
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024HTC(_1);
	}

	protected override int _0024iTC(int _1 = 0)
	{
		if (_1 == 1 && _0024hgA(m_paramOffset + 4, out var _2))
		{
			return _2;
		}
		_0024hgA(4, out _2);
		return _2;
	}

	protected override int _0024ITC(int _1 = 0)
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

	protected override int _0024jTC(int _1 = 0)
	{
		if (_1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 6 && m_conf.FuncParams.get_Item(m_paramOffset + 6) >= 0)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 6);
		}
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024gFC();
	}

	protected bool _0024NgA(int _1)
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

	protected override bool _0024JTC(int _1 = 0)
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

	protected override int _0024LTC()
	{
		return 2;
	}
}
