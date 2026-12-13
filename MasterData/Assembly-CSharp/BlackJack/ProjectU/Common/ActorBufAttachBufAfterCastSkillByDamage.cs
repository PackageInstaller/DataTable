using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkillByDamage : ActorBufAttachBuf
{
	public ActorBufAttachBufAfterCastSkillByDamage(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		if (_0024PFC() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelfByDamage(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorByDamage(this, _0024qFC(), _0024QFC());
		}
	}
}
