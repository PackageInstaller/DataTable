using CSnap.Core;

namespace CSnap.Client;

public class InGameEditor3CUIProcessor : InGameUIProcessor
{
	public static uint idMS { get; set; }

	public override void StartStateProcess(uint idMS)
	{
		base.StartStateProcess(idMS);
		InitInGameUI();
		ShowAllScreen(idMS);
	}

	private static void ShowAllScreen(uint idMS)
	{
		MonoSingleton<UIViewManager>.Instance.OpenScreen("InGameWindowController");
		MonoSingleton<UIViewManager>.Instance.OpenScreen("FiringRangeChangeRoleBtnPanelController");
		InGameUIProcessor.HandleCommon(idMS);
	}

	public override void EndStateProcess()
	{
		ResetInGameUI();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenOutGame();
	}
}
