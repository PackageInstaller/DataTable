using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;
using ProjectU.LogicBase.Utility;

namespace BlackJack.ProjectU.Common;

public class ActorSkillSummonRandom(ConfigDataSkillInfo p1, ISkillEnv p2) : ActorSkillSummonBase(p1, p2)
{
	private readonly List<BattleGrid> _0024Op = new List<BattleGrid>();

	protected int SummonActorCountMax => m_conf.FuncParams.get_Item(2);

	protected override bool _0024iTC(BattleGrid p1, BattleGrid p2, IEnumerable<BattleActorBase> p3)
	{
		List<BattleGrid> list = new List<BattleGrid>();
		ListUsePool<BattleGrid> listUsePool = _0024mEA(m_owner._0024oGC(), _0024kEA(p1), null);
		foreach (BattleGrid item in listUsePool)
		{
			if (item._0024JH() == null && _0024KUC(item))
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
			int index = m_env._0024ERC()._0024Rgd(list.Count);
			_0024Op.Add(list.get_Item(index));
			num++;
			list.RemoveAt(index);
		}
		return _0024Op.Any();
	}

	protected override int _0024iUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 3)
		{
			return m_conf.FuncParams.get_Item(3);
		}
		return base._0024iUC(p1);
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
		foreach (BattleGrid item in _0024Op)
		{
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceStart);
			BattleActorBase battleActorBase = _0024UgA(item);
			if (battleActorBase != null)
			{
				m_owner._0024QAb(m_owner, battleActorBase, actionProcessAttackBase.m_id);
				battleActorBase._0024ZfC();
				m_charOwner._0024EjC(battleActorBase as BattleActorChar);
			}
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonOnceEnd);
		}
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		_0024wdA()._0024Ngd();
	}

	protected override void _0024ITC(bool p1 = false)
	{
		base._0024ITC(p1);
		_0024Op.Clear();
	}

	protected override int _0024IUC(int p1 = 0)
	{
		_0024VgA(5, out var p2);
		return p2;
	}

	protected override int _0024jUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_conf.FuncParams.get_Item(6);
	}

	protected override int _0024JUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 7 && m_conf.FuncParams.get_Item(7) >= 0)
		{
			return m_conf.FuncParams.get_Item(7);
		}
		return (int)m_owner._0024BGC();
	}

	protected override bool _0024kUC(int p1 = 0)
	{
		if (m_conf.FuncParams.Count > 8)
		{
			return m_conf.FuncParams.get_Item(8) > 0;
		}
		return false;
	}
}
