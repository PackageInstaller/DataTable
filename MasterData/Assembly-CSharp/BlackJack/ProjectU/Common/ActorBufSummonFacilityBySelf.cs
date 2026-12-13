using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityBySelf : ActorBufSummonFacility
{
	public ActorBufSummonFacilityBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (_0024Zt() == 2)
		{
			_0024ut();
		}
		m_owner._0024Cab();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		_0024cT();
		m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024Cab();
		((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
	}

	private int _0024cT()
	{
		int num = 0;
		int num2 = _0024lMC();
		if (_0024qMC() != 0)
		{
			int num3 = _0024dT(_0024qMC());
			num += num3;
			num2 -= num3;
		}
		if (num2 > 0)
		{
			int num4 = _0024CT(num2);
			num += num4;
		}
		return num;
	}

	private int _0024CT(int _1)
	{
		List<BattleGrid> list = _0024PMC();
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024kMC(list))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private int _0024dT(int _1)
	{
		List<BattleGrid> list = _0024DT();
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024kMC(list))
			{
				break;
			}
			num++;
		}
		return num;
	}

	protected virtual List<BattleGrid> _0024PMC()
	{
		return SkillFormHelper._0024ay(_0024El(), m_owner._0024SFC(), m_owner._0024LFC(), _0024ET()) as List<BattleGrid>;
	}

	private List<BattleGrid> _0024DT()
	{
		List<BattleGrid> list = SkillFormHelper._0024ay(_0024El(), m_owner._0024SFC(), m_owner._0024LFC(), _0024ET()) as List<BattleGrid>;
		List<BattleGrid> list2 = _0024eT();
		List<BattleGrid> list3 = new List<BattleGrid>();
		if (list != null)
		{
			foreach (BattleGrid item in list)
			{
				if (list2.Contains(item))
				{
					list3.Add(item);
				}
			}
		}
		return list3;
	}

	private List<BattleGrid> _0024eT()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _0024El()._0024qUC())
		{
			if (!BattleTeamTypeRelationship._0024hyA(m_owner, item) && SkillFormHelper._0024ay(_0024El(), item._0024SFC(), null, 2) is List<BattleGrid> { Count: >0 } list3)
			{
				list2.AddRange(list3);
			}
		}
		foreach (BattleGrid item2 in list2)
		{
			if (!list.Contains(item2))
			{
				list.Add(item2);
			}
		}
		return list;
	}

	protected int _0024ET()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024qMC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
