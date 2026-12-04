namespace CSnap.Client;

public class MonoIngameSpeakerModePanelController : UIMonoBase
{
	public UIToggleEx toggleClose;

	public UIToggleEx toggleTeam;

	public UIToggleEx toggleAll;

	public UIList_New listTeammateVolume;

	public override void RegisterUI()
	{
		base.RegisterUI();
		toggleClose = GetUIObjectByIndex<UIToggleEx>(0);
		toggleTeam = GetUIObjectByIndex<UIToggleEx>(1);
		toggleAll = GetUIObjectByIndex<UIToggleEx>(2);
		listTeammateVolume = GetUIObjectByIndex<UIList_New>(3);
	}
}
