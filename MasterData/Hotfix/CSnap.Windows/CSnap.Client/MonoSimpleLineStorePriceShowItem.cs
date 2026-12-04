using UnityEngine.UI;

namespace CSnap.Client;

public class MonoSimpleLineStorePriceShowItem : UIMonoBase
{
	public Image imgCurrency;

	public UITextMeshPro txtOriginNum;

	public Image imgOriginNum;

	public UITextMeshPro txtCurrencyNum;

	public override void RegisterUI()
	{
		base.RegisterUI();
		imgCurrency = GetUIObjectByIndex<Image>(0);
		txtOriginNum = GetUIObjectByIndex<UITextMeshPro>(1);
		imgOriginNum = GetUIObjectByIndex<Image>(2);
		txtCurrencyNum = GetUIObjectByIndex<UITextMeshPro>(3);
	}
}
