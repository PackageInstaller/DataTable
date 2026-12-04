using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoComPayItem : UIMonoBase
{
	public Image imgItemBg;

	public Image imgItemBgSmoke01;

	public Image imgItemBgSmoke02;

	public Image imgItemBgGlow;

	public Image imgPayIcon;

	public Image imgPayIconDeco01;

	public Image imgPayIconDeco02;

	public Image imgPayIconDeco03;

	public Image imgPayIconDeco04;

	public Image imgPayIconDeco05;

	public Image imgPayIconDeco06;

	public Transform ParLiziLoop01;

	public Transform ParLiziLoop02;

	public Transform ParLiziLoop03;

	public Transform ParLiziLoop04;

	public UITextMeshPro txtObtainNum;

	public UITextMeshPro txtObtainNumAdd;

	public UITextMeshPro txtPayPrice;

	public GameObject goDouble;

	public GameObject goDiscount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgItemBg = GetUIObjectByIndex<Image>(0);
		imgItemBgSmoke01 = GetUIObjectByIndex<Image>(1);
		imgItemBgSmoke02 = GetUIObjectByIndex<Image>(2);
		imgItemBgGlow = GetUIObjectByIndex<Image>(3);
		imgPayIcon = GetUIObjectByIndex<Image>(4);
		imgPayIconDeco01 = GetUIObjectByIndex<Image>(5);
		imgPayIconDeco02 = GetUIObjectByIndex<Image>(6);
		imgPayIconDeco03 = GetUIObjectByIndex<Image>(7);
		imgPayIconDeco04 = GetUIObjectByIndex<Image>(8);
		imgPayIconDeco05 = GetUIObjectByIndex<Image>(9);
		imgPayIconDeco06 = GetUIObjectByIndex<Image>(10);
		ParLiziLoop01 = GetUIObjectByIndex<Transform>(11);
		ParLiziLoop02 = GetUIObjectByIndex<Transform>(12);
		ParLiziLoop03 = GetUIObjectByIndex<Transform>(13);
		ParLiziLoop04 = GetUIObjectByIndex<Transform>(14);
		txtObtainNum = GetUIObjectByIndex<UITextMeshPro>(15);
		txtObtainNumAdd = GetUIObjectByIndex<UITextMeshPro>(16);
		txtPayPrice = GetUIObjectByIndex<UITextMeshPro>(17);
		goDouble = GetUIObjectByIndex<Transform>(18).gameObject;
		goDiscount = GetUIObjectByIndex<Transform>(19).gameObject;
	}
}
