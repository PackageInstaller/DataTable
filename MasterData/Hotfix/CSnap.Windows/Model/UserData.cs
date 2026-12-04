using System.Collections.Generic;
using CSnap.Client;
using UnityEngine;

namespace Model;

public struct UserData
{
	public uint userId;

	private string userName;

	public string signature;

	private int level;

	public UserHead head;

	public int serverId;

	public string serverName;

	public string accountId;

	public long exp;

	public int ExploreExp;

	public int ExploreLevel;

	public bool bPHProhibit;

	public RoleSkinShow[] arySkinShow;

	private List<int> _hasGainedExploreLevel;

	public List<int> HasGainedExploreLevel
	{
		get
		{
			if (_hasGainedExploreLevel == null)
			{
				_hasGainedExploreLevel = new List<int>();
			}
			return _hasGainedExploreLevel;
		}
	}

	public string UserName
	{
		get
		{
			if (userId == 0)
			{
				return PlayerPrefs.GetString("XGame_UserName");
			}
			return userName;
		}
		set
		{
			userName = UIUtils.ClientDisplayUserName(value);
			PlayerPrefs.SetString("XGame_UserName", userName);
		}
	}

	public int Level
	{
		get
		{
			if (userId == 0)
			{
				return PlayerPrefs.GetInt("XGame_UserLevel");
			}
			return level;
		}
		set
		{
			if (level != value)
			{
				level = value;
				ModelFacade4All.GetModel<ModelRedDot>().MarkRedDotUnitDirty(eRedDotUnit.AccountLevelReward);
				PlayerPrefs.SetInt("XGame_UserLevel", level);
			}
		}
	}

	public string GetDataAnalyticsUserName()
	{
		return userName;
	}

	public int GetDataAnalyticsUserLevel()
	{
		return level;
	}
}
