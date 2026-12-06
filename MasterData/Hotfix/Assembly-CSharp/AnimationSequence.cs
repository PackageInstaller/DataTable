using UnityEngine;

public class AnimationSequence : MonoBehaviour
{
	public AnimationClip[] _sequences;

	public bool lastClipLoop;

	private Animation _animation;

	private int _index;

	private bool _end;

	private void Awake()
	{
		_animation = GetComponent<Animation>();
	}

	private void OnEnable()
	{
		_end = false;
		if (!Play(0))
		{
			_end = true;
		}
	}

	private void Update()
	{
		if (!_end && !_animation.IsPlaying(_sequences[_index].name) && !Play(_index + 1))
		{
			_end = true;
		}
	}

	private bool Play(int index)
	{
		if (index < _sequences.Length)
		{
			AnimationState animationState = _animation.get_Item(_sequences[index].name);
			if (animationState != null)
			{
				_animation.Play(animationState.name);
				animationState.wrapMode = ((index != _sequences.Length - 1 || !lastClipLoop) ? WrapMode.Once : WrapMode.Loop);
				_index = index;
				return index != _sequences.Length - 1;
			}
		}
		return false;
	}
}
