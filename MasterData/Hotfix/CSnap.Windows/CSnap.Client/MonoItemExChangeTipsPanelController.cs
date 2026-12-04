using UnityEngine;

namespace CSnap.Client;

public class MonoItemExChangeTipsPanelController : UIMonoBase
{
	public Transform Root;

	public UIButton btnBg;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtDesc;

	public UIButton btnCancel;

	public UITextMeshPro txtEnter;

	public UIButton btnConfirm;

	public Transform transResource;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		btnBg = GetUIObjectByIndex<UIButton>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(3);
		btnCancel = GetUIObjectByIndex<UIButton>(4);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(5);
		btnConfirm = GetUIObjectByIndex<UIButton>(6);
		transResource = GetUIObjectByIndex<Transform>(7);
	}
}
