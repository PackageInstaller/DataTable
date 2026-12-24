namespace VGame.ModelView.Profile.PlatformPerformance
{
	[Flags]
	public enum SuperResolutionPlatformMask : byte
	{
		None = 0,
		PC = 1,
		Android = 2,
		iOS = 4
	}
}
