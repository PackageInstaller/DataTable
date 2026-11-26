using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchResultEventClipBehaviour : PlayableBehaviour
{
	[NonSerialized]
	public PetCatchResultEventClip clipAsset;

	public IPetCatchTimeline petCatchTimeline;

	public PetCatchTimelineEventArgs petCatchTimelineEventArgs;

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
	}

	public override void OnGraphStart(Playable playable)
	{
		base.OnGraphStart(playable);
	}
}
