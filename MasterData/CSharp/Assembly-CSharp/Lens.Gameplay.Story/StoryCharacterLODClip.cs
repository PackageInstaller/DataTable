using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryCharacterLODClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterLODBehaviour config = new StoryCharacterLODBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterLODBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterLODClip";
	}
}
