using Azur.Gameplay.FeatureControl;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskDisableSystemFunctionControl : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private TaskDisableSystemFunctionController taskData => TryGetControllerData<TaskDisableSystemFunctionController>();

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
		ResetObject();
		base.OnReset();
	}

	public override void ResetObject()
	{
		if (m_status == EStatus.Start)
		{
			m_status = EStatus.End;
			DoControlEnd();
		}
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	private void DoControlStart()
	{
		AzurWorld.FeatureControlMgr.InsetDisableFeatureId(FeatureControlTarget.TaskBlock, taskData.systemIds);
	}

	private void DoControlEnd()
	{
		AzurWorld.FeatureControlMgr.RemoveDisableFeatureId(FeatureControlTarget.TaskBlock, taskData.systemIds);
	}
}
