using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Animation : StoryAction
{
	private string _animation;

	private bool _isLoop;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Animation storyActionData_Animation)
		{
			_animation = storyActionData_Animation.animation;
			_isLoop = storyActionData_Animation.loop;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		GetDynamic<Action<string, bool>>(EStoryActionDynamicKey.Animation)?.Invoke(_animation, _isLoop);
	}

	public override void OnReset()
	{
		base.OnReset();
		_animation = null;
		_isLoop = false;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
