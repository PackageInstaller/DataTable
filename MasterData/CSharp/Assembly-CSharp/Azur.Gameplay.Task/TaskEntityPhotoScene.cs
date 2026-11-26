using System;
using Azur.Gameplay.ActWait;
using Azur.Gameplay.Core;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Azur.Gameplay.UI;
using Azur.Gameplay.Units.World;
using Gameplay.Manager.UIManager;
using Lens.Gameplay.Managers.CostumeChangeManager;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskEntityPhotoScene : TaskEntityBase
{
	private const int PhotoNpcSourceWorldNpc = 0;

	private const int PhotoNpcSourceCreateNpc = 1;

	private const int PhotoNpcSourceTaskNpc = 2;

	private int m_InteractSId;

	private new TaskNPCEventHandler m_eventHandler;

	private RegistEventData m_RegData;

	private bool m_IsSuccess;

	private bool m_HasHiddenInteractNpc;

	private int m_InteractNpcOriginLayer = -1;

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
		m_IsSuccess = false;
		m_eventHandler = m_taskCore.GetBaseHandle<TaskNPCEventHandler>();
		SetTaskContent();
		UIManager.RegisterEvent(EUIStatus.Closed, OnUIClosed);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		base.Execute();
		TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
		m_RegData = GetEventData(contentData);
		if (!IsTaskNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
		{
			m_eventHandler.SetTaskNpcEvent(m_RegData);
		}
		else
		{
			m_eventHandler.SetTaskCreateNpcEvent(m_RegData);
		}
		StepOver();
	}

	private RegistEventData GetEventData(TaskCondPhotoSceneData triggerData)
	{
		RegistEventData registerData = m_taskCore.GetBaseHandle<TaskNPCEventHandler>().GetRegisterData();
		registerData.npcId = triggerData.npcId;
		registerData.sceneId = ((triggerData.sceneId == 0) ? triggerData.mapData.sceneId : triggerData.sceneId);
		registerData.eventId = 36;
		registerData.useInteractIcon = true;
		registerData.taskId = m_taskId;
		registerData.nodeId = m_nodeId;
		registerData.index = index;
		registerData.rangeLength = triggerData.targetRange;
		registerData.btnText = TDTaskTargetTable.GetDataBtnText(triggerData.conditionInfoId);
		registerData.eventFunc = TriggerOver;
		registerData.interactAddCb = OnInteractAdd;
		return registerData;
	}

	private void OnInteractAdd(int arg2)
	{
		m_RegData.registerSid = arg2;
	}

	private void TriggerOver(bool isTrigger = true)
	{
		TryToExecute();
	}

	public void SuccessCallBack(bool isSuccess)
	{
		m_IsSuccess = isSuccess;
		if (ActWaitHelper.CheckPageWaitOpen(UIPageName.pagePhotoPreview) || ActWaitHelper.GetUIIsHased(UIPageName.pagePhotoPreview) || ActWaitHelper.GetUIIsHased(UIPageName.pagePhoto))
		{
			return;
		}
		if (isSuccess)
		{
			TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
			m_taskStore.ReqDoTaskIndexStepCount(contentData.conditionId, m_taskId, m_nodeId, index, 1);
			if (IsTaskNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
			{
				m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
			}
			else
			{
				m_eventHandler.RemoveTaskNpcEvent(m_RegData);
			}
			m_RegData = null;
			m_InteractSId = 0;
			Complate();
		}
		RestoreInteractNpcVisibility();
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		RestoreInteractNpcVisibility();
		RemoveNpcEvent();
		base.Complate();
	}

	public override void Delete()
	{
		RestoreInteractNpcVisibility();
		RemoveNpcEvent();
		UIManager.UnregisterEvent(EUIStatus.Closed, OnUIClosed);
		base.Delete();
	}

	private void SetTaskContent()
	{
		TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
		if (contentData != null)
		{
			if (IsCreateNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
			{
				TryCreateTaskNpc(contentData.interactNpcData);
			}
			if (IsCreateNpcSource(contentData.targetNpcSourceType, contentData.targetNpcData))
			{
				TryCreateTaskNpc(contentData.targetNpcData);
			}
		}
	}

	private void RemoveNpcEvent()
	{
		TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
		if (!IsTaskNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
		{
			m_eventHandler.RemoveTaskNpcEvent(m_RegData);
		}
		else
		{
			m_eventHandler.RemoveLocalTaskNpcEvent(m_RegData);
		}
		m_RegData = null;
		if (IsCreateNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.interactNpcData, m_taskId);
		}
		if (IsCreateNpcSource(contentData.targetNpcSourceType, contentData.targetNpcData))
		{
			m_taskCore.GetBaseHandle<TaskObjectControlHandler>().RemoveTaskNpc(contentData.targetNpcData, m_taskId);
		}
	}

	protected override void TryToExecute()
	{
		TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
		Vector3 oriPos = Vector3.zero;
		Vector3 targetPos = Vector3.zero;
		int targetEntity = 0;
		checked
		{
			if (IsTaskNpcSource(contentData.interactNpcSourceType, contentData.interactNpcData))
			{
				if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, contentData.npcId) is TaskNpcObject taskNpcObject)
				{
					Entity entity = taskNpcObject.GetAliveEntity()?.entity;
					if (entity != null && entity.IsValid())
					{
						oriPos = entity.transform.position;
					}
				}
			}
			else
			{
				WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit((int)contentData.npcId);
				if (worldMapUnit != null)
				{
					oriPos = worldMapUnit.GetCurrentPos();
				}
			}
			if (IsTaskNpcSource(contentData.targetNpcSourceType, contentData.targetNpcData))
			{
				if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, contentData.targetNpcId) is TaskNpcObject taskNpcObject2)
				{
					Entity entity2 = taskNpcObject2.GetAliveEntity()?.entity;
					if (entity2 != null && entity2.IsValid())
					{
						targetEntity = entity2.data.entityId;
						targetPos = entity2.transform.position;
						float? num = (entity2 as AliveEntity)?.model?.Get<BiologyAvatar>()?.shadow.characterBounds.center.y;
						if (num.HasValue)
						{
							float y = Mathf.Abs(num.Value - targetPos.y);
							targetPos += new Vector3(0f, y, 0f);
						}
					}
				}
			}
			else
			{
				WorldUnit worldMapUnit2 = AzurWorld.WorldMapMgr.GetWorldMapUnit((int)contentData.targetNpcId);
				if (worldMapUnit2 != null)
				{
					targetEntity = worldMapUnit2.TryGetEntityId();
					targetPos = worldMapUnit2.GetCurrentPos();
					float? num2 = worldMapUnit2.GetInstance<WorldEntity>()?.model?.Get<BiologyAvatar>()?.shadow.characterBounds.center.y;
					if (num2.HasValue)
					{
						float y2 = Mathf.Abs(num2.Value - targetPos.y);
						targetPos += new Vector3(0f, y2, 0f);
					}
				}
				TDWorldmap data = TDWorldmapTable.GetData((int)contentData.targetNpcId, contentData.mapData.sceneId);
				if (data != null)
				{
					TDWorldSpawner data2 = TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId);
					float num3 = ((data2.objHeight == 0f) ? 0.5f : (data2.objHeight * 0.5f));
					targetPos += Vector3.up * num3;
				}
			}
			if (contentData.hideInteractNpc)
			{
				HideInteractNpc(contentData);
			}
			WorldAdapter.OpenTaskPhotoPage(contentData, oriPos, targetPos, targetEntity, SuccessCallBack);
		}
	}

	private void HideInteractNpc(TaskCondPhotoSceneData data)
	{
		m_HasHiddenInteractNpc = SetInteractNpcVisible(data, visible: false);
	}

	private void RestoreInteractNpcVisibility()
	{
		if (m_HasHiddenInteractNpc)
		{
			TaskCondPhotoSceneData contentData = GetContentData<TaskCondPhotoSceneData>();
			if (contentData != null)
			{
				SetInteractNpcVisible(contentData, visible: true);
				m_HasHiddenInteractNpc = false;
			}
		}
	}

	private bool SetInteractNpcVisible(TaskCondPhotoSceneData data, bool visible)
	{
		IModel model = null;
		if (IsTaskNpcSource(data.interactNpcSourceType, data.interactNpcData))
		{
			if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(m_taskId, data.npcId) is TaskNpcObject taskNpcObject)
			{
				int aliveEntityId = taskNpcObject.GetAliveEntityId();
				if (aliveEntityId != 0)
				{
					AzurWorld.visbleMgr.SetEntityVisible(visible, aliveEntityId, EEntityHideSource.TaskCreateNpc);
				}
				model = (taskNpcObject.GetAliveEntity()?.entity as AliveEntity)?.model;
			}
		}
		else
		{
			WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit((int)data.npcId);
			if (worldMapUnit != null)
			{
				AzurWorld.visbleMgr.SetWorldObjectVisible(visible, worldMapUnit.WorldMapId, EEntityHideSource.TaskCreateNpc);
				model = worldMapUnit.GetInstance<WorldEntity>()?.model;
			}
		}
		if (model == null || !model.IsValid())
		{
			return false;
		}
		if (visible)
		{
			if (m_InteractNpcOriginLayer >= 0)
			{
				model.SetLayer(m_InteractNpcOriginLayer);
				m_InteractNpcOriginLayer = -1;
			}
		}
		else
		{
			m_InteractNpcOriginLayer = model.gameObject.layer;
			model.SetLayer(13);
		}
		return true;
	}

	private static bool IsCreateNpcSource(int sourceType, TaskBaseOverrideData npcData)
	{
		if (npcData != null)
		{
			if (sourceType != 1)
			{
				return sourceType == 0;
			}
			return true;
		}
		return false;
	}

	private static bool IsTaskNpcSource(int sourceType, TaskBaseOverrideData npcData)
	{
		switch (sourceType)
		{
		case 0:
			return npcData != null;
		default:
			return false;
		case 1:
		case 2:
			return true;
		}
	}

	private void OnUIClosed(EUIStatus id, VarList args)
	{
		string text = args.GetString(0);
		if (text == UIPageName.pagePhotoPreview)
		{
			SuccessCallBack(m_IsSuccess);
		}
		if (text == UIPageName.pagePhoto)
		{
			RestoreInteractNpcVisibility();
		}
	}
}
