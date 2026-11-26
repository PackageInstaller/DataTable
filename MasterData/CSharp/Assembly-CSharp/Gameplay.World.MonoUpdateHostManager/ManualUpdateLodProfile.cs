using System;

namespace Gameplay.World.MonoUpdateHostManager;

public struct ManualUpdateLodProfile(ManualUpdateLodMode lodMode, ManualUpdateDistanceSource distanceSource, ManualUpdateLodBand[] bands, bool forceUpdateOnTierUpgrade, int refreshDistanceFrameInterval, bool useSpatialTileRefresh = false)
{
	public static readonly ManualUpdateLodProfile Disabled = new ManualUpdateLodProfile(ManualUpdateLodMode.Disabled, ManualUpdateDistanceSource.None, null, forceUpdateOnTierUpgrade: false, 0);

	public ManualUpdateLodMode LodMode = lodMode;

	public ManualUpdateDistanceSource DistanceSource = distanceSource;

	public ManualUpdateLodBand[] Bands = bands ?? Array.Empty<ManualUpdateLodBand>();

	public bool ForceUpdateOnTierUpgrade = forceUpdateOnTierUpgrade;

	public int RefreshDistanceFrameInterval = refreshDistanceFrameInterval;

	public bool UseSpatialTileRefresh = useSpatialTileRefresh;
}
