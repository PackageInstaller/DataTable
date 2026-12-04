using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreStairsPackProductCell : UIMonoBase
{
	public Image imgBg;

	public Image imgQuality;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public UITextMeshPro txtInventory;

	public Transform transComStorePriceItem;

	public GameObject goLock;

	public Image imgDiscount;

	public UITextMeshPro txtDiscount;

	public GameObject goDiscountShow;

	public UITextMeshPro txtDiscountShow;

	public GameObject goRefreshTime;

	public UITextMeshPro txtRefreshTime;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgBg = GetUIObjectByIndex<Image>(0);
		imgQuality = GetUIObjectByIndex<Image>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(3);
		txtInventory = GetUIObjectByIndex<UITextMeshPro>(4);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(5);
		goLock = GetUIObjectByIndex<Transform>(12).gameObject;
		imgDiscount = GetUIObjectByIndex<Image>(13);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(14);
		goDiscountShow = GetUIObjectByIndex<Transform>(15).gameObject;
		txtDiscountShow = GetUIObjectByIndex<UITextMeshPro>(16);
		goRefreshTime = GetUIObjectByIndex<Transform>(17).gameObject;
		txtRefreshTime = GetUIObjectByIndex<UITextMeshPro>(18);
		goNew = GetUIObjectByIndex<Transform>(19).gameObject;
	}
}
