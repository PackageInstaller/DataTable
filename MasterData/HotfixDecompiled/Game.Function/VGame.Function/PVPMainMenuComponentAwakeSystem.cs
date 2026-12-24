namespace VGame.Function
{
	[FriendOf(typeof(PVPMainMenuComponent))]
	public class PVPMainMenuComponentAwakeSystem : AwakeSystem<PVPMainMenuComponent>
	{
		protected override void Awake(PVPMainMenuComponent self)
		{
			Log.Info((string)("[PVPMainMenu] MainMenu component awake"));
		}
	}
}
