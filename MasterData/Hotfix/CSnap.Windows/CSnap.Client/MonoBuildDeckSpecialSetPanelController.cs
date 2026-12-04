namespace CSnap.Client;

public class MonoBuildDeckSpecialSetPanelController : UIMonoBase
{
	public UIButton btnClose;

	public UIButton btnSetSlot1;

	public UIButton btnSetSlot2;

	public UIButton btnSetSlot3;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
		btnSetSlot1 = GetUIObjectByIndex<UIButton>(1);
		btnSetSlot2 = GetUIObjectByIndex<UIButton>(2);
		btnSetSlot3 = GetUIObjectByIndex<UIButton>(3);
	}
}
