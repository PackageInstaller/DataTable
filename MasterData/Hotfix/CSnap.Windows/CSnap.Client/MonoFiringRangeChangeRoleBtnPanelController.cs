namespace CSnap.Client;

public class MonoFiringRangeChangeRoleBtnPanelController : UIMonoBase
{
	public UIButton btnOpen;

	public UITextMeshPro txtConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnOpen = GetUIObjectByIndex<UIButton>(0);
		txtConfirm = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
