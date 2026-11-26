using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryOpenBookClip : PlayableAsset, IStoryEditorClip
{
	public StoryOpenBookConfig config = new StoryOpenBookConfig();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		ScriptPlayable<StoryOpenBookBehaviour> scriptPlayable = ScriptPlayable<StoryOpenBookBehaviour>.Create(graph);
		scriptPlayable.GetBehaviour().config = config;
		return scriptPlayable;
	}

	public string GetClipType()
	{
		return "StoryOpenBookClip";
	}
}
