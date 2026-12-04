namespace CSnap.Client;

public class MonoDialogueTextItem : UIMonoBase
{
	public UITextMeshPro txtName;

	public UITextMeshPro txtDes;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
