using UnityEngine;

namespace CSnap.Client;

public class MonoRoleWeaponTypeInfoPanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UISelectScrollView scrollLeft;

	public UITextMeshPro txtWeaponName;

	public UITextMeshPro txtWeaponType;

	public UITextMeshPro txtWeaponInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		scrollLeft = GetUIObjectByIndex<UISelectScrollView>(4);
		txtWeaponName = GetUIObjectByIndex<UITextMeshPro>(7);
		txtWeaponType = GetUIObjectByIndex<UITextMeshPro>(8);
		txtWeaponInfo = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
