using System;
using System.Collections.Generic;
using System.IO;
using System.Threading.Tasks;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Misc;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Log;
using Azur.Gameplay.Table;
using Lens;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using ProtoBuf;
using UnityEngine;
using YooAsset;

namespace Azur.Gameplay.Task;

public class TaskDataHandler : TaskBaseHandle
{
	private sealed class TaskFileLoadResult
	{
		public TaskBeforSystemData beforData;

		public Dictionary<int, TaskActiveMetadata> taskDataDic = new Dictionary<int, TaskActiveMetadata>();
	}

	private Dictionary<int, TaskContainerGroup> m_taskActiveDic = new Dictionary<int, TaskContainerGroup>();

	private List<int> m_NeedLoadTask = new List<int>();

	private List<int> m_LoadingTaskId = new List<int>();

	private HashSet<int> m_LoadFailedTaskIds = new HashSet<int>();

	private TaskBeforConditionGroup m_taskBeforData;

	private bool m_needCreateBeforNodeAfterLoad;

	private string m_dataPath = string.Empty;

	private bool m_asyncDone = true;

	private bool m_isLoadOver = true;

	private bool m_isQuittingOrDisposed;

	private string m_beforDataPath = string.Empty;

	public override void OnCreate()
	{
		m_isQuittingOrDisposed = false;
		m_dataPath = Application.dataPath;
		RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync("Config/Task/ast_task_client_befordata.bin");
		m_beforDataPath = rawFileHandle.GetRawFilePath();
		rawFileHandle.Release();
		Application.quitting -= OnApplicationQuitting;
		Application.quitting += OnApplicationQuitting;
	}

	public override void OnUpdate(float detaleTime)
	{
		if (!m_isLoadOver)
		{
			_ = m_asyncDone;
		}
	}

	public void NeedLoadBefor()
	{
		if (m_taskBeforData != null)
		{
			m_taskBeforData.CreatBeforNodeData();
			return;
		}
		m_needCreateBeforNodeAfterLoad = true;
		StartTaskLoadFunc();
	}

	public void CreatTaskData(List<int> result)
	{
		for (int i = 0; i < result.Count; i++)
		{
			int num = result.get_Item(i);
			if (num != 0 && !m_taskActiveDic.ContainsKey(num) && !m_LoadFailedTaskIds.Contains(num) && !m_NeedLoadTask.Contains(num))
			{
				m_NeedLoadTask.Add(num);
			}
		}
		if (m_NeedLoadTask.Count > 0)
		{
			m_isLoadOver = false;
			StartTaskLoadFunc();
		}
	}

	public TaskBeforConditionGroup GetTaskStartData()
	{
		return m_taskBeforData;
	}

	public bool IsTaskLoadFailed(int taskId)
	{
		return m_LoadFailedTaskIds.Contains(taskId);
	}

	public void CreatTaskData(int taskId)
	{
		if (!m_taskActiveDic.ContainsKey(taskId) && taskId != 0 && !m_LoadFailedTaskIds.Contains(taskId))
		{
			if (!m_NeedLoadTask.Contains(taskId))
			{
				m_NeedLoadTask.Add(taskId);
			}
			m_isLoadOver = false;
			StartTaskLoadFunc();
		}
	}

	public TaskContainerGroup ChangeTaskExcuteData(int taskId)
	{
		if (m_taskActiveDic.ContainsKey(taskId))
		{
			return m_taskActiveDic.get_Item(taskId);
		}
		return null;
	}

	public TaskActiveMetadata TryGetLoadedTaskMetadata(int taskId)
	{
		if (m_taskActiveDic.TryGetValue(taskId, out var value) && value != null && !value.isNull)
		{
			return value.metadata;
		}
		return null;
	}

	public TaskContainerGroup GetTaskLoadData(int taskId, bool isCreat = true)
	{
		if (m_taskActiveDic.ContainsKey(taskId))
		{
			return m_taskActiveDic.get_Item(taskId);
		}
		if (m_LoadFailedTaskIds.Contains(taskId))
		{
			return null;
		}
		if (isCreat && !AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			CreatTaskData(taskId);
		}
		return null;
	}

	private async void StartTaskLoadFunc()
	{
		try
		{
			if (m_isQuittingOrDisposed || !m_asyncDone)
			{
				return;
			}
			TDTaskTable.InitData();
			if (m_LoadingTaskId.Count <= 0)
			{
				m_LoadingTaskId.AddRange(m_NeedLoadTask);
			}
			List<int> loadingTaskIds = new List<int>();
			loadingTaskIds.AddRange(m_LoadingTaskId);
			List<int> needLoadTaskIds = new List<int>();
			Dictionary<int, string> taskPathDic = new Dictionary<int, string>();
			List<int> loadedTaskIds = null;
			m_asyncDone = false;
			int errTaskId = 0;
			try
			{
				for (int i = 0; i < loadingTaskIds.Count; i++)
				{
					int num = loadingTaskIds.get_Item(i);
					errTaskId = num;
					if (!m_LoadFailedTaskIds.Contains(num) && !m_taskActiveDic.ContainsKey(num))
					{
						RawFileHandle rawFileHandle = AzurAssets.LoadRawFileSync(StringTool.Format("Config/Task/ast_task_client_{0}.bin", num));
						string rawFilePath = rawFileHandle.GetRawFilePath();
						rawFileHandle.Release();
						if (TDBaseTable<TDTaskTable, TDTask, int>.GetData(num).id != 0)
						{
							taskPathDic.set_Item(num, rawFilePath);
							needLoadTaskIds.Add(num);
						}
						else
						{
							m_LoadFailedTaskIds.Add(num);
						}
					}
				}
				bool needLoadBeforData = m_taskBeforData == null;
				string beforDataPath = m_beforDataPath;
				TaskFileLoadResult loadResult = await System.Threading.Tasks.Task.Run(() => ClientProtoFileLoad(needLoadTaskIds, taskPathDic, needLoadBeforData, beforDataPath));
				if (m_isQuittingOrDisposed)
				{
					return;
				}
				loadedTaskIds = ApplyTaskFileLoadResult(needLoadTaskIds, loadResult);
				for (int num2 = 0; num2 < needLoadTaskIds.Count; num2++)
				{
					int item = needLoadTaskIds.get_Item(num2);
					if (loadedTaskIds == null || !loadedTaskIds.Contains(item))
					{
						m_LoadFailedTaskIds.Add(item);
					}
				}
			}
			catch (Exception ex)
			{
				if (m_isQuittingOrDisposed)
				{
					return;
				}
				MJLog.LogError("[TaskExec][Data] 任务异步线程获取数据文件以及代码相关功能异常,请检查任务导出数据完善情况!, id:{0}, msg:{1}\nstacktrace:{2}", errTaskId, ex.Message, ex.StackTrace, ELogModule.Task);
				if (errTaskId != 0)
				{
					m_LoadFailedTaskIds.Add(errTaskId);
				}
			}
			if (!m_isQuittingOrDisposed)
			{
				EndTaskLoadFunc(loadingTaskIds, loadedTaskIds);
			}
		}
		catch (Exception exception)
		{
			if (!m_isQuittingOrDisposed)
			{
				Debug.LogException(exception);
			}
		}
	}

	private void OnApplicationQuitting()
	{
		m_isQuittingOrDisposed = true;
	}

	private void EndTaskLoadFunc(List<int> loadingTaskIds, List<int> loadedTaskIds)
	{
		foreach (int loadingTaskId in loadingTaskIds)
		{
			m_NeedLoadTask.Remove(loadingTaskId);
		}
		if (m_NeedLoadTask.Contains(0))
		{
			m_NeedLoadTask.Remove(0);
		}
		List<int> list = new List<int>();
		if (loadedTaskIds != null)
		{
			list.AddRange(loadedTaskIds);
		}
		m_LoadingTaskId.Clear();
		m_asyncDone = true;
		if (m_needCreateBeforNodeAfterLoad)
		{
			m_needCreateBeforNodeAfterLoad = false;
			m_taskBeforData?.CreatBeforNodeData();
		}
		VarList varList = VarList.Get();
		varList.AddObject(list);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.LoadAllTaskOver, varList);
		if (m_NeedLoadTask.Count > 0)
		{
			StartTaskLoadFunc();
		}
		else
		{
			m_isLoadOver = true;
		}
	}

	private static TaskFileLoadResult ClientProtoFileLoad(List<int> loadingTaskIds, Dictionary<int, string> taskPathDic, bool needLoadBeforData, string beforDataPath)
	{
		TaskFileLoadResult taskFileLoadResult = new TaskFileLoadResult();
		if (needLoadBeforData)
		{
			taskFileLoadResult.beforData = GetClientProtoBeforFile(beforDataPath);
		}
		for (int i = 0; i < loadingTaskIds.Count; i++)
		{
			int num = loadingTaskIds.get_Item(i);
			if (num != 0)
			{
				TaskActiveMetadata clientProtoFile = GetClientProtoFile(num, taskPathDic);
				if (clientProtoFile != null)
				{
					taskFileLoadResult.taskDataDic.set_Item(num, clientProtoFile);
				}
			}
		}
		return taskFileLoadResult;
	}

	private List<int> ApplyTaskFileLoadResult(List<int> loadingTaskIds, TaskFileLoadResult loadResult)
	{
		List<int> list = new List<int>();
		if (loadResult == null)
		{
			return list;
		}
		if (m_taskBeforData == null && loadResult.beforData != null)
		{
			try
			{
				TaskBeforConditionGroup taskBeforConditionGroup = new TaskBeforConditionGroup();
				taskBeforConditionGroup.taskCore = m_taskCore;
				taskBeforConditionGroup.SetTaskBeforSystemData(loadResult.beforData);
				m_taskBeforData = taskBeforConditionGroup;
			}
			catch (Exception arg)
			{
				MJLog.LogError("[TaskExec][Data] File does not loaded: {0}", arg);
				MJLog.LogError("[TaskExec][Data] File does not loaded ast_task_client_befordata.bin Error");
			}
		}
		for (int i = 0; i < loadingTaskIds.Count; i++)
		{
			int num = loadingTaskIds.get_Item(i);
			if (!m_taskActiveDic.ContainsKey(num) && loadResult.taskDataDic.TryGetValue(num, out var value))
			{
				TaskContainerGroup taskContainerGroup = new TaskContainerGroup();
				taskContainerGroup.taskCore = m_taskCore;
				taskContainerGroup.metadata = value;
				SetTaskContainerGroupData(num, taskContainerGroup);
				list.Add(num);
			}
		}
		return list;
	}

	private void SetTaskContainerGroupData(int taskId, TaskContainerGroup taskGroup)
	{
		m_taskActiveDic.set_Item(taskId, taskGroup);
	}

	private static TaskActiveMetadata GetClientProtoFile(int taskId, Dictionary<int, string> taskPathDic)
	{
		if (!taskPathDic.TryGetValue(taskId, out var value))
		{
			return null;
		}
		if (File.Exists(value))
		{
			try
			{
				using FileStream source = new FileStream(value, FileMode.Open, FileAccess.Read);
				return Serializer.Deserialize<TaskActiveMetadata>(source);
			}
			catch (Exception arg)
			{
				MJLog.LogError("[TaskExec][Data] 任务配置文件加载错误 File does not loaded: {0}", arg, ELogModule.Task);
				MJLog.LogError("[TaskExec][Data] 任务配置文件加载错误 File does not loaded TaskId : {0}", taskId, ELogModule.Task);
				return null;
			}
		}
		MJLog.LogError("[TaskExec][Data] 任务配置文件加载错误 File does not exist:{0} ", value, ELogModule.Task);
		MJLog.LogError("[TaskExec][Data] 任务配置文件加载错误 File does not exist TaskId : {0}  ", taskId, ELogModule.Task);
		return null;
	}

	private static TaskBeforSystemData GetClientProtoBeforFile(string beforDataPath)
	{
		string path = TempUtil.OptimizePath(beforDataPath);
		if (File.Exists(path))
		{
			try
			{
				using FileStream source = new FileStream(path, FileMode.Open, FileAccess.Read);
				return Serializer.Deserialize<TaskBeforSystemData>(source);
			}
			catch (Exception arg)
			{
				MJLog.LogError("[TaskExec][Data] File does not loaded: {0}", arg);
				MJLog.LogError("[TaskExec][Data] File does not loaded ast_task_client_befordata.bin Error");
			}
		}
		else
		{
			MJLog.LogError("[TaskExec][Data] File does not exist: {0}", beforDataPath);
			MJLog.LogError("[TaskExec][Data] File does not loaded ast_task_client_befordata.bin, because file not exist");
		}
		return null;
	}

	public void ClearRuntimeForFullReconnect()
	{
		m_needCreateBeforNodeAfterLoad = false;
		foreach (KeyValuePair<int, TaskContainerGroup> item in m_taskActiveDic)
		{
			item.Value.DeleteTaskData();
			item.Value.refreshTag = false;
		}
		m_taskBeforData?.ClearRuntimeForFullReconnect();
	}

	public override void OnDispose()
	{
		m_isQuittingOrDisposed = true;
		Application.quitting -= OnApplicationQuitting;
		foreach (KeyValuePair<int, TaskContainerGroup> item in m_taskActiveDic)
		{
			item.Value.DeleteTaskData();
		}
		m_taskActiveDic.Clear();
		m_NeedLoadTask.Clear();
		m_LoadingTaskId.Clear();
		m_LoadFailedTaskIds.Clear();
		if (m_taskBeforData != null)
		{
			m_taskBeforData.OnReset();
			m_taskBeforData = null;
		}
	}
}
