using Lens.Framework.Animancer;
using UnityEngine;
using UnityEngine.Animations;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryControlState : AnimancerState
{
	public interface ITransition : ITransition<StoryControlState>, Lens.Framework.Animancer.ITransition, IHasKey, IPolymorphic
	{
	}

	private AnimationClip _Clip;

	public Vector3 posOffset { get; private set; }

	public Quaternion rotOffset { get; private set; }

	public override AnimationClip Clip
	{
		get
		{
			return _Clip;
		}
		set
		{
			ChangeMainObject(ref _Clip, value);
		}
	}

	public override Object MainObject
	{
		get
		{
			return _Clip;
		}
		set
		{
			Clip = (AnimationClip)value;
		}
	}

	public override float Length => _Clip.length;

	public override bool IsLooping => _Clip.isLooping;

	public override Vector3 AverageVelocity => _Clip.averageSpeed;

	public StoryControlState(AnimationClip clip, Vector3 posOffset, Quaternion rotOffset)
	{
		_Clip = clip;
		this.posOffset = posOffset;
		this.rotOffset = rotOffset;
	}

	protected override void CreatePlayable(out Playable playable)
	{
		Playable playable2 = AnimationInternalPlayableBridge.CreateOffsetPlayable(Root.Graph, posOffset, rotOffset, 1);
		AnimationClipPlayable source = AnimationClipPlayable.Create(Root.Graph, _Clip);
		Root.Graph.Connect(source, 0, playable2, 0);
		playable2.SetInputWeight(0, 1f);
		playable = playable2;
	}

	public override void Destroy()
	{
		_Clip = null;
		base.Destroy();
	}
}
