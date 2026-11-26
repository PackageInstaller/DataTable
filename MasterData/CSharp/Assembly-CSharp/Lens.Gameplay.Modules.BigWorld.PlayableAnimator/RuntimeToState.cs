using System;
using Gameplay.Utility;
using Lens.Framework;
using Unity.Profiling;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeToState : IClass
{
	public TransitionInterruptionSource interruptionSource;

	public bool skipPoseMatching;

	private Action<RuntimeToState> m_ToEvent;

	private static ProfilerMarker RuntimeToState_Switch = new ProfilerMarker("RuntimeToState_Switch");

	private static int count;

	public string fromName { get; private set; }

	public string destName { get; private set; }

	public float dValue { get; private set; }

	public float offsetTime { get; private set; }

	public float transitionTime { get; private set; }

	public bool isNormalizedTime { get; private set; }

	public RuntimeTransition transition { get; private set; }

	public uint objIndex { get; set; }

	public int version { get; set; }

	public static RuntimeToState New(Action<RuntimeToState> toEvent)
	{
		RuntimeToState runtimeToState = ClassManager.Get<RuntimeToState>();
		runtimeToState.Initialize(toEvent);
		return runtimeToState;
	}

	public static RuntimeToState New(bool isNormalizedTime, TransitionInterruptionSource interruptionSource, string fromName, string destName, float dValue, float offsetTime, float transitionTime, Action<RuntimeToState> toEvent)
	{
		RuntimeToState runtimeToState = ClassManager.Get<RuntimeToState>();
		runtimeToState.Initialize(toEvent);
		runtimeToState.SetValue(isNormalizedTime, interruptionSource, fromName, destName, dValue, offsetTime, transitionTime);
		return runtimeToState;
	}

	private void Initialize(Action<RuntimeToState> toEvent)
	{
		m_ToEvent = toEvent;
	}

	public void SetValue(bool isNormalizedTime, TransitionInterruptionSource interruptionSource, string fromName, string destName, float dValue, float offsetTime, float transitionTime, bool enablePoseMatching = true)
	{
		this.fromName = fromName;
		this.destName = destName;
		this.dValue = dValue;
		this.offsetTime = offsetTime;
		this.transitionTime = transitionTime;
		this.isNormalizedTime = isNormalizedTime;
		this.interruptionSource = interruptionSource;
		transition = null;
		skipPoseMatching = !enablePoseMatching;
	}

	public void SetValue(bool isNormalizedTime, RuntimeTransition transition, string fromState, string destName, float dValue, float transitionTime, bool enablePoseMatching = true)
	{
		fromName = fromState;
		this.destName = destName;
		this.dValue = dValue;
		offsetTime = transition.offset;
		this.transitionTime = transitionTime;
		this.isNormalizedTime = isNormalizedTime;
		interruptionSource = transition.interruptionSource;
		this.transition = transition;
		skipPoseMatching = !enablePoseMatching;
	}

	public void SetToEvent(Action<RuntimeToState> toEvent)
	{
		m_ToEvent = toEvent;
	}

	public bool Switch()
	{
		using (new ProfilerScope(RuntimeToState_Switch))
		{
			if (string.IsNullOrEmpty(destName) || m_ToEvent == null)
			{
				return false;
			}
			m_ToEvent?.Invoke(this);
			ClearValue();
			return true;
		}
	}

	public void ClearValue()
	{
		fromName = null;
		destName = null;
		dValue = 0f;
		offsetTime = 0f;
		transitionTime = 0f;
		isNormalizedTime = false;
		interruptionSource = TransitionInterruptionSource.None;
		transition = null;
		skipPoseMatching = false;
	}

	public void OnReset()
	{
		m_ToEvent = null;
		ClearValue();
	}
}
