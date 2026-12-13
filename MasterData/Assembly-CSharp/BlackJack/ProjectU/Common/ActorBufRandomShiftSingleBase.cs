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

	protected override void _0024oFC()
	{
		m_bufEffectTargetsCollector._0024vFC();
		m_bufEffectTargetsCollector._0024yGC();
	}

	protected override bool _0024MFC()
	{
		return _0024nFC().Count > 0;
	}

	protected override void _0024LFC()
	{
		List<BattleActorBase> list = _0024nFC();
		if (list != null && list.Count != 0)
		{
			BattleActorBase battleActorBase = list.First();
			BattlePassiveMoveHelper._0024Ycb(_0024El(), battleActorBase._0024WbC(), battleActorBase._0024PbC(), new List<BattleActorBase> { battleActorBase }, _0024uQ(), 0, 0, m_owner);
		}
	}

	public override List<BattleActorBase> _0024nFC()
	{
		return m_bufEffectTargetsCollector._0024YGC();
	}

	protected int _0024TQ()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}

	private int _0024uQ()
	{
		return m_confInfo.FuncParams.get_Item(2);
	}
}
