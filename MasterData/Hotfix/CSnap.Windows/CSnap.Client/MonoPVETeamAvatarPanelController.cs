namespace CSnap.Client;

public class MonoPVETeamAvatarPanelController : UIMonoBase
{
	public UIList listOneself;

	public UIList listFriend;

	public UIList listEnemy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listOneself = GetUIObjectByIndex<UIList>(0);
		listFriend = GetUIObjectByIndex<UIList>(1);
		listEnemy = GetUIObjectByIndex<UIList>(2);
	}
}
