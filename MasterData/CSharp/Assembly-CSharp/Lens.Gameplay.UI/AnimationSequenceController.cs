using System;
using DG.Tweening;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class AnimationSequenceController
{
	private Animation _animation;

	private string _firstClipName;

	private string _secondClipName;

	private Action _onSequenceComplete;

	private Tween _timerTween;

	public AnimationSequenceController(Animation animation, string firstClipName, string secondClipName, Action onSequenceComplete = null)
	{
		_animation = animation;
		_firstClipName = firstClipName;
		_secondClipName = secondClipName;
		_onSequenceComplete = onSequenceComplete;
	}

	public void PlaySequence()
	{
		if (_animation == null)
		{
			Debug.LogError("Animation component is null!");
		}
		else if (!_animation.GetClip(_firstClipName))
		{
			Debug.LogError("First clip '" + _firstClipName + "' not found!");
		}
		else if (!_animation.GetClip(_secondClipName))
		{
			Debug.LogError("Second clip '" + _secondClipName + "' not found!");
		}
		else
		{
			PlayFirstAnimation();
		}
	}

	private void PlayFirstAnimation()
	{
		_animation.get_Item(_firstClipName).wrapMode = WrapMode.Once;
		_animation.Play(_firstClipName);
		_timerTween?.Kill();
		AnimationClip clip = _animation.GetClip(_firstClipName);
		_timerTween = DOTween.To(() => 0, (int x) =>
		{
		}, 1, clip.length).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			OnFirstClipFinished();
		});
	}

	private void OnFirstClipFinished()
	{
		_animation.Play(_secondClipName);
		_onSequenceComplete?.Invoke();
	}

	public void Cleanup()
	{
		_timerTween?.Kill();
		Stop();
	}

	public void Stop()
	{
		if (_animation != null)
		{
			_animation.Stop();
		}
	}
}
