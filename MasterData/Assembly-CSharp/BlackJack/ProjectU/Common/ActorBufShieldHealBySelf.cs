using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufShieldHealBySelf : ActorBufShieldHeal4Self
{
	protected ActorBufShieldHealBySelf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024zR(), _0024ZR(), _0024as());
	}

	protected int _0024zR()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected int _0024ZR()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	protected int _0024as()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	public override bool _0024ykC()
	{
		return m_confInfo.FuncParams.get_Item(3) == 1;
	}

	protected override void _0024ikC()
	{
		int num = _0024As();
		if (num != 3)
		{
			base._0024ikC();
		}
		int num2 = _0024bs();
		foreach (BattleActorBase item in _0024JkC())
		{
			if (item is BattleActorChar battleActorChar)
			{
				ActorBufTriggerHelper._0024GU(battleActorChar, num, num2);
			}
		}
	}

	protected override int _0024omC()
	{
		if (_0024Bs())
		{
			List<BattleActorBase> list = _0024JkC();
			if (list.Count > 0)
			{
				Fix64 fix = (Fix64)m_owner._0024zFC();
				Fix64 fix2 = (Fix64)m_owner.GetCurrHp();
				Fix64 fix3 = (Fix64)list.get_Item(0)._0024zFC();
				Fix64 fix4 = new Fix64(m_confInfo.FuncParams.get_Item(14)) / Formula.Fix64_10000;
				return (int)(long)((fix - fix2) / fix * fix3 * fix4);
			}
		}
		int num = _0024cs();
		if (num > 0)
		{
			List<BattleActorBase> list2 = _0024JkC();
			if (list2.Count > 0 && list2.get_Item(0) is BattleActorChar battleActorChar)
			{
				Fix64 fix5 = (Fix64)m_owner._0024zjC();
				Fix64 fix6 = (Fix64)m_owner._0024XjC();
				Fix64 fix7 = (Fix64)battleActorChar._0024zjC();
				return (int)(long)(fix6 / fix5 * fix7 * new Fix64(num) / Formula.Fix64_10000);
			}
		}
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected override int _0024OmC()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected override int _0024pmC()
	{
		return m_confInfo.FuncParams.get_Item(6);
	}

	protected override int _0024PmC()
	{
		return m_confInfo.FuncParams.get_Item(7);
	}

	protected override int _0024qmC()
	{
		return m_confInfo.FuncParams.get_Item(8);
	}

	protected override int _0024QmC()
	{
		return m_confInfo.FuncParams.get_Item(9);
	}

	protected override int _0024rmC()
	{
		return m_confInfo.FuncParams.get_Item(10);
	}

	protected override int _0024RmC()
	{
		return m_confInfo.FuncParams.get_Item(11);
	}

	protected int _0024As()
	{
		return m_confInfo.FuncParams.get_Item(12);
	}

	protected int _0024bs()
	{
		return m_confInfo.FuncParams.get_Item(13);
	}

	protected bool _0024Bs()
	{
		if (m_confInfo.FuncParams.Count > 14)
		{
			return m_confInfo.FuncParams.get_Item(14) > 0;
		}
		return false;
	}

	protected int _0024cs()
	{
		if (m_confInfo.FuncParams.Count > 15)
		{
			return m_confInfo.FuncParams.get_Item(15);
		}
		return 0;
	}
}
