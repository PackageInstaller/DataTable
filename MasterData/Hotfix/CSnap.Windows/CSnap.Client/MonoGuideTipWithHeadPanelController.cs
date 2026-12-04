using UnityEngine.UI;

namespace CSnap.Client;

public class MonoGuideTipWithHeadPanelController : UIMonoBase
{
	public UITextMeshPro txtName;

	public UITextMeshPro txtDes;

	public Image imgTx;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtName = GetUIObjectByIndex<UITextMeshPro>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
		imgTx = GetUIObjectByIndex<Image>(2);
	}
}
