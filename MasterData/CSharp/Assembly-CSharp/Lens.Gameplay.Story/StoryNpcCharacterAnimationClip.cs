using System;
using UnityEngine;
using UnityEngine.Playables;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryNpcCharacterAnimationClip : PlayableAsset, IStoryEditorClip
{
	public StoryNpcCharacterAnimationConfig config = new StoryNpcCharacterAnimationConfig();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryNpcCharacterAnimationBehaviour>.Create(graph);
	}

	public string GetClipType()
	{
		return "StoryNpcCharacterAnimationClip";
	}
}
