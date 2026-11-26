using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class VideoPlayClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public VideoPlayPlayable AssetPlayabel = new VideoPlayPlayable();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<VideoPlayPlayable>.Create(graph, AssetPlayabel);
	}
}
