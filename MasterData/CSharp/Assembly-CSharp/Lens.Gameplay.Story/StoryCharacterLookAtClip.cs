using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryCharacterLookAtClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterLookAtAsset config = new StoryCharacterLookAtAsset();

	public ClipCaps clipCaps => ClipCaps.Looping;

	public override double duration => 1.0;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterLookAtAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterLookAtClip";
	}
}
