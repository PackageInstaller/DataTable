using UnityEngine;

namespace CSnap.Client;

public class MonoTotalRechargeTaskItem : UIMonoBase
{
	public GameObject goNormal;

	public UITextMeshPro txtTitle;

	public GameObject goReceived;

	public UITextMeshPro txtTitleReceived;

	public UIScrollView scrollItem;

	public UITextMeshPro txtProgress;

	public UIButton btnReceive;

	public UITextMeshPro txtClaim;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goNormal = GetUIObjectByIndex<Transform>(0).gameObject;
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(1);
		goReceived = GetUIObjectByIndex<Transform>(2).gameObject;
		txtTitleReceived = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollItem = GetUIObjectByIndex<UIScrollView>(4);
		txtProgress = GetUIObjectByIndex<UITextMeshPro>(5);
		btnReceive = GetUIObjectByIndex<UIButton>(6);
		txtClaim = GetUIObjectByIndex<UITextMeshPro>(7);
	}
}
