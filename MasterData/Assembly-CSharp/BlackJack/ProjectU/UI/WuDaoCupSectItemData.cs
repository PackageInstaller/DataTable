using BlackJack.ConfigData;

namespace BlackJack.ProjectU.UI;

public class WuDaoCupSectItemData
{
	public int EntryId;

	public ConfigDataWuDaoCupSectInfo SectConfig;

	public ConfigDataWuDaoCupLevelInfo LevelConfig;

	public WuDaoCupSectStatus Status;

	public bool IsChallenge;

	public bool IsFinished;

	public bool IsLocked;

	public bool CanSweep;

	public int ChampionCharId;

	public int SectId
	{
		get
		{
			if (SectConfig == null)
			{
				return 0;
			}
			return SectConfig.ID;
		}
	}
}
