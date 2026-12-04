#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Gameplay;
using CSnap.Performance;
using CustomGamePlay;
using Entitas;
using UnityEngine;
using UnityEngine.SceneManagement;
using cfg.common;
using com.csnap.framework.asset;

namespace CSnap.Client;

public class ClientLoadSceneSystem : ReactiveSystemBase<Game>
{
	private IUserAsset mCurrentScene;

	private IMonitor mEcsWorldInitialCompleteMonitor;

	private bool isTriggerOnIgnoreConnectChange;

	private uint TriggerOnIgnoreConnectChangeFrame;

	private const uint OnIgnoreConnectTimeOut = 120u;

	private uint frameIntervalMax;

	protected override void OnCreate()
	{
		mEcsWorldInitialCompleteMonitor = GetContext<Singleton>().GetGroup(Matcher.AllOfTags(new int[1])).OnAdded(OnECSWorldInitialComplete);
		monitors += mEcsWorldInitialCompleteMonitor;
		monitors += GetContext<Singleton>().GetGroup(Matcher.AllOfTags(7)).OnAdded(OnLoadSceneTag);
	}

	private void OnECSWorldInitialComplete(List<Entity> entities)
	{
		Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem--------- Trigger Load Scene By OnECSWorldInitialComplete");
		OnSceneLoadNotify(null);
	}

	private void OnLoadSceneTag(List<Entity> entities)
	{
		Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem--------- Trigger Load Scene By OnLoadSceneTag");
		OnSceneLoadNotify(entities);
	}

	private void OnSceneLoadNotify(List<Entity> entities)
	{
		monitors -= mEcsWorldInitialCompleteMonitor;
		uint num = 0u;
		World world = GetWorld();
		num = ((!GameModeUtils.IsPVEMode(world)) ? world.GetSingletonComponent<GameFaceDataComponent>().Tmp_SceneAndModeId : LevelUtils.GetSceneAndModeId(world));
		if (num == 88888888)
		{
			GameSceneComponent singletonComponent = world.GetSingletonComponent<GameSceneComponent>();
			singletonComponent.WaitingLoadScenePath = "";
			singletonComponent.WaitingLoadSceneName = DSConnectionBlackBoard.EditorSceneName;
			singletonComponent.isWithoutIDMSMode = true;
			world.GetSingletonEntity().RemoveTag(7);
			Log.Error($"[LevelProcess][SceneProcess]ClientLoadSceneSystem Editor3C idMs : 【{num}】 Path : 【{singletonComponent.WaitingLoadScenePath}】 SceneName : 【{singletonComponent.WaitingLoadSceneName}】");
		}
		else
		{
			LoadSceneByIDMS(world, num);
		}
	}

	private void LoadSceneByIDMS(World world, uint idMS)
	{
		(string, string) targetScenePathByGameID = GetTargetScenePathByGameID(idMS);
		GameSceneComponent singletonComponent = world.GetSingletonComponent<GameSceneComponent>();
		singletonComponent.WaitingLoadScenePath = targetScenePathByGameID.Item1;
		singletonComponent.WaitingLoadSceneName = targetScenePathByGameID.Item2;
		singletonComponent.isWithoutIDMSMode = false;
		world.GetSingletonEntity().RemoveTag(7);
		Log.Publish($"[LevelProcess][SceneProcess]ClientLoadSceneSystem OnSceneLoadNotify idMs : 【{idMS}】 Path : 【{targetScenePathByGameID.Item1}】 SceneName : 【{targetScenePathByGameID.Item2}】");
	}

	protected override void OnExecute()
	{
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			return;
		}
		GameSceneComponent singletonComponent = world.GetSingletonComponent<GameSceneComponent>(createNew: false);
		if (singletonComponent != null)
		{
			switch (singletonComponent.LoadState)
			{
			case ESceneLoadState.None:
				TickLoadState_None(world, singletonComponent);
				break;
			case ESceneLoadState.UnLoading:
				TickLoadState_UnLoading(world, singletonComponent);
				break;
			case ESceneLoadState.Loading:
				TickLoadState_Loading(world, singletonComponent);
				break;
			}
			TickIgnoreConnectLostTimeOut();
		}
	}

	private void TickLoadState_None(World _world, GameSceneComponent _gameSceneCom)
	{
		EnterNone(_world, _gameSceneCom);
	}

	private void TickLoadState_UnLoading(World _world, GameSceneComponent _gameSceneCom)
	{
	}

	private void TickLoadState_Loading(World _world, GameSceneComponent _gameSceneCom)
	{
		if (mCurrentScene == null)
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem DoLoadState_Loading But CurrentScene Is Null!!!");
			_gameSceneCom.LoadState = ESceneLoadState.None;
		}
		else if (mCurrentScene.IsDone())
		{
			_gameSceneCom.LoadState = ESceneLoadState.None;
		}
	}

	private void EnterNone(World _world, GameSceneComponent _gameSceneCom)
	{
		if (string.IsNullOrEmpty(_gameSceneCom.WaitingLoadScenePath))
		{
			return;
		}
		OnIgnoreConnectLostStart();
		MonoSingleton<QualityManager>.Instance.PauseRecordFPSAndPing();
		_world.GetSingletonComponent<POIWillTriggerSwitchComponent>().OnReset();
		if (mCurrentScene != null)
		{
			if (CheckSameSceneLoaded(_gameSceneCom.WaitingLoadSceneName))
			{
				Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem Active Scene Is Same As WaitLoadScene");
				OnLoadEndCommon(_world, _gameSceneCom);
			}
			else
			{
				EnterUnLoading(_world, _gameSceneCom);
			}
		}
		else
		{
			EnterLoading(_world, _gameSceneCom);
		}
	}

	private void EnterUnLoading(World _world, GameSceneComponent _gameSceneCom)
	{
		_gameSceneCom.LoadState = ESceneLoadState.UnLoading;
		AssetBundleManager.UnLoadSceneAsync(mCurrentScene, OnOldSceneUnLoaded, null);
	}

	private void EnterLoading(World _world, GameSceneComponent _gameSceneCom)
	{
		Debug.LogWarning("[Loading]:   start load game level");
		_gameSceneCom.LoadState = ESceneLoadState.Loading;
		MonoSingleton<GuideManager>.Instance.WaitLoad(FlowPrepareCompleteEnum.SceneComplete);
		mCurrentScene = AssetBundleManager.LoadSceneAsync(_gameSceneCom.WaitingLoadScenePath, LoadSceneMode.Additive, OnNewSceneLoaded, _gameSceneCom.WaitingLoadSceneName);
	}

	private void OnOldSceneUnLoaded(object _obj)
	{
		mCurrentScene = null;
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnOldSceneUnLoaded But World Is Not Valid!!!");
			return;
		}
		GameSceneComponent singletonComponent = world.GetSingletonComponent<GameSceneComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnOldSceneUnLoaded But GameSceneComponent Is Null!!!");
			return;
		}
		Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnOldSceneUnLoaded");
		singletonComponent.LoadState = ESceneLoadState.None;
		EnterNone(world, singletonComponent);
	}

	private void OnNewSceneLoaded(IUserAsset userAsset, object _obj)
	{
		Signals.Get<LevelSceneReadySignal>().Dispatch(arg1: true);
		World world = GetWorld();
		if (!LevelUtils.ChecKWorldValid(world))
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded But World Is Not Valid!!!");
			return;
		}
		GameSceneComponent singletonComponent = world.GetSingletonComponent<GameSceneComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded But GameSceneComponent Is Null!!!");
			return;
		}
		singletonComponent.LoadState = ESceneLoadState.None;
		singletonComponent.FirstMainGameSceneLoaded = true;
		string text = _obj as string;
		Scene sceneByName = SceneManager.GetSceneByName(text);
		if (!sceneByName.IsValid())
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded But New Scene InValid!!! SceneName : 【" + text + "】");
			return;
		}
		SceneManager.SetActiveScene(sceneByName);
		Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded SceneName : 【" + text + "】");
		if (!(GetWorld().GetSingletonComponent<GameComponent>().Game is IGameLogicLifeSpan gameLogicLifeSpan))
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded But GameSceneComponent Is Null!!!");
			return;
		}
		gameLogicLifeSpan.OnNewSceneLoadCompleted();
		MonoSingleton<UIViewManager>.Instance.ShowLoadingSceneMask(0.8f);
		OnLoadEndCommon(world, singletonComponent);
	}

	private void OnLoadEndCommon(World _world, GameSceneComponent _gameSceneCom)
	{
		Log.Publish("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnLoadEndCommon");
		OnIgnoreConnectLostFinish();
		MonoSingleton<QualityManager>.Instance.StartRecordFPSAndPing();
		_gameSceneCom.LoadState = ESceneLoadState.None;
		_gameSceneCom.WaitingLoadSceneName = string.Empty;
		_gameSceneCom.WaitingLoadScenePath = string.Empty;
		CustomGamePlay.EntityUtil.TryAddSingletonTagEnumFlag(GetWorld(), SingletonTagEnum.ClientSceneLoadComplete);
		CustomGamePlay.EntityUtil.TryAddSingletonTagEnumExtendFlag(GetWorld(), SingletonTagEnumExtend.KccReinitTag);
		if (!(GetWorld().GetSingletonComponent<GameComponent>().Game is IGameLogicLifeSpan gameLogicLifeSpan))
		{
			Log.Error("[LevelProcess][SceneProcess]ClientLoadSceneSystem OnNewSceneLoaded But GameSceneComponent Is Null!!!");
		}
		else
		{
			gameLogicLifeSpan.DoSceneLoadedCommon();
		}
	}

	private bool CheckSameSceneLoaded(string _checkSceneName)
	{
		return string.Equals(SceneManager.GetActiveScene().name, _checkSceneName);
	}

	private void TickIgnoreConnectLostTimeOut()
	{
		if (isTriggerOnIgnoreConnectChange && TriggerOnIgnoreConnectChangeFrame != 0)
		{
			if (frameIntervalMax == 0)
			{
				frameIntervalMax = (uint)((ulong)GetWorld().CommandFrameRate * 120uL);
			}
			if (GetWorld().CommandFrame - TriggerOnIgnoreConnectChangeFrame > frameIntervalMax)
			{
				OnIgnoreConnectLostTimeOut();
			}
		}
	}

	private void OnIgnoreConnectLostStart()
	{
		GetWorld().IgnoreConnectLost = true;
		TriggerOnIgnoreConnectChangeFrame = GetWorld().CommandFrame;
		isTriggerOnIgnoreConnectChange = true;
		Log.Publish($"[LevelProcess][SceneProcess][Network]OnIgnoreConnectLostStart SOC:{MonoSingleton<QualityManager>.Instance.SocScore},{QualityLevelSettings.CurLoadedArtScene} at {TriggerOnIgnoreConnectChangeFrame}");
	}

	private void OnIgnoreConnectLostFinish()
	{
		GetWorld().IgnoreConnectLost = false;
		uint num = GetWorld().CommandFrame - TriggerOnIgnoreConnectChangeFrame;
		float num2 = (float)num * GetWorld().ConstantCommandFrameInterval;
		isTriggerOnIgnoreConnectChange = false;
		Log.Publish($"[LevelProcess][SceneProcess][Network]OnIgnoreConnectLostFinish SOC:{MonoSingleton<QualityManager>.Instance.SocScore},{QualityLevelSettings.CurLoadedArtScene},start:{TriggerOnIgnoreConnectChangeFrame},frameInterval:{num},times:{num2}");
		TriggerOnIgnoreConnectChangeFrame = 0u;
	}

	private void OnIgnoreConnectLostTimeOut()
	{
		GetWorld().IgnoreConnectLost = false;
		uint num = GetWorld().CommandFrame - TriggerOnIgnoreConnectChangeFrame;
		float num2 = (float)num * GetWorld().ConstantCommandFrameInterval;
		isTriggerOnIgnoreConnectChange = false;
		Log.Error($"[Scene][POI]:OnIgnoreConnectLostFinish SOC:{MonoSingleton<QualityManager>.Instance.SocScore},{QualityLevelSettings.CurLoadedArtScene},start:{TriggerOnIgnoreConnectChangeFrame},frameInterval:{num},times:{num2}");
		TriggerOnIgnoreConnectChangeFrame = 0u;
	}

	private (string, string) GetTargetScenePathByGameID(uint idMS)
	{
		World world = GetWorld();
		int sceneId = LevelUtils.GetSceneId(world);
		BaseSceneConfig baseSceneConfig = GameConfigManager.GetTables(world).TbBaseSceneConfig[sceneId];
		if (baseSceneConfig != null)
		{
			string scenePath = baseSceneConfig.ScenePath;
			if (PathMapper.GetCurrentPlatform() == PlatformType.Windows)
			{
				string arg = "Mobile";
				if (baseSceneConfig.HasPCScene)
				{
					arg = "PC";
				}
				scenePath = string.Format(scenePath, arg);
			}
			else
			{
				scenePath = string.Format(scenePath, "Mobile");
			}
			Log.Publish($"[GameFace]:TPSGame_Client UNITY_ANDROID || UNITY_IOS  idMS:{idMS},_sceneId:{sceneId} ,sceneRealName:{baseSceneConfig.SceneHLODName},sceneRealPath:{scenePath}");
			return (scenePath, baseSceneConfig.SceneHLODName);
		}
		Log.Error($"[GameFace]:TPSGame_Client GetTargetScenePathByGameID Cannot Find idMS:{idMS},_sceneId:{sceneId} at TbGameModesConfig");
		return (string.Empty, string.Empty);
	}
}
