using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Story;

public class StoryCriManaClip : PlayableAsset, ITimelineClipAsset, IStoryEditorClip
{
	public StoryCriManaBehaviour config = new StoryCriManaBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<StoryCriManaBehaviour>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "CriMana视频";
	}
}
