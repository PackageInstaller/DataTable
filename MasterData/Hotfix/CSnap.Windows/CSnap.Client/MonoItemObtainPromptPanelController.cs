namespace CSnap.Client;

public class MonoItemObtainPromptPanelController : UIMonoBase
{
	public UIList listPrompt;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listPrompt = GetUIObjectByIndex<UIList>(0);
	}
}
