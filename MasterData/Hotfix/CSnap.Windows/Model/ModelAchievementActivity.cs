using System.Collections.Generic;
using CSnap.Client;
using ProtoObject;

namespace Model;

public class ModelAchievementActivity : ModelBase
{
	protected override void OnReset()
	{
	}

	public int GetRedDot(int actId)
	{
		ModelTask model = ModelFacade4Lobby.GetModel<ModelTask>();
		List<int> taskGroupListByActId = model.GetTaskGroupListByActId(actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).Showtype == 1 && model.GetTaskGroupRedDot(taskGroupListByActId.get_Item(i)) > 0)
			{
				return 1;
			}
		}
		return 0;
	}

	public bool IsCompleted(int actId)
	{
		ModelTask model = ModelFacade4Lobby.GetModel<ModelTask>();
		List<int> taskGroupListByActId = model.GetTaskGroupListByActId(actId);
		for (int i = 0; i < taskGroupListByActId.Count; i++)
		{
			if (PbConfigManager.GetTables().TbActivityTaskGroup.Get(taskGroupListByActId.get_Item(i)).Showtype != 1)
			{
				continue;
			}
			List<int> taskListByTaskGroupId = model.GetTaskListByTaskGroupId(taskGroupListByActId.get_Item(i));
			for (int j = 0; j < taskListByTaskGroupId.Count; j++)
			{
				if (model.TryGetTaskInfo(taskListByTaskGroupId.get_Item(j), out var taskinfo) && taskinfo.state != ACTIVITY_TASK_STATE.AtsReceive)
				{
					return false;
				}
			}
		}
		return true;
	}
}
