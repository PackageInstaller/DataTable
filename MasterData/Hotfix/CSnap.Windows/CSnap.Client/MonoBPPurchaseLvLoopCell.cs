namespace CSnap.Client;

public class MonoBPPurchaseLvLoopCell : UIMonoBase
{
	public UITextMeshPro txtLvSel;

	public UITextMeshPro txtLvNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtLvSel = GetUIObjectByIndex<UITextMeshPro>(0);
		txtLvNum = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
