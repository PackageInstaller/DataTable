namespace CSnap.Client;

public class MonoBDCompSuitPlanCellItem : UIMonoBase
{
	public UITextMeshPro txtNum;

	public UITextMeshPro txtNormal;

	public UITextMeshPro txtOnNum;

	public UITextMeshPro txtOn;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtNum = GetUIObjectByIndex<UITextMeshPro>(0);
		txtNormal = GetUIObjectByIndex<UITextMeshPro>(1);
		txtOnNum = GetUIObjectByIndex<UITextMeshPro>(2);
		txtOn = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
