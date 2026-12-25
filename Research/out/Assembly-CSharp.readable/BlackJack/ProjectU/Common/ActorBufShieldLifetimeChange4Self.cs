using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldLifetimeChange4Self : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufShieldLifetimeChange4Self(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024flC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024FlC()
	{
		int p = _0024Ds();
		int p2 = _0024es();
		ActorBufTriggerHelper._0024iU(m_owner, p, p2);
	}

	public int _0024Ds()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024es()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
