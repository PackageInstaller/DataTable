using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("触发物件身上的TimeLine反向播放", 100)]
[Category("世界/通用/表现")]
[Description("触发物件身上的TimeLine反向播放")]
public class RewindEntityTimeLine : WorldFlowNode
{
	private new EntityInput<EntityHandle> entity;

	private FlowInput m_flowInput;

	private FlowInput m_play;

	private FlowInput m_stop;

	private FlowInput m_pause;

	private FlowInput m_resum;

	private FlowInput m_rewingUpdate;

	private FlowOutput m_start;

	private FlowOutput m_update;

	private FlowOutput m_onPause;

	private FlowOutput m_finish;

	private double m_timeFloat;

	private double m_currentPausedTime;

	private double m_percent;

	private double m_timeLineLength;

	private CancellationTokenSource m_cancellationTokenSource;

	private PlayableDirector m_playableDirector;

	private ValueInput<float> m_playbackSpeed;

	private ValueInput<double> m_targetTime;

	private ValueInput<string> m_timeLineObject;

	private bool isPlaying;

	private List<PlayableDirector> m_playableDirectors = new List<PlayableDirector>();

	protected override void RegisterPorts()
	{
		m_flowInput = AddFlowInput("in", OnFlowInput);
		m_pause = AddFlowInput("Pause", OnFlowPause);
		m_stop = AddFlowInput("Stop", OnFlowStop);
		m_resum = AddFlowInput("Resum", OnFlowResum);
		m_rewingUpdate = AddFlowInput("Rewing", OnFlowRewing);
		entity = AddEntityInput<EntityHandle>("目标Entity");
		m_start = AddFlowOutput("Start");
		m_update = AddFlowOutput("Update");
		m_onPause = AddFlowOutput("Pause");
		m_finish = AddFlowOutput("Finish");
		m_playbackSpeed = AddValueInput<float>("PlaySpeed");
		m_targetTime = AddValueInput<double>("TargetTime");
		m_timeLineObject = AddValueInput<string>("TimeLine ObjectName");
		AddValueOutput("TimeLineLength", () => m_timeLineLength);
		AddValueOutput("LastTime", () => m_timeFloat);
		AddValueOutput("Percentage", () => m_percent);
	}

	private void OnFlowInput(Flow flow)
	{
		OnFlowInputAsync(flow).Forget();
	}

	private async UniTaskVoid OnFlowInputAsync(Flow flow)
	{
		if (entity.value == null || entity.value.entity.transform == null || !GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			return;
		}
		m_timeLineLength = m_playableDirector.duration;
		m_start.Call(flow);
		try
		{
			m_cancellationTokenSource = new CancellationTokenSource();
			await InvokeAsync(m_targetTime.value, flow);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private async UniTask InvokeAsync(double targetTime, Flow flow)
	{
		isPlaying = true;
		m_playableDirector.time = ((m_playableDirector.time < 0.0) ? 0.0 : m_playableDirector.time);
		m_playableDirector.time = ((m_playableDirector.time > m_playableDirector.duration) ? m_playableDirector.duration : m_playableDirector.time);
		while (!m_cancellationTokenSource.IsCancellationRequested && isPlaying)
		{
			m_playableDirector.time += m_playbackSpeed.value * Time.deltaTime;
			m_timeFloat = m_playableDirector.time;
			await UniTask.Yield(PlayerLoopTiming.Update, m_cancellationTokenSource.Token);
		}
		m_playableDirector.Evaluate();
		if (isPlaying && m_playableDirector.time <= targetTime)
		{
			isPlaying = false;
		}
	}

	private void OnFlowPause(Flow flow)
	{
		if (!(m_playableDirector == null))
		{
			PauseTimeline();
			m_playableDirector.Pause();
			isPlaying = false;
			m_onPause.Call(flow);
		}
	}

	private void OnFlowStop(Flow flow)
	{
		if (!(m_playableDirector == null))
		{
			m_timeFloat = -1.0;
			m_playableDirector.Stop();
			if (m_cancellationTokenSource != null)
			{
				m_cancellationTokenSource.Cancel();
			}
			isPlaying = false;
		}
	}

	private void OnFlowResum(Flow flow)
	{
		OnFlowResumAsync(flow).Forget();
	}

	private async UniTaskVoid OnFlowResumAsync(Flow flow)
	{
		if (!(m_playableDirector == null) && !isPlaying)
		{
			isPlaying = true;
			if (m_cancellationTokenSource != null)
			{
				m_cancellationTokenSource.Cancel();
			}
			m_cancellationTokenSource = new CancellationTokenSource();
			await InvokeAsync(m_targetTime.value, flow);
		}
	}

	private void PauseTimeline()
	{
		if (!(m_playableDirector == null))
		{
			isPlaying = false;
			m_currentPausedTime = m_playableDirector.time;
		}
	}

	private void OnFlowRewing(Flow flow)
	{
		InitTimeLine();
		if (m_playableDirector == null)
		{
			return;
		}
		if (m_playbackSpeed.value > 0f)
		{
			if (m_playableDirector.time > m_playableDirector.duration)
			{
				return;
			}
		}
		else if (m_playableDirector.time <= 0.0)
		{
			return;
		}
		m_playableDirector.time += m_playbackSpeed.value * Time.deltaTime;
		m_timeFloat = m_playableDirector.time;
		m_playableDirector.Evaluate();
	}

	private void InitTimeLine()
	{
		if (!(m_playableDirector == null) || GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
		{
			m_playableDirector.time = ((m_playableDirector.time < 0.0) ? 0.0 : m_playableDirector.time);
			m_playableDirector.time = ((m_playableDirector.time > m_playableDirector.duration) ? m_playableDirector.duration : m_playableDirector.time);
			m_playableDirector.Evaluate();
		}
	}
}
