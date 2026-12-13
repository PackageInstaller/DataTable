using BlackJack.BJFramework.Runtime;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class InnerFakeStaticActorHelper
{
	private static IStaticActor m_actor;

	public static bool HaveFakeActor => m_actor != null;

	public static void SetActor(IStaticActor _1)
	{
		m_actor = _1;
	}

	public static IStaticActor GetStaticActor(int _1)
	{
		if (HaveFakeActor)
		{
			return null;
		}
		if (!(GameManager.Instance.PlayerContext is ProjectUPlayerContext { GamePlayer: not null } projectUPlayerContext))
		{
			return null;
		}
		return projectUPlayerContext.GamePlayer._0024qmD(_1);
	}
}
