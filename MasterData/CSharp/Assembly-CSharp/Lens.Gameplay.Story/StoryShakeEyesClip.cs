using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryShakeEyesClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryShakeEyesAsset config = new StoryShakeEyesAsset();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryShakeEyesAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryShakeEyesClip";
	}
}
