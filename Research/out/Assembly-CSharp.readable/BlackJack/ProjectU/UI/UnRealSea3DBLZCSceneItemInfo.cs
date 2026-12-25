using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCSceneItemInfo
{
	public const string SeaInfoPrex = "gq";

	public const string NewsPrex = "cw";

	public const string ActionPrex = "hd";

	public const string TagStateName_Unlock = "unlock";

	public const string TagStateName_Lock = "lock";

	public const string TagStateName_Complete = "complete";

	public const string TagStateName_Interaction = "interaction";

	public const string TagStateName_unlockOpen = "unlockOpen";

	public UnRealSea3DBLZCSceneItemType ItemType;

	public int ConfigID;

	public int UnrealSeaSettingID;

	public bool IsPrevCompleted;

	public bool IsFirstSeaCnf;

	private ConfigDataUnrealSeaSetting m_setting;

	public int ActivityID
	{
		get
		{
			if (m_setting == null)
			{
				m_setting = ConfigDataLoader.Instance.GetConfigDataUnrealSeaSetting(UnrealSeaSettingID);
			}
			if (m_setting == null)
			{
				return 0;
			}
			return m_setting.ActivityID;
		}
	}

	public string TagStateName
	{
		get
		{
			int p;
			if (ItemType == UnRealSea3DBLZCSceneItemType.SeaInfo)
			{
				if (GameStaticVar.gamePlayer._0024Qae(ConfigID))
				{
					return "complete";
				}
				if (!GameStaticVar.gamePlayer._0024Rae(ActivityID, ConfigID, out p))
				{
					return "lock";
				}
				return "unlock";
			}
			if (ItemType == UnRealSea3DBLZCSceneItemType.News)
			{
				if (!GameStaticVar.gamePlayer._0024yae(ActivityID, ConfigID, out p))
				{
					if (p == 7323)
					{
						return "complete";
					}
					return "lock";
				}
				return "unlock";
			}
			if (ItemType == UnRealSea3DBLZCSceneItemType.Action)
			{
				if (!GameStaticVar.gamePlayer._0024zae(ActivityID, ConfigID, out p))
				{
					if (p == 7326)
					{
						return "complete";
					}
					return "lock";
				}
				return "unlock";
			}
			return string.Empty;
		}
	}

	public bool IsSceneVisible()
	{
		if (ItemType == UnRealSea3DBLZCSceneItemType.Action)
		{
			return TagStateName != "complete";
		}
		return true;
	}

	public bool IsTagVisible()
	{
		string tagStateName = TagStateName;
		if (ItemType == UnRealSea3DBLZCSceneItemType.SeaInfo && tagStateName == "lock")
		{
			if (!IsPrevCompleted)
			{
				return IsFirstSeaCnf;
			}
			return true;
		}
		return true;
	}
}
