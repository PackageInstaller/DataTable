using UnityEngine;

namespace CSnap.Client;

public class MonoTotalRechargePanelController : UIMonoBase
{
	public Transform ActivityShowItem;

	public UITextMeshPro txtTitleShadow;

	public UITextMeshPro txtTitle;

	public UITextMeshPro txtTime;

	public UIButton btnHint;

	public UIScrollView scrollTaskList;

	public UIButton btnRecharge;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		ActivityShowItem = GetUIObjectByIndex<Transform>(0);
		txtTitleShadow = GetUIObjectByIndex<UITextMeshPro>(17);
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(18);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(19);
		btnHint = GetUIObjectByIndex<UIButton>(20);
		scrollTaskList = GetUIObjectByIndex<UIScrollView>(21);
		btnRecharge = GetUIObjectByIndex<UIButton>(22);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(23);
	}
}
