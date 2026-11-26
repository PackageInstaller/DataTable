using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

public class StorySkipControlClip : PlayableAsset, IStoryEditorClip
{
	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StorySkipControlBehaviour>.Create(graph);
	}

	public string GetClipType()
	{
		return "StorySkipControlClip";
	}
}
