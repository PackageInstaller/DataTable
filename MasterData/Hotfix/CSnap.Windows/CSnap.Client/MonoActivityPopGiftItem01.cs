using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoActivityPopGiftItem01 : UIMonoBase
{
	public RawImage rawimgBox;

	public UITextMeshPro txtTime;

	public UITextMeshPro txtTitle01;

	public UITextMeshPro txtTitle02;

	public UIScrollView scrollReward;

	public UIButton btnBuy;

	public UITextMeshPro txtEnter;

	public GameObject goDiscount;

	public UITextMeshPro txtDiscount;

	public Image imgIcon;

	public UITextMeshPro txtBuyCost;

	public UITextMeshPro txtOriginal;

	public override void RegisterUI()
	{
		base.RegisterUI();
		rawimgBox = GetUIObjectByIndex<RawImage>(0);
		txtTime = GetUIObjectByIndex<UITextMeshPro>(1);
		txtTitle01 = GetUIObjectByIndex<UITextMeshPro>(2);
		txtTitle02 = GetUIObjectByIndex<UITextMeshPro>(3);
		scrollReward = GetUIObjectByIndex<UIScrollView>(4);
		btnBuy = GetUIObjectByIndex<UIButton>(5);
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(6);
		goDiscount = GetUIObjectByIndex<Transform>(7).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(8);
		imgIcon = GetUIObjectByIndex<Image>(9);
		txtBuyCost = GetUIObjectByIndex<UITextMeshPro>(10);
		txtOriginal = GetUIObjectByIndex<UITextMeshPro>(11);
	}
}
