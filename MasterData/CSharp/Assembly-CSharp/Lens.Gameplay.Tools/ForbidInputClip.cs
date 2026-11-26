using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class ForbidInputClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public ForbidInputBehaviour data = new ForbidInputBehaviour();

	public ClipCaps clipCaps => ClipCaps.None;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<ForbidInputBehaviour>.Create(graph, data);
	}
}
