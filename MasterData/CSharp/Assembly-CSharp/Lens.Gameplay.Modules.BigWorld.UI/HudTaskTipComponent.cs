using System.Collections.Generic;
using Azur.Gameplay.Table;
using Azur.Gameplay.Task;
using Lens.Framework.Extension;
using Lens.Framework.UI;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.WorldHud;

namespace Lens.Gameplay.Modules.BigWorld.UI;

public class HudTaskTipComponent : HudSubBaseComponent
{
	public LImage taskTypeImage;

	public override void Refresh()
	{
		ShowTaskTip(((TaskTipToken)m_UserToken).taskId);
	}

	public void ShowTaskTip(int taskId)
	{
		TDTask data = TDBaseTable<TDTaskTable, TDTask, int>.GetData(taskId);
		if (!(data != null))
		{
			return;
		}
		TDTaskType data2 = TDBaseTable<TDTaskTypeTable, TDTaskType, int>.GetData(data.tabType);
		if (!(data2 != null))
		{
			return;
		}
		bool isPending = !AzurWorld.TaskMgr.HasExecuteTaskById(taskId);
		bool optional = false;
		if (((TaskTipToken)m_UserToken).owner.entity is WorldEntity worldEntity)
		{
			TaskNpcObject taskObjectByEntityId = AzurWorld.TaskMgr.GetTaskObjectByEntityId(worldEntity.data.entityId);
			List<TraceInfoBase> taskTraceInfos = AzurWorld.TaskMgr.GetTaskTraceInfos(taskId);
			for (int i = 0; i < taskTraceInfos.Size(); i++)
			{
				if (taskTraceInfos.get_Item(i).TriggerData.targetId == taskObjectByEntityId.createNpcId)
				{
					optional = taskTraceInfos.get_Item(i).GetTaskInfoData().isUnneed;
					break;
				}
			}
		}
		taskTypeImage.LoadSprite(data2.GetMapIcon(optional, isPending));
	}
}
