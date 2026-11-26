using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;

namespace Azur.Gameplay.Task;

public class TaskCreateBattleItemControl : TaskBaseCommonControl
{
	private class CreateInfo
	{
		public bool Created { get; set; }

		public TaskCreateBattleItemData Data { get; set; }

		public CreateInfo(bool created, TaskCreateBattleItemData data)
		{
			Created = created;
			Data = data;
		}
	}

	private Dictionary<int, List<CreateInfo>> m_itemInfos = new Dictionary<int, List<CreateInfo>>();

	private List<EntityHandle> m_createdItems = new List<EntityHandle>();

	private int m_createdSceneID = -1;

	private bool m_Created;

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnEventTaskServerDataSync);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnEventTaskServerDataSync);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		foreach (TaskCreateBattleItemData itemDataList in TryGetControllerData<TaskCreateBattleItemDataController>().ItemDataLists)
		{
			if (!m_itemInfos.ContainsKey(itemDataList.sceneID))
			{
				m_itemInfos.Add(itemDataList.sceneID, new List<CreateInfo>());
			}
			m_itemInfos.get_Item(itemDataList.sceneID).Add(new CreateInfo(created: false, itemDataList));
		}
		if (CheckStateIsAlive())
		{
			TryDoCreate();
		}
	}

	private void OnEventTaskServerDataSync(ETaskEvent id, VarList args)
	{
		if (CheckStateIsAlive())
		{
			TryDoCreate();
		}
		else
		{
			TryDoDestory();
		}
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
	}

	public override bool CheckStateIsAlive()
	{
		TaskCreateBattleItemDataController taskCreateBattleItemDataController = TryGetControllerData<TaskCreateBattleItemDataController>();
		if (taskCreateBattleItemDataController == null || taskCreateBattleItemDataController.ItemDataLists == null)
		{
			return false;
		}
		return base.CheckStateIsAlive();
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	public override void ResetObject()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnEventTaskServerDataSync);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldStart, OnCutWorldStart);
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		TryDoDestory();
	}

	public override bool IsCanDelete()
	{
		return base.IsCanDelete();
	}

	private void TryDoCreate()
	{
		m_Created = true;
		m_createdSceneID = AzurWorld.Instance.CurWorldId;
		foreach (CreateInfo info in m_itemInfos.get_Item(AzurWorld.Instance.CurWorldId))
		{
			TaskCreateBattleItemData data = info.Data;
			if (!info.Created && data.sceneID == m_createdSceneID)
			{
				EntityManager.CreateItem(new EntityManager.CreateItemData
				{
					configID = data.configId,
					position = data.position,
					rotation = Quaternion.Euler(data.rotation),
					campType = (ECampType)data.campType
				}, (EntityHandle entity) =>
				{
					m_createdItems.Add(entity);
					info.Created = true;
				});
			}
		}
	}

	private void TryDoDestory()
	{
		if (!m_Created)
		{
			return;
		}
		m_Created = false;
		foreach (EntityHandle createdItem in m_createdItems)
		{
			if (createdItem.entity != null)
			{
				EntityManager.RemoveEntityWithEntityId(createdItem.entity.data.entityId);
			}
		}
		m_createdItems.Clear();
		foreach (CreateInfo item in m_itemInfos.get_Item(m_createdSceneID))
		{
			item.Created = false;
		}
	}

	private void OnCutWorldStart(EGameFlowEvent id, VarList args)
	{
		TryDoDestory();
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (CheckStateIsAlive())
		{
			TryDoCreate();
		}
	}
}
