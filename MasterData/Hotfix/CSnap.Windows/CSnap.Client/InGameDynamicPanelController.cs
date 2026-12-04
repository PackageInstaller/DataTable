namespace CSnap.Client;

public class InGameDynamicPanelController : InGameChildPanelController
{
	protected override void OnInit()
	{
		SortingOrder = 100;
		base.OnInit();
	}
}
