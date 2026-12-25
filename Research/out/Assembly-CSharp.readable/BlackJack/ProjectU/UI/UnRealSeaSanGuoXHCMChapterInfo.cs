using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class UnRealSeaSanGuoXHCMChapterInfo
{
	public int SettingId;

	public int ChapterId;

	public bool IsCompletedEx;

	private List<int> m_levelIdList = new List<int>();

	public int PreferredLevelId { get; set; }

	public bool IsCompleted => GameStaticVar.gamePlayer._0024Qae(ChapterId);

	public bool IsDialgueChapter
	{
		get
		{
			ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(ChapterId);
			if (configDataUnrealSeaInfo == null)
			{
				return false;
			}
			return configDataUnrealSeaInfo.DialogSectionId > 0;
		}
	}

	public ConfigDataUnrealSeaInfo ConfigData => ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(ChapterId);

	public List<int> LevelIdList
	{
		get
		{
			if (m_levelIdList.Count == 0)
			{
				ConfigDataUnrealSeaInfo configDataUnrealSeaInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaInfo(ChapterId);
				if (configDataUnrealSeaInfo == null)
				{
					return m_levelIdList;
				}
				ConfigDataUnrealSeaBattleSectionInfo configDataUnrealSeaBattleSectionInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaBattleSectionInfo(configDataUnrealSeaInfo.BattleSectionId);
				if (configDataUnrealSeaBattleSectionInfo == null)
				{
					return m_levelIdList;
				}
				int num = configDataUnrealSeaBattleSectionInfo.StartLevel;
				while (num > 0)
				{
					ConfigDataUnrealSeaLevelInfo configDataUnrealSeaLevelInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaLevelInfo(num);
					if (configDataUnrealSeaLevelInfo == null)
					{
						break;
					}
					m_levelIdList.Add(num);
					num = ((configDataUnrealSeaLevelInfo.Next > configDataUnrealSeaLevelInfo.ID) ? configDataUnrealSeaLevelInfo.Next : 0);
				}
			}
			return m_levelIdList;
		}
	}

	public bool IsUnlocked(out int p1)
	{
		ConfigDataUnrealSeaSetting configDataUnrealSeaSetting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(SettingId);
		return GameStaticVar.gamePlayer._0024Rae(configDataUnrealSeaSetting.ActivityID, ChapterId, out p1);
	}

	public int GetShowLevelID()
	{
		List<int> levelIdList = LevelIdList;
		if (PreferredLevelId > 0 && levelIdList.Contains(PreferredLevelId))
		{
			return PreferredLevelId;
		}
		foreach (int item in levelIdList)
		{
			if (!GameStaticVar.gamePlayer._0024qae(item))
			{
				return item;
			}
		}
		if (levelIdList.Count <= 0)
		{
			return 0;
		}
		return LevelIdList.get_Item(0);
	}

	public bool IsCompleteFirstLevel()
	{
		if (LevelIdList.Count == 0)
		{
			return false;
		}
		return GameStaticVar.gamePlayer._0024qae(LevelIdList.get_Item(0));
	}
}
