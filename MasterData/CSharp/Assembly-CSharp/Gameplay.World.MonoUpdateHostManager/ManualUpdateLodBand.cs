using System;

namespace Gameplay.World.MonoUpdateHostManager;

[Serializable]
public struct ManualUpdateLodBand(float threshold, int intervalMultiplier, ManualUpdateLodTier tier = ManualUpdateLodTier.Active)
{
	public float Threshold = threshold;

	public int IntervalMultiplier = intervalMultiplier;

	public ManualUpdateLodTier Tier = tier;
}
