namespace CSnap.Client;

public class MonoPaySigninModelTitleItem : UIMonoBase
{
	public UITextMeshPro txtEndTime;

	public UIButton btnCheck;

	public UITextMeshPro txtRechargeHint;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEndTime = GetUIObjectByIndex<UITextMeshPro>(0);
		btnCheck = GetUIObjectByIndex<UIButton>(1);
		txtRechargeHint = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
