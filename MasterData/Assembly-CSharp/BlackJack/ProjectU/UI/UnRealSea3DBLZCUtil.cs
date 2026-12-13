using System.Collections.Generic;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;

namespace BlackJack.ProjectU.UI;

public class UnRealSea3DBLZCUtil
{
	public static bool IsPermanentSetting(int _1)
	{
		ConfigDataTianDiCollectXunTianJiInfo configDataTianDiCollectXunTianJiInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectXunTianJiInfo(_1);
		ConfigDataTianDiCollectGodDemonStoryInfo configDataTianDiCollectGodDemonStoryInfo = ConfigDataLoader.Instance.GetConfigDataTianDiCollectGodDemonStoryInfo(_1);
		if (configDataTianDiCollectXunTianJiInfo == null)
		{
			return configDataTianDiCollectGodDemonStoryInfo != null;
		}
		return true;
	}

	public static bool HaveRedMark(int _1)
	{
		if (HaveNewsRedMark(_1))
		{
			return true;
		}
		if (HaveVoiceRedMark(_1))
		{
			return true;
		}
		if (HaveStoreRedPoint(_1))
		{
			return true;
		}
		return false;
	}

	public static bool HaveVoiceRedMark(int _1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(_1))
		{
			return false;
		}
		int _2 = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, _1, out _2);
		return GetServerUnlockNum(_1) > _2;
	}

	public static void UpdateVoiceLocalData(int _1)
	{
		int _2 = 0;
		int num = 0;
		GameStaticVar.gamePlayer._0024PUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, _1, out _2);
		num = GetServerUnlockNum(_1);
		if (_2 != num)
		{
			GameStaticVar.gamePlayer._0024pUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, _1);
			GameStaticVar.gamePlayer._0024OUd(GameFunctionType.GameFunctionType_UnrealSeaAnniversary, _1, num);
		}
	}

	public static int GetServerUnlockNum(int _1)
	{
		int num = 0;
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaAnniversaryExtInfo != null)
		{
			foreach (int voiceId in configDataUnrealSeaAnniversaryExtInfo.VoiceIds)
			{
				bool flag = GameStaticVar.gamePlayer._0024iuD(voiceId);
				num += (flag ? 1 : 0);
			}
		}
		return num;
	}

	public static bool HaveNewsRedMark(int _1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(_1))
		{
			return false;
		}
		int unrealSeaSettingIdByActivityId = ULRCollectLevelUtils.GetUnrealSeaSettingIdByActivityId(_1);
		ConfigDataUnrealSeaAnniversaryExtInfo configDataUnrealSeaAnniversaryExtInfo = ConfigDataLoader.Instance.GetConfigDataUnrealSeaAnniversaryExtInfo(unrealSeaSettingIdByActivityId);
		if (configDataUnrealSeaAnniversaryExtInfo != null)
		{
			foreach (int newsId in configDataUnrealSeaAnniversaryExtInfo.NewsIds)
			{
				if (GameStaticVar.gamePlayer._0024fuD(_1, newsId, out var _))
				{
					return true;
				}
			}
		}
		return false;
	}

	public static bool HaveStoreRedPoint(int _1)
	{
		if (!UnRealSea3DBLZCMainUITask.IsUnrealSeaSettingOpen(_1))
		{
			return false;
		}
		return StrangeMazeUtil.HasExchangeNewGood(_1);
	}

	public static int GetUnlockVoiceId(int _1)
	{
		foreach (KeyValuePair<int, ConfigDataUnrealSeaAnniversaryVoiceInfo> item in ConfigDataLoader.Instance.GetAllConfigDataUnrealSeaAnniversaryVoiceInfo())
		{
			if (item.Value.UnlockActionId == _1)
			{
				return item.Key;
			}
		}
		return 0;
	}
}
