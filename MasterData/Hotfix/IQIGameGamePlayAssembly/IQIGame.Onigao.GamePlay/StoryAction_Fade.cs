using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using IQIGame.Onigao.Framework;
using UnityEngine;

namespace IQIGame.Onigao.GamePlay;

public class StoryAction_Fade : StoryAction
{
	private EStoryActionInOut _type;

	private float _alpha;

	private float _alpha2;

	private float _duration;

	private CanvasGroup _canvasGroup;

	protected override bool OnInitialize(GameObject root, StoryActionData data)
	{
		base.OnInitialize(root, data);
		if (data is StoryActionData_Fade storyActionData_Fade)
		{
			_type = storyActionData_Fade.type;
			_alpha = storyActionData_Fade.alpha;
			_alpha2 = storyActionData_Fade.otherAlpha;
			_duration = storyActionData_Fade.duration;
			return true;
		}
		return false;
	}

	protected override void OnBeforeStart()
	{
		base.OnBeforeStart();
		if (_type != EStoryActionInOut.Out)
		{
			SetAlpha(_alpha);
		}
	}

	protected override async UniTask OnStart(CancellationToken cancel)
	{
		await base.OnStart(cancel);
		if (_type != EStoryActionInOut.Out)
		{
			float alpha = Math.Min(_alpha, _alpha2);
			float endValue = Math.Max(_alpha, _alpha2);
			SetAlpha(alpha);
			await DOTween.To(GetAlpha, SetAlpha, endValue, _duration).PlayAsync(cancel);
		}
	}

	protected override void OnBeforeEnd()
	{
		base.OnBeforeEnd();
		if (_type != EStoryActionInOut.In)
		{
			SetAlpha(1f);
		}
	}

	protected override async UniTask OnEnd(CancellationToken cancel)
	{
		await base.OnEnd(cancel);
		if (_type != EStoryActionInOut.In)
		{
			float alpha = Math.Max(_alpha, _alpha2);
			float endValue = Math.Min(_alpha, _alpha2);
			SetAlpha(alpha);
			await DOTween.To(GetAlpha, SetAlpha, endValue, _duration).SetEase(Ease.InOutExpo).PlayAsync(cancel);
		}
	}

	protected override void OnDispose()
	{
		SetAlpha(1f);
		base.OnDispose();
	}

	private float GetAlpha()
	{
		try
		{
			Func<float> dynamic = GetDynamic<Func<float>>(EStoryActionDynamicKey.AlphaGetter);
			if (dynamic == null)
			{
				if (!_canvasGroup)
				{
					_canvasGroup = root.GetComponent<CanvasGroup>();
				}
				if ((bool)_canvasGroup)
				{
					return _canvasGroup.alpha;
				}
			}
			return dynamic?.Invoke() ?? 0f;
		}
		catch
		{
			return 0f;
		}
	}

	private void SetAlpha(float value)
	{
		try
		{
			Action<float> dynamic = GetDynamic<Action<float>>(EStoryActionDynamicKey.AlphaSetter);
			if (dynamic == null)
			{
				if (!_canvasGroup)
				{
					_canvasGroup = root.GetComponent<CanvasGroup>();
				}
				if ((bool)_canvasGroup)
				{
					_canvasGroup.alpha = value;
				}
			}
			dynamic?.Invoke(value);
		}
		catch
		{
		}
	}

	public override void OnReset()
	{
		base.OnReset();
		_type = EStoryActionInOut.In;
		_alpha = 0f;
		_duration = 0f;
		_canvasGroup = null;
		_alpha2 = 0f;
	}

	public override void Free()
	{
		ClassPool.Put(this);
	}
}
