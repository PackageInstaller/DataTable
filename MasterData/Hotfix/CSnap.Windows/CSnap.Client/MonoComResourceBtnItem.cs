using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComResourceBtnItem : UIMonoBase
{
	public Image imgItemIcon;

	public UITextMeshPro txtNum;

	public UIButton btnAdd;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgItemIcon = GetUIObjectByIndex<Image>(0);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(1);
		btnAdd = GetUIObjectByIndex<UIButton>(2);
	}
}
