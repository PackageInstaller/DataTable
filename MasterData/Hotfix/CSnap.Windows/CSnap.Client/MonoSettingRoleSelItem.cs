using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSettingRoleSelItem : UIMonoBase
{
	public Transform imgRole;

	public Image imgIcon;

	public UIToggleEx toggleSel;

	public GameObject goSel;

	public Image imgUse;

	public UITextMeshPro txtName;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgRole = GetUIObjectByIndex<Transform>(0);
		imgIcon = GetUIObjectByIndex<Image>(1);
		toggleSel = GetUIObjectByIndex<UIToggleEx>(2);
		goSel = GetUIObjectByIndex<Transform>(3).gameObject;
		imgUse = GetUIObjectByIndex<Image>(4);
		txtName = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
