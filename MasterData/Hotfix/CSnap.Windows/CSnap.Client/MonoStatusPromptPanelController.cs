namespace CSnap.Client;

public class MonoStatusPromptPanelController : UIMonoBase
{
	public UIList listStatusPrompt;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listStatusPrompt = GetUIObjectByIndex<UIList>(0);
	}
}
