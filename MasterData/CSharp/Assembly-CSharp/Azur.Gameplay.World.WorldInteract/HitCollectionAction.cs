using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.Core.Net;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.PlayerModule;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.UI;
using Lens.Gameplay.UI.Home;
using UnityEngine;

namespace Azur.Gameplay.World.WorldInteract;

public class HitCollectionAction : WorldInteractActionBase
{
	private static int s_IsCollectingEntityId;

	private WorldEntity m_Entity;

	private TDWorldBreakableTemplate m_Template;

	private TDWorldBreakableOverwrite m_Overwrite;

	private float m_EntitySize;

	private int m_ToolTypeId;

	private float m_HitRange;

	private int m_Damage;

	private string m_ToolTypeName = string.Empty;

	private int m_EntityId;

	private bool m_IsRemoved;

	private int m_HeroEntityId;

	private bool m_FirstHitTipTried;

	private ulong m_RideMountId;

	private double m_CollectStartServerTime;

	public override void InitAction(WorldInteractObject interact)
	{
		base.InitAction(interact);
		m_Entity = Host.GetWorldEntity();
		m_IsRemoved = false;
		m_EntityId = ((m_Entity != null) ? m_Entity.data.entityId : 0);
		InitTable();
		TDCollectionToolType data = TDBaseTable<TDCollectionToolTypeTable, TDCollectionToolType, int>.GetData(m_ToolTypeId);
		if (data != null)
		{
			m_ToolTypeName = data.name.value;
			if (Data != null)
			{
				Data.OverrideBtnIcon = data.icon.SafeGetDataSlient(0);
			}
		}
		GameFlow.flowEvent.Listen(EGameFlowEvent.CutWorldStart, OnStartCutworldOrScnensOperation);
		GameFlow.flowEvent.Listen(EGameFlowEvent.StartScnensOperation, OnStartCutworldOrScnensOperation);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.HitStone, OnHitStone);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.CollectionBreak, OnCollectionBreak);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.StartCutStone, OnStartCutStone);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnProto9103WmctSpecialFire, OnProto9103WmctSpecialFire);
		m_RideMountId = AzurWorld.mountMgr.GetRideMountId();
		AzurWorld.mountMgr.RegisterEvent(EMountEvent.EMountChangeMount, OnMountChanged);
		RefreshOutlineField(WorldInteractActionInvoker.GetPlayerStatus());
		NetManager.RegisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
	}

	private void InitTable()
	{
		if (m_Entity != null)
		{
			TDWorldSpawner data = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(m_Entity.worldData.spawnerId);
			TDWorldItem data2 = TDBaseTable<TDWorldItemTable, TDWorldItem, int>.GetData(data.resourceId);
			bool flag = Data.btnName != null && !string.IsNullOrEmpty(Data.btnName.Value);
			if ((data != null) & flag)
			{
				Data.SetCustomBtnName(data.name.value);
			}
			m_Overwrite = TDBaseTable<TDWorldBreakableOverwriteTable, TDWorldBreakableOverwrite, int>.GetData(data2.overwriteId);
			m_Template = TDBaseTable<TDWorldBreakableTemplateTable, TDWorldBreakableTemplate, int>.GetData(data2.templateId);
			if (m_Overwrite.toolTypeID != 0)
			{
				m_ToolTypeId = m_Overwrite.toolTypeID;
				m_HitRange = m_Overwrite.itemDistance;
			}
			else if (m_Template.toolTypeID != 0)
			{
				m_ToolTypeId = m_Template.toolTypeID;
				m_HitRange = m_Template.itemDistance;
			}
		}
	}

	public override void OnUIBtnSelected()
	{
		if (s_IsCollectingEntityId == 0 || s_IsCollectingEntityId == m_EntityId)
		{
			WorldAdapter.CheckCollectionToolTrigger(isIn: true, m_ToolTypeId);
		}
	}

	public override bool CanTrigger(bool inRange, WorldInteractData data)
	{
		if (GameFlow.inLoading)
		{
			return false;
		}
		if (EntityManager.ControllingEntity?.entity?.data == null)
		{
			return false;
		}
		if (!(Host.GetWorldEntity() is WorldItemEntity worldItemEntity))
		{
			return false;
		}
		BreakableItem breakableItem = GetBreakableItem(worldItemEntity.data.entityId);
		if (breakableItem == null || breakableItem.GetHp() <= 0)
		{
			return false;
		}
		AliveEntity entity = EntityManager.ControllingEntity.GetEntity<AliveEntity>();
		bool flag = entity.data.skillSyncInfo.curSkillId > 0;
		EFsmStateType currentStateType = entity.state.GetCurrentStateType();
		if (AzurWorld.InteractMgr == null)
		{
			return false;
		}
		bool flag2 = AzurWorld.InteractMgr.collectActionValidState.Contains(currentStateType);
		bool isKiBoTransformMainControl = AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl;
		if (inRange && !flag && !BattleManager.IsInBattle(EntityManager.ControllingEntity))
		{
			return isKiBoTransformMainControl | flag2;
		}
		return false;
	}

	public override void OnUIBtnShow(bool canTrigger, WorldInteractData data)
	{
		if (canTrigger)
		{
			SmartTriggerManager.Trigger(ETriggerType.ResourceFound, null);
		}
		WorldAdapter.checkCollectionToolBtnShow(canTrigger || s_IsCollectingEntityId == m_EntityId, m_ToolTypeId);
	}

	private void InitEntitySize()
	{
		Transform rawTransform = m_Entity.transform.GetRawTransform();
		MeshCollider[] componentsInChildren = rawTransform.GetComponentsInChildren<MeshCollider>(includeInactive: false);
		foreach (MeshCollider meshCollider in componentsInChildren)
		{
			if (!meshCollider.isTrigger)
			{
				Bounds bounds = meshCollider.sharedMesh.bounds;
				Vector3 lossyScale = rawTransform.lossyScale;
				float num = bounds.extents.x * Mathf.Abs(lossyScale.x);
				float num2 = bounds.extents.z * Mathf.Abs(lossyScale.z);
				m_EntitySize = ((num > num2) ? num2 : num);
				break;
			}
		}
	}

	private bool TryGetUsableToolConfigId(CollectionToolStore collectionStore, out int toolCfgId)
	{
		toolCfgId = 0;
		if (collectionStore == null || !collectionStore.CanUseCollectionTool())
		{
			return false;
		}
		toolCfgId = collectionStore.GetBestToolConfigId(m_ToolTypeId);
		return toolCfgId > 0;
	}

	private void ShowNoToolTips()
	{
		WorldAdapter.ShowFlyMsg(TDWordsTable.Get("notice_no_collection_condition", m_ToolTypeName));
	}

	protected override void OnTriggerInteract(WorldInteractActionInvoker.InteractReason reason)
	{
		_ = Data;
		switch (reason)
		{
		case WorldInteractActionInvoker.InteractReason.Leave:
			WorldAdapter.CheckCollectionToolTrigger(isIn: false, m_ToolTypeId);
			break;
		case WorldInteractActionInvoker.InteractReason.BtnClick:
		{
			m_Entity = Host.GetWorldEntity();
			m_EntityId = ((m_Entity != null) ? m_Entity.data.entityId : 0);
			CollectionToolStore store = StoreManager.GetStore<CollectionToolStore>();
			if (!TryGetUsableToolConfigId(store, out var toolCfgId))
			{
				ShowNoToolTips();
				break;
			}
			Transform rawTransform = m_Entity.transform.GetRawTransform();
			if (null == rawTransform)
			{
				break;
			}
			Transform transform = EntityManager.ControllingEntity?.entity?.transform?.GetRawTransform();
			if (!(null == transform))
			{
				TDCollectionTool data = TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(toolCfgId);
				if (data.weaponId == 0)
				{
					MJLog.LogError("Cant Find TDCollectionToolTable [{0}]", toolCfgId);
					break;
				}
				InitEntitySize();
				Vector3 vector = transform.position - rawTransform.position;
				Vector3 vector2 = rawTransform.position + vector.normalized * (m_EntitySize + m_HitRange);
				m_FirstHitTipTried = false;
				s_IsCollectingEntityId = m_EntityId;
				m_HeroEntityId = EntityManager.ControllingEntity.entity.data.entityId;
				m_CollectStartServerTime = TimeUtility.Now;
				WorldAdapter.CheckCollectionToolTrigger(isIn: true, m_ToolTypeId);
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.HitCollectionStart, VarList.Get() < m_ToolTypeId < data.weaponId < vector2 < m_Entity.data.entityId);
				GetBreakableItem(m_EntityId)?.OpenEntityUpdate();
			}
			break;
		}
		}
	}

	private void ClearData()
	{
		m_Template = default;
		m_Overwrite = default;
		m_EntitySize = 0f;
		m_ToolTypeId = 0;
		m_HitRange = 0f;
		m_Damage = 0;
		m_ToolTypeName = string.Empty;
		m_EntityId = 0;
		m_IsRemoved = false;
		m_FirstHitTipTried = false;
	}

	private void TryStopCollecting()
	{
		if (s_IsCollectingEntityId == m_EntityId)
		{
			int valueOrDefault = (EntityManager.ControllingEntity?.entity?.data?.entityId).GetValueOrDefault();
			AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
			if (valueOrDefault != m_HeroEntityId)
			{
				aliveEntity = EntityManager.GetEntity(m_HeroEntityId)?.GetEntity<AliveEntity>();
			}
			if (aliveEntity != null && (aliveEntity.state.GetCurrentStateType() == EFsmStateType.CutStone || aliveEntity.state.GetCurrentStateType() == EFsmStateType.Entry))
			{
				AzurWorld.InteractMgr.SetWorldInteractUI(Data, bForceRefreshUI: false);
				WorldAdapter.NotifyPlayerCollectAction(isCollecting: false, m_ToolTypeId);
				WorldAdapter.checkCollectionToolBtnShow(isIn: false, m_ToolTypeId);
				s_IsCollectingEntityId = 0;
				m_HeroEntityId = 0;
				EntityManager.MainPlayer.entity.Transmit(ETransmitType.HitCollectionEnd, null);
				aliveEntity?.handler.collectionCompleteHandler?.Invoke();
			}
		}
	}

	private void OnEnterBattle(EWorldEvent id, VarList args)
	{
		TryStopCollecting();
	}

	private void OnStartCutworldOrScnensOperation(EGameFlowEvent id, VarList args)
	{
		TryStopCollecting();
	}

	private BreakableItem GetBreakableItem(int entityId)
	{
		WorldEntity worldEntity = EntityManager.GetEntity(entityId)?.GetEntity<WorldEntity>();
		if (worldEntity == null || !worldEntity.IsValid())
		{
			return null;
		}
		BreakableItem result = null;
		if (worldEntity.GetWorldGuid() != 0)
		{
			result = AzurWorld.WorldMapMgr.GetWorldMapUnit(worldEntity.GetWorldGuid()) as BreakableItem;
		}
		else
		{
			TaskNpcObject taskObjectByEntityId = AzurWorld.TaskMgr.GetTaskObjectByEntityId(entityId);
			if (taskObjectByEntityId != null)
			{
				result = taskObjectByEntityId.GetTaskWorldUnit() as BreakableItem;
			}
		}
		return result;
	}

	private BreakableItem GetBreakableItemByGuid(int guid)
	{
		if (guid == 0)
		{
			return null;
		}
		return AzurWorld.WorldMapMgr.GetWorldMapUnit(guid) as BreakableItem;
	}

	private void OnHitStone(EWorldEvent id, VarList args)
	{
		if (GameFlow.inLoading)
		{
			return;
		}
		if (!args.GetBool(2))
		{
			int guid = args.GetInt(3);
			GetBreakableItemByGuid(guid)?.PlayRemoteHitPresentation();
		}
		else
		{
			if (m_EntityId != s_IsCollectingEntityId)
			{
				return;
			}
			if (IsCrossDailyRefresh())
			{
				TryStopCollecting();
				return;
			}
			if (!m_FirstHitTipTried)
			{
				m_FirstHitTipTried = true;
				CollectTechTipHelper.TryShow();
			}
			BreakableItem breakableItem = GetBreakableItem(m_EntityId);
			if (breakableItem == null)
			{
				return;
			}
			CollectionToolStore store = StoreManager.GetStore<CollectionToolStore>();
			if (TryGetUsableToolConfigId(store, out var toolCfgId))
			{
				m_Damage = (int)((float)TDBaseTable<TDCollectionToolTable, TDCollectionTool, int>.GetData(toolCfgId).damage * (1f + HomeStore.GetStore().HomeBuffModule.GetBuffValue(2006, null, default(HomeGetBuffParam))));
				int step = breakableItem.GetStep();
				Vector3 position = EntityManager.ControllingHeroEntity.entity.transform.position;
				breakableItem.SetDamageRecord(position, m_Damage, m_ToolTypeId, toolCfgId);
				int step2 = breakableItem.GetStep();
				int hp = breakableItem.GetHp();
				int valueOrDefault = (EntityManager.ControllingEntity?.entity?.data?.entityId).GetValueOrDefault();
				AliveEntity aliveEntity = EntityManager.ControllingEntity?.GetEntity<AliveEntity>();
				if (valueOrDefault != m_HeroEntityId)
				{
					aliveEntity = EntityManager.GetEntity(m_HeroEntityId)?.GetEntity<AliveEntity>();
				}
				if (hp <= 0)
				{
					WorldAdapter.NotifyPlayerCollectAction(isCollecting: false, m_ToolTypeId);
					WorldAdapter.checkCollectionToolBtnShow(isIn: false, m_ToolTypeId);
					m_IsRemoved = true;
					s_IsCollectingEntityId = 0;
					m_HeroEntityId = 0;
					EntityManager.MainPlayer.entity.Transmit(ETransmitType.HitCollectionEnd, null);
					SmartTriggerManager.Trigger(ETriggerType.CollectSuccess, null);
					aliveEntity?.data?.collectProperty?.SetCollectComplete(collectComplete: true);
					aliveEntity?.handler.collectionCompleteHandler?.Invoke();
				}
				if (step != step2)
				{
					EntityManager.MainPlayer.entity.Transmit(ETransmitType.HitCollectionStepChange, null);
				}
			}
		}
	}

	private void OnCollectionBreak(EWorldEvent id, VarList args)
	{
		TryStopCollecting();
	}

	private void OnProto9103WmctSpecialFire(EWorldEvent id, VarList args)
	{
		TryStopCollecting();
	}

	private bool IsCrossDailyRefresh()
	{
		if (m_CollectStartServerTime <= 0.0)
		{
			return false;
		}
		double now = TimeUtility.Now;
		int num = TDGameExtend.intVal(TDGameTable.GetData("DAILY_REFRESH_TIME"));
		if (num <= 0)
		{
			num = 4;
		}
		double num2 = TimeUtility.TimestampOfDate(now) + (double)num * 3600.0;
		if (m_CollectStartServerTime < num2)
		{
			return now >= num2 - 2.0;
		}
		return false;
	}

	public override void OnStatusChanged(PlayerInteractStatus newStatus, PlayerInteractStatus oldStatus)
	{
		RefreshOutlineField(newStatus);
	}

	private void OnMountChanged(EMountEvent id, VarList args)
	{
		ulong rideMountId = m_RideMountId;
		ulong num = (m_RideMountId = args.GetUlong(1));
		if (args.GetBool(0) && rideMountId != 0L && num != 0L)
		{
			RefreshOutlineField(PlayerInteractStatus.Mount);
		}
	}

	private bool IsMountStatus(PlayerInteractStatus status)
	{
		if (status != PlayerInteractStatus.AirMount && status != PlayerInteractStatus.Mount)
		{
			return status == PlayerInteractStatus.MountSkill;
		}
		return true;
	}

	private bool GetMountSkillEnableOutlineData(PlayerInteractStatus status, out float extraRange)
	{
		extraRange = 0f;
		if (!IsMountStatus(status))
		{
			return false;
		}
		ulong rideMountId = AzurWorld.mountMgr.GetRideMountId();
		if (rideMountId == 0)
		{
			return false;
		}
		Lens.Gameplay.UI.PetData pet = StoreManager.GetStore<PetStore>().GetPet(rideMountId);
		if (pet == null)
		{
			return false;
		}
		MountEntity mountEntity = EntityManager.ControllingEntity?.GetEntity<MountEntity>();
		if (mountEntity == null || !mountEntity.IsValid())
		{
			return false;
		}
		if (!(Host.GetWorldEntity() is WorldItemEntity worldItemEntity))
		{
			return false;
		}
		BreakableItem breakableItem = GetBreakableItem(worldItemEntity.data.entityId);
		if (breakableItem == null || breakableItem.GetHp() <= 0)
		{
			return false;
		}
		extraRange = TDBaseTable<TDMountTable, TDMount, int>.GetData(pet.configId).craftRange;
		if (extraRange <= 0f)
		{
			return false;
		}
		foreach (SkillProperty.Skill skill in mountEntity.data.skillProperty.skills)
		{
			if (DataPropertyUtility.IsMountCraftSkillValid(skill.id, m_ToolTypeId))
			{
				return true;
			}
		}
		return false;
	}

	private bool ShouldEnableProximityOutline()
	{
		if (Data != null && Data.InteractGrandType == InteractGrandType.Nonclick && Data.Config.stroke)
		{
			return string.IsNullOrEmpty(Data.buttonShowText);
		}
		return false;
	}

	private void RefreshOutlineField(PlayerInteractStatus status)
	{
		if (Owner != null)
		{
			if (GetMountSkillEnableOutlineData(status, out var extraRange))
			{
				Owner.EnableOutlineField(Data.Config.interactRange + extraRange);
			}
			else if (!IsMountStatus(status) && ShouldEnableProximityOutline())
			{
				Owner.EnableOutlineField(Data.Config.interactRange);
			}
			else
			{
				Owner.DisableOutlineField();
			}
		}
	}

	private void OnStartCutStone(EWorldEvent id, VarList args)
	{
		if (s_IsCollectingEntityId == m_EntityId)
		{
			WorldAdapter.NotifyPlayerCollectAction(isCollecting: true, m_ToolTypeId);
		}
	}

	private void OnGameReconnected(EGameConnectStatus id, VarList args)
	{
		if (m_Entity != null && m_Entity.IsValid())
		{
			BreakableItem breakableItem = GetBreakableItem(m_Entity.data.entityId);
			if (breakableItem != null)
			{
				breakableItem.HandleBreakItemBrgVisible(show: false);
				breakableItem.HandleBreakItemBrgVisible(show: true);
			}
		}
	}

	protected override void OnDestroy()
	{
		base.OnDestroy();
		GameFlow.flowEvent.Cancel(EGameFlowEvent.CutWorldStart, OnStartCutworldOrScnensOperation);
		GameFlow.flowEvent.Cancel(EGameFlowEvent.StartScnensOperation, OnStartCutworldOrScnensOperation);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnEnterBattle, OnEnterBattle);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.CollectionBreak, OnCollectionBreak);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.HitStone, OnHitStone);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.StartCutStone, OnStartCutStone);
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnProto9103WmctSpecialFire, OnProto9103WmctSpecialFire);
		AzurWorld.mountMgr.UnregisterEvent(EMountEvent.EMountChangeMount, OnMountChanged);
		NetManager.UnregisterGameConnectEvent(EGameConnectStatus.FullReconnected, OnGameReconnected);
		TryStopCollecting();
		ClearData();
	}
}
