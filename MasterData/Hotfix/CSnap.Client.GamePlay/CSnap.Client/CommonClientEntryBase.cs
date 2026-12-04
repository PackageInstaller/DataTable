#define LOG_PUBLISH
using System.Diagnostics;
using CSnap.CPURaster;
using CSnap.Core;

namespace CSnap.Client;

public static class CommonClientEntryBase
{
	public static void ShutDownSingleton()
	{
		CSnapLogInstance.Publish("[Game][QuitGame]:------------ShutDownSingleton--------------");
		if (GameEntryIni.ENABLE_CPURASTER)
		{
			CPURasterizer.Instance.Shutdown();
		}
		GuideLine.RecycleAll();
		GuideVFX.RecycleAll();
	}

	public static void QuitGame(PlayerQuitBattleReason quitBattleReason = PlayerQuitBattleReason.kQuitByPlayerSelf)
	{
		Signals.Get<PlayerQuitGameSignal>().Dispatch((byte)quitBattleReason);
		GuideManager.FlowLegal = false;
		CSnapLogInstance.Publish("[Game][QuitGame]: " + new StackTrace().ToString() + "------------PlayerQuitGameSignal Dispatch--------------");
	}

	public static void ForceLogoutGame()
	{
		Signals.Get<PlayerForceLogoutGameSignal>().Dispatch();
		GuideManager.FlowLegal = false;
		CSnapLogInstance.Publish("[Game][QuitGame]: " + new StackTrace().ToString() + "------------PlayerForceLogoutGameSignal Dispatch--------------");
	}
}
