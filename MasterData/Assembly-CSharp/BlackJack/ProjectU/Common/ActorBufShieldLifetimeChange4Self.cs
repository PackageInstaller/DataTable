using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public class ActorBufShieldLifetimeChange4Self : ActorBufTriggerable
{
	protected IActorBufEffectTargetsCollector m_bufEffectTargetsCollector;

	public ActorBufShieldLifetimeChange4Self(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024HkC()
	{
		m_bufEffectTargetsCollector = new ActorBufEffectTargetCollectorSpecificSelf(m_owner);
	}

	protected override void _0024ikC()
	{
		int num = _0024Cs();
		int num2 = _0024ds();
		ActorBufTriggerHelper._0024GU(m_owner, num, num2);
	}

	public int _0024Cs()
	{
		return m_confInfo.FuncParams.get_Item(0);
	}

	public int _0024ds()
	{
		return m_confInfo.FuncParams.get_Item(1);
	}
}
