using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Lens.Gameplay.UI;

public class PlayAnimationController : MonoBehaviour
{
	public string showAnimationName = "";

	public Animation _parentAnimation;

	public void DelayPlayMapChangeAnimation(int delayTime)
	{
		DelayPlayMapChangeAnimationAsync(delayTime).Forget();
	}

	private async UniTask DelayPlayMapChangeAnimationAsync(int delayTime)
	{
		await UniTask.Delay(delayTime);
		PlayMapChangeAnimation();
	}

	public void SetMapChangeAnimationToEnd()
	{
		if (_parentAnimation == null)
		{
			Debug.LogError("[PlayAnimationController] _parentAnimation is null.", this);
			return;
		}
		AnimationClip animationClipByIndex = GetAnimationClipByIndex(showAnimationName);
		if (animationClipByIndex == null)
		{
			return;
		}
		AnimationState animationState = _parentAnimation.get_Item(animationClipByIndex.name);
		if (!(animationState == null))
		{
			if (_parentAnimation.isPlaying)
			{
				_parentAnimation.Stop();
			}
			animationState.wrapMode = WrapMode.ClampForever;
			animationState.normalizedTime = 1f;
			animationState.speed = 0f;
			_parentAnimation.Play(animationClipByIndex.name);
			_parentAnimation.Sample();
		}
	}

	public void PlayMapChangeAnimation()
	{
		AnimationClip animationClipByIndex = GetAnimationClipByIndex(showAnimationName);
		if (animationClipByIndex != null)
		{
			PlayParentAnimation(animationClipByIndex.name);
		}
	}

	public void PlayParentAnimation(string name)
	{
		if (_parentAnimation == null)
		{
			Debug.LogError("[PlayAnimationController] _parentAnimation is null.", this);
			return;
		}
		if (_parentAnimation.isPlaying)
		{
			_parentAnimation.Stop();
		}
		AnimationClip animationClipByIndex = GetAnimationClipByIndex(name);
		if (!(animationClipByIndex == null))
		{
			AnimationState animationState = _parentAnimation.get_Item(animationClipByIndex.name);
			if (animationState != null)
			{
				animationState.speed = 1f;
				animationState.time = 0f;
			}
			_parentAnimation.Play(animationClipByIndex.name);
		}
	}

	private AnimationClip GetAnimationClipByIndex(string name)
	{
		if (_parentAnimation == null || string.IsNullOrEmpty(name))
		{
			return null;
		}
		foreach (AnimationState item in _parentAnimation)
		{
			if (!(item.clip == null) && item.clip.name == name)
			{
				return item.clip;
			}
		}
		return null;
	}
}
