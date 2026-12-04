using UnityEngine;

namespace CSnap.Client;

public class MonoPaySignInPanelController : UIMonoBase
{
	public UITextMeshPro txtEndTime;

	public UIButton btnCheck;

	public UITextMeshPro txtRechargeHint;

	public GameObject goGetHint;

	public UIList_New listRewardCont;

	public Transform transRewardSeven;

	public GameObject goActivate;

	public UIButton btnActivate;

	public UITextMeshPro txtActivate;

	public UITextMeshPro txtRebate;

	public PaySignInRewardSevenItem sevenItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEndTime = GetUIObjectByIndex<UITextMeshPro>(0);
		btnCheck = GetUIObjectByIndex<UIButton>(1);
		txtRechargeHint = GetUIObjectByIndex<UITextMeshPro>(2);
		goGetHint = GetUIObjectByIndex<Transform>(3).gameObject;
		listRewardCont = GetUIObjectByIndex<UIList_New>(4);
		transRewardSeven = GetUIObjectByIndex<Transform>(13);
		goActivate = GetUIObjectByIndex<Transform>(14).gameObject;
		btnActivate = GetUIObjectByIndex<UIButton>(15);
		txtActivate = GetUIObjectByIndex<UITextMeshPro>(16);
		txtRebate = GetUIObjectByIndex<UITextMeshPro>(17);
	}
}
