using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Rendering.Azur;

namespace Azur.Gameplay.Task;

public class TraceInfoEntity : TraceInfoBase
{
	private struct EntityCache
	{
		private WorldEntity m_Entity;

		private int m_EntityId;

		private IModel m_Model;

		private bool m_IsModelValid;

		private bool m_HasBindNode;

		private Transform m_BindNodeTransform;

		private bool m_IsAnchorInitialized;

		public WorldEntity Entity => m_Entity;

		public Transform BindNodeTransform => m_BindNodeTransform;

		private bool IsSameEntity(WorldEntity target)
		{
			if (m_Entity != target)
			{
				return false;
			}
			if (target == null)
			{
				return true;
			}
			return m_EntityId == target.data.entityId;
		}

		public bool IsSameAnchor(WorldEntity target)
		{
			if (!m_IsAnchorInitialized || !IsSameEntity(target))
			{
				return false;
			}
			if (target == null)
			{
				return true;
			}
			IModel model = target.model;
			bool flag = model?.IsValid() ?? false;
			if (m_Model != model || m_IsModelValid != flag)
			{
				return false;
			}
			if (m_HasBindNode)
			{
				return m_BindNodeTransform != null;
			}
			return true;
		}

		public void SetEntity(WorldEntity target)
		{
			if (!IsSameEntity(target))
			{
				Clear();
				m_Entity = target;
				m_EntityId = target?.data.entityId ?? 0;
			}
		}

		public void Bind(Transform bindNodeTransform)
		{
			m_Model = ((m_Entity != null) ? m_Entity.model : null);
			m_IsModelValid = m_Model != null && m_Model.IsValid();
			m_HasBindNode = bindNodeTransform != null;
			m_BindNodeTransform = bindNodeTransform;
			m_IsAnchorInitialized = true;
		}

		public void Clear()
		{
			this = default;
		}
	}

	private enum TargetType
	{
		Unit_NPC_Enity,
		Unit_NPC_NoEnity,
		Unit_Item_Enity,
		Unit_Item_NoEnity,
		Unit_Group_Enity,
		Unit_Group_NoEnity,
		TargetPosition
	}

	private struct HudContext
	{
		public int m_SceneId;

		public int m_WorldMapId;

		public TargetType m_targetType;

		public TaskTargetInfo m_TargetInfo;

		public Vector3 m_Offset;

		public TDWorldmap m_WorldMapConfig;

		public TDUnit m_UnitConfig;

		public TDWorldSpawner m_WorldSpawnerConfig;

		public EntityCache m_EntityCache;

		public bool m_IsConfigInitialized;

		public bool m_IsScreenGuideVisible;

		private ulong m_HudUnitId;

		private bool m_IsHudHidden;

		public void SetTargetInfo(TaskTargetInfo data)
		{
			WorldUnit obj = (m_TargetInfo.targetPos.HasValue ? null : m_TargetInfo.unit);
			WorldUnit worldUnit = (data.targetPos.HasValue ? null : data.unit);
			ulong num = worldUnit?.id ?? 0;
			if (obj != worldUnit || m_HudUnitId != num)
			{
				SetHudHidden(hidden: false);
			}
			m_TargetInfo = data;
			m_HudUnitId = num;
			bool hudHidden = m_IsScreenGuideVisible && worldUnit != null && (worldUnit.ObjectType == EWorldObjectType.Npc || worldUnit.ObjectType == EWorldObjectType.NpcKiBo);
			SetHudHidden(hudHidden);
		}

		public void SetHudHidden(bool hidden)
		{
			if (m_IsHudHidden != hidden)
			{
				WorldUnit worldUnit = (m_TargetInfo.targetPos.HasValue ? null : m_TargetInfo.unit);
				if (worldUnit == null || worldUnit.id == 0L || worldUnit.id != m_HudUnitId)
				{
					m_IsHudHidden = false;
					return;
				}
				worldUnit.HUDComponent.SetVisible(!hidden, WorldHudDefine.EHudHideReason.UITraceHide);
				m_IsHudHidden = hidden;
			}
		}
	}

	private HudContext m_HudContext;

	private bool m_NpcAppearCondCheck;

	private bool RefreshContext()
	{
		if (TriggerData == null)
		{
			ClearTraceAnchorState();
			return false;
		}
		if (TriggerData.triggerType == 1)
		{
			ClearTraceAnchorState();
			m_HudContext.m_targetType = TargetType.TargetPosition;
			m_HudContext.m_WorldMapId = 0;
			m_HudContext.m_SceneId = TriggerData.sceneId;
			m_HudContext.m_WorldMapConfig = default;
			m_HudContext.m_WorldSpawnerConfig = default;
			m_HudContext.m_UnitConfig = default;
			m_HudContext.m_IsConfigInitialized = false;
			if (TriggerData.targetPos == null)
			{
				return false;
			}
			m_HudContext.m_TargetInfo.targetPos = TriggerData.targetPos.ToVector3();
			return true;
		}
		TaskTargetInfo? taskNpcInfo = AzurWorld.TaskMgr.GetTaskNpcInfo(TaskId, TriggerData.targetId, TriggerData.sceneId, TriggerData.isClientCreate);
		if (!taskNpcInfo.HasValue)
		{
			ClearTraceAnchorState();
			return false;
		}
		TaskTargetInfo value = taskNpcInfo.Value;
		m_HudContext.SetTargetInfo(value);
		int targetWorldMapId = GetTargetWorldMapId();
		if (!m_HudContext.m_IsConfigInitialized || m_HudContext.m_WorldMapId != targetWorldMapId || m_HudContext.m_SceneId != TriggerData.sceneId)
		{
			RefreshConfig(targetWorldMapId, value);
			if (value.targetPos.HasValue)
			{
				m_HudContext.m_EntityCache.SetEntity(null);
				if (m_HudContext.m_WorldSpawnerConfig == null)
				{
					m_HudContext.m_targetType = TargetType.TargetPosition;
					m_HudContext.m_EntityCache.Bind(null);
					m_HudContext.m_Offset = default;
				}
				else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.NPC)
				{
					m_HudContext.m_targetType = TargetType.Unit_NPC_NoEnity;
					RefreshNpcAnchor();
				}
				else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.Item)
				{
					m_HudContext.m_targetType = TargetType.Unit_Item_NoEnity;
					RefreshSpawnerOffset();
				}
				else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.None && (m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.FixedEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.RandomEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.ChestEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.AffixBoss))
				{
					m_HudContext.m_targetType = TargetType.Unit_Group_NoEnity;
					RefreshSpawnerOffset();
				}
				else
				{
					m_HudContext.m_targetType = TargetType.TargetPosition;
					m_HudContext.m_EntityCache.Bind(null);
					m_HudContext.m_Offset = default;
				}
			}
			else if (value.unit != null)
			{
				WorldEntity worldEntity = value.unit.GetInstance<WorldEntity>();
				if (worldEntity != null && !worldEntity.IsValid())
				{
					worldEntity = null;
				}
				m_HudContext.m_EntityCache.SetEntity(worldEntity);
				if (value.unit is Azur.Gameplay.Units.World.WorldItem)
				{
					if (worldEntity != null)
					{
						m_HudContext.m_targetType = TargetType.Unit_Item_Enity;
						RefreshSpawnerOffset();
					}
					else
					{
						m_HudContext.m_targetType = TargetType.Unit_Item_NoEnity;
						RefreshSpawnerOffset();
					}
				}
				else if (worldEntity != null)
				{
					m_HudContext.m_targetType = TargetType.Unit_NPC_Enity;
					RefreshNpcAnchor();
				}
				else
				{
					m_HudContext.m_targetType = TargetType.Unit_NPC_NoEnity;
					RefreshNpcAnchor();
				}
			}
			else
			{
				if (value.group == null)
				{
					ClearTraceAnchorState();
					return false;
				}
				m_HudContext.m_EntityCache.SetEntity(null);
				m_HudContext.m_targetType = TargetType.Unit_Group_Enity;
				m_HudContext.m_EntityCache.Bind(null);
				m_HudContext.m_Offset = default;
			}
		}
		else if (value.targetPos.HasValue)
		{
			m_HudContext.m_EntityCache.SetEntity(null);
			if (m_HudContext.m_WorldSpawnerConfig == null)
			{
				m_HudContext.m_targetType = TargetType.TargetPosition;
				m_HudContext.m_EntityCache.Bind(null);
				m_HudContext.m_Offset = default;
			}
			else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.NPC)
			{
				if (m_HudContext.m_targetType == TargetType.Unit_NPC_NoEnity && m_HudContext.m_EntityCache.IsSameAnchor(null))
				{
					return true;
				}
				m_HudContext.m_targetType = TargetType.Unit_NPC_NoEnity;
				RefreshNpcAnchor();
			}
			else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.Item)
			{
				if (m_HudContext.m_targetType == TargetType.Unit_Item_NoEnity && m_HudContext.m_EntityCache.IsSameAnchor(null))
				{
					return true;
				}
				m_HudContext.m_targetType = TargetType.Unit_Item_NoEnity;
				RefreshSpawnerOffset();
			}
			else if (m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.None && (m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.FixedEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.RandomEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.ChestEnemies || m_HudContext.m_WorldSpawnerConfig.ObjectType == EWorldObjectType.AffixBoss))
			{
				if (m_HudContext.m_targetType == TargetType.Unit_Group_NoEnity && m_HudContext.m_EntityCache.IsSameAnchor(null))
				{
					return true;
				}
				m_HudContext.m_targetType = TargetType.Unit_Group_NoEnity;
				RefreshSpawnerOffset();
			}
			else
			{
				m_HudContext.m_targetType = TargetType.TargetPosition;
				m_HudContext.m_EntityCache.Bind(null);
				m_HudContext.m_Offset = default;
			}
		}
		else if (value.unit != null)
		{
			WorldEntity worldEntity2 = value.unit.GetInstance<WorldEntity>();
			if (worldEntity2 != null && !worldEntity2.IsValid())
			{
				worldEntity2 = null;
			}
			m_HudContext.m_EntityCache.SetEntity(worldEntity2);
			if (value.unit is Azur.Gameplay.Units.World.WorldItem)
			{
				if (worldEntity2 != null)
				{
					if (m_HudContext.m_targetType == TargetType.Unit_Item_Enity && m_HudContext.m_EntityCache.IsSameAnchor(worldEntity2))
					{
						return true;
					}
					m_HudContext.m_targetType = TargetType.Unit_Item_Enity;
					RefreshSpawnerOffset();
				}
				else
				{
					if (m_HudContext.m_targetType == TargetType.Unit_Item_NoEnity && m_HudContext.m_EntityCache.IsSameAnchor(worldEntity2))
					{
						return true;
					}
					m_HudContext.m_targetType = TargetType.Unit_Item_NoEnity;
					RefreshSpawnerOffset();
				}
			}
			else if (worldEntity2 != null)
			{
				if (m_HudContext.m_targetType == TargetType.Unit_NPC_Enity && m_HudContext.m_EntityCache.IsSameAnchor(worldEntity2))
				{
					return true;
				}
				m_HudContext.m_targetType = TargetType.Unit_NPC_Enity;
				RefreshNpcAnchor();
			}
			else
			{
				if (m_HudContext.m_targetType == TargetType.Unit_NPC_NoEnity && m_HudContext.m_EntityCache.IsSameAnchor(worldEntity2))
				{
					return true;
				}
				m_HudContext.m_targetType = TargetType.Unit_NPC_NoEnity;
				RefreshNpcAnchor();
			}
		}
		else
		{
			if (value.group == null)
			{
				ClearTraceAnchorState();
				return false;
			}
			m_HudContext.m_EntityCache.SetEntity(null);
			m_HudContext.m_targetType = TargetType.Unit_Group_Enity;
			m_HudContext.m_EntityCache.Bind(null);
			m_HudContext.m_Offset = default;
		}
		return true;
	}

	private void RefreshConfig(int worldMapId, TaskTargetInfo data)
	{
		m_HudContext.m_WorldMapId = worldMapId;
		m_HudContext.m_SceneId = TriggerData.sceneId;
		m_HudContext.m_WorldMapConfig = default;
		m_HudContext.m_WorldSpawnerConfig = default;
		m_HudContext.m_UnitConfig = default;
		if (worldMapId > 0 && m_HudContext.m_SceneId > 0)
		{
			m_HudContext.m_WorldMapConfig = TDWorldmapTable.GetData(worldMapId, m_HudContext.m_SceneId);
		}
		int num = 0;
		if (m_HudContext.m_WorldMapConfig != null)
		{
			num = m_HudContext.m_WorldMapConfig.spawnerId;
		}
		else if (!data.targetPos.HasValue && data.unit != null)
		{
			num = data.unit.SpawnerId;
		}
		if (num > 0)
		{
			m_HudContext.m_WorldSpawnerConfig = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(num);
		}
		if (m_HudContext.m_WorldSpawnerConfig != null && m_HudContext.m_WorldSpawnerConfig.BasicType == EWorldBasicType.NPC)
		{
			m_HudContext.m_UnitConfig = TDBaseTable<TDUnitTable, TDUnit, int>.GetData(m_HudContext.m_WorldSpawnerConfig.resourceId);
		}
		m_HudContext.m_IsConfigInitialized = true;
	}

	private void RefreshNpcAnchor()
	{
		WorldEntity entity = m_HudContext.m_EntityCache.Entity;
		string text = null;
		Vector3 vector = default;
		Vector3 vector2 = default;
		if (m_HudContext.m_UnitConfig == null && entity != null)
		{
			m_HudContext.m_UnitConfig = entity.data.unitConfig;
		}
		if (m_HudContext.m_UnitConfig != null)
		{
			text = m_HudContext.m_UnitConfig.bloodBarNode;
			List<float> bloodBarPos = m_HudContext.m_UnitConfig.bloodBarPos;
			if (bloodBarPos != null && bloodBarPos.Count > 1)
			{
				vector = new Vector3(0f, bloodBarPos.get_Item(1), 0f);
			}
			if (bloodBarPos != null && bloodBarPos.Count > 4)
			{
				vector2 = new Vector3(0f, bloodBarPos.get_Item(4), 0f);
			}
		}
		Transform transform = null;
		if (entity != null && entity.model != null && entity.model.IsValid() && !string.IsNullOrEmpty(text))
		{
			transform = entity.model.GetTransform(text);
		}
		m_HudContext.m_EntityCache.Bind(transform);
		if (transform != null)
		{
			m_HudContext.m_Offset = vector;
		}
		else
		{
			m_HudContext.m_Offset = vector + vector2;
		}
	}

	private void RefreshSpawnerOffset()
	{
		m_HudContext.m_EntityCache.Bind(null);
		if (m_HudContext.m_WorldSpawnerConfig != null)
		{
			m_HudContext.m_Offset = new Vector3(0f, m_HudContext.m_WorldSpawnerConfig.objHeight, 0f);
		}
		else
		{
			m_HudContext.m_Offset = default;
		}
	}

	public override void Init(int taskId, int nodeId, int index, TaskMapTriggerData triggerData)
	{
		SetScreenGuideVisible(visible: false);
		m_HudContext = default;
		base.Init(taskId, nodeId, index, triggerData);
		m_NpcAppearCondCheck = true;
		if (AzurWorld.TaskMgr.TryGetNodeInfoParam(taskId, nodeId, index, out var data) && data.npcShowTime > 0f)
		{
			m_NpcAppearCondCheck = data.canTraceNpc;
			EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefresh);
		}
	}

	protected override void Clear()
	{
		SetScreenGuideVisible(visible: false);
		m_HudContext = default;
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnEventDayTimeRefresh);
		m_NpcAppearCondCheck = false;
		base.Clear();
	}

	public override bool CanTrace()
	{
		if (base.CanTrace())
		{
			return IsNpcAppearCondMet();
		}
		return false;
	}

	public override bool IsNpcAppearCondMet()
	{
		if (!m_NpcAppearCondCheck)
		{
			if (TriggerData != null)
			{
				return !IsInScene();
			}
			return false;
		}
		return true;
	}

	protected override bool TryGetPositionInternal(bool useHudAnchor, out Vector3 pos)
	{
		if (!RefreshContext())
		{
			pos = default;
			return false;
		}
		TaskTargetInfo targetInfo = m_HudContext.m_TargetInfo;
		switch (m_HudContext.m_targetType)
		{
		case TargetType.TargetPosition:
			pos = targetInfo.targetPos.Value;
			break;
		case TargetType.Unit_NPC_Enity:
			pos = targetInfo.unit.GetCurrentPos() + UniversalRenderPipeline.rootNode.position;
			break;
		case TargetType.Unit_NPC_NoEnity:
			if (targetInfo.targetPos.HasValue)
			{
				pos = targetInfo.targetPos.Value;
			}
			else
			{
				pos = targetInfo.unit.GetCurrentPos();
			}
			break;
		case TargetType.Unit_Item_Enity:
			pos = targetInfo.unit.GetCurrentPos() + UniversalRenderPipeline.rootNode.position;
			break;
		case TargetType.Unit_Item_NoEnity:
			if (targetInfo.targetPos.HasValue)
			{
				pos = targetInfo.targetPos.Value;
			}
			else
			{
				pos = targetInfo.unit.GetCurrentPos();
			}
			break;
		case TargetType.Unit_Group_Enity:
			pos = targetInfo.group.GroupCenter + UniversalRenderPipeline.rootNode.position;
			break;
		case TargetType.Unit_Group_NoEnity:
			pos = targetInfo.targetPos.Value;
			break;
		default:
			pos = default;
			return false;
		}
		if (useHudAnchor)
		{
			Transform bindNodeTransform = m_HudContext.m_EntityCache.BindNodeTransform;
			if (bindNodeTransform != null)
			{
				pos = bindNodeTransform.position + UniversalRenderPipeline.rootNode.position;
			}
			pos += m_HudContext.m_Offset;
		}
		return true;
	}

	private int GetTargetWorldMapId()
	{
		if (!TriggerData.isClientCreate)
		{
			return checked((int)TriggerData.targetId);
		}
		TaskBaseObject taskCreateNpc = AzurWorld.TaskMgr.GetTaskCreateNpc(TaskId, TriggerData.targetId);
		if (taskCreateNpc is TaskNpcObject taskNpcObject)
		{
			return taskNpcObject.taskNpcData.npcId;
		}
		if (taskCreateNpc is TaskEnemiesObject taskEnemiesObject)
		{
			return taskEnemiesObject.taskNpcData.npcId;
		}
		if (taskCreateNpc is TaskPlayableObject taskPlayableObject)
		{
			return taskPlayableObject.taskPlayableData.npcId;
		}
		return 0;
	}

	private void ClearTraceAnchorState()
	{
		m_HudContext.SetTargetInfo(default);
		m_HudContext.m_targetType = TargetType.TargetPosition;
		m_HudContext.m_Offset = default;
		m_HudContext.m_EntityCache.Clear();
	}

	public override void SetScreenGuideVisible(bool visible)
	{
		m_HudContext.m_IsScreenGuideVisible = visible;
		if (!visible)
		{
			m_HudContext.SetHudHidden(hidden: false);
		}
		else
		{
			RefreshContext();
		}
	}

	private void OnEventDayTimeRefresh(EWorldEvent id, VarList args)
	{
		if (AzurWorld.TaskMgr.TryGetNodeInfoParam(TaskId, NodeId, Index, out var data))
		{
			RefreshNpcAppearCondCheck(data.canTraceNpc);
		}
	}

	private void RefreshNpcAppearCondCheck(bool check)
	{
		if (m_NpcAppearCondCheck != check)
		{
			m_NpcAppearCondCheck = check;
			TaskTraceUpdateAction?.Invoke();
		}
	}
}
