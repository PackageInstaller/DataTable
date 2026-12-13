using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBuf : ActorBufDisperseBuf4Targets
{
	protected ActorBufDisperseBuf(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		if (_0024Do() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024eo());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024eo(), _0024Eo());
		}
	}

	protected override void _0024NGC(IEnumerable<BattleActorBase> _1, IEnumerable<BufCategory> _1, int _1, bool _1, BattleActorChar _1)
	{
		foreach (BattleActorBase item in _1)
		{
			if (!item._0024QbC() || !IsBreakWhenOwnerIsDead)
			{
				int num = ActorBufTriggerHelper._0024Zu(item, _1, _1, _1, _1, _1: false, IsBreakWhenOwnerIsDead);
				_0024do(item, num);
			}
		}
	}

	protected void _0024do(BattleActorBase _1, int _1)
	{
		int num = _0024OGC();
		if (_1 >= num && _0024fo() != 0)
		{
			_1._0024jcC(_0024fo(), _0024Fo(), -1, BufSrcType.BuffApply, _0024al(), null, null, null, _1: false, null, _1: true, IsBreakWhenOwnerIsDead);
		}
	}

	private int _0024Do()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	private int _0024eo()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024Eo()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}

	protected override int _0024oGC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024OGC()
	{
		return m_confInfo.FuncParams.get_Item(4);
	}

	protected int _0024fo()
	{
		if (m_confInfo.FuncParams.Count <= 5)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(5);
	}

	protected int _0024Fo()
	{
		if (m_confInfo.FuncParams.Count <= 6)
		{
			return 0;
		}
		return m_confInfo.FuncParams.get_Item(6);
	}
}
