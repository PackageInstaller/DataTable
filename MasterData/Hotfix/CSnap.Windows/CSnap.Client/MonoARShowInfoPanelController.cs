using UnityEngine.UI;

namespace CSnap.Client;

public class MonoARShowInfoPanelController : UIMonoBase
{
	public Image imgTx;

	public UITextMeshPro txtDes;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgTx = GetUIObjectByIndex<Image>(0);
		txtDes = GetUIObjectByIndex<UITextMeshPro>(1);
	}
}
