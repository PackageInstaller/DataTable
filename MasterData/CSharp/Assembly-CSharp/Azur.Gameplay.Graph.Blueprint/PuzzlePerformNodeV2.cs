using System.Collections.Generic;
using Azur.Gameplay.Log;
using Azur.Gameplay.WorldPlayable;
using Lens.Framework;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.Modules.Azur.Interface;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.CanvasCore.Design;
using Lens.Gameplay.Modules.BigWorld.FlowCanvas;
using Lens.Gameplay.Modules.BigWorld.NodeCanvas.Framework;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Graph.Blueprint;

[Name("解谜表现V2", 0)]
[Category("世界/通用/表现")]
[Description("解谜表现，播放Timeline")]
public class PuzzlePerformNodeV2 : BasePlayableObjNode
{
	private struct CachedValue<T>
	{
		public T value;

		public bool hasValue;

		public bool HasChanged(T newValue)
		{
			if (!hasValue)
			{
				value = newValue;
				hasValue = true;
				return true;
			}
			if (!EqualityComparer<T>.Default.Equals(value, newValue))
			{
				value = newValue;
				return true;
			}
			return false;
		}
	}

	private FlowInput m_StartInput;

	private FlowInput m_JumpStartInput;

	private FlowInput m_EndInput;

	private FlowInput m_ReversePlayInput;

	private ValueInput<string> m_TimelineName;

	private ValueInput<float> m_StartNormalizedTime;

	private ValueInput<float> m_PlaySpeedInput;

	private ValueInput<DirectorUpdateMode> m_DirectorUpdateModeInput;

	private List<FlowOutput> m_EventOutputs = new List<FlowOutput>();

	private FlowOutput m_FinishOutput;

	private FlowOutput m_FlowOutput;

	private FlowOutput m_AnyEventTriggerOutput;

	public List<string> m_EventNameList = new List<string>();

	private Flow m_Flow;

	private WorldTimelineHandler m_CurrentTimelineHandler;

	private IItemPlayer m_CurrentItemPlayer;

	private string m_CurrentItemPlayerStateName;

	private double m_TimelineDuration;

	private CachedValue<string> m_CachedTimeLineName;

	private CachedValue<EObjectSelectMode> m_CachedSelectedMode;

	private CachedValue<int> m_CachedSubObjectId;

	private int m_FallbackTimerSid;

	[Name("保底播放完成计时(超时自动播放完成并停止播放)", 0)]
	[GatherPortsCallback]
	public bool enableFallbackTimer;

	private ValueInput<float> m_FallbackTime;

	protected override void RegisterPorts()
	{
		m_StartInput = AddFlowInput("从头播放", OnStartInput);
		m_EndInput = AddFlowInput("跳转最后", OnEndInput);
		m_JumpStartInput = AddFlowInput("跳转最初", OnJumpStartInput);
		m_ReversePlayInput = AddFlowInput("反向播放", OnReversePlayInput);
		m_FlowOutput = AddFlowOutput("Out");
		m_FinishOutput = AddFlowOutput("播放结束");
		m_AnyEventTriggerOutput = AddFlowOutput("任意事件触发");
		m_TimelineName = AddValueInput<string>("Timeline名称").SetDefaultAndSerializedValue("[Playable0]");
		m_StartNormalizedTime = AddValueInput<float>("播放起始时间比例");
		m_PlaySpeedInput = AddValueInput<float>("播放速度").SetDefaultAndSerializedValue(1f);
		m_DirectorUpdateModeInput = AddValueInput<DirectorUpdateMode>("DirectorUpdateMode").SetDefaultAndSerializedValue(DirectorUpdateMode.Manual);
		for (int i = 0; i < m_EventNameList.Count; i++)
		{
			m_EventOutputs.Add(AddFlowOutput($"Event {m_EventNameList.get_Item(i)}"));
		}
		if (enableFallbackTimer)
		{
			m_FallbackTime = AddValueInput<float>("保底播放完成时间");
		}
	}

	protected override void OnStop()
	{
		m_Flow = default;
		RecycleTimelineHandler();
	}

	private void OnStartInput(Flow f)
	{
		if (IsFallbackTimerEnable())
		{
			StopFallbackTimer();
		}
		m_Flow = f;
		float value = m_StartNormalizedTime?.value ?? 0f;
		value = Mathf.Clamp01(value);
		float speed = Mathf.Clamp01(m_PlaySpeedInput?.value ?? 0f);
		DirectorUpdateMode directorUpdateMode = m_DirectorUpdateModeInput?.value ?? DirectorUpdateMode.Manual;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.SetTimeByRatio(value);
			m_CurrentTimelineHandler?.SetSpeed(speed);
			m_CurrentTimelineHandler?.SetDirectorUpdateMode(directorUpdateMode);
			if (IsFallbackTimerEnable())
			{
				m_FallbackTimerSid = AzurWorld.Instance.worldTimer.Once(OnFallbackTimerEnd, m_FallbackTime.value);
			}
			m_CurrentTimelineHandler?.Play();
		}
		m_FlowOutput.Call(f);
	}

	private void OnEndInput(Flow f)
	{
		m_Flow = f;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.Stop();
			m_CurrentTimelineHandler?.SetTimeByRatio(1f);
			m_CurrentTimelineHandler?.SetSpeed(1f);
			m_CurrentTimelineHandler?.RestoreManualMode();
			RecycleTimelineHandler();
		}
		m_FlowOutput.Call(f);
	}

	private void OnJumpStartInput(Flow f)
	{
		m_Flow = f;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.Stop();
			m_CurrentTimelineHandler?.SetTimeByRatio(0f);
			m_CurrentTimelineHandler?.SetSpeed(1f);
			m_CurrentTimelineHandler?.RestoreManualMode();
			RecycleTimelineHandler();
		}
		m_FlowOutput.Call(f);
	}

	private void OnReversePlayInput(Flow f)
	{
		if (IsFallbackTimerEnable())
		{
			StopFallbackTimer();
		}
		m_Flow = f;
		float value = m_StartNormalizedTime?.value ?? 0f;
		value = Mathf.Clamp01(value);
		value = 1f - value;
		float num = Mathf.Clamp01(m_PlaySpeedInput?.value ?? 0f);
		DirectorUpdateMode directorUpdateMode = m_DirectorUpdateModeInput?.value ?? DirectorUpdateMode.Manual;
		if (InitTimelineHandler())
		{
			m_CurrentTimelineHandler?.SetTimeByRatio(value);
			m_CurrentTimelineHandler?.SetSpeed(0f - num);
			m_CurrentTimelineHandler?.SetDirectorUpdateMode(directorUpdateMode);
			if (IsFallbackTimerEnable())
			{
				m_FallbackTimerSid = AzurWorld.Instance.worldTimer.Once(OnFallbackTimerEnd, m_FallbackTime.value);
			}
			m_CurrentTimelineHandler?.Play();
		}
		m_FlowOutput.Call(f);
	}

	private bool InitTimelineHandler()
	{
		WorldEntity worldEntity = null;
		if (selectMode == EObjectSelectMode.Id)
		{
			BBParameter<int> bBParameter = subObjectId;
			if (bBParameter != null && bBParameter.value == -1)
			{
				if (entity != null)
				{
					worldEntity = aliveEntity as WorldEntity;
				}
				goto IL_005b;
			}
		}
		IPlayableObject playableObject = GetPlayableObject();
		if (playableObject != null && playableObject.TryGetWorldEntity(out var entityHandle))
		{
			worldEntity = entityHandle?.GetEntity<WorldEntity>();
		}
		goto IL_005b;
		IL_005b:
		if (worldEntity == null)
		{
			return false;
		}
		if (!worldEntity.worldData.TimelineBehavior)
		{
			worldEntity.AddSystem(ClassManager.Get<WorldTimelineSystem>());
		}
		worldEntity.MarkManualSystemDirty<WorldTimelineSystem>(resetTime: true);
		if (m_CurrentTimelineHandler != null)
		{
			RecycleTimelineHandler();
		}
		m_CurrentTimelineHandler = worldEntity.worldData.TimelineBehavior.GetTimelineHandler(m_TimelineName.value);
		if (m_CurrentTimelineHandler == null)
		{
			MJLog.LogError("{0}未找到{1}的Timeline", entity, m_TimelineName.value);
			return false;
		}
		m_CurrentTimelineHandler.CancleTimelineEvent();
		m_CurrentTimelineHandler.OnTimelineEvent += OnTimelineEventCall;
		m_CurrentTimelineHandler.OnTimelineFinish += OnTimelineFinish;
		return true;
	}

	private void RecycleTimelineHandler()
	{
		if (m_CurrentTimelineHandler != null)
		{
			m_CurrentTimelineHandler.OnTimelineEvent -= OnTimelineEventCall;
			m_CurrentTimelineHandler.OnTimelineFinish -= OnTimelineFinish;
			m_CurrentTimelineHandler = null;
		}
	}

	private void OnTimelineEventCall(string eventName)
	{
		m_AnyEventTriggerOutput.Call(m_Flow);
		int num = m_EventNameList.IndexOf(eventName);
		if (num >= 0)
		{
			m_EventOutputs.get_Item(num).Call(m_Flow);
		}
	}

	private void OnTimelineFinish()
	{
		StopFallbackTimer();
		RecycleTimelineHandler();
		m_FinishOutput.Call(m_Flow);
	}

	private bool IsFallbackTimerEnable()
	{
		if (enableFallbackTimer && m_FallbackTime != null)
		{
			return m_FallbackTime.value > 0f;
		}
		return false;
	}

	private void StopFallbackTimer()
	{
		if (m_FallbackTimerSid != 0)
		{
			AzurWorld.Instance.worldTimer.Stop(m_FallbackTimerSid);
			m_FallbackTimerSid = 0;
		}
	}

	private void OnFallbackTimerEnd(float _)
	{
		StopFallbackTimer();
		if (m_CurrentTimelineHandler != null)
		{
			OnTimelineFinish();
		}
	}
}
