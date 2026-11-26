using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySubtitle2Clip : PlayableAsset, IStoryEditorClip
{
	public StorySubtitle2Config config;

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StorySubtitleBehaviour2> scriptPlayable = ScriptPlayable<StorySubtitleBehaviour2>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public string GetClipType()
	{
		return "StorySubtitleClip2";
	}
}
