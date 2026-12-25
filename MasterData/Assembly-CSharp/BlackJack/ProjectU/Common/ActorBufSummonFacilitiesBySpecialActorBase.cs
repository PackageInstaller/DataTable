using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufSummonFacilitiesBySpecialActorBase : ActorBufSummonFacility
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected List<BattleGrid> m_centerGridList;

	protected ActorBufSummonFacilitiesBySpecialActorBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySpecialActor(this, _0024Rt(), 0);
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
	}

	protected override bool _0024GlC()
	{
		return true;
	}

	private List<BattleGrid> _0024Ot()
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

	protected override void _0024FlC()
	{
		if (_0024bT() == 2)
		{
			_0024Vt();
		}
		if (_0024Ot().Any())
		{
			m_owner._0024hAb();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024pt();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024hAb();
			((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
		}
	}

	protected override bool _0024FNC()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}

	protected override int _0024gNC()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7);
		}
		return 0;
	}

	protected override bool _0024GNC()
	{
		if (m_confInfo.FuncParams.Count > 8)
		{
			return m_confInfo.FuncParams.get_Item(8) > 0;
		}
		return false;
	}

	protected override bool _0024hNC()
	{
		if (m_confInfo.FuncParams.Count > 9)
		{
			return m_confInfo.FuncParams.get_Item(9) > 0;
		}
		return false;
	}

	private int _0024pt()
	{
		int num = 0;
		int num2 = _0024JNC();
		if (num2 > 0)
		{
			int num3 = _0024Pt(num2);
			num += num3;
		}
		return num;
	}

	private int _0024Pt(int p1)
	{
		List<BattleGrid> list = _0024Qt();
		if (_0024hNC())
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
			int num = _0024qt(p1, list2);
			if (num >= p1)
			{
				return num;
			}
			return num + _0024qt(p1, list3);
		}
		return _0024qt(p1, list);
	}

	private int _0024qt(int p1, List<BattleGrid> p2)
	{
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

	private List<BattleGrid> _0024Qt()
	{
		List<BattleGrid> list = _0024Ot();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			bool p = false;
			BattleActorChar battleActorChar = item._0024JH();
			if (battleActorChar != null && battleActorChar._0024LI())
			{
				p = true;
			}
			foreach (BattleGrid item2 in SkillFormHelper._0024Cy(_0024El(), item, null, _0024rt(), p))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024rt()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Rt()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}
}
