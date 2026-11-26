using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class CloudShadowControlClip : PlayableAsset, ITimelineClipAsset
{
	public CloudShadowControlBehaviour template = new CloudShadowControlBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<CloudShadowControlBehaviour>.Create(graph, template);
	}
}
