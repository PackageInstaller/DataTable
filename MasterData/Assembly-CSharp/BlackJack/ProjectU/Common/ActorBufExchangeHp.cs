using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufExchangeHp : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExchangeHp(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		int hpPercent = m_owner.GetHpPercent();
		int num = 1;
		foreach (BattleActorBase item in _0024hlC())
		{
			if (num < item.GetHpPercent())
			{
				num = item.GetHpPercent();
			}
		}
		int p = m_owner.GetHpPercent() - num;
		_0024kO(m_owner, p);
		foreach (BattleActorBase item2 in _0024hlC())
		{
			p = item2.GetHpPercent() - hpPercent;
			_0024kO(item2, p);
		}
	}

	public void _0024kO(BattleActorBase p1, int p2)
	{
		int num = (int)(long)Fix64.Floor(new Fix64(p1._0024UGC()) * (new Fix64(p2) / new Fix64(10000)));
		if (num > 0)
		{
			if (p1.GetCurrHp() <= num)
			{
				num = p1.GetCurrHp() - 1;
			}
			ActorBufTriggerHelper._0024EU(p1, num);
		}
		else if (num < 0)
		{
			BattleActorChar battleActorChar = (BattleActorChar)p1;
			ActorBufTriggerHelper._0024fU(battleActorChar, battleActorChar, -num);
		}
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024KO(), _0024lO(), _0024LO());
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		return _0024hlC().Count > 0;
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	private int _0024KO()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024lO()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024LO()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
