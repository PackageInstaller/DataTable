namespace CSnap.Client;

public class MonoChangeAudioModePanelController : UIMonoBase
{
	public UIToggleEx toggleTeam;

	public UIToggleEx toggleClose;

	public UIToggleEx toggleAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleTeam = GetUIObjectByIndex<UIToggleEx>(0);
		toggleClose = GetUIObjectByIndex<UIToggleEx>(1);
		toggleAll = GetUIObjectByIndex<UIToggleEx>(2);
	}
}
