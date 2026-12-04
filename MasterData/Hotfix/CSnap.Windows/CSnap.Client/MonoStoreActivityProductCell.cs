using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoStoreActivityProductCell : UIMonoBase
{
	public GameObject goSuperBg;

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
		goSuperBg = GetUIObjectByIndex<Transform>(0).gameObject;
		goBg = GetUIObjectByIndex<Transform>(1).gameObject;
		ComItem = GetUIObjectByIndex<Transform>(2);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "Root/#txt_Name");
		goInventory = GetUIObjectByIndex<Transform>(18).gameObject;
		txtInventory = GetUIObjectByIndex<UITextMeshPro>(19);
		transComStorePriceItem = GetUIObjectByIndex<Transform>(20);
		goDarkMask = GetUIObjectByIndex<Transform>(27).gameObject;
		imgDarkMaskTag = GetUIObjectByIndex<Image>(28);
		txtDarkMaskDesc = GetUIObjectByIndex<UITextMeshPro>(29);
		goSoldOut = GetUIObjectByIndex<Transform>(30).gameObject;
		txtSoldOut = GetUIObjectByIndex<UITextMeshPro>(31);
	}
}
