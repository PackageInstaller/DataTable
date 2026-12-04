using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryBeachConfirmItem : UIMonoBase
{
	public UITextMeshPro txtEnter;

	public UITextMeshPro txtNumber;

	public Image imgConsumeIcon;

	public GameObject goProductDiscountItem;

	public UITextMeshPro txtDiscount;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(0);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(1);
		imgConsumeIcon = GetUIObjectByIndex<Image>(2);
		goProductDiscountItem = GetUIObjectByIndex<Transform>(3).gameObject;
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
