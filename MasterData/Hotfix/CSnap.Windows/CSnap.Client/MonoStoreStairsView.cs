namespace CSnap.Client;

public class MonoStoreStairsView : UIMonoBase
{
	public UIScrollView scrollList;

	public override void RegisterUI()
	{
		base.RegisterUI();
		scrollList = GetUIObjectByIndex<UIScrollView>(0);
	}
}
