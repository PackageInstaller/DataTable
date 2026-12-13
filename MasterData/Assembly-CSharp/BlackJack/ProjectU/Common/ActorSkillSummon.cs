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

	protected override int _0024HTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024HTC(_1);
	}

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		if (!base._0024JSC(_1, _1, _1))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		if (!_0024kTC(m_summonDestGrid))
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
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024ggA(m_summonDestGrid) as BattleActorChar;
		if (battleActorChar != null)
		{
			m_owner._0024mab(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024eEC();
			if (ClearActionChance)
			{
				battleActorChar._0024zfC(0);
				battleActorChar._0024ljC(_1: true);
			}
			int num = _0024FgA();
			if (num >= 0)
			{
				battleActorChar._0024PI(num);
			}
			if (IgnoreForceAction)
			{
				battleActorChar._0024qjC();
				m_charOwner._0024qjC();
			}
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (battleActorChar != null && ClearActionChance)
		{
			battleActorChar._0024aab(battleActorChar);
		}
		_0024rdA()._0024Lfd();
	}

	protected override int _0024iTC(int _1 = 0)
	{
		_0024hgA(4, out var _2);
		return _2;
	}

	protected override int _0024ITC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(5);
	}

	protected override int _0024jTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024gFC();
	}

	protected int _0024FgA()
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

	protected override bool _0024JTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 11)
		{
			return m_conf.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
