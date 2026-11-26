using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskDisableTransferControl : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private TaskDisableTransferController taskData => TryGetControllerData<TaskDisableTransferController>();

	public int taskId => m_taskId;

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_status = EStatus.Init;
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (m_status == EStatus.Init)
		{
			if (CheckStateIsAlive())
			{
				m_status = EStatus.Start;
				DoControlStart();
			}
			else if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
			}
		}
		else if (m_status == EStatus.Start && !CheckStateIsAlive())
		{
			m_status = EStatus.End;
			DoControlEnd();
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	public override void ResetObject()
	{
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	private void DoControlStart()
	{
	}

	private void DoControlEnd()
	{
	}

	public bool CheckIsDisableInteractTransfer(int worldGuid, EWorldObjectType objectType)
	{
		if (m_status != EStatus.Start)
		{
			return false;
		}
		TaskDisableTransferController taskDisableTransferController = taskData;
		if (taskDisableTransferController == null || taskDisableTransferController.transferItems == null || taskDisableTransferController.transferItems.Length == 0)
		{
			return false;
		}
		if (taskDisableTransferController.enableOnlyBeTraced && AzurWorld.TaskMgr.GetNowTransTaskId() != m_taskId)
		{
			return false;
		}
		for (int i = 0; i < taskDisableTransferController.transferItems.Length; i++)
		{
			TaskDisableTransferItem taskDisableTransferItem = taskDisableTransferController.transferItems[i];
			if (taskDisableTransferItem != null && (taskDisableTransferItem.sceneId == 0 || AzurWorld.Instance.CurWorldId == taskDisableTransferItem.sceneId))
			{
				if (taskDisableTransferItem.npcId == worldGuid)
				{
					return true;
				}
				if (taskDisableTransferItem.npcId == 0 && (objectType == EWorldObjectType.TransferPointSmall || objectType == EWorldObjectType.TransferPointSecondary || objectType == EWorldObjectType.TransferMargin || objectType == EWorldObjectType.DungeonTransfer))
				{
					return true;
				}
			}
		}
		return false;
	}

	public bool CheckIsDisableMapTransfer()
	{
		if (m_status != EStatus.Start)
		{
			return false;
		}
		TaskDisableTransferController taskDisableTransferController = taskData;
		if (taskDisableTransferController == null || taskDisableTransferController.transferItems == null || taskDisableTransferController.transferItems.Length == 0)
		{
			return false;
		}
		if (taskDisableTransferController.enableOnlyBeTraced && AzurWorld.TaskMgr.GetNowTransTaskId() != m_taskId)
		{
			return false;
		}
		for (int i = 0; i < taskDisableTransferController.transferItems.Length; i++)
		{
			TaskDisableTransferItem taskDisableTransferItem = taskDisableTransferController.transferItems[i];
			if (taskDisableTransferItem != null && (taskDisableTransferItem.sceneId == 0 || AzurWorld.Instance.CurWorldId == taskDisableTransferItem.sceneId) && taskDisableTransferItem.npcId == 0)
			{
				return true;
			}
		}
		return false;
	}
}
