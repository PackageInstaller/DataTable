using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfByTeleportToFarPassThrough : ActorBufAttachBuf
{
	public ActorBufAttachBuf4SelfByTeleportToFarPassThrough(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override bool _0024GlC()
	{
		return _0024LlC() >= 1;
	}

	protected override int _0024llC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024LlC()
	{
		return _0024El()._0024Wed().TeleportToFarPassThrough.m_passThroughEnemyCount;
	}
}
