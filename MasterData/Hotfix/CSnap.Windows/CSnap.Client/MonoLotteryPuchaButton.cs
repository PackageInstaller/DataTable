using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoLotteryPuchaButton : UIMonoBase
{
	public UITextMeshPro txtEnter;

	public UITextMeshPro txtNumber;

	public Image imgConsumeIcon;

	public UITextMeshPro txtDiscount;

	public GameObject priceObj;

	public override void RegisterUI()
	{
		base.RegisterUI();
		txtEnter = GetUIObjectByIndex<UITextMeshPro>(0);
		txtNumber = GetUIObjectByIndex<UITextMeshPro>(1);
		imgConsumeIcon = GetUIObjectByIndex<Image>(2);
		txtDiscount = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
