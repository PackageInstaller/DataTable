using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSwitchAutoAimAimAssistPanelController : UIMonoBase
{
	public Button btnSwitchAutoAimAimAssist;

	public Image imgIcon;

	public Image imgChange;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnSwitchAutoAimAimAssist = GetUIObjectByIndex<Button>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		imgChange = GetUIObjectByIndex<Image>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
