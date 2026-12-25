using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonSummonOnTwoPos : ActorSkillSummonBase
{
	protected BattleGrid m_summonDestGrid2;

	protected static int m_paramOffset = 9;

	public ActorSkillSummonSummonOnTwoPos(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override bool _0024JuC(BattleGrid p1, BattleActorChar p2)
	{
		return _0024KUC(p1, 1);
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

	protected override bool _0024hTC(BattleGrid p1)
	{
		BattleActorChar p2 = p1._0024JH();
		if (!_0024GTC(p1, p2))
		{
			return false;
		}
		return _0024KUC(p1, 1);
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		m_summonDestGrid2 = m_skillPipeSelectGrid2;
		if (!_0024KUC(m_summonDestGrid))
		{
			return false;
		}
		if (m_summonDestGrid2 != null && !_0024KUC(m_summonDestGrid2, 1))
		{
			return false;
		}
		return true;
	}

	protected override void _0024eTC(BattleGrid p1, bool p2 = false, List<int> p3 = null)
	{
		if (m_owner._0024xhC(FightLogicFlag.FightLogicFlag_BanSummon))
		{
			_0024TuC();
			return;
		}
		ActionProcessAttackBase actionProcessAttackBase = _0024TuC();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024UgA(m_summonDestGrid) as BattleActorChar;
		bool flag = _0024cGA(0);
		if (battleActorChar != null)
		{
			m_owner._0024QAb(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024ZfC();
			if (flag)
			{
				battleActorChar._0024mkC();
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (m_summonDestGrid2 != null)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			if (_0024UgA(m_summonDestGrid2, 0, 0, 1) is BattleActorChar battleActorChar2)
			{
				m_owner._0024QAb(m_owner, battleActorChar2, actionProcessAttackBase.m_id);
				battleActorChar2._0024ZfC();
				if (_0024cGA(1))
				{
					battleActorChar2._0024mkC();
				}
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		if (flag)
		{
			m_charOwner._0024mkC();
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024wdA()._0024Ngd();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		m_summonDestGrid2 = null;
	}

	protected override int _0024lUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset);
		}
		return base._0024lUC(p1);
	}

	protected override int _0024LUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 1)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 1);
		}
		return base._0024LUC(p1);
	}

	protected override int _0024iUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 2)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 2);
		}
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024iUC(p1);
	}

	protected override int _0024IUC(int p1 = 0)
	{
		if (p1 == 1 && _0024VgA(m_paramOffset + 4, out var p2))
		{
			return p2;
		}
		_0024VgA(4, out p2);
		return p2;
	}

	protected override int _0024jUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 5)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 5);
		}
		if (m_conf.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(5);
	}

	protected override int _0024JUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 6 && m_conf.FuncParams.get_Item(m_paramOffset + 6) >= 0)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 6);
		}
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024BGC();
	}

	protected bool _0024cGA(int p1)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 7)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 7) > 0;
		}
		if (m_conf.FuncParams.Count > 7)
		{
			return m_conf.FuncParams.get_Item(7) > 0;
		}
		return false;
	}

	protected override bool _0024kUC(int p1 = 0)
	{
		if (p1 == 1 && m_conf.FuncParams.Count > m_paramOffset + 8)
		{
			return m_conf.FuncParams.get_Item(m_paramOffset + 8) > 0;
		}
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override int _0024mUC()
	{
		return 2;
	}
}
