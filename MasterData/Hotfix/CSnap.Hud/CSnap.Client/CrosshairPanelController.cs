using CSnap.UIFramework;

namespace CSnap.Client;

public class CrosshairPanelController : APanelController
{
	protected override void OnOpen()
	{
		Signals.Get<CreateCrosshairSignal>().AddListener(OnCreateCrosshair);
	}

	protected override void OnClose()
	{
		Signals.Get<CreateCrosshairSignal>().RemoveListener(OnCreateCrosshair);
	}

	private void OnCreateCrosshair(FCreateCrosshairInfo info)
	{
	}
}
