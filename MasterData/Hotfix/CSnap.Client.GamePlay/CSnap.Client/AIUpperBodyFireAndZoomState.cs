using Animancer;
using CSnap.Core;
using CustomGamePlay;
using Entitas;
using UnityEngine;

namespace CSnap.Client;

public class AIUpperBodyFireAndZoomState : IState, IResetable
{
	private HumanoidUpperBodyLayerFSM Fsm;

	private HumanoidFsmParameter Parameter;

	private AnimancerState AimOffsetAdditive;

	private bool bHasBoneLeanController;

	private float m_fadeDuration = 0.25f;

	public AIUpperBodyFireAndZoomState Init(HumanoidUpperBodyLayerFSM _fsm)
	{
		Fsm = _fsm;
		Parameter = _fsm.Parameter;
		return this;
	}

	public void OnEnter(float fadeinTime = 0.25f)
	{
		MonsterEntityActor4Client monsterEntityActor4Client = Parameter.mWorld.GetEntity(Parameter.mEntityId).GetEntityActor<IEntityActor>() as MonsterEntityActor4Client;
		bHasBoneLeanController = monsterEntityActor4Client.FindLogicSocket<MonsterAnimationLogicSocket>().bHasBoneLeanController;
	}

	public void OnUpdate(float deltaTime)
	{
		if (CheckStateTransition())
		{
			return;
		}
		if (Parameter.AimState == EAnimAimState.Aim && Parameter.m_CoverState == ECoverState.NoneCover)
		{
			if (Parameter.AIAnimationData != null && Parameter.AIAnimationData.Aim != null)
			{
				Parameter.UpperBodyLayer.Play(Parameter.AIAnimationData.Aim, m_fadeDuration);
			}
			else
			{
				Parameter.UpperBodyLayer.Play(Parameter.AnimationData.HumanoidIdleAim, Parameter.AnimationData.IdleStateFadeTime.Idle_Aim_InTime);
			}
		}
		if (bHasBoneLeanController)
		{
			return;
		}
		if (Parameter.AIAnimationData != null)
		{
			if (Parameter.AIAnimationData.AimOffset2D.IsValid && (AimOffsetAdditive == null || (AimOffsetAdditive != null && !AimOffsetAdditive.IsPlaying)))
			{
				AimOffsetAdditive = Parameter.UpperBodyLayerAdditive_01.Play(Parameter.AIAnimationData.AimOffset2D, m_fadeDuration);
			}
			MixerState<Vector2> mixerState = (MixerState<Vector2>)AimOffsetAdditive;
			if (mixerState.IsValid)
			{
				float x = NormalizeAngle(Mathf.Abs(Parameter.PlayerControllerRotation.y - Parameter.Owner.transform.rotation.eulerAngles.y));
				Vector2 target = new Vector2(x, -1f * NormalizeAngle(Parameter.PlayerControllerRotation.x));
				target.x = Mathf.Clamp(target.x, -90f, 90f);
				target.y = Mathf.Clamp(target.y, -90f, 90f);
				float num = 60f;
				mixerState.Parameter = Vector2.MoveTowards(mixerState.Parameter, target, num * Time.deltaTime);
			}
		}
		else if (Parameter.AnimationData.HumanoidAimOffset.IsValid)
		{
			AimOffsetAdditive = Parameter.UpperBodyLayerAdditive_01.Play(Parameter.AnimationData.HumanoidAimOffset, m_fadeDuration);
			MixerState<Vector2> mixerState2 = (MixerState<Vector2>)AimOffsetAdditive;
			if (mixerState2.IsValid)
			{
				float x2 = NormalizeAngle(Parameter.PlayerControllerRotation.y - Parameter.Owner.transform.rotation.eulerAngles.y);
				Vector2 target2 = new Vector2(x2, NormalizeAngle(Parameter.PlayerControllerRotation.x) * -1f);
				target2.x = Mathf.Clamp(target2.x, -90f, 90f);
				target2.y = Mathf.Clamp(target2.y, -90f, 90f);
				mixerState2.Parameter = Vector2.MoveTowards(mixerState2.Parameter, target2, Parameter.AnimationData.InterpSpeed.AimOffsetInterpSpeed * Time.deltaTime);
			}
		}
	}

	public void OnExit()
	{
	}

	public bool CheckStateTransition()
	{
		if (Parameter.AimState != EAnimAimState.Aim && !Parameter.bIsFireOrEnterADSState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Transition, 0f);
			return true;
		}
		if (Parameter.bIsReloadState)
		{
			Fsm.TransitionState(EHumanoidUpperBodyLayerState.Reload);
			return true;
		}
		return false;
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
