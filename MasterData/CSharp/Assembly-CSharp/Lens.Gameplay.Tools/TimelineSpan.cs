using System;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

[Serializable]
public abstract class TimelineSpan : PlayableAsset, ITimelineClipAsset
{
	[InspectorName("结束时机")]
	public EStoryTimelineActionEnd ActionEnd;

	[InspectorName("ClipHold(只在Hold模式下生效)")]
	public bool NeedHold;

	public ClipCaps clipCaps => GetClipCaps();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		TimelineSpanBehaviour behaviour = GetBehaviour();
		Playable playable = InternalCreatePlayable(graph);
		PlayableDirector component = owner.GetComponent<PlayableDirector>();
		TimelineSpanBehaviour clonedBehaviour = behaviour.ClonedBehaviour;
		TrackAsset key = null;
		TimelineClip clip = null;
		foreach (PlayableBinding output in component.playableAsset.outputs)
		{
			if (!(output.sourceObject is TrackAsset trackAsset))
			{
				continue;
			}
			foreach (TimelineClip clip2 in trackAsset.GetClips())
			{
				if (clip2.asset == this)
				{
					key = trackAsset;
					clip = clip2;
					break;
				}
			}
		}
		UnityEngine.Object genericBinding = component.GetGenericBinding(key);
		clonedBehaviour.Init(playable, genericBinding, component, ActionEnd, NeedHold);
		clonedBehaviour.Clip = clip;
		return playable;
	}

	protected abstract ClipCaps GetClipCaps();

	protected abstract TimelineSpanBehaviour GetBehaviour();

	protected abstract Playable InternalCreatePlayable(PlayableGraph graph);
}
