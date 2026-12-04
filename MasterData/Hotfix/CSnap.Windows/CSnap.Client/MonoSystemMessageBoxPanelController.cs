using UnityEngine;

namespace CSnap.Client;

public class MonoSystemMessageBoxPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public Transform contentLayoutGroup;

	public UITextMeshPro txtContent;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnCommon;

	public UIButton btnConfirm;

	public UITextMeshPro txtConfirm;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		contentLayoutGroup = GetUIObjectByIndex<Transform>(3);
		txtContent = GetUIObjectByIndex<UITextMeshPro>(4);
		btnCancel = GetUIObjectByIndex<UIButton>(5);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(6);
		btnCommon = GetUIObjectByIndex<UIButton>(7);
		btnConfirm = GetUIObjectByIndex<UIButton>(8);
		txtConfirm = GetUIObjectByIndex<UITextMeshPro>(9);
	}
}
