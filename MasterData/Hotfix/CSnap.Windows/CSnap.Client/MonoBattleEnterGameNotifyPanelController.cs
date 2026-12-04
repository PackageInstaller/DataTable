namespace CSnap.Client;

public class MonoBattleEnterGameNotifyPanelController : UIMonoBase
{
	public UIList_New listTips;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listTips = GetUIObjectByIndex<UIList_New>(0);
	}
}
