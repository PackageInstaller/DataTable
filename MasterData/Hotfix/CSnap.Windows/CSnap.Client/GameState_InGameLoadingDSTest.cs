#define LOG_PUBLISH
using System;
using System.Collections;
using CSnap.Core;
using CSnap.Gameplay;
using CustomGamePlay;
using Model;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

[GameState(11)]
public class GameState_InGameLoadingDSTest : GameState
{
	private uint _idMode;

	private float _startTimestamp;

	public override bool SupportMultiTouch => true;

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameLoading Start");
		_startTimestamp = Time.realtimeSinceStartup;
		_idMode = additional.idMS;
		if (_idMode == 0)
		{
			_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		}
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenInGame(clearCache: true);
		MonoSingleton<UIViewManager>.Instance.ShowMatchLoadingSceneMask(0f);
		AssetFacade4Lobby.Clear();
		AssetFacade4Lobby.ClearObjectPool();
		ModelFacade4Lobby.Clear();
		ModelFacade4All.Init();
		ModelFacade4Battle.Init();
		GC.Collect();
		yield return Resources.UnloadUnusedAssets();
		GC.Collect();
		MonoSingleton<UIViewManager>.Instance.ShowMatchLoadingSceneMask(0.2f);
		MonoSingleton<UIViewManager>.Instance.ShowMatchLoadingSceneMask(0.6f);
		MonoSingleton<UIViewManager>.Instance.ShowMatchLoadingSceneMask(0.8f);
		SceneGameModeConfig sceneGameModeConfig = PbConfigManager.GetTables().TbGameModesConfig.Get((int)DSConnectionBlackBoard.GameMapId);
		BgmManager.Instance.PlayBGM(sceneGameModeConfig.LevelBgmConfig, clearStack: true);
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameLoading Start Over");
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		float num = Time.realtimeSinceStartup - _startTimestamp;
		Log.Publish($"[LevelProcess][GameState][Loading]GameState_InGameLoading End, duration:{num}");
		yield return null;
	}
}
