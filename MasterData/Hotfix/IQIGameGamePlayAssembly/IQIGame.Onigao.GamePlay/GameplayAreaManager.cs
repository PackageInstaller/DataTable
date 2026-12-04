using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class GameplayAreaManager : Singleton<GameplayAreaManager>
{
	private Dictionary<GameplayAreaType, IGameplayArea> _areaMap = new Dictionary<GameplayAreaType, IGameplayArea>();

	private IGameplayArea _curArea;

	private GameplayAreaType _switchingGameplayArea;

	public bool isSwitchingGameplayArea => _switchingGameplayArea != GameplayAreaType.None;

	public GameplayAreaType curAreaType { get; private set; }

	public IGameplayArea curArea => _curArea;

	public IGameplaySceneArea curSceneArea => _curArea as IGameplaySceneArea;

	public bool isSceneReady
	{
		get
		{
			if (!isSwitchingGameplayArea && curSceneArea != null)
			{
				return curSceneArea.isSceneReady;
			}
			return false;
		}
	}

	public bool isOutOfGame { get; private set; }

	private GameplayAreaManager()
	{
		Register();
	}

	public void Register()
	{
		_areaMap.Add(GameplayAreaType.MainCity, Singleton<MainCityModule>.Instance);
		_areaMap.Add(GameplayAreaType.Level, Singleton<LevelPlayModule>.Instance);
		_areaMap.Add(GameplayAreaType.Home, Singleton<HomeLandModule>.Instance);
	}

	public UniTask SwitchToMainCityDefaultRegion()
	{
		return SwitchAwait(GameplayAreaType.MainCity, new EnterMainCityData
		{
			regionCid = GameDataCenter.PlayerData.mainCityData.curRegionCid,
			portalMcid = 0
		});
	}

	public void Switch(GameplayAreaType areaType, object userData)
	{
		SwitchAwait(areaType, userData).Forget();
	}

	public async UniTask SwitchAwait(GameplayAreaType areaType, object userData)
	{
		if (isSwitchingGameplayArea)
		{
			LogGame.LogError($"正在切换GameplayArea = {_switchingGameplayArea}, nowArea = {areaType}");
			return;
		}
		MsgDispatcher.Broadcast(MsgEventType.StartSwitchGameplayArea);
		_switchingGameplayArea = areaType;
		try
		{
			LeaveCurArea();
			if (!_areaMap.TryGetValue(areaType, out var value))
			{
				LogGame.LogError($"类型 {areaType} 未注册。");
				return;
			}
			string customBgPath = null;
			if (value is IGameplaySceneArea gameplaySceneArea)
			{
				customBgPath = gameplaySceneArea.InitDataOfScene(userData).LoadingBg_fullPath;
			}
			Singleton<LoadingModule>.Instance.PreShowLoading(areaType, customBgPath);
			curAreaType = areaType;
			_curArea = value;
			await Singleton<UIMapPublicPool>.Instance.OnGameAreaChange();
			await _curArea.OnEnter(userData);
		}
		finally
		{
			_switchingGameplayArea = GameplayAreaType.None;
		}
		TryReleaseAsset();
	}

	private void TryReleaseAsset()
	{
		GC.Collect();
		Resources.UnloadUnusedAssets();
	}

	private void LeaveCurArea()
	{
		_curArea?.OnLeave();
		_curArea = null;
		curAreaType = GameplayAreaType.None;
	}

	public void OnEnterGame()
	{
		isOutOfGame = false;
		Singleton<PlayerDetectBlockModule>.Instance.Init();
		ManagerCenter.UI.onUIShowHide += OnUIShowHide;
		Singleton<PlayerSightFocus>.Instance.Enable();
	}

	public void QuitGame()
	{
		isOutOfGame = true;
		LeaveCurArea();
		Singleton<UIMapPublicPool>.Instance.OnQuitGame();
		Singleton<PlayerDetectBlockModule>.Instance.Shutdown();
		ManagerCenter.UI.onUIShowHide -= OnUIShowHide;
		Singleton<PlayerSightFocus>.Instance.Disable();
	}

	private void OnUIShowHide(Type windowType, IUICreateConfig createConfig, bool isShow, int curVisualFullScreenCount)
	{
		if (isShow && curVisualFullScreenCount > 0)
		{
			ManagerCenter.Audio.SetVolumeAmplification(AudioSourceType.Entity, 0.05f);
		}
		else if (!isShow && curVisualFullScreenCount <= 0)
		{
			ManagerCenter.Audio.SetVolumeAmplification(AudioSourceType.Entity, 1f);
		}
	}

	public void BeforeLogout()
	{
		isOutOfGame = true;
	}
}
