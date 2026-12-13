using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitiesBySpecialActorImmV2 : ActorBufSummonFacility
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected List<BattleGrid> m_centerGridList;

	public ActorBufSummonFacilitiesBySpecialActorImmV2(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	public override void _0024IkC(BattleActorChar _1)
	{
		base._0024IkC(_1);
		_0024tkC();
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorFromAllChars(this, _0024tt(), _0024Tt());
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return m_bufEffectTargetsCollector._0024vlC().Count > 0;
	}

	private List<BattleGrid> _0024Qt()
	{
		if (m_centerGridList != null)
		{
			return m_centerGridList;
		}
		if (m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorFromAllChars actorBufEffectTargetsCollectorFromAllChars && Enumerable.Count(actorBufEffectTargetsCollectorFromAllChars._0024vlC()) > 0)
		{
			m_centerGridList = new List<BattleGrid>();
			foreach (BattleActorBase item in actorBufEffectTargetsCollectorFromAllChars._0024vlC())
			{
				BattleGrid battleGrid = item._0024SFC();
				if (!m_centerGridList.Contains(battleGrid))
				{
					m_centerGridList.Add(battleGrid);
				}
				if (!(item is BattleActorChar battleActorChar) || !battleActorChar._0024LI() || !battleGrid._0024NH())
				{
					continue;
				}
				foreach (BattleGrid item2 in battleGrid._0024LH())
				{
					if (!m_centerGridList.Contains(item2))
					{
						m_centerGridList.Add(item2);
					}
				}
			}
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
		if (_0024Qt().Any())
		{
			m_owner._0024Cab();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024rt();
			m_owner._0024Oab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024Cab();
			((IBattleActorCompOwner)m_owner)._0024qsC()._0024ked();
		}
	}

	private int _0024rt()
	{
		int num = 0;
		int num2 = _0024lMC();
		if (num2 > 0)
		{
			int num3 = _0024Rt(num2);
			num += num3;
		}
		return num;
	}

	private int _0024Rt(int _1)
	{
		List<BattleGrid> list = _0024st();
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

	private List<BattleGrid> _0024st()
	{
		List<BattleGrid> list = _0024Qt();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			foreach (BattleGrid item2 in SkillFormHelper._0024ay(_0024El(), item, null, _0024St()))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024St()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024tt()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024Tt()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}
}
