using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilitiesBySpecialActorBase : ActorBufSummonFacility
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected List<BattleGrid> m_centerGridList;

	protected ActorBufSummonFacilitiesBySpecialActorBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024qt(), 0);
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
	}

	protected override bool _0024jkC()
	{
		return true;
	}

	private List<BattleGrid> _0024nt()
	{
		if (m_centerGridList != null)
		{
			return m_centerGridList;
		}
		if (m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorBySpecialActor actorBufEffectTargetsCollectorBySpecialActor && actorBufEffectTargetsCollectorBySpecialActor._0024eO().Count > 0)
		{
			m_centerGridList = new List<BattleGrid>();
			m_centerGridList.AddRange(actorBufEffectTargetsCollectorBySpecialActor._0024eO());
		}
		else
		{
			m_centerGridList = EnumerableEmptyRefs.EmptyGridLst;
		}
		return m_centerGridList;
	}

	protected override void _0024ikC()
	{
		if (_0024Zt() == 2)
		{
			_0024ut();
		}
		if (_0024nt().Any())
		{
			m_owner._0024Cab();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024Nt();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024Cab();
			((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
		}
	}

	protected override bool _0024HMC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}

	protected override int _0024iMC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	protected override bool _0024IMC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override bool _0024jMC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	private int _0024Nt()
	{
		int num = 0;
		int num2 = _0024lMC();
		if (num2 > 0)
		{
			int num3 = _0024ot(num2);
			num += num3;
		}
		return num;
	}

	private int _0024ot(int _1)
	{
		List<BattleGrid> list = _0024pt();
		if (_0024jMC())
		{
			List<BattleGrid> list2 = new List<BattleGrid>();
			List<BattleGrid> list3 = new List<BattleGrid>();
			foreach (BattleGrid item in list)
			{
				if (item._0024JH() != null)
				{
					list3.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
			int num = _0024Ot(_1, list2);
			if (num >= _1)
			{
				return num;
			}
			return num + _0024Ot(_1, list3);
		}
		return _0024Ot(_1, list);
	}

	private int _0024Ot(int _1, List<BattleGrid> _1)
	{
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024kMC(_1))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private List<BattleGrid> _0024pt()
	{
		List<BattleGrid> list = _0024nt();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			bool flag = false;
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && battleActorChar._0024LI())
			{
				flag = true;
			}
			foreach (BattleGrid item2 in SkillFormHelper._0024ay(_0024El(), item, null, _0024Pt(), flag))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024Pt()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024qt()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
