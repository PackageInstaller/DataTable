namespace VGame.Function
{
	[FriendOf(typeof(LocalStorageComponent))]
	public class LocalStorageComponentAwakeSystem : AwakeSystem<LocalStorageComponent>
	{
		protected override void Awake(LocalStorageComponent self)
		{
			self.GlobalPrefsCache = new Dictionary<string, LocalStorageUnit>();
			self.AccountPrefsCache = new Dictionary<string, LocalStorageUnit>();
			Application.quitting -= (System.Action)(new System.Action(LocalStorageComponentSystem.OnQuitting));
			Application.quitting += (System.Action)(new System.Action(LocalStorageComponentSystem.OnQuitting));
			Application.focusChanged -= (Action<bool>)(new Action<bool>(LocalStorageComponentSystem.OnFocusChanged));
			Application.focusChanged += (Action<bool>)(new Action<bool>(LocalStorageComponentSystem.OnFocusChanged));
		}
	}
}
