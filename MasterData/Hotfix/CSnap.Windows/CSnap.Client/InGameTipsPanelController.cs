namespace CSnap.Client;

public class InGameTipsPanelController : InGameChildPanelController
{
	protected override void OnInit()
	{
		SortingOrder = 500;
		base.OnInit();
	}
}
