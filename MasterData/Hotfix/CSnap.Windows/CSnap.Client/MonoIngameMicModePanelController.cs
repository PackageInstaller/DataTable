namespace CSnap.Client;

public class MonoIngameMicModePanelController : UIMonoBase
{
	public UIToggleEx toggleClose;

	public UIToggleEx toggleTeam;

	public UIToggleEx toggleAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleClose = GetUIObjectByIndex<UIToggleEx>(0);
		toggleTeam = GetUIObjectByIndex<UIToggleEx>(1);
		toggleAll = GetUIObjectByIndex<UIToggleEx>(2);
	}
}
