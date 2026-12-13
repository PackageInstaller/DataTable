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
		int num = GameStaticVar.gamePlayer._0024QVD();
		Debug.Log("PlayHomeBGM: id " + num);
		return PlayBGM(num);
	}

	public static bool PlayBGM(int _1)
	{
		return PlayBGM(ConfigDataLoader.Instance.GetConfigDataBgmSongInfo(_1));
	}

	public static bool PlayBGM(ConfigDataBgmSongInfo _1)
	{
		if (_1 != null && !string.IsNullOrEmpty(_1.MusicRes))
		{
			AudioPlayUtility.PlayBackGroundMusic(_1.MusicRes);
			return true;
		}
		return false;
	}

	public static bool IsBGMUnlock(ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			return GameStaticVar.gamePlayer._0024pVD().Contains(_1.ID);
		}
		return false;
	}

	public static void ShowTip1()
	{
		TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_HomeBGMLoc01);
	}

	public static string GetLocName(this ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameLocKey);
		}
		return string.Empty;
	}

	public static string GetLocSinger(this ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.DetailSingerLoc);
		}
		return string.Empty;
	}

	public static string GetLocCompose(this ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.DetailComposeLoc);
		}
		return string.Empty;
	}

	public static string GetLocHero(this ConfigDataBgmSongInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.DetailHeroLoc);
		}
		return string.Empty;
	}
}
