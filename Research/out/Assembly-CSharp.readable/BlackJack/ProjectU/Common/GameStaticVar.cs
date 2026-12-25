using BlackJack.BJFramework.Runtime.PlayerContext;
using BlackJack.ProjectU.Common.Components.Client;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.Common;

public static class GameStaticVar
{
	public static ProjectUPlayerContext playerContext => PlayerContextBase.GetInstance() as ProjectUPlayerContext;

	public static IGamePlayer gamePlayer
	{
		get
		{
			if (playerContext == null)
			{
				return null;
			}
			return playerContext.GamePlayer;
		}
	}
}
