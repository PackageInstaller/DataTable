using System;
using System.Collections.Generic;
using Azur.Gameplay.CommonAction;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Asset;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Pool;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.STP;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World.UnitMove;
using Azur.Gameplay.Units.World.UnitRotate;
using Azur.Gameplay.Units.World.Utilities;
using Azur.Gameplay.World;
using Azur.Gameplay.World.Scriptable;
using Azur.Gameplay.World.Service.Map;
using Cysharp.Text;
using Lens.Framework;
using Lens.Framework.Avatar;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Units.World;

public class WorldNpc : WorldUnit, IAreaUint
{
	private NpcInOutComponent m_NpcInOutComponent;

	private EWorldNpcInstanceType m_NpcInstanceType;

	private WorldUnitAnimComponent m_WorldUnitAnimComponent;

	private STPStateComponent m_STPStateComponent;

	private UnitMoveComponent m_MoveComponent;

	private UnitRotateComponent m_RotateComponent;

	private GraphComponent m_GraphComponent;

	private TagAbilityComponent m_TagAbilityComponent;

	private UnitRenderComponent m_UnitRenderComponent;

	private VATSwitchBlockComponent m_VATSwitchBlockComponent;

	private GhostScannedComponent m_GhostScannedComponent;

	private Vector3 m_CachedPosition;

	private EObjActiveStats serverDataActive;

	private bool m_IsEntityValid;

	private bool m_IsVATInstanceValid;

	private Action m_StartSTPComp;

	private Action m_StopSTPComp;

	private const float C_FIRST_SPECIAL_IDLE_STP_APPRO_THRESHOLD_SQRT = 1f;

	private int? m_PrecheckedFirstSpecialIdleSTPId;

	public override string ClassName => "WorldNpc";

	public bool IsVATNPC { get; private set; }

	public bool IsSingleSTPNPC { get; private set; }

	public EWorldNpcInstanceType NpcInstanceType => m_NpcInstanceType;

	public EMoveTrack MoveTrack
	{
		get
		{
			if (!IsVATNPC)
			{
				return EMoveTrack.PureEntity;
			}
			return m_NpcInstanceType switch
			{
				EWorldNpcInstanceType.Entity => EMoveTrack.VATEntity, 
				EWorldNpcInstanceType.VAT => EMoveTrack.VATInstance, 
				_ => EMoveTrack.None, 
			};
		}
	}

	public override Vector3 logicPosition
	{
		get
		{
			EMoveTrack moveTrack = MoveTrack;
			if ((uint)(moveTrack - 2) <= 1u)
			{
				if (m_MoveComponent != null)
				{
					return m_MoveComponent.logicPosition;
				}
				return base.logicPosition;
			}
			return base.logicPosition;
		}
	}

	public override Quaternion logicRotation
	{
		get
		{
			EMoveTrack moveTrack = MoveTrack;
			if ((uint)(moveTrack - 2) <= 1u)
			{
				if (m_MoveComponent != null)
				{
					return m_MoveComponent.logicRotation;
				}
				return base.logicRotation;
			}
			return base.logicRotation;
		}
	}

	public float WalkSpeed { get; private set; }

	public float RunSpeed { get; private set; }

	protected override void OnCreate(VarList varlist)
	{
		base.OnCreate(varlist);
		serverDataActive = EObjActiveStats.None;
		LoadMoveSpeedConfig();
		m_NpcInstanceType = EWorldNpcInstanceType.None;
		IsVATNPC = WorldMapId != 0 && AzurWorld.worldNpcMgr.IsVATNPC(AzurWorld.Instance.CurWorldId, WorldMapId);
		int stpId = 0;
		IsSingleSTPNPC = WorldMapId != 0 && AzurWorld.worldNpcMgr.IsSingleSTP(AzurWorld.Instance.CurWorldId, WorldMapId, out stpId);
		HUDComponent.EnsureNamePlate();
		AddComponent<STPPreBookComponent>();
		if (!Dynamic)
		{
			m_NpcInOutComponent = AddComponent<NpcInOutComponent>();
		}
		if (IsVATNPC)
		{
			m_WorldUnitAnimComponent = AddComponent<WorldUnitAnimComponent>();
			m_WorldUnitAnimComponent.Init(m_SceneComponent);
			m_MoveComponent = AddComponent<UnitMoveComponent>();
			m_RotateComponent = AddComponent<UnitRotateComponent>();
			m_TagAbilityComponent = AddComponent<TagAbilityComponent>();
			m_STPStateComponent = AddComponent<STPStateComponent>();
			m_GraphComponent = AddComponent<GraphComponent>();
			m_GraphComponent.Init();
			m_VATSwitchBlockComponent = AddComponent<VATSwitchBlockComponent>();
		}
		m_UnitRenderComponent = AddComponent<UnitRenderComponent>();
		m_CachedPosition = WorldHelper.GetNaNVector3();
		MapObjSyncComponent component = GetComponent<MapObjSyncComponent>();
		if (component != null)
		{
			component.onRefresh = OnWorldObjDataRefresh;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (data.expandParams != null && data.expandParams.ContainsKey("isGhost"))
		{
			m_GhostScannedComponent = AddComponent<GhostScannedComponent>();
		}
		RegisterArea();
	}

	private void OnWorldObjDataRefresh(ObjectServerData serverData)
	{
		if (serverData == null)
		{
			serverDataActive = EObjActiveStats.None;
			return;
		}
		if (serverData.active && serverDataActive == EObjActiveStats.False && TDWorldmapTable.GetData(WorldMapId, AzurWorld.Instance.CurWorldId).KeepOnComplete && GetInstance<IWorldInstance>() is NpcEntity npcEntity && !AzurWorld.visbleMgr.IsEntityVisible(npcEntity.BindHandle))
		{
			AzurWorld.visbleMgr.SetEntityVisible(show: true, npcEntity.BindHandle.entity.data.entityId, EEntityHideSource.Common);
		}
		serverDataActive = ((!serverData.active) ? EObjActiveStats.False : EObjActiveStats.True);
	}

	protected override void OnDispose(VarList varlist = null)
	{
		serverDataActive = EObjActiveStats.None;
		m_PrecheckedFirstSpecialIdleSTPId = null;
		m_TagAbilityComponent = null;
		m_GraphComponent = null;
		m_MoveComponent = null;
		m_RotateComponent = null;
		m_STPStateComponent = null;
		m_WorldUnitAnimComponent = null;
		m_NpcInOutComponent = null;
		m_VATSwitchBlockComponent = null;
		m_GhostScannedComponent = null;
		m_CachedPosition = WorldHelper.GetNaNVector3();
		ClearForNpcEntity();
		ClearForVATInstance();
		m_NpcInOutComponent?.OnEntityDestroyed();
		UnRegisterArea();
		base.OnDispose(varlist);
	}

	public override bool TryGetAOIObjectCreateData(out AOIBaseInfo aoiCreateData, out WorldInstanceCreationData creationData)
	{
		aoiCreateData = default;
		creationData = m_CreateDataCache.ParseEntityCreateData();
		if (BasicType != EWorldBasicType.NPC)
		{
			MJLog.LogError("创建NPC AOI对象失败, BasicType不是NPC, SpawnerId: {0}", SpawnerId, ELogModule.NPCMgr);
			return false;
		}
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		aoiCreateData.pos = BornPos;
		aoiCreateData.isAlways = m_CreateDataCache.alwaysShow;
		aoiCreateData.itemRangeCallbacks = this;
		aoiCreateData.aoiRange = data.aoiRange;
		aoiCreateData.ignoreAoiHeightLimit = data.aoiHeight;
		aoiCreateData.logicType = (IsVATNPC ? EAOILogicType.SimplifiedNpc : EAOILogicType.Npc);
		creationData.worldUnitId = id;
		creationData.objectType = ObjectType;
		creationData.basicType = BasicType;
		creationData.dynamic = Dynamic;
		creationData.callback = this;
		creationData.aoiCallbacks = this;
		WorldLoadPriorityUtility.TryGetLoadPriority(WorldMapId, SpawnerId, Dynamic, out var loadPriority);
		creationData.loadPriority = loadPriority;
		return true;
	}

	protected override void OnAOIObjectChange()
	{
		base.OnAOIObjectChange();
		if (WorldMapId != 0)
		{
			AzurWorld.worldNpcMgr.OnWorldNpcAOIObjectChange(WorldMapId);
		}
	}

	protected override void OnPreWorldInstanceCreate()
	{
		DispatchPreViewCreate();
	}

	protected override void OnWorldInstanceCreated(IWorldInstance worldInstance)
	{
		Vector3 vector = Vector3.negativeInfinity;
		if (worldInstance == null)
		{
			m_PrecheckedFirstSpecialIdleSTPId = null;
			DispatchPreViewDestroy();
			InitForNoInstance();
			DispatchPostViewDestroy();
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: false);
		}
		else if (worldInstance is NpcEntity npcEntity)
		{
			InitForNpcEntity(npcEntity.BindHandle);
			TryApplyMainRoleAvatar(npcEntity);
			DispatchPostViewCreate();
			m_NpcInOutComponent?.OnEntityCreated();
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: true);
			vector = npcEntity.transform.position;
		}
		else if (worldInstance is VATInstance vATInstance)
		{
			InitForVATInstance(vATInstance);
			DispatchPostViewCreate();
			m_NpcInOutComponent?.OnEntityCreated();
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: true);
			vector = vATInstance.transform.position;
		}
		RefreshLogicActive();
		RefreshViewActive();
		TryTeleport(vector);
		if (worldInstance != null)
		{
			CheckFirstSpecialIdleSTP(vector);
		}
		DispatchInstanceCreated(worldInstance);
	}

	private void TryApplyMainRoleAvatar(NpcEntity npcEntity)
	{
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(SpawnerId);
		if (!(data == null) && (!string.IsNullOrEmpty(data.GetExpandParam("mainRoleFemaleId")) || !string.IsNullOrEmpty(data.GetExpandParam("mainRoleMaleId"))))
		{
			AvatarData avatarData = AzurWorld.avatarMgr?.GetSelfData();
			if (avatarData != null)
			{
				AvatarData avatarData2 = avatarData.Clone();
				avatarData2.ClearClothes();
				AzurWorld.avatarMgr.SetAvatar(npcEntity.model, avatarData2, npcEntity.GetUnitId());
			}
		}
	}

	protected override void OnAOIItemGoOutOfRange(IAOIItem aoiItem)
	{
		DispatchInstanceDestroy();
		isCanRef = false;
		OnRefresh?.Invoke(this);
		if (m_GameplayTagContainer != null)
		{
			ClassManager.Free(m_GameplayTagContainer);
			m_GameplayTagContainer = null;
		}
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitActiveStateChange, VarList.Get() < id < WorldMapId < value: false);
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldUnitGameObjectChange, VarList.Get() < id < WorldMapId < value: false);
		if (aoiItem is AOIItemNPC aOIItemNPC)
		{
			m_CachedPosition = aOIItemNPC.GetPos();
		}
		else if (aoiItem is AOIItem_SimplifiedNPC aOIItem_SimplifiedNPC)
		{
			m_CachedPosition = aOIItem_SimplifiedNPC.GetPos();
		}
		m_NpcInOutComponent?.OnEntityDestroyed();
		ClearForNpcEntity();
		ClearForVATInstance();
		InitForNoInstance();
	}

	public void SetCachedSpawnRotation(Quaternion rotation)
	{
		BornRot = rotation;
		m_CreateDataCache.rot = rotation;
	}

	public void SetCachedPosition(Vector3 newPos)
	{
		m_CachedPosition = newPos;
	}

	public bool TryResetSpawnPoseForTimeSkip(Vector3 pos, Quaternion rot)
	{
		if (m_DefaultAOIContainerId == 0 || !TryGetAOIObjectCreateData(out var aoiCreateData, out var creationData))
		{
			return false;
		}
		DispatchPreViewDestroy();
		m_STPStateComponent?.ResetForTimeSkip();
		m_WorldUnitAnimComponent?.ResetForTimeSkip();
		DestroyAOIObject();
		DispatchPostViewDestroy();
		m_PrecheckedFirstSpecialIdleSTPId = null;
		SetCachedPosition(pos);
		SetCachedSpawnRotation(rot);
		aoiCreateData.pos = pos;
		creationData.pos = pos;
		creationData.rot = rot;
		CreateAOIOject(ref aoiCreateData, ref creationData);
		return true;
	}

	public void TryHideAndWaitCameraShow()
	{
		if (m_NpcInOutComponent != null && m_NpcInOutComponent.IsRandomBorn)
		{
			m_NpcInOutComponent.HideAndWaitCameraShow();
		}
	}

	public void SetIsForcedShowNpc(bool value)
	{
		if (m_NpcInOutComponent != null)
		{
			m_NpcInOutComponent.SetIsForcedShowNpc(value);
		}
	}

	public bool IsNpcDisappeared()
	{
		return m_NpcInOutComponent?.IsDisappeared() ?? false;
	}

	public bool IsNpcDisappearing()
	{
		return m_NpcInOutComponent?.IsDisappearing() ?? false;
	}

	public override Vector3 GetCurrentPos()
	{
		if (m_SceneComponent == null)
		{
			return Vector3.negativeInfinity;
		}
		if (m_SceneComponent.TryGetCurrentPos(out var pos))
		{
			return pos;
		}
		if (TryGetAOIPosition(out pos))
		{
			return pos;
		}
		return AzurWorld.worldNpcMgr.GetSpawnPos(AzurWorld.Instance.CurWorldId, WorldMapId);
	}

	public bool TryTeleport(Vector3 pos)
	{
		if (m_MoveComponent != null)
		{
			m_MoveComponent.Teleport(pos, logicRotation);
			return true;
		}
		return false;
	}

	public override void RecordGroundCorrection(Vector3 pos)
	{
		EMoveTrack moveTrack = MoveTrack;
		if ((uint)(moveTrack - 2) <= 1u)
		{
			if (m_MoveComponent != null)
			{
				m_MoveComponent.RecordGroundCorrection(pos);
			}
			else
			{
				base.RecordGroundCorrection(pos);
			}
		}
		else
		{
			base.RecordGroundCorrection(pos);
		}
	}

	public bool TryGetInstancePos(out Vector3 pos)
	{
		return m_SceneComponent.TryGetCurrentPos(out pos);
	}

	public bool TrySetPosition(Vector3 pos)
	{
		return m_SceneComponent.TrySetPosition(pos);
	}

	public bool TryGetAOIPosition(out Vector3 pos)
	{
		pos = m_CachedPosition;
		return !m_CachedPosition.IsNaN();
	}

	public bool TryGetScale(out Vector3 scale)
	{
		return m_SceneComponent.TryGetCurrentScale(out scale);
	}

	private void InitForNoInstance()
	{
		m_NpcInstanceType = EWorldNpcInstanceType.None;
		m_IsEntityValid = false;
		m_IsVATInstanceValid = false;
		m_SceneComponent?.ClearAll();
		DispatchViewTypeSwitchEvent();
	}

	private void InitForNpcEntity(EntityHandle entityHandle)
	{
		m_NpcInstanceType = EWorldNpcInstanceType.Entity;
		NpcEntity entity = entityHandle.GetEntity<NpcEntity>();
		m_SceneComponent.Init(ESceneViewType.WorldEntity, entity.data.entityId);
		AzurWorld.Instance.SetEntityAttachToNode(entityHandle, m_ObjectRootNode);
		AzurWorld.InteractMgr.TryRemoveWorldInteractComponent(entityHandle);
		AzurWorld.InteractMgr.TryAddWorldInteractComponent(entityHandle);
		CheckEntityOnMobileLODLevel(entityHandle);
		GetComponent<InteractionComponent>()?.RefreshInteract();
		if (AzurWorld.WorldUnitGroupManager.TryGetUnitParentPlatformTransform(WorldMapId, out var platformTransform) && (bool)entity.characterMovement)
		{
			entity.characterMovement.SetNPCLocalSpaceTransform(platformTransform);
		}
		m_IsEntityValid = true;
		DispatchViewTypeSwitchEvent();
		EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldNpcEntityCreated, VarList.Get() < id < WorldMapId < value: true);
	}

	protected override void OnFromVATInstanceSwitch2Entity(EntityHandle handle, VATInstance vatInstance)
	{
		if (handle.entity is NpcEntity)
		{
			InitForNpcEntity(handle);
			ClearForVATInstance();
			RefreshLogicActive();
			RefreshViewActive();
			ResetHiZ();
		}
	}

	private void ClearForNpcEntity()
	{
		if (m_IsEntityValid)
		{
			m_SceneComponent?.Clear(ESceneViewType.WorldEntity);
			GetComponent<InteractionComponent>()?.RemoveInteract();
			EventAdapter<EWorldObjectEvent>.instance.Dispatch(EWorldObjectEvent.WorldNpcEntityCreated, VarList.Get() < id < WorldMapId < value: false);
			m_IsEntityValid = false;
		}
	}

	private AvatarBehaviour GetHumanoidAvatar(EntityHandle entityHandle)
	{
		if (!entityHandle.IsValid())
		{
			return null;
		}
		NpcEntity entity = entityHandle.GetEntity<NpcEntity>();
		if (entity == null)
		{
			return null;
		}
		if (entity.worldData.worldType != EWorldObjectType.Npc)
		{
			return null;
		}
		return entity.avatarBehaviour;
	}

	private BiologyAvatar GetHumanoidBiologyAvatar(EntityHandle entityHandle)
	{
		if (!entityHandle.IsValid())
		{
			return null;
		}
		NpcEntity entity = entityHandle.GetEntity<NpcEntity>();
		if (entity == null)
		{
			return null;
		}
		if (entity.worldData.worldType != EWorldObjectType.Npc)
		{
			return null;
		}
		BiologyAvatar biologyAvatar = entity.model.Get<BiologyAvatar>();
		if (!biologyAvatar)
		{
			return null;
		}
		return biologyAvatar;
	}

	private void InitForVATInstance(VATInstance instance)
	{
		m_NpcInstanceType = EWorldNpcInstanceType.VAT;
		m_SceneComponent.Init(ESceneViewType.WorldInstance, instance.worldInstanceId);
		if ((bool)instance)
		{
			AzurWorld.Instance.SetWorldInstanceAttachToNode(instance, m_ObjectRootNode);
			instance.InitRVOController(EColliderDefinitionType.Npc);
		}
		if (m_StartSTPComp == null)
		{
			m_StartSTPComp = StartVATSTPComponent;
		}
		if (m_StopSTPComp == null)
		{
			m_StopSTPComp = StopVATSTPComponent;
		}
		m_IsVATInstanceValid = true;
		DispatchViewTypeSwitchEvent();
	}

	protected override void OnFromEntitySwitch2VATInstance(EntityHandle entityHandle, VATInstance vatInstance)
	{
		InitForVATInstance(vatInstance);
		ClearForNpcEntity();
		RefreshLogicActive();
		RefreshViewActive();
		ResetHiZ();
	}

	private void StartVATSTPComponent()
	{
	}

	private void StopVATSTPComponent()
	{
	}

	private void ClearForVATInstance()
	{
		if (m_IsVATInstanceValid)
		{
			m_SceneComponent?.Clear(ESceneViewType.WorldInstance);
			m_IsVATInstanceValid = false;
		}
	}

	public void StartSTPState(int stpId, float stateDuration, IReadOnlyList<CommonActionDataBase> actionDataList, bool isRandomAction, Action onSTPStateComplete = null)
	{
		m_STPStateComponent?.StartSTPState(stpId, stateDuration, actionDataList, isRandomAction, onSTPStateComplete);
	}

	public void TryStopSTPState()
	{
		m_STPStateComponent?.TryStopSTPState();
	}

	public void TryStopSpecialIdle(Action onSpecialIdleOut)
	{
		m_STPStateComponent?.CheckSpecialIdleOut(onSpecialIdleOut);
	}

	public int GetCurrentSTPId()
	{
		if (m_STPStateComponent == null)
		{
			return 0;
		}
		return m_STPStateComponent.STPId;
	}

	public void AddOnSTPStateStartListener(Action<int> listener)
	{
		m_STPStateComponent?.AddOnSTPStateStartListener(listener);
	}

	public void RemoveOnSTPStateStartListener(Action<int> listener)
	{
		m_STPStateComponent?.RemoveOnSTPStateStartListener(listener);
	}

	public bool SetReachSTPPos(bool isReach)
	{
		if (m_STPStateComponent == null)
		{
			return false;
		}
		m_STPStateComponent.SetReachSTPPos(isReach);
		return true;
	}

	public bool GetIsReachSTPPos()
	{
		if (m_STPStateComponent == null)
		{
			return false;
		}
		return m_STPStateComponent.HasReachedSTPPos;
	}

	private void DispatchViewTypeSwitchEvent()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitSwitchViewType worldUnitSwitchViewType)
			{
				worldUnitSwitchViewType.OnSwitchViewType(m_NpcInstanceType);
			}
		}
	}

	private void DispatchPreViewCreate()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitViewLifeCycle worldUnitViewLifeCycle)
			{
				worldUnitViewLifeCycle.OnPreWorldUnitViewCreate();
			}
		}
	}

	private void DispatchPostViewCreate()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitViewLifeCycle worldUnitViewLifeCycle)
			{
				worldUnitViewLifeCycle.OnPostWorldUnitViewCreate();
			}
		}
	}

	private void DispatchPreViewDestroy()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitViewLifeCycle worldUnitViewLifeCycle)
			{
				worldUnitViewLifeCycle.OnPreWorldUnitViewDestroy();
			}
		}
	}

	private void DispatchPostViewDestroy()
	{
		for (int i = 0; i < m_Components.Count; i++)
		{
			if (m_Components.get_Item(i) is IWorldUnitViewLifeCycle worldUnitViewLifeCycle)
			{
				worldUnitViewLifeCycle.OnPostWorldUnitViewDestroy();
			}
		}
	}

	protected override bool CanWorldUpdate()
	{
		return LogicActive;
	}

	protected override void OnLogicActive()
	{
		if (LogicActive)
		{
			RemoveBlockSource(EVATNPCSwitchBlockSource.Hidden);
		}
		else
		{
			AddBlockSource(EVATNPCSwitchBlockSource.Hidden);
		}
	}

	public bool HasActiveAbility(string abilityPath)
	{
		if (m_TagAbilityComponent == null)
		{
			return false;
		}
		return m_TagAbilityComponent.HasActiveAbility(abilityPath);
	}

	public bool ModuleAddTagAbility(in TagAbilityComponent.ModuleToUnitTagAbilityChange args)
	{
		if (m_TagAbilityComponent == null)
		{
			return false;
		}
		return m_TagAbilityComponent.ModuleAddTagAbility(args);
	}

	public bool ModuleRemoveTagAbility(in TagAbilityComponent.ModuleToUnitTagAbilityChange args)
	{
		if (m_TagAbilityComponent == null)
		{
			return false;
		}
		return m_TagAbilityComponent.ModuleRemoveTagAbility(args);
	}

	public void DispatchEventL2C(EL2CType type, BaseEventArgs args)
	{
		switch (type)
		{
		case EL2CType.EnterStory:
			if (m_STPStateComponent == null || !m_STPStateComponent.IsSitting)
			{
				TagAbilityComponent.ModuleToUnitTagAbilityChange args3 = new TagAbilityComponent.ModuleToUnitTagAbilityChange
				{
					abilityPath = "conversation",
					module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Story
				};
				ModuleAddTagAbility(in args3);
				m_MoveComponent?.SetDialogBlocked(blocked: true);
			}
			break;
		case EL2CType.ExitStory:
		{
			TagAbilityComponent.ModuleToUnitTagAbilityChange args4 = new TagAbilityComponent.ModuleToUnitTagAbilityChange
			{
				abilityPath = "conversation",
				module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Story
			};
			ModuleRemoveTagAbility(in args4);
			m_MoveComponent?.SetDialogBlocked(blocked: false);
			break;
		}
		case EL2CType.RefreshShopShowState:
			if (args is ShopEventArgs e)
			{
				TagAbilityComponent.ModuleToUnitTagAbilityChange args2 = new TagAbilityComponent.ModuleToUnitTagAbilityChange
				{
					module = TagAbilityComponent.ModuleToUnitTagAbilityChange.ETagAbilityChangeModule.Shop
				};
				if (e.bShow)
				{
					ModuleAddTagAbility(in args2);
				}
				else
				{
					ModuleRemoveTagAbility(in args2);
				}
			}
			break;
		}
	}

	private void LoadMoveSpeedConfig()
	{
		RunSpeed = 5f;
		WalkSpeed = RunSpeed * 0.2f;
		if (TryGetAnimatorConfigAttributeCode(m_CreateDataCache.spawnerId, out var animatorConfig))
		{
			string address = ZString.Format("Assets/ResourcesAssets/Config/World/VATNPC/MoveSpeed/{0}.asset", animatorConfig);
			if (AssetManager.Instance.HasAsset(address))
			{
				AssetManager.Instance.LoadAssetAsync<WorldNpcMoveSpeedConfig>(address, EAssetOperationModule.World, OnAssetLoaded, LoadPriority.High);
			}
		}
	}

	private void OnAssetLoaded(AssetOperation assetOp)
	{
		WorldNpcMoveSpeedConfig asset = assetOp.GetAsset<WorldNpcMoveSpeedConfig>();
		WalkSpeed = ((asset.walkSpeed == 0f) ? WalkSpeed : asset.walkSpeed);
		RunSpeed = ((asset.runSpeed == 0f) ? RunSpeed : asset.runSpeed);
		assetOp.Dispose();
	}

	private bool TryGetAnimatorConfigAttributeCode(int spawnerId, out string animatorConfig)
	{
		animatorConfig = string.Empty;
		TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(spawnerId);
		if (data == null)
		{
			return false;
		}
		TDUnit data2 = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(data.resourceId);
		if (data2 == null)
		{
			return false;
		}
		if (data2.animatorConfig.Length == 0)
		{
			return false;
		}
		animatorConfig = data2.animatorConfig[0];
		int num = animatorConfig.IndexOf('_') + 1;
		int num2 = animatorConfig.LastIndexOf('.');
		animatorConfig = animatorConfig.Substring(num, num2 - num);
		return true;
	}

	public bool IsMovingForSimplifiedNPC()
	{
		if (m_MoveComponent != null)
		{
			return m_MoveComponent.IsMoving;
		}
		return false;
	}

	public void StartDissolve(float dissloveTime, bool isShow, Action doneCb)
	{
		m_UnitRenderComponent?.StartDissolve(dissloveTime, isShow, doneCb);
	}

	public void StartFade(float fadeTime, bool isShow, Action doneCb)
	{
		m_UnitRenderComponent?.StartFade(fadeTime, isShow, doneCb);
	}

	public void SetFade(float val)
	{
		m_UnitRenderComponent?.SetFade(val);
	}

	public void AddBlockSource(EVATNPCSwitchBlockSource source)
	{
		m_VATSwitchBlockComponent?.AddBlockSource(source);
	}

	public void RemoveBlockSource(EVATNPCSwitchBlockSource source)
	{
		m_VATSwitchBlockComponent?.RemoveBlockSource(source);
	}

	private void CheckEntityOnMobileLODLevel(EntityHandle entityHandle)
	{
	}

	private int GetInstId()
	{
		int num = TryGetEntityId();
		if (num != 0)
		{
			return num;
		}
		return TryGetWorldInstanceId();
	}

	public void RegisterArea()
	{
		_ = gameplayTagContainer;
		AzurWorld.areaManager.RegisterAreaUint(this);
	}

	public void UnRegisterArea()
	{
		AzurWorld.areaManager.UnregisterAreaUint(this);
	}

	public bool CheckPassGamePlayTagCheck(string tag)
	{
		return gameplayTagContainer.HasTag(tag);
	}

	public Vector3 GetPosition()
	{
		return GetCurrentPos();
	}

	public string GetDebugMonoShowName()
	{
		string text = m_SceneComponent?.TryGetCurrentName();
		if (string.IsNullOrEmpty(text))
		{
			return $"worldnpc-{WorldMapId}";
		}
		return text;
	}

	public int GetLogShowId()
	{
		int instId = GetInstId();
		if (instId == 0)
		{
			return WorldMapId;
		}
		return instId;
	}

	public bool CanCheckAreaPre()
	{
		return GetInstId() != 0;
	}

	public bool PreCheckFirstSpecialIdleSTP(Vector3 npcPos, out int stpId)
	{
		stpId = 0;
		m_PrecheckedFirstSpecialIdleSTPId = 0;
		if (!FindSTP(new GameplayTag("STP"), 0, lastNavigateFailed: false, out var targetSTPId, out var _, out var _))
		{
			return false;
		}
		STPUnit sTPUnit = AzurWorld.STPMgr.GetSTPUnit(targetSTPId);
		if (sTPUnit == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(sTPUnit.Config.specialIdle))
		{
			return false;
		}
		if (!FirstSpecialSTPCheckPosApproximate(npcPos, sTPUnit.Config.Position))
		{
			return false;
		}
		stpId = targetSTPId;
		m_PrecheckedFirstSpecialIdleSTPId = stpId;
		return true;
	}

	private void CheckFirstSpecialIdleSTP(Vector3 npcPos)
	{
		VATInstance instance = null;
		m_SceneComponent?.GetInstance<VATInstance>(out instance);
		int? precheckedSTPId = (instance ? new int?(m_PrecheckedFirstSpecialIdleSTPId.GetValueOrDefault()) : ((int?)null));
		m_PrecheckedFirstSpecialIdleSTPId = null;
		if (!TryStartFirstSpecialIdleSTP(npcPos, precheckedSTPId, instance) && (bool)instance)
		{
			instance.EnsureAnimGroupAsset(0, null);
		}
	}

	private bool TryStartFirstSpecialIdleSTP(Vector3 npcPos, int? precheckedSTPId, VATInstance vatInstance)
	{
		int targetSTPId;
		Vector3 targetSTPPos;
		bool enablePreciseMoveSetting;
		if (precheckedSTPId.HasValue)
		{
			targetSTPId = precheckedSTPId.Value;
			if (targetSTPId == 0)
			{
				return false;
			}
		}
		else if (!FindSTP(new GameplayTag("STP"), 0, lastNavigateFailed: false, out targetSTPId, out targetSTPPos, out enablePreciseMoveSetting))
		{
			return false;
		}
		STPUnit sTPUnit = AzurWorld.STPMgr.GetSTPUnit(targetSTPId);
		if (sTPUnit == null)
		{
			return false;
		}
		if (string.IsNullOrEmpty(sTPUnit.Config.specialIdle))
		{
			return false;
		}
		if (!FirstSpecialSTPCheckPosApproximate(npcPos, sTPUnit.Config.Position))
		{
			return false;
		}
		if (!sTPUnit.HasTag(new GameplayTag("STP")))
		{
			return false;
		}
		if ((bool)vatInstance && !vatInstance.IsAnimGroupAssetLoaded(targetSTPId))
		{
			return false;
		}
		if (m_STPStateComponent != null)
		{
			m_STPStateComponent.SetReachSTPPos(hasReached: true);
			if (!sTPUnit.TriggerWorldUnitFirstSpecialSTP(id))
			{
				m_STPStateComponent.SetReachSTPPos(hasReached: false);
				return false;
			}
			m_STPStateComponent.PrepareFirstSpecialIdleSitting(sTPUnit.Config.specialIdle);
		}
		else
		{
			if (m_SceneComponent == null || !m_SceneComponent.GetInstance<NpcEntity>(out var instance))
			{
				return false;
			}
			instance.data.SetReachedSTPPos(isReached: true);
			if (!sTPUnit.TriggerEntityFirstSpecialSTP(instance.data.entityId))
			{
				instance.data.SetReachedSTPPos(isReached: false);
				return false;
			}
		}
		m_SceneComponent.TrySetPosition(sTPUnit.Config.Position);
		m_SceneComponent.TrySetRotation(Quaternion.Euler(sTPUnit.Config.Rotation));
		NpcEntity instance2;
		if (m_WorldUnitAnimComponent != null)
		{
			m_WorldUnitAnimComponent.PlayWorldAnimation(sTPUnit.Config.specialIdle, float.MaxValue, null, 0, 0f);
		}
		else if (m_SceneComponent != null && m_SceneComponent.GetInstance<NpcEntity>(out instance2))
		{
			instance2.data.animator.Play(sTPUnit.Config.specialIdle);
		}
		return true;
	}

	private bool FirstSpecialSTPCheckPosApproximate(Vector3 npcPos, Vector3 stpPos)
	{
		return (npcPos - stpPos).sqrMagnitude < 1f;
	}

	public bool FindSTP(GameplayTag targetSTPTag, int lastSTPId, bool lastNavigateFailed, out int targetSTPId, out Vector3 targetSTPPos, out bool enablePreciseMoveSetting)
	{
		targetSTPId = 0;
		targetSTPPos = Vector3.zero;
		enablePreciseMoveSetting = false;
		int num = 0;
		TDWorldmap value = ((WorldMapId <= 0) ? default(TDWorldmap) : TDWorldmapTable.GetData(WorldMapId, AzurWorld.proxyCenter.curWorldId));
		IReadOnlyList<int> commonTagList;
		IReadOnlyList<int> value2;
		if (value != null)
		{
			commonTagList = value.GetCommonTagList;
			if (!IsVATNPC)
			{
				num = TryGetEntityId();
			}
		}
		else if (IsVATNPC && PropertyVariable.GetRuntimeValue<IReadOnlyList<int>>("STPCommonTagList", out value2))
		{
			commonTagList = value2;
		}
		else
		{
			if (m_SceneComponent == null || !m_SceneComponent.TryGetCertainInstance<NpcEntity>(ESceneViewType.WorldEntity, out var instance) || !instance.data.PropertyVariable.GetRuntimeValue<IReadOnlyList<int>>("STPCommonTagList", out var value3))
			{
				return false;
			}
			commonTagList = value3;
			num = instance.data.entityId;
		}
		List<STPUnit> stpList = AzurCollectionPool<List<STPUnit>, STPUnit>.Get();
		stpList.Clear();
		AzurWorld.STPMgr.GetFilterSTPObjects(commonTagList, stpList);
		if (num == 0)
		{
			FilterSTPListWithWorldUnit(ref stpList, targetSTPTag);
		}
		else
		{
			FilterSTPListWithEntity(ref stpList, targetSTPTag, num);
		}
		if ((stpList.Count <= 1) & lastNavigateFailed)
		{
			AzurCollectionPool<List<STPUnit>, STPUnit>.Release(stpList);
			return false;
		}
		int num2 = UnityEngine.Random.Range(0, stpList.Count);
		for (int i = 0; i < stpList.Count; i++)
		{
			int index = (num2 + i) % stpList.Count;
			STPUnit sTPUnit = stpList.get_Item(index);
			bool flag = lastSTPId == sTPUnit.ConfigID;
			if (stpList.Count == 1 || !flag)
			{
				targetSTPPos = sTPUnit.Position;
				targetSTPId = sTPUnit.ConfigID;
				enablePreciseMoveSetting = !flag && sTPUnit.EnablePrecisePosition;
				break;
			}
		}
		stpList.Clear();
		AzurCollectionPool<List<STPUnit>, STPUnit>.Release(stpList);
		return targetSTPId != 0;
	}

	private void FilterSTPListWithWorldUnit(ref List<STPUnit> stpList, GameplayTag stpGameplayTag)
	{
		for (int num = stpList.Count - 1; num >= 0; num--)
		{
			STPUnit sTPUnit = stpList.get_Item(num);
			if (sTPUnit == null || !sTPUnit.HasTag(stpGameplayTag) || !sTPUnit.CanTriggerWorldUnit(id))
			{
				stpList.RemoveAt(num);
			}
		}
	}

	private void FilterSTPListWithEntity(ref List<STPUnit> stpList, GameplayTag stpGameplayTag, int entityId)
	{
		for (int num = stpList.Count - 1; num >= 0; num--)
		{
			STPUnit sTPUnit = stpList.get_Item(num);
			if (sTPUnit == null || !sTPUnit.HasTag(stpGameplayTag) || !sTPUnit.CanTrigger(entityId))
			{
				stpList.RemoveAt(num);
			}
		}
	}
}
