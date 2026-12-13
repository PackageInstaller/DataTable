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

	public override void _0024mFC(BattleActorChar _1)
	{
		base._0024mFC(_1);
		_0024WFC();
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorFromAllChars(this, _0024Tt(), _0024ut());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return m_bufEffectTargetsCollector._0024YGC().Count > 0;
	}

	private List<BattleGrid> _0024rt()
	{
		if (m_centerGridList != null)
		{
			return m_centerGridList;
		}
		if (m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorFromAllChars actorBufEffectTargetsCollectorFromAllChars && Enumerable.Count(actorBufEffectTargetsCollectorFromAllChars._0024YGC()) > 0)
		{
			m_centerGridList = new List<BattleGrid>();
			foreach (BattleActorBase item in actorBufEffectTargetsCollectorFromAllChars._0024YGC())
			{
				BattleGrid battleGrid = item._0024WbC();
				if (!m_centerGridList.Contains(battleGrid))
				{
					m_centerGridList.Add(battleGrid);
				}
				if (!(item is BattleActorChar battleActorChar) || !battleActorChar._0024LI() || !battleGrid._0024nH())
				{
					continue;
				}
				foreach (BattleGrid item2 in battleGrid._0024lH())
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

	protected override void _0024LFC()
	{
		if (_0024aT() == 2)
		{
			_0024Ut();
		}
		if (_0024rt().Any())
		{
			m_owner._0024bab();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024Rt();
			m_owner._0024nab(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024bab();
			((IBattleActorCompOwner)m_owner)._0024tNC()._0024iZC();
		}
	}

	private int _0024Rt()
	{
		int num = 0;
		int num2 = _0024OiC();
		if (num2 > 0)
		{
			int num3 = _0024st(num2);
			num += num3;
		}
		return num;
	}

	private int _0024st(int _1)
	{
		List<BattleGrid> list = _0024St();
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

	private List<BattleGrid> _0024St()
	{
		List<BattleGrid> list = _0024rt();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			foreach (BattleGrid item2 in SkillFormHelper._0024Ay(_0024El(), item, null, _0024tt()))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024tt()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Tt()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024ut()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}
}
