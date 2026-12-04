namespace CSnap.Client;

public class MonoCarouselIndicatorItem : UIMonoBase
{
	public UIList_New listCarouselIndicator;

	public override void RegisterUI()
	{
		base.RegisterUI();
		listCarouselIndicator = GetUIObjectByIndex<UIList_New>(0);
	}
}
