using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilityBySelf : ActorBufSummonFacility
{
	public ActorBufSummonFacilityBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (_0024bT() == 2)
		{
			_0024Vt();
		}
		m_owner._0024hAb();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
		_0024DT();
		m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
		m_owner._0024hAb();
		((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
	}

	private int _0024DT()
	{
		int num = 0;
		int num2 = _0024JNC();
		if (_0024ONC() != 0)
		{
			int num3 = _0024ET(_0024ONC());
			num += num3;
			num2 -= num3;
		}
		if (num2 > 0)
		{
			int num4 = _0024eT(num2);
			num += num4;
		}
		return num;
	}

	private int _0024eT(int p1)
	{
		List<BattleGrid> p2 = _0024oNC();
		int num = 0;
		for (int i = 1; i <= p1; i++)
		{
			if (!_0024iNC(p2))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private int _0024ET(int p1)
	{
		List<BattleGrid> p2 = _0024fT();
		int num = 0;
		for (int i = 1; i <= p1; i++)
		{
			if (!_0024iNC(p2))
			{
				break;
			}
			num++;
		}
		return num;
	}

	protected virtual List<BattleGrid> _0024oNC()
	{
		return SkillFormHelper._0024Cy(_0024El(), m_owner._0024oGC(), m_owner._0024hGC(), _0024gT()) as List<BattleGrid>;
	}

	private List<BattleGrid> _0024fT()
	{
		List<BattleGrid> list = SkillFormHelper._0024Cy(_0024El(), m_owner._0024oGC(), m_owner._0024hGC(), _0024gT()) as List<BattleGrid>;
		List<BattleGrid> list2 = _0024FT();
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

	private List<BattleGrid> _0024FT()
	{
		List<BattleGrid> list = new List<BattleGrid>();
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleActorChar item in _0024El()._0024QVC())
		{
			if (!BattleTeamTypeRelationship._0024bYA(m_owner, item) && SkillFormHelper._0024Cy(_0024El(), item._0024oGC(), null, 2) is List<BattleGrid> { Count: >0 } list3)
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

	protected int _0024gT()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected virtual int _0024ONC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
