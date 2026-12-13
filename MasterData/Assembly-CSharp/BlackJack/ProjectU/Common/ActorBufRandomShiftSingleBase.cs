using System.Collections.Generic;
using System.Linq;
using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufRandomShiftSingleBase : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	protected ActorBufRandomShiftSingleBase(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024KkC()
	{
		m_bufEffectTargetsCollector._0024RkC();
		m_bufEffectTargetsCollector._0024UlC();
	}

	protected override bool _0024jkC()
	{
		return _0024JkC().Count > 0;
	}

	protected override void _0024ikC()
	{
		List<BattleActorBase> list = _0024JkC();
		if (list != null && list.Count != 0)
		{
			BattleActorBase battleActorBase = list.First();
			BattlePassiveMoveHelper._0024aCb(_0024El(), battleActorBase._0024SFC(), battleActorBase._0024LFC(), new List<BattleActorBase> { battleActorBase }, _0024TQ(), 0, 0, m_owner);
		}
	}

	public override List<BattleActorBase> _0024JkC()
	{
		return m_bufEffectTargetsCollector._0024vlC();
	}

	protected int _0024tQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024TQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
