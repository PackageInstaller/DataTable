using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityBySelf : ActorBufSummonFacility
{
	public ActorBufSummonFacilityBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (_0024aT() == 2)
		{
			_0024Ut();
		}
		m_owner._0024bab();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
		_0024CT();
		m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024bab();
		((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
	}

	private int _0024CT()
	{
		int num = 0;
		int num2 = _0024OiC();
		if (_0024TiC() != 0)
		{
			int num3 = _0024DT(_0024TiC());
			num += num3;
			num2 -= num3;
		}
		if (num2 > 0)
		{
			int num4 = _0024dT(num2);
			num += num4;
		}
		return num;
	}

	private int _0024dT(int _1)
	{
		List<BattleGrid> list = _0024tiC();
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024NiC(list))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private int _0024DT(int _1)
	{
		List<BattleGrid> list = _0024eT();
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024NiC(list))
			{
				break;
			}
			num++;
		}
		return num;
	}

	protected virtual List<BattleGrid> _0024tiC()
	{
		return SkillFormHelper._0024Ay(_0024El(), m_owner._0024WbC(), m_owner._0024PbC(), _0024fT()) as List<BattleGrid>;
	}

	private List<BattleGrid> _0024eT()
	{
		List<BattleGrid> list = SkillFormHelper._0024Ay(_0024El(), m_owner._0024WbC(), m_owner._0024PbC(), _0024fT()) as List<BattleGrid>;
		List<BattleGrid> list2 = _0024ET();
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

	private List<BattleGrid> _0024ET()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _0024El()._0024NqC())
		{
			if (!BattleTeamTypeRelationship._0024FyA(m_owner, item) && SkillFormHelper._0024Ay(_0024El(), item._0024WbC(), null, 2) is List<BattleGrid> { Count: >0 } list3)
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

	protected int _0024fT()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024TiC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
