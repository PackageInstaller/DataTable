using System.ComponentModel;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[TrackClipType(typeof(StoryCharacterExpressionClip))]
[TrackBindingType(typeof(StoryCharacterAnimationControl))]
[TrackColor(0.25f, 0.4f, 0.8f)]
[DisplayName("剧情编辑器/角色表情")]
public class StoryCharacterExpressionTrack : TrackAsset, ILayerable
{
	[SerializeField]
	[HideInInspector]
	private string m_CustomTag = "";

	public string customTag
	{
		get
		{
			return m_CustomTag;
		}
		set
		{
			m_CustomTag = value;
		}
	}

	public override Playable CreateTrackMixer(PlayableGraph graph, GameObject go, int inputCount)
	{
		ScriptPlayable<StoryCharacterExpressionMixer> scriptPlayable = ScriptPlayable<StoryCharacterExpressionMixer>.Create(graph, inputCount);
		StoryCharacterExpressionMixer behaviour = scriptPlayable.GetBehaviour();
		PlayableDirector component = go.GetComponent<PlayableDirector>();
		if (isSubTrack)
		{
			behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(parent);
		}
		else
		{
			behaviour.control = (StoryCharacterAnimationControl)component.GetGenericBinding(this);
		}
		behaviour.track = this;
		foreach (TrackAsset childTrack in GetChildTracks())
		{
			foreach (TimelineClip clip in childTrack.GetClips())
			{
				StoryCharacterExpressionClip obj = clip.asset as StoryCharacterExpressionClip;
				obj.config.IsOverrideClip = true;
				obj.config.Control = behaviour.control;
				obj.config.timelineClip = clip;
			}
		}
		foreach (TimelineClip clip2 in GetClips())
		{
			StoryCharacterExpressionClip obj2 = clip2.asset as StoryCharacterExpressionClip;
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
