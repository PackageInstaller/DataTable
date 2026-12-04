namespace CSnap.Client;

public class MonoBuildDeckRoot : UIMonoBase
{
	public UIList_New listSpBD;

	public UIList_New listNormalBD;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listSpBD = GetUIObjectByIndex<UIList_New>(0);
		listNormalBD = GetUIObjectByIndex<UIList_New>(13);
	}
}
