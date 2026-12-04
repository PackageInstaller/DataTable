#define LOG_WARNING
#define LOG_PUBLISH
using System;
using System.Collections.Generic;
using CSnap.Core;
using CSnap.Framework.PrefabPool;
using CSnap.Gameplay;
using CSnap.Math;
using CustomGamePlay;
using Entitas;
using Newtonsoft.Json;
using UnityEngine;
using cfg.common;

namespace CSnap.Client;

public class UnityAudioService : IAudioService, IUpdateableService, IService
{
	private bool sceneAudioInit;

	public Dictionary<string, Dictionary<int, GameObject>> AllAudioGameObject = new Dictionary<string, Dictionary<int, GameObject>>();

	public Dictionary<string, List<sceneAudioAreaData>> AllAudioAreaDataList = new Dictionary<string, List<sceneAudioAreaData>>();

	public Dictionary<(string, int), float> DelayDespawnAudioData = new Dictionary<(string, int), float>();

	public List<(string, int)> ClearDelayList = new List<(string, int)>();

	private Dictionary<string, string> allAudioServerState = new Dictionary<string, string>();

	private Dictionary<int, string> currentAudioState = new Dictionary<int, string>();

	private Dictionary<string, (string, string)> audioStateCompleteData = new Dictionary<string, (string, string)>();

	private World mWorld;

	private string audioEmitterPath = "Assets/GameRes/GameResMobile/Common/Prefab/AudioEmitter.prefab";

	private Dictionary<uint, InGameRoleVoiceDataManager> m_dicRoleAudioData;

	private InGameRoleVoiceDataManager m_GlobeVoiceData;

	private readonly Dictionary<long, InGameRoleVoiceDataManager> m_heroSkinVoiceCache = new Dictionary<long, InGameRoleVoiceDataManager>();

	private readonly Dictionary<(int heroId, int skinId, int triggerType), VoiceConfig?> m_voiceConfigCache = new Dictionary<(int, int, int), VoiceConfig>();

	private Dictionary<string, GameObject> m_NoConfAudioGameObject;

	private const int StepSoundCullingConfigId = 90100;

	private const int StepSoundFrequencyConfigId = 90150;

	private float _stepSoundCullingDistance;

	private float _stepSoundVelocityFactor = 1500f;

	public EServiceType ServiceType => World.GetServiceType("AudioService");

	public string ProfilerSampleName { get; }

	public bool EnableProfile { get; }

	public void InitAudioCfg(World world)
	{
		mWorld = world;
		OriginalSceneConfigRecord_Sound originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Sound>(world, EModuleCfgType.Sound);
		if (!originalSceneConfig.BeInit)
		{
			string export_SoundCfgClient = GameConfigManager.GetCurSingleGameConfigData(world).Export_SoundCfgClient;
			if (!string.IsNullOrEmpty(export_SoundCfgClient))
			{
				SoundConfig allSoundConfig = LoadConfigs<SoundConfig>(export_SoundCfgClient) as SoundConfig;
				originalSceneConfig.Init(allSoundConfig);
				CreateBattleAudio();
				sceneAudioInit = true;
			}
		}
	}

	public void DeInitAudio()
	{
		sceneAudioInit = false;
		ClearBattleAudio(mWorld);
	}

	public void PostEventByData(string eventName, string currentPlayName, string playAudioName, string stopAudioName, bool force = false)
	{
		audioStateCompleteData.set_Item(eventName, (playAudioName, stopAudioName));
		allAudioServerState.set_Item(eventName, currentPlayName);
		if (GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Sound>(mWorld, EModuleCfgType.Sound).BeInit && force)
		{
			PostAudioEvent(eventName, currentPlayName, force);
		}
	}

	private void PostSingleAudioEvent(string eventName, int audioUid, string currentPlayName, float3 pos, float3 scale)
	{
		GameObject value2;
		if (AllAudioGameObject.TryGetValue(eventName, out var value))
		{
			if (value.TryGetValue(audioUid, out value2))
			{
				if (currentAudioState.TryGetValue(audioUid, out var value3) && value3 == currentPlayName)
				{
					return;
				}
				currentAudioState.set_Item(audioUid, currentPlayName);
			}
			else
			{
				value2 = PreparationAudioEmitterTillGameOver(mWorld, pos);
				value2.name = "SceneAudio";
				value2.transform.localScale = scale.ToVector3();
				value.TryAdd(audioUid, value2);
			}
		}
		else
		{
			value2 = PreparationAudioEmitterTillGameOver(mWorld, pos);
			value2.name = "SceneAudio";
			value2.transform.localScale = scale.ToVector3();
			AllAudioGameObject.set_Item(eventName, new Dictionary<int, GameObject>());
			AllAudioGameObject.get_Item(eventName).TryAdd(audioUid, value2);
		}
		AudioManager.Instance.PostEvent(currentPlayName, value2);
	}

	private void DePostSingleAudioEvent(string eventName, int audioUid)
	{
		if (AllAudioGameObject.TryGetValue(eventName, out var value) && value.TryGetValue(audioUid, out var value2))
		{
			AudioManager.Instance.StopAllSoundOnEmitter(value2);
			(mWorld.GetService<IService>("NewPoolService") as PoolService).GetDefault().Release(value2);
			value.Remove(audioUid);
		}
	}

	private void PostAudioEvent(string eventName, string currentPlayName, bool force = false)
	{
		if (AllAudioAreaDataList.TryGetValue(eventName, out var value))
		{
			foreach (sceneAudioAreaData item in value)
			{
				if (!force && currentAudioState.TryGetValue(item.AudioUid, out var value2) && !(value2 == currentPlayName))
				{
					PostSingleAudioEvent(eventName, item.AudioUid, currentPlayName, item.Pos, item.Scale);
				}
			}
			return;
		}
		CSnapLogInstance.Warning("[UnityAudioService] this scene does not have Audio GameObject,eventName:" + eventName + " currentPlayName:" + currentPlayName);
	}

	private void UpdateSceneAudio()
	{
		if (!sceneAudioInit)
		{
			return;
		}
		Entity entity = PawnUtil.LocalRoleEntity(mWorld);
		if (entity == null)
		{
			return;
		}
		Vector3 playerPos = entity.GetComponent<TransformPositionComponent>().LogicPosition.ToVector3();
		OriginalSceneConfigRecord_Sound originalSceneConfig = GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Sound>(mWorld, EModuleCfgType.Sound);
		foreach (KeyValuePair<string, List<sceneAudioAreaData>> allAudioAreaData in AllAudioAreaDataList)
		{
			string key = allAudioAreaData.Key;
			foreach (sceneAudioAreaData item in allAudioAreaData.Value)
			{
				(string, int) key2 = (key, item.AudioUid);
				string value;
				(string, string) value2;
				if (IsPointInsideCube(playerPos, item.Pos.ToVector3(), item.Scale.ToVector3()))
				{
					if (!allAudioServerState.TryGetValue(key, out value))
					{
						if (!originalSceneConfig.event2DefaultName.TryGetValue(key, out value2))
						{
							Log.Error("[UnityAudioService] eventName:" + key + " has neither basic configuration nor server status, so how did he get the position and scale?");
							continue;
						}
						(value, _) = value2;
					}
					if (DelayDespawnAudioData.ContainsKey(key2))
					{
						DelayDespawnAudioData.Remove(key2);
					}
					PostSingleAudioEvent(key, item.AudioUid, value, item.Pos, item.Scale);
					continue;
				}
				if (item.StaticPoint)
				{
					return;
				}
				if (!AllAudioGameObject.TryGetValue(key, out var value3) || !value3.TryGetValue(item.AudioUid, out var value4))
				{
					continue;
				}
				if (!DelayDespawnAudioData.ContainsKey(key2))
				{
					DelayDespawnAudioData.Add(key2, 1f);
					if (!audioStateCompleteData.TryGetValue(key, out var value5))
					{
						if (!originalSceneConfig.event2DefaultName.TryGetValue(key, out value2))
						{
							Log.Error("[UnityAudioService] eventName:" + key + " has no close states Name Please Check?");
							continue;
						}
						value = value2.Item2;
					}
					else
					{
						value = value5.Item2;
					}
					if (currentAudioState.TryGetValue(item.AudioUid, out var value6) && value6 == value)
					{
						return;
					}
					currentAudioState.set_Item(item.AudioUid, value);
					AudioManager.Instance.PostEvent(value, value4);
				}
				else
				{
					DelayDespawnAudioData.get_Item(key2) -= Time.deltaTime;
				}
			}
		}
		foreach (KeyValuePair<(string, int), float> delayDespawnAudioDatum in DelayDespawnAudioData)
		{
			if (delayDespawnAudioDatum.Value <= 0f)
			{
				DePostSingleAudioEvent(delayDespawnAudioDatum.Key.Item1, delayDespawnAudioDatum.Key.Item2);
				ClearDelayList.Add(delayDespawnAudioDatum.Key);
			}
		}
		foreach (var clearDelay in ClearDelayList)
		{
			DelayDespawnAudioData.Remove(clearDelay);
		}
		ClearDelayList.Clear();
	}

	private bool IsPointInsideCube(Vector3 playerPos, Vector3 areaPos, Vector3 areaScale)
	{
		Vector3 vector = playerPos - areaPos;
		Vector3 vector2 = new Vector3(vector.x / areaScale.x, vector.y / areaScale.y, vector.z / areaScale.z);
		if (Mathf.Abs(vector2.x) <= 0.5f && Mathf.Abs(vector2.y) <= 0.5f)
		{
			return Mathf.Abs(vector2.z) <= 0.5f;
		}
		return false;
	}

	private IGameCfgScene LoadConfigs<T>(string assetPath) where T : IGameCfgScene
	{
		TextAsset textAsset = AssetFacade4Battle.LoadAsset<TextAsset>(assetPath);
		if ((object)textAsset == null)
		{
			Log.Error("[UnityAudioService]无法获取编辑器配置文件!!,请检查路径:" + assetPath);
			return null;
		}
		if (textAsset != null && textAsset.text != null)
		{
			return JsonConvert.DeserializeObject<T>(textAsset.text, new JsonSerializerSettings
			{
				TypeNameHandling = TypeNameHandling.Auto
			});
		}
		Log.Error("[UnityAudioService][Configs]: Load Fail,at assetPath:" + assetPath);
		return null;
	}

	private void CreateBattleAudio()
	{
		foreach (KeyValuePair<string, List<SoundConfigSingle>> event2Datum in GameConfigManager.GetOriginalSceneConfig<OriginalSceneConfigRecord_Sound>(mWorld, EModuleCfgType.Sound).event2Data)
		{
			foreach (SoundConfigSingle item in event2Datum.Value)
			{
				PreparationAudioAreaCheck(event2Datum.Key, item.audioUid, item.staticPoint, item.position.ToFloat3(), item.scale.ToFloat3());
			}
		}
	}

	private void ClearBattleAudio(World world)
	{
		if (world == null)
		{
			return;
		}
		PoolService poolService = world.GetService<IService>("NewPoolService") as PoolService;
		if (poolService != null)
		{
			foreach (KeyValuePair<string, Dictionary<int, GameObject>> item in AllAudioGameObject)
			{
				foreach (KeyValuePair<int, GameObject> item2 in item.Value)
				{
					AudioManager.Instance.StopAllSoundOnEmitter(item2.Value);
					poolService.GetDefault().Release(item2.Value);
				}
			}
			foreach (KeyValuePair<string, GameObject> item3 in m_NoConfAudioGameObject)
			{
				AudioManager.Instance.StopAllSoundOnEmitter(item3.Value);
				poolService.GetDefault().Release(item3.Value);
			}
		}
		CSnapLogInstance.Publish($"[UnityAudioService] ClearAllBattleAudio ClearGuideAudio poolService:{poolService != null}");
		AllAudioGameObject.Clear();
		allAudioServerState.Clear();
		currentAudioState.Clear();
		audioStateCompleteData.Clear();
		DelayDespawnAudioData.Clear();
		ClearDelayList.Clear();
		CollectionPool<Dictionary<string, GameObject>, KeyValuePair<string, GameObject>>.Release(m_NoConfAudioGameObject);
		m_NoConfAudioGameObject = null;
	}

	private void PreparationAudioAreaCheck(string eventName, int audioUid, bool staticPoint, float3 position, float3 scale)
	{
		sceneAudioAreaData item = new sceneAudioAreaData(audioUid, eventName, staticPoint, position, scale);
		if (AllAudioAreaDataList.TryGetValue(eventName, out var value))
		{
			value.Add(item);
			return;
		}
		AllAudioAreaDataList.set_Item(eventName, new List<sceneAudioAreaData> { item });
	}

	public void InitInGameVoice()
	{
		m_dicRoleAudioData = CollectionPool<Dictionary<uint, InGameRoleVoiceDataManager>, KeyValuePair<uint, InGameRoleVoiceDataManager>>.Get();
		m_GlobeVoiceData = GenericPool<InGameRoleVoiceDataManager>.Get();
		m_GlobeVoiceData.OnInit(null, 0u, 0u);
		m_heroSkinVoiceCache.Clear();
		m_voiceConfigCache.Clear();
		m_NoConfAudioGameObject = CollectionPool<Dictionary<string, GameObject>, KeyValuePair<string, GameObject>>.Get();
	}

	public void ClearInGameVoice()
	{
		if (m_dicRoleAudioData != null)
		{
			foreach (KeyValuePair<uint, InGameRoleVoiceDataManager> dicRoleAudioDatum in m_dicRoleAudioData)
			{
				dicRoleAudioDatum.Value.OnRelease();
				GenericPool<InGameRoleVoiceDataManager>.Release(dicRoleAudioDatum.Value);
			}
			CollectionPool<Dictionary<uint, InGameRoleVoiceDataManager>, KeyValuePair<uint, InGameRoleVoiceDataManager>>.Release(m_dicRoleAudioData);
			m_dicRoleAudioData = null;
		}
		if (m_heroSkinVoiceCache.Count > 0)
		{
			foreach (KeyValuePair<long, InGameRoleVoiceDataManager> item in m_heroSkinVoiceCache)
			{
				if (item.Value != null)
				{
					item.Value.OnRelease();
					GenericPool<InGameRoleVoiceDataManager>.Release(item.Value);
				}
			}
			m_heroSkinVoiceCache.Clear();
		}
		m_voiceConfigCache.Clear();
		if (m_GlobeVoiceData != null)
		{
			m_GlobeVoiceData.OnRelease();
			GenericPool<InGameRoleVoiceDataManager>.Release(m_GlobeVoiceData);
			m_GlobeVoiceData = null;
		}
	}

	public void Initialize()
	{
		AudioManager.Instance.StartUp();
		AudioManager.Instance.InitAkAudioListener();
		InitInGameVoice();
		InitGameConstConfig();
		InitVoiceConfigCache();
	}

	private void InitGameConstConfig()
	{
		TbGameConst tbGameConst = PbConfigManager.GetTables().TbGameConst;
		if (tbGameConst != null)
		{
			_stepSoundVelocityFactor = GetConfigFloatData(tbGameConst, 90150);
			_stepSoundCullingDistance = GetConfigFloatData(tbGameConst, 90100);
		}
	}

	public void PostInitialize()
	{
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.WEAPONCOMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.UIBATTLE);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.BATTLEHITMATERIAL);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.MUSICBATTLE);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.COMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.ENEMY_CYCLOPS_COMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.BATTLE_BUILD_COMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.ENEMY_CYCLOPS_GRE);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.ENEMY_CYCLOPS_ROC);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.BATTLE_COMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.TACTICALGEAR);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.TEMP);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.VOICE_BROADCAST_COMMON);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.CHARACTER_COMMON_MOVE);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.CHARACTER_COMMON_HIT);
		AudioManager.Instance.RequestLoadBankAsync(AudioSetting.WEAPON_BD);
	}

	public void PreShutdown()
	{
	}

	public void Shutdown()
	{
		AudioManager.Instance.AutoUnLoadBankAsync();
		ClearInGameVoice();
		DeInitAudio();
	}

	public void Reset()
	{
	}

	public void LoadBank(string bank)
	{
		AudioManager.Instance.LoadBank(bank);
	}

	public void UnLoadBank(string bank)
	{
		AudioManager.Instance.UnLoadBank(bank);
	}

	public object UpdateStepSound(World world, Entity entity)
	{
		float3 actualVelocity = entity.GetComponent<VelocityComponent, Game>().ActualVelocity;
		float num = math.length(new float2(actualVelocity.x, actualVelocity.z));
		if (!(num > 0.0001f))
		{
			return null;
		}
		PlayerMovementSubIntegralComponent component = entity.GetComponent<PlayerMovementSubIntegralComponent, Game>();
		if (component == null)
		{
			return null;
		}
		float constantCommandFrameInterval = world.ConstantCommandFrameInterval;
		component.StepSoundElapsedTime += 1000f * constantCommandFrameInterval;
		component.StepSoundUpdateIntervalTime = _stepSoundVelocityFactor / num;
		if (component.StepSoundElapsedTime >= component.StepSoundUpdateIntervalTime)
		{
			component.StepSoundElapsedTime = 0f;
			EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
			if (entityActor == null || !(entityActor is IAudioHandler audioHandler))
			{
				return null;
			}
			GameObject akGameObj = audioHandler.GetAkGameObj();
			if (CheckCullingDistance(akGameObj, _stepSoundCullingDistance))
			{
				return null;
			}
			int soundEffectIndex = 0;
			bool flag = CameraUtil.IsCameraOwnerEntity(world, entity.ID);
			AudioManager.EEntityType entityType = AudioManager.EEntityType.LocalPlayer;
			if (!flag)
			{
				entityType = (TeamUtils.IsLocalTeamMate(world, entity) ? AudioManager.EEntityType.Teammate : AudioManager.EEntityType.Enemy);
			}
			if (PawnUtil.IsRolePawn(entity))
			{
				soundEffectIndex = AudioSetting.GetPlayerSoundEffectIndex(world, entity);
			}
			Collider groundCollider = null;
			if (entityActor is IKinematicCharacterControllerProxy kinematicCharacterControllerProxy)
			{
				groundCollider = kinematicCharacterControllerProxy.GetGroundCollider();
			}
			AudioManager.Instance.PostPawnMoveEvent(world, akGameObj, groundCollider, soundEffectIndex, entityType);
			return null;
		}
		return null;
	}

	public object PostFireEvent(World world, Entity entity, string eventName, FAudioParam param)
	{
		return PostEvent(world, entity, eventName, param);
	}

	public object PostEvent(World world, Entity entity, string eventName)
	{
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor != null && entityActor is IAudioHandler audioHandler)
		{
			GameObject akGameObj = audioHandler.GetAkGameObj();
			if (akGameObj != null)
			{
				AudioManager.Instance.PostEvent(eventName, akGameObj);
				return akGameObj;
			}
		}
		return null;
	}

	public FAkGameObjParam MakeAkGameObjParam(FAudioParam audioParam)
	{
		return new FAkGameObjParam
		{
			Type = (EAkGameObjType)audioParam.AudioType,
			AudioAction = audioParam.AudioAction
		};
	}

	public object PostEvent(World world, Entity entity, string eventName, FAudioParam audioParam)
	{
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor != null && entityActor is IAudioHandler audioHandler)
		{
			FAkGameObjParam param = MakeAkGameObjParam(audioParam);
			AudioManager.EndOfEventCallback endOfEventCallback = null;
			GameObject akGameObj = audioHandler.GetAkGameObj(param, ref endOfEventCallback);
			if (akGameObj != null)
			{
				if (endOfEventCallback != null)
				{
					AudioManager.Instance.PostEvent(eventName, endOfEventCallback, akGameObj);
				}
				else
				{
					AudioManager.Instance.PostEvent(eventName, akGameObj);
				}
				return akGameObj;
			}
		}
		return null;
	}

	private bool CheckCullingDistance(GameObject akGameObj, float cullingDistance)
	{
		if (cullingDistance <= 0f)
		{
			return false;
		}
		if (akGameObj == null || Camera.main == null)
		{
			return true;
		}
		Vector3 position = Camera.main.transform.position;
		return Vector3.Distance(akGameObj.transform.position, position) >= cullingDistance;
	}

	private float GetConfigFloatData(TbGameConst tbGameConst, int configId)
	{
		if (tbGameConst == null)
		{
			return 0f;
		}
		GameConst gameConst = tbGameConst.Get(configId);
		if (gameConst != null)
		{
			return gameConst.FloatData;
		}
		Log.Error($"未在gameConst表中找到{configId}");
		return 0f;
	}

	public object PostEvent(World world, string eventName, float3 position)
	{
		GameObject gameObject = PreparationAudioEmitter(world, position);
		AudioManager.Instance.PostEvent(eventName, gameObject);
		return gameObject;
	}

	public object PostEvent(World world, string eventName, float3 position, float distance)
	{
		GameObject gameObject = PreparationAudioEmitter(world, position, distance);
		AudioManager.Instance.PostEvent(eventName, gameObject);
		return gameObject;
	}

	public void PostEventByUid(World world, string uid, string eventName, float3 position)
	{
		if (!m_NoConfAudioGameObject.TryGetValue(uid, out var value))
		{
			value = PreparationAudioEmitterTillGameOver(world, position);
		}
		value.name = eventName + "_" + uid;
		AudioManager.Instance.PostEvent(eventName, value);
		m_NoConfAudioGameObject.set_Item(uid, value);
	}

	public void DePostEventByUid(World world, string uid)
	{
		if (m_NoConfAudioGameObject.TryGetValue(uid, out var value))
		{
			(world.GetService<IService>("NewPoolService") as PoolService).GetDefault().Release(value);
			m_NoConfAudioGameObject.set_Item(uid, (GameObject)null);
		}
	}

	public void PostEvent(World world, string eventName, float3 position, string switchGroup, string materialName)
	{
		GameObject gameObj = PreparationAudioEmitter(world, position);
		AudioManager.Instance.SetSwitch(switchGroup, materialName, gameObj);
		AudioManager.Instance.PostEvent(eventName, gameObj);
	}

	public void PostGlobalVFXEvent(World world, string eventName)
	{
		AudioManager.Instance.PostVFXEvent(eventName);
	}

	public void PostBGMEvent(World world, string eventName)
	{
		AudioManager.Instance.PostBGMEvent(eventName);
	}

	public void StopAllSoundOnEmitter(World world, Entity entity)
	{
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (!(entityActor != null) || !(entityActor is IAudioHandler audioHandler))
		{
			return;
		}
		int akGameObjCount = audioHandler.GetAkGameObjCount();
		if (akGameObjCount == 1)
		{
			GameObject akGameObj = audioHandler.GetAkGameObj();
			AudioManager.Instance.StopAllSoundOnEmitter(akGameObj);
			return;
		}
		GameObject[] allAkGameObj = audioHandler.GetAllAkGameObj();
		if (allAkGameObj.Length != akGameObjCount)
		{
			Log.Error("[Audio] 警告: AkGameObj数量与实际的数组不一致，可能是prefab问题");
		}
		for (int i = 0; i < allAkGameObj.Length; i++)
		{
			AudioManager.Instance.StopAllSoundOnEmitter(allAkGameObj[i]);
		}
	}

	public GameObject PreparationAudioEmitter(World world, float3 position, float duration = 1f)
	{
		GameObject gameObject = null;
		Vector3 position2 = position.ToVector3();
		PoolService obj = world.GetService<IService>("NewPoolService") as PoolService;
		gameObject = obj.GetDefault().Spawn(audioEmitterPath, null).GetGameObject();
		gameObject.transform.position = position2;
		AkUnitySoundEngine.SetObjectPosition(gameObject, gameObject.transform);
		obj.GetDefault().Release(gameObject, duration);
		return gameObject;
	}

	public GameObject PreparationAudioEmitterTillGameOver(World world, float3 position)
	{
		Vector3 position2 = position.ToVector3();
		GameObject gameObject = (world.GetService<IService>("NewPoolService") as PoolService).GetDefault().Spawn(audioEmitterPath, null).GetGameObject();
		gameObject.transform.position = position2;
		AkUnitySoundEngine.SetObjectPosition(gameObject, gameObject.transform);
		return gameObject;
	}

	public void SetRTPCValue(World world, Entity entity, string rtpcName, float value)
	{
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor != null && entityActor is IAudioHandler audioHandler)
		{
			GameObject akGameObj = audioHandler.GetAkGameObj();
			AudioManager.Instance.SetRTPCValue(rtpcName, value, akGameObj);
		}
	}

	public void Update(float deltaTime)
	{
		if (m_dicRoleAudioData != null)
		{
			foreach (KeyValuePair<uint, InGameRoleVoiceDataManager> dicRoleAudioDatum in m_dicRoleAudioData)
			{
				dicRoleAudioDatum.Value.OnUpdate(deltaTime);
			}
		}
		if (m_GlobeVoiceData != null)
		{
			m_GlobeVoiceData.OnUpdate(deltaTime);
		}
		if (m_heroSkinVoiceCache.Count > 0)
		{
			foreach (KeyValuePair<long, InGameRoleVoiceDataManager> item in m_heroSkinVoiceCache)
			{
				item.Value?.OnUpdate(deltaTime);
			}
		}
		UpdateSceneAudio();
		AudioManager.Instance.MonoUpdate(deltaTime);
	}

	public void ReloadInGameVoiceConfig()
	{
		m_voiceConfigCache.Clear();
		m_GlobeVoiceData?.ReloadVoiceConfig();
		if (m_dicRoleAudioData == null)
		{
			return;
		}
		foreach (KeyValuePair<uint, InGameRoleVoiceDataManager> dicRoleAudioDatum in m_dicRoleAudioData)
		{
			dicRoleAudioDatum.Value?.ReloadVoiceConfig();
		}
		if (m_heroSkinVoiceCache.Count <= 0)
		{
			return;
		}
		foreach (KeyValuePair<long, InGameRoleVoiceDataManager> item in m_heroSkinVoiceCache)
		{
			item.Value?.ReloadVoiceConfig();
		}
	}

	public void EnableVoiceDebugLog(bool enable)
	{
		InGameRoleVoiceDataManager.SetDebugLogging(enable);
	}

	public void PostVoice(World world, uint roleEntityId, int cfgId, int type)
	{
		bool flag = false;
		if (roleEntityId == 0)
		{
			flag = ((cfgId == 0) ? m_GlobeVoiceData.PlayByType(type) : m_GlobeVoiceData.PlayByCfgId(cfgId));
			return;
		}
		if (m_dicRoleAudioData.TryGetValue(roleEntityId, out var value))
		{
			flag = ((cfgId != 0) ? value.PlayByCfgId(cfgId) : value.PlayByType(type));
			return;
		}
		Entity entity = world.GetEntity(roleEntityId);
		if (entity != null)
		{
			RoleAvatarInfoComponent component = entity.GetComponent<RoleAvatarInfoComponent, Game>();
			if (component != null)
			{
				value = GenericPool<InGameRoleVoiceDataManager>.Get();
				value.OnInit(world, roleEntityId, component.m_PlayerRoleId);
				m_dicRoleAudioData.set_Item(roleEntityId, value);
				flag = ((cfgId != 0) ? value.PlayByCfgId(cfgId) : value.PlayByType(type));
			}
		}
	}

	public bool TryGetVoiceConfigByHeroSkin(int heroId, int skinId, int triggerType, out VoiceConfig voiceConfig)
	{
		voiceConfig = ResolveVoiceConfigByHeroSkin(heroId, skinId, triggerType);
		return voiceConfig != null;
	}

	public bool TryGetVoiceEventByHeroSkin(int heroId, int skinId, int triggerType, out string eventName)
	{
		if (TryGetVoiceConfigByHeroSkin(heroId, skinId, triggerType, out var voiceConfig) && voiceConfig != null)
		{
			eventName = voiceConfig.Voice;
			return !string.IsNullOrEmpty(eventName);
		}
		eventName = string.Empty;
		return false;
	}

	public bool PlayVoiceByHeroSkin(int heroId, int skinId, int triggerType, World world, uint entityId, int perspectiveMask = 1)
	{
		if (heroId <= 0)
		{
			return false;
		}
		VoiceConfig voiceConfig = ResolveVoiceConfigByHeroSkin(heroId, skinId, triggerType);
		if (voiceConfig == null)
		{
			return false;
		}
		uint cameraOwnerEntityID = CameraUtil.GetCameraOwnerEntityID(world);
		(bool, bool)? tuple = EvaluateTargetFiltersWithPriority(world, voiceConfig, entityId, cameraOwnerEntityID);
		if (tuple.HasValue)
		{
			if (!tuple.Value.Item1)
			{
				return false;
			}
			InGameRoleVoiceDataManager heroSkinVoiceManager = GetHeroSkinVoiceManager(world, entityId, heroId, skinId);
			heroSkinVoiceManager.SetOverrideSkin(skinId);
			return heroSkinVoiceManager.PlayByCfgId(useThirdPersonEvent: tuple.Value.Item2 && !string.IsNullOrEmpty(voiceConfig.Voice3P), cfgId: voiceConfig.Id);
		}
		if (!ShouldPlayForPerspective(voiceConfig, perspectiveMask))
		{
			return false;
		}
		InGameRoleVoiceDataManager heroSkinVoiceManager2 = GetHeroSkinVoiceManager(world, entityId, heroId, skinId);
		heroSkinVoiceManager2.SetOverrideSkin(skinId);
		return heroSkinVoiceManager2.PlayByCfgId(useThirdPersonEvent: perspectiveMask == 2 && !string.IsNullOrEmpty(voiceConfig.Voice3P), cfgId: voiceConfig.Id);
	}

	private InGameRoleVoiceDataManager GetHeroSkinVoiceManager(World world, uint entityId, int heroId, int skinId)
	{
		if (m_dicRoleAudioData != null && m_dicRoleAudioData.TryGetValue(entityId, out var value))
		{
			return value;
		}
		if (!m_heroSkinVoiceCache.TryGetValue(entityId, out var value2))
		{
			value2 = GenericPool<InGameRoleVoiceDataManager>.Get();
			value2.OnInit(world, entityId, (uint)heroId);
			value2.SetOverrideSkin(skinId);
			m_heroSkinVoiceCache.set_Item((long)entityId, value2);
		}
		return value2;
	}

	private static long ComposeHeroSkinKey(int heroId, int skinId)
	{
		return (long)(((ulong)(uint)heroId << 32) | (uint)skinId);
	}

	private VoiceConfig? ResolveVoiceConfigByHeroSkin(int heroId, int skinId, int triggerType)
	{
		(int, int, int) key = (heroId, skinId, triggerType);
		(int, int, int) key2 = (heroId, 0, triggerType);
		if (m_voiceConfigCache.TryGetValue(key, out VoiceConfig value))
		{
			return value;
		}
		if (m_voiceConfigCache.TryGetValue(key2, out VoiceConfig value2))
		{
			return value2;
		}
		Log.Error($"[Voice][ResolveVoiceConfigByHeroSkin] 未命中缓存 heroId={heroId} skinId={skinId} triggerType={triggerType}  请检查VoiceConfig配置表");
		return null;
	}

	public void InitVoiceConfigCache()
	{
		m_voiceConfigCache.Clear();
		TbVoiceConfig tbVoiceConfig = PbConfigManager.GetTables().TbVoiceConfig;
		for (int i = 0; i < tbVoiceConfig.DataList.Count; i++)
		{
			VoiceConfig voiceConfig = tbVoiceConfig.DataList.get_Item(i);
			if (voiceConfig != null)
			{
				(int, int, int) key = (voiceConfig.HeroID, voiceConfig.SkinID, voiceConfig.TriggerType);
				m_voiceConfigCache.set_Item(key, voiceConfig);
			}
		}
	}

	private static bool ShouldPlayForPerspective(VoiceConfig cfg, int perspectiveMask)
	{
		int voicetype = cfg.Voicetype;
		bool flag = (perspectiveMask & 1) != 0;
		bool flag2 = (perspectiveMask & 2) != 0;
		return voicetype switch
		{
			0 => flag | flag2, 
			1 => flag, 
			2 => flag2, 
			_ => flag | flag2, 
		};
	}

	public void PostKillVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 3);
	}

	public void PostDeadVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 5);
	}

	public void PostRespawnVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 6);
	}

	public void PostWinVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 4);
	}

	public bool PostVoiceEx(World world, uint roleEntityId, VoiceType voiceType)
	{
		if (world == null)
		{
			return false;
		}
		Entity entity = world.GetEntity(roleEntityId);
		if (entity == null)
		{
			return false;
		}
		RoleAndWeaponSkinComponent component = entity.GetComponent<RoleAndWeaponSkinComponent, Game>();
		RoleAvatarInfoComponent component2 = entity.GetComponent<RoleAvatarInfoComponent, Game>();
		if (component == null || component2 == null)
		{
			return false;
		}
		int perspectiveMask = (CameraUtil.IsCameraOwnerEntity(world, entity.ID) ? 1 : 2);
		return PlayVoiceByHeroSkin((int)component2.m_PlayerRoleId, component.RoleSkinId, (int)voiceType, world, entity.ID, perspectiveMask);
	}

	public void PostRoleEnterStageVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 8);
	}

	public void PostRoleAbilityVoice(World world, uint roleEntityId, int cfgId = 0)
	{
		PostVoice(world, roleEntityId, cfgId, 8);
	}

	public void PostInterruptVoice(World world, uint roleEntityId = 0u)
	{
		InGameRoleVoiceDataManager value;
		if (roleEntityId == 0)
		{
			m_GlobeVoiceData.Stop();
		}
		else if (m_dicRoleAudioData.TryGetValue(roleEntityId, out value))
		{
			value.Stop();
		}
	}

	public uint PostEvent_u(World world, Entity entity, string eventName)
	{
		EntityActor entityActor = world.GetEntityActor<IEntityActor>(entity) as EntityActor;
		if (entityActor != null && entityActor is IAudioHandler audioHandler)
		{
			GameObject akGameObj = audioHandler.GetAkGameObj();
			return AudioManager.Instance.PostEvent(eventName, akGameObj);
		}
		return 0u;
	}

	public uint PostEvent_u(World world, string eventName, float3 position)
	{
		GameObject gameObj = PreparationAudioEmitter(world, position);
		return AudioManager.Instance.PostEvent(eventName, gameObj);
	}

	public void StopPlayingID(uint playingId)
	{
		AudioManager.Instance.StopPlayingID(playingId);
	}

	public bool CheckInAudioTagSpace(World world, EAudioTag tag, Entity entity)
	{
		return MonoSingleton<TriggerClientManager>.Instance.CheckInAudioTagInteract(world, (EClientInteractAudioTag)tag, entity);
	}

	public bool IsEnable()
	{
		throw new NotImplementedException();
	}

	public void SetEnable(bool value)
	{
		throw new NotImplementedException();
	}

	private (bool play, bool use3PEvent)? EvaluateTargetFiltersWithPriority(World world, VoiceConfig cfg, uint voiceOwnerId, uint localEntityId)
	{
		List<int> targetFilters = cfg.TargetFilters;
		bool flag = targetFilters != null && targetFilters.Count > 0 && targetFilters.get_Item(0) > 0;
		bool flag2 = targetFilters != null && targetFilters.Count > 1 && targetFilters.get_Item(1) > 0;
		if (!flag && !flag2)
		{
			return null;
		}
		List<Entity> list = CollectionPool<List<Entity>, Entity>.Get();
		try
		{
			if (flag)
			{
				TargetFilterContext targetFilterContext = BuildVoiceFilterContext(world, voiceOwnerId);
				TargetFilterUtils.GetEntityWithFilterPrefab(world, targetFilters.get_Item(0), targetFilterContext, list);
				if (ContainsEntityId(list, localEntityId))
				{
					return (true, false);
				}
			}
			else if (localEntityId == voiceOwnerId)
			{
				return null;
			}
			if (flag2)
			{
				list.Clear();
				TargetFilterContext targetFilterContext2 = BuildVoiceFilterContext(world, voiceOwnerId);
				TargetFilterUtils.GetEntityWithFilterPrefab(world, targetFilters.get_Item(1), targetFilterContext2, list);
				if (ContainsEntityId(list, localEntityId) && localEntityId != voiceOwnerId)
				{
					return (true, true);
				}
			}
			return (false, false);
		}
		finally
		{
			CollectionPool<List<Entity>, Entity>.Release(list);
		}
	}

	private static TargetFilterContext BuildVoiceFilterContext(World world, uint voiceOwnerId)
	{
		return new TargetFilterContext(world, voiceOwnerId, voiceOwnerId);
	}

	private static bool ContainsEntityId(List<Entity> entities, uint entityId)
	{
		for (int i = 0; i < entities.Count; i++)
		{
			if (entities.get_Item(i) != null && entities.get_Item(i).ID == entityId)
			{
				return true;
			}
		}
		return false;
	}
}
