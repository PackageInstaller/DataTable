using Gameplay.Utility;
using Lens.Framework;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;

namespace Lens.Gameplay.Modules.BigWorld.PlayableAnimator;

public class RuntimeMontageMixer : IClass, IPlayableTransmit
{
	internal RuntimeStatePlayable m_oldestState;

	internal RuntimeStatePlayable m_prevState;

	internal RuntimeStatePlayable m_currState;

	private bool m_isReconnect;

	private float m_blendTime;

	private float m_blendTick;

	internal RuntimeToMontageState m_stateNext;

	private PlayableDataCenter m_blackBoard;

	public AnimationMixerPlayable m_montageMixerPlayable;

	public bool running
	{
		get
		{
			if (m_currState != null)
			{
				return m_currState.isRunning;
			}
			return false;
		}
	}

	public bool playableRunning
	{
		get
		{
			if (m_currState != null)
			{
				return m_currState.isPlayableRunning;
			}
			return false;
		}
	}

	public uint objIndex { get; set; }

	public int version { get; set; }

	public float weight { get; set; }

	public static RuntimeMontageMixer New(PlayableDataCenter blackBoard)
	{
		RuntimeMontageMixer runtimeMontageMixer = ClassManager.Get<RuntimeMontageMixer>();
		runtimeMontageMixer.Initialize(blackBoard);
		return runtimeMontageMixer;
	}

	public void Initialize(PlayableDataCenter blackBoard)
	{
		m_blackBoard = blackBoard;
		m_stateNext = RuntimeToMontageState.New(SwitchState);
		m_blackBoard.AddListener(PlayableEventType.MontageInternalPreExit, this);
		m_blackBoard.AddListener(PlayableEventType.MontageInternalExit, this);
	}

	public void OnUpdate(float deltaTime)
	{
		if (m_stateNext.Switch())
		{
			BlendState(deltaTime, 0f, deltaTime);
		}
		else
		{
			BlendState(deltaTime, deltaTime, deltaTime);
		}
	}

	public void OnReset()
	{
		if (m_oldestState != null)
		{
			ClassManager.Free(m_oldestState);
			m_oldestState = null;
		}
		if (m_prevState != null)
		{
			ClassManager.Free(m_prevState);
			m_prevState = null;
		}
		if (m_currState != null)
		{
			ClassManager.Free(m_currState);
			m_currState = null;
		}
		if (m_stateNext != null)
		{
			ClassManager.Free(m_stateNext);
			m_stateNext = null;
		}
		m_isReconnect = false;
		m_blendTime = 0f;
		m_blendTick = 0f;
	}

	public void UpdatePlayable(PlayableGraph graph)
	{
		if (m_isReconnect)
		{
			m_montageMixerPlayable.DisconnectInput(0);
			m_montageMixerPlayable.DisconnectInput(1);
			if (m_currState != null)
			{
				if (m_currState.isRunning)
				{
					if (m_currState.playableStatus == PlayableStatus.Create)
					{
						Playable sourcePlayable = m_currState.RebuildPlayable(graph);
						m_montageMixerPlayable.ConnectInput(1, sourcePlayable, 0, m_currState.weight);
						m_currState.UpdatePlayable();
					}
					else if (m_currState.playableStatus == PlayableStatus.Running)
					{
						Playable playable = m_currState.GetPlayable();
						m_montageMixerPlayable.ConnectInput(1, playable, 0, m_currState.weight);
						m_currState.UpdatePlayable();
					}
				}
				else
				{
					m_blendTick = 0f;
					m_currState = null;
				}
			}
			if (m_prevState != null)
			{
				if (m_prevState.isRunning)
				{
					if (m_prevState.playableStatus == PlayableStatus.Create)
					{
						Playable sourcePlayable2 = m_prevState.RebuildPlayable(graph);
						m_montageMixerPlayable.ConnectInput(0, sourcePlayable2, 0, m_prevState.weight);
						m_prevState.UpdatePlayable();
					}
					else if (m_prevState.playableStatus == PlayableStatus.Running || m_prevState.playableStatus == PlayableStatus.UpdateData)
					{
						Playable playable2 = m_prevState.GetPlayable();
						m_montageMixerPlayable.ConnectInput(0, playable2, 0, m_prevState.weight);
						m_prevState.UpdatePlayable();
					}
				}
				else
				{
					m_prevState = null;
				}
			}
			m_isReconnect = false;
			return;
		}
		if (m_currState != null)
		{
			if (m_currState.playableStatus == PlayableStatus.Running)
			{
				m_montageMixerPlayable.SetInputWeight(1, m_currState.weight);
				m_currState.UpdatePlayable();
			}
			else if (m_currState.playableStatus == PlayableStatus.NeedDestroy)
			{
				m_montageMixerPlayable.DisconnectInput(1);
				m_currState.DisconnectAllPlayable();
				m_currState.DestroyAllPlayable();
			}
			else if (m_currState.playableStatus == PlayableStatus.Destroyed)
			{
				ClassManager.Free(m_currState);
				m_currState = null;
			}
			else if (m_currState.playableStatus == PlayableStatus.UpdateData)
			{
				m_montageMixerPlayable.DisconnectInput(1);
				Playable sourcePlayable3 = m_currState.RebuildPlayable(graph);
				m_montageMixerPlayable.ConnectInput(1, sourcePlayable3, 0, m_currState.weight);
				m_currState.UpdatePlayable();
			}
		}
		if (m_prevState != null)
		{
			if (m_prevState.playableStatus == PlayableStatus.Running)
			{
				m_montageMixerPlayable.SetInputWeight(0, m_prevState.weight);
				m_prevState.UpdatePlayable();
			}
			else if (m_prevState.playableStatus == PlayableStatus.NeedDestroy)
			{
				m_montageMixerPlayable.DisconnectInput(0);
				m_prevState.DisconnectAllPlayable();
				m_prevState.DestroyAllPlayable();
			}
			else if (m_prevState.playableStatus == PlayableStatus.Destroyed)
			{
				ClassManager.Free(m_prevState);
				m_prevState = null;
			}
			else if (m_prevState.playableStatus == PlayableStatus.UpdateData)
			{
				m_montageMixerPlayable.DisconnectInput(1);
				Playable sourcePlayable4 = m_prevState.RebuildPlayable(graph);
				m_montageMixerPlayable.ConnectInput(0, sourcePlayable4, 0, m_prevState.weight);
				m_prevState.UpdatePlayable();
			}
		}
	}

	public void Play(RuntimeMontage runtimeMontage, float enterNormalOffsetTime = 0f, bool autoExit = false, float exitNormalTime = 0.75f, float exitDuration = 0.25f)
	{
		if (m_stateNext.hasValue)
		{
			ClassManager.Free(m_stateNext.runtimeMontageHandler.classObj);
			m_stateNext.ClearValue();
		}
		m_stateNext.SetValue(isNormalizedTime: true, runtimeMontage, 0f, enterNormalOffsetTime, 0f, autoExit, exitNormalTime, exitDuration);
		if (m_stateNext.Switch())
		{
			MontageInternalEnterEventArgs e = ClassManager.Get<MontageInternalEnterEventArgs>();
			e.montage = runtimeMontage;
			e.enterDuration = 0f;
			m_blackBoard.Transmit(PlayableEventType.MontageInternalEnter, e);
			ClassManager.Free(e);
		}
	}

	public void CrossFade(RuntimeMontage runtimeMontage, float enterNormalOffsetTime = 0f, float enterDuration = 0.25f, bool autoExit = false, float exitNormalTime = 0.75f, float exitDuration = 0.25f)
	{
		if (m_stateNext.hasValue)
		{
			ClassManager.Free(m_stateNext.runtimeMontageHandler.classObj);
			m_stateNext.ClearValue();
		}
		m_stateNext.SetValue(isNormalizedTime: true, runtimeMontage, 0f, enterNormalOffsetTime, enterDuration, autoExit, exitNormalTime, exitDuration);
		if (m_stateNext.Switch())
		{
			MontageInternalEnterEventArgs e = ClassManager.Get<MontageInternalEnterEventArgs>();
			e.montage = runtimeMontage;
			e.enterDuration = enterDuration;
			m_blackBoard.Transmit(PlayableEventType.MontageInternalEnter, e);
			ClassManager.Free(e);
		}
	}

	private bool SwitchState(RuntimeToMontageState toState)
	{
		if (!toState.runtimeMontageHandler.IsValid())
		{
			return false;
		}
		using (new ProfilerScopeName("layer.SwitchState.Montage"))
		{
			if (m_blendTick > 0f)
			{
				return false;
			}
			if (toState.isNormalizedTime)
			{
				return SwitchStateInNormalizedTime(toState.runtimeMontageHandler, toState.dValue, toState.offsetTime, toState.transitionTime, toState.autoExit, toState.exitTime, toState.exitDuration);
			}
			return SwitchStateInFixedTime(toState.runtimeMontageHandler, toState.dValue, toState.offsetTime, toState.transitionTime, toState.autoExit, toState.exitTime, toState.exitDuration);
		}
	}

	private bool SwitchStateInNormalizedTime(ClassHandler<RuntimeMontage> runtimeMontageHandler, float dValue, float normalizedOffsetTime, float transitionTime, bool autoExit, float normalizedExitTime, float exitDuration)
	{
		if (!runtimeMontageHandler.IsValid())
		{
			return false;
		}
		return SwitchStateInFixedTime(runtimeMontageHandler, dValue, normalizedOffsetTime * runtimeMontageHandler.classObj.length, transitionTime, autoExit, normalizedExitTime * runtimeMontageHandler.classObj.length, exitDuration);
	}

	private bool SwitchStateInFixedTime(ClassHandler<RuntimeMontage> runtimeMontageHandler, float dValue, float fixedOffsetTime, float fixedTransitionTime, bool autoExit, float exitTime, float exitDuration)
	{
		if (!runtimeMontageHandler.IsValid())
		{
			return false;
		}
		if (float.IsNaN(fixedOffsetTime) || float.IsNegativeInfinity(fixedOffsetTime))
		{
			fixedOffsetTime = 0f;
		}
		runtimeMontageHandler.classObj.autoExit = autoExit;
		runtimeMontageHandler.classObj.exitTime = exitTime;
		runtimeMontageHandler.classObj.exitDuration = exitDuration;
		m_blendTime = (m_blendTick = fixedTransitionTime);
		m_oldestState = m_prevState;
		m_prevState?.OnExit(0f);
		m_prevState = m_currState;
		m_prevState?.OnExit(fixedTransitionTime - dValue);
		m_currState = runtimeMontageHandler.classObj;
		m_currState?.OnEnter(fixedOffsetTime);
		m_prevState = ((m_prevState == m_currState) ? m_oldestState : m_prevState);
		m_isReconnect = true;
		BlendState(dValue, dValue, 0f);
		return true;
	}

	private void BlendState(float deltaTime, float currDelta, float prevDelta)
	{
		float num = 0f;
		float num2 = 1f;
		if (m_blendTick > 0f)
		{
			m_blendTick = Mathf.Max(m_blendTick - deltaTime, 0f);
			num = Mathf.Clamp01(m_blendTick / m_blendTime);
			num2 = 1f - num;
		}
		m_prevState?.SetWeight(num);
		m_currState?.SetWeight(num2);
		RuntimeStatePlayable currState = m_currState;
		int num3 = currState?.version ?? 0;
		using (new ProfilerScopeName("layer.BlendState.PreOnUpdate"))
		{
			m_prevState?.OnUpdate(prevDelta, num);
		}
		int num4 = currState?.version ?? 0;
		if (currState != m_currState || num3 != num4)
		{
			return;
		}
		using (new ProfilerScopeName("layer.BlendState.CurrOnUpdate"))
		{
			m_currState?.OnUpdate(currDelta, num2);
		}
	}

	internal AnimationMixerPlayable RebuildPlayable(PlayableGraph graph)
	{
		m_montageMixerPlayable = AnimationMixerPlayable.Create(graph, 2);
		if (m_prevState != null && m_prevState.isRunning)
		{
			m_montageMixerPlayable.ConnectInput(1, m_prevState.RebuildPlayable(graph), 0);
		}
		if (m_currState != null && m_currState.isRunning)
		{
			m_montageMixerPlayable.ConnectInput(0, m_currState.RebuildPlayable(graph), 0);
		}
		return m_montageMixerPlayable;
	}

	internal void DisconnectAllPlayable()
	{
		m_montageMixerPlayable.DisconnectInput(0);
		m_montageMixerPlayable.DisconnectInput(1);
	}

	internal void DestroyAllPlayable()
	{
		m_montageMixerPlayable.Destroy();
		foreach (RuntimeMontage item in m_blackBoard.allRuntimeMotage)
		{
			item.DestroyAllPlayable();
		}
	}

	internal void OnReborn()
	{
	}

	public Vector3 GetCurrentDeltaPosition(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaPosition(deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaPosition(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaPosition(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetDeltaPosition(float time, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetDeltaPosition(time, deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaVelocity(deltaTime, needIdentity);
		}
		return zero;
	}

	public Vector3 GetCurrentDeltaVelocity(float offsetTime, float deltaTime, bool needIdentity)
	{
		Vector3 zero = Vector3.zero;
		if (m_currState != null && m_currState.isRunning)
		{
			zero += m_currState.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		if (m_prevState != null && m_prevState.isRunning)
		{
			zero += m_prevState.GetCurrentDeltaVelocity(offsetTime, deltaTime, needIdentity);
		}
		return zero;
	}

	public Quaternion GetCurrentDeltaRotation(float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (m_currState != null && m_currState.isRunning)
		{
			identity *= m_currState.GetCurrentDeltaRotation(deltaTime);
		}
		if (m_prevState != null && m_currState.isRunning)
		{
			identity *= m_prevState.GetCurrentDeltaRotation(deltaTime);
		}
		return identity;
	}

	public Quaternion GetCurrentDeltaRotation(float offsetTime, float deltaTime)
	{
		Quaternion identity = Quaternion.identity;
		if (m_currState != null && m_currState.isRunning)
		{
			identity *= m_currState.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		if (m_prevState != null && m_currState.isRunning)
		{
			identity *= m_prevState.GetCurrentDeltaRotation(offsetTime, deltaTime);
		}
		return identity;
	}

	public float GetRootMotionAverageSpeed(bool ignoreWeight)
	{
		float num = 0f;
		if (ignoreWeight)
		{
			if (m_currState != null && m_currState.isRunning && m_currState.weight >= 0.5f)
			{
				num = m_currState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: true);
			}
			if (m_prevState != null && m_prevState.isRunning && m_prevState.weight > 0.5f)
			{
				num = m_prevState.GetRootMotionAverageSpeed(ignoreWeight: true, ignoreAniSpeed: true);
			}
		}
		else
		{
			if (m_currState != null && m_currState.isRunning)
			{
				num += m_currState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: true);
			}
			if (m_prevState != null && m_prevState.isRunning)
			{
				num += m_prevState.GetRootMotionAverageSpeed(ignoreWeight: false, ignoreAniSpeed: true);
			}
		}
		return num;
	}

	void IPlayableTransmit.OnTransmit(PlayableEventType eventType, PlayableEventArgs args)
	{
		switch (eventType)
		{
		case PlayableEventType.MontageInternalPreExit:
		{
			MontageInternalPreExitEventArgs e = args as MontageInternalPreExitEventArgs;
			e.montage.OnExit(e.exitDuration);
			break;
		}
		case PlayableEventType.MontageInternalExit:
			m_isReconnect = true;
			break;
		}
	}
}
