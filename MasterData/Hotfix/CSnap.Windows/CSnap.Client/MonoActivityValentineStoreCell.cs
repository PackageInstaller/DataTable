using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityValentineStoreCell : UIMonoBase
{
	public GameObject goDarkBg;

	public GameObject goBg;

	public UIList_New listItemList;

	public GameObject goLock;

	public Image imgLockCurrency;

	public UITextMeshPro txtLockCurrencyNum;

	public GameObject goNormal;

	public UIButton btnBuy;

	public Image imgCurrency;

	public UITextMeshPro txtCurrencyNum;

	public GameObject goSoldOut;

	public UITextMeshPro txtEnter;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goDarkBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		listItemList = GetUIObjectByIndex<UIList_New>(2);
		goLock = UIMonoBase.FindUIObjectPath<Transform>(transform, "Root/grp_State/#go_Lock").gameObject;
		imgLockCurrency = GetUIObjectByIndex<Image>(21);
		txtLockCurrencyNum = GetUIObjectByIndex<UITextMeshPro>(22);
		goNormal = GetUIObjectByIndex<Transform>(23).gameObject;
		btnBuy = GetUIObjectByIndex<UIButton>(24);
		imgCurrency = GetUIObjectByIndex<Image>(25);
		txtCurrencyNum = GetUIObjectByIndex<UITextMeshPro>(26);
		goSoldOut = GetUIObjectByIndex<Transform>(27).gameObject;
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(28);
	}
}
