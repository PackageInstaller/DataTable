using UnityEngine;

namespace CSnap.Client;

public class GetHitVFX : MonoBehaviour, IUIAnimationController
{
	private Animation _animation;

	public Animation Animation => _animation;

	public void GetComponent()
	{
		_animation = GetComponent<Animation>();
	}

	public void Clear()
	{
		_animation = null;
	}

	public bool PlayerAnimation(string animationClipName)
	{
		if (GetAnimationClip(animationClipName))
		{
			_animation.Play(animationClipName);
			return true;
		}
		return false;
	}

	public float GetAnimationClipLength(string animationClipName)
	{
		if (GetAnimationClip(animationClipName))
		{
			return _animation.get_Item(animationClipName).length;
		}
		return 0f;
	}

	public void StopAnimation(string animationName)
	{
		if (GetAnimationClip(animationName))
		{
			Animation.Stop(animationName);
			Animation.get_Item(animationName).time = 0f;
			Animation.Sample();
		}
	}

	public void StopAllAnimation()
	{
	}

	public bool AnimIsPlaying(string animationName)
	{
		if (Animation != null)
		{
			return Animation.IsPlaying(animationName);
		}
		return false;
	}

	private bool GetAnimationClip(string animationClipName)
	{
		if (_animation != null && (bool)_animation.GetClip(animationClipName))
		{
			return true;
		}
		return false;
	}
}
