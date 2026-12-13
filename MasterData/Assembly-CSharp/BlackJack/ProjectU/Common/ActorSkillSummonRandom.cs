using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandom(ConfigDataSkillInfo _1, ISkillEnv _1) : ActorSkillSummonBase(_1, _1)
{
	private readonly List<BattleGrid> _0024Ep = new List<BattleGrid>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected override bool _0024JSC(BattleGrid _1, BattleGrid _1, IEnumerable<BattleActorBase> _1)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		ListUsePool<BattleGrid> listUsePool = _0024HEA(m_owner._0024SFC(), _0024FEA(_1), null);
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024JH() == null && _0024kTC(item))
			{
				list.Add(item);
			}
		}
		listUsePool._0024if();
		if (!list.Any())
		{
			return false;
		}
		int num = 0;
		while (num < SummonActorCountMax || list.Count < 0)
		{
			int index = m_env._0024gQC()._0024Pfd(list.Count);
			_0024Ep.Add(list.get_Item(index));
			num++;
			list.RemoveAt(index);
		}
		return _0024Ep.Any();
	}

	protected override int _0024HTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024HTC(_1);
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
		foreach (BattleGrid item in _0024Ep)
		{
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorBase battleActorBase = _0024ggA(item);
			if (battleActorBase != null)
			{
				m_owner._0024mab(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024eEC();
				m_charOwner._0024IiC(battleActorBase as BattleActorChar);
			}
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024rdA()._0024Lfd();
	}

	protected override void _0024kSC(bool _1 = false)
	{
		base._0024kSC(_1);
		_0024Ep.Clear();
	}

	protected override int _0024iTC(int _1 = 0)
	{
		_0024hgA(5, out var _2);
		return _2;
	}

	protected override int _0024ITC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024jTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024gFC();
	}

	protected override bool _0024JTC(int _1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
