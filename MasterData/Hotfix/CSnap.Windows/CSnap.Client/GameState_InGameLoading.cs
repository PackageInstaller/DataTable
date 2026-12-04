#define LOG_PUBLISH
using System;
using System.Collections;
using System.Collections.Generic;
using CSnap.CPURaster;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Math;
using CSnap.Performance;
using CustomGamePlay;
using Model;
using ProtoCsmsg;
using ProtoObject;
using UnityEngine;
using UnityEngine.SceneManagement;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

[GameState(5)]
public class GameState_InGameLoading : GameState
{
	private uint _idMode;

	private float maxProgress;

	private float subpackageDownloadProgress;

	private float subpackageDownloadProgressWeight;

	private float extraProgress;

	private float extraProgressValue;

	private float extraProgressWeight = 0.3f;

	public override bool SupportMultiTouch => true;

	public override IEnumerator Start(GameState oldState, GameStateAdditional additional)
	{
		extraProgress = 0f;
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameLoading Start");
		MonoSingleton<CullingGroupManager>.Instance.Startup();
		CPURasterizer.Instance.Initialize();
		PublishInfoPanelController.Instance.InBattleLoading();
		_idMode = additional.idMS;
		if (_idMode == 0)
		{
			_idMode = LevelUtils.GetModeIdByIdMS(DSConnectionBlackBoard.GameMapId);
		}
		List<PreRoleAssetInfo> preRoleAssetList = GetPreloadAsset();
		MonoSingleton<UIViewManager>.Instance.CloseAllScreenInGame(clearCache: true);
		LoadingPercentParameter value = new LoadingPercentParameter(GetLoadingPercent);
		MonoSingleton<UIViewManager>.Instance.ShowMatchLoadingSceneMask(value);
		IUserAsset loadSceneAsync = AssetBundleManager.LoadSceneAsync("Assets/GameRes/Scenes/SimpleScene/Empty.unity", LoadSceneMode.Single, null, null);
		while (!loadSceneAsync.IsDone())
		{
			extraProgressValue += 0.01f;
			extraProgress = math.min(extraProgressValue, 1f);
			extraProgress /= 1f;
			yield return null;
		}
		UIUtils.Dispose();
		MonoSingleton<LobbyFactory>.Instance.Release();
		AssetFacade4Lobby.Clear();
		AssetFacade4Lobby.ClearObjectPool();
		ModelFacade4Lobby.Clear();
		ModelFacade4Battle.Init();
		PbConfigManager.ShutDown();
		InGameInputManager.Reset();
		ModelFacade4All.GetModel<ModelChat>()?.EnterBattle();
		AsyncOperation operation = Resources.UnloadUnusedAssets();
		while (!operation.isDone)
		{
			extraProgressValue += 0.01f;
			extraProgress = math.min(extraProgressValue, 1f);
			extraProgress /= 1f;
			yield return null;
		}
		GC.Collect();
		SceneGameModeConfig data = PbConfigManager.GetTables().TbGameModesConfig.Get((int)DSConnectionBlackBoard.GameMapId);
		BaseSceneConfig baseSceneConfig = PbConfigManager.GetTables().TbBaseSceneConfig.Get(data.IdScene);
		if (baseSceneConfig != null)
		{
			string tag = SubpackageDownloadUnitManager.Instance.GetTag(baseSceneConfig);
			if (!string.IsNullOrEmpty(tag))
			{
				if (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(tag))
				{
					SubpackageDownloadUnitManager.Instance.DownloadTag(tag);
					SubpackageDownloadUnit subpackageDownloadUnit = SubpackageDownloadUnitManager.Instance.GetSubpackageDownloadUnit(tag);
					subpackageDownloadProgressWeight = 0.5f;
					while (!SubpackageDownloadUnitManager.Instance.CheckUnitDownload(tag))
					{
						if (subpackageDownloadUnit != null)
						{
							subpackageDownloadProgress = subpackageDownloadUnit.GetDownloadedSize() / subpackageDownloadUnit.GetTotalSize();
						}
						yield return null;
					}
				}
			}
			else
			{
				subpackageDownloadProgress = 0f;
				subpackageDownloadProgressWeight = 0f;
			}
		}
		SubpackageDownloadUnitManager.Instance.PauseCurrentDownload();
		MonoSingleton<UIViewManager>.Instance.SetInGame(value: true);
		MonoSingleton<QualityManager>.Instance.SetInGame(value: true);
		uint gameMapId = DSConnectionBlackBoard.GameMapId;
		uint extendModeID = DSConnectionBlackBoard.ExtendModeID;
		PlatformType currentPlatform = PathMapper.GetCurrentPlatform();
		if (currentPlatform != PlatformType.Windows)
		{
			MonoSingleton<PreloadManager>.Instance.PreloadAsync(gameMapId, extendModeID, preRoleAssetList);
			Log.Publish($"[PreloadAsync] currentPlatform = {currentPlatform},----PreloadAsync count = {preRoleAssetList?.Count}----");
		}
		AssetBundleManager.LoadScene("Assets/GameRes/Scenes/SimpleScene/03_GamePlay.unity", LoadSceneMode.Single);
		extraProgress = 1f;
		BgmManager.Instance.PlayBGM(data.LevelBgmConfig, clearStack: true);
	}

	public override void OnUpdate(float dt)
	{
	}

	public override IEnumerator End(GameState newState)
	{
		MonoSingleton<QualityManager>.Instance.SetCpuAffinityWhenInGame();
		Log.Publish("[LevelProcess][GameState][Loading]GameState_InGameLoading End");
		subpackageDownloadProgress = 0f;
		subpackageDownloadProgressWeight = 0f;
		PublishInfoPanelController.Instance.InBattle();
		yield return null;
	}

	public float GetLoadingPercent()
	{
		return MonoSingleton<PreloadManager>.Instance.GetLoadingPercent() * (1f - subpackageDownloadProgressWeight - extraProgressWeight) + subpackageDownloadProgress * subpackageDownloadProgressWeight + extraProgress * extraProgressWeight;
	}

	private List<PreRoleAssetInfo> GetPreloadAsset()
	{
		List<PreRoleAssetInfo> list = new List<PreRoleAssetInfo>();
		ModelRoom model = ModelFacade4Lobby.GetModel<ModelRoom>();
		if (model != null)
		{
			SC_AllowJoinBattle joinBattleData = model.GetJoinBattleData();
			if (joinBattleData != null)
			{
				uint userId = ModelFacade4All.GetModel<ModelPlayer>().UserData.userId;
				foreach (UserBattleSimpleShow allUser in joinBattleData.AllUsers)
				{
					PreRoleAssetInfo item = new PreRoleAssetInfo
					{
						roleId = allUser.Troop.CfgId,
						roleSkinId = allUser.Troop.RoleSkinId,
						weaponSkinId = allUser.Troop.WeaponSkinId,
						isLocal = (allUser.UserBase.UserId == userId)
					};
					list.Add(item);
				}
			}
		}
		return list;
	}
}
