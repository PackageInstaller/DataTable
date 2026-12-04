namespace CSnap.Client;

public class InGameHurtPanelController : InGameChildPanelController
{
	protected override void OnInit()
	{
		SortingOrder = -10;
		base.OnInit();
	}
}
