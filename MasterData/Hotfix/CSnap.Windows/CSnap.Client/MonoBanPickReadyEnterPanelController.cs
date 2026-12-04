namespace CSnap.Client;

public class MonoBanPickReadyEnterPanelController : UIMonoBase
{
	public UIList_New listPlayerInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listPlayerInfo = GetUIObjectByIndex<UIList_New>(0);
	}
}
