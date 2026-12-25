using System.Collections.Generic;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDisperseBuf : ActorBufDisperseBuf4Targets
{
	protected ActorBufDisperseBuf(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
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

	protected override void _0024HmC(IEnumerable<BattleActorBase> p1, IEnumerable<BufCategory> p2, int p3, bool p4, BattleActorChar p5)
	{
		foreach (BattleActorBase item in p1)
		{
			if (!item._0024iGC() || !IsBreakWhenOwnerIsDead)
			{
				int p6 = ActorBufTriggerHelper._0024AU(item, p2, p3, p4, p5, p6: false, IsBreakWhenOwnerIsDead);
				_0024do(item, p6);
			}
		}
	}

	protected void _0024do(BattleActorBase p1, int p2)
	{
		int num = _0024ImC();
		if (p2 >= num && _0024fo() != 0)
		{
			p1._0024AHC(_0024fo(), _0024Fo(), -1, BufSrcType.BuffApply, _0024al(), null, null, null, p9: false, null, p11: true, IsBreakWhenOwnerIsDead);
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

	protected override int _0024imC()
	{
		return m_confInfo.FuncParams.get_Item(3);
	}

	protected override int _0024ImC()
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
