using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_RotateAnim : StoryAction
{
	private Vector3 _start;

	private Vector3 _end;

	private float _duration;

	private int _loop;

	private Ease _ease;

	private Tweener _tweener;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		if (data is StoryActionData_RotateAnim storyActionData_RotateAnim)
		{
			_start = storyActionData_RotateAnim.start;
			_end = storyActionData_RotateAnim.end;
			_duration = storyActionData_RotateAnim.duration;
			_loop = storyActionData_RotateAnim.loop;
			_ease = storyActionData_RotateAnim.ease;
			return true;
		}
		return false;
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		root.transform.rotation = Quaternion.Euler(_start);
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		_tweener = root.transform.DORotate(_end, _duration).SetEase(_ease).SetLoops(_loop, LoopType.Restart);
		if (_loop > 0)
		{
			await _tweener.PlayAsync(cancel);
		}
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}

	public override void OnReset()
	{
		base.OnReset();
		_tweener?.Kill();
		_tweener = null;
		_start = default;
		_end = default;
		_duration = 0f;
		_loop = 0;
		_ease = Ease.Unset;
	}
}
