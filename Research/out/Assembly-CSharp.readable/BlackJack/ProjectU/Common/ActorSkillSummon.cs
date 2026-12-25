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

	public ActorSkillSummon(ConfigDataSkillInfo p1, ISkillEnv p2)
		: base(p1, p2)
	{
	}

	protected override int _0024iUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 2)
		{
			return m_conf.FuncParams.get_Item(2);
		}
		return base._0024iUC(p1);
	}

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		if (!base._0024iTC(p1, p2, p3))
		{
			return false;
		}
		m_summonDestGrid = m_skillPipeSelectGrid;
		if (!_0024KUC(m_summonDestGrid))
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
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
		BattleActorChar battleActorChar = _0024UgA(m_summonDestGrid) as BattleActorChar;
		if (battleActorChar != null)
		{
			m_owner._0024QAb(m_owner, battleActorChar, actionProcessAttackBase.m_id);
			battleActorChar._0024ZfC();
			if (ClearActionChance)
			{
				battleActorChar._0024UgC(0);
				battleActorChar._0024hkC(p1: true);
			}
			int num = _0024ugA();
			if (num >= 0)
			{
				battleActorChar._0024PI(num);
			}
			if (IgnoreForceAction)
			{
				battleActorChar._0024mkC();
				m_charOwner._0024mkC();
			}
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		if (battleActorChar != null && ClearActionChance)
		{
			battleActorChar._0024EAb(battleActorChar);
		}
		_0024wdA()._0024Ngd();
	}

	protected override int _0024IUC(int p1 = 0)
	{
		_0024VgA(4, out var p2);
		return p2;
	}

	protected override int _0024jUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(5);
	}

	protected override int _0024JUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 6 && m_conf.FuncParams.get_Item(6) >= 0)
		{
			return m_conf.FuncParams.get_Item(6);
		}
		return (int)m_owner._0024BGC();
	}

	protected int _0024ugA()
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

	protected override bool _0024kUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 11)
		{
			return m_conf.FuncParams.get_Item(11) > 0;
		}
		return false;
	}
}
