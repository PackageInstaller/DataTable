namespace CSnap.Client;

public class MonoItemDetailsSourceItem : UIMonoBase
{
	public UIList_New listSource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listSource = GetUIObjectByIndex<UIList_New>(0);
	}
}
