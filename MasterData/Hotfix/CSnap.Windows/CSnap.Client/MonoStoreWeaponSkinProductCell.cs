using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreWeaponSkinProductCell : UIMonoBase
{
	public RawImage rawimgQuality;

	public Animation aniGolden;

	public RawImage rawImgSkinIcon;

	public UITextMeshPro txtSkinName;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goExpireTime;

	public Image imgExpireTag;

	public UITextMeshPro txtExpireTime;

	public Image imgSlc;

	public GameObject goNew;

	public Transform transComStorePriceItem;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQuality = GetUIObjectByIndex<RawImage>(0);
		aniGolden = GetUIObjectByIndex<Animation>(1);
		rawImgSkinIcon = GetUIObjectByIndex<RawImage>(2);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(3);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(4).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(5);
		goExpireTime = GetUIObjectByIndex<Transform>(6).gameObject;
		imgExpireTag = GetUIObjectByIndex<Image>(7);
		txtExpireTime = GetUIObjectByIndex<UITextMeshPro>(8);
		imgSlc = GetUIObjectByIndex<Image>(9);
		goNew = GetUIObjectByIndex<Transform>(10).gameObject;
		transComStorePriceItem = GetUIObjectByIndex<Transform>(11);
	}
}
