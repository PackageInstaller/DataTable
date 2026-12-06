using UnityEngine;

public class AnimRandomTrigger : HotBehaviour
{
	public float minInterval;

	public float maxInterval;

	private float _tick;

	private float _curInterval;

	private float _animLength;

	private string _animName;

	private Animator _animator;

	private void Start()
	{
		_animator = GetComponent<Animator>();
		if (WMUtilPlatform.IsEditor && _animator.runtimeAnimatorController == null)
		{
			Debug.LogError(gameObject.name + " 的动画状态机引用丢失,如果已经是老的物料则无视.");
			return;
		}
		AnimationClip[] animationClips = _animator.runtimeAnimatorController.animationClips;
		foreach (AnimationClip animationClip in animationClips)
		{
			if (!(animationClip.name == "idle"))
			{
				_animName = animationClip.name;
				_animLength = animationClip.length;
				break;
			}
		}
		UpdateInterval();
	}

	public override void Update()
	{
		_tick += Time.deltaTime;
		if (_tick >= _curInterval)
		{
			Play();
			_tick = 0f;
		}
	}

	private void UpdateInterval()
	{
		_curInterval = Random.Range(minInterval + _animLength, maxInterval + _animLength);
	}

	private void Play()
	{
		_animator.CrossFade(_animName, 0.1f);
		UpdateInterval();
	}
}
