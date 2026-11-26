using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterAdditiveClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterAdditiveAsset templateAsset = new StoryCharacterAdditiveAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterAdditiveAsset>.Create(graph, templateAsset);
	}

	public string GetClipType()
	{
		return "StoryCharacterAdditiveClip";
	}
}
