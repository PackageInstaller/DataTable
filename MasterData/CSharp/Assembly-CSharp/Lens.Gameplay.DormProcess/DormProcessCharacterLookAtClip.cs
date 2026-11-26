using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.DormProcess;

public class DormProcessCharacterLookAtClip : PlayableAsset, ITimelineClipAsset, IDormProcessClip
{
	[SerializeField]
	public DormProcessCharacterLookAtAsset config = new DormProcessCharacterLookAtAsset();

	public ClipCaps clipCaps => ClipCaps.Looping;

	public override double duration => 1.0;

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		return ScriptPlayable<DormProcessCharacterLookAtAsset>.Create(graph, config);
	}

	public string GetClipType()
	{
		return "DormProcessCharacterLookAtClip";
	}
}
