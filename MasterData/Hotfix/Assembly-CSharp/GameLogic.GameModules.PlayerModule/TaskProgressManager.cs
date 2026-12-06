using System;
using System.Collections.Generic;
using BProto.V.Task;
using GameLogic.GameModules.MessageModule;
using GameLogic.Helper;
using Google.Protobuf.Collections;
using HttpProto;

namespace GameLogic.GameModules.PlayerModule;

public class TaskProgressManager : IDisposable
{
	private Dictionary<TaskProgressTrait, TaskProgress> _dictNowProgress = new Dictionary<TaskProgressTrait, TaskProgress>();

	private Dictionary<int, List<TaskProgress>> _dictTaskProgress = new Dictionary<int, List<TaskProgress>>();

	public void Dispose()
	{
		foreach (KeyValuePair<TaskProgressTrait, TaskProgress> item in _dictNowProgress)
		{
			item.Value.Dispose();
		}
		_dictNowProgress.Clear();
		_dictTaskProgress.Clear();
	}

	public void CreateTaskProgress(TaskData in_step, ProtoData_Task_condData[] in_progressStr)
	{
		if (in_step == null)
		{
			return;
		}
		int taskId = in_step.TaskId;
		if (_dictTaskProgress.ContainsKey(taskId))
		{
			List<TaskProgress> list = _dictTaskProgress.get_Item(taskId);
			for (int i = 0; i < list.Count; i++)
			{
				TaskProgress taskProgress = list.get_Item(i);
				int progressValue = getProgressValue(taskProgress.Trait.x, taskProgress.Trait.y, in_progressStr);
				taskProgress.RelativeTask_update(taskId, progressValue);
			}
			return;
		}
		List<TaskProgress> list2 = new List<TaskProgress>();
		List<List<string>> list3 = in_step.goal.ParseCommonMultiStrFromStr_cache();
		for (int j = 0; j < list3.Count; j++)
		{
			List<string> list4 = list3.get_Item(j);
			if (list4 == null || list4.Count != 3)
			{
				continue;
			}
			int result = -1;
			int.TryParse(list4.get_Item(0), out result);
			TaskProgressTrait taskProgressTrait = new TaskProgressTrait
			{
				x = result,
				y = list4.get_Item(1)
			};
			int result2 = 0;
			int.TryParse(list4.get_Item(2), out result2);
			int progressValue2 = getProgressValue(taskProgressTrait.x, taskProgressTrait.y, in_progressStr);
			TaskProgress taskProgress2 = null;
			if (_dictNowProgress.ContainsKey(taskProgressTrait))
			{
				taskProgress2 = _dictNowProgress.get_Item(taskProgressTrait);
			}
			else
			{
				taskProgress2 = TaskProgress.Create(taskProgressTrait, in_step, result2, progressValue2);
				if (taskProgress2 == null)
				{
					return;
				}
				_dictNowProgress.Add(taskProgressTrait, taskProgress2);
			}
			taskProgress2.RelativeTask_add(in_step, result2, progressValue2);
			list2.Add(taskProgress2);
		}
		_dictTaskProgress.Add(taskId, list2);
	}

	public void ClearCompletedTaskProgress(int in_taskId)
	{
		if (!_dictTaskProgress.ContainsKey(in_taskId))
		{
			return;
		}
		List<TaskProgress> list = _dictTaskProgress.get_Item(in_taskId);
		for (int num = list.Count - 1; num >= 0; num--)
		{
			TaskProgress taskProgress = list.get_Item(num);
			taskProgress.RelativeTask_remove(in_taskId);
			if (taskProgress.RelativeTask_count() == 0)
			{
				list.Remove(taskProgress);
				_dictNowProgress.Remove(taskProgress.Trait);
				taskProgress.Dispose();
			}
		}
		_dictTaskProgress.Remove(in_taskId);
	}

	public void UpdateTaskProgress(int in_acquireId, int taskStatus, RepeatedField<TaskCond> in_listCond)
	{
		if (_dictTaskProgress.ContainsKey(in_acquireId))
		{
			List<TaskProgress> list = _dictTaskProgress.get_Item(in_acquireId);
			for (int num = list.Count - 1; num >= 0; num--)
			{
				list.get_Item(num).UpdateProgress(in_acquireId, in_listCond);
			}
		}
	}

	public List<TaskProgress> GetProgresses_careNull(int in_taskId)
	{
		if (_dictTaskProgress.ContainsKey(in_taskId))
		{
			return _dictTaskProgress.get_Item(in_taskId);
		}
		return null;
	}

	private int getProgressValue(int in_x, string in_y, ProtoData_Task_condData[] in_progressStr)
	{
		if (in_progressStr == null)
		{
			return 0;
		}
		List<string[]> list = new List<string[]>();
		foreach (ProtoData_Task_condData protoData_Task_condData in in_progressStr)
		{
			list.Add(new string[3]
			{
				protoData_Task_condData.type.ToString() ?? "",
				protoData_Task_condData.mark,
				protoData_Task_condData.value.ToString() ?? ""
			});
		}
		for (int j = 0; j < list.Count; j++)
		{
			string[] array = list.get_Item(j);
			if (array != null && array.Length == 3)
			{
				int result = -1;
				string text = array[1];
				int result2 = 0;
				int.TryParse(array[0], out result);
				int.TryParse(array[2], out result2);
				if (result == in_x && text == in_y)
				{
					return result2;
				}
			}
		}
		return 0;
	}
}
