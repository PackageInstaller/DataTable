using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsFilterItem : UIMonoBase
{
	public GameObject goNml;

	public Image imgToggle;

	public UITextMeshPro txtType;

	public UITextMeshPro txtItemType;

	public GameObject goSel;

	public Image imgToggleSelect;

	public UITextMeshPro txtTypeSelect;

	public UITextMeshPro txtItemTypeSelect;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNml = GetUIObjectByIndex<Transform>(0).gameObject;
		imgToggle = GetUIObjectByIndex<Image>(1);
		txtType = GetUIObjectByIndex<UITextMeshPro>(2);
		txtItemType = GetUIObjectByIndex<UITextMeshPro>(3);
		goSel = GetUIObjectByIndex<Transform>(4).gameObject;
		imgToggleSelect = GetUIObjectByIndex<Image>(5);
		txtTypeSelect = GetUIObjectByIndex<UITextMeshPro>(6);
		txtItemTypeSelect = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
