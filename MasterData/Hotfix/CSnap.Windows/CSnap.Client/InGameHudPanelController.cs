namespace CSnap.Client;

public class InGameHudPanelController : InGameChildPanelController
{
	protected override void OnInit()
	{
		SortingOrder = -100;
		base.OnInit();
	}
}
