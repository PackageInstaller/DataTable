using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummon : ActorSkillSummonBase
{
	protected int? m_summonActorActionValue;

	protected bool ClearActionChance
	{
		get
		{
			if (m_conf.FuncParams.Count > 7)
			{
				return m_conf.FuncParams.get_Item(7) > 0;
			}
			return false;
		}
	}

	protected int DeltaActionValue
	{
		get
		{
			if (m_conf.FuncParams.Count > 9)
			{
				return m_conf.FuncParams.get_Item(9);
			}
			return 0;
		}
	}

	protected bool IgnoreForceAction
	{
		get
		{
			if (m_conf.FuncParams.Count > 10)
			{
				return m_conf.FuncParams.get_Item(10) > 0;
			}
			return false;
		}
	}

	public ActorSkillSummon(ConfigDataSkillInfo _1, ISkillEnv _1)
		: base(_1, _1)
	{
	}

	protected override int _0024lpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024lpC(_1);
	}

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024MoC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		if (!_0024NpC(m_summonDestGrid))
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
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024jgA(m_summonDestGrid) as BattleActorChar;
		if (battleActorChar != null)
		{
			m_owner._0024Kab(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024IaC();
			if (ClearActionChance)
			{
				battleActorChar._0024dbC(0);
				battleActorChar._0024pEC(_1: true);
			}
			int num = _0024IgA();
			if (num >= 0)
			{
				battleActorChar._0024PI(num);
			}
			if (IgnoreForceAction)
			{
				battleActorChar._0024uEC();
				m_charOwner._0024uEC();
			}
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (battleActorChar != null && ClearActionChance)
		{
			battleActorChar._0024YZA(battleActorChar);
		}
		_0024TdA()._0024JAd();
	}

	protected override int _0024LpC(int _1 = 0)
	{
		_0024kgA(4, out var _2);
		return _2;
	}

	protected override int _0024mpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(5);
	}

	protected override int _0024MpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024kbC();
	}

	protected int _0024IgA()
	{
		if (!m_summonActorActionValue.HasValue)
		{
			if (m_conf.FuncParams.Count > 8)
			{
				m_summonActorActionValue = m_conf.FuncParams.get_Item(8);
			}
			else
			{
				m_summonActorActionValue = -1;
			}
			return m_summonActorActionValue.Value;
		}
		if (m_summonActorActionValue >= 0)
		{
			m_summonActorActionValue += DeltaActionValue;
		}
		return m_summonActorActionValue.Value;
	}

	protected override bool _0024npC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 11)
		{
			return m_conf.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
