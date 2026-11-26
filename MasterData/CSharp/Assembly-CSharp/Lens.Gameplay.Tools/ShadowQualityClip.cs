using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class ShadowQualityClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public ShadowQualityBehaviour behaviour = new ShadowQualityBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<ShadowQualityBehaviour>.Create(graph, behaviour);
	}
}
