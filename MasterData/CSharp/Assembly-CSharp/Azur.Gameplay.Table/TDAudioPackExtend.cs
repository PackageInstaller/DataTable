namespace Azur.Gameplay.Table;

public static class TDAudioPackExtend
{
	public static string GetSfxName(this TDAudioPack audioPack, bool isMainControl)
	{
		if (!isMainControl)
		{
			return audioPack.sfxName3P;
		}
		return audioPack.sfxName;
	}
}
