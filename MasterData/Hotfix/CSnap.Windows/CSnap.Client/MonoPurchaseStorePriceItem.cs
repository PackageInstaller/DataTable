namespace CSnap.Client;

public class MonoPurchaseStorePriceItem : UIMonoBase
{
	public UIList_New listPrices;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listPrices = GetUIObjectByIndex<UIList_New>(0);
	}
}
