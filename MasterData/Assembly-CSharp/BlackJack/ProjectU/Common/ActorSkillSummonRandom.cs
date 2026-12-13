using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandom(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillSummonBase(_1, _1)
{
	private readonly List<BattleGrid> _0024kp = new List<BattleGrid>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected override bool _0024MoC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		ListUsePool<BattleGrid> listUsePool = _0024JEA(m_owner._0024WbC(), _0024HEA(_1), null);
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024jH() == null && _0024NpC(item))
			{
				list.Add(item);
			}
		}
		listUsePool._0024Hf();
		if (!list.Any())
		{
			return false;
		}
		int num = 0;
		while (num < SummonActorCountMax || list.Count < 0)
		{
			int index = m_env._0024JmC()._0024NAd(list.Count);
			_0024kp.Add(list.get_Item(index));
			num++;
			list.RemoveAt(index);
		}
		return _0024kp.Any();
	}

	protected override int _0024lpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024lpC(_1);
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
		foreach (BattleGrid item in _0024kp)
		{
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorBase battleActorBase = _0024jgA(item);
			if (battleActorBase != null)
			{
				m_owner._0024Kab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024IaC();
				m_charOwner._0024nDC(battleActorBase as BattleActorChar);
			}
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024TdA()._0024JAd();
	}

	protected override void _0024noC(bool _1 = false)
	{
		base._0024noC(_1);
		_0024kp.Clear();
	}

	protected override int _0024LpC(int _1 = 0)
	{
		_0024kgA(5, out var _2);
		return _2;
	}

	protected override int _0024mpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024MpC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024kbC();
	}

	protected override bool _0024npC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
