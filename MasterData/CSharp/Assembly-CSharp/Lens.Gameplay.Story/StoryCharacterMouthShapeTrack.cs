using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterMouthShapeClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.6f, 0.22f, 1f)]
[DisplayName("剧情编辑器/角色口型")]
public class StoryCharacterMouthShapeTrack : TrackAsset, ILayerable
{
	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterMouthShapeMixer> scriptPlayable = ScriptPlayable<StoryCharacterMouthShapeMixer>.Create(graph, inputCount);
		StoryCharacterMouthShapeMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (isSubTrack)
		{
			behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(parent);
		}
		else
		{
			behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(this);
		}
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			foreach (TimelineClip clip in childTrack.GetClips())
			{
				StoryCharacterMouthShapeClip obj = clip.asset as StoryCharacterMouthShapeClip;
				obj.config.IsOverrideClip = true;
				obj.config.Control = behaviour.control;
				obj.config.timelineClip = clip;
			}
		}
		foreach (TimelineClip clip2 in GetClips())
		{
			StoryCharacterMouthShapeClip obj2 = clip2.asset as StoryCharacterMouthShapeClip;
			obj2.config.Control = behaviour.control;
			obj2.config.timelineClip = clip2;
		}
		return scriptPlayable;
	}

	public Playable CreateLayerMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		return Playable.Null;
	}
}
