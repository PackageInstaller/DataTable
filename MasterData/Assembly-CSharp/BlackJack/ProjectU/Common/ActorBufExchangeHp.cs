using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;

namespace BlackJack.ProjectU.Common;

public class ActorBufExchangeHp : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufExchangeHp(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		int hpPercent = m_owner.GetHpPercent();
		int num = 1;
		foreach (BattleActorBase item in _0024nFC())
		{
			if (num < item.GetHpPercent())
			{
				num = item.GetHpPercent();
			}
		}
		int num2 = m_owner.GetHpPercent() - num;
		_0024kO(m_owner, num2);
		foreach (BattleActorBase item2 in _0024nFC())
		{
			num2 = item2.GetHpPercent() - hpPercent;
			_0024kO(item2, num2);
		}
	}

	public void _0024kO(BattleActorBase _1, int _1)
	{
		int num = (int)(long)Fix64.Floor(new Fix64(_1._0024dBC()) * (new Fix64(_1) / new Fix64(10000)));
		if (num > 0)
		{
			if (_1.GetCurrHp() <= num)
			{
				num = _1.GetCurrHp() - 1;
			}
			ActorBufTriggerHelper._0024DU(_1, num);
		}
		else if (num < 0)
		{
			BattleActorChar battleActorChar = (BattleActorChar)_1;
			ActorBufTriggerHelper._0024eU(battleActorChar, battleActorChar, -num);
		}
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024KO(), _0024lO(), _0024LO());
	}

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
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
