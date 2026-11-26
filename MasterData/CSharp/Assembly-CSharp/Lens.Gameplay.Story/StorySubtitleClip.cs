using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySubtitleClip : PlayableAsset, IStoryEditorClip
{
	public StorySubtitleConfig config;

	public ClipCaps clipCaps => ClipCaps.Extrapolation | ClipCaps.SpeedMultiplier;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StorySubtitleBehaviour> scriptPlayable = ScriptPlayable<StorySubtitleBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public string GetClipType()
	{
		return "StorySubtitleClip";
	}
}
