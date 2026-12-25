using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class CampMusicHelper
{
	public static bool PlayCampMusic(int p1)
	{
		return PlayCampMusic(ConfigDataLoader.Instance.GetConfigDataCampMusicInfo(p1));
	}

	public static bool PlayCampMusic(ConfigDataCampMusicInfo p1)
	{
		if (p1 == null)
		{
			return false;
		}
		if (p1.ID == 0)
		{
			ConfigDataCampInfo configDataCampInfo = ConfigDataLoader.Instance.GetConfigDataCampInfo(CommonLogicUtil.GetCurCampId());
			if (configDataCampInfo != null)
			{
				if (configDataCampInfo.WPBGMSetting.Count > 0)
				{
					for (int num = configDataCampInfo.WPBGMSetting.Count - 1; num >= 0; num--)
					{
						if (GameStaticVar.gamePlayer._0024fXD(configDataCampInfo.WPBGMSetting.get_Item(num).WPID) && !string.IsNullOrEmpty(configDataCampInfo.WPBGMSetting.get_Item(num).BGM))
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
		else if (!string.IsNullOrEmpty(p1.MusicAssetPath))
		{
			AudioPlayUtility.PlayBackGroundMusic(p1.MusicAssetPath);
			return true;
		}
		return false;
	}

	public static bool IsCampMusicUnlock(int p1)
	{
		return GameStaticVar.gamePlayer._0024BMD(p1);
	}

	public static string GetLocName(this ConfigDataCampMusicInfo p1)
	{
		if (p1 != null)
		{
			return ConfigDataUtils._0024Shb(p1.NameStrKey);
		}
		return string.Empty;
	}

	public static string GetLocTypeName(CampMusicType p1)
	{
		ConfigDataCampMusicCategoryInfo configDataCampMusicCategoryInfo = ConfigDataLoader.Instance.GetConfigDataCampMusicCategoryInfo((int)p1);
		if (configDataCampMusicCategoryInfo != null)
		{
			return ConfigDataUtils._0024Shb(configDataCampMusicCategoryInfo.NameStrKey);
		}
		return string.Empty;
	}

	public static int GetCurrentCampMusicId()
	{
		return GameStaticVar.gamePlayer._0024cMD();
	}
}
