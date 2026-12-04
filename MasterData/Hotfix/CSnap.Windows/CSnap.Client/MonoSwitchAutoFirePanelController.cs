using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSwitchAutoFirePanelController : UIMonoBase
{
	public Button btnSwitchAutoFire;

	public Image imgIcon;

	public Image imgChange;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnSwitchAutoFire = GetUIObjectByIndex<Button>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		imgChange = GetUIObjectByIndex<Image>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
