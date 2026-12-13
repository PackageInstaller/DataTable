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

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024Qt(), 0);
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
	}

	protected override bool _0024MFC()
	{
		return true;
	}

	private List<BattleGrid> _0024Nt()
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

	protected override void _0024LFC()
	{
		if (_0024aT() == 2)
		{
			_0024Ut();
		}
		if (_0024Nt().Any())
		{
			m_owner._0024bab();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024ot();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024bab();
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
		}
	}

	protected override bool _0024liC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}

	protected override int _0024LiC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	protected override bool _0024miC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override bool _0024MiC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	private int _0024ot()
	{
		int num = 0;
		int num2 = _0024OiC();
		if (num2 > 0)
		{
			int num3 = _0024Ot(num2);
			num += num3;
		}
		return num;
	}

	private int _0024Ot(int _1)
	{
		List<BattleGrid> list = _0024Pt();
		if (_0024MiC())
		{
			List<BattleGrid> list2 = new List<BattleGrid>();
			List<BattleGrid> list3 = new List<BattleGrid>();
			foreach (BattleGrid item in list)
			{
				if (item._0024jH() != null)
				{
					list3.Add(item);
				}
				else
				{
					list2.Add(item);
				}
			}
			int num = _0024pt(_1, list2);
			if (num >= _1)
			{
				return num;
			}
			return num + _0024pt(_1, list3);
		}
		return _0024pt(_1, list);
	}

	private int _0024pt(int _1, List<BattleGrid> _1)
	{
		int num = 0;
		for (int i = 1; i <= _1; i++)
		{
			if (!_0024NiC(_1))
			{
				break;
			}
			num++;
		}
		return num;
	}

	private List<BattleGrid> _0024Pt()
	{
		List<BattleGrid> list = _0024Nt();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			bool flag = false;
			BattleActorChar battleActorChar = item._0024jH();
			if (battleActorChar != null && battleActorChar._0024LI())
			{
				flag = true;
			}
			foreach (BattleGrid item2 in SkillFormHelper._0024Ay(_0024El(), item, null, _0024qt(), flag))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024qt()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Qt()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
