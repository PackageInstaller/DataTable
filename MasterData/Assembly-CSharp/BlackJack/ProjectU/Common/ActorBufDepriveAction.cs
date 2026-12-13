using BlackJack.ConfigData;

namespace BlackJack.ProjectU.Common;

public abstract class ActorBufDepriveAction : ActorBufTriggerable
{
	protected ActorBufDepriveAction(int _1, ConfigDataActorBufInfo _1, int _1, int _1)
		: base(_1, _1, _1, _1)
	{
	}

	protected override void _0024ikC()
	{
		if (m_owner._0024HFC())
		{
			m_owner._0024pFC();
			m_owner._0024ljC(_1: true);
			m_owner._0024aab(m_owner);
		}
	}
}
