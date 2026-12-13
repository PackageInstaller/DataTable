using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDepriveAction : ActorBufTriggerable
{
	protected ActorBufDepriveAction(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024LFC()
	{
		if (m_owner._0024LbC())
		{
			m_owner._0024tbC();
			m_owner._0024pEC(_1: true);
			m_owner._0024YZA(m_owner);
		}
	}
}
