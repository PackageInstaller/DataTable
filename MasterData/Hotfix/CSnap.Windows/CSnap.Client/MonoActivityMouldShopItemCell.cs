using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityMouldShopItemCell : UIMonoBase
{
	public RawImage rawimgSuperBg;

	public GameObject goBg;

	public Transform ComItem;

	public UITextMeshPro txtName;

	public GameObject goInventory;

	public UITextMeshPro txtInventory;

	public Transform transComStorePriceItem;

	public GameObject goDarkMask;

	public Image imgDarkMaskTag;

	public UITextMeshPro txtDarkMaskDesc;

	public GameObject goSoldOut;

	public UITextMeshPro txtSoldOut;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgSuperBg = GetUIObjectByIndex<RawImage>(0);
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		ComItem = GetUIObjectByIndex<Transform>(2);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#txt_Name");
		goInventory = GetUIObjectByIndex<Transform>(20).gameObject;
		txtInventory = GetUIObjectByIndex<UITextMeshPro>(21);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(22);
		goDarkMask = GetUIObjectByIndex<Transform>(29).gameObject;
		imgDarkMaskTag = GetUIObjectByIndex<Image>(30);
		txtDarkMaskDesc = GetUIObjectByIndex<UITextMeshPro>(31);
		goSoldOut = GetUIObjectByIndex<Transform>(32).gameObject;
		txtSoldOut = GetUIObjectByIndex<UITextMeshPro>(33);
	}
}
