using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryCustomEventClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	[SerializeField]
	public StoryCustomEventBehaviour config = new StoryCustomEventBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCustomEventBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCustomEventClip";
	}
}
