namespace CSnap.Client;

public class MonoBattleResultFivePlayerInfoPanelController : UIMonoBase
{
	public UIList_New listRole;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listRole = GetUIObjectByIndex<UIList_New>(0);
	}
}
