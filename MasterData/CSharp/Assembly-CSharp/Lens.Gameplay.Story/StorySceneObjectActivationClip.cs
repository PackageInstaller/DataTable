using System;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

[Serializable]
public class StorySceneObjectActivationClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StorySceneObjectActivationBehaviour config = new StorySceneObjectActivationBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public string GetClipType()
	{
		return "StorySceneObjectActivationClip";
	}

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StorySceneObjectActivationBehaviour>.Create(graph, config);
	}
}
