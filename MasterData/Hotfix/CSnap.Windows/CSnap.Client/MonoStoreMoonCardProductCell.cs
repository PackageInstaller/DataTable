using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreMoonCardProductCell : UIMonoBase
{
	public UITextMeshPro txtTitle;

	public UITextMeshPro txtSubtitle;

	public UIButton btnHint;

	public UITextMeshPro txtDesc;

	public Image imgRewardIcon;

	public UITextMeshPro txtRewardNum;

	public Image imgRewardIcon02;

	public UITextMeshPro txtRewardNum02;

	public Transform transVIPCardProductRewrad1;

	public Image imgIcon;

	public UITextMeshPro txtNum;

	public Transform transVIPCardProductRewrad2;

	public Image imgIcon1;

	public UITextMeshPro txtNum1;

	public Image imgIcon2;

	public UITextMeshPro txtNum2;

	public GameObject goPrivilege;

	public UIButton btnPrivilegeHint;

	public UITextMeshPro txtPrivilegeTitle;

	public UIList_New listPrivilegeList;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public UIToggleEx toggleSubscribe;

	public UITextMeshPro txtFirstSubscribeTip;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtTitle = GetUIObjectByIndex<UITextMeshPro>(0);
		txtSubtitle = GetUIObjectByIndex<UITextMeshPro>(1);
		btnHint = GetUIObjectByIndex<UIButton>(2);
		txtDesc = GetUIObjectByIndex<UITextMeshPro>(3);
		imgRewardIcon = GetUIObjectByIndex<Image>(4);
		txtRewardNum = GetUIObjectByIndex<UITextMeshPro>(5);
		imgRewardIcon02 = GetUIObjectByIndex<Image>(6);
		txtRewardNum02 = GetUIObjectByIndex<UITextMeshPro>(7);
		transVIPCardProductRewrad1 = GetUIObjectByIndex<Transform>(8);
		imgIcon = GetUIObjectByIndex<Image>(9);
		txtNum = GetUIObjectByIndex<UITextMeshPro>(10);
		transVIPCardProductRewrad2 = GetUIObjectByIndex<Transform>(11);
		imgIcon1 = GetUIObjectByIndex<Image>(12);
		txtNum1 = GetUIObjectByIndex<UITextMeshPro>(13);
		imgIcon2 = GetUIObjectByIndex<Image>(14);
		txtNum2 = GetUIObjectByIndex<UITextMeshPro>(15);
		goPrivilege = GetUIObjectByIndex<Transform>(16).gameObject;
		btnPrivilegeHint = GetUIObjectByIndex<UIButton>(17);
		txtPrivilegeTitle = GetUIObjectByIndex<UITextMeshPro>(18);
		listPrivilegeList = GetUIObjectByIndex<UIList_New>(19);
		btnBuy = GetUIObjectByIndex<UIButton>(20);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(21);
		toggleSubscribe = GetUIObjectByIndex<UIToggleEx>(22);
		txtFirstSubscribeTip = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#toggle_Subscribe/StoreVIPCardFirstSubscribeTipItem/#txt_FirstSubscribeTip");
	}
}
