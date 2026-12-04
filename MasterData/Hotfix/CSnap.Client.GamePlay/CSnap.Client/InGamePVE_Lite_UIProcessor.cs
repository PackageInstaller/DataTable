using CSnap.Core;

namespace CSnap.Client;

public class InGamePVE_Lite_UIProcessor : InGamePVEUIProcessor
{
	public override void ShowAllScreen(uint idMS)
	{
		base.ShowAllScreen(idMS);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("BattlePVELiteModePanelController");
	}
}
