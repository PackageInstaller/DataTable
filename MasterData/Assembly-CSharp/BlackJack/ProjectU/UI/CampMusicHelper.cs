using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CampMusicHelper
{
	public static bool PlayCampMusic(int _1)
	{
		return PlayCampMusic(ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(_1));
	}

	public static bool PlayCampMusic(ConfigDataCampMusicInfo _1)
	{
		if (_1 == null)
		{
			return false;
		}
		if (_1.ID == 0)
		{
			ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(CommonLogicUtil.GetCurCampId());
			if (configDataCampInfo != null)
			{
				if (configDataCampInfo.WPBGMSetting.Count > 0)
				{
					for (int num = configDataCampInfo.WPBGMSetting.Count - 1; num >= 0; num--)
					{
						if (GameStaticVar.gamePlayer._0024LrD(configDataCampInfo.WPBGMSetting.get_Item(num).WPID) && !string.IsNullOrEmpty(configDataCampInfo.WPBGMSetting.get_Item(num).BGM))
						{
							AudioPlayUtility.PlayBackGroundMusic(configDataCampInfo.WPBGMSetting.get_Item(num).BGM);
							return true;
						}
					}
				}
				if (!string.IsNullOrEmpty(configDataCampInfo.Bgm))
				{
					AudioPlayUtility.PlayBackGroundMusic(configDataCampInfo.Bgm);
					return true;
				}
			}
		}
		else if (!string.IsNullOrEmpty(_1.MusicAssetPath))
		{
			AudioPlayUtility.PlayBackGroundMusic(_1.MusicAssetPath);
			return true;
		}
		return false;
	}

	public static bool IsCampMusicUnlock(int _1)
	{
		return GameStaticVar.gamePlayer._0024bGD(_1);
	}

	public static string GetLocName(this ConfigDataCampMusicInfo _1)
	{
		if (_1 != null)
		{
			return ConfigDataUtils._0024kGb(_1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocTypeName(CampMusicType _1)
	{
		ConfigDataCampMusicCategoryInfo configDataCampMusicCategoryInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicCategoryInfo((int)_1);
		if (configDataCampMusicCategoryInfo != null)
		{
			return ConfigDataUtils._0024kGb(configDataCampMusicCategoryInfo.NameStrKey);
		}
		return string.Empty;
	}

	public static int GetCurrentCampMusicId()
	{
		return GameStaticVar.gamePlayer._0024BGD();
	}
}
