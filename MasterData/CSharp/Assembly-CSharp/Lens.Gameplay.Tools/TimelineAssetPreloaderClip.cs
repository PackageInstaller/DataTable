using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class TimelineAssetPreloaderClip : PlayableAsset, ITimelineClipAsset
{
	public TimelineAssetPreloaderBehaviour template = new TimelineAssetPreloaderBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<TimelineAssetPreloaderBehaviour>.Create(graph, template);
	}
}
