using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDRoleCardItem : UIMonoBase
{
	public Transform Root;

	public UIList_New listTag;

	public Transform FxQuality;

	public Image imgQuality2;

	public Image imgQuality;

	public Image imgQualityDec;

	public Image imgIcon;

	public Image imgQuality3;

	public UITextMeshPro txtName;

	public GameObject goStateBuy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		listTag = GetUIObjectByIndex<UIList_New>(1);
		FxQuality = GetUIObjectByIndex<Transform>(8);
		imgQuality2 = GetUIObjectByIndex<Image>(9);
		imgQuality = GetUIObjectByIndex<Image>(10);
		imgQualityDec = GetUIObjectByIndex<Image>(11);
		imgIcon = GetUIObjectByIndex<Image>(12);
		imgQuality3 = GetUIObjectByIndex<Image>(13);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#Root/Img_Bg1/#txt_Name");
		goStateBuy = GetUIObjectByIndex<Transform>(14).gameObject;
	}
}
