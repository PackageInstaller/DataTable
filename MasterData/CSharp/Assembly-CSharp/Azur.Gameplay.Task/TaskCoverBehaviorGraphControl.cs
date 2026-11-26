using System.Collections.Generic;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Units.World;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskCoverBehaviorGraphControl : TaskBaseCommonControl
{
	private struct CurrentTBPdata
	{
		public int bevTreeId;

		public int blueprintId;

		public int entityId;
	}

	private enum SelectType
	{
		TaskNpc,
		WorldNpc
	}

	private Dictionary<int, CurrentTBPdata> m_CurrentTBPdata = new Dictionary<int, CurrentTBPdata>();

	private readonly TaskCoverPlayerSpeedAdaptHelper m_SpeedAdaptHelper = new TaskCoverPlayerSpeedAdaptHelper();

	private TaskCoverBehaviorGraphController m_TaskData => TryGetControllerData<TaskCoverBehaviorGraphController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskServerDataSync, TriggerTask);
		EventAdapter<EWorldObjectEvent>.instance.RegisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, TriggerUnit);
		base.OnCreateObject(controller, taskId);
	}

	public override void UpdateObject()
	{
		TaskCoverTBPData coverData;
		AliveEntity npcEntity;
		if (!CheckStateIsAlive())
		{
			m_SpeedAdaptHelper.RestoreAll();
		}
		else if (!TryGetAdaptTarget(out coverData, out npcEntity))
		{
			m_SpeedAdaptHelper.RestoreAll();
		}
		else
		{
			m_SpeedAdaptHelper.Tick(coverData, npcEntity);
		}
	}

	public override void ResetObject()
	{
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskServerDataSync, TriggerTask);
		EventAdapter<EWorldObjectEvent>.instance.UnregisterEvent(EWorldObjectEvent.WorldUnitGameObjectChange, TriggerUnit);
		m_SpeedAdaptHelper.RestoreAll();
		if (m_TaskData != null && m_TaskData.TBPDataLists != null)
		{
			for (int i = 0; i < m_TaskData.TBPDataLists.Count; i++)
			{
				if (m_TaskData.TBPDataLists.get_Item(i).sceneId != AzurWorld.proxyCenter.curWorldId || !m_CurrentTBPdata.ContainsKey(i))
				{
					continue;
				}
				CurrentTBPdata currentTBPdata = m_CurrentTBPdata.get_Item(i);
				EntityHandle entity = EntityManager.GetEntity(currentTBPdata.entityId);
				if (entity != null && entity.entity is WorldEntity worldEntity)
				{
					using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
					commonArgs.SetValue("BevTreeId", currentTBPdata.bevTreeId);
					commonArgs.SetValue("BlueprintId", currentTBPdata.blueprintId);
					worldEntity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
				}
			}
		}
		m_CurrentTBPdata.Clear();
		base.ResetObject();
	}

	public override bool IsStopObject()
	{
		return false;
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override void OnReset()
	{
		m_SpeedAdaptHelper.RestoreAll();
		base.OnReset();
	}

	public override bool CheckStateIsAlive()
	{
		if (!base.CheckStateIsAlive())
		{
			return false;
		}
		if (!CheckNowTransTask())
		{
			return false;
		}
		return true;
	}

	private void TriggerTask(ETaskEvent id, VarList args)
	{
		int entityId = 0;
		if (m_TaskData.TBPDataLists == null || !CheckStateIsAlive())
		{
			return;
		}
		for (int i = 0; i < m_TaskData.TBPDataLists.Count; i++)
		{
			if (m_TaskData.TBPDataLists.get_Item(i).npcFindType == 1)
			{
				if (m_TaskData.TBPDataLists.get_Item(i).sceneId != AzurWorld.proxyCenter.curWorldId)
				{
					continue;
				}
				int npcId = m_TaskData.TBPDataLists.get_Item(i).npcId;
				WorldUnit worldMapUnit = AzurWorld.WorldMapMgr.GetWorldMapUnit(npcId);
				if (worldMapUnit == null)
				{
					continue;
				}
				entityId = worldMapUnit.TryGetEntityId();
			}
			else
			{
				int npcId2 = m_TaskData.TBPDataLists.get_Item(i).npcId;
				TaskNpcObject taskObjectByTemplate = m_TaskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskObjectByTemplate<TaskNpcObject>(m_taskId, npcId2);
				if (taskObjectByTemplate == null || taskObjectByTemplate.createNpcId != m_TaskData.TBPDataLists.get_Item(i).npcId || !TryGetTaskNpcEntityId(taskObjectByTemplate, out entityId))
				{
					continue;
				}
			}
			TicUnit(i, entityId);
		}
	}

	private void TriggerUnit(EWorldObjectEvent id, VarList args)
	{
		ulong worldUnitKey = args.GetUlong(0);
		int num = args.GetInt(1);
		if (!args.GetBool(2) || m_TaskData.TBPDataLists == null || !CheckStateIsAlive())
		{
			return;
		}
		int entityId = 0;
		for (int i = 0; i < m_TaskData.TBPDataLists.Count; i++)
		{
			if (m_TaskData.TBPDataLists.get_Item(i).npcFindType == 1)
			{
				if (m_TaskData.TBPDataLists.get_Item(i).npcId != num)
				{
					continue;
				}
				entityId = AzurWorld.WorldMapMgr.GetWorldMapUnit(num).TryGetEntityId();
			}
			else if (!(m_TaskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(worldUnitKey) is TaskNpcObject taskNpcObject) || taskNpcObject.createNpcId != m_TaskData.TBPDataLists.get_Item(i).npcId || !TryGetTaskNpcEntityId(taskNpcObject, out entityId))
			{
				continue;
			}
			TicUnit(i, entityId);
		}
	}

	private static bool TryGetTaskNpcEntityId(TaskNpcObject obj, out int entityId)
	{
		entityId = 0;
		EntityHandle entityHandle = obj?.GetAliveEntity();
		if (entityHandle == null || !entityHandle.IsValid())
		{
			return false;
		}
		Entity entity = entityHandle.entity;
		if (entity == null)
		{
			return false;
		}
		entityId = entity.data.entityId;
		return entityId > 0;
	}

	private void TicUnit(int index, int entityId)
	{
		if (!(EntityManager.GetEntity(entityId)?.entity is WorldEntity worldEntity))
		{
			return;
		}
		CurrentTBPdata value = ((!m_CurrentTBPdata.ContainsKey(index)) ? default(CurrentTBPdata) : m_CurrentTBPdata.get_Item(index));
		value.entityId = entityId;
		if (worldEntity.worldData.CurrentBevTreeID != 0)
		{
			value.bevTreeId = worldEntity.worldData.CurrentBevTreeID;
		}
		if (worldEntity.worldData.CurrentBlueprintID != 0)
		{
			value.blueprintId = worldEntity.worldData.CurrentBlueprintID;
		}
		m_CurrentTBPdata.set_Item(index, value);
		TaskCoverTBPData taskCoverTBPData = m_TaskData.TBPDataLists.SafeGetDataSlient(index);
		using CommonArgs commonArgs = ClassManager.Get<CommonArgs>();
		commonArgs.SetValue("BevTreeId", taskCoverTBPData.overrideAI);
		commonArgs.SetValue("BlueprintId", taskCoverTBPData.overrideBP);
		worldEntity.Transmit(ETransmitType.SetWorldAIBevTree, commonArgs);
	}

	private bool TryGetAdaptTarget(out TaskCoverTBPData coverData, out AliveEntity npcEntity)
	{
		coverData = null;
		npcEntity = null;
		if (m_TaskData == null || m_TaskData.TBPDataLists == null)
		{
			return false;
		}
		for (int i = 0; i < m_TaskData.TBPDataLists.Count; i++)
		{
			TaskCoverTBPData taskCoverTBPData = m_TaskData.TBPDataLists.get_Item(i);
			if (taskCoverTBPData != null && taskCoverTBPData.adaptivePlayerMoveSpeed && taskCoverTBPData.overrideAI != 0 && m_CurrentTBPdata.TryGetValue(i, out var value) && value.entityId > 0)
			{
				EntityHandle entity = EntityManager.GetEntity(value.entityId);
				if (entity != null && entity.IsValid() && entity.entity is AliveEntity aliveEntity && aliveEntity.IsValid())
				{
					coverData = taskCoverTBPData;
					npcEntity = aliveEntity;
					return true;
				}
			}
		}
		return false;
	}
}
