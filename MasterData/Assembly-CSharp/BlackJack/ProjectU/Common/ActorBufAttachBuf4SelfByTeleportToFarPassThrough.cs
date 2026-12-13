using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfByTeleportToFarPassThrough : ActorBufAttachBuf
{
	public ActorBufAttachBuf4SelfByTeleportToFarPassThrough(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024lFC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override bool _0024MFC()
	{
		return _0024RFC() >= 1;
	}

	protected override int _0024rFC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024RFC()
	{
		return _0024El()._0024SYC().TeleportToFarPassThrough.m_passThroughEnemyCount;
	}
}
