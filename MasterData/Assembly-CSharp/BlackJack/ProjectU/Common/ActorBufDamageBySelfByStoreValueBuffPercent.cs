using System.Collections.Generic;
using BlackJack.ConfigData;
using FixMath.NET;
using ProjectU.LogicBase.Common;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDamageBySelfByStoreValueBuffPercent : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufDamageBySelfByStoreValueBuffPercent(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollectorBySelf(this, _0024gn(), _0024Gn(), _0024hn());
	}

	protected override void _0024ikC()
	{
		int num = _0024Fn();
		List<BattleActorBase> list = _0024JkC();
		if (list.Count != 0 && num != 0)
		{
			if (_0024jn())
			{
				num /= list.Count;
			}
			if (_0024Jn() && m_owner._0024mgC(_0024Hn()) is IActorBufStoreValue actorBufStoreValue)
			{
				actorBufStoreValue._0024NmC()._0024zs();
			}
			ActorBufTriggerHelper._0024cU(m_owner, list, m_srcSkill, num);
		}
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		if (_0024JkC().Count > 0)
		{
			return _0024Fn() > 0;
		}
		return false;
	}

	private int _0024Fn()
	{
		if (!(m_owner._0024mgC(_0024Hn()) is IActorBufStoreValue actorBufStoreValue))
		{
			return 0;
		}
		ActorBufStoreValue actorBufStoreValue2 = actorBufStoreValue._0024NmC();
		int num = 0;
		switch (_0024In())
		{
		case 1:
			num = actorBufStoreValue2.m_storeValue1;
			break;
		case 2:
			num = actorBufStoreValue2.m_storeValue2;
			break;
		case 3:
			num = actorBufStoreValue2.m_storeValue3;
			break;
		case 4:
			num = actorBufStoreValue2.m_storeValue4;
			break;
		case 5:
			num = (int)actorBufStoreValue2.m_storeValue5;
			break;
		}
		return (int)(long)(new Fix64(num) * (new Fix64(_0024in()) / Formula.Fix64_10000));
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected override List<Grid2D> _0024kkC()
	{
		return m_bufEffectTargetsCollector._0024ZkC();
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
