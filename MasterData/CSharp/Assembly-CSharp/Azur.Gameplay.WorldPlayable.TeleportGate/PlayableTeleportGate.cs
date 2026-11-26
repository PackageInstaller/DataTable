using System;
using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.Graph.Blueprint;
using Azur.Gameplay.Log;
using Azur.Gameplay.World.WorldInteract;
using Gameplay.Tools.RailEditor;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable.TeleportGate;

public class PlayableTeleportGate : IUpdatablePlayableModule, IPlayableModule, IClass
{
	private PlayableUnit m_PlayableUnit;

	private PlayableMonsterWaveComponent m_MonsterWaveComponent;

	public ETeleportGateGameState CurrentState;

	private ETeleportGateConditionType m_Condition;

	private EPetPuzzleType m_PetPuzzleType;

	private EDamageElementalType m_DamageElementType;

	private int m_InteractConfigId;

	private string m_TagGate;

	private string m_TagMonster;

	private string m_GateUnlockTimeline;

	private string m_GatePuzzleTimeline;

	private string m_RailConfigPath;

	private int m_RailIndex;

	private int m_ActiveRailId = -1;

	private RailConfig m_RailConfig;

	private AssetOperation m_RailConfigLoadOperation;

	private EntityHandle m_PlayerEntity;

	private List<PlayableObjectBase> m_EnemyGroups = new List<PlayableObjectBase>();

	private bool m_IsWaveRunning;

	private readonly List<PlayableObjectBase> m_BulletObjects = new List<PlayableObjectBase>(4);

	private const string C_TAG_BULLET = "BULLET";

	private const string C_TAG_INTER = "INTER";

	private Transform m_FollowEntityTransform;

	private Transform m_FollowEntityOriginalParent;

	private const string SCENE_ENVMAP_SHADER_NAME = "Lens Render Pipeline/Scene_EnvMap";

	private static readonly int s_CubemapPropertyId = Shader.PropertyToID("_CubeMap");

	private static readonly int s_NightCubemapPropertyId = Shader.PropertyToID("_NightCubeMap");

	private static readonly int s_RotationPropertyId = Shader.PropertyToID("_Rotation");

	private readonly Dictionary<string, string> m_Tag2CubemapPath = new Dictionary<string, string>(4);

	private readonly Dictionary<string, string> m_Tag2NightCubemapPath = new Dictionary<string, string>(4);

	private readonly Dictionary<string, Cubemap> m_Tag2Cubemap = new Dictionary<string, Cubemap>(4);

	private readonly Dictionary<string, Cubemap> m_Tag2NightCubemap = new Dictionary<string, Cubemap>(4);

	private readonly Dictionary<string, float> m_Tag2Rotation = new Dictionary<string, float>(4);

	private readonly List<AssetOperation> m_CubemapLoadOperations = new List<AssetOperation>(4);

	private readonly HashSet<string> m_LoadingTags = new HashSet<string>(4);

	private readonly List<PlayableObjectBase> m_GateObjects = new List<PlayableObjectBase>(4);

	private MaterialPropertyBlock m_PropertyBlock;

	public Action<PlayableObjectBase> OnGateCreated;

	public Action OnEnemyClear;

	public Action<DamageRecord> OnDamageSuccess;

	public Action<DamageRecord> OnDamageElementFalse;

	public Action<int> OnConfirmTransport;

	public Action OnRailCompleted;

	public Action OnRailStart;

	public bool isUnique => true;

	public uint objIndex { get; set; }

	public int version { get; set; }

	PlayableUnit IPlayableModule.playableUnit
	{
		get
		{
			return m_PlayableUnit;
		}
		set
		{
			m_PlayableUnit = value;
		}
	}

	public void OnCreate()
	{
	}

	public void OnReset()
	{
		CleanUpModuleState();
		DisposeCubemapResources();
	}

	public void OnPlayableStart()
	{
	}

	public void OnPlayableStop()
	{
	}

	public void OnRenderUpdate(float deltaTime)
	{
	}

	public void OnUpdate(float deltaTime)
	{
	}

	public void OnWorldUpdate(float deltaTime)
	{
		if (m_IsWaveRunning)
		{
			m_MonsterWaveComponent.UpdateSpawning(deltaTime);
		}
	}

	public void RegisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void RegisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void UnregisterOnStartEvent(Action<IPlayableModule> cb)
	{
	}

	public void UnregisterOnStopEvent(Action<IPlayableModule, bool> cb)
	{
	}

	public void Init(TeleportGateInitData initData)
	{
		m_PetPuzzleType = initData.petPuzzleType;
		m_DamageElementType = initData.damageElementType;
		m_InteractConfigId = initData.interactId;
		m_TagGate = initData.tagGate;
		m_TagMonster = initData.tagMonster;
		m_GateUnlockTimeline = initData.gateUnlockTimeline;
		m_GatePuzzleTimeline = initData.gatePuzzleTimeline;
		InitState(initData.condition);
		foreach (KeyValuePair<int, PlayableObjectBase> item in m_PlayableUnit.playableObjectDic)
		{
			PlayableObjectBase value = item.Value;
			if (value.tag.Contains(m_TagGate, StringComparison.OrdinalIgnoreCase))
			{
				m_GateObjects.Add(value);
				value.RegisterInstanceCreateCallback(OnGateEntityCreated, invokeCallbackIfCreated: true);
			}
			if (value.tag == "BULLET" || value.tag == "INTER")
			{
				m_BulletObjects.Add(value);
				value.RegisterInstanceCreateCallback(OnBulletInstanceCreated, invokeCallbackIfCreated: true);
			}
		}
		InitCubemap(initData.cubemapConfig);
	}

	private void InitState(ETeleportGateConditionType condition)
	{
		bool flag = m_PlayableUnit.IsFinish();
		CurrentState = (flag ? ETeleportGateGameState.Transport : ETeleportGateGameState.Locked);
		if (CurrentState == ETeleportGateGameState.Transport)
		{
			return;
		}
		m_Condition = condition;
		if (m_Condition == ETeleportGateConditionType.None && CurrentState == ETeleportGateGameState.Locked)
		{
			CurrentState = ETeleportGateGameState.PetPuzzle;
		}
		else if (m_Condition == ETeleportGateConditionType.Monster)
		{
			m_EnemyGroups = m_PlayableUnit.TryGetPlayableObjects(m_TagMonster);
			if (m_EnemyGroups == null || m_EnemyGroups.Count == 0)
			{
				MJLog.LogError("[TeleportGate] Enemy config is null!", ELogModule.Playable);
			}
			AzurCollectionPool<List<int>, int>.Get(out var value);
			AzurCollectionPool<List<float>, float>.Get(out var value2);
			foreach (PlayableObjectBase enemyGroup in m_EnemyGroups)
			{
				value.Add(enemyGroup.id);
				value2.Add(3f);
			}
			PlayableMonsterWaveInitData initData = new PlayableMonsterWaveInitData
			{
				playableUnitName = "TeleportGate",
				monsterGroupIdList = value,
				monsterSpawnIntervals = value2,
				onEnemyGroupCreated = OnEnemyGroupCreated,
				onAllWaveEnemyDying = OnAllWaveEnemyDying,
				onEnemyRemoved = OnEnemyRemoved
			};
			m_MonsterWaveComponent = m_PlayableUnit.AddComponent<PlayableMonsterWaveComponent>();
			if (m_MonsterWaveComponent.Initialize(initData))
			{
				m_IsWaveRunning = true;
				m_MonsterWaveComponent.StartSpawning();
				AzurCollectionPool<List<int>, int>.Release(value);
				AzurCollectionPool<List<float>, float>.Release(value2);
			}
			else
			{
				MJLog.LogError("[TeleportGate] MonsterWaveComponent init failed.", ELogModule.Playable);
			}
		}
		else if (m_Condition != ETeleportGateConditionType.Puzzle)
		{
			_ = m_Condition;
			_ = 3;
		}
	}

	private void OnGateEntityCreated(AzurUnitInstanceComponentBase compBase)
	{
		if (compBase == null || compBase.belongObject == null || !compBase.belongObject.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		WorldItemEntity entity = entityHandle.GetEntity<WorldItemEntity>();
		if (entity == null)
		{
			return;
		}
		entity.SetUpdatePriority(enable: true);
		WorldUnitInstanceComponent obj = compBase as WorldUnitInstanceComponent;
		if (entity.GetSystem<WorldPuzzleSystem>() == null)
		{
			entity.AddSystem(ClassManager.Get<WorldPuzzleSystem>());
		}
		if (entity.GetSystem<WorldTimelineSystem>() == null)
		{
			entity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
		}
		obj.belongObject.AddComponent<PlayableObjectPerformComponent>();
		if (m_PetPuzzleType == EPetPuzzleType.Communication)
		{
			entityHandle.GetEntity<AliveEntity>().data.gameplayTagContainer.AddTag("Puzzle.Communication");
		}
		entity.handler.onPuzzleDamageHandler -= OnPuzzleTakenDamage;
		entity.handler.onPuzzleDamageHandler += OnPuzzleTakenDamage;
		if (CurrentState == ETeleportGateGameState.PetPuzzle)
		{
			OpenSkillTrigger(entityHandle);
		}
		else
		{
			CloseSkillTrigger(entityHandle);
			if (CurrentState != ETeleportGateGameState.PetPuzzle)
			{
				SetPuzzleInteractActive(isActive: false);
			}
		}
		OnGateCreated?.Invoke(compBase.belongObject);
	}

	private void OnBulletInstanceCreated(AzurUnitInstanceComponentBase compBase)
	{
		if (compBase != null && compBase.belongObject != null)
		{
			PlayableObjectSpawner belongObject = compBase.belongObject;
			AzurWorld.AOI.SetNeedRefreshPos(belongObject.GetAoiItemSid(), needRefreshPos: true);
		}
	}

	private void CloseSkillTrigger(EntityHandle gateEntity)
	{
		WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
		worldPuzzleOperateArgs.operateType = EWorldPuzzleOperateType.CloseSkillTrigger;
		gateEntity.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
		worldPuzzleOperateArgs.Free();
	}

	private void OpenSkillTrigger(EntityHandle entityHandle)
	{
		WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
		worldPuzzleOperateArgs.operateType = EWorldPuzzleOperateType.OpenSkillTrigger;
		entityHandle.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
		worldPuzzleOperateArgs.Free();
	}

	private void SetPuzzleInteractActive(bool isActive)
	{
		foreach (PlayableObjectBase gateObject in m_GateObjects)
		{
			if (gateObject.TryGetWorldEntity(out var entityHandle))
			{
				WorldPuzzleOperateArgs worldPuzzleOperateArgs = ClassManager.Get<WorldPuzzleOperateArgs>();
				worldPuzzleOperateArgs.operateType = (isActive ? EWorldPuzzleOperateType.EnablePuzzleInteract : EWorldPuzzleOperateType.DisablePuzzleInteract);
				entityHandle.entity.Transmit(ETransmitType.PuzzleOperate, worldPuzzleOperateArgs);
				worldPuzzleOperateArgs.Free();
			}
		}
	}

	private void OnPuzzleTakenDamage(VarList varList)
	{
		DamageRecord damageRecord = varList.GetObject(0) as DamageRecord;
		switch ((EPuzzleTakeDamageResult)varList.GetInt(1))
		{
		case EPuzzleTakeDamageResult.Success:
		{
			if (CurrentState != ETeleportGateGameState.PetPuzzle)
			{
				break;
			}
			EntityHandle targetEntity = damageRecord.TargetEntity;
			if (targetEntity != null && targetEntity.GetEntity<WorldItemEntity>() != null)
			{
				WorldItemEntity entity = targetEntity.GetEntity<WorldItemEntity>();
				AzurWorld.PuzzleMgr.SaveSuccessData(entity.data.worldMapId);
			}
			if (m_PlayableUnit.isRunning)
			{
				CurrentState = ETeleportGateGameState.Transport;
				OnDamageSuccess?.Invoke(damageRecord);
				SetPuzzleInteractActive(isActive: false);
				break;
			}
			PlayableUnitHelper.TryStartPlayable(m_PlayableUnit, (PlayableUnit pUnit) =>
			{
				CurrentState = ETeleportGateGameState.Transport;
				OnDamageSuccess?.Invoke(damageRecord);
				SetPuzzleInteractActive(isActive: false);
			});
			break;
		}
		case EPuzzleTakeDamageResult.ElementTypeError:
			OnDamageElementFalse?.Invoke(damageRecord);
			break;
		}
	}

	public void AddGateInteract(string tag)
	{
		foreach (PlayableObjectBase obj in m_GateObjects)
		{
			if (!(obj.tag == tag) || !obj.TryGetWorldEntity(out var entityHandle))
			{
				continue;
			}
			WorldInteractObject worldInteractObject = AzurWorld.InteractMgr.AddInteractByConfigId(entityHandle, m_InteractConfigId);
			if (worldInteractObject != null)
			{
				worldInteractObject.GetData().playAnimation = true;
				worldInteractObject.SetInteractionAction(() =>
				{
					OnInteractGate(obj.id);
				});
			}
		}
	}

	private void OnInteractGate(int objIndex)
	{
		if (!AzurWorld.playerMgr.myPlayerData.GetPlayerIsInRidingFlow())
		{
			OnConfirmTransport?.Invoke(objIndex);
		}
	}

	private void PlayGateTimeline(string timelineName, PlayableObjectBase pObjectBase, Action onFinishCallback = null)
	{
		PlayableObjectPerformComponent playableObjectPerformComponent = pObjectBase?.GetComponent<PlayableObjectPerformComponent>();
		if (playableObjectPerformComponent == null)
		{
			MJLog.LogError("[TeleportGate] object:{0} doesn't have perform component", pObjectBase.id, ELogModule.Playable);
		}
		playableObjectPerformComponent.SetData(timelineName, null, onFinishCallback);
		playableObjectPerformComponent.OnStartInput(0f);
	}

	private void JumpToTimelineStart(string timelineName, PlayableObjectBase pObjectBase)
	{
		PlayableObjectPerformComponent playableObjectPerformComponent = pObjectBase?.GetComponent<PlayableObjectPerformComponent>();
		if (playableObjectPerformComponent == null)
		{
			MJLog.LogError("[TeleportGate] object:{0} doesn't have perform component", pObjectBase.id, ELogModule.Playable);
		}
		playableObjectPerformComponent.SetData(timelineName);
		playableObjectPerformComponent.OnJumpStartInput();
	}

	private void OnEnemyGroupCreated(EnemyGroupInstanceComponent enemyGroupInstanceComponent)
	{
	}

	private void OnAllWaveEnemyDying()
	{
		m_IsWaveRunning = false;
		if (CurrentState == ETeleportGateGameState.Transport)
		{
			return;
		}
		CurrentState = ETeleportGateGameState.PetPuzzle;
		bool hasActivatedInteract = false;
		foreach (PlayableObjectBase g in m_GateObjects)
		{
			if (!g.TryGetWorldEntity(out var _))
			{
				continue;
			}
			PlayGateTimeline(m_GateUnlockTimeline, g, () =>
			{
				JumpToTimelineStart(m_GatePuzzleTimeline, g);
				if (!hasActivatedInteract)
				{
					hasActivatedInteract = true;
					SetPuzzleInteractActive(isActive: true);
				}
			});
		}
		OnEnemyClear?.Invoke();
	}

	private void OnEnemyRemoved(EnemyGroupUnit enemyGroupUnit, int index)
	{
	}

	public void InitCubemap(List<TeleportGateCubemapArgs> cubemapArgs)
	{
		if (cubemapArgs == null || cubemapArgs.Count == 0)
		{
			return;
		}
		if (m_PlayableUnit == null)
		{
			MJLog.LogError("[PlayableTeleportGate] InitCubemap失败,m_PlayableUnit为空", ELogModule.Playable);
		}
		else
		{
			if (m_Tag2CubemapPath.Count > 0)
			{
				return;
			}
			for (int i = 0; i < cubemapArgs.Count; i++)
			{
				TeleportGateCubemapArgs teleportGateCubemapArgs = cubemapArgs.get_Item(i);
				if (teleportGateCubemapArgs == null)
				{
					continue;
				}
				string tag = teleportGateCubemapArgs.tag;
				string value = teleportGateCubemapArgs.assetPath?.value;
				if (!string.IsNullOrEmpty(tag) && !string.IsNullOrEmpty(value))
				{
					m_Tag2CubemapPath.set_Item(tag, value);
					m_Tag2Rotation.set_Item(tag, teleportGateCubemapArgs.rotation?.value ?? 0f);
					string value2 = teleportGateCubemapArgs.nightAssetPath?.value;
					if (!string.IsNullOrEmpty(value2))
					{
						m_Tag2NightCubemapPath.set_Item(tag, value2);
					}
				}
			}
		}
	}

	private void OnCubemapLoaded(string tag, AssetOperation operation)
	{
		if (operation.Success)
		{
			Cubemap asset = operation.GetAsset<Cubemap>();
			if ((object)asset != null)
			{
				m_Tag2Cubemap.set_Item(tag, asset);
				for (int i = 0; i < m_GateObjects.Count; i++)
				{
					PlayableObjectBase playableObjectBase = m_GateObjects.get_Item(i);
					if (playableObjectBase != null && playableObjectBase.tag == tag)
					{
						TryApplyCubemap(playableObjectBase);
					}
				}
				return;
			}
		}
		m_Tag2CubemapPath.TryGetValue(tag, out var value);
		MJLog.LogError("[PlayableTeleportGate] 加载Cubemap失败,tag:{0},路径:{1}", tag, value, ELogModule.Playable);
	}

	private void OnNightCubemapLoaded(string tag, AssetOperation operation)
	{
		if (operation.Success)
		{
			Cubemap asset = operation.GetAsset<Cubemap>();
			if ((object)asset != null)
			{
				m_Tag2NightCubemap.set_Item(tag, asset);
				for (int i = 0; i < m_GateObjects.Count; i++)
				{
					PlayableObjectBase playableObjectBase = m_GateObjects.get_Item(i);
					if (playableObjectBase != null && playableObjectBase.tag == tag)
					{
						TryApplyCubemap(playableObjectBase);
					}
				}
				return;
			}
		}
		m_Tag2NightCubemapPath.TryGetValue(tag, out var value);
		MJLog.LogError("[PlayableTeleportGate] 加载夜晚Cubemap失败,tag:{0},路径:{1}", tag, value, ELogModule.Playable);
	}

	public void LoadCubemapAndApply(PlayableObjectBase playableObject)
	{
		if (playableObject == null)
		{
			return;
		}
		string tag = playableObject.tag;
		if (string.IsNullOrEmpty(tag) || !m_Tag2CubemapPath.ContainsKey(tag))
		{
			return;
		}
		if (m_Tag2Cubemap.ContainsKey(tag))
		{
			TryApplyCubemap(playableObject);
			return;
		}
		if (!m_GateObjects.Contains(playableObject))
		{
			m_GateObjects.Add(playableObject);
		}
		StartLoadCubemapForTag(tag);
	}

	private void StartLoadCubemapForTag(string tag)
	{
		if (m_LoadingTags.Contains(tag))
		{
			return;
		}
		m_LoadingTags.Add(tag);
		if (m_Tag2CubemapPath.TryGetValue(tag, out var value))
		{
			AssetOperation item = AssetManager.Instance.LoadAssetAsync<Cubemap>(value, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				OnCubemapLoaded(tag, operation);
			}, LoadPriority.High);
			m_CubemapLoadOperations.Add(item);
		}
		if (m_Tag2NightCubemapPath.TryGetValue(tag, out var value2))
		{
			AssetOperation item2 = AssetManager.Instance.LoadAssetAsync<Cubemap>(value2, EAssetOperationModule.World, (AssetOperation operation) =>
			{
				OnNightCubemapLoaded(tag, operation);
			}, LoadPriority.High);
			m_CubemapLoadOperations.Add(item2);
		}
	}

	public void TryApplyCubemap(PlayableObjectBase playableObject)
	{
		if (playableObject == null)
		{
			return;
		}
		string tag = playableObject.tag;
		if (string.IsNullOrEmpty(tag) || !m_Tag2Cubemap.TryGetValue(tag, out var value) || value == null)
		{
			return;
		}
		m_Tag2Rotation.TryGetValue(tag, out var value2);
		m_Tag2NightCubemap.TryGetValue(tag, out var value3);
		if (!playableObject.TryGetWorldEntity(out var entityHandle))
		{
			return;
		}
		Entity entity = entityHandle.entity;
		if (entity == null)
		{
			return;
		}
		RelativeTransform transform = entity.transform;
		if (transform == null)
		{
			return;
		}
		GameObject gameObject = transform.gameObject;
		if (gameObject == null)
		{
			return;
		}
		Renderer[] componentsInChildren = gameObject.GetComponentsInChildren<Renderer>(includeInactive: true);
		if (componentsInChildren == null || componentsInChildren.Length == 0)
		{
			return;
		}
		if (m_PropertyBlock == null)
		{
			m_PropertyBlock = new MaterialPropertyBlock();
		}
		foreach (Renderer renderer in componentsInChildren)
		{
			if (renderer == null)
			{
				continue;
			}
			Material[] sharedMaterials = renderer.sharedMaterials;
			if (sharedMaterials == null)
			{
				continue;
			}
			bool flag = false;
			foreach (Material material in sharedMaterials)
			{
				if (material != null && material.shader != null && material.shader.name == "Lens Render Pipeline/Scene_EnvMap")
				{
					flag = true;
					break;
				}
			}
			if (flag)
			{
				m_PropertyBlock.Clear();
				renderer.AZGetPropertyBlock("TeleportGate", m_PropertyBlock);
				m_PropertyBlock.SetTexture(s_CubemapPropertyId, value);
				if (value3 != null)
				{
					m_PropertyBlock.SetTexture(s_NightCubemapPropertyId, value3);
				}
				m_PropertyBlock.SetFloat(s_RotationPropertyId, value2);
				renderer.AZSetPropertyBlock("TeleportGate", m_PropertyBlock);
			}
		}
	}

	public void AttachEntityToPlayer(EntityHandle childEntity, Vector3 localOffset)
	{
		AliveEntity aliveEntity = m_PlayerEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null)
		{
			return;
		}
		AliveEntity aliveEntity2 = childEntity?.GetEntity<AliveEntity>();
		if (aliveEntity2 == null)
		{
			return;
		}
		Transform rawTransform = aliveEntity2.transform.GetRawTransform();
		if (!(rawTransform == null))
		{
			Transform rawTransform2 = aliveEntity.transform.GetRawTransform();
			if (!(rawTransform2 == null))
			{
				m_FollowEntityTransform = rawTransform;
				m_FollowEntityOriginalParent = rawTransform.parent;
				rawTransform.SetParent(rawTransform2);
				rawTransform.localPosition = localOffset;
				rawTransform.localRotation = Quaternion.identity;
			}
		}
	}

	public void DetachEntityFromPlayer()
	{
		if (!(m_FollowEntityTransform == null))
		{
			m_FollowEntityTransform.SetParent(m_FollowEntityOriginalParent);
			m_FollowEntityTransform = null;
			m_FollowEntityOriginalParent = null;
		}
	}

	public void StartTransport(EntityHandle playerEntity, string railConfigPath, int railIndex)
	{
		if (m_ActiveRailId == -1)
		{
			m_PlayerEntity = playerEntity;
			m_RailConfigPath = railConfigPath;
			m_RailIndex = railIndex;
			CheckAndLoadRailConfig();
		}
	}

	private void CheckAndLoadRailConfig()
	{
		if (m_RailConfig != null)
		{
			TransmitTravelStart();
		}
		else
		{
			m_RailConfigLoadOperation = AssetManager.Instance.LoadAssetAsync<RailConfig>(m_RailConfigPath, EAssetOperationModule.World, OnRailConfigLoaded, LoadPriority.High);
		}
	}

	private void OnRailConfigLoaded(AssetOperation operation)
	{
		if (operation.Success)
		{
			RailConfig asset = operation.GetAsset<RailConfig>();
			if ((object)asset != null)
			{
				m_RailConfig = asset;
				TransmitTravelStart();
				return;
			}
		}
		MJLog.LogError("[PlayableTeleportGate] 加载RailConfig失败,给定轨道配置路径:{0}找不到对应轨道配置资源", m_RailConfigPath, ELogModule.Playable);
	}

	private void TransmitTravelStart()
	{
		if (m_RailConfig == null || m_ActiveRailId != -1)
		{
			return;
		}
		List<Rail> list = m_RailConfig.railGroups?.rails;
		if (list == null || m_RailIndex < 0 || m_RailIndex >= list.Count)
		{
			MJLog.LogError("[TeleportGate][{0}] 轨道索引无效，配置:{1}，索引:{2}", m_PlayableUnit.id, m_RailConfigPath, m_RailIndex, ELogModule.Playable);
			return;
		}
		Rail rail = list.get_Item(m_RailIndex);
		if (rail == null || rail.ID == -1 || rail.controlPoints == null || rail.controlPoints.Count < 2)
		{
			MJLog.LogError("[TeleportGate][{0}] 轨道配置无效，配置:{1}，索引:{2}", m_PlayableUnit.id, m_RailConfigPath, m_RailIndex, ELogModule.Playable);
			return;
		}
		AliveEntity aliveEntity = m_PlayerEntity?.GetEntity<AliveEntity>();
		if (aliveEntity != null && aliveEntity.IsValid())
		{
			m_ActiveRailId = rail.ID;
			aliveEntity.handler.AddOnRailMoveCompletedHandler(OnRailMoveCompleted);
			TeleportGateTransmitArgs teleportGateTransmitArgs = ClassManager.Get<TeleportGateTransmitArgs>();
			teleportGateTransmitArgs.railConfig = m_RailConfig;
			teleportGateTransmitArgs.railId = m_ActiveRailId;
			aliveEntity.data.characterControlProperty.EnableMovement(enable: false);
			aliveEntity.Transmit(ETransmitType.TeleportGateStart, teleportGateTransmitArgs);
			teleportGateTransmitArgs.Free();
			RailCameraTacticsBase.EnterCamera(ERailCameraType.TeleportGate);
			OverridePlayerResetPos();
			if (!m_PlayableUnit.isRunning)
			{
				m_PlayableUnit.SetIgnoreAoi(ignore: true);
			}
			OnRailStart?.Invoke();
		}
	}

	private void OnRailMoveCompleted(int railId)
	{
		if (m_ActiveRailId == -1 || railId != m_ActiveRailId)
		{
			return;
		}
		AliveEntity aliveEntity = m_PlayerEntity?.GetEntity<AliveEntity>();
		if (aliveEntity == null || !aliveEntity.IsValid())
		{
			return;
		}
		RuntimeRail railControl = aliveEntity.data.moveProperty.railControl;
		int num;
		Vector3 vector;
		if (railControl != null)
		{
			num = ((railControl.raidId == railId) ? 1 : 0);
			if (num != 0)
			{
				vector = railControl.GetCurrentPosition(1f, Vector3.zero);
				goto IL_006c;
			}
		}
		else
		{
			num = 0;
		}
		vector = Vector3.zero;
		goto IL_006c;
		IL_006c:
		Vector3 pos = vector;
		Vector3 position = aliveEntity.transform.position;
		m_ActiveRailId = -1;
		aliveEntity.handler.RemoveOnRailMoveCompletedHandler(OnRailMoveCompleted);
		float y = aliveEntity.transform.rotation.eulerAngles.y;
		aliveEntity.SetRotation(Quaternion.Euler(0f, y, 0f));
		aliveEntity.Transmit(ETransmitType.TeleportGateFinish, null);
		if (num == 0)
		{
			MJLog.LogError("[TeleportGate][{0}] 无法获取传送终点，轨道:{1}，玩家位置:{2}", m_PlayableUnit.id, railId, position, ELogModule.Playable);
		}
		else
		{
			aliveEntity.SafeSetPosition(pos, forceMovement: false, forceToGround: true);
		}
		aliveEntity.data.characterControlProperty.EnableMovement(enable: true);
		RailCameraTacticsBase.EndCamera(ERailCameraType.TeleportGate);
		DeleteOverrideBornPos();
		if (!m_PlayableUnit.isRunning)
		{
			m_PlayableUnit.SetIgnoreAoi(ignore: false);
		}
		OnRailCompleted?.Invoke();
	}

	private void OverridePlayerResetPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstSightsee, 0uL, null);
	}

	private void DeleteOverrideBornPos()
	{
		AzurWorld.playerMgr.ReqChangePlayerExtraStatus(WorldMapPlayerStatusType.WmpstNormal, 0uL, null);
	}

	private void CleanUpModuleState()
	{
		DetachEntityFromPlayer();
		(m_PlayerEntity?.GetEntity<AliveEntity>())?.handler.RemoveOnRailMoveCompletedHandler(OnRailMoveCompleted);
		if (m_RailConfigLoadOperation.IsValid)
		{
			m_RailConfigLoadOperation.Dispose();
		}
		m_RailConfigLoadOperation = default;
		m_RailConfig = null;
		m_PlayerEntity = null;
		m_RailConfigPath = null;
		m_RailIndex = 0;
		m_ActiveRailId = -1;
		for (int i = 0; i < m_GateObjects.Count; i++)
		{
			m_GateObjects.get_Item(i)?.UnregisterInstanceCreateCallback(OnGateEntityCreated);
		}
		m_GateObjects.Clear();
		for (int j = 0; j < m_BulletObjects.Count; j++)
		{
			m_BulletObjects.get_Item(j)?.UnregisterInstanceCreateCallback(OnBulletInstanceCreated);
		}
		m_BulletObjects.Clear();
		m_EnemyGroups.Clear();
		m_MonsterWaveComponent?.Dispose();
		m_MonsterWaveComponent = null;
		m_IsWaveRunning = false;
	}

	private void DisposeCubemapResources()
	{
		for (int i = 0; i < m_CubemapLoadOperations.Count; i++)
		{
			AssetOperation assetOperation = m_CubemapLoadOperations.get_Item(i);
			if (assetOperation.IsValid)
			{
				assetOperation.Dispose();
			}
		}
		m_CubemapLoadOperations.Clear();
		m_Tag2Cubemap.Clear();
		m_Tag2NightCubemap.Clear();
		m_Tag2CubemapPath.Clear();
		m_Tag2NightCubemapPath.Clear();
		m_Tag2Rotation.Clear();
		m_LoadingTags.Clear();
		m_PropertyBlock = null;
	}
}
