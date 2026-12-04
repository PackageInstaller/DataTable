using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_ScaleAnim : StoryAction
{
	private float _start;

	private float _end;

	private float _duration;

	private Tweener _tweener;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_ScaleAnim storyActionData_ScaleAnim)
		{
			_start = storyActionData_ScaleAnim.start;
			_end = storyActionData_ScaleAnim.end;
			_duration = storyActionData_ScaleAnim.duration;
			return true;
		}
		return false;
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		root.transform.localScale = _start * Vector3.one;
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		_tweener = root.transform.DOScale(_end, _duration);
		await _tweener.PlayAsync(cancel);
	}

	protected override void OnBeforeEnd()
	{
		base.OnBeforeEnd();
		_tweener?.Kill();
		_tweener = null;
		root.transform.localScale = _end * Vector3.one;
	}

	public override void OnReset()
	{
		base.OnReset();
		_start = 0f;
		_end = 0f;
		_duration = 0f;
		_tweener?.Kill();
		_tweener = null;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
