using UnityEngine;

namespace CSnap.Client;

public class MonoRoleSkinGetOptionalPanelController : UIMonoBase
{
	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UITextMeshPro txtDesc;

	public UITextMeshPro txtTransDiamond;

	public UISelectScrollView scrollItem;

	public GameObject goBtn;

	public UIButton btnSkinPreview;

	public UITextMeshPro txtEnter;

	public UIButton btnUse;

	public UITextMeshPro txtUse;

	public override void RegisterUI()
	{
		base.RegisterUI();
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(0);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(2);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(3);
		txtTransDiamond = GetUIObjectByIndex<UITextMeshPro>(4);
		scrollItem = GetUIObjectByIndex<UISelectScrollView>(5);
		goBtn = GetUIObjectByIndex<Transform>(16).gameObject;
		btnSkinPreview = GetUIObjectByIndex<UIButton>(17);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(18);
		btnUse = GetUIObjectByIndex<UIButton>(19);
		txtUse = GetUIObjectByIndex<UITextMeshPro>(20);
	}
}
