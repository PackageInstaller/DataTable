using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufRandomShiftSingleAfterCastSkill : ActorBufRandomShiftSingleBase
{
	public ActorBufRandomShiftSingleAfterCastSkill(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (_0024TQ() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner, _0024uQ());
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetsCollector(this, _0024uQ());
		}
	}

	private int _0024TQ()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}
}
