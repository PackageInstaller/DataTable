using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreNormalProductCell : UIMonoBase
{
	public RawImage rawimgQualityBg;

	public Animation aniGolden;

	public Image imgIcon;

	public UITextMeshPro txtName;

	public GameObject goInventory;

	public UITextMeshPro txtInventory;

	public Transform transComStorePriceItem;

	public GameObject goProductDiscountState;

	public UITextMeshPro txtDiscount;

	public GameObject goExpireTime;

	public Image imgExpireTag;

	public UITextMeshPro txtExpireTime;

	public GameObject goNewState;

	public GameObject goNew;

	public GameObject goDarkMask;

	public Image imgDarkMaskTag;

	public UITextMeshPro txtDarkMaskDesc;

	public GameObject goSoldOut;

	public UITextMeshPro txtSoldOut;

	public GameObject goConversion;

	public Image imgConversionIcon;

	public UITextMeshPro txtConversionNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQualityBg = GetUIObjectByIndex<RawImage>(0);
		aniGolden = GetUIObjectByIndex<Animation>(1);
		imgIcon = GetUIObjectByIndex<Image>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(3);
		goInventory = GetUIObjectByIndex<Transform>(4).gameObject;
		txtInventory = GetUIObjectByIndex<UITextMeshPro>(5);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(6);
		goProductDiscountState = GetUIObjectByIndex<Transform>(13).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(14);
		goExpireTime = GetUIObjectByIndex<Transform>(15).gameObject;
		imgExpireTag = GetUIObjectByIndex<Image>(16);
		txtExpireTime = GetUIObjectByIndex<UITextMeshPro>(17);
		goNewState = GetUIObjectByIndex<Transform>(18).gameObject;
		goNew = GetUIObjectByIndex<Transform>(19).gameObject;
		goDarkMask = GetUIObjectByIndex<Transform>(20).gameObject;
		imgDarkMaskTag = GetUIObjectByIndex<Image>(21);
		txtDarkMaskDesc = GetUIObjectByIndex<UITextMeshPro>(22);
		goSoldOut = GetUIObjectByIndex<Transform>(23).gameObject;
		txtSoldOut = GetUIObjectByIndex<UITextMeshPro>(24);
		goConversion = GetUIObjectByIndex<Transform>(25).gameObject;
		imgConversionIcon = GetUIObjectByIndex<Image>(26);
		txtConversionNum = GetUIObjectByIndex<UITextMeshPro>(27);
	}
}
