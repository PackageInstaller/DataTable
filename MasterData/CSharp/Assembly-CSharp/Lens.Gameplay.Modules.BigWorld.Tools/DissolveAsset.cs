using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Modules.BigWorld.Tools;

public class DissolveAsset : PlayableAsset, ITimelineClipAsset
{
	public DissolveBehaviour template;

	public ClipCaps clipCaps => ClipCaps.Extrapolation | ClipCaps.Blending;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DissolveBehaviour>.Create(graph, template);
	}
}
