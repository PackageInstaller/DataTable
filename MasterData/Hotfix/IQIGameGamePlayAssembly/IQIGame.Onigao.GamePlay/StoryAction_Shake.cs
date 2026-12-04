using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Shake : StoryAction
{
	private float _duration;

	private Vector3 _shakeRange;

	private int _speed;

	private Vector3 _oldPos;

	private Tweener _tween;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Shake storyActionData_Shake)
		{
			_duration = storyActionData_Shake.duration;
			_shakeRange = new Vector3(storyActionData_Shake.range.x, storyActionData_Shake.range.y, 0f);
			_speed = storyActionData_Shake.speed;
			return true;
		}
		return false;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		float duration = ((_duration > 0f) ? _duration : 10000f);
		_oldPos = root.transform.localPosition;
		_tween = DOTween.Shake(() => root ? root.transform.localPosition : Vector3.zero, (Vector3 x) =>
		{
			if ((bool)root)
			{
				root.transform.localPosition = x;
			}
		}, duration, _shakeRange, _speed, 90f, fadeOut: false);
		if (_duration > 0f)
		{
			await _tween.PlayAsync(cancel);
			_tween = null;
		}
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		if (_tween != null)
		{
			root.transform.localPosition = _oldPos;
			_tween.Kill();
		}
		_tween = null;
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		if (_tween != null)
		{
			root.transform.localPosition = _oldPos;
			_tween.Kill();
		}
		_tween = null;
	}

	public override void OnReset()
	{
		_tween?.Kill();
		base.OnReset();
		_duration = 0f;
		_shakeRange = default;
		_speed = 0;
		_tween = null;
		_oldPos = default;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
