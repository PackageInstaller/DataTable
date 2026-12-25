using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCUtil
{
	public static bool IsPermanentSetting(int p1)
	{
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(p1);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(p1);
		if (configDataTianDiCollectXunTianJiInfo == null)
		{
			return configDataTianDiCollectGodDemonStoryInfo != null;
		}
		return true;
	}

	public static bool HaveRedMark(int p1)
	{
		if (HaveNewsRedMark(p1))
		{
			return true;
		}
		if (HaveVoiceRedMark(p1))
		{
			return true;
		}
		if (HaveStoreRedPoint(p1))
		{
			return true;
		}
		return false;
	}

	public static bool HaveVoiceRedMark(int p1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(p1))
		{
			return false;
		}
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, p1, out p2);
		return GetServerUnlockNum(p1) > p2;
	}

	public static void UpdateVoiceLocalData(int p1)
	{
		int p2 = 0;
		int num = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, p1, out p2);
		num = GetServerUnlockNum(p1);
		if (p2 != num)
		{
			GameStaticVar.gamePlayer._0024bAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, p1);
			GameStaticVar.gamePlayer._0024AAD(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, p1, num);
		}
	}

	public static int GetServerUnlockNum(int p1)
	{
		int num = 0;
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaAnniversaryExtInfo != null)
		{
			foreach (int voiceId in configDataUnrealSeaAnniversaryExtInfo.VoiceIds)
			{
				bool flag = GameStaticVar.gamePlayer._0024BAe(voiceId);
				num += (flag ? 1 : 0);
			}
		}
		return num;
	}

	public static bool HaveNewsRedMark(int p1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(p1))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(p1);
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaAnniversaryExtInfo != null)
		{
			foreach (int newsId in configDataUnrealSeaAnniversaryExtInfo.NewsIds)
			{
				if (GameStaticVar.gamePlayer._0024Yae(p1, newsId, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HaveStoreRedPoint(int p1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(p1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(p1);
	}

	public static int GetUnlockVoiceId(int p1)
	{
		foreach (KeyValuePair<int, ConfigDataUnrealSeaAnniversaryVoiceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaAnniversaryVoiceInfo())
		{
			if (item.Value.UnlockActionId == p1)
			{
				return item.Key;
			}
		}
		return 0;
	}
}
