using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufShieldHealBySelf : ActorBufShieldHeal4Self
{
	protected ActorBufShieldHealBySelf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024as(), _0024As(), _0024bs());
	}

	protected int _0024as()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024As()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024bs()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override bool _0024VlC()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected override void _0024FlC()
	{
		int num = _0024Bs();
		if (num != 3)
		{
			base._0024FlC();
		}
		int p = _0024cs();
		foreach (BattleActorBase item in _0024hlC())
		{
			if (item is BattleActorChar p2)
			{
				ActorBufTriggerHelper._0024iU(p2, num, p);
			}
		}
	}

	protected override int _0024LnC()
	{
		if (_0024Cs())
		{
			List<BattleActorBase> list = _0024hlC();
			if (list.Count > 0)
			{
				Fix64 fix = (Fix64)m_owner._0024UGC();
				Fix64 fix2 = (Fix64)m_owner.GetCurrHp();
				Fix64 fix3 = (Fix64)list.get_Item(0)._0024UGC();
				Fix64 fix4 = new Fix64(m_confInfo.FuncParams.get_Item(14)) / Formula.Fix64_10000;
				return (int)(long)((fix - fix2) / fix * fix3 * fix4);
			}
		}
		int num = _0024ds();
		if (num > 0)
		{
			List<BattleActorBase> list2 = _0024hlC();
			if (list2.Count > 0 && list2.get_Item(0) is BattleActorChar battleActorChar)
			{
				Fix64 fix5 = (Fix64)m_owner._0024xkC();
				Fix64 fix6 = (Fix64)m_owner._0024VkC();
				Fix64 fix7 = (Fix64)battleActorChar._0024xkC();
				return (int)(long)(fix6 / fix5 * fix7 * new Fix64(num) / Formula.Fix64_10000);
			}
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024mnC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024MnC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024nnC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024NnC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	protected override int _0024onC()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected override int _0024OnC()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override int _0024pnC()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	protected int _0024Bs()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}

	protected int _0024cs()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected bool _0024Cs()
	{
		if (m_confInfo.FuncParams.Count > 14)
		{
			return m_confInfo.FuncParams.get_Item(14) > 0;
		}
		return false;
	}

	protected int _0024ds()
	{
		if (m_confInfo.FuncParams.Count > 15)
		{
			return m_confInfo.FuncParams.get_Item(15);
		}
		return 0;
	}
}
