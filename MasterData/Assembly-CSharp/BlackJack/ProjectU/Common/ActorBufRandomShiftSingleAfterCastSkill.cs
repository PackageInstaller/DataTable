using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRandomShiftSingleAfterCastSkill : ActorBufRandomShiftSingleBase
{
	public ActorBufRandomShiftSingleAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		if (_0024tQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024TQ());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024TQ());
		}
	}

	private int _0024tQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
