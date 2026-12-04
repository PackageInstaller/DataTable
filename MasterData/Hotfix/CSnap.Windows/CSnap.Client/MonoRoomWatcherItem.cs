namespace CSnap.Client;

public class MonoRoomWatcherItem : UIMonoBase
{
	public UserHeadItemView userHeadItemView;

	public override void RegisterUI()
	{
		base.RegisterUI();
		userHeadItemView = GetUIObjectByIndex<UserHeadItemView>(0);
	}
}
