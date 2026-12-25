using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBufAfterCastSkillByDamage : ActorBufAttachBuf
{
	public ActorBufAttachBufAfterCastSkillByDamage(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		if (_0024JlC() == 0)
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelfByDamage(m_owner);
		}
		else
		{
			m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorByDamage(this, _0024klC(), _0024KlC());
		}
	}
}
