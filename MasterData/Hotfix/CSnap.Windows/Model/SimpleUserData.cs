using CSnap.Client;
using UnityEngine;

namespace Model;

public struct SimpleUserData
{
	public uint userId;

	private string userName;

	private int level;

	public UserHead head;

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
			level = value;
			PlayerPrefs.SetInt("XGame_UserLevel", level);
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
