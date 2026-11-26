using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools;

public class MoveClip : PlayableAsset, ITimelineClipAsset
{
	[SerializeField]
	public MoveAsset moveAsset = new MoveAsset();

	public ClipCaps clipCaps => ClipCaps.ClipIn;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<MoveAsset>.Create(graph, moveAsset);
	}
}
