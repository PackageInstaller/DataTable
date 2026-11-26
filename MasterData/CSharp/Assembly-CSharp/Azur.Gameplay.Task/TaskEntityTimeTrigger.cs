using System;
using Azur.Gameplay.Core;
using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using Lens.Gameplay.Modules.Azur;

namespace Azur.Gameplay.Task;

public class TaskEntityTimeTrigger : TaskEntityBase
{
	private enum ECheckTimeType
	{
		AfterTime,
		BeforTime,
		InTime,
		DelayTime
	}

	private int m_startDay;

	private float m_startTime;

	private float m_delayTime;

	private float m_delayLength;

	private bool m_WasTracing;

	private void LogTimeTriggerLifecycle(string phase)
	{
	}

	public override void Creat()
	{
		base.Creat();
	}

	public override void Init(int taskId, int nodeId, TaskContentBaseData contentData, Action<bool> callBack)
	{
		base.Init(taskId, nodeId, contentData, callBack);
	}

	public override void Update()
	{
		base.Update();
	}

	public override void Execute()
	{
		LogTimeTriggerLifecycle("Execute");
		base.Execute();
		base.RegisterLinstener(TryToExecute);
	}

	public override bool IsComplate()
	{
		return base.IsComplate();
	}

	public override void Complate()
	{
		LogTimeTriggerLifecycle("Complate");
		base.Complate();
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
	}

	public override void Delete()
	{
		LogTimeTriggerLifecycle("Delete");
		EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		base.Delete();
	}

	public override TaskInfoData GetProgress()
	{
		TaskInfoData progress = base.GetProgress();
		TaskCondTimeTriggerData contentData = GetContentData<TaskCondTimeTriggerData>();
		progress.hasTime = true;
		progress.isJumpDay = true;
		progress.startTime = contentData.startTime;
		progress.endTime = contentData.endTime;
		return progress;
	}

	protected override void TryToExecute()
	{
		GetContentData<TaskCondTimeTriggerData>();
		TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
		m_startDay = baseHandle.GetNowTaskTimeDay();
		m_startTime = baseHandle.GetNowTaskPassTime();
		m_WasTracing = AzurWorld.TaskMgr.GetIsTraceTask(m_taskId);
		EventAdapter<EWorldEvent>.instance.Listen(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
		AzurWorld.TaskMgr.RegisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		TimeCallBack(m_startDay);
		StepOver();
	}

	private void OnTimeHourChange(EWorldEvent id, VarList args)
	{
		TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
		TimeCallBack(baseHandle.GetNowTaskTimeDay());
	}

	private void OnTaskTraceChanged(ETaskEvent id, VarList args)
	{
		if (!GetState() || IsComplate() || AzurWorld.TaskMgr.IsFullReconnectPending)
		{
			return;
		}
		bool isTraceTask = AzurWorld.TaskMgr.GetIsTraceTask(m_taskId);
		if (isTraceTask != m_WasTracing)
		{
			m_WasTracing = isTraceTask;
			if (isTraceTask)
			{
				TaskNodeParamHandler baseHandle = m_taskCore.GetBaseHandle<TaskNodeParamHandler>();
				TimeCallBack(baseHandle.GetNowTaskTimeDay(), advanceDelay: false);
			}
		}
	}

	private bool TimeCallBack(int nowDay, bool advanceDelay = true)
	{
		TaskCondTimeTriggerData contentData = GetContentData<TaskCondTimeTriggerData>();
		int num = nowDay - m_startDay;
		if (contentData.isJumpDay && contentData.jumpDay > 0)
		{
			if (num < contentData.jumpDay)
			{
				return false;
			}
			num -= contentData.jumpDay;
		}
		float nowGameTime = m_taskCore.GetBaseHandle<TaskNodeParamHandler>().GetNowGameTime();
		bool flag = false;
		int passHour = 0;
		switch ((ECheckTimeType)contentData.checkNameType)
		{
		case ECheckTimeType.AfterTime:
			flag = CheckTimeIsInRange(num, (int)nowGameTime, out passHour, contentData.startTime);
			break;
		case ECheckTimeType.BeforTime:
			flag = CheckTimeIsInRange(num, (int)nowGameTime, out passHour, 0, contentData.endTime);
			break;
		case ECheckTimeType.InTime:
			flag = CheckTimeIsInRange(num, (int)nowGameTime, out passHour, contentData.startTime, contentData.endTime);
			break;
		case ECheckTimeType.DelayTime:
			if (advanceDelay)
			{
				m_delayLength++;
			}
			flag = m_delayLength >= m_delayTime;
			break;
		}
		if (flag)
		{
			if (!AzurWorld.TaskMgr.GetIsTraceTask(m_taskId))
			{
				return false;
			}
			int callbackVersion = version;
			m_taskStore.ReqDoTaskIndexStepCount(contentData.conditionId, m_taskId, m_nodeId, index, 1, (int code, object msg) =>
			{
				OnChangeSuccess(callbackVersion, code, msg);
			});
		}
		return flag;
	}

	public bool CheckTimeIsInRange(int passDay, int nowHour, out int passHour, int startHour = 0, int endHour = 48)
	{
		passHour = 0;
		int num = passDay * 24 + nowHour;
		if (num < startHour)
		{
			return false;
		}
		passHour = num % 24;
		if (passHour >= startHour && passHour < endHour)
		{
			return true;
		}
		passHour += 24;
		if (passHour >= startHour)
		{
			return passHour < endHour;
		}
		return false;
	}

	private void OnChangeSuccess(int callbackVersion, int code, object msg)
	{
		if (callbackVersion == version && GetContentData<TaskCondTimeTriggerData>() != null && !AzurWorld.TaskMgr.IsFullReconnectPending && code == 0)
		{
			EventAdapter<EWorldEvent>.instance.Cancel(EWorldEvent.OnTimeHourChange, OnTimeHourChange);
			AzurWorld.TaskMgr.UnregisterEvent(ETaskEvent.TaskChangeTraceTask, OnTaskTraceChanged);
		}
	}
}
