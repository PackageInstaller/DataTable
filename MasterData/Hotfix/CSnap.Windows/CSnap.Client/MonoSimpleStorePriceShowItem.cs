using UnityEngine;
using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSimpleStorePriceShowItem : UIMonoBase
{
	public GameObject goLine;

	public Image imgCurrency;

	public UITextMeshPro txtOriginNum;

	public Image imgOriginNum;

	public UITextMeshPro txtCurrencyNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		goLine = GetUIObjectByIndex<Transform>(0).gameObject;
		imgCurrency = GetUIObjectByIndex<Image>(1);
		txtOriginNum = GetUIObjectByIndex<UITextMeshPro>(2);
		imgOriginNum = GetUIObjectByIndex<Image>(3);
		txtCurrencyNum = GetUIObjectByIndex<UITextMeshPro>(4);
	}
}
