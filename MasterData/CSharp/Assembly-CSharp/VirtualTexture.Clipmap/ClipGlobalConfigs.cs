namespace VirtualTexture.Clipmap;

public static class ClipGlobalConfigs
{
	public static bool IsMobile;

	public static bool MobileUseAtlas;

	public static bool EffectiveUseAtlas(bool useAtlas)
	{
		if (!IsMobile)
		{
			return useAtlas;
		}
		if (useAtlas)
		{
			return MobileUseAtlas;
		}
		return false;
	}
}
