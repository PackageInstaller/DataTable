using System;
using System.Collections.Generic;
using System.Linq.Extensions;
using Azur.Gameplay.Config;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Scan;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.World;
using Azur.Gameplay.World.WorldInteract;
using Azur.Gameplay.WorldElapse;
using GPUSkinInstancing;
using Gameplay.World.MonoUpdateHostManager;
using Lens.Framework;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Runtime.Geometry;
using Unity.Mathematics;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Units.World;

public class WorldUnit : AzurUnit, ICheckScan, IWorldUnitPreUpdate, IWorldUnitLateUpdate, IManualUpdate, IManualUpdateLodTarget, IHiZVisibility, IAOIItemRangeCallbacks, IWorldInstanceCreatedCallback, IWorldInstanceAOICallbacks, IDynamicLoadPriorityProvider, IWorldUnitUpdateOwner, IWorldUnitUpdateLodInfo, IWorldUnitUpdateLodCalculate, IUnitBaseUpdate<IWorldUnitUpdateLodCalculate>
{
	private IWorldUnitInstanceCallbacks m_InstanceCallbacks;

	private IPropertyVariable m_PropertyVariable;

	protected GameplayTagContainer m_GameplayTagContainer;

	public EWorldObjectType ObjectType;

	protected SceneComponent m_SceneComponent;

	protected int m_DefaultAOIContainerId;

	private float m_DelayDestroyTime;

	private float m_DestroyCD;

	protected string m_ObjectRootNode;

	protected WorldUnitCreateData m_CreateDataCache;

	private bool m_Disposed;

	private bool m_LogicActive = true;

	private bool m_ViewActive = true;

	protected bool m_IsAOICreationBlockedByGroup;

	private int m_DegradeParam = 100;

	private int m_UpdateInterval = 1;

	protected List<IUnitComponentPreUpdate> m_PreUpdateComponents = new List<IUnitComponentPreUpdate>();

	protected HashSetList<IUnitComponentLateUpdate> m_LateUpdateComponents = new HashSetList<IUnitComponentLateUpdate>();

	private GBox? m_ItemBoundsOS;

	private Transform m_Transform;

	private float m_LastUpdateTime;

	private float m_LastWorldUpdateTime;

	private int m_ClassNameHash;

	private EWorldUnitUpdateLodLevel m_UpdateLodLevel = EWorldUnitUpdateLodLevel.NO_INSTANCE;

	private float m_UpdateLodFrequencyFactor = 1f;

	private int m_UpdateLodFrequencyDivisor = 1;

	private uint m_UpdateLodVersion;

	private UpdateHandle m_UpdateLodCalculateHandle;

	private UnitBucketUpdateHandleSet m_BucketUpdateHandles;

	public ulong id { get; private set; }

	public bool Dynamic { get; private set; }

	public int WorldMapId { get; private set; }

	public EWorldBasicType BasicType { get; private set; }

	public IPropertyVariable PropertyVariable
	{
		get
		{
			if (m_PropertyVariable == null)
			{
				m_PropertyVariable = ClassManager.Get<DynamicsPropertyData>();
			}
			return m_PropertyVariable;
		}
	}

	public override GameplayTagContainer gameplayTagContainer
	{
		get
		{
			if (m_GameplayTagContainer == null)
			{
				m_GameplayTagContainer = ClassManager.Get<GameplayTagContainer>();
				m_GameplayTagContainer.WorldUnitID = id;
			}
			return m_GameplayTagContainer;
		}
	}

	public Vector3 BornPos { get; protected set; }

	public bool HasBornPosSet { get; protected set; }

	public Quaternion BornRot { get; protected set; }

	public int SpawnerId { get; private set; }

	public bool IsFromServerSync { get; internal set; }

	public bool isCanRef { get; protected set; }

	public Action<WorldUnit> OnRefresh { get; set; }

	public virtual IWorldInstance WorldInstance
	{
		get
		{
			if (m_SceneComponent != null && m_SceneComponent.GetInstance<IWorldInstance>(out var instance))
			{
				return instance;
			}
			return null;
		}
	}

	public int DefaultAOIContainerId => m_DefaultAOIContainerId;

	public bool LogicActive => m_LogicActive;

	public bool ViewActive => m_ViewActive;

	public override string ClassName => "WorldUnit";

	public virtual Vector3 logicPosition => GetCurrentPos();

	public virtual Quaternion logicRotation => GetCurrentRot();

	public int DegradeParam => m_DegradeParam;

	public bool IsDegradeSilenced => m_DegradeParam <= 0;

	public bool PreUpdateRegistered { get; private set; }

	public bool LateUpdateRegistered { get; private set; }

	public bool HiZEnable => m_Transform != null;

	public bool m_HiZVisible { get; set; } = true;

	public bool DoHiZ
	{
		get
		{
			EWorldObjectType objectType = ObjectType;
			if (objectType == EWorldObjectType.Npc || objectType == EWorldObjectType.Chest)
			{
				return true;
			}
			return false;
		}
	}

	public int ClassNameHash
	{
		get
		{
			if (m_ClassNameHash == 0)
			{
				m_ClassNameHash = ClassName.GetHashCode();
			}
			return m_ClassNameHash;
		}
	}

	public bool IsUpdateOnce => false;

	public bool ForceUpdateEveryFrame => false;

	public bool IsNeedUpdate { get; set; }

	public int CheckDirtyInterval => 1;

	public int UpdateInterval => m_UpdateInterval;

	public int ManagedIndex { get; set; } = -1;

	public Transform LODAnchor => m_Transform;

	public ManualUpdateLodPreset LODPreset { get; protected set; }

	public Entity LODEntity => GetInstance<WorldEntity>();

	public float LODScreenHalfHeight => 0f;

	public float LODScreenLodBias => 1f;

	public int LockMinTier { get; private set; }

	uint IWorldUnitUpdateLodInfo.LODVersion => m_UpdateLodVersion;

	internal int updateLodFrequencyDivisor => m_UpdateLodFrequencyDivisor;

	internal bool hasBucketUpdateHandle => m_BucketUpdateHandles.hasAnyValidHandle;

	internal void PrepareCreateData(ulong id, EWorldObjectType objectType, WorldUnitCreateData createData)
	{
		this.id = id;
		ObjectType = objectType;
		m_CreateDataCache = createData;
		WorldMapId = m_CreateDataCache.worldmapId;
		IsFromServerSync = m_CreateDataCache.isFromServerSync;
		SpawnerId = m_CreateDataCache.spawnerId;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		m_DelayDestroyTime = data.disappearTime;
		Dynamic = WorldMapId == 0;
		BasicType = (EWorldBasicType)data.basicType;
		BornPos = m_CreateDataCache.pos;
		HasBornPosSet = true;
		BornRot = m_CreateDataCache.rot;
		InitLODPreset();
		if (!WorldObjectDefine.rootNodeDict.TryGetValue(ObjectType, out m_ObjectRootNode))
		{
			switch (BasicType)
			{
			case EWorldBasicType.NPC:
				m_ObjectRootNode = "[Node-NPC]";
				break;
			case EWorldBasicType.None:
			case EWorldBasicType.Item:
				m_ObjectRootNode = "[Node-Item]";
				break;
			default:
				m_ObjectRootNode = "[Node-Undefined]";
				break;
			}
		}
		m_Disposed = false;
	}

	protected override void OnCreate(VarList varlist)
	{
		m_DefaultAOIContainerId = 0;
		m_IsAOICreationBlockedByGroup = false;
		AddComponent<WorldUnitStateComponent>();
		if (!Dynamic)
		{
			AddComponent<MapObjSyncComponent>();
		}
		m_SceneComponent = AddComponent<SceneComponent>();
		if (AzurWorld.WorldUnitGroupManager.IsSubUnitWithPlatform(WorldMapId))
		{
			switch (BasicType)
			{
			case EWorldBasicType.NPC:
				AddComponent<WorldUnitGroupNpcSubUnitComponent>();
				break;
			case EWorldBasicType.Item:
				AddComponent<WorldUnitGroupItemSubUnitComponent>();
				break;
			}
		}
	}

	protected override void OnDispose(VarList varlist = null)
	{
		if (ManagedIndex != -1)
		{
			AzurWorld.worldUnitMgr.UnregisterWorldUnitManualUpdate(this);
		}
		ClearPreUpdateComponents();
		ClearLateUpdateComponents();
		m_SceneComponent = null;
		if (m_Disposed)
		{
			MJLog.LogError("unit对象重复dispose");
			return;
		}
		id = 0uL;
		Dynamic = false;
		SpawnerId = 0;
		IsFromServerSync = false;
		BornPos = Vector3.zero;
		HasBornPosSet = false;
		BornRot = Quaternion.identity;
		ObjectType = EWorldObjectType.None;
		isCanRef = false;
		IsNeedUpdate = false;
		ManagedIndex = -1;
		m_LastUpdateTime = 0f;
		m_LastWorldUpdateTime = 0f;
		LockMinTier = 0;
		LODPreset = ManualUpdateLodPreset.None;
		OnRefresh = null;
		m_LogicActive = true;
		m_ViewActive = true;
		m_DegradeParam = 100;
		m_UpdateInterval = 1;
		if (m_PropertyVariable != null)
		{
			ClassManager.Free(m_PropertyVariable);
			m_PropertyVariable = null;
		}
		DestroyAOIObject();
		m_InstanceCallbacks = null;
		if (m_GameplayTagContainer != null)
		{
			ClassManager.Free(m_GameplayTagContainer);
			m_GameplayTagContainer = null;
		}
		RemoveComponent<WorldInteractComponent>();
		m_CreateDataCache?.Dispose();
		m_CreateDataCache = null;
		m_Disposed = true;
	}

	public virtual bool DelayDestroy()
	{
		if (m_DelayDestroyTime > 0f)
		{
			m_DestroyCD = m_DelayDestroyTime;
			return true;
		}
		return false;
	}

	protected override void OnUpdate(float deltaTime)
	{
	}

	protected override void OnWorldUpdate(float deltaTime)
	{
	}

	public virtual bool OnDelayDestroyUpdate(float deltaTime)
	{
		m_DestroyCD -= deltaTime;
		return m_DestroyCD <= 0f;
	}

	public virtual bool AutoGenAOIObjectData()
	{
		return true;
	}

	public virtual void GenAOIObjectData()
	{
		if (TryGetAOIObjectCreateData(out var aoiCreateData, out var creationData))
		{
			CreateAOIOject(ref aoiCreateData, ref creationData);
		}
	}

	public virtual void CreateAOIOject(ref AOIBaseInfo aoiCreateData, ref WorldInstanceCreationData creationData)
	{
		if (!AzurWorld.WorldUnitGroupManager.CanCreateInstance(WorldMapId))
		{
			SetAOICreationBlockedByGroup(blocked: true);
			return;
		}
		m_DefaultAOIContainerId = AzurWorld.AOI.CreateWorldEntity(aoiCreateData, creationData);
		OnAOIObjectChange();
	}

	public virtual void DestroyAOIObject()
	{
		if (m_DefaultAOIContainerId != 0)
		{
			AzurWorld.AOI.RemoveItem(m_DefaultAOIContainerId);
			m_DefaultAOIContainerId = 0;
			OnAOIObjectChange();
		}
		SetAOICreationBlockedByGroup(blocked: false);
	}

	protected virtual void OnAOIObjectChange()
	{
		DispatchAOIChange(m_DefaultAOIContainerId);
		AzurWorld.WorldUnitGroupManager?.NotifyPlatformAOIChange(WorldMapId);
	}

	public virtual bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		aoiCreateData = default;
		creationData = m_CreateDataCache.ParseEntityCreateData();
		if (BasicType == EWorldBasicType.None)
		{
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		aoiCreateData.pos = BornPos;
		aoiCreateData.createSource = EAOIItemCreateSource.WorldMap;
		aoiCreateData.isAlways = m_CreateDataCache.alwaysShow;
		aoiCreateData.itemRangeCallbacks = this;
		aoiCreateData.aoiRange = data.aoiRange;
		aoiCreateData.ignoreAoiHeightLimit = data.aoiHeight;
		switch (BasicType)
		{
		case EWorldBasicType.Item:
			aoiCreateData.logicType = EAOILogicType.Item;
			break;
		case EWorldBasicType.NPC:
			aoiCreateData.logicType = EAOILogicType.Npc;
			break;
		}
		if (WorldObjectDefine.aoiLogicMap.TryGetValue(ObjectType, out var value))
		{
			aoiCreateData.logicType = value;
		}
		WorldLoadPriorityUtility.TryGetLoadPriority(WorldMapId, SpawnerId, Dynamic, out var loadPriority);
		creationData.loadPriority = loadPriority;
		creationData.worldUnitId = id;
		creationData.objectType = ObjectType;
		creationData.basicType = BasicType;
		creationData.dynamic = Dynamic;
		creationData.callback = this;
		return true;
	}

	void IAOIItemRangeCallbacks.OnItemGoInRange(IAOIItem item)
	{
		IWorldUnitInstanceCallbacks instanceCallbacks = m_InstanceCallbacks;
		OnAOIEntityCreated(item);
		instanceCallbacks?.OnItemGoInRange(item);
	}

	void IAOIItemRangeCallbacks.OnItemGoOutOfRange(IAOIItem item)
	{
		IWorldUnitInstanceCallbacks instanceCallbacks = m_InstanceCallbacks;
		OnAOIItemGoOutOfRange(item);
		instanceCallbacks?.OnItemGoOutOfRange(item);
	}

	void IWorldInstanceCreatedCallback.OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		IWorldUnitInstanceCallbacks instanceCallbacks = m_InstanceCallbacks;
		OnWorldInstanceCreated(worldInstance);
		instanceCallbacks?.OnWorldInstanceCreated(worldInstance);
	}

	bool IDynamicLoadPriorityProvider.TryGetDynamicLoadPriority(out LoadPriority loadPriority)
	{
		if (m_InstanceCallbacks != null)
		{
			return m_InstanceCallbacks.TryGetDynamicLoadPriority(out loadPriority);
		}
		loadPriority = LoadPriority.Low;
		return false;
	}

	public void SetInstanceCallbacks(IWorldUnitInstanceCallbacks callbacks)
	{
		m_InstanceCallbacks = callbacks;
	}

	public void ClearInstanceCallbacks(IWorldUnitInstanceCallbacks callbacks)
	{
		if (m_InstanceCallbacks == callbacks)
		{
			m_InstanceCallbacks = null;
		}
	}

	void IWorldInstanceAOICallbacks.OnPreWorldInstanceCreate()
	{
		OnPreWorldInstanceCreate();
	}

	void IWorldInstanceAOICallbacks.OnEntity2VAT(EntityHandle entityHandle, VATInstance vatInstance)
	{
		OnFromEntitySwitch2VATInstance(entityHandle, vatInstance);
	}

	void IWorldInstanceAOICallbacks.OnVAT2Entity(EntityHandle entityHandle, VATInstance vatInstance)
	{
		OnFromVATInstanceSwitch2Entity(entityHandle, vatInstance);
	}

	void IWorldInstanceAOICallbacks.OnAOILevelChange(EAOILevel level)
	{
		OnAOILevelChange(level);
	}

	protected virtual void OnPreWorldInstanceCreate()
	{
	}

	protected virtual void OnFromEntitySwitch2VATInstance(EntityHandle entityHandle, VATInstance vatInstance)
	{
	}

	protected virtual void OnFromVATInstanceSwitch2Entity(EntityHandle entityHandle, VATInstance vatInstance)
	{
	}

	protected virtual void OnAOILevelChange(EAOILevel level)
	{
	}

	protected virtual void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		if (worldInstance is WorldInstance worldInstance2)
		{
			m_SceneComponent.Init(ESceneViewType.WorldInstance, worldInstance2.worldInstanceId);
		}
		if (worldInstance is WorldEntity worldEntity)
		{
			m_SceneComponent.Init(ESceneViewType.WorldEntity, worldEntity.data.entityId);
			AzurWorld.Instance.SetEntityAttachToNode(worldEntity.BindHandle, m_ObjectRootNode);
			AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(worldEntity.BindHandle);
			AzurWorld.InteractMgr.TryAddWorldInteractComponent(worldEntity.BindHandle);
		}
		if (worldInstance is WorldItemEntity { model: var model })
		{
			WorldItemController worldItemController = model?.Get<WorldItemController>();
			if (worldItemController != null && worldItemController.HasWorldItemServerStepStateController)
			{
				WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
				component.EventOnStateStepChange -= worldItemController.SwitchStepState;
				component.EventOnStateStepChange += worldItemController.SwitchStepState;
			}
		}
		else if (worldInstance is WorldInstance worldInstance3)
		{
			WorldItemController component2 = worldInstance3.GetComponent<WorldItemController>();
			if (component2 != null && component2.HasWorldItemServerStepStateController)
			{
				WorldUnitStateComponent component3 = GetComponent<WorldUnitStateComponent>();
				component3.EventOnStateStepChange -= component2.SwitchStepState;
				component3.EventOnStateStepChange += component2.SwitchStepState;
			}
		}
		CheckRenderAndEffectComponents(worldInstance);
		DispatchInstanceCreated(worldInstance);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: true);
		ResetHiZ();
		RefreshLogicActive();
		RefreshViewActive();
	}

	private void CheckRenderAndEffectComponents(IWorldInstance worldInstance)
	{
		if (BasicType == EWorldBasicType.Item || BasicType == EWorldBasicType.None)
		{
			if (GetComponent<WorldItemRenderComponent>() == null && WorldItemRenderComponent.IsRequired(worldInstance))
			{
				AddComponent<WorldItemRenderComponent>();
			}
			if (GetComponent<WorldItemEffectComponent>() == null && WorldItemEffectComponent.IsRequired(worldInstance))
			{
				AddComponent<WorldItemEffectComponent>();
			}
		}
	}

	protected virtual void OnAOIEntityCreated(IAOIItem aoiItem)
	{
		isCanRef = true;
		IsNeedUpdate = true;
		OnRefresh?.Invoke(this);
		if (aoiItem is AOIItemBase aOIItemBase)
		{
			AOIHelper.TryAttachAoiProxyBoxIfNeeded(aOIItemBase.GetUserData(), aOIItemBase.GetDist3D(), aoiItem.GetBounds(), this);
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitActiveStateChange, VarList.Get() < id < WorldMapId < value: true);
		ResetHiZ();
	}

	protected virtual void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		DispatchInstanceDestroy();
		isCanRef = false;
		IsNeedUpdate = false;
		OnRefresh?.Invoke(this);
		if (m_GameplayTagContainer != null)
		{
			ClassManager.Free(m_GameplayTagContainer);
			m_GameplayTagContainer = null;
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitActiveStateChange, VarList.Get() < id < WorldMapId < value: false);
		ResetHiZ(refreshBucketUpdateLod: false);
	}

	public void DestroyStart()
	{
		OnDestroyStart();
	}

	protected virtual void OnDestroyStart()
	{
	}

	public virtual void SetObjectRootNode(string objectRootNode)
	{
		m_ObjectRootNode = objectRootNode;
	}

	public virtual Vector3 GetCurrentPos()
	{
		if (m_SceneComponent.TryGetCurrentPos(out var pos))
		{
			return pos;
		}
		return BornPos;
	}

	public virtual Quaternion GetCurrentRot()
	{
		if (m_SceneComponent.TryGetCurrentRot(out var rot))
		{
			return rot;
		}
		return BornRot;
	}

	public virtual void SetCurrentPos(Vector3 pos)
	{
		m_SceneComponent.TrySetPosition(pos);
	}

	public virtual void SetCurrentRot(Quaternion rot)
	{
		m_SceneComponent.TrySetRotation(rot);
	}

	public override string ToString()
	{
		return $"{GetType().Name}-{id}-{WorldMapId}";
	}

	public virtual void RecordGroundCorrection(Vector3 pos)
	{
		if (m_SceneComponent.TryGetCurrentTransform(out var transform))
		{
			transform.position = pos;
		}
	}

	public void SetLogicActive(bool active)
	{
		if (m_LogicActive != active)
		{
			m_LogicActive = active;
			RefreshLogicActive();
		}
	}

	public void SetViewActive(bool active)
	{
		if (m_ViewActive != active)
		{
			m_ViewActive = active;
			RefreshViewActive();
		}
	}

	protected virtual void OnLogicActive()
	{
	}

	protected virtual void OnViewActive()
	{
	}

	protected void RefreshLogicActive()
	{
		ApplyDegradeParamToInstance();
		m_SceneComponent?.SetLogicActive(m_LogicActive);
		OnLogicActive();
	}

	protected void RefreshViewActive()
	{
		m_SceneComponent?.SetViewActive(m_ViewActive);
		OnViewActive();
		if (DoHiZ && m_ViewActive)
		{
			((IHiZVisibility)this).UpdateHiZVisibility(m_HiZVisible, true);
		}
	}

	public virtual bool CheckScan()
	{
		if (ObjectType == EWorldObjectType.RepairVehicleItem)
		{
			return true;
		}
		if (AzurWorld.service.map.IsObjectComplete(WorldMapId))
		{
			return false;
		}
		WorldUnitStateComponent component = GetComponent<WorldUnitStateComponent>();
		if (component != null && component.StateComplete)
		{
			return false;
		}
		return true;
	}

	public void SetDegradeParam(int param)
	{
		param = WorldDegradeParam.Clamp(param);
		if (m_DegradeParam != param)
		{
			bool isDegradeSilenced = IsDegradeSilenced;
			bool flag = param <= 0;
			m_DegradeParam = param;
			m_UpdateInterval = ((param >= 100 || param <= 0) ? 1 : Mathf.CeilToInt(100f / (float)param));
			if (flag)
			{
				IsNeedUpdate = false;
			}
			else if (isDegradeSilenced)
			{
				IsNeedUpdate = isCanRef;
				m_LastUpdateTime = 0f;
				m_LastWorldUpdateTime = 0f;
			}
			ApplyDegradeParamToInstance();
		}
	}

	public void ClearDegradeParam()
	{
		SetDegradeParam(100);
	}

	private void ApplyDegradeParamToInstance()
	{
		IWorldInstance worldInstance = WorldInstance;
		if (worldInstance is Entity entity)
		{
			entity.SetDegradeParam(m_DegradeParam);
		}
		else if (worldInstance is WorldInstance worldInstance2)
		{
			worldInstance2.SetDegradeParam(m_DegradeParam);
		}
	}

	public T GetInstance<T>() where T : class, IWorldInstance
	{
		if (m_SceneComponent == null)
		{
			return null;
		}
		if (!m_SceneComponent.GetInstance<T>(out var instance))
		{
			return null;
		}
		return instance;
	}

	public int TryGetEntityId()
	{
		if (m_SceneComponent == null)
		{
			return 0;
		}
		return m_SceneComponent.GetEntityId();
	}

	public int TryGetWorldInstanceId()
	{
		if (m_SceneComponent == null)
		{
			return 0;
		}
		return m_SceneComponent.GetWorldInstanceId();
	}

	public bool IsDispose()
	{
		return m_Disposed;
	}

	protected void DispatchInstanceCreated(IWorldInstance instance)
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitInstanceLifeCycle worldUnitInstanceLifeCycle)
			{
				worldUnitInstanceLifeCycle.OnInstanceCreated(instance);
			}
		}
		ResetHiZ(refreshBucketUpdateLod: false);
		if (instance == null)
		{
			SetBucketUpdateLodNoInstance();
		}
		else
		{
			RefreshBucketUpdateLod();
		}
	}

	protected void DispatchInstanceDestroy()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitInstanceLifeCycle worldUnitInstanceLifeCycle)
			{
				worldUnitInstanceLifeCycle.OnInstanceDestroy();
			}
		}
		SetBucketUpdateLodNoInstance();
		ResetHiZ(refreshBucketUpdateLod: false);
	}

	protected void DispatchAOIChange(int aoiId)
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitAOIChange worldUnitAOIChange)
			{
				worldUnitAOIChange.OnAOIChange(aoiId);
			}
		}
	}

	public void OnUnitGroupPlatformAOIChanged()
	{
		DispatchAOIChange(m_DefaultAOIContainerId);
	}

	public void OnUnitGroupMasterInstanceAllCreated()
	{
		if (m_IsAOICreationBlockedByGroup)
		{
			SetAOICreationBlockedByGroup(blocked: false);
			GenAOIObjectData();
		}
	}

	public void OnUnitGroupMasterInstanceAnyDestroyed()
	{
		if (m_DefaultAOIContainerId != 0)
		{
			AzurWorld.AOI.RemoveItem(m_DefaultAOIContainerId);
			m_DefaultAOIContainerId = 0;
			OnAOIObjectChange();
		}
		SetAOICreationBlockedByGroup(blocked: true);
	}

	private void SetAOICreationBlockedByGroup(bool blocked)
	{
		m_IsAOICreationBlockedByGroup = blocked;
	}

	public bool TryGetSwimmingDepthRatio(out float swimmingDepthRatio)
	{
		if (BasicType != EWorldBasicType.NPC)
		{
			swimmingDepthRatio = 0f;
			return false;
		}
		CharacterControlSO characterControlSO = CharacterControlConfigManager.Get(TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId).resourceId).characterControl[0]);
		if (characterControlSO == null)
		{
			swimmingDepthRatio = 0f;
			return false;
		}
		swimmingDepthRatio = characterControlSO.swimmingDepthRatio;
		return true;
	}

	public bool TryGetColliderInfo(out float radius, out float height)
	{
		if (BasicType != EWorldBasicType.NPC)
		{
			radius = 0f;
			height = 0f;
			return false;
		}
		TDUnit data = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId).resourceId);
		List<float> colliderList = TDBaseTable<TDUnitColliderRuntimeTable, TDUnitColliderRuntime, int>.GetData(data.id).colliderList;
		radius = 0.3f;
		height = 1.6f;
		if (colliderList != null && colliderList.Count == 4)
		{
			radius = colliderList.get_Item(2);
			height = colliderList.get_Item(3);
		}
		if (radius > height / 2f)
		{
			radius = height / 2f;
		}
		Vector3 scale = m_CreateDataCache.scale;
		if (scale != Vector3.zero && scale.x > 0.01f)
		{
			radius *= scale.x;
			height *= scale.y;
			return true;
		}
		List<float> modelScale = data.GetModelScale();
		if (modelScale.Count >= 2)
		{
			radius *= modelScale.get_Item(0);
			height *= modelScale.get_Item(1);
		}
		return true;
	}

	public bool TryGetWadeDepth(out float wadeDepth)
	{
		bool flag = TryGetSwimmingDepthRatio(out var swimmingDepthRatio);
		bool flag2 = TryGetColliderInfo(out var _, out var height);
		wadeDepth = swimmingDepthRatio * height;
		return flag & flag2;
	}

	public void RegisterPreUpdateComponent(IUnitComponentPreUpdate component)
	{
		RegisterPreUpdate();
		m_PreUpdateComponents.Add(component);
	}

	public void DeregisterPreUpdateComponent(IUnitComponentPreUpdate component)
	{
		m_PreUpdateComponents.Remove(component);
		if (m_PreUpdateComponents.Count == 0)
		{
			DeregisterPreUpdate();
		}
	}

	public void OnPreUpdate(float deltaTime)
	{
		for (int i = 0; i < m_PreUpdateComponents.Count; i++)
		{
			m_PreUpdateComponents.get_Item(i).OnPreUpdate(deltaTime);
		}
	}

	protected void ClearPreUpdateComponents()
	{
		m_PreUpdateComponents.Clear();
		DeregisterPreUpdate();
	}

	private void RegisterPreUpdate()
	{
		if (!PreUpdateRegistered)
		{
			AzurWorld.worldUnitMgr.AddPreUpdateUnit(this);
			PreUpdateRegistered = true;
		}
	}

	private void DeregisterPreUpdate()
	{
		if (PreUpdateRegistered)
		{
			AzurWorld.worldUnitMgr.RemovePreUpdateUnit(this);
			PreUpdateRegistered = false;
		}
	}

	public void RegisterLateUpdateComponent(IUnitComponentLateUpdate component)
	{
		RegisterLateUpdate();
		m_LateUpdateComponents.Add(component);
	}

	public void DeregisterLateUpdateComponent(IUnitComponentLateUpdate component)
	{
		m_LateUpdateComponents.Remove(component);
		if (m_LateUpdateComponents.Count == 0)
		{
			DeregisterLateUpdate();
		}
	}

	public void OnLateUpdate(float deltaTime)
	{
		for (int i = 0; i < m_LateUpdateComponents.Count; i++)
		{
			m_LateUpdateComponents[i].OnLateUpdate(deltaTime);
		}
	}

	protected void ClearLateUpdateComponents()
	{
		m_LateUpdateComponents.Clear();
		DeregisterLateUpdate();
	}

	private void RegisterLateUpdate()
	{
		if (!LateUpdateRegistered)
		{
			AzurWorld.worldUnitMgr.AddLateUpdateUnit(this);
			LateUpdateRegistered = true;
		}
	}

	private void DeregisterLateUpdate()
	{
		if (LateUpdateRegistered)
		{
			AzurWorld.worldUnitMgr.RemoveLateUpdateUnit(this);
			LateUpdateRegistered = false;
		}
	}

	public void OnHiZVisibilityChanged(bool _visible)
	{
		ApplyHiZVisibility(_visible);
		RefreshBucketUpdateLod();
	}

	private void ApplyHiZVisibility(bool visible)
	{
		IWorldInstance worldInstance = WorldInstance;
		bool viewVisible = visible && ViewActive;
		bool active = visible && LogicActive;
		if (!(worldInstance is WorldInstance worldInstance2))
		{
			if (!(worldInstance is WorldItemEntity worldItemEntity))
			{
				if (worldInstance is AliveEntity aliveEntity)
				{
					aliveEntity.model.Get<BiologyAvatar>()?.allRenderers.Traversal((SkinnedMeshRenderer p) =>
					{
						p.forceRenderingOff = !viewVisible;
					});
				}
			}
			else
			{
				ItemModelControl itemModelControl = worldItemEntity.model as ItemModelControl;
				if (itemModelControl != null)
				{
					itemModelControl.meshRenderers.Traversal((MeshRenderer p) =>
					{
						p.forceRenderingOff = !viewVisible;
					});
					itemModelControl.skinnedMeshRenderers.Traversal((SkinnedMeshRenderer p) =>
					{
						p.forceRenderingOff = !viewVisible;
					});
				}
			}
		}
		else
		{
			worldInstance2.gameObject.SetActive(active);
		}
		LockMinTier = ((!visible) ? (ManualUpdateLodPresets.Resolve(ManualUpdateLodPreset.WorldUnitDefault).Bands.Length - 1) : 0);
	}

	protected void ResetHiZ(bool refreshBucketUpdateLod = true)
	{
		if (!DoHiZ)
		{
			return;
		}
		if (refreshBucketUpdateLod)
		{
			((IHiZVisibility)this).UpdateHiZVisibility(true, true);
		}
		else
		{
			m_HiZVisible = true;
			ApplyHiZVisibility(visible: true);
		}
		m_Transform = null;
		m_ItemBoundsOS = null;
		IWorldInstance worldInstance = WorldInstance;
		Transform transform;
		if (worldInstance is WorldInstance worldInstance2)
		{
			transform = worldInstance2.transform;
		}
		else
		{
			transform = ((!(worldInstance is WorldEntity worldEntity)) ? null : worldEntity.transform.GetRawTransform());
		}
		m_Transform = transform;
		if (m_Transform == null)
		{
			return;
		}
		if (!(worldInstance is VATInstance vATInstance))
		{
			if (!(worldInstance is NpcEntity npcEntity))
			{
				if (worldInstance is WorldItemEntity worldItemEntity)
				{
					TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(worldItemEntity.data.spawnerId);
					if (data != null)
					{
						TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
						if (data2.IsHasAABBData())
						{
							m_ItemBoundsOS = new GBox(data2.GetWorldItemAABBCenter(), data2.GetWorldItemAABBSize() / 2f);
						}
					}
				}
				else
				{
					MJLog.LogError("Unknown WorldInstance type {0}", worldInstance);
				}
			}
			else
			{
				BiologyAvatar biologyAvatar = npcEntity.model.Get<BiologyAvatar>();
				if (!(biologyAvatar == null))
				{
					int num = 0;
					Bounds bounds = default;
					foreach (SkinnedMeshRenderer allRenderer in biologyAvatar.allRenderers)
					{
						Bounds localBounds = allRenderer.localBounds;
						if (num++ == 0)
						{
							bounds = localBounds;
						}
						else
						{
							bounds.Encapsulate(localBounds);
						}
					}
					m_ItemBoundsOS = bounds;
				}
			}
		}
		else
		{
			GPUSkinNPCController activeGPUAnimControl = vATInstance.GetActiveGPUAnimControl();
			if (!(activeGPUAnimControl == null))
			{
				int num2 = 0;
				Bounds bounds2 = default;
				foreach (MeshRenderer meshRenderer in activeGPUAnimControl.MeshRenderers)
				{
					Bounds localBounds2 = meshRenderer.localBounds;
					if (num2++ == 0)
					{
						bounds2 = localBounds2;
					}
					else
					{
						bounds2.Encapsulate(localBounds2);
					}
				}
				m_ItemBoundsOS = bounds2;
			}
		}
		if (!m_ItemBoundsOS.HasValue || m_ItemBoundsOS.Value.size.sqrmagnitude() < 0.1f)
		{
			m_ItemBoundsOS = new GBox(new float3(0f, 2f, 0f), 2f);
		}
	}

	public Bounds GetBoundsWS()
	{
		if (m_ItemBoundsOS.HasValue && m_Transform != null)
		{
			return new Bounds((Vector3)m_ItemBoundsOS.Value.center + m_Transform.position, m_ItemBoundsOS.Value.size);
		}
		return default;
	}

	public bool CheckDirty()
	{
		if (IsDegradeSilenced)
		{
			IsNeedUpdate = false;
			return false;
		}
		return isCanRef;
	}

	public void ManualUpdate()
	{
		float deltaTime = TimeManager.globalTime - m_LastUpdateTime;
		if (m_LastUpdateTime == 0f)
		{
			deltaTime = TimeManager.globalDeltaTime;
		}
		Update(deltaTime);
		m_LastUpdateTime = TimeManager.globalTime;
		if (!AzurWorld.WorldElapseMgr.IsPaused(ETimePauseFlag.AzurWorld))
		{
			deltaTime = TimeManager.azurWorldTime - m_LastWorldUpdateTime;
			if (m_LastWorldUpdateTime == 0f)
			{
				deltaTime = TimeManager.globalDeltaTime;
			}
			WorldUpdate(deltaTime);
			m_LastWorldUpdateTime = TimeManager.azurWorldTime;
		}
	}

	protected virtual void InitLODPreset()
	{
		LODPreset = ManualUpdateLodPreset.WorldUnitDefault;
		if (ObjectType == EWorldObjectType.PuzzleItem)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
			if (data != null && data.aoiRange > 0f)
			{
				LODPreset = ManualUpdateLodPreset.None;
			}
		}
	}

	WorldUnit IWorldUnitUpdateOwner.GetUpdateOwner()
	{
		return this;
	}

	EWorldUnitUpdateLodLevel IWorldUnitUpdateLodInfo.GetUpdateLodLevel()
	{
		return m_UpdateLodLevel;
	}

	float IWorldUnitUpdateLodInfo.GetUpdateLodFrequencyFactor()
	{
		return m_UpdateLodFrequencyFactor;
	}

	protected void SetUpdateLod(EWorldUnitUpdateLodLevel lodLevel, int updateFrequencyDivisor)
	{
		if (updateFrequencyDivisor <= 0)
		{
			MJLog.LogError("WorldUnit update LOD frequency divisor must be greater than zero. Value: {0}, Type: {1}", updateFrequencyDivisor, GetType(), ELogModule.World);
			return;
		}
		float updateLodFrequencyFactor = 1f / (float)updateFrequencyDivisor;
		if (m_UpdateLodLevel != lodLevel || m_UpdateLodFrequencyDivisor != updateFrequencyDivisor)
		{
			m_UpdateLodLevel = lodLevel;
			m_UpdateLodFrequencyFactor = updateLodFrequencyFactor;
			m_UpdateLodFrequencyDivisor = updateFrequencyDivisor;
			m_UpdateLodVersion++;
		}
	}

	UnitUpdateBucketConfig IUnitBaseUpdate<IWorldUnitUpdateLodCalculate>.GetUpdateBucketConfig()
	{
		return UpdateBucketDefine.UpdateLodCalculateBucketConfig;
	}

	void IUnitBaseUpdate<IWorldUnitUpdateLodCalculate>.Update(in UpdateContext context)
	{
		CalculateUpdateLod();
	}

	void IWorldUnitUpdateLodCalculate.CalculateUpdateLod()
	{
		CalculateUpdateLod();
	}

	protected virtual void CalculateUpdateLod()
	{
		IReadOnlyList<WorldUnitUpdateLodDistanceConfig> updateLodDistanceConfigs = UpdateBucketDefine.UpdateLodDistanceConfigs;
		WorldUnitUpdateLodDistanceConfig worldUnitUpdateLodDistanceConfig;
		if (!TryGetAOIDistance2D(out var distance))
		{
			worldUnitUpdateLodDistanceConfig = updateLodDistanceConfigs.get_Item(5);
		}
		else
		{
			bool flag = false;
			worldUnitUpdateLodDistanceConfig = default;
			for (int i = 0; i < updateLodDistanceConfigs.Count; i++)
			{
				WorldUnitUpdateLodDistanceConfig worldUnitUpdateLodDistanceConfig2 = updateLodDistanceConfigs.get_Item(i);
				if (worldUnitUpdateLodDistanceConfig2.lodLevel != EWorldUnitUpdateLodLevel.NO_INSTANCE && !(distance > worldUnitUpdateLodDistanceConfig2.maxDistance))
				{
					worldUnitUpdateLodDistanceConfig = worldUnitUpdateLodDistanceConfig2;
					flag = true;
					break;
				}
			}
			if (!flag)
			{
				MJLog.LogError("WorldUnit update LOD distance did not match any configuration. Distance: {0}, Type: {1}", distance, GetType(), ELogModule.World);
				return;
			}
		}
		if (DoHiZ && !m_HiZVisible)
		{
			WorldUnitUpdateLodDistanceConfig worldUnitUpdateLodDistanceConfig3 = updateLodDistanceConfigs.get_Item(3);
			if (worldUnitUpdateLodDistanceConfig.updateFrequencyDivisor < worldUnitUpdateLodDistanceConfig3.updateFrequencyDivisor)
			{
				worldUnitUpdateLodDistanceConfig = worldUnitUpdateLodDistanceConfig3;
			}
		}
		SetUpdateLod(worldUnitUpdateLodDistanceConfig.lodLevel, worldUnitUpdateLodDistanceConfig.updateFrequencyDivisor);
	}

	private bool TryGetAOIDistance2D(out float distance)
	{
		distance = float.MaxValue;
		if (m_SceneComponent == null)
		{
			return false;
		}
		if (m_SceneComponent.TryGetCertainInstance<WorldEntity>(ESceneViewType.WorldEntity, out var instance))
		{
			distance = instance.AOIDist2D;
		}
		else
		{
			if (!m_SceneComponent.TryGetCertainInstance<WorldInstance>(ESceneViewType.WorldInstance, out var instance2))
			{
				return false;
			}
			distance = instance2.AOIDist2D;
		}
		return true;
	}

	internal bool TrySetBucketUpdateHandle(EUnitUpdateType updateType, in UpdateHandle handle)
	{
		return m_BucketUpdateHandles.TrySet(updateType, in handle);
	}

	internal UpdateHandle TakeBucketUpdateHandle(EUnitUpdateType updateType)
	{
		return m_BucketUpdateHandles.Take(updateType);
	}

	internal void InitializeBucketUpdateLod()
	{
		WorldUnitUpdateLodDistanceConfig worldUnitUpdateLodDistanceConfig = UpdateBucketDefine.UpdateLodDistanceConfigs.get_Item(5);
		m_UpdateLodLevel = worldUnitUpdateLodDistanceConfig.lodLevel;
		m_UpdateLodFrequencyFactor = worldUnitUpdateLodDistanceConfig.updateFrequencyFactor;
		m_UpdateLodFrequencyDivisor = worldUnitUpdateLodDistanceConfig.updateFrequencyDivisor;
		m_UpdateLodVersion = 0u;
		m_UpdateLodCalculateHandle = default;
	}

	internal void RefreshBucketUpdateLod()
	{
		CalculateUpdateLod();
	}

	internal void SetBucketUpdateLodNoInstance()
	{
		WorldUnitUpdateLodDistanceConfig worldUnitUpdateLodDistanceConfig = UpdateBucketDefine.UpdateLodDistanceConfigs.get_Item(5);
		SetUpdateLod(worldUnitUpdateLodDistanceConfig.lodLevel, worldUnitUpdateLodDistanceConfig.updateFrequencyDivisor);
	}

	internal void SetUpdateLodCalculateHandle(in UpdateHandle handle)
	{
		m_UpdateLodCalculateHandle = handle;
	}

	internal UpdateHandle TakeUpdateLodCalculateHandle()
	{
		UpdateHandle updateLodCalculateHandle = m_UpdateLodCalculateHandle;
		m_UpdateLodCalculateHandle = default;
		return updateLodCalculateHandle;
	}
}
