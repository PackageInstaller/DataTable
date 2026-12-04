using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using IQIGame.Onigao.Game;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_L2DAnimation : StoryAction
{
	private string _expression;

	private string _animation;

	private string _effect;

	private float _duration;

	private Live2D _l2D;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_L2DAnimation storyActionData_L2DAnimation)
		{
			_animation = storyActionData_L2DAnimation.animation;
			_expression = storyActionData_L2DAnimation.expression;
			_effect = storyActionData_L2DAnimation.effect;
			_duration = storyActionData_L2DAnimation.duration;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		int dynamic = GetDynamic<int>(EStoryActionDynamicKey.L2D);
		_l2D = Singleton<UniAnimModule>.Instance.Get<Live2D>(dynamic);
		await Play(cancel);
	}

	private async UniTask Play(CancellationToken cancel)
	{
		Live2D model = _l2D;
		string animation = _animation;
		string expression = _expression;
		string effect = _effect;
		float duration = _duration;
		if (model == null)
		{
			return;
		}
		bool bHasExpression = !string.IsNullOrEmpty(expression);
		bool bHasAnimation = !string.IsNullOrEmpty(animation);
		bool bLoopOrAutoNext = bHasAnimation && (animation.Contains("_start", StringComparison.OrdinalIgnoreCase) || animation.Contains("_loop", StringComparison.OrdinalIgnoreCase) || animation.Contains("idle", StringComparison.OrdinalIgnoreCase));
		try
		{
			if (bHasExpression)
			{
				model.PlayExpression(expression);
			}
			if (!string.IsNullOrEmpty(effect))
			{
				if (effect == "-1")
				{
					model.HideEffect();
				}
				else
				{
					model.PlayEffect(PathConstant.GetUIEffectPath(effect)).Forget();
				}
			}
			if (bHasAnimation)
			{
				UniTask task = model.PlayAnimationAsync(animation, cancel);
				if (!bLoopOrAutoNext)
				{
					await task.AttachExternalCancellation(cancel);
				}
			}
			if (duration > 0f)
			{
				uint timer = Singleton<TimerManager>.Instance.StartOneTimer(duration);
				try
				{
					await timer.AwaitTimer().AttachExternalCancellation(cancel);
					return;
				}
				finally
				{
					Singleton<TimerManager>.Instance.StopTimer(timer);
				}
			}
		}
		finally
		{
			if ((bHasAnimation & bHasExpression) && (!bLoopOrAutoNext || duration > 0f))
			{
				model.PlayExpression(string.Empty);
			}
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_animation = null;
		_expression = null;
		_l2D = null;
		_effect = null;
		_duration = 0f;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
