namespace CSnap.Client;

public class InGameFunctionPanelController : InGameChildPanelController
{
	protected override void OnInit()
	{
		SortingOrder = 300;
		base.OnInit();
	}
}
