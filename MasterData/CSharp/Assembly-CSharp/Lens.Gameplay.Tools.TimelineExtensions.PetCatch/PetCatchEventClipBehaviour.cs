using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchEventClipBehaviour : PlayableBehaviour
{
	[NonSerialized]
	public PetCatchEventClip clipAsset;

	public IPetCatchTimeline petCatchTimeline;

	public PetCatchTimelineEventArgs petCatchTimelineEventArgs;

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
	}
}
