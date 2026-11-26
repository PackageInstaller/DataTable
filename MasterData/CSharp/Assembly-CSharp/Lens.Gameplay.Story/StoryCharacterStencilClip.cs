using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StoryCharacterStencilClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCharacterStencilBehaviour config = new StoryCharacterStencilBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCharacterStencilBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StoryCharacterStencilClip";
	}
}
