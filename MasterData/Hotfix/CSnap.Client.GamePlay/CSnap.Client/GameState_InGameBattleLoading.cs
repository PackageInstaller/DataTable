#define LOG_PUBLISH
using System;
using System.Collections;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

[GameState(10)]
public class GameState_InGameBattleLoading : GameState
{
	private IStateStateProcessor _inGameUIProcessor;

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameBattleLoading Start");
		CPURasterizer.Instance.Shutdown();
		uint idMs = additional.idMS;
		if (additional.idMS == 0)
		{
			idMs = (InGamePVEUIProcessor.idMS = DSConnectionBlackBoard.GameMapId);
			yield return null;
		}
		yield return Resources.UnloadUnusedAssets();
		GC.Collect();
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.6f);
		SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get((int)idMs);
		BgmManager.Instance.PlayBGM(sceneGameModeConfig.LevelBgmConfig, clearStack: true);
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.8f);
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameBattleLoading End");
		MonoSingleton<UIViewManager>.Instance.ClearAllCache();
		MonoSingleton<UIViewManager>.Instance.ClearBroadcastDataCache();
		GuideLine.RecycleAll();
		GuideVFX.RecycleAll();
		yield return new WaitForEndOfFrame();
		MonoSingleton<UIViewManager>.Instance.HideLoadingSceneMask();
	}

	private IEnumerator FakeLoading()
	{
		yield return new WaitForEndOfFrame();
	}
}
