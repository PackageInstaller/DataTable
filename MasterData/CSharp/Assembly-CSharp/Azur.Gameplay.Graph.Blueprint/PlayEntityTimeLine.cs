using System;
using System.Collections;
using System.Collections.Generic;
using Azur.Gameplay.Core.GameCoroutine;
using Lens.Framework.Extension;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Tools;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("触发物件身上的TimeLine播放", 100)]
[Category("世界/通用/表现")]
[Description("触发物件身上的TimeLine播放")]
public class PlayEntityTimeLine : WorldFlowNode
{
	private new EntityInput<EntityHandle> entity;

	private FlowInput m_flowInput;

	private FlowInput m_play;

	private FlowInput m_stop;

	private FlowInput m_pause;

	private FlowInput m_resum;

	private FlowOutput m_start;

	private FlowOutput m_update;

	private FlowOutput m_onPause;

	private FlowOutput m_finish;

	private FlowOutput m_onEventStart;

	private FlowOutput m_onEventEnd;

	private double m_timeFloat;

	private double m_percent;

	private double m_timeLineLength;

	private string m_eventName;

	private List<string> m_startEventNameList;

	private List<string> m_endEventNameList;

	private ValueInput<double> m_startTime;

	private ValueInput<double> m_targetTime;

	private ValueInput<string> m_timeLineObject;

	private long m_corotineId;

	private PlayableDirector m_playableDirector;

	private List<PlayableDirector> m_playableDirectors = new List<PlayableDirector>();

	private TimelineEventHelper m_timelineEventHelper;

	protected override void OnStop()
	{
		if (m_playableDirector != null)
		{
			m_playableDirector.Stop();
		}
		if (m_corotineId != 0L)
		{
			CoroutineManager.Stop(m_corotineId);
			m_corotineId = 0L;
		}
		UnRegisterTimelineEventAction();
	}

	protected override void RegisterPorts()
	{
		m_flowInput = AddFlowInput("in", OnFlowInput);
		m_pause = AddFlowInput("Pause", OnFlowPause);
		m_stop = AddFlowInput("Stop", OnFlowStop);
		m_resum = AddFlowInput("Resum", OnFlowResum);
		entity = AddEntityInput<EntityHandle>("目标Entity");
		m_start = AddFlowOutput("Start");
		m_update = AddFlowOutput("Update");
		m_onPause = AddFlowOutput("Pause");
		m_finish = AddFlowOutput("Finish");
		m_onEventStart = AddFlowOutput("EventStart");
		m_onEventEnd = AddFlowOutput("EventEnd");
		m_startTime = AddValueInput<double>("startTime");
		m_targetTime = AddValueInput<double>("targetTime");
		m_timeLineObject = AddValueInput<string>("TimeLine ObjectName");
		AddValueOutput("TimeLineLength", () => m_timeLineLength);
		AddValueOutput("LastTime", () => m_timeFloat);
		AddValueOutput("Percentage", () => m_percent);
		AddValueOutput("EventName", () => m_eventName);
	}

	private void OnFlowInput(Flow flow)
	{
		if (entity.value == null || entity.value.entity.transform == null || !GraphHelper.GetTimeLineDirector(entity.value, m_timeLineObject.value, m_playableDirectors, ref m_playableDirector))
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
			StartTimeLine(flow);
		}
		catch (OperationCanceledException)
		{
		}
	}

	private IEnumerator InvokeAsync(double time, double targetTime, Flow flow)
	{
		bool isPaused = false;
		bool isFinished = false;
		bool isLoop = m_playableDirector.extrapolationMode == DirectorWrapMode.Loop;
		while (!isFinished)
		{
			if (!isPaused && (bool)m_playableDirector)
			{
				m_percent = m_playableDirector.time / targetTime;
				m_update.Call(flow);
				if (!isLoop && m_playableDirector.time >= targetTime - 0.009999999776482582)
				{
					isFinished = true;
					if (m_playableDirector != null)
					{
						m_playableDirector.Pause();
					}
				}
			}
			HandleTimelineEvent(flow);
			yield return null;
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
			if (isFinished)
			{
				m_percent = 1.0;
				m_finish.Call(flow);
				break;
			}
		}
	}

	private void OnFlowPause(Flow flow)
	{
		if (!(m_playableDirector == null) && m_playableDirector.state == PlayState.Playing)
		{
			m_playableDirector.Pause();
			m_onPause.Call(flow);
			HandleTimelineEvent(flow);
			UnRegisterTimelineEventAction();
			OnStopUniTask();
		}
	}

	private void OnFlowStop(Flow flow)
	{
		if (!(m_playableDirector == null))
		{
			m_timeFloat = -1.0;
			m_playableDirector.Stop();
			OnStopUniTask();
			UnRegisterTimelineEventAction();
		}
	}

	private void OnFlowResum(Flow flow)
	{
		if (!(m_playableDirector == null))
		{
			OnStopUniTask();
			if (m_playableDirector.state == PlayState.Paused)
			{
				StartTimeLine(flow);
			}
		}
	}

	private void StartTimeLine(Flow flow)
	{
		RegisterTimelineEventAction();
		if (m_startTime.value >= 0.0)
		{
			m_playableDirector.time = m_startTime.value;
		}
		m_playableDirector.Stop();
		m_playableDirector.Play();
		m_timeLineLength = m_playableDirector.duration;
		double value = m_targetTime.value;
		value = ((value <= 0.0) ? m_timeLineLength : value);
		value = ((value < m_timeLineLength) ? value : m_timeLineLength);
		m_corotineId = CoroutineManager.Start(InvokeAsync(m_timeLineLength, value, flow));
	}

	private void OnStopUniTask()
	{
		CoroutineManager.Stop(m_corotineId);
	}

	private void RegisterTimelineEventAction()
	{
		if (!(m_playableDirector == null))
		{
			UnRegisterTimelineEventAction();
			m_timelineEventHelper = m_playableDirector.gameObject.GetOrAddComponent<TimelineEventHelper>();
			m_timelineEventHelper.RegisterEventStart(OnTimelineEventStart);
			m_timelineEventHelper.RegisterEventEnd(OnTimelineEventEnd);
		}
	}

	private void UnRegisterTimelineEventAction()
	{
		m_startEventNameList?.Clear();
		m_endEventNameList?.Clear();
		if (m_timelineEventHelper != null)
		{
			m_timelineEventHelper.ClearAllEvent();
			m_timelineEventHelper = null;
		}
	}

	private void HandleTimelineEvent(Flow flow)
	{
		if (m_startEventNameList != null)
		{
			foreach (string startEventName in m_startEventNameList)
			{
				m_eventName = startEventName;
				m_onEventStart.Call(flow);
			}
			m_startEventNameList.Clear();
		}
		if (m_endEventNameList == null)
		{
			return;
		}
		foreach (string endEventName in m_endEventNameList)
		{
			m_eventName = endEventName;
			m_onEventEnd.Call(flow);
		}
		m_endEventNameList.Clear();
	}

	private void OnTimelineEventStart(string eventName)
	{
		if (m_startEventNameList == null)
		{
			m_startEventNameList = new List<string>();
		}
		m_startEventNameList.Add(eventName);
	}

	private void OnTimelineEventEnd(string eventName)
	{
		if (m_endEventNameList == null)
		{
			m_endEventNameList = new List<string>();
		}
		m_endEventNameList.Add(eventName);
	}
}
