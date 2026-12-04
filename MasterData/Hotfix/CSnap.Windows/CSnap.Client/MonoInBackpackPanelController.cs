using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoInBackpackPanelController : UIMonoBase
{
	public Transform contentLayout;

	public Button btnBackpack;

	public UITextMeshPro txtExpendNum;

	public Image imgExpend;

	public Button btnBackpackGray;

	public override void RegisterUI()
	{
		base.RegisterUI();
		contentLayout = GetUIObjectByIndex<Transform>(0);
		btnBackpack = GetUIObjectByIndex<Button>(1);
		txtExpendNum = GetUIObjectByIndex<UITextMeshPro>(2);
		imgExpend = GetUIObjectByIndex<Image>(3);
		btnBackpackGray = GetUIObjectByIndex<Button>(4);
	}
}
