using System;
using System.Collections.Generic;
using Azur.Gameplay.FeatureControl;
using Azur.Gameplay.Table;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskDisableSystemFunctionByTaskBlockControl : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private bool m_applied;

	private int[] m_systemIds;

	private TaskDisableSystemFunctionByTaskBlockController taskData => TryGetControllerData<TaskDisableSystemFunctionByTaskBlockController>();

	public int taskId => m_taskId;

	protected override void OnCreateObject(TaskBaseCommonController controller, int taskId)
	{
		base.OnCreateObject(controller, taskId);
		m_status = EStatus.Init;
		m_applied = false;
		List<int> block_system = TDBaseTable<TDTaskBlockTable, TDTaskBlock, int>.GetData(taskData.blockId, showErrorTips: false).block_system;
		if (block_system != null && block_system.Count > 0)
		{
			m_systemIds = block_system.ToArray();
		}
		else
		{
			m_systemIds = Array.Empty<int>();
		}
	}

	public override void UpdateObject()
	{
		base.UpdateObject();
		if (m_status == EStatus.Init)
		{
			if (CheckStateIsAlive())
			{
				m_status = EStatus.Start;
			}
			else if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
			}
		}
		else if (m_status == EStatus.Start && !CheckStateIsAlive())
		{
			m_status = EStatus.End;
		}
		if (m_status == EStatus.Start && taskData != null && (!taskData.enableOnlyBeTraced || CheckNowTransTask()))
		{
			DoControlStart();
		}
		else
		{
			DoControlEnd();
		}
	}

	public override void OnReset()
	{
		ResetObject();
		m_systemIds = null;
		base.OnReset();
	}

	public override void ResetObject()
	{
		m_status = EStatus.End;
		DoControlEnd();
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	private void DoControlStart()
	{
		if (!m_applied)
		{
			m_applied = true;
			AzurWorld.FeatureControlMgr.InsetDisableFeatureId(FeatureControlTarget.TaskBlock, m_systemIds);
		}
	}

	private void DoControlEnd()
	{
		if (m_applied)
		{
			m_applied = false;
			AzurWorld.FeatureControlMgr.RemoveDisableFeatureId(FeatureControlTarget.TaskBlock, m_systemIds);
		}
	}
}
