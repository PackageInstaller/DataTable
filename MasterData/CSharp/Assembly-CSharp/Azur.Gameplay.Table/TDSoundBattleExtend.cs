using UnityEngine;

namespace Azur.Gameplay.Table;

public static class TDSoundBattleExtend
{
	public static string GetVfxName(this TDSoundBattle td, bool isMainControl)
	{
		if (Application.isMobilePlatform && !isMainControl)
		{
			return null;
		}
		if (!isMainControl)
		{
			return td.sfxName3P;
		}
		return td.sfxName;
	}
}
