using UnityEngine;

namespace Flux;

[FEvent("Utility/PointDistribution", typeof(FPointDistributionTrack))]
public class FPointDistributionEvent : FEvent
{
	[SerializeField]
	public FPointDistributionEventData Data;
}
