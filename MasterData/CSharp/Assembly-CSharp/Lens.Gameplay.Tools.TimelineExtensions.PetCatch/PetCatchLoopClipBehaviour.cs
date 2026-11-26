using System;
using Lens.Gameplay.Modules.BigWorld;
using UnityEngine.Playables;

namespace Lens.Gameplay.Tools.TimelineExtensions.PetCatch;

[Serializable]
public class PetCatchLoopClipBehaviour : PlayableBehaviour
{
	[NonSerialized]
	public PetCatchLoopClip clipAsset;

	public IPetCatchTimeline petCatchTimeline;

	public override void OnPlayableCreate(Playable playable)
	{
		base.OnPlayableCreate(playable);
	}
}
