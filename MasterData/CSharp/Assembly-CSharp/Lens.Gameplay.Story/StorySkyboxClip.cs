using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StorySkyboxClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StorySkyboxBehaviour config = new StorySkyboxBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StorySkyboxBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "StorySkyboxClip";
	}
}
