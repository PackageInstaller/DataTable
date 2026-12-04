using UnityEngine;

namespace CSnap.Client;

public class MonoPaySigninModelRewardtem : UIMonoBase
{
	public GameObject goGetHint;

	public UIList_New listRewardCont;

	public Transform transRewardSeven;

	public GameObject goActivate;

	public UIButton btnActivate;

	public UITextMeshPro txtActivate;

	public UITextMeshPro txtRebate;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goGetHint = GetUIObjectByIndex<Transform>(0).gameObject;
		listRewardCont = GetUIObjectByIndex<UIList_New>(1);
		transRewardSeven = GetUIObjectByIndex<Transform>(10);
		goActivate = GetUIObjectByIndex<Transform>(13).gameObject;
		btnActivate = GetUIObjectByIndex<UIButton>(14);
		txtActivate = GetUIObjectByIndex<UITextMeshPro>(15);
		txtRebate = GetUIObjectByIndex<UITextMeshPro>(16);
	}
}
