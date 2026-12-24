namespace VGame.FunctionView
{
	[Event(SceneType.Client)]
	public class LobbyAvatarStoryDisposedHandler : AEvent<Evt_StoryDisposed>
	{
		protected override void Run(Scene scene, Evt_StoryDisposed evt)
		{
			int num = 0;
			while (true)
			{
				switch (num)
				{
				default:
					if (evt.StoryId != ((TbMainInterfaceCONST)(((Tables)(CfgManager.tables)).TbMainInterfaceCONST)).StoryID)
					{
						return;
					}
					break;
				case 1:
					LobbyAvatarCameraGuideHold.ClearHostedInteractionPanel();
					return;
				}
				num = 1;
			}
		}
	}
}
