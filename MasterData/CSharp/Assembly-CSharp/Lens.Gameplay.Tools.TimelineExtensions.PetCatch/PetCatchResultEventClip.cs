using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Timeline;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchResultEventClip : BaseClip
{
	public EPetCatchTimelineEventType petCatchTimelineEventType;

	public PetCatchTimelineEventArgs petCatchTimelineEventArgs;

	public PetCatchResultEventClipBehaviour clip = new PetCatchResultEventClipBehaviour();

	public override Playable CreatePlayable(PlayableGraph graph, GameObject owner)
	{
		clip.petCatchTimeline = owner.GetComponentInParent<IPetCatchTimeline>();
		clip.clipAsset = this;
		return ScriptPlayable<PetCatchResultEventClipBehaviour>.Create(graph, clip);
	}
}
