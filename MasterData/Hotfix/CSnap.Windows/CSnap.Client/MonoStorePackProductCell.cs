using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStorePackProductCell : UIMonoBase
{
	public RawImage rawimgQualityBg;

	public Animation aniGolden;

	public RawImage rawimgIcon;

	public UITextMeshPro txtName;

	public GameObject goInventory;

	public UITextMeshPro txtInventory;

	public UIButton btnPrice;

	public Transform transComStorePriceItem;

	public GameObject goLimitedEdition;

	public UITextMeshPro txtLimitedEditionDesc;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goExpireTime;

	public Image imgExpireTag;

	public UITextMeshPro txtExpireTime;

	public GameObject goNew;

	public GameObject goDarkMask;

	public Image imgDarkMaskTag;

	public UITextMeshPro txtDarkMaskDesc;

	public GameObject goSoldOut;

	public UITextMeshPro txtSoldOut;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQualityBg = GetUIObjectByIndex<RawImage>(0);
		aniGolden = GetUIObjectByIndex<Animation>(1);
		rawimgIcon = GetUIObjectByIndex<RawImage>(2);
		txtName = GetUIObjectByIndex<UITextMeshPro>(3);
		goInventory = GetUIObjectByIndex<Transform>(4).gameObject;
		txtInventory = GetUIObjectByIndex<UITextMeshPro>(5);
		btnPrice = GetUIObjectByIndex<UIButton>(6);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(7);
		goLimitedEdition = GetUIObjectByIndex<Transform>(14).gameObject;
		txtLimitedEditionDesc = GetUIObjectByIndex<UITextMeshPro>(15);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(16).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(17);
		goExpireTime = GetUIObjectByIndex<Transform>(18).gameObject;
		imgExpireTag = GetUIObjectByIndex<Image>(19);
		txtExpireTime = GetUIObjectByIndex<UITextMeshPro>(20);
		goNew = GetUIObjectByIndex<Transform>(21).gameObject;
		goDarkMask = GetUIObjectByIndex<Transform>(22).gameObject;
		imgDarkMaskTag = GetUIObjectByIndex<Image>(23);
		txtDarkMaskDesc = GetUIObjectByIndex<UITextMeshPro>(24);
		goSoldOut = GetUIObjectByIndex<Transform>(25).gameObject;
		txtSoldOut = GetUIObjectByIndex<UITextMeshPro>(26);
	}
}
