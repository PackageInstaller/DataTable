namespace CSnap.Client;

public class MonoDialogueTextPanelController : UIMonoBase
{
	public UITextMeshPro txtDialogue;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtDialogue = GetUIObjectByIndex<UITextMeshPro>(0);
	}
}
