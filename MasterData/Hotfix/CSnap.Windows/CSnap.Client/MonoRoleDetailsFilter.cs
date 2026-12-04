using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoRoleDetailsFilter : UIMonoBase
{
	public UIButton btnType;

	public Image imgArrowType;

	public Image imgUpType;

	public Transform transFilter;

	public UITextMeshPro txtFilterName;

	public UIList listFilter;

	public UIButton btnFilterClear;

	public UITextMeshPro txtEnter;

	public UIButton btnFilterConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnType = GetUIObjectByIndex<UIButton>(0);
		imgArrowType = GetUIObjectByIndex<Image>(1);
		imgUpType = GetUIObjectByIndex<Image>(2);
		transFilter = GetUIObjectByIndex<Transform>(3);
		txtFilterName = GetUIObjectByIndex<UITextMeshPro>(4);
		listFilter = GetUIObjectByIndex<UIList>(5);
		btnFilterClear = GetUIObjectByIndex<UIButton>(6);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(7);
		btnFilterConfirm = GetUIObjectByIndex<UIButton>(8);
	}
}
