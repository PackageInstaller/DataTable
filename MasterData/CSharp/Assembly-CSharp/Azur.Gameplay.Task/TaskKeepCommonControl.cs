namespace Azur.Gameplay.Task;

public abstract class TaskKeepCommonControl : TaskBaseCommonControl
{
	protected EStatus m_status;

	protected bool m_applied;

	private TaskSpatialScopeWatcher m_spatialScopeWatcher;

	private bool IsInsideSpatialScope
	{
		get
		{
			if (m_spatialScopeWatcher != null)
			{
				return m_spatialScopeWatcher.IsInside;
			}
			return true;
		}
	}

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_status = EStatus.Init;
		m_applied = false;
		m_spatialScopeWatcher?.Dispose();
		m_spatialScopeWatcher = ((controller != null && controller.spatialScope?.enabled == true) ? new TaskSpatialScopeWatcher(controller.spatialScope) : null);
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		m_spatialScopeWatcher?.Update();
		if (m_status == EStatus.End)
		{
			return;
		}
		if (CheckStateIsFinished())
		{
			m_status = EStatus.End;
			DoControlEnd();
		}
		else if (!CheckStateIsAlive())
		{
			if (m_status == EStatus.Start)
			{
				m_status = EStatus.End;
				DoControlEnd();
			}
		}
		else
		{
			m_status = EStatus.Start;
			if (IsInsideSpatialScope)
			{
				DoControlStart();
			}
			else
			{
				DoControlEnd();
			}
		}
	}

	public override void OnReset()
	{
		ResetObject();
		m_spatialScopeWatcher?.Dispose();
		m_spatialScopeWatcher = null;
		base.OnReset();
	}

	public override void ResetObject()
	{
		DoControlEnd();
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	protected abstract void DoControlStart();

	protected abstract void DoControlEnd();
}
