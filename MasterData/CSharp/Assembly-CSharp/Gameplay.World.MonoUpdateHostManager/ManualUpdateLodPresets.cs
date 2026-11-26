namespace Gameplay.World.MonoUpdateHostManager;

public static class ManualUpdateLodPresets
{
	private static readonly ManualUpdateLodProfile s_effectDefault = new ManualUpdateLodProfile(ManualUpdateLodMode.DistanceBand, ManualUpdateDistanceSource.CameraDistance, new ManualUpdateLodBand[4]
	{
		new ManualUpdateLodBand(8f, 1),
		new ManualUpdateLodBand(20f, 2),
		new ManualUpdateLodBand(40f, 4),
		new ManualUpdateLodBand(80f, 8)
	}, forceUpdateOnTierUpgrade: true, 5);

	private static readonly ManualUpdateLodProfile s_floatRock = new ManualUpdateLodProfile(ManualUpdateLodMode.DistanceBand, ManualUpdateDistanceSource.CameraDistance, new ManualUpdateLodBand[4]
	{
		new ManualUpdateLodBand(25f, 1),
		new ManualUpdateLodBand(40f, 2),
		new ManualUpdateLodBand(80f, 4),
		new ManualUpdateLodBand(120f, 8)
	}, forceUpdateOnTierUpgrade: true, 5);

	private static readonly ManualUpdateLodProfile s_renderDefault = new ManualUpdateLodProfile(ManualUpdateLodMode.DistanceBand, ManualUpdateDistanceSource.CameraDistance, new ManualUpdateLodBand[4]
	{
		new ManualUpdateLodBand(10f, 1),
		new ManualUpdateLodBand(25f, 2),
		new ManualUpdateLodBand(50f, 4),
		new ManualUpdateLodBand(100f, 8)
	}, forceUpdateOnTierUpgrade: true, 10);

	private static readonly ManualUpdateLodProfile s_worldUnitDefault = new ManualUpdateLodProfile(ManualUpdateLodMode.DistanceBand, ManualUpdateDistanceSource.EntityAoi2D, new ManualUpdateLodBand[4]
	{
		new ManualUpdateLodBand(15f, 1),
		new ManualUpdateLodBand(30f, 2),
		new ManualUpdateLodBand(60f, 4),
		new ManualUpdateLodBand(120f, 8)
	}, forceUpdateOnTierUpgrade: true, 10);

	private static readonly ManualUpdateLodProfile s_screenRateAvatar = new ManualUpdateLodProfile(ManualUpdateLodMode.ScreenRateBand, ManualUpdateDistanceSource.CameraScreenRate, new ManualUpdateLodBand[4]
	{
		new ManualUpdateLodBand(0.15f, 1),
		new ManualUpdateLodBand(0.06f, 2),
		new ManualUpdateLodBand(0.02f, 4),
		new ManualUpdateLodBand(0.005f, 8)
	}, forceUpdateOnTierUpgrade: true, 10);

	private static readonly ManualUpdateLodProfile s_effectStaticScene = new ManualUpdateLodProfile(ManualUpdateLodMode.DistanceBand, ManualUpdateDistanceSource.CameraDistance, new ManualUpdateLodBand[7]
	{
		new ManualUpdateLodBand(8f, 1),
		new ManualUpdateLodBand(20f, 2),
		new ManualUpdateLodBand(40f, 4, ManualUpdateLodTier.Reduced),
		new ManualUpdateLodBand(80f, 8, ManualUpdateLodTier.Reduced),
		new ManualUpdateLodBand(500f, 16, ManualUpdateLodTier.Reduced),
		new ManualUpdateLodBand(1064f, 16, ManualUpdateLodTier.Dormant),
		new ManualUpdateLodBand(float.PositiveInfinity, 1, ManualUpdateLodTier.HardSleep)
	}, forceUpdateOnTierUpgrade: true, 5, useSpatialTileRefresh: true);

	public static ManualUpdateLodProfile Resolve(ManualUpdateLodPreset preset)
	{
		return preset switch
		{
			ManualUpdateLodPreset.EffectDefault => s_effectDefault, 
			ManualUpdateLodPreset.RenderDefault => s_renderDefault, 
			ManualUpdateLodPreset.ScreenRateAvatar => s_screenRateAvatar, 
			ManualUpdateLodPreset.WorldUnitDefault => s_worldUnitDefault, 
			ManualUpdateLodPreset.FloatRock => s_floatRock, 
			ManualUpdateLodPreset.EffectStaticScene => s_effectStaticScene, 
			_ => ManualUpdateLodProfile.Disabled, 
		};
	}
}
