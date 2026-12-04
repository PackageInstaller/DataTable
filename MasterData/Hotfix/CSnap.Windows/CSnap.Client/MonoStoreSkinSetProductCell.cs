using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreSkinSetProductCell : UIMonoBase
{
	public RawImage rawimgQuality;

	public Animation aniGolden;

	public RawImage rawImgSkinIcon;

	public Transform transComStorePriceItem;

	public UITextMeshPro txtSkinName;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public GameObject goExpireTime;

	public Image imgExpireTag;

	public UITextMeshPro txtExpireTime;

	public Image imgSlc;

	public GameObject goNew;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgQuality = GetUIObjectByIndex<RawImage>(0);
		aniGolden = GetUIObjectByIndex<Animation>(1);
		rawImgSkinIcon = GetUIObjectByIndex<RawImage>(2);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(3);
		txtSkinName = GetUIObjectByIndex<UITextMeshPro>(10);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(11).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(12);
		goExpireTime = GetUIObjectByIndex<Transform>(13).gameObject;
		imgExpireTag = GetUIObjectByIndex<Image>(14);
		txtExpireTime = GetUIObjectByIndex<UITextMeshPro>(15);
		imgSlc = GetUIObjectByIndex<Image>(16);
		goNew = GetUIObjectByIndex<Transform>(17).gameObject;
	}
}
