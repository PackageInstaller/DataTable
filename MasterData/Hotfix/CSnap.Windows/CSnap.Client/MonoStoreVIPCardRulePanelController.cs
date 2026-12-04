using UnityEngine;

namespace CSnap.Client;

public class MonoStoreVIPCardRulePanelController : UIMonoBase
{
	public Transform Root;

	public Transform SimpleReturnBgBtnItem;

	public UITextMeshPro txtTitle;

	public Transform ComReturnBtnItem;

	public Transform transWeek;

	public Transform transMoon;

	public Transform transScrollDesc;

	public UITextMeshPro txtDesc;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		SimpleReturnBgBtnItem = GetUIObjectByIndex<Transform>(1);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(2);
		ComReturnBtnItem = GetUIObjectByIndex<Transform>(3);
		transWeek = GetUIObjectByIndex<Transform>(4);
		transMoon = GetUIObjectByIndex<Transform>(11);
		transScrollDesc = GetUIObjectByIndex<Transform>(12);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(13);
	}
}
