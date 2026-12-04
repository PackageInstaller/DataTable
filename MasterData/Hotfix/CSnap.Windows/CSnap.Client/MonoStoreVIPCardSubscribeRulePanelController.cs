using UnityEngine;

namespace CSnap.Client;

public class MonoStoreVIPCardSubscribeRulePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public UIButton btnConfirm;

	public UITextMeshPro txtEnter;

	public UITextMeshPro txtFirstSubscribeTip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		btnConfirm = GetUIObjectByIndex<UIButton>(4);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(5);
		txtFirstSubscribeTip = GetUIObjectByIndex<UITextMeshPro>(6);
	}
}
