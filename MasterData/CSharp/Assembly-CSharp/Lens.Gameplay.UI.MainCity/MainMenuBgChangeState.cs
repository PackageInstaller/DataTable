using Lens.Framework.Utility;
using Lens.Gameplay.Modules.Azur;

namespace Lens.Gameplay.UI.MainCity;

public static class MainMenuBgChangeState
{
	private const string PrefsKeySuffix = "MainMenuBg_CurrentTab";

	private static string PrefsKey => string.Format("{0}_{1}", AzurWorld.playerMgr.myPlayerId, "MainMenuBg_CurrentTab");

	public static EMainMenuBgTabType CurrentTab
	{
		get
		{
			return ClampTab(PlayerPrefsUtility.GetInt(PrefsKey, 0, forceNoEncrypt: true));
		}
		set
		{
			PlayerPrefsUtility.SetInt(PrefsKey, (int)value, forceNoEncrypt: true);
			PlayerPrefsUtility.Save();
		}
	}

	public static EMainMenuBgTabType ClampTab(int v)
	{
		if (v < 0 || v > 2)
		{
			return EMainMenuBgTabType.Default;
		}
		return (EMainMenuBgTabType)v;
	}
}
