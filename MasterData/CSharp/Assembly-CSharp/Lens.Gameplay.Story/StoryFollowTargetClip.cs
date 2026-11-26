using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryFollowTargetClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryFollowTargetBehaviour config = new StoryFollowTargetBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryFollowTargetBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryFollowTargetClip";
	}
}
