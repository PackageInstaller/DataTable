using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleTypeToggleItem : UIMonoBase
{
	public GameObject goNml;

	public Image imgNormalIcon;

	public UITextMeshPro txtNormalAll;

	public GameObject goSel;

	public Image imgSelectedIcon;

	public UITextMeshPro txtSelectedAll;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNml = GetUIObjectByIndex<Transform>(0).gameObject;
		imgNormalIcon = GetUIObjectByIndex<Image>(1);
		txtNormalAll = GetUIObjectByIndex<UITextMeshPro>(2);
		goSel = GetUIObjectByIndex<Transform>(3).gameObject;
		imgSelectedIcon = GetUIObjectByIndex<Image>(4);
		txtSelectedAll = GetUIObjectByIndex<UITextMeshPro>(5);
	}
}
