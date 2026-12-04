#define LOG_PUBLISH
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using Newtonsoft.Json;
using UnityEngine;

namespace CSnap.Client;

public class ClientStaticSpawnSystem : MatchPhaseSystemBase, IEnterStateSystem, ISystem, IMonoUpdateSystem
{
	private float mWaitTime_1;

	private float mWaitTime_2;

	private float mLastSendTime;

	private bool mFirstSpawn = true;

	public void EnterState()
	{
		mWaitTime_1 = 1.5f;
		mWaitTime_2 = 1.5f;
		mLastSendTime = 1f;
		mFirstSpawn = true;
	}

	public void MonoUpdate(float _dt)
	{
		World world = GetWorld();
		if (world == null)
		{
			return;
		}
		if (mWaitTime_1 > 0f)
		{
			mWaitTime_1 -= _dt;
		}
		else
		{
			if (!world.GetSingletonEntity().HasTag(1))
			{
				return;
			}
			if (mFirstSpawn)
			{
				mFirstSpawn = false;
				ClientInitGameConfigManager(world);
			}
			if (mWaitTime_2 > 0f)
			{
				mWaitTime_2 -= _dt;
				return;
			}
			mLastSendTime += _dt;
			if (mLastSendTime < 1f)
			{
				return;
			}
			mLastSendTime = 0f;
			Entity entity = PawnUtil.LocalRoleEntity(world);
			if (entity != null)
			{
				PlayerIdComponent component = entity.GetComponent<PlayerIdComponent>();
				if (component != null && ReliableMsgManager.Alloc(ReliableEventIndex<LevelProcessC2SReliableMsg>.Index) is LevelProcessC2SReliableMsg levelProcessC2SReliableMsg)
				{
					levelProcessC2SReliableMsg.RequestFrame = world.CommandFrame;
					levelProcessC2SReliableMsg.UserId = component.PlayerId;
					ReliableEventUtil.ClientSendReliableEvent(world, levelProcessC2SReliableMsg);
				}
			}
		}
	}

	private void ClientInitGameConfigManager(World _world)
	{
		CheckAirBoxOriginalRecordInited();
	}

	private void CheckAirBoxOriginalRecordInited()
	{
		OriginalSceneConfigRecord_AirBox originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_AirBox>(GetWorld(), EModuleCfgType.AirBox);
		if (!originalSceneConfig.Inited)
		{
			string export_AirBoxCfgClient = GameConfigManager.GetCurSingleGameConfigData(GetWorld()).Export_AirBoxCfgClient;
			if (!string.IsNullOrEmpty(export_AirBoxCfgClient))
			{
				AirBoxConfigCollector configCollector = LoadConfigs<AirBoxConfigCollector>(export_AirBoxCfgClient) as AirBoxConfigCollector;
				originalSceneConfig.Init(configCollector);
			}
		}
	}

	private void CheckClientInteractOriginalRecordInited()
	{
		OriginalSceneConfigRecord_Interact originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Interact>(GetWorld(), EModuleCfgType.Interact);
		originalSceneConfig.Clear();
		string export_TriggerCfgClient = GameConfigManager.GetCurSingleGameConfigData(GetWorld()).Export_TriggerCfgClient;
		if (!string.IsNullOrEmpty(export_TriggerCfgClient))
		{
			InteractsConfig configCollector = LoadConfigs<InteractsConfig>(export_TriggerCfgClient) as InteractsConfig;
			originalSceneConfig.Init(configCollector);
		}
	}

	private IGameCfgScene LoadConfigs<T>(string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(assetPath);
		if ((object)textAsset == null)
		{
			Log.Error("[LevelProcess][GameConfigManager]ClientStaticSpawnSystem 无法获取编辑器配置文件!!,请检查路径:" + assetPath);
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			return JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
		}
		Log.Error("[LevelProcess][GameConfigManager]:  Load  Fail,at assetPath:" + assetPath);
		return null;
	}
}
