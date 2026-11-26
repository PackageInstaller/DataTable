using Azur.Gameplay.Core;
using Azur.Gameplay.Flows;
using Azur.Gameplay.GameEvent;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskAreaControl : TaskBaseCommonControl
{
	private uint m_areaUID;

	private TaskAreaController taskData => TryGetControllerData<TaskAreaController>();

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		GameFlow.flowEvent.RegisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
		if (isInScene() && CheckStateIsAlive())
		{
			CreateArea();
		}
	}

	private void OnLateUpdateTaskServerData(ETaskEvent id, VarList args)
	{
		if (isInScene())
		{
			if (CheckStateIsAlive())
			{
				CreateArea();
			}
			if (CheckStateIsFinished())
			{
				RemoveArea();
			}
		}
		else if (CheckStateIsFinished())
		{
			RemoveArea();
		}
	}

	private void OnCutWorldComplete(EGameFlowEvent id, VarList args)
	{
		if (isInScene() && CheckStateIsAlive())
		{
			CreateArea();
		}
	}

	private bool isInScene()
	{
		return TDBaseTable<TDWorldAreaUnitDefineTable, TDWorldAreaUnitDefine, int>.GetData(taskData.areaID).sceneId == AzurWorld.Instance.CurWorldId;
	}

	private void CreateArea()
	{
		if (m_areaUID == 0)
		{
			AzurWorld.areaManager.AddAreaCheck(taskData.areaID, out m_areaUID);
		}
	}

	private void RemoveArea()
	{
		if (m_areaUID != 0)
		{
			AzurWorld.areaManager.RemoveAreaCheck(m_areaUID);
		}
	}

	public override bool IsCanDelete()
	{
		return CheckStateIsFinished();
	}

	public override void OnReset()
	{
		ResetObject();
		base.OnReset();
	}

	public override void ResetObject()
	{
		base.ResetObject();
		RemoveArea();
		m_areaUID = 0u;
		GameFlow.flowEvent.UnregisterEvent(EGameFlowEvent.CutWorldComplete, OnCutWorldComplete);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.LateUpdateTaskServerData, OnLateUpdateTaskServerData);
	}
}
