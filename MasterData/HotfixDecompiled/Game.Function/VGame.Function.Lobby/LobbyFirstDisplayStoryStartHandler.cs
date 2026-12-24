namespace VGame.Function.Lobby
{
	[Event(SceneType.Client)]
	public class LobbyFirstDisplayStoryStartHandler : AEvent<Evt_OnStoryGraphStart>
	{
		protected override void Run(Scene scene, Evt_OnStoryGraphStart evt)
		{
			int num = 1;
			LobbyComponent lobbyComponent = default;
			while (true)
			{
				switch (num)
				{
				case 0:
					return;
				case 2:
					((LobbyComponent)(lobbyComponent)).OnFirstDisplayStoryStart((evt.StoryID));
					return;
				}
				LobbyComponent lobbyComponent2 = ((Entity)(scene)).LobbyComp();
				if (lobbyComponent2 == null)
				{
					lobbyComponent = lobbyComponent2;
					num = 0;
				}
				else
				{
					lobbyComponent = lobbyComponent2;
					num = 2;
				}
			}
		}
	}
}
