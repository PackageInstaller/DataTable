using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufAttachBuf4SelfByTeleportToFarPassThrough : ActorBufAttachBuf
{
	public ActorBufAttachBuf4SelfByTeleportToFarPassThrough(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override bool _0024jkC()
	{
		return _0024okC() >= 1;
	}

	protected override int _0024NkC()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	protected override int _0024okC()
	{
		return _0024El()._0024Udd().TeleportToFarPassThrough.m_passThroughEnemyCount;
	}
}
