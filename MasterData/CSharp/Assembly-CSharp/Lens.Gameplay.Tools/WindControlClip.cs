using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class WindControlClip : PlayableAsset, ITimelineClipAsset
{
	public WindControlBehaviour template = new WindControlBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<WindControlBehaviour>.Create(graph, template);
	}
}
