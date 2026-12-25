using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDepriveAction : ActorBufTriggerable
{
	protected ActorBufDepriveAction(int p1, ConfigDataActorBufInfo p2, int p3, int p4)
		: base(p1, p2, p3, p4)
	{
	}

	protected override void _0024FlC()
	{
		if (m_owner._0024dGC())
		{
			m_owner._0024KGC();
			m_owner._0024hkC(p1: true);
			m_owner._0024EAb(m_owner);
		}
	}
}
