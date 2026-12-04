using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_ScaleXYAnim : StoryAction
{
	private Vector2 _start;

	private Vector2 _end;

	private float _duration;

	private Tweener _tweener;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_ScaleXYAnim storyActionData_ScaleXYAnim)
		{
			_start = storyActionData_ScaleXYAnim.start;
			_end = storyActionData_ScaleXYAnim.end;
			_duration = storyActionData_ScaleXYAnim.duration;
			return true;
		}
		return false;
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		SetScale(_start);
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		SetScale(_start);
		if (_duration <= 0f)
		{
			SetScale(_end);
			return;
		}
		Transform transform = root.transform;
		Vector3 endValue = new Vector3(_end.x, _end.y, transform.localScale.z);
		TweenerCore<Vector3, Vector3, VectorOptions> rTweener = (TweenerCore<Vector3, Vector3, VectorOptions>)(_tweener = transform.DOScale(endValue, _duration));
		await rTweener.PlayAsync(cancel);
		if (!cancel.IsCancellationRequested && _tweener == rTweener && (bool)root)
		{
			rTweener.Pause();
			SetScale(_end);
		}
	}

	protected override void OnBeforeEnd()
	{
		base.OnBeforeEnd();
		_tweener?.Pause();
		SetScale(_end);
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		StopTween();
		SetScale(_end);
	}

	protected override void OnDispose()
	{
		base.OnDispose();
		StopTween();
	}

	private void SetScale(Vector2 scale)
	{
		if ((bool)root)
		{
			Transform transform = root.transform;
			transform.localScale = new Vector3(scale.x, scale.y, transform.localScale.z);
		}
	}

	private void StopTween()
	{
		Tweener tweener = _tweener;
		_tweener = null;
		if (tweener != null)
		{
			GameObject gameObject = root;
			Vector3 localScale = (gameObject ? gameObject.transform.localScale : default(Vector3));
			tweener.Kill();
			if ((bool)gameObject)
			{
				gameObject.transform.localScale = localScale;
			}
		}
	}

	public override void OnReset()
	{
		StopTween();
		base.OnReset();
		_start = default;
		_end = default;
		_duration = 0f;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
