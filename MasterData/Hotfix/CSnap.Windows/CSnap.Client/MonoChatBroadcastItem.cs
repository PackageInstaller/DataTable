namespace CSnap.Client;

public class MonoChatBroadcastItem : UIMonoBase
{
	public UIButton btnText;

	public UITextMeshPro txtDes;

	public UIButton btnGo;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnText = GetUIObjectByIndex<UIButton>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
		btnGo = GetUIObjectByIndex<UIButton>(2);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
