using UnityEngine;

namespace CSnap.Client;

public class MonoSettingRoleSelPopPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UISelectScrollView scrollRoleTypeList;

	public GameObject goEmpty;

	public GameObject goRoleInfo;

	public UIScrollView scrollRoleList;

	public GameObject goBtn;

	public UIButton btnUse;

	public UITextMeshPro txtEnter;

	public UIButton btnDisUse;

	public UIButton btnReset;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(2);
		scrollRoleTypeList = GetUIObjectByIndex<UISelectScrollView>(3);
		goEmpty = GetUIObjectByIndex<Transform>(4).gameObject;
		goRoleInfo = GetUIObjectByIndex<Transform>(5).gameObject;
		scrollRoleList = GetUIObjectByIndex<UIScrollView>(6);
		goBtn = GetUIObjectByIndex<Transform>(7).gameObject;
		btnUse = GetUIObjectByIndex<UIButton>(8);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(9);
		btnDisUse = GetUIObjectByIndex<UIButton>(10);
		btnReset = GetUIObjectByIndex<UIButton>(11);
	}
}
