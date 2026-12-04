using System;
using CSnap.Core;
using CustomGamePlay;

namespace CSnap.Client;

[Obsolete]
public class InGamePVE_Tower_UIProcessor : InGamePVEUIProcessor
{
	public override void ShowAllScreen(uint idMS)
	{
		base.ShowAllScreen(idMS);
		MonoSingleton<UIViewManager>.Instance.OpenScreen("PVETeamAvatarPanelController", new UIPVETeamAvatarData
		{
			gameMode = LevelUtils.GetModeIdByIdMS(idMS)
		});
	}
}
