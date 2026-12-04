#define LOG_PUBLISH
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CustomGamePlay;
using Newtonsoft.Json;
using UnityEngine;

namespace CSnap.Client;

public class ClientAirBoxService : IAirBoxService, IService
{
	private static string FixedCubeStr = "FCube";

	private static string DynamicCubeStr = "DCube";

	private World mWorld;

	private List<AirBoxColliderInfo> mOpenedFixedAirBoxColliderInfoList;

	private List<AirBoxColliderInfo> mOpenedDynamicAirBoxColliderInfoList;

	private Dictionary<AirBoxColliderInfo, GameObject> mTmpDic;

	public EServiceType ServiceType => World.GetServiceType("AirBoxService");

	public void Initialize()
	{
		mOpenedFixedAirBoxColliderInfoList = new List<AirBoxColliderInfo>();
		mOpenedDynamicAirBoxColliderInfoList = new List<AirBoxColliderInfo>();
		mTmpDic = new Dictionary<AirBoxColliderInfo, GameObject>();
	}

	public void PostInitialize()
	{
	}

	public void PreShutdown()
	{
		Reset();
	}

	public void Shutdown()
	{
	}

	public void Reset()
	{
		CloseAll(mWorld);
		mWorld = null;
	}

	public void OpenFixedAirBox(World _world)
	{
		if (_world == null)
		{
			return;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		CheckAirBoxOriginalRecordInited(_world);
		List<AirBoxSingleConfig> allFixConficList = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AirBox>(_world, EModuleCfgType.AirBox).AllFixConficList;
		if (allFixConficList == null)
		{
			return;
		}
		foreach (AirBoxSingleConfig item in allFixConficList)
		{
			AirBoxColliderInfo airBoxColliderInfo = SpawnSingleAirBox(_world, item);
			if (!(null == airBoxColliderInfo))
			{
				mOpenedFixedAirBoxColliderInfoList.Add(airBoxColliderInfo);
			}
		}
	}

	public void CloseFixedAirBox(World _world)
	{
		if (_world == null)
		{
			return;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		CheckAirBoxOriginalRecordInited(_world);
		foreach (AirBoxColliderInfo mOpenedFixedAirBoxColliderInfo in mOpenedFixedAirBoxColliderInfoList)
		{
			DeSpawnSingleAirBox(_world, mOpenedFixedAirBoxColliderInfo);
		}
		mOpenedFixedAirBoxColliderInfoList.Clear();
	}

	public bool OpenDynamicAirBox(World _world, int _groupId)
	{
		if (_world == null)
		{
			return false;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		CheckAirBoxOriginalRecordInited(_world);
		List<AirBoxSingleConfig> originalConfigListByGroupId = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AirBox>(_world, EModuleCfgType.AirBox).GetOriginalConfigListByGroupId(_groupId);
		if (originalConfigListByGroupId == null)
		{
			return false;
		}
		foreach (AirBoxSingleConfig item in originalConfigListByGroupId)
		{
			AirBoxColliderInfo airBoxColliderInfo = SpawnSingleAirBox(_world, item);
			if (!(null == airBoxColliderInfo))
			{
				mOpenedDynamicAirBoxColliderInfoList.Add(airBoxColliderInfo);
			}
		}
		return true;
	}

	public void CloseDynamicAirBox(World _world, int _groupId)
	{
		if (_world == null)
		{
			return;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		CheckAirBoxOriginalRecordInited(_world);
		for (int num = mOpenedDynamicAirBoxColliderInfoList.Count - 1; num >= 0; num--)
		{
			AirBoxColliderInfo airBoxColliderInfo = mOpenedDynamicAirBoxColliderInfoList.get_Item(num);
			if (_groupId == airBoxColliderInfo.GroupID)
			{
				DeSpawnSingleAirBox(_world, airBoxColliderInfo);
				mOpenedDynamicAirBoxColliderInfoList.RemoveAt(num);
			}
		}
	}

	public void OpenForceDynamicAirBox(World _world, int _groupId)
	{
		if (_world == null)
		{
			return;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		AirBoxComponent singletonComponent = _world.GetSingletonComponent<AirBoxComponent>(createNew: false);
		if (singletonComponent == null)
		{
			Log.Error($"[LevelProcess][AirBox][ServerAirBoxService]OpenForceDynamicAirBox Error!!! AirBoxComponent Is Null!!! GroupId: [{_groupId}]");
			return;
		}
		foreach (ForceAirBoxData forceAirBoxData in singletonComponent.ForceAirBoxDataList)
		{
			OpenForceDynamicAirBox(_world, forceAirBoxData);
		}
	}

	public void OpenForceDynamicAirBox(World _world, ForceAirBoxData _forceData)
	{
		if (_world == null)
		{
			return;
		}
		if (mWorld != null && _world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = _world;
		int groupId = _forceData.GroupId;
		AirBoxComponent singletonComponent = _world.GetSingletonComponent<AirBoxComponent>(createNew: false);
		if (singletonComponent != null && !singletonComponent.CheckDynamicAirBoxOpened(groupId))
		{
			AirBoxSingleConfig singleConfig = singletonComponent.CreateSingleConfigByForceData(in _forceData);
			AirBoxColliderInfo airBoxColliderInfo = SpawnSingleAirBox(_world, singleConfig);
			if (!(null == airBoxColliderInfo))
			{
				mOpenedDynamicAirBoxColliderInfoList.Add(airBoxColliderInfo);
			}
		}
	}

	public void CloseAll(World _world)
	{
		if (_world == null)
		{
			return;
		}
		foreach (AirBoxColliderInfo mOpenedFixedAirBoxColliderInfo in mOpenedFixedAirBoxColliderInfoList)
		{
			DeSpawnSingleAirBox(_world, mOpenedFixedAirBoxColliderInfo);
		}
		foreach (AirBoxColliderInfo mOpenedDynamicAirBoxColliderInfo in mOpenedDynamicAirBoxColliderInfoList)
		{
			DeSpawnSingleAirBox(_world, mOpenedDynamicAirBoxColliderInfo);
		}
		mOpenedFixedAirBoxColliderInfoList.Clear();
		mOpenedDynamicAirBoxColliderInfoList.Clear();
		foreach (GameObject value in mTmpDic.Values)
		{
			_DespawnToPool(_world, value);
		}
		mTmpDic.Clear();
	}

	public void SpawnSingleAirBoxByFlow(World _world, AirBoxSingleConfig _singleConfig)
	{
		if (_world != null)
		{
			if (mWorld != null && _world != mWorld)
			{
				CloseAll(mWorld);
			}
			mWorld = _world;
			AirBoxColliderInfo item = SpawnSingleAirBox(_world, _singleConfig);
			mOpenedDynamicAirBoxColliderInfoList.Add(item);
		}
	}

	public void DeSpawnSingleAirBoxByFlow(World world, int groupId)
	{
		if (world == null)
		{
			return;
		}
		if (mWorld != null && world != mWorld)
		{
			CloseAll(mWorld);
		}
		mWorld = world;
		for (int num = mOpenedDynamicAirBoxColliderInfoList.Count - 1; num >= 0; num--)
		{
			if (mOpenedDynamicAirBoxColliderInfoList.get_Item(num).GroupID == groupId)
			{
				DeSpawnSingleAirBox(world, mOpenedDynamicAirBoxColliderInfoList.get_Item(num));
				mOpenedDynamicAirBoxColliderInfoList.RemoveAt(num);
			}
		}
	}

	private AirBoxColliderInfo SpawnSingleAirBox(World _world, AirBoxSingleConfig _singleConfig)
	{
		if (!(_world.GetService<IService>("NewPoolService") is PoolService poolService))
		{
			Log.Error("[LevelProcess][AirBox][ClientAirBoxService]SpawnSingleAirBox Error!!! ObjectPoolService Is Null!!!");
			return null;
		}
		string path = (_singleConfig.isFixed ? FixedCubeStr : DynamicCubeStr);
		GameObject gameObject = poolService.GetDefault().Spawn(path, null).GetGameObject();
		Transform parent = null;
		AirBoxColliderInfo component = gameObject.GetComponent<AirBoxColliderInfo>();
		component.Init(parent, _singleConfig);
		mTmpDic.Add(component, gameObject);
		return component;
	}

	private void DeSpawnSingleAirBox(World _world, AirBoxColliderInfo _colliderInfo)
	{
		if (!(null == _colliderInfo) && !(null == _colliderInfo.gameObject))
		{
			mTmpDic.Remove(_colliderInfo);
			_DespawnToPool(_world, _colliderInfo.gameObject);
		}
	}

	private void _DespawnToPool(World _world, GameObject _obj)
	{
		if (!(null == _obj))
		{
			if (!(_world.GetService<IService>("NewPoolService") is PoolService poolService))
			{
				Object.Destroy(_obj);
			}
			else
			{
				poolService.GetDefault().Release(_obj);
			}
		}
	}

	public bool CheckAirBoxOriginalRecordInited(World _world)
	{
		OriginalSceneConfigRecord_AirBox originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AirBox>(_world, EModuleCfgType.AirBox);
		if (originalSceneConfig == null)
		{
			return false;
		}
		if (originalSceneConfig.Inited)
		{
			return true;
		}
		string export_AirBoxCfgClient = GameConfigManager.GetCurSingleGameConfigData(_world).Export_AirBoxCfgClient;
		if (string.IsNullOrEmpty(export_AirBoxCfgClient))
		{
			return true;
		}
		AirBoxConfigCollector configCollector = LoadConfigs<AirBoxConfigCollector>(export_AirBoxCfgClient) as AirBoxConfigCollector;
		originalSceneConfig.Init(configCollector);
		return true;
	}

	private IGameCfgScene LoadConfigs<T>(string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(assetPath);
		if ((object)textAsset == null)
		{
			Log.Error("[AirBox]无法获取编辑器配置文件!!,请检查路径:" + assetPath);
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			return JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
		}
		Log.Error("[LevelDataLoad][Configs]:  Load  Fail,at assetPath:" + assetPath);
		return null;
	}
}
