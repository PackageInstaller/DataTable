using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

public class InGamePVE_POI_UIProcessor : InGamePVEUIProcessor
{
	public override void ShowAllScreen(uint idMS)
	{
		base.ShowAllScreen(idMS);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PVETeamAvatarPanelController", new UIPVETeamAvatarData
		{
			gameMode = LevelUtils.GetModeIdByIdMS(idMS)
		});
		if (!GameConfigManager.GetCurSingleGameConfigData(MonoSingleton<UIViewManager>.Instance.GetWorld()).isSingletonPVE)
		{
			MonoSingleton<UIViewManager>.Instance.OpenScreen("WatchingTheBattlePanelController");
		}
	}
}
