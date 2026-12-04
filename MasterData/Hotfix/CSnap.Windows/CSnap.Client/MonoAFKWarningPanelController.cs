namespace CSnap.Client;

public class MonoAFKWarningPanelController : UIMonoBase
{
	public UIButton btnTap;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnTap = GetUIObjectByIndex<UIButton>(0);
	}
}
