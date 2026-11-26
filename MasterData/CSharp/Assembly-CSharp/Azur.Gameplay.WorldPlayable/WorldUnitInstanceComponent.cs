using System.Collections.Generic;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Protocal.Cs;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.WorldPlayable;

public class WorldUnitInstanceComponent : AzurUnitInstanceComponentBase, IWorldUnitInstanceCallbacks
{
	private EntityHandle m_EntityHandle;

	private WorldInstance m_WorldInstance;

	private bool m_IsPreloading;

	private bool m_DisableGraphAutoStartOnCreate;

	private GameObject m_AdditionalGo;

	private ulong m_PendingVerifyHandle;

	private ulong m_EntityUUID;

	public override bool supportPreload => true;

	public WorldUnit worldUnit => m_Target as WorldUnit;

	public EntityHandle entityHandle => m_EntityHandle;

	public WorldEntity entity => m_EntityHandle?.GetEntity<WorldEntity>();

	public int entityId => entity?.data.entityId ?? 0;

	public WorldInstance worldInstance => m_WorldInstance;

	protected override void OnCreate()
	{
	}

	internal override void OnInit()
	{
	}

	protected override void OnDispose()
	{
		WorldUnit worldUnit = this.worldUnit;
		ClearPreloadState();
		CancelPendingVerifyIfAny();
		base.OnDispose();
		worldUnit?.ClearInstanceCallbacks(this);
		m_EntityHandle = null;
		m_WorldInstance = null;
		DestroyEntityAdditionalGo();
		m_EntityUUID = 0uL;
		m_DisableGraphAutoStartOnCreate = false;
	}

	public void SetDisableGraphAutoStartOnCreate(bool disable)
	{
		m_DisableGraphAutoStartOnCreate = disable;
	}

	protected override void CreateInstanceInternal()
	{
		ClearPreloadState();
		SetPreloadHide(preloadHide: false);
		CreateWorldInstance();
		RefreshIgnoreAoi();
	}

	private void CreateWorldInstance()
	{
		if (belongObject?.belongUnit == null || belongObject.Cfg == null)
		{
			return;
		}
		AOIBaseInfo aoiCreateData;
		WorldInstanceCreationData creationData;
		if (worldUnit == null)
		{
			MJLog.LogError("玩法子对象创建worldUnit实例组件未配置在worldUnit上，创建实例失败", ELogModule.Playable);
		}
		else if (!worldUnit.TryGetAOIObjectCreateData(out aoiCreateData, out creationData))
		{
			MJLog.LogError("玩法子对象创建worldUnit实例失败,物件配置有问题", ELogModule.Playable);
		}
		else if ((createState == EPlayableObjInstanceCreateState.Idle || createState == EPlayableObjInstanceCreateState.Destroy) && worldUnit.DefaultAOIContainerId <= 0)
		{
			aoiCreateData.pos = belongObject.Pos;
			aoiCreateData.createSource = EAOIItemCreateSource.Playable;
			aoiCreateData.createSourceExpandData = belongObject.belongUnit.id;
			aoiCreateData.isAlways = belongObject.belongUnit.alwaysShow;
			worldUnit.SetInstanceCallbacks(this);
			if (belongObject.Cfg.autoGenerate)
			{
				creationData.loadPriority = AssetLoadPriority.GetPriority("World_PlayableObject_Entrance");
			}
			creationData.dynamicLoadPriorityProvider = worldUnit;
			creationData.dynamic = true;
			if (m_DisableGraphAutoStartOnCreate)
			{
				creationData.disableGraphAutoStart = true;
			}
			if (NeedServerVerify(out m_EntityUUID, out var _))
			{
				creationData.entityUUID = m_EntityUUID;
			}
			worldUnit.CreateAOIOject(ref aoiCreateData, ref creationData);
			if (m_IsPreloading)
			{
				SetInstanceIgnoreAoi(isIgnore: true);
			}
			else
			{
				RefreshIgnoreAoi();
			}
			SetInstanceCreateState(EPlayableObjInstanceCreateState.AoiItemAdded);
		}
	}

	protected override void DestroyInstanceInternal()
	{
		ClearPreloadState();
		if (worldUnit == null)
		{
			return;
		}
		if (createState == EPlayableObjInstanceCreateState.Destroy)
		{
			if (worldUnit.DefaultAOIContainerId > 0)
			{
				SetInstanceIgnoreAoi(isIgnore: false);
				worldUnit.DestroyAOIObject();
			}
		}
		else if ((createState == EPlayableObjInstanceCreateState.Created || createState == EPlayableObjInstanceCreateState.Creating || createState == EPlayableObjInstanceCreateState.WaitingServerVerify || createState == EPlayableObjInstanceCreateState.AoiItemAdded) && worldUnit.DefaultAOIContainerId != 0)
		{
			EPlayableObjInstanceCreateState ePlayableObjInstanceCreateState = createState;
			CancelPendingVerifyIfAny();
			SetInstanceCreateState(EPlayableObjInstanceCreateState.Remove);
			DestroyEntityAdditionalGo();
			SetInstanceIgnoreAoi(isIgnore: false);
			worldUnit.DestroyAOIObject();
			if (ePlayableObjInstanceCreateState == EPlayableObjInstanceCreateState.AoiItemAdded && createState == EPlayableObjInstanceCreateState.Remove)
			{
				OnWorldInstanceDestroy();
			}
		}
	}

	public override void PreloadInstance()
	{
		if (belongObject?.belongUnit == null || belongObject.Cfg == null || worldUnit == null || createState == EPlayableObjInstanceCreateState.Remove)
		{
			ClearPreloadState();
			return;
		}
		m_IsPreloading = true;
		if (belongObject?.Cfg?.autoGenerate != true)
		{
			SetPreloadHide(preloadHide: true);
		}
		CreateWorldInstance();
		if (worldUnit.DefaultAOIContainerId == 0)
		{
			ClearPreloadState();
		}
		else
		{
			SetInstanceIgnoreAoi(isIgnore: true);
		}
	}

	public sealed override void RefreshIgnoreAoi()
	{
		if (m_IsPreloading)
		{
			PlayableObjectSpawner playableObjectSpawner = belongObject;
			if (playableObjectSpawner == null || !playableObjectSpawner.ignoreAOI)
			{
				ClearPreloadState();
			}
			else
			{
				SetInstanceIgnoreAoi(isIgnore: true);
			}
		}
		else
		{
			RefreshIgnoreAoiInternal();
		}
	}

	protected virtual void RefreshIgnoreAoiInternal()
	{
		base.RefreshIgnoreAoi();
	}

	private void ClearPreloadState()
	{
		if (m_IsPreloading)
		{
			m_IsPreloading = false;
			SetPreloadHide(preloadHide: false);
			SetInstanceIgnoreAoi(belongObject?.ignoreAOI ?? false);
		}
	}

	private void SetPreloadHide(bool preloadHide)
	{
		worldUnit?.GetComponent<AzurUnitVisibleComponent>()?.SetVisible(!preloadHide, EEntityHideSource.PlayablePreloadHide);
	}

	public override bool TryGetWorldPosition(out Vector3 pos)
	{
		pos = Vector3.zero;
		if (worldUnit == null)
		{
			return false;
		}
		pos = worldUnit.GetCurrentPos();
		return true;
	}

	public override bool TryGetWorldRotation(out Quaternion rot)
	{
		rot = Quaternion.identity;
		if (worldUnit == null)
		{
			return false;
		}
		rot = worldUnit.GetCurrentRot();
		return true;
	}

	protected override void SetInstanceIgnoreAoi(bool isIgnore)
	{
		if (worldUnit != null && worldUnit.DefaultAOIContainerId != 0)
		{
			AzurWorld.AOI.SetIgnoreRangeCheck(worldUnit.DefaultAOIContainerId, isIgnore);
			if (isIgnore)
			{
				WorldAOIMgr.SetIgnoreHeight(worldUnit.DefaultAOIContainerId, iHeight: true);
				return;
			}
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData((belongObject?.Cfg?.spawnerId).GetValueOrDefault());
			WorldAOIMgr.SetIgnoreHeight(worldUnit.DefaultAOIContainerId, data.aoiHeight);
		}
	}

	protected virtual void OnAOIItemInRange(IAOIItem item)
	{
		OnInstanceCreateStart();
	}

	protected virtual void OnInstanceCreateStart()
	{
		if (createState != EPlayableObjInstanceCreateState.Created)
		{
			SetInstanceCreateState(EPlayableObjInstanceCreateState.Creating);
		}
	}

	protected virtual void OnAOIItemGoOutOfRange(IAOIItem item)
	{
		OnWorldInstanceDestroy();
	}

	protected virtual void OnWorldInstanceDestroy()
	{
		ClearPreloadState();
		CancelPendingVerifyIfAny();
		DestroyEntityAdditionalGo();
		SetInstanceCreateState(EPlayableObjInstanceCreateState.Destroy);
		m_EntityHandle = null;
		m_WorldInstance = null;
	}

	protected virtual void OnWorldInstanceCreated(IWorldInstance instance)
	{
		if (belongObject?.Cfg == null || belongObject?.belongUnit == null)
		{
			MJLog.LogError("【玩法子对象】【实例控制】WorldUnitInstanceComponent 实例创建时玩法对象状态不合法 playableId:{0} sid:{1} objectId:{2}", (belongObject?.belongUnit?.id).GetValueOrDefault(), worldUnit.DefaultAOIContainerId, belongObject?.id, ELogModule.Playable);
			DestroyInstance();
			return;
		}
		if (instance is WorldEntity worldEntity && worldEntity.IsValid())
		{
			m_EntityHandle = worldEntity.BindHandle;
			AzurWorld.Instance.SetEntityAttachToNode(m_EntityHandle, "[Node-Playable]", setParent: false);
			worldEntity.data.transform.SetParent(belongObject.belongUnit.node.RootTrans);
			worldEntity.data.SetLocalPosition(belongObject.Cfg.bornPos);
			worldEntity.data.transform.localRotation = belongObject.Cfg.bornRot;
			worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableUnitId", belongObject.belongUnit.id);
			worldEntity.worldData.PropertyVariable.SetRuntimeData("PlayableObjectId", belongObject.id);
			if (belongObject.Cfg.hasAdditionalPrefab)
			{
				string address = $"Config/World/Playable/Prefab/playable_prefab_{belongObject.belongUnit.id}_{belongObject.id}.prefab";
				m_AdditionalGo = PrefabManager.Instance.Instantiate(address, EAssetOperationModule.World, worldEntity.GetTransform());
			}
		}
		if (instance is WorldInstance worldInstance)
		{
			m_WorldInstance = worldInstance;
			AzurWorld.Instance.SetWorldInstanceAttachToNode(worldInstance, "[Node-Playable]", setParent: false);
			worldInstance.transform.SetParent(belongObject.belongUnit.node.RootTrans);
			worldInstance.transform.localPosition = belongObject.Cfg.bornPos;
			worldInstance.transform.localRotation = belongObject.Cfg.bornRot;
			if (belongObject.Cfg.hasAdditionalPrefab)
			{
				string address2 = $"Config/World/Playable/Prefab/playable_prefab_{belongObject.belongUnit.id}_{belongObject.id}.prefab";
				m_AdditionalGo = PrefabManager.Instance.Instantiate(address2, EAssetOperationModule.World, worldInstance.transform.parent);
			}
		}
		if (m_EntityHandle != null && m_EntityUUID != 0L)
		{
			SetInstanceCreateState(EPlayableObjInstanceCreateState.WaitingServerVerify);
			PlayableObjectCreateVerifyService playableObjectCreateVerifyService = ServiceProxy.Instance.Get<PlayableObjectCreateVerifyService>();
			Vector3 pos = belongObject.Pos;
			Quaternion bornRot = belongObject.Cfg.bornRot;
			int spawnerId = belongObject.Cfg.spawnerId;
			m_PendingVerifyHandle = playableObjectCreateVerifyService.SendCreate(belongObject.belongUnit.id, belongObject.id, spawnerId, m_EntityUUID, pos, bornRot, OnServerVerifyResult);
		}
		else
		{
			SetInstanceCreateState(EPlayableObjInstanceCreateState.Created);
		}
	}

	void IWorldUnitInstanceCallbacks.OnItemGoInRange(IAOIItem item)
	{
		OnAOIItemInRange(item);
	}

	void IWorldUnitInstanceCallbacks.OnItemGoOutOfRange(IAOIItem item)
	{
		OnAOIItemGoOutOfRange(item);
	}

	void IWorldUnitInstanceCallbacks.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		OnWorldInstanceCreated(worldInstance);
	}

	bool IWorldUnitInstanceCallbacks.TryGetDynamicLoadPriority(out LoadPriority loadPriority)
	{
		(bool, LoadPriority) dynamicLoadPriority = GetDynamicLoadPriority();
		loadPriority = dynamicLoadPriority.Item2;
		return dynamicLoadPriority.Item1;
	}

	private bool NeedServerVerify(out ulong clientUuid, out int worldSpawnerId)
	{
		clientUuid = 0uL;
		worldSpawnerId = 0;
		if (worldUnit is Azur.Gameplay.Units.World.WorldItem { ServerInstance: { RequiresServerConfirmation: not false } })
		{
			return false;
		}
		if (belongObject == null || belongObject.Cfg == null || belongObject.belongUnit == null)
		{
			return false;
		}
		worldSpawnerId = belongObject.Cfg.spawnerId;
		if (worldSpawnerId == 0)
		{
			return false;
		}
		TDWorldSpawner spawnerTpl = belongObject.spawnerTpl;
		if (spawnerTpl == null)
		{
			return false;
		}
		List<int> damageSourceElements = spawnerTpl.damageSourceElements;
		if (damageSourceElements == null || damageSourceElements.Count == 0)
		{
			return false;
		}
		clientUuid = EntityManager.GetUUID(belongObject.id, belongObject.belongUnit.id, 0, FightObjType.FOPuzzleObj);
		return clientUuid != 0;
	}

	private void OnServerVerifyResult(EPlayableObjectVerifyResult result, ulong serverUuid)
	{
		m_PendingVerifyHandle = 0uL;
		if (createState != EPlayableObjInstanceCreateState.WaitingServerVerify)
		{
			return;
		}
		(belongObject?.belongUnit?.id).GetValueOrDefault();
		_ = belongObject?.id;
		switch (result)
		{
		case EPlayableObjectVerifyResult.Succeed:
			if (entity != null && entity.IsValid())
			{
				_ = entity.data.UUID;
			}
			SetInstanceCreateState(EPlayableObjInstanceCreateState.Created);
			break;
		case EPlayableObjectVerifyResult.Rejected:
			DestroyInstance();
			break;
		case EPlayableObjectVerifyResult.Timeout:
			break;
		}
	}

	private void CancelPendingVerifyIfAny()
	{
		if (m_PendingVerifyHandle != 0L)
		{
			ServiceProxy.Instance.Get<PlayableObjectCreateVerifyService>().Cancel(m_PendingVerifyHandle);
			m_PendingVerifyHandle = 0uL;
		}
	}

	private void DestroyEntityAdditionalGo()
	{
		if (m_AdditionalGo != null)
		{
			PrefabManager.Instance.Destroy(m_AdditionalGo);
			m_AdditionalGo = null;
		}
	}
}
