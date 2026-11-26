using Azur.Gameplay.Core;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Task.TaskEventRegisterData;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskSpecialNPCEventHandler : TaskBaseHandle
{
	private enum SpecialNPCType
	{
		EggTakeup = 1,
		PetPuzzle,
		Item,
		Chest
	}

	private TaskNPCEventHandler m_EventHandler => m_taskCore.GetBaseHandle<TaskNPCEventHandler>();

	public void SetTaskCreateSpecialNpcEvent(RegistEventData regData, int type)
	{
		if (regData.specialEventFunc != null)
		{
			CreatTaskSpecialNpcEventData(regData, type);
		}
	}

	private void CreatTaskSpecialNpcEventData(RegistEventData regData, int type)
	{
		if (m_taskCore.GetBaseHandle<TaskObjectControlHandler>().GetTaskWorldObject(regData.taskId, regData.npcId) is TaskNpcObject taskNpcObject)
		{
			VarList varList = VarList.Get();
			varList.AddInt(regData.taskId);
			varList.AddBool(type == 3);
			varList.AddLong(regData.npcId);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskHasSpecialNpc, varList);
			if ((uint)(type - 1) <= 3u)
			{
				taskNpcObject.SetSpecialCallback(regData.specialEventFunc);
			}
		}
	}

	public void SetTaskSpecialNpcEvent(RegistEventData regData)
	{
		if (regData.specialEventFunc != null)
		{
			m_EventHandler.SetTaskCreateNpcEvent(regData);
		}
	}

	public override void OnCreate()
	{
	}

	public override void OnDispose()
	{
	}

	public override void OnUpdate(float deltaTime)
	{
	}
}
