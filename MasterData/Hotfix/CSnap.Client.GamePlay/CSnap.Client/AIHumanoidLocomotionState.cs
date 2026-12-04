using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AIHumanoidLocomotionState : IState, IResetable
{
	private HumanoidBaseLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState LocomotionState;

	private AnimancerState AimOffsetAdditive;

	private float _locomotion2DInterpSpeed = 4f;

	private float m_fadeDuration = 0.2f;

	public AIHumanoidLocomotionState Init(HumanoidBaseLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		LocomotionState = null;
		AimOffsetAdditive = null;
		if (Parameter.bIsOrientToMove)
		{
			if (Parameter.AIAnimationData != null)
			{
				if (Parameter.CombatState == EAnimCombatState.None)
				{
					if (Parameter.AIAnimationData.PatrolOrientMove1D.IsValid)
					{
						LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.PatrolOrientMove1D, m_fadeDuration);
					}
				}
				else if (Parameter.AIAnimationData.OrientMove1D.IsValid)
				{
					LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.OrientMove1D, m_fadeDuration);
				}
			}
			else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidUnLockLocomotion, m_fadeDuration);
			}
			else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidLockLocomotion, m_fadeDuration);
			}
		}
		else if (Parameter.AIAnimationData != null)
		{
			if (Parameter.bIsSprintState)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.Run2D, m_fadeDuration);
			}
			else
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.Walk2D, m_fadeDuration);
			}
		}
		else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
		{
			LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidLockLocomotion, m_fadeDuration);
		}
		else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
		{
			LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidUnLockLocomotion, m_fadeDuration);
		}
		AudioUtil.UpdateWalkingAudio(Fsm.OwnerWorld, Fsm.OwnerEntity);
	}

	public void OnUpdate(float deltaTime)
	{
		if (!CheckTransition())
		{
			UpdateBaseLayer(deltaTime);
		}
	}

	public void OnExit()
	{
	}

	public bool CheckTransition()
	{
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseStun);
			return true;
		}
		if (Parameter.bIsFlying)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.Fly, 0f);
			return true;
		}
		if (!Parameter.bShouldMove)
		{
			if (Parameter.LocomotionTarget != ELocomotionTarget.Idle)
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseLocomotionStopState);
			}
			else
			{
				Fsm.TransitionState(EHumanoidBaseLayerState.BaseIdle);
			}
			Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (Parameter.bIsFallingState)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseFalling);
			return true;
		}
		if (Parameter.m_CoverState == ECoverState.InCover)
		{
			Fsm.TransitionState(EHumanoidBaseLayerState.BaseCoverLocomotion);
			return true;
		}
		return false;
	}

	public void UpdateBaseLayer(float deltaTime)
	{
		if (Parameter.bIsOrientToMove)
		{
			if (Parameter.AIAnimationData != null)
			{
				if (Parameter.CombatState == EAnimCombatState.None)
				{
					if (Parameter.AIAnimationData.PatrolOrientMove1D.IsValid)
					{
						LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.PatrolOrientMove1D, m_fadeDuration);
					}
				}
				else if (Parameter.AIAnimationData.OrientMove1D.IsValid)
				{
					LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.OrientMove1D, m_fadeDuration);
				}
			}
			else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidUnLockLocomotion, m_fadeDuration);
			}
			else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidLockLocomotion, m_fadeDuration);
			}
		}
		else if (Parameter.AIAnimationData != null)
		{
			if (Parameter.bIsSprintState && Parameter.AIAnimationData.Run2D.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.Run2D, m_fadeDuration);
			}
			else if (Parameter.AIAnimationData.Walk2D.IsValid)
			{
				LocomotionState = Parameter.BaseLayer.Play(Parameter.AIAnimationData.Walk2D, m_fadeDuration);
			}
		}
		else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
		{
			LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidLockLocomotion, m_fadeDuration);
		}
		else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
		{
			LocomotionState = Parameter.BaseLayer.Play(Parameter.AnimationData.HumanoidUnLockLocomotion, m_fadeDuration);
		}
		if (Parameter.bIsOrientToMove)
		{
			if (LocomotionState is MixerState<float> mixerState)
			{
				float num = Parameter.PlayerVelocity.magnitude;
				Vector3 pawnScale = Parameter.AnimDataInterface.GetPawnScale();
				if (pawnScale.z > 0f)
				{
					num /= pawnScale.z;
				}
				mixerState.Parameter = num;
			}
		}
		else
		{
			Vector3 vector = Parameter.Owner.transform.InverseTransformVector(Parameter.PlayerVelocity);
			if (LocomotionState != null && LocomotionState is MixerState<Vector2> mixerState2)
			{
				Vector2 normalized = new Vector2(vector.z, vector.x).normalized;
				Vector2 vector2 = Vector2.MoveTowards(mixerState2.Parameter, normalized, _locomotion2DInterpSpeed * deltaTime);
				mixerState2.Parameter = new Vector2(vector2.x, vector2.y);
			}
		}
	}

	public float NormalizeAngle(float Angle)
	{
		float num = Angle - 180f;
		if (num > 0f)
		{
			return num - 180f;
		}
		if (Angle == 0f)
		{
			return 0f;
		}
		return num + 180f;
	}

	public void Reset()
	{
	}
}
