using System;
using System.Collections.Generic;
using System.Linq;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Azur.Gameplay.Units.World;
using Azur.Gameplay.World;
using Azur.Gameplay.WorldPlayable.CommonMountItem;
using AzurEngine.Events;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryVisibilityDelegate : IClass
{
	private StorySection m_Section;

	private bool m_IsShow;

	private bool m_NeedSetWorkingPoint;

	private bool m_NeedSetWorkingPointPet;

	private bool m_NeedSetEntitySkillEffect;

	private HashSet<string> m_HideSceneLevelNames;

	private Dictionary<string, bool> m_NodeVisible;

	private List<EWorldObjectType> m_ConfigShowTypes = new List<EWorldObjectType>();

	public uint objIndex { get; set; }

	public int version { get; set; }

	public void OnReset()
	{
		Dispose();
	}

	private void Dispose()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance?.Cancel(EWorldObjectEvent.DefaultEntityCreated, OnEventDefaultEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance?.Cancel(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
		AzurWorld.TaskMgr?.UnregisterEvent(ETaskEvent.TaskNpcCreateOver, OnEventTaskNpcCreated);
		m_Section = null;
		m_IsShow = false;
		m_NeedSetWorkingPoint = false;
		m_NeedSetWorkingPointPet = false;
		m_NeedSetEntitySkillEffect = false;
		if (m_NodeVisible != null)
		{
			foreach (KeyValuePair<string, bool> item in m_NodeVisible)
			{
				AzurNode azurNode = AzurWorld.Instance.GetAzurNode(item.Key);
				if (azurNode != null)
				{
					azurNode.OnAttachEntity -= OnAttachEntity;
					azurNode.OnDetachEntity -= OnDetachEntity;
					azurNode.OnAttachWorldInstance -= OnAttachWorldInstance;
					azurNode.OnDetachWorldInstance -= OnDetachWorldInstance;
				}
			}
			m_NodeVisible.Clear();
			m_NodeVisible = null;
		}
		ClearHideSceneLevelNames();
	}

	public void Init()
	{
		EntityManager.entityBirthHandler.Remove(OnEntityCreate);
		EntityManager.entityBirthHandler.Add(OnEntityCreate);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.DefaultEntityCreated, OnEventDefaultEntityCreated);
		EventAdapter<EWorldObjectEvent>.instance.Listen(EWorldObjectEvent.WorldBreakableReady, OnBreakableReady);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskNpcCreateOver, OnEventTaskNpcCreated);
	}

	public void SetSection(StorySection section)
	{
		m_Section = section;
	}

	public void SetStoryVisibility(bool isShow)
	{
		m_IsShow = isShow;
		m_ConfigShowTypes.Clear();
		StoryVisibilityConfigAsset storyVisibilityConfigAsset = AzurWorld.StoryMgr.controller?.dataConfig?.GetConfig<StoryVisibilityConfigAsset>();
		if (storyVisibilityConfigAsset != null && storyVisibilityConfigAsset.isHideAll)
		{
			m_ConfigShowTypes.AddRange(storyVisibilityConfigAsset.showTypes);
			m_ConfigShowTypes.Add(EWorldObjectType.AudioTriggerArea);
			foreach (EWorldObjectType value in Enum.GetValues(typeof(EWorldObjectType)))
			{
				if (value != EWorldObjectType.None && !storyVisibilityConfigAsset.showTypes.Contains(value))
				{
					switch (value)
					{
					case EWorldObjectType.Environment:
						SetNodeVisible("[Node-Enviroment]", isShow);
						break;
					case EWorldObjectType.CollisionAirWall:
						SetNodeVisible("[Node-AirWall]", isShow);
						break;
					case EWorldObjectType.Playable:
						SetNodeVisible("[Node-Playable]", isShow);
						break;
					case EWorldObjectType.Item:
						SetNodeVisible("[Node-Item]", isShow);
						break;
					case EWorldObjectType.WorkingPoint:
						m_NeedSetWorkingPoint = true;
						AzurWorld.visbleMgr.SetWorldTypeVisible(isShow, value, EEntityHideSource.PlayStory);
						break;
					case EWorldObjectType.Npc:
					case EWorldObjectType.NpcKiBo:
						SetNodeVisible("[Node-NPC]", isShow);
						break;
					case EWorldObjectType.FixedEnemies:
					case EWorldObjectType.RandomEnemies:
					case EWorldObjectType.AffixBoss:
						SetNodeVisible("[Node-Enemy]", isShow);
						SetNodeVisible("[Node-BattleMonster]", isShow);
						break;
					default:
						AzurWorld.visbleMgr.SetWorldTypeVisible(isShow, value, EEntityHideSource.PlayStory);
						break;
					}
				}
			}
			foreach (EStoryNodeType value2 in Enum.GetValues(typeof(EStoryNodeType)))
			{
				if (storyVisibilityConfigAsset.showNodeTypes.Contains(value2))
				{
					continue;
				}
				switch (value2)
				{
				case EStoryNodeType.NodeTaskTarget:
					SetNodeVisible("[Node-TaskTarget]", isShow);
					AzurWorld.TaskMgr.SetVisibleAllTaskObjects(isShow, EEntityHideSource.PlayStory);
					break;
				case EStoryNodeType.NodeBulletSummonSkillEffect:
					if (!isShow)
					{
						SupStoryActionManager.ClearAllBullets();
					}
					SupStoryActionManager.ControlAllSummonEntityShowOrHide(isShow);
					m_NeedSetEntitySkillEffect = true;
					break;
				case EStoryNodeType.WorkingPointPet:
					m_NeedSetWorkingPointPet = true;
					break;
				case EStoryNodeType.HomeBuild:
					AzurWorld.HomeMgr?.BuildModule?.OnSetAllBuildVisible(isShow, EEntityHideSource.PlayStory);
					break;
				case EStoryNodeType.DungeonCommonMountItem:
				{
					CommonMountItemManager commonMountItemManager = null;
					if (AzurWorld.DungeonMgr != null && AzurWorld.DungeonMgr.GetDungeonPlayingManager() != null)
					{
						commonMountItemManager = AzurWorld.DungeonMgr.GetDungeonPlayingManager().GetOrCreateComponent<CommonMountItemManager>();
					}
					commonMountItemManager?.SetAllMountedVisible(isShow);
					break;
				}
				}
			}
			foreach (StoryVisibilityConfigAsset.IdData showId in storyVisibilityConfigAsset.showIds)
			{
				if (showId == null)
				{
					continue;
				}
				bool flag = isShow || showId.isShow;
				if (showId is StoryVisibilityConfigAsset.IdDataTask idDataTask)
				{
					AzurWorld.TaskMgr.SetVisableTaskObject(idDataTask.taskId, showId.id, flag, EEntityHideSource.PlayStory);
				}
				else
				{
					if (!StoryRuntimeHelper.TryToInt(showId.id, out var result))
					{
						continue;
					}
					EntityHandle entityHandle = AzurWorld.WorldMapMgr?.TryGetEntity(result);
					if (entityHandle != null && entityHandle.IsValid())
					{
						AzurWorld.visbleMgr.SetEntityVisible(flag, entityHandle.entity.data.entityId, EEntityHideSource.PlayStory);
						if (flag && entityHandle.entity is WorldEntity worldEntity)
						{
							AzurWorld.visbleMgr.SetWorldTypeVisible(flag, worldEntity.worldData.worldType, EEntityHideSource.PlayStory);
						}
					}
				}
			}
		}
		if (m_Section != null && m_Section.isClearOther)
		{
			m_NeedSetEntitySkillEffect = true;
			if (!isShow)
			{
				SupStoryActionManager.CloseEntityAI();
				SupStoryActionManager.ClearAllBullets();
				SupStoryActionManager.ControlAllSummonEntityShowOrHide(show: false);
				SupStoryActionManager.ShowAllAliveEntity(show: false);
				SupStoryActionManager.StopSkill();
			}
			else
			{
				SupStoryActionManager.ControlAllSummonEntityShowOrHide(show: true);
				SupStoryActionManager.OpenEntityAI();
				SupStoryActionManager.ShowAllAliveEntity(show: true);
			}
		}
		foreach (EntityHandle allEntity in EntityManager.GetAllEntities())
		{
			if (allEntity == null || !allEntity.IsValid())
			{
				continue;
			}
			if (allEntity.entity is AliveEntity aliveEntity && allEntity.entity.data is WorldEntityData { worldType: EWorldObjectType.BreakableItem } worldEntityData)
			{
				TDWorldmap data = TDWorldmapTable.GetData(worldEntityData.worldMapId, AzurWorld.Instance.CurWorldId);
				if (data != null && (!data.GetCommonTagList.Contains(StoryConst.StoryAlwaysShowTag) || m_Section == null || m_Section.IsInHideArea(aliveEntity.transform.position)))
				{
					AzurWorld.visbleMgr.SetEntityVisible(m_IsShow, worldEntityData.entityId, EEntityHideSource.PlayStory);
				}
			}
			else
			{
				SetEntityVisible(allEntity, isShow);
			}
		}
		if (m_NeedSetEntitySkillEffect)
		{
			SupStoryActionManager.ShowAllAliveEntitySkillEffect(isShow);
		}
	}

	public void RefreshReplacedObjsVisible()
	{
		if (m_Section == null)
		{
			return;
		}
		foreach (KeyValuePair<GameObject, StoryReplaceRecord> storyReplacedObj in m_Section.storyReplacedObjs)
		{
			if (storyReplacedObj.Value.aliveEntityHandle?.entity != null)
			{
				AzurWorld.visbleMgr.SetEntityVisibleForStoryRender(show: true, storyReplacedObj.Value.aliveEntityHandle.entity.data.entityId);
			}
		}
	}

	private void SetEntityVisible(EntityHandle entityHandle, bool isShow)
	{
		if (entityHandle != null && entityHandle.IsValid() && entityHandle.entity is AliveEntity && entityHandle.entity.data is WorldEntityData worldEntityData)
		{
			if (worldEntityData.worldType == EWorldObjectType.WorkingPoint && m_NeedSetWorkingPoint)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isShow, worldEntityData.worldUnitId, EEntityHideSource.PlayStory);
			}
			if (entityHandle.entity.data.entityType == EEntityType.HomePet && m_NeedSetWorkingPointPet)
			{
				AzurWorld.visbleMgr.SetEntityVisible(isShow, entityHandle.entity.data.entityId, EEntityHideSource.PlayStory);
			}
		}
	}

	private void OnEntityCreate(EntityHandle entity)
	{
		SetEntityVisible(entity, m_IsShow);
	}

	private void OnBreakableReady(EWorldObjectEvent id, VarList args)
	{
		int count = args.count;
		for (int i = 0; i < count; i++)
		{
			ulong unitId = args.GetUlong(i);
			WorldUnit worldUnit = AzurWorld.worldUnitMgr.GetWorldUnit(unitId);
			if (worldUnit == null)
			{
				break;
			}
			WorldEntity instance = worldUnit.GetInstance<WorldEntity>();
			AliveEntity aliveEntity = instance;
			if (aliveEntity != null && instance.data is WorldEntityData worldData)
			{
				HideBreakableItem(aliveEntity, worldData);
			}
		}
	}

	private void HideBreakableItem(AliveEntity aliveEntity, WorldEntityData worldData)
	{
		TDWorldmap data = TDWorldmapTable.GetData(worldData.worldMapId, AzurWorld.Instance.CurWorldId);
		if (!(data == null) && (!data.GetCommonTagList.Contains(StoryConst.StoryAlwaysShowTag) || !(m_Section != null) || m_Section.IsInHideArea(aliveEntity.transform.position)))
		{
			AzurWorld.visbleMgr.SetEntityVisible(m_IsShow, worldData.entityId, EEntityHideSource.PlayStory);
		}
	}

	private void OnEventDefaultEntityCreated(EWorldObjectEvent id, VarList args)
	{
		if (args == null || m_Section == null || m_Section.layout == null)
		{
			return;
		}
		int num = args.GetInt(0);
		StoryVisibilityConfigAsset storyVisibilityConfigAsset = AzurWorld.StoryMgr.controller?.dataConfig?.GetConfig<StoryVisibilityConfigAsset>();
		if (!(storyVisibilityConfigAsset != null))
		{
			return;
		}
		foreach (StoryVisibilityConfigAsset.IdData showId in storyVisibilityConfigAsset.showIds)
		{
			if (showId != null && !showId.isShow && showId.id == num && !(showId is StoryVisibilityConfigAsset.IdDataTask))
			{
				EntityHandle entityHandle = AzurWorld.WorldMapMgr?.TryGetEntity(num);
				if (entityHandle != null)
				{
					EntityManager.SetEntityHide(entityHandle, EEntityHideSource.PlayStory, hide: true);
				}
			}
		}
	}

	private void OnEventTaskNpcCreated(ETaskEvent id, VarList args)
	{
		if (args == null || m_Section == null || m_Section.layout == null)
		{
			return;
		}
		int taskId = args.GetInt(0);
		long num = args.GetLong(1);
		StoryVisibilityConfigAsset storyVisibilityConfigAsset = AzurWorld.StoryMgr.controller?.dataConfig?.GetConfig<StoryVisibilityConfigAsset>();
		if (!(storyVisibilityConfigAsset != null))
		{
			return;
		}
		foreach (StoryVisibilityConfigAsset.IdData showId in storyVisibilityConfigAsset.showIds)
		{
			if (showId != null && !showId.isShow && showId.id == num && showId is StoryVisibilityConfigAsset.IdDataTask)
			{
				AzurWorld.TaskMgr?.SetVisableTaskObject(taskId, num, isShow: false);
			}
		}
	}

	public void SetSceneObjectActive(IEnumerable<string> hideSceneLevelNames, bool active)
	{
		if (!Application.isPlaying || hideSceneLevelNames == null)
		{
			return;
		}
		if (m_HideSceneLevelNames == null)
		{
			m_HideSceneLevelNames = new HashSet<string>();
		}
		foreach (string hideSceneLevelName in hideSceneLevelNames)
		{
			if (!string.IsNullOrEmpty(hideSceneLevelName) && (active || m_HideSceneLevelNames.Add(hideSceneLevelName)) && (!active || m_HideSceneLevelNames.Remove(hideSceneLevelName)))
			{
				EngineEventManager.Trigger(new EngineEvents.EnableLevel
				{
					levelName = hideSceneLevelName,
					enable = active
				});
			}
		}
	}

	public void ClearHideSceneLevelNames()
	{
		HashSet<string> hideSceneLevelNames = m_HideSceneLevelNames;
		if (hideSceneLevelNames != null && hideSceneLevelNames.Count > 0)
		{
			SetSceneObjectActive(m_HideSceneLevelNames, active: true);
			m_HideSceneLevelNames = null;
		}
	}

	public void SetNodeVisible(string nodeName, bool isShow)
	{
		AzurNode azurNode = AzurWorld.Instance.GetAzurNode(nodeName);
		if (azurNode == null)
		{
			return;
		}
		if (m_NodeVisible == null)
		{
			m_NodeVisible = new Dictionary<string, bool>();
		}
		if (!m_NodeVisible.ContainsKey(nodeName))
		{
			azurNode.OnAttachEntity -= OnAttachEntity;
			azurNode.OnAttachEntity += OnAttachEntity;
			azurNode.OnDetachEntity -= OnDetachEntity;
			azurNode.OnDetachEntity += OnDetachEntity;
			azurNode.OnAttachWorldInstance -= OnAttachWorldInstance;
			azurNode.OnAttachWorldInstance += OnAttachWorldInstance;
			azurNode.OnDetachWorldInstance -= OnDetachWorldInstance;
			azurNode.OnDetachWorldInstance += OnDetachWorldInstance;
		}
		m_NodeVisible.set_Item(nodeName, isShow);
		foreach (KeyValuePair<int, AliveEntity> attachedEntity in azurNode.attachedEntities)
		{
			if (!attachedEntity.Value.IsValid())
			{
				continue;
			}
			if (attachedEntity.Value is WorldEntity worldEntity)
			{
				if (!m_ConfigShowTypes.Contains(worldEntity.worldData.worldType))
				{
					AzurWorld.visbleMgr.SetEntityVisible(isShow, attachedEntity.Value.data.entityId, EEntityHideSource.PlayStory);
				}
			}
			else
			{
				AzurWorld.visbleMgr.SetEntityVisible(isShow, attachedEntity.Value.data.entityId, EEntityHideSource.PlayStory);
			}
		}
		foreach (KeyValuePair<int, WorldInstance> attachedWorldInstance in azurNode.attachedWorldInstances)
		{
			if (!m_ConfigShowTypes.Contains(attachedWorldInstance.Value.objectType))
			{
				if (attachedWorldInstance.Value is VATInstance)
				{
					AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(isShow, attachedWorldInstance.Value.worldUnitID, EEntityHideSource.PlayStory);
				}
				else
				{
					AzurWorld.visbleMgr.SetWorldInstanceVisible(isShow, attachedWorldInstance.Value.worldInstanceId, EEntityHideSource.PlayStory);
				}
			}
		}
	}

	private void OnAttachEntity(int entityId, string nodeName)
	{
		if (AzurWorld.Instance.GetAzurNode(nodeName) == null || m_NodeVisible == null || !m_NodeVisible.TryGetValue(nodeName, out var value))
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity == null || !entity.IsValid())
		{
			return;
		}
		WorldEntity entity2 = entity.GetEntity<WorldEntity>();
		if (entity2 != null)
		{
			if (!m_ConfigShowTypes.Contains(entity2.worldData.worldType))
			{
				AzurWorld.visbleMgr.SetEntityVisible(value, entityId, EEntityHideSource.PlayStory);
			}
		}
		else
		{
			AzurWorld.visbleMgr.SetEntityVisible(value, entity.entity.data.entityId, EEntityHideSource.PlayStory);
		}
	}

	private void OnDetachEntity(int entityId, string nodeName)
	{
		if (AzurWorld.Instance.GetAzurNode(nodeName) == null || m_NodeVisible == null || !m_NodeVisible.TryGetValue(nodeName, out var value))
		{
			return;
		}
		EntityHandle entity = EntityManager.GetEntity(entityId);
		if (entity != null && entity.IsValid())
		{
			WorldEntity entity2 = entity.GetEntity<WorldEntity>();
			if (entity2 != null && !m_ConfigShowTypes.Contains(entity2.worldData.worldType))
			{
				AzurWorld.visbleMgr.SetEntityVisible(value, entityId, EEntityHideSource.PlayStory);
			}
			else
			{
				AzurWorld.visbleMgr.SetEntityVisible(value, entity.entity.data.entityId, EEntityHideSource.PlayStory);
			}
		}
	}

	private void OnAttachWorldInstance(int worldInstanceId, string nodeName)
	{
		if (AzurWorld.Instance.GetAzurNode(nodeName) == null || m_NodeVisible == null || !m_NodeVisible.TryGetValue(nodeName, out var value))
		{
			return;
		}
		WorldInstance instanceComp = null;
		if (AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(worldInstanceId, out instanceComp) && instanceComp != null && !m_ConfigShowTypes.Contains(instanceComp.objectType))
		{
			if (instanceComp is VATInstance)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(value, instanceComp.worldUnitID, EEntityHideSource.PlayStory);
			}
			else
			{
				AzurWorld.visbleMgr.SetWorldInstanceVisible(value, worldInstanceId, EEntityHideSource.PlayStory);
			}
		}
	}

	private void OnDetachWorldInstance(int worldInstanceId, string nodeName)
	{
		if (AzurWorld.Instance.GetAzurNode(nodeName) == null || m_NodeVisible == null || !m_NodeVisible.TryGetValue(nodeName, out var value))
		{
			return;
		}
		WorldInstance instanceComp = null;
		if (AzurWorld.WorldInstanceMgr.TryGetWorldInstance<WorldInstance>(worldInstanceId, out instanceComp) && instanceComp != null && !m_ConfigShowTypes.Contains(instanceComp.objectType))
		{
			if (instanceComp is VATInstance)
			{
				AzurWorld.visbleMgr.SetWorldUnitVisibleByWorldUnitUId(value, instanceComp.worldUnitID, EEntityHideSource.PlayStory);
			}
			else
			{
				AzurWorld.visbleMgr.SetWorldInstanceVisible(value, worldInstanceId, EEntityHideSource.PlayStory);
			}
		}
	}
}
