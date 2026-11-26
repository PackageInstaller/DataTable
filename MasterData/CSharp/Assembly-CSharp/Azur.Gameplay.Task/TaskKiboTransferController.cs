using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.Core.Play;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.BigWorld;

namespace Azur.Gameplay.Task;

public class TaskKiboTransferController : TaskBaseCommonControl
{
	private enum EStatus
	{
		Init,
		Start,
		End
	}

	private EStatus m_status;

	private int m_recoverTransformTimerId;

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
		else if (m_status == EStatus.Start)
		{
			if (CheckStateIsFinished())
			{
				m_status = EStatus.End;
				DoControlEnd();
			}
			else
			{
				EnsureKiboTransform();
			}
		}
	}

	public override bool CheckStateIsAlive()
	{
		if (base.CheckStateIsAlive())
		{
			return EntityManager.ControllingEntity != null;
		}
		return false;
	}

	public override void OnReset()
	{
		base.OnReset();
		ResetObject();
	}

	public override void ResetObject()
	{
		ClearRecoverTransformTimer();
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnKiboTransferDead, OnDead);
	}

	public override bool IsCanDelete()
	{
		return m_status == EStatus.End;
	}

	private void DoControlStart()
	{
		TaskKiboTransferDataController taskKiboTransferDataController = TryGetControllerData<TaskKiboTransferDataController>();
		if (taskKiboTransferDataController != null)
		{
			VarList varList = VarList.Get();
			varList.AddInt(taskId);
			varList.AddBool(value: true);
			AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskKiboTransfer, varList);
			AzurWorld.playerMgr.ReqStartKiBoTransform((uint)taskKiboTransferDataController.monsterId, taskKiboTransferDataController.useServerHpLogic);
			EventAdapter<EWorldEvent>.instance.RegisterEvent(EWorldEvent.OnKiboTransferDead, OnDead);
		}
	}

	private void DoControlEnd()
	{
		ClearRecoverTransformTimer();
		AzurWorld.playerMgr.ReqEndKiBoTransform();
		VarList varList = VarList.Get();
		varList.AddInt(taskId);
		varList.AddBool(value: false);
		AzurWorld.TaskMgr.Dispatch(ETaskEvent.TaskKiboTransfer, varList);
		EventAdapter<EWorldEvent>.instance.UnregisterEvent(EWorldEvent.OnKiboTransferDead, OnDead);
	}

	private void OnDead(EWorldEvent et, VarList args)
	{
		ScheduleRecoverTransform(0f);
	}

	private void EnsureKiboTransform()
	{
		if (CheckStateIsAlive() && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			ScheduleRecoverTransform(0f);
		}
	}

	private void ScheduleRecoverTransform(float delayTime)
	{
		if (m_status == EStatus.Start && m_recoverTransformTimerId == 0)
		{
			m_recoverTransformTimerId = TimerMgr.instance.Once(OnRecoverTransformTimer, delayTime, "TaskKiboTransferRecover");
		}
	}

	private void ClearRecoverTransformTimer()
	{
		if (m_recoverTransformTimerId != 0)
		{
			TimerMgr.instance.Stop(m_recoverTransformTimerId);
			m_recoverTransformTimerId = 0;
		}
	}

	private void OnRecoverTransformTimer(float deltaTime)
	{
		m_recoverTransformTimerId = 0;
		if (m_status == EStatus.Start && CheckStateIsAlive() && !AzurWorld.playerMgr.myPlayerData.isKiBoTransformMainControl)
		{
			TaskKiboTransferDataController taskKiboTransferDataController = TryGetControllerData<TaskKiboTransferDataController>();
			if (taskKiboTransferDataController != null)
			{
				AzurWorld.playerMgr.ReqStartKiBoTransform((uint)taskKiboTransferDataController.monsterId, taskKiboTransferDataController.useServerHpLogic);
				ScheduleRecoverTransform(1f);
			}
		}
	}
}
