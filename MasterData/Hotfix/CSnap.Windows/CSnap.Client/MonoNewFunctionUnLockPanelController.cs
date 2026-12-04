using UnityEngine.UI;

namespace CSnap.Client;

public class MonoNewFunctionUnLockPanelController : UIMonoBase
{
	public Image imgIcon;

	public UIButton btnCloseUI;

	public UITextMeshPro txtFunctionName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgIcon = GetUIObjectByIndex<Image>(0);
		btnCloseUI = GetUIObjectByIndex<UIButton>(1);
		txtFunctionName = GetUIObjectByIndex<UITextMeshPro>(2);
	}
}
