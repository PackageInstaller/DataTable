using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewBDCardIconItem_Buff : UIMonoBase
{
	public Image imgIcon;

	public Image imgDisable;

	public UITextMeshPro txtCd;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		imgDisable = GetUIObjectByIndex<Image>(1);
		txtCd = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
