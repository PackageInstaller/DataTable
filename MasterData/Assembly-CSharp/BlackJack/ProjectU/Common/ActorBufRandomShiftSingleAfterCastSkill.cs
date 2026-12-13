using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRandomShiftSingleAfterCastSkill : ActorBufRandomShiftSingleBase
{
	public ActorBufRandomShiftSingleAfterCastSkill(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		if (_0024SQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024tQ());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024tQ());
		}
	}

	private int _0024SQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
