namespace CSnap.Client;

public class MonoMotionSplitPanelController : UIMonoBase
{
	public UIButton btnClose;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClose = GetUIObjectByIndex<UIButton>(0);
	}
}
