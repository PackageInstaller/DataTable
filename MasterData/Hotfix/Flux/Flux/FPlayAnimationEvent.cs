using FluxEnum;
using UnityEngine;

namespace Flux;

[FEvent("Animation/Play Animation", typeof(FAnimationTrack))]
public class FPlayAnimationEvent : FEvent
{
	public EAIMontageType PlayType;

	public AnimationClip _animationClip;

	[HideInInspector]
	[SerializeField]
	private bool _controlsAnimation;

	[HideInInspector]
	[Tooltip("How long is the transition blending?")]
	public int _blendLength;

	[HideInInspector]
	[Tooltip("What's the offset from where we play the animation?")]
	public int _startOffset;

	[HideInInspector]
	public int _stateHash;

	public bool isBackToIdle;

	public float _speed = 1f;

	private Animator _animator;

	private FAnimationTrack _animTrack;

	public bool ControlsAnimation
	{
		get
		{
			return _controlsAnimation;
		}
		set
		{
			_controlsAnimation = FUtility.IsAnimationEditable(_animationClip) & value;
		}
	}

	public override string Text
	{
		get
		{
			if (!(_animationClip == null))
			{
				return _animationClip.name;
			}
			return "!Missing!";
		}
		set
		{
		}
	}

	protected override void OnTrigger(float timeSinceTrigger)
	{
		_animator = Owner.GetComponent<Animator>();
		_animTrack = (FAnimationTrack)_track;
		if (_animator.runtimeAnimatorController != _animTrack.AnimatorController)
		{
			_animator.runtimeAnimatorController = _animTrack.AnimatorController;
		}
		_animator.enabled = _animationClip != null;
		int id = GetId();
		if (_animator.enabled)
		{
			_animator.SetLayerWeight(_animTrack.LayerId, 1f);
			if (id == 0 || _track.Events.get_Item(id - 1).End < Start)
			{
				_animator.Play(_stateHash, _animTrack.LayerId, (float)_startOffset * Sequence.InverseFrameRate / _animationClip.length);
			}
			if (timeSinceTrigger > 0f)
			{
				_animator.Update(timeSinceTrigger - 0.001f);
			}
			else
			{
				_animator.Update(0f);
			}
		}
	}

	protected override void OnUpdateEvent(float timeSinceTrigger)
	{
		if (!_animator.enabled)
		{
			_animator.enabled = true;
		}
	}

	protected override void OnFinish()
	{
		if ((bool)_animator && (IsLastEvent || _track.GetEvent(GetId() + 1).Start != End))
		{
			_animator.enabled = false;
			_animator.SetLayerWeight(_animTrack.LayerId, 0f);
		}
	}

	protected override void OnStop()
	{
		int id = GetId();
		if ((bool)_animator && (id == 0 || _track.GetEvent(id - 1).End != Start))
		{
			_animator.SetLayerWeight(_animTrack.LayerId, 0f);
			_animator.enabled = false;
		}
	}

	protected override void OnPause()
	{
		_animator.enabled = false;
	}

	protected override void OnResume()
	{
		_animator.enabled = true;
	}

	public override int GetMaxLength()
	{
		if (FUtility.IsAnimationEditable(_animationClip) || _animationClip.isLooping)
		{
			return base.GetMaxLength();
		}
		return Mathf.RoundToInt(_animationClip.length * _animationClip.frameRate - (float)_startOffset);
	}

	public bool IsBlending()
	{
		int id = GetId();
		if (id > 0 && _track != null && _track.Events.get_Item(id - 1).End == Start && ((FAnimationTrack)_track).AnimatorController != null && ((FPlayAnimationEvent)_track.Events.get_Item(id - 1))._animationClip != null)
		{
			return _animationClip != null;
		}
		return false;
	}

	public int GetMaxStartOffset()
	{
		if (_animationClip == null)
		{
			return 0;
		}
		if (!_animationClip.isLooping)
		{
			return Mathf.RoundToInt(_animationClip.length * _animationClip.frameRate) - Length;
		}
		return Length;
	}
}
