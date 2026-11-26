using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

public class PetCatchEventClip : BaseClip
{
	public EPetCatchTimelineEventType petCatchTimelineEventType;

	public PetCatchTimelineEventArgs petCatchTimelineEventArgs;

	[SerializeField]
	public PetCatchEventClipBehaviour clip = new PetCatchEventClipBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		clip.petCatchTimeline = owner.GetComponentInParent<IPetCatchTimeline>();
		clip.clipAsset = this;
		return ScriptPlayable<PetCatchEventClipBehaviour>.Create(graph, clip);
	}
}
