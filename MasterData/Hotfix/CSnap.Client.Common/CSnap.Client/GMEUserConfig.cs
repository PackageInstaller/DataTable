using GME;
using UnityEngine;

namespace CSnap.Client;

internal class GMEUserConfig
{
	private static string g_APPID = "1600095925";

	private static string g_APPKEY = "d79eeac392b465444b790106b550b58ed705b0011db79d32dd8d2d65f95c1dc0";

	private static string strRoomID = "None";

	public static string GetExperientialAppID()
	{
		return GetAppID();
	}

	public static string GetExperientialauthkey()
	{
		return GetAuthKey();
	}

	public static bool GetTestEnv()
	{
		return PlayerPrefs.GetInt("TestEnv", 0) != 0;
	}

	public static string GetDefaultAppID()
	{
		return g_APPID;
	}

	public static string GetDefaultAuthKey()
	{
		return g_APPKEY;
	}

	public static string GetAppID()
	{
		return PlayerPrefs.GetString("AppID", g_APPID);
	}

	public static string GetAuthKey()
	{
		return PlayerPrefs.GetString("AuthKey", g_APPKEY);
	}

	public static string GetAdvParamConfig()
	{
		return PlayerPrefs.GetString("AdvParamConfig", "");
	}

	public static void SetAdvParamConfig(string config)
	{
		PlayerPrefs.SetString("AdvParamConfig", config);
	}

	public static void SetMaxLogCount(string maxLogCount)
	{
		PlayerPrefs.SetString("MaxLogCount", maxLogCount);
	}

	public static void SetAuthKey(string AuthKey)
	{
		PlayerPrefs.SetString("AuthKey", AuthKey);
	}

	public static void SetAppID(string appID)
	{
		PlayerPrefs.SetString("AppID", appID);
	}

	public static string GetUserID()
	{
		return PlayerPrefs.GetString("UserID", Random.Range(1, 10000).ToString());
	}

	public static void SetUserID(string userID)
	{
		PlayerPrefs.SetString("UserID", userID);
	}

	public static string GetRoomID()
	{
		return PlayerPrefs.GetString("strRoomID", "None");
	}

	public static void SetRoomID(string roomID)
	{
		PlayerPrefs.SetString("strRoomID", roomID);
	}

	public static ITMGRoomType GetRoomType()
	{
		return (ITMGRoomType)PlayerPrefs.GetInt("RoomType", 1);
	}

	public static void SetRoomType(ITMGRoomType roomtype)
	{
		PlayerPrefs.SetInt("RoomType", (int)roomtype);
	}

	public static string GetAuthBuffer(string sdkAppID, string roomID, string userID, string authKey)
	{
		return QAVAuthBuffer.GenAuthBuffer(int.Parse(sdkAppID), roomID, userID, authKey);
	}

	public static void SetAudioRole(int AudioRole)
	{
		PlayerPrefs.SetInt("AudioRole", AudioRole);
	}

	public static int GetAudioRole()
	{
		return PlayerPrefs.GetInt("AudioRole", 0);
	}

	public static void SetTeamID(string teamID)
	{
		PlayerPrefs.SetString("TeamID", teamID);
	}

	public static string GetTeamID()
	{
		return PlayerPrefs.GetString("TeamID", "");
	}

	public static void SetTeamMode(string teamMode)
	{
		PlayerPrefs.SetString("TeamMode", teamMode);
	}

	public static string GetTeamMode()
	{
		return PlayerPrefs.GetString("TeamMode", "");
	}
}
