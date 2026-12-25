using System.Linq;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.UI;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU;

public static class HomeBGMHelper
{
	public static bool PlayHomeBGM()
	{
		int p = GameStaticVar.gamePlayer._0024kce();
		Debug.Log("PlayHomeBGM: id " + p);
		return PlayBGM(p);
	}

	public static bool PlayBGM(int p1)
	{
		return PlayBGM(ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(p1));
	}

	public static bool PlayBGM(ConfigDataBgmSongInfo p1)
	{
		if (p1 != null && !string.IsNullOrEmpty(p1.MusicRes))
		{
			AudioPlayUtility.PlayBackGroundMusic(p1.MusicRes);
			return true;
		}
		return false;
	}

	public static bool IsBGMUnlock(ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			return GameStaticVar.gamePlayer._0024Ice().Contains(p1.ID);
		}
		return false;
	}

	public static void ShowTip1()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeBGMLoc01);
	}

	public static string GetLocName(this ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameLocKey);
		}
		return string.Empty;
	}

	public static string GetLocSinger(this ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DetailSingerLoc);
		}
		return string.Empty;
	}

	public static string GetLocCompose(this ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DetailComposeLoc);
		}
		return string.Empty;
	}

	public static string GetLocHero(this ConfigDataBgmSongInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.DetailHeroLoc);
		}
		return string.Empty;
	}
}
