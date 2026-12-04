using System;
using System.Collections.Generic;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using IQIGame.Rendering;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class LevelPlaySceneCtrl : TSceneController<LevelSceneLoader>
{
	private ResLoader _lightMapLoader;

	private Dictionary<int, int> _tempWeatherType = new Dictionary<int, int>();

	private static Dictionary<int, string> _weatherTypeDefine;

	private Dictionary<int, BehaviorFeatureComp> _weatherComs = new Dictionary<int, BehaviorFeatureComp>();

	public LevelPlayRegionController regionCtrl => parent as LevelPlayRegionController;

	protected override int blockSize => 20;

	static LevelPlaySceneCtrl()
	{
		_weatherTypeDefine = new Dictionary<int, string>();
		foreach (GameRender.WeatherType value in Enum.GetValues(typeof(GameRender.WeatherType)))
		{
			_weatherTypeDefine.Add((int)value, value.ToString());
		}
	}

	public void SetInitData()
	{
	}

	public void ChangeSceneRenderTime(int oldTimeHour, int timeHour)
	{
		bool flag = CheckIsNight(oldTimeHour);
		bool flag2 = CheckIsNight(timeHour);
		if (flag != flag2)
		{
			RefreshSceneOnChangeTime().Forget();
		}
	}

	private async UniTask RefreshSceneOnChangeTime()
	{
		ChangeDayNightBaseRender(isInit: false);
		CfgScene cfgScene = GetSceneCfg();
		if (!cfgScene.BlockLoad)
		{
			LogGame.LogWarning("时间变化刷新场景失败：非分块地图无法在地图内刷新场景（因为需要重新切换整个场景）");
			return;
		}
		await blockController.LoadSceneBlockOnceAsync(GameGlobalConst.FarEnoughPosition);
		blockController.ChangeSceneName(cfgScene.SceneName, GetSceneName(cfgScene));
		await AwaitBlockLoad();
		regionCtrl.mediaCtrl.RefreshLevelBGMPlay();
	}

	protected override CfgScene GetSceneCfg()
	{
		return regionCtrl.cfgScene;
	}

	protected override int GetCurTimeHour()
	{
		return regionCtrl.levelPlayCtrl.curTimeHour;
	}

	public override GameObject GetFadeOutEfxPrefab()
	{
		if (Singleton<LevelPlayModule>.Instance?.levelPlay?.permanentResource?.GeneralFullScreenFadeOut == null)
		{
			return null;
		}
		return Singleton<LevelPlayModule>.Instance.levelPlay.permanentResource.GeneralFullScreenFadeOut;
	}

	protected override void OnGroundColliderActiveChanged(bool isActive)
	{
		if (isActive)
		{
			regionCtrl?.entityCtrl?.AdjustAllExistedEntityPos();
		}
	}

	protected override void SetCameraFollowPlayer()
	{
		LevelCharacterEntity mainCharacter = regionCtrl.entityCtrl.GetMainCharacter();
		regionCtrl.cameraCtrl.CharacterFllowLook(mainCharacter.transform, mainCharacter.transform, isInstantly: true);
	}

	public override Vector3 GetCenterPosition()
	{
		if (_avatarTrans != null)
		{
			return _avatarTrans.position;
		}
		return regionCtrl.entityCtrl.GetMainCharacter()?.transform.position ?? Vector3.zero;
	}

	protected override void OnBlockChanged(bool isToRemoved, GameObject blockGameObject)
	{
		if (regionCtrl != null && regionCtrl.isValid)
		{
			regionCtrl.displayObjCtrl.OnSceneBlockChanged(isToRemoved, blockGameObject);
			regionCtrl.mapRoomCtrl.OnSceneBlockChanged(isToRemoved, blockGameObject);
			UpdateWeatherObj(isToRemoved, blockGameObject);
		}
	}

	public async UniTask FirstEnterScene()
	{
		await EnterScene();
		GameObject globalWeatherGo = Weather.Instance.GetGlobalWeatherGo();
		if (globalWeatherGo != null)
		{
			_weatherComs.Add(0, globalWeatherGo.GetComponent<BehaviorFeatureComp>());
		}
		GetCurWeathers(_tempWeatherType);
		foreach (KeyValuePair<int, int> item in _tempWeatherType)
		{
			ChangeWeather(item.Key, item.Value, needAnimation: false);
		}
		_tempWeatherType.Clear();
	}

	protected override void OnModuleGameplayInit()
	{
		Singleton<EntityDriverEnvironment>.Instance.defaultMatColorValueAction = DefaultEntityMaterialRamp;
		Singleton<EntityDriverEnvironment>.Instance.defaultGroundId = regionCtrl.cfgRegionPack.cfgScene.DefaultGround;
	}

	protected override void OnSceneLoaded()
	{
		MsgDispatcher.AddListener<int, int>(MsgEventType.Level_NotifyChangeWeather, OnNotifyChangeWeather);
		InitHUDNumber();
	}

	public void InitHUDNumber()
	{
		HUDNumberRender.Instance.Initialize(PathConstant.GetHUDConfigPath(), regionCtrl.cameraCtrl.cinemachineBrain.GetComponent<Camera>());
	}

	public void DisposeHUDNumber()
	{
		HUDNumberRender.Instance.Dispose();
	}

	public void DefaultEntityMaterialRamp(IMaterialChangeable materialChangeable)
	{
	}

	public void ClearEntityDriverEnvironment()
	{
		Singleton<EntityDriverEnvironment>.Instance.Clear();
	}

	protected override void OnDispose()
	{
		MsgDispatcher.RemoveListener<int, int>(MsgEventType.Level_NotifyChangeWeather, OnNotifyChangeWeather);
		DisposeHUDNumber();
		ClearEntityDriverEnvironment();
		if (_lightMapLoader != null)
		{
			ResLoader lightMapLoader = _lightMapLoader;
			_lightMapLoader = null;
			lightMapLoader.Put2Pool();
		}
		_weatherComs.Clear();
		base.OnDispose();
	}

	private void UpdateWeatherObj(bool isToRemoved, GameObject blockGameObject)
	{
		IReadOnlyDictionary<string, int> weatherObjPathIDs = regionCtrl.levelRegion.packConfig.gamePlayConfig.weatherObjPathIDs;
		if (weatherObjPathIDs == null || weatherObjPathIDs.Count == 0)
		{
			return;
		}
		LocalWeather[] componentsInChildren = blockGameObject.GetComponentsInChildren<LocalWeather>(includeInactive: true);
		foreach (LocalWeather localWeather in componentsInChildren)
		{
			if (weatherObjPathIDs.TryGetValue(localWeather.transform.GetFullPath(), out var value))
			{
				if (isToRemoved)
				{
					_weatherComs.Remove(value);
					continue;
				}
				BehaviorFeatureComp component = localWeather.GetComponent<BehaviorFeatureComp>();
				int value2;
				if (component == null)
				{
					LogGame.LogError($"更新天气组件出错，对象上没有BehaviorFeatureComp组件。weatherid：{value}");
				}
				else if (!_weatherComs.TryAdd(value, component))
				{
					LogGame.LogError($"更新天气组件出错，天气id已存在。weatherid：{value}");
				}
				else if (regionCtrl.levelRegion.customWeathers.TryGetValue(value, out value2))
				{
					string text = _weatherTypeDefine.get_Item(value2);
					component.PlayGroup(text);
				}
			}
			else
			{
				LogGame.LogError("更新天气组件出错，根据LocalWeather的路径" + localWeather.transform.GetFullPath() + "在配置里找不到数据");
			}
		}
	}

	private void ChangeWeather(int id, int type, bool needAnimation)
	{
		BehaviorFeatureComp value;
		if (id == 0 || !needAnimation)
		{
			Weather.Instance.SetWeather(type);
		}
		else if (_weatherComs.TryGetValue(id, out value))
		{
			string text = _weatherTypeDefine.get_Item(type);
			value.PlayGroup(text);
		}
	}

	private void GetCurWeathers(Dictionary<int, int> tempWeatherType)
	{
		foreach (KeyValuePair<int, int> weatherType in regionCtrl.levelRegion.packConfig.gamePlayConfig.weatherTypes)
		{
			tempWeatherType.set_Item(weatherType.Key, weatherType.Value);
		}
		foreach (KeyValuePair<int, int> customWeather in regionCtrl.levelRegion.customWeathers)
		{
			tempWeatherType.set_Item(customWeather.Key, customWeather.Value);
		}
	}

	private void OnNotifyChangeWeather(int id, int type)
	{
		if (regionCtrl.levelRegion.ChangeWeather(id, type))
		{
			ChangeWeather(id, type, needAnimation: true);
		}
	}
}
