namespace CSnap.Client;

public class MonoSkinSkipAnimPanelController : UIMonoBase
{
	public UIButton btnClick;

	public UIToggleEx toggleAnim;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnClick = GetUIObjectByIndex<UIButton>(0);
		toggleAnim = GetUIObjectByIndex<UIToggleEx>(1);
	}
}
