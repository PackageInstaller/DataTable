using Animancer;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class HumanoidFullBodyLocomotionState : IState, IResetable
{
	private HumanoidFullBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private float _locomotion2DInterpSpeed = 4f;

	private float m_fadeDuration = 0.2f;

	private LinearMixerTransition curLinearMixerTransition;

	private MixerTransition2D curMixerTransition2D;

	public HumanoidFullBodyLocomotionState Init(HumanoidFullBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeInTime)
	{
		Reset();
		if (Parameter.bIsOrientToMove)
		{
			if (Parameter.AIAnimationData != null)
			{
				if (Parameter.CombatState == EAnimCombatState.None)
				{
					if (Parameter.AIAnimationData.PatrolOrientMove1D.IsValid)
					{
						Play(Parameter.AIAnimationData.PatrolOrientMove1D);
					}
				}
				else if (Parameter.AIAnimationData.OrientMove1D.IsValid)
				{
					Play(Parameter.AIAnimationData.OrientMove1D);
				}
			}
			else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
			{
				Play(Parameter.AnimationData.HumanoidUnLockLocomotion);
			}
			else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
			{
				Play(Parameter.AnimationData.HumanoidLockLocomotion);
			}
		}
		else if (Parameter.AIAnimationData != null)
		{
			if (Parameter.bIsSprintState)
			{
				Play(Parameter.AIAnimationData.Run2D);
			}
			else
			{
				Play(Parameter.AIAnimationData.Walk2D);
			}
		}
		else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
		{
			Play(Parameter.AnimationData.HumanoidLockLocomotion);
		}
		else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
		{
			Play(Parameter.AnimationData.HumanoidUnLockLocomotion);
		}
		if (Parameter.GPUAnimPlayer.IsPlay(curLinearMixerTransition))
		{
			Parameter.GPUAnimPlayer.LinearParam = Parameter.PlayerVelocity.magnitude;
		}
		AudioUtil.UpdateWalkingAudio(Fsm.OwnerWorld, Fsm.OwnerEntity);
	}

	private void Play(LinearMixerTransition trans)
	{
		if (curLinearMixerTransition != trans)
		{
			curMixerTransition2D = null;
			curLinearMixerTransition = trans;
			Parameter.GPUAnimPlayer.Play(trans);
		}
	}

	private void Play(MixerTransition2D trans)
	{
		if (curMixerTransition2D != trans)
		{
			curLinearMixerTransition = null;
			curMixerTransition2D = trans;
			Parameter.GPUAnimPlayer.Play(trans);
		}
	}

	public void Reset()
	{
		curMixerTransition2D = null;
		curLinearMixerTransition = null;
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
		Reset();
	}

	public bool CheckTransition()
	{
		if (Parameter.bIsRepelState)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseRepel);
			return true;
		}
		if (Parameter.bIsStun)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseStun);
			return true;
		}
		if (Parameter.bIsFlying)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.Fly, 0f);
			return true;
		}
		if (!Parameter.bShouldMove)
		{
			if (Parameter.LocomotionTarget != ELocomotionTarget.Idle)
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseLocomotionStopState);
			}
			else
			{
				Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseIdle);
			}
			Parameter.bShouldLocomotionStop = true;
			return true;
		}
		if (Fsm.GetIsInFalling())
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseFalling);
			return true;
		}
		if (Parameter.m_CoverState == ECoverState.InCover)
		{
			Fsm.TransitionState(EHumanoidFullBodyLayerState.BaseCoverLocomotion);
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
						Play(Parameter.AIAnimationData.PatrolOrientMove1D);
					}
				}
				else if (Parameter.AIAnimationData.OrientMove1D.IsValid)
				{
					Play(Parameter.AIAnimationData.OrientMove1D);
				}
			}
			else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
			{
				Play(Parameter.AnimationData.HumanoidUnLockLocomotion);
			}
			else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
			{
				Play(Parameter.AnimationData.HumanoidLockLocomotion);
			}
		}
		else if (Parameter.AIAnimationData != null)
		{
			if (Parameter.bIsSprintState)
			{
				Play(Parameter.AIAnimationData.Run2D);
			}
			else
			{
				Play(Parameter.AIAnimationData.Walk2D);
			}
		}
		else if (Parameter.AnimationData.HumanoidLockLocomotion.IsValid)
		{
			Play(Parameter.AnimationData.HumanoidLockLocomotion);
		}
		else if (Parameter.AnimationData.HumanoidUnLockLocomotion.IsValid)
		{
			Play(Parameter.AnimationData.HumanoidUnLockLocomotion);
		}
		if (Parameter.bIsOrientToMove)
		{
			if (!Parameter.bIsSprintState)
			{
				_ = Parameter.bShouldMove;
			}
			if (Parameter.GPUAnimPlayer.IsPlay(curLinearMixerTransition))
			{
				Parameter.GPUAnimPlayer.LinearParam = Parameter.PlayerVelocity.magnitude;
			}
		}
		else
		{
			Vector3 vector = Parameter.Owner.transform.InverseTransformVector(Parameter.PlayerVelocity);
			if (Parameter.GPUAnimPlayer.IsPlay(curMixerTransition2D))
			{
				Vector2 normalized = new Vector2(vector.z, vector.x).normalized;
				Vector2 vector2 = Vector2.MoveTowards(Parameter.GPUAnimPlayer.MixerParam, normalized, _locomotion2DInterpSpeed * deltaTime);
				Parameter.GPUAnimPlayer.MixerParam = new Vector2(vector2.x, vector2.y);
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
}
