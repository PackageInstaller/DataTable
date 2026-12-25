using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufSummonFacilitiesBySpecialActorImmV2 : ActorBufSummonFacility
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected List<BattleGrid> m_centerGridList;

	public ActorBufSummonFacilitiesBySpecialActorImmV2(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	public override void _0024glC(BattleActorChar p1)
	{
		base._0024glC(p1);
		_0024QlC();
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorFromAllChars(this, _0024Ut(), _0024vt());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return m_bufEffectTargetsCollector._0024SmC().Count > 0;
	}

	private List<BattleGrid> _0024st()
	{
		if (m_centerGridList != null)
		{
			return m_centerGridList;
		}
		if (m_bufEffectTargetsCollector is ActorBufEffectTargetsCollectorFromAllChars actorBufEffectTargetsCollectorFromAllChars && Enumerable.Count(actorBufEffectTargetsCollectorFromAllChars._0024SmC()) > 0)
		{
			m_centerGridList = new List<BattleGrid>();
			foreach (BattleActorBase item in actorBufEffectTargetsCollectorFromAllChars._0024SmC())
			{
				BattleGrid battleGrid = item._0024oGC();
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

	protected override void _0024FlC()
	{
		if (_0024bT() == 2)
		{
			_0024Vt();
		}
		if (_0024st().Any())
		{
			m_owner._0024hAb();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupStart);
			_0024St();
			m_owner._0024tAb(m_owner, ProcessType.ProcessType_SummonGroupEnd);
			m_owner._0024hAb();
			((IBattleActorCompOwner)m_owner)._0024OtC()._0024mfd();
		}
	}

	private int _0024St()
	{
		int num = 0;
		int num2 = _0024JNC();
		if (num2 > 0)
		{
			int num3 = _0024tt(num2);
			num += num3;
		}
		return num;
	}

	private int _0024tt(int p1)
	{
		List<BattleGrid> p2 = _0024Tt();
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

	private List<BattleGrid> _0024Tt()
	{
		List<BattleGrid> list = _0024st();
		if (!list.Any())
		{
			return list;
		}
		List<BattleGrid> list2 = new List<BattleGrid>();
		foreach (BattleGrid item in list)
		{
			foreach (BattleGrid item2 in SkillFormHelper._0024Cy(_0024El(), item, null, _0024ut()))
			{
				if (!list2.Contains(item2))
				{
					list2.Add(item2);
				}
			}
		}
		return list2;
	}

	protected int _0024ut()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024Ut()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024vt()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}
}
