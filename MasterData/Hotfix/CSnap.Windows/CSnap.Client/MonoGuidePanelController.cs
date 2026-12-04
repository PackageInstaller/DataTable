namespace CSnap.Client;

public class MonoGuidePanelController : UIMonoBase
{
	public ComTitleBar ComTitleBar;

	public UIButton btnClose;

	public UIList_New listGuideTrainingDescItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ComTitleBar = GetUIObjectByIndex<ComTitleBar>(0);
		btnClose = GetUIObjectByIndex<UIButton>(11);
		listGuideTrainingDescItem = GetUIObjectByIndex<UIList_New>(12);
	}
}
