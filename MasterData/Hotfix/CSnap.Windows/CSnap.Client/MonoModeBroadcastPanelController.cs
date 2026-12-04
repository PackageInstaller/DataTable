namespace CSnap.Client;

public class MonoModeBroadcastPanelController : UIMonoBase
{
	public UIButton btnMask;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnMask = GetUIObjectByIndex<UIButton>(30);
	}
}
