using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryOpenUIClip : PlayableAsset, IStoryEditorClip
{
	public StoryOpenUIConfig config = new StoryOpenUIConfig();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryOpenUIBehaviour> scriptPlayable = ScriptPlayable<StoryOpenUIBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public string GetClipType()
	{
		return "StoryOpenUIClip";
	}
}
