using Lens.Framework.Animancer;
using UnityEngine;

namespace Lens.Gameplay.Story;

public class StoryControlTransition : AnimancerTransition<StoryControlState>, StoryControlState.ITransition, ITransition<StoryControlState>, ITransition, IHasKey, IPolymorphic
{
	private AnimationClip _Clip;

	public AnimationClip Clip
	{
		get
		{
			return _Clip;
		}
		set
		{
			_Clip = value;
		}
	}

	public Vector3 posOffset { get; private set; }

	public Quaternion rotOffset { get; private set; }

	public override bool IsValid
	{
		get
		{
			if (_Clip != null)
			{
				return !_Clip.legacy;
			}
			return false;
		}
	}

	public override bool IsLooping
	{
		get
		{
			if (_Clip != null)
			{
				return _Clip.isLooping;
			}
			return false;
		}
	}

	public override float MaximumDuration
	{
		get
		{
			if (!(_Clip != null))
			{
				return 0f;
			}
			return _Clip.length;
		}
	}

	AnimancerState ITransition.CreateState()
	{
		return CreateState();
	}

	public StoryControlTransition(AnimationClip clip, Vector3 posOffset, Quaternion rotOffset)
	{
		_Clip = clip;
		this.posOffset = posOffset;
		this.rotOffset = rotOffset;
	}

	public override StoryControlState CreateState()
	{
		return new StoryControlState(_Clip, posOffset, rotOffset);
	}
}
