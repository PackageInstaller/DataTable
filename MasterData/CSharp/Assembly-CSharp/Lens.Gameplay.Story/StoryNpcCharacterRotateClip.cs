using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryNpcCharacterRotateClip : PlayableAsset, IStoryEditorClip
{
	public StoryNpcCharacterRotateConfig config = new StoryNpcCharacterRotateConfig();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryNpcCharacterRotateBehaviour>.Create(graph);
	}

	public string GetClipType()
	{
		return "StoryNpcCharacterRotateClip";
	}
}
