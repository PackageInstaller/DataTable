namespace CSnap.Client;

public class MonoDirectionGuideMultiPanelController : UIMonoBase
{
	public UIList_New listItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listItem = GetUIObjectByIndex<UIList_New>(0);
	}
}
