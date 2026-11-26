using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryPlay2DAnimatorClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryPlay2DAnimatorBehaviour config = new StoryPlay2DAnimatorBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryPlay2DAnimatorBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "Live2D & Spine";
	}
}
