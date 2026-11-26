using System.ComponentModel;
using Lens.Gameplay.Story;
using UnityEngine;
using UnityEngine.Playables;

namespace Azur.Gameplay.Story;

[DisplayName("第一人称")]
public class StoryFirstPersonClip : PlayableAsset, IStoryEditorClip
{
	public StoryFirstPersonBehaviour template = new StoryFirstPersonBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryFirstPersonBehaviour>.Create(graph, template);
	}

	public string GetClipType()
	{
		return "StoryFirstPersonClip";
	}
}
