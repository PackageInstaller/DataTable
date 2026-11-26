using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class TimescaleClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public TimescaleAsset timescaleAsset = new TimescaleAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<TimescaleAsset>.Create(graph, timescaleAsset);
	}
}
