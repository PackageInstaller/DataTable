using UnityEngine;

namespace CSnap.Client;

public class MonoUserCreditPanelController : UIMonoBase
{
	public UIButton btnRules;

	public UITextMeshPro txtEnter;

	public GameObject goCreditLow;

	public UITextMeshPro txtLowLevel;

	public UITextMeshPro txtCredit;

	public GameObject goCreditGood;

	public UITextMeshPro txtGoodLevel;

	public UITextMeshPro txtCreditInfo;

	public UIButton btnDetail;

	public UIButton btnTask;

	public UIList_New listRewardInfo;

	public override void RegisterUI()
	{
		base.RegisterUI();
		btnRules = GetUIObjectByIndex<UIButton>(0);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(1);
		goCreditLow = GetUIObjectByIndex<Transform>(2).gameObject;
		txtLowLevel = GetUIObjectByIndex<UITextMeshPro>(3);
		txtCredit = GetUIObjectByIndex<UITextMeshPro>(4);
		goCreditGood = GetUIObjectByIndex<Transform>(5).gameObject;
		txtGoodLevel = GetUIObjectByIndex<UITextMeshPro>(6);
		txtCreditInfo = GetUIObjectByIndex<UITextMeshPro>(7);
		btnDetail = GetUIObjectByIndex<UIButton>(8);
		btnTask = GetUIObjectByIndex<UIButton>(9);
		listRewardInfo = GetUIObjectByIndex<UIList_New>(10);
	}
}
