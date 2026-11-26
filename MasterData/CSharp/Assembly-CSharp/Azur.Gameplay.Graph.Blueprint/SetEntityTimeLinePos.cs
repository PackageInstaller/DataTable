using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("设置TimeLine的播放时间位置", 100)]
[Category("世界/通用/表现")]
[Description("设置TimeLine的播放时间位置，可以选择从这个位置开始播放，或者设置到这个位置后暂停")]
public class SetEntityTimeLinePos : WorldUpdatableFlowNode
{
	private new EntityInput<EntityHandle> entity;

	private FlowOutput m_start;

	private FlowOutput m_update;

	private FlowOutput m_onPause;

	private FlowOutput m_finish;

	private double m_timeFloat;

	private double m_percent;

	private double m_timeLineLength;

	private ValueInput<double> m_setPosTime;

	private ValueInput<string> m_timeLineObject;

	private ValueInput<double> m_frameRate;

	private CancellationTokenSource m_cancellationTokenSource;

	private PlayableDirector m_playableDirector;

	private List<PlayableDirector> m_playableDirectors = new List<PlayableDirector>();

	private bool m_isPlayToPauseActive;

	private Flow m_playToPauseFlow;

	private double m_targetPauseTime;

	private double m_prevDirectorTime;

	protected override void OnStop()
	{
		OnStopUniTask();
	}

	protected override void OnPostStop()
	{
		if (m_isPlayToPauseActive)
		{
			m_isPlayToPauseActive = false;
			StopUpdateRunning();
		}
		if (m_playableDirector != null)
		{
			m_playableDirector.Stop();
		}
		if (m_cancellationTokenSource != null)
		{
			m_cancellationTokenSource.Cancel();
		}
	}

	protected override void RegisterPorts()
	{
		AddFlowInput("Play", OnFlowInput);
		AddFlowInput("Set", OnFlowSetTime);
		AddFlowInput("PauseSet", OnFlowPuseSetTime);
		AddFlowInput("PlayToPause", OnFlowPlayToPause);
		entity = AddEntityInput<EntityHandle>("目标Entity");
		m_start = AddFlowOutput("Start");
		m_update = AddFlowOutput("Update");
		m_onPause = AddFlowOutput("Pause");
		m_finish = AddFlowOutput("Finish");
		m_setPosTime = AddValueInput<double>("Timeline Pos");
		m_timeLineObject = AddValueInput<string>("Timeline ObjectName");
		m_frameRate = AddValueInput<double>("FrameRate");
		AddValueOutput("TimelineLength", () => m_timeLineLength);
		AddValueOutput("LastTime", () => m_timeFloat);
		AddValueOutput("Percentage", () => m_percent);
	}

	private void OnFlowInput(Flow flow)
	{
		if (entity.value == null || entity.value.entity == null || entity.value.entity.transform == null || !GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			return;
		}
		if (m_playableDirector == null)
		{
			m_finish.Call(flow);
			return;
		}
		m_start.Call(flow);
		try
		{
			StartTimeLine(flow).Forget();
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async UniTask InvokeAsync(Flow flow)
	{
		bool isPaused = false;
		bool isFinished = false;
		while (!isFinished)
		{
			if (!isPaused)
			{
				if ((bool)m_playableDirector)
				{
					m_percent = m_playableDirector.time / m_playableDirector.duration;
				}
				m_update.Call(flow);
				if (m_playableDirector == null || m_playableDirector.time >= m_playableDirector.duration - 0.009999999776482582)
				{
					isFinished = true;
					if (m_playableDirector != null)
					{
						m_playableDirector.Pause();
						m_onPause.Call(flow);
					}
				}
			}
			await UniTask.Yield(PlayerLoopTiming.Update, m_cancellationTokenSource.Token);
			if (m_playableDirector != null)
			{
				if (m_playableDirector.state == PlayState.Paused)
				{
					isPaused = true;
				}
				else if ((m_playableDirector.state != PlayState.Paused) & isPaused)
				{
					isPaused = false;
				}
			}
			if (!isPaused & isFinished)
			{
				m_percent = 1.0;
				m_finish.Call(flow);
				break;
			}
		}
	}

	private void OnFlowSetTime(Flow flow)
	{
		if (GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			if (m_playableDirector == null)
			{
				m_finish.Call(flow);
			}
			else
			{
				SetTimeLineTimePos();
			}
		}
	}

	private void OnFlowPuseSetTime(Flow flow)
	{
		if (!GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			return;
		}
		if (m_playableDirector == null)
		{
			m_finish.Call(flow);
			return;
		}
		if (m_playableDirector.state == PlayState.Playing)
		{
			m_playableDirector.Pause();
			m_onPause.Call(flow);
		}
		SetTimeLineTimePos();
	}

	private void OnFlowPlayToPause(Flow flow)
	{
		if (entity.value != null && entity.value.entity != null && entity.value.entity.transform != null && GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			if (m_playableDirector == null)
			{
				m_finish.Call(flow);
				return;
			}
			m_timeLineLength = m_playableDirector.duration;
			double num = ((m_frameRate.value > 0.0) ? m_frameRate.value : 30.0);
			double num2 = m_setPosTime.value / num;
			num2 = ((num2 < 0.0) ? m_timeLineLength : num2);
			num2 = ((num2 > m_timeLineLength) ? m_timeLineLength : num2);
			m_targetPauseTime = num2;
			m_playToPauseFlow = flow;
			m_playableDirector.Play();
			m_prevDirectorTime = m_playableDirector.time;
			m_start.Call(flow);
			m_isPlayToPauseActive = true;
			StartUpdateRunning();
		}
	}

	protected override void OnUpdate(float deltaTime)
	{
		if (!m_isPlayToPauseActive)
		{
			return;
		}
		if (m_playableDirector == null)
		{
			m_isPlayToPauseActive = false;
			StopUpdateRunning();
			return;
		}
		double time = m_playableDirector.time;
		m_percent = time / m_playableDirector.duration;
		m_update.Call(m_playToPauseFlow);
		bool flag = ((!(time >= m_prevDirectorTime)) ? (m_targetPauseTime >= m_prevDirectorTime || m_targetPauseTime <= time) : (time >= m_targetPauseTime));
		m_prevDirectorTime = time;
		if (flag)
		{
			m_playableDirector.time = m_targetPauseTime;
			m_playableDirector.Evaluate();
			m_playableDirector.Pause();
			m_onPause.Call(m_playToPauseFlow);
			m_isPlayToPauseActive = false;
			StopUpdateRunning();
		}
	}

	private async UniTaskVoid StartTimeLine(Flow flow)
	{
		m_cancellationTokenSource = new CancellationTokenSource();
		m_playableDirector.Play();
		SetTimeLineTimePos();
		await InvokeAsync(flow);
	}

	private void OnStopUniTask()
	{
		if (m_cancellationTokenSource != null)
		{
			m_cancellationTokenSource.Cancel();
		}
	}

	private void SetTimeLineTimePos()
	{
		m_timeLineLength = m_playableDirector.duration;
		double value = m_setPosTime.value;
		value = ((value < 0.0) ? m_timeLineLength : value);
		value = ((value < m_timeLineLength) ? value : m_timeLineLength);
		m_playableDirector.time = value;
		m_playableDirector.Evaluate();
	}
}
