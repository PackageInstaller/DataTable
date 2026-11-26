using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryPlayImageClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryPlayImageBehaviour config = new StoryPlayImageBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryPlayImageBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "2D图片";
	}
}
