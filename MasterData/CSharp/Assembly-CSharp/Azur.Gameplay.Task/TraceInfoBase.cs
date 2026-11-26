using System;
using System.Collections.Generic;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Framework;
using Lens.Framework.Extension;
using Lens.Framework.Managers;
using Lens.Gameplay.Managers;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld.Config;
using UnityEngine;
using XLua;

namespace Azur.Gameplay.Task;

public abstract class TraceInfoBase : IClass
{
	protected const float DEFUALT_HEIGHT = 1.7f;

	protected static float s_HeightOffset = -1f;

	private int m_RefreshTimerId;

	public bool useForDetail = true;

	public int multiTraceDataIndex = -1;

	public int TaskId { get; private set; }

	public int NodeId { get; private set; }

	public int Index { get; private set; }

	public int conditionLockIdx { get; private set; }

	public LangString limitText { get; private set; }

	public TaskMapTriggerData TriggerData { get; private set; }

	public bool isCondition { get; private set; }

	public Action TaskTraceUpdateAction { get; set; }

	public bool IsWaypointTraceActive { get; private set; }

	uint IClass.objIndex { get; set; }

	int IClass.version { get; set; }

	public void SetWaypointTraceActive(bool active)
	{
		IsWaypointTraceActive = active;
	}

	public virtual void Init(int taskId, int nodeId, int index, TaskMapTriggerData triggerData)
	{
		TaskId = taskId;
		NodeId = nodeId;
		Index = index;
		TriggerData = triggerData;
		conditionLockIdx = -2;
		if (s_HeightOffset < 0f)
		{
			TDGame data = TDGameTable.GetData("TASK_TRACKINGTAGS");
			if (data.IsEmpty())
			{
				s_HeightOffset = 1f;
			}
			else
			{
				s_HeightOffset = TDGameExtend.floatVal(data);
			}
		}
		TaskTraceUpdateAction = OnTaskTraceUpdate;
		int num = -2;
		isCondition = triggerData.triggerType == num;
		if (isCondition)
		{
			m_RefreshTimerId = TimerMgr.instance.Repeat((float d) =>
			{
				CheckCondition();
			}, 1f);
		}
	}

	public TaskInfoData GetTaskInfoData()
	{
		if (AzurWorld.TaskMgr.TryGetNodeInfoParam(TaskId, NodeId, Index, out var data))
		{
			return data;
		}
		return default;
	}

	public virtual bool CanTrace()
	{
		if (AzurWorld.TaskMgr.CheckTaskNodeMutexOccupiedByOther(TaskId))
		{
			return false;
		}
		if (IsWaypointTraceActive)
		{
			return true;
		}
		return limitText == null;
	}

	public virtual bool IsNpcAppearCondMet()
	{
		return true;
	}

	public virtual bool IsInScene(int sceneId = 0)
	{
		if (sceneId <= 0)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		return TriggerData.sceneId == sceneId;
	}

	public bool CheckHaveRelationScene(int sceneId = 0)
	{
		if (sceneId == 0)
		{
			sceneId = AzurWorld.Instance.CurWorldId;
		}
		int num = ((TriggerData != null) ? TriggerData.sceneId : (-1));
		if (num == -1)
		{
			return false;
		}
		TDWorldCity data = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(num);
		if (data == null)
		{
			return false;
		}
		Dictionary<int, int> enterPoints = data.GetEnterPoints();
		if (enterPoints != null && enterPoints.ContainsKey(sceneId))
		{
			return true;
		}
		return false;
	}

	public Vector3 GetPosition(out bool res, bool addHeight = false, int targetSceneId = -1)
	{
		res = false;
		if (TriggerData == null)
		{
			return Vector3.zero;
		}
		int sceneId = TriggerData.sceneId;
		if (sceneId.IsNull())
		{
			return Vector3.zero;
		}
		if (!IsWaypointTraceActive && isCondition && conditionLockIdx > -1)
		{
			return Vector3.zero;
		}
		if (targetSceneId == -1)
		{
			targetSceneId = AzurWorld.Instance.CurWorldId;
		}
		if (sceneId != targetSceneId)
		{
			Dictionary<int, int> enterPoints = TDBaseTable<TDWorldCityTable, TDWorldCity, int>.GetData(sceneId).GetEnterPoints();
			if (enterPoints != null)
			{
				foreach (KeyValuePair<int, int> item in enterPoints)
				{
					if (item.Key == targetSceneId)
					{
						TDWorldmap data = TDWorldmapTable.GetData(item.Value, item.Key);
						Vector3 vector = new Vector3(0f, TDBaseTable<TDWorldSpawnerTable, TDWorldSpawner, int>.GetData(data.spawnerId).objHeight, 0f);
						res = true;
						return data.Position + vector;
					}
				}
			}
		}
		res = TryGetPosition(addHeight, out var pos);
		return pos;
	}

	public string GetTraceSceneText()
	{
		if (limitText != null)
		{
			return "";
		}
		if (IsInScene() || CheckHaveRelationScene())
		{
			return "";
		}
		string cityBorthData = AzurWorld.TaskMgr.GetCityBorthData(TriggerData.sceneId, TriggerData.birthId, cancat: true, out var _);
		if (!string.IsNullOrEmpty(cityBorthData))
		{
			return TDWordsTable.Get("ui_task_main_goto", cityBorthData);
		}
		return "";
	}

	public void UpdateCondition()
	{
		TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)TriggerData.targetId);
		GetConditionDescIndex(data, out var lockIdx);
		conditionLockIdx = lockIdx;
		if (conditionLockIdx >= 0)
		{
			limitText = data.guideDesc.get_Item(conditionLockIdx);
		}
		else
		{
			limitText = null;
		}
	}

	private void CheckCondition()
	{
		TDTaskCondition data = TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetData((int)TriggerData.targetId);
		GetConditionDescIndex(data, out var lockIdx);
		if (conditionLockIdx != lockIdx)
		{
			conditionLockIdx = lockIdx;
			if (conditionLockIdx >= 0)
			{
				limitText = data.guideDesc.get_Item(conditionLockIdx);
			}
			else
			{
				limitText = null;
			}
			OnTaskTraceUpdate();
		}
	}

	private void GetConditionDescIndex(TDTaskCondition taskData, out int lockIdx)
	{
		List<List<int>> guideConditions = taskData.GetGuideConditions();
		lockIdx = -1;
		for (int i = 0; i < guideConditions.Count; i++)
		{
			LuaTable luaTable = LuaManager.GetLuaEnv().NewTable();
			for (int j = 0; j < guideConditions.get_Item(i).Count; j++)
			{
				luaTable[j + 1] = guideConditions.get_Item(i).get_Item(j);
			}
			if (!LuaShitManager.ConditionManager.DoFunc<LuaTable, bool>("singleIsComplete", luaTable))
			{
				lockIdx = i;
				break;
			}
		}
	}

	protected abstract bool TryGetPositionInternal(bool addHeight, out Vector3 pos);

	protected bool TryGetWaypointPosition(bool addHeight, out Vector3 pos)
	{
		pos = default;
		if (!IsWaypointTraceActive || TriggerData?.targetPos == null)
		{
			return false;
		}
		pos = TriggerData.targetPos.ToVector3();
		pos.y += s_HeightOffset;
		return true;
	}

	public bool TryGetPosition(bool addHeight, out Vector3 pos)
	{
		if (TryGetWaypointPosition(addHeight, out pos))
		{
			return true;
		}
		return TryGetPositionInternal(addHeight, out pos);
	}

	public bool TryGetPositionLua(bool addHeight, out float x, out float y, out float z)
	{
		bool result = TryGetPosition(addHeight, out var pos);
		x = pos.x;
		y = pos.y;
		z = pos.z;
		return result;
	}

	public virtual bool CheckInteractTimeRange()
	{
		TaskInfoData taskInfoData = GetTaskInfoData();
		if (taskInfoData.hasTime)
		{
			if (taskInfoData.startTime <= GameTime.GetNowHour())
			{
				return GameTime.GetNowHour() < taskInfoData.endTime;
			}
			return false;
		}
		return true;
	}

	public virtual void SetScreenGuideVisible(bool visible)
	{
	}

	protected virtual void Clear()
	{
		if (isCondition)
		{
			TimerMgr.instance.Stop(m_RefreshTimerId);
		}
		m_RefreshTimerId = 0;
		isCondition = false;
		IsWaypointTraceActive = false;
		TaskId = 0;
		NodeId = 0;
		Index = 0;
		TriggerData = null;
		TaskTraceUpdateAction = null;
		limitText = null;
	}

	void IClass.OnReset()
	{
		Clear();
	}

	private void OnTaskTraceUpdate()
	{
		bool flag = AzurWorld.TaskMgr.GetTaskUIModule().RefreshModuleTask();
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.RefreshUITask);
		AzurWorld.TaskMgr.DispatchTaskDetailRefresh(forceStopAnim: false);
		if (!flag)
		{
			AzurWorld.TaskMgr.DispatchTaskScreenUIRefresh();
		}
	}

	public void Dispose()
	{
		TimerMgr.instance.Stop(m_RefreshTimerId);
		m_RefreshTimerId = 0;
		AzurWorld.TaskMgr.ReleaseTraceInfo(this);
	}
}
