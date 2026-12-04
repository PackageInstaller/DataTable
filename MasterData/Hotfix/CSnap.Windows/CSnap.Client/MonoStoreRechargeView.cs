namespace CSnap.Client;

public class MonoStoreRechargeView : UIMonoBase
{
	public UIScrollView scrollList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UIScrollView>(0);
	}
}
