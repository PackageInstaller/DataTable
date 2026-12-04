using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoBDNormalCardItem : UIMonoBase
{
	public Transform Root;

	public Image imgQualityBg;

	public Transform FxQualityTempHide;

	public Image imgQualityDec;

	public Image imgIconBg;

	public Image imgIcon;

	public Image imgBg;

	public UIList_New listTag;

	public UITextMeshPro txtName;

	public GameObject goStateBuy;

	public override void RegisterUI()
	{
		base.RegisterUI();
		Root = GetUIObjectByIndex<Transform>(0);
		imgQualityBg = GetUIObjectByIndex<Image>(1);
		FxQualityTempHide = GetUIObjectByIndex<Transform>(2);
		imgQualityDec = GetUIObjectByIndex<Image>(3);
		imgIconBg = GetUIObjectByIndex<Image>(4);
		imgIcon = GetUIObjectByIndex<Image>(5);
		imgBg = GetUIObjectByIndex<Image>(6);
		listTag = GetUIObjectByIndex<UIList_New>(7);
		txtName = UIMonoBase.FindUIObjectPath<UITextMeshPro>(transform, "#Root/Img_Bg1/#txt_Name");
		goStateBuy = GetUIObjectByIndex<Transform>(12).gameObject;
	}
}
