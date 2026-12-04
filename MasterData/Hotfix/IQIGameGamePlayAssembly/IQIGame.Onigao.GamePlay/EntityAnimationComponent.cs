using System;
using CfgTable;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class EntityAnimationComponent : TReusableEvtComponent
{
	private bool _bubbleAnimationChanged;

	private int _bubbleActionCid;

	public override uint MaxStore => 100u;

	public AnimatorAgent animator { get; set; }

	public bool isBubbleAnimationActive { get; private set; }

	public void RestoreDefaultAnimation()
	{
		RestoreDefaultAnimation(fromBubble: false);
	}

	private void ClearPendingDefaultReset(int actionCid)
	{
		if (actionCid > 0 && animator?.animator != null)
		{
			animator.animator.ResetTrigger(AnimationConst.Param_Reset);
		}
	}

	public void BeginBubbleAnimation(bool restoreDefault)
	{
		bool bubbleAnimationChanged = _bubbleAnimationChanged;
		isBubbleAnimationActive = true;
		_bubbleAnimationChanged = restoreDefault;
		_bubbleActionCid = 0;
		if (restoreDefault | bubbleAnimationChanged)
		{
			RestoreDefaultAnimation(fromBubble: true);
		}
	}

	public void PlayBubbleAnimation(int actionCid)
	{
		_bubbleAnimationChanged = true;
		_bubbleActionCid = actionCid;
		StartAnimAction(actionCid, 0f, 0f, ignoreStateNotExistErr: false, null, fromBubble: true);
	}

	public void EndBubbleAnimation(bool restoreDefault)
	{
		bool bubbleAnimationChanged = _bubbleAnimationChanged;
		isBubbleAnimationActive = false;
		_bubbleAnimationChanged = false;
		_bubbleActionCid = 0;
		if (restoreDefault & bubbleAnimationChanged)
		{
			RestoreDefaultAnimation();
		}
	}

	public override void OnComponentEvent<T>(TComponentEvent eventType, T arg)
	{
		if (eventType != TComponentEvent.OnEntityObjectLoaded)
		{
			return;
		}
		animator = _entity.GetAnimator();
		if (isBubbleAnimationActive && _bubbleAnimationChanged)
		{
			if (_bubbleActionCid != 0)
			{
				PlayBubbleAnimation(_bubbleActionCid);
			}
			else
			{
				RestoreDefaultAnimation(fromBubble: true);
			}
		}
	}

	public void StartAnimAction(int actionId, float overrideCrossFadeTransitDuration = 0f)
	{
		StartAnimAction(actionId, overrideCrossFadeTransitDuration, 0f, ignoreStateNotExistErr: false);
	}

	public void StartAnimAction(int actionId, float overrideCrossFadeTransitDuration, float normalizedTimeOffset, bool ignoreStateNotExistErr)
	{
		StartAnimAction(actionId, overrideCrossFadeTransitDuration, normalizedTimeOffset, ignoreStateNotExistErr, null);
	}

	public void RestoreAnimAction(int actionId, float elapsedTime)
	{
		StartAnimAction(actionId, 0f, 0f, ignoreStateNotExistErr: false, Mathf.Max(0f, elapsedTime));
	}

	private void StartAnimAction(int actionId, float overrideCrossFadeTransitDuration, float normalizedTimeOffset, bool ignoreStateNotExistErr, float? fixedTime, bool fromBubble = false)
	{
		if (actionId < 0)
		{
			return;
		}
		if (!fromBubble)
		{
			_bubbleAnimationChanged = false;
			_bubbleActionCid = 0;
		}
		if (animator == null)
		{
			return;
		}
		if (actionId == 0)
		{
			ResetAnim();
			return;
		}
		CfgEntityAnimAction cfgEntityAnimAction = TableCenter.entityAnimAction.Get(actionId);
		if (cfgEntityAnimAction == null)
		{
			LogGame.LogException(new Exception($"not find entityAnimAction {actionId}"));
			return;
		}
		int num = Animator.StringToHash(cfgEntityAnimAction.ActionName);
		ClearPendingDefaultReset(actionId);
		switch (cfgEntityAnimAction.ActionType)
		{
		case AniActionType.eClip:
		{
			float num2 = cfgEntityAnimAction.TransitionDuration.MillisecToSec();
			if (overrideCrossFadeTransitDuration != -1f)
			{
				num2 = overrideCrossFadeTransitDuration;
			}
			if (fixedTime.HasValue)
			{
				animator.PlayInFixedTime(num, cfgEntityAnimAction.Layer, fixedTime.Value);
			}
			else if (num2 > 0f || normalizedTimeOffset > 0f)
			{
				animator.CrossFade(num, num2, cfgEntityAnimAction.Layer, normalizedTimeOffset);
			}
			else
			{
				animator.Play(num, cfgEntityAnimAction.Layer);
			}
			break;
		}
		case AniActionType.eTrigger:
			animator.SetTrigger(num);
			break;
		case AniActionType.eBool:
			animator.SetBool(num, cfgEntityAnimAction.ActionValue != 0);
			break;
		case AniActionType.eFloat:
			animator.SetFloat(num, (float)cfgEntityAnimAction.ActionValue / 1000f);
			break;
		case AniActionType.eInt:
			animator.SetFloat(num, cfgEntityAnimAction.ActionValue);
			break;
		}
	}

	public void StopAnimAction(int actionId)
	{
		if (animator == null)
		{
			return;
		}
		CfgEntityAnimAction cfgEntityAnimAction = TableCenter.entityAnimAction.Get(actionId);
		if (cfgEntityAnimAction != null)
		{
			int id = Animator.StringToHash(cfgEntityAnimAction.ActionName);
			switch (cfgEntityAnimAction.ActionType)
			{
			case AniActionType.eBool:
				animator.SetBool(id, cfgEntityAnimAction.EndValue != 0);
				break;
			case AniActionType.eFloat:
				animator.SetFloat(id, (float)cfgEntityAnimAction.EndValue / 1000f);
				break;
			case AniActionType.eInt:
				animator.SetFloat(id, cfgEntityAnimAction.EndValue);
				break;
			}
		}
	}

	public void PlayBorn()
	{
		if (animator != null)
		{
			if (animator.HasState(0, AnimationConst.Name_Born))
			{
				animator.SetTrigger(AnimationConst.Param_Born);
			}
			else
			{
				animator.SetTrigger(AnimationConst.Param_Reset);
			}
		}
	}

	public bool PlayDie()
	{
		if (animator == null)
		{
			return false;
		}
		if (!animator.HasState(0, AnimationConst.Name_Die))
		{
			return false;
		}
		animator.SetTrigger(AnimationConst.Param_Die);
		return true;
	}

	public void SetMoveSpeed(float speed)
	{
		if (animator != null)
		{
			animator.SetFloat(AnimationConst.Param_Speed, speed);
		}
	}

	public void SetJoyStickPower(float power)
	{
		if (animator != null)
		{
			animator.SetFloat(AnimationConst.Param_JoyStickPower, power);
		}
	}

	public float GetMoveSpeed()
	{
		if (animator == null)
		{
			return 0f;
		}
		return animator.GetFloat(AnimationConst.Param_Speed);
	}

	public void PlayTurnLeft()
	{
		if (animator != null && animator.HasState(0, AnimationConst.Name_State_TurnLeft))
		{
			animator.CrossFade(AnimationConst.Name_State_TurnLeft, 0.1f);
		}
	}

	public void PlayTurnRight()
	{
		if (animator != null && animator.HasState(0, AnimationConst.Name_State_TurnRight))
		{
			animator.CrossFade(AnimationConst.Name_State_TurnRight, 0.1f);
		}
	}

	public void PlayBrake()
	{
		if (animator != null && animator.HasState(0, AnimationConst.Name_Brake))
		{
			animator.CrossFade(AnimationConst.Name_Brake, 0.1f);
		}
	}

	public void PlaySnail()
	{
		if (animator != null && animator.HasState(0, AnimationConst.Name_Walk))
		{
			animator.CrossFade(AnimationConst.Name_Walk, 0.1f);
		}
	}

	public void TriggerDie()
	{
		if (animator != null)
		{
			animator.SetTrigger(AnimationConst.Param_Die);
		}
	}

	public void SetStartMove(bool value)
	{
		if (animator != null)
		{
			animator.SetBool(AnimationConst.Param_StartMove, value);
		}
	}

	public void ResetAnim()
	{
		if (animator != null)
		{
			animator.SetTrigger(AnimationConst.Param_Reset);
		}
	}

	public async UniTaskVoid ResetAnimDelay(float delaySec)
	{
		if (animator != null && await animator.DelayForAnim(delaySec))
		{
			animator.SetTrigger(AnimationConst.Param_Reset);
		}
	}

	private void RestoreDefaultAnimation(bool fromBubble)
	{
		StartAnimAction(_entity.ResolveDefaultAnimActionCid(), 0f, 0f, ignoreStateNotExistErr: false, null, fromBubble);
	}

	public async UniTaskVoid RestoreDefaultAnimationDelay(float delaySec)
	{
		AnimatorAgent currentAnimator = animator;
		if (currentAnimator != null && await currentAnimator.DelayForAnim(delaySec) && animator == currentAnimator)
		{
			RestoreDefaultAnimation();
		}
	}

	public override void OnPoolReset()
	{
		animator = null;
		isBubbleAnimationActive = false;
		_bubbleAnimationChanged = false;
		_bubbleActionCid = 0;
	}
}
