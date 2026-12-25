using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySelfByStoreValueBuffPercent : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDamageBySelfByStoreValueBuffPercent(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024gn(), _0024Gn(), _0024hn());
	}

	protected override void _0024FlC()
	{
		int num = _0024Fn();
		List<BattleActorBase> list = _0024hlC();
		if (list.Count != 0 && num != 0)
		{
			if (_0024jn())
			{
				num /= list.Count;
			}
			if (_0024Jn() && m_owner._0024ihC(_0024Hn()) is IActorBufStoreValue actorBufStoreValue)
			{
				actorBufStoreValue._0024lnC()._0024aS();
			}
			ActorBufTriggerHelper._0024DU(m_owner, list, m_srcSkill, num);
		}
	}

	protected override void _0024ilC()
	{
		m_bufEffectTargetsCollector._0024plC();
		m_bufEffectTargetsCollector._0024smC();
	}

	protected override bool _0024GlC()
	{
		if (_0024hlC().Count > 0)
		{
			return _0024Fn() > 0;
		}
		return false;
	}

	private int _0024Fn()
	{
		if (!(m_owner._0024ihC(_0024Hn()) is IActorBufStoreValue actorBufStoreValue))
		{
			return 0;
		}
		ActorBufStoreValue actorBufStoreValue2 = actorBufStoreValue._0024lnC();
		int p = 0;
		switch (_0024In())
		{
		case 1:
			p = actorBufStoreValue2.m_storeValue1;
			break;
		case 2:
			p = actorBufStoreValue2.m_storeValue2;
			break;
		case 3:
			p = actorBufStoreValue2.m_storeValue3;
			break;
		case 4:
			p = actorBufStoreValue2.m_storeValue4;
			break;
		case 5:
			p = (int)actorBufStoreValue2.m_storeValue5;
			break;
		}
		return (int)(long)(new Fix64(p) * (new Fix64(_0024in()) / Formula.Fix64_10000));
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected override List<Grid2D> _0024HlC()
	{
		return m_bufEffectTargetsCollector._0024xlC();
	}

	private int _0024gn()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024Gn()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024hn()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	private int _0024Hn()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	private int _0024in()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	private int _0024In()
	{
		return m_confInfo.FuncParams.get_Item(5);
	}

	private bool _0024jn()
	{
		if (m_confInfo.FuncParams.Count > 6)
		{
			return m_confInfo.FuncParams.get_Item(6) > 0;
		}
		return false;
	}

	private bool _0024Jn()
	{
		if (m_confInfo.FuncParams.Count > 7)
		{
			return m_confInfo.FuncParams.get_Item(7) > 0;
		}
		return false;
	}
}
