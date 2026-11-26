using System.Diagnostics;
using Azur.Gameplay.ErrorCode;
using UnityEngine;

namespace Azur.Gameplay.Flows;

public abstract class FlowTask
{
	protected BaseFlow _runningFlow;

	protected readonly Stopwatch m_Watch = new Stopwatch();

	private float m_NotifyCounter;

	public float TimeElapsed => (float)m_Watch.ElapsedMilliseconds / 1000f;

	protected virtual float OvertimeDuration => FlowDefine.OVERTIME_DURATION;

	protected virtual bool ShouldReportOvertimeError => true;

	protected T GetRunningArgs<T>() where T : FlowTaskArgs
	{
		return _runningFlow.GetTaskRunningArgs<T>();
	}

	public void Start(BaseFlow runningFlow)
	{
		m_Watch.Restart();
		m_NotifyCounter = 0f;
		_runningFlow = runningFlow;
		OnStart();
	}

	public void Update()
	{
		OnUpdate();
		ValidateOvertime();
	}

	public void End()
	{
		m_Watch.Stop();
		OnEnd();
	}

	public void Reset()
	{
		_runningFlow = null;
		ResetTask();
	}

	public bool IsComplete()
	{
		return IsTaskComplete();
	}

	protected abstract void OnStart();

	protected abstract void OnUpdate();

	protected abstract void OnEnd();

	public abstract float GetTaskProgress();

	public abstract bool IsTaskComplete();

	protected abstract void ResetTask();

	private void ValidateOvertime()
	{
		if (TimeElapsed > OvertimeDuration && !(Time.realtimeSinceStartup < m_NotifyCounter))
		{
			bool flag = TimeElapsed >= OvertimeDuration * 2f;
			m_NotifyCounter = Time.realtimeSinceStartup + FlowDefine.OVERTIME_NOTIFY_INTERVAL;
			if (ShouldReportOvertimeError)
			{
				ErrorCode(flag ? EClientErrorCode.OvertimeCritical : EClientErrorCode.Overtime, $"已用时{TimeElapsed}s!" + OvertimeLog());
			}
		}
	}

	protected void ErrorCode(EClientErrorCode _errorCode, string _msg = "", bool _pause = false)
	{
		ClientErrorCodeManager.Throw(_errorCode, "[" + GetType().Name + "] " + _msg, _pause);
	}

	public virtual string OvertimeLog()
	{
		return string.Empty;
	}
}
