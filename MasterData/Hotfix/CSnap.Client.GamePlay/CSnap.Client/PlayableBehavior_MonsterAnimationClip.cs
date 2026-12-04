using Animancer;
using CSnap.Core;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace CSnap.Client;

public class PlayableBehavior_MonsterAnimationClip : PlayableBehaviorBase
{
	public int monsterInstanceId;

	public string eventName = string.Empty;

	public bool StopWhenFinish;

	public AnimationClip AnimationClip;

	private AnimancerState _curState;

	protected override void OnTrigger()
	{
		base.OnTrigger();
		_ = AnimationClip == null;
		MotionTransition motionTransition = new MotionTransition();
		motionTransition.Clip = AnimationClip;
		motionTransition.FadeDuration = 0.1f;
		motionTransition.Speed = 1f;
		Entity entity = TryGetMonsterEntity(monsterInstanceId, eventName);
		if (entity != null)
		{
			_curState = entity.GetEntityActor<MonsterEntityActor4Client>().FindLogicSocket<MonsterAnimationLogicSocket>().PlayMontage(motionTransition, null, forceRestart: true, EAIMontageType.FullBody, isLoop: true, motionTransition.Length);
		}
	}

	protected override void OnFinish()
	{
		base.OnFinish();
		if (StopWhenFinish && _curState != null && !_curState.IsStopped)
		{
			_curState.Layer.StartFade(0f);
		}
		_curState = null;
	}
}
