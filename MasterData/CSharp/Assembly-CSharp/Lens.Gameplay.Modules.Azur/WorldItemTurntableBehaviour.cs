using Azur.Gameplay.Core.Event;
using Azur.Gameplay.GameEvent;
using UnityEngine;

namespace Lens.Gameplay.Modules.Azur;

public class WorldItemTurntableBehaviour : WorldItemBehaviourBaseV2WithShadowForceUpdate<WorldItemTurntableState>
{
	private Quaternion m_TargetRotation;

	private bool m_HasTargetRotation;

	private ulong m_ResolvedWorldUnitId;

	protected override void OnPlay(WorldItemTurntableState state)
	{
		PrepareRotationRuntime(state);
		TryEnableEngineShadowForceUpdate();
	}

	protected override void OnStop(string performName)
	{
		StopInternal();
	}

	public override void StopAll()
	{
		StopInternal();
	}

	public override void Pause()
	{
		m_IsPlaying = false;
		TryDisableEngineShadowForceUpdate();
	}

	public override void Resume()
	{
		if (!string.IsNullOrEmpty(m_CurrentPerformName))
		{
			m_IsPlaying = true;
			TryEnableEngineShadowForceUpdate();
		}
	}

	public override void SetNormalizedTime(string performName, float normalizedTime)
	{
		if (!TryGetPerform(performName, out var perform))
		{
			return;
		}
		m_CurrentPerformName = perform.performanceName;
		PrepareRotationRuntime(perform);
		float num = Mathf.Clamp01(normalizedTime);
		switch (perform.rotateType)
		{
		case EWorldItemRotationType.FixedTime:
		{
			float num2 = m_Duration * num;
			ApplyRotate(perform.rotateAxis, perform.speed * num2, perform.useLocalSpace);
			m_PassTime = num2;
			break;
		}
		case EWorldItemRotationType.RelativeAngle:
		case EWorldItemRotationType.AbsoluteAngle:
			if (m_HasTargetRotation)
			{
				Quaternion quaternion = (perform.useLocalSpace ? transform.localRotation : transform.rotation);
				Quaternion quaternion2 = Quaternion.RotateTowards(maxDegreesDelta: Quaternion.Angle(quaternion, m_TargetRotation) * num, from: quaternion, to: m_TargetRotation);
				if (perform.useLocalSpace)
				{
					transform.localRotation = quaternion2;
				}
				else
				{
					transform.rotation = quaternion2;
				}
			}
			break;
		}
		m_IsPlaying = false;
		TryDisableEngineShadowForceUpdate();
	}

	protected override void OnTick(float deltaTime)
	{
		if (TryGetPerform(m_CurrentPerformName, out var perform))
		{
			switch (perform.rotateType)
			{
			case EWorldItemRotationType.Infinite:
				ApplyRotate(perform.rotateAxis, perform.speed * deltaTime, perform.useLocalSpace);
				break;
			case EWorldItemRotationType.FixedTime:
				TickFixedTime(deltaTime, perform);
				break;
			case EWorldItemRotationType.RelativeAngle:
			case EWorldItemRotationType.AbsoluteAngle:
				TickAngleRotation(deltaTime, perform);
				break;
			}
		}
	}

	private void StopInternal()
	{
		m_IsPlaying = false;
		m_CurrentPerformName = string.Empty;
		m_PassTime = 0f;
		m_EndTime = 0f;
		m_HasTargetRotation = false;
		TryDisableEngineShadowForceUpdate();
	}

	private void PrepareRotationRuntime(WorldItemTurntableState state)
	{
		m_PassTime = 0f;
		m_EndTime = 0f;
		m_Duration = 0f;
		m_HasTargetRotation = false;
		switch (state.rotateType)
		{
		case EWorldItemRotationType.AbsoluteAngle:
			m_TargetRotation = Quaternion.Euler(state.rotateAngle * state.rotateAxis);
			m_HasTargetRotation = true;
			break;
		case EWorldItemRotationType.RelativeAngle:
		{
			Quaternion quaternion = (state.useLocalSpace ? transform.localRotation : transform.rotation);
			m_TargetRotation = quaternion * Quaternion.Euler(state.rotateAngle * state.rotateAxis);
			m_HasTargetRotation = true;
			break;
		}
		case EWorldItemRotationType.FixedTime:
			m_EndTime = Mathf.Max(0f, state.rotateTime);
			m_Duration = m_EndTime;
			break;
		case EWorldItemRotationType.Infinite:
			break;
		}
	}

	private void TickFixedTime(float deltaTime, WorldItemTurntableState state)
	{
		float passTime = m_PassTime;
		m_PassTime += deltaTime;
		if (passTime < state.rotateTime)
		{
			float num = ((m_PassTime >= state.rotateTime) ? (state.rotateTime - passTime) : deltaTime);
			ApplyRotate(state.rotateAxis, state.speed * num, state.useLocalSpace);
		}
		if (m_PassTime >= state.rotateTime)
		{
			m_IsPlaying = false;
			EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EWorldItemTurntableTickStop);
			TryDisableEngineShadowForceUpdate();
		}
	}

	private void TickAngleRotation(float deltaTime, WorldItemTurntableState state)
	{
		if (m_HasTargetRotation)
		{
			Quaternion quaternion = Quaternion.RotateTowards(state.useLocalSpace ? transform.localRotation : transform.rotation, m_TargetRotation, Mathf.Abs(state.speed) * deltaTime);
			if (state.useLocalSpace)
			{
				transform.localRotation = quaternion;
			}
			else
			{
				transform.rotation = quaternion;
			}
			if (Quaternion.Angle(quaternion, m_TargetRotation) < 0.01f)
			{
				m_IsPlaying = false;
				EventAdapter<EWorldEvent>.instance.Dispatch(EWorldEvent.EWorldItemTurntableTickStop);
				TryDisableEngineShadowForceUpdate();
			}
		}
	}

	private void ApplyRotate(Vector3 axis, float angleDelta, bool useLocalSpace)
	{
		if (useLocalSpace)
		{
			transform.Rotate(axis, angleDelta, Space.Self);
		}
		else
		{
			transform.Rotate(axis, angleDelta, Space.World);
		}
	}

	protected override void ResetRuntime()
	{
		base.ResetRuntime();
		m_HasTargetRotation = false;
	}
}
