using System;
using Animancer;
using CSnap.Client;
using CSnap.Core;
using Entitas;
using FluxEnum;
using UnityEngine;

namespace Flux;

[Serializable]
public class XCAnimEvent : XCEvent
{
	private bool IsPrint;

	private AnimationClip _clip;

	public EAIMontageType PlayType;

	public float blenderLength;

	public float startOffset;

	public float speed = 1f;

	public bool StopWhenFinish;

	private AnimancerComponent _animancerComp;

	private AnimancerState _curState;

	private float _cacheSpeed = 1f;

	public AnimationClip Clip
	{
		get
		{
			if (_clip == null)
			{
				if (!eName.StartsWith("Assets"))
				{
					eName = "Assets/GameRes/GameResMobile/Battle/FluxSkill/Anim/" + eName + ".anim";
				}
				_clip = AssetFacade4Battle.LoadAsset<AnimationClip>(eName);
			}
			return _clip;
		}
	}

	public int clipHash => Animator.StringToHash(eName);

	public AnimancerComponent AnimancerComp
	{
		get
		{
			if (_animancerComp == null && (bool)OwnerTF)
			{
				_animancerComp = OwnerTF.GetComponentInChildren<AnimancerComponent>();
			}
			return _animancerComp;
		}
	}

	public override void Init(SkillOwner owner, XCEventsTrack eventOwner)
	{
		base.Init(owner, eventOwner);
		_ = XCEvent.IsDebugMode;
	}

	public override void OnTrigger(float timeSinceTrigger, XCEventsRunnerContext context)
	{
		if (Clip == null)
		{
			_ = IsPrint;
			IsPrint = true;
			return;
		}
		if (AnimancerComp == null)
		{
			_ = IsPrint;
			IsPrint = true;
			return;
		}
		base.OnTrigger(timeSinceTrigger, context);
		_cacheSpeed = AnimancerComp.Animator.speed;
		XCEventsRunner xCEventsRunner = SelfRunner as XCEventsRunner;
		if (xCEventsRunner == null)
		{
			return;
		}
		AnimancerComp.Animator.speed = xCEventsRunner.speed;
		if (!xCEventsRunner.isMainSkill || !xCEventsRunner.isBreak)
		{
			MotionTransition motionTransition = new MotionTransition();
			motionTransition.Clip = Clip;
			motionTransition.FadeDuration = 0.1f;
			motionTransition.Speed = speed;
			Entity entity = skillOwner.OwnerWorld.GetEntity(skillOwner.OwnerEntityId);
			_curState = entity.GetEntityActor<MonsterEntityActor4Client>().FindLogicSocket<MonsterAnimationLogicSocket>().PlayMontage(motionTransition, null, forceRestart: true, PlayType, isLoop: false, motionTransition.Length);
			_ = XCEvent.IsDebugMode;
			if (timeSinceTrigger > 0f && _curState != null && !_curState.IsStopped)
			{
				_curState.MoveTime(timeSinceTrigger, normalized: false);
				_ = XCEvent.IsDebugMode;
			}
		}
	}

	public override void OnFinish()
	{
		_ = XCEvent.IsDebugMode;
		if (StopWhenFinish && _curState != null && !_curState.IsStopped)
		{
			_curState.Layer.StartFade(0f);
		}
		if ((bool)AnimancerComp)
		{
			AnimancerComp.Animator.speed = _cacheSpeed;
		}
		_curState = null;
		base.OnFinish();
		IsPrint = false;
	}
}
