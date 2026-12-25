using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRandomShiftSingleBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufRandomShiftSingleBase(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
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

	protected override void _0024FlC()
	{
		List<BattleActorBase> list = _0024hlC();
		if (list != null && list.Count != 0)
		{
			BattleActorBase battleActorBase = list.First();
			BattlePassiveMoveHelper._0024fdb(_0024El(), battleActorBase._0024oGC(), battleActorBase._0024hGC(), new List<BattleActorBase> { battleActorBase }, _0024UQ(), 0, 0, m_owner);
		}
	}

	public override List<BattleActorBase> _0024hlC()
	{
		return m_bufEffectTargetsCollector._0024SmC();
	}

	protected int _0024uQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024UQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
