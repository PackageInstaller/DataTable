using Azur.Gameplay.Core;
using Azur.Gameplay.StatisticPoint;
using Lens.Gameplay.Modules.Azur;
using Lens.Gameplay.UI;
using MJUnionSDK;

namespace Lens.Gameplay.Managers;

public static class ShareManager
{
	public static void Share(int shareChannelId, MJSDKManager.ShareEnum shareEnum, string shareTitle, string shareDesc, string resourcePath, int isPlayerInfo)
	{
		if (shareChannelId != 0)
		{
			MJSDKManager.SdkShare(shareChannelId, shareEnum, shareTitle, shareDesc, resourcePath);
		}
		ReportShareStatistic(shareChannelId, shareEnum, isPlayerInfo);
	}

	private static void ReportShareStatistic(int shareChannelId, MJSDKManager.ShareEnum shareEnum, int isPlayerInfo)
	{
		if (AzurWorld.Instance != null && AzurWorld.Instance.inGame)
		{
			int curWorldId = AzurWorld.Instance.CurWorldId;
			int num = ((shareEnum != MJSDKManager.ShareEnum.Video) ? 1 : 2);
			int isFirstShare = GetIsFirstShare();
			VarList args = VarList.Get() < curWorldId < num < shareChannelId < isPlayerInfo < string.Empty < isFirstShare;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EShare, args);
		}
	}

	public static void ShareActivity(int activityId, int shareChannelId, MJSDKManager.ShareEnum shareEnum, string shareTitle, string shareDesc, string resourcePath, int isPlayerInfo)
	{
		if (shareChannelId != 0)
		{
			MJSDKManager.SdkShare(shareChannelId, shareEnum, shareTitle, shareDesc, resourcePath);
		}
		ReportShareActStatistic(activityId, shareChannelId, shareEnum, isPlayerInfo);
	}

	private static void ReportShareActStatistic(int actId, int shareChannelId, MJSDKManager.ShareEnum shareEnum, int isPlayerInfo)
	{
		if (AzurWorld.Instance != null && AzurWorld.Instance.inGame)
		{
			_ = 1;
			int isFirstShare = GetIsFirstShare();
			VarList args = VarList.Get() < shareChannelId < isPlayerInfo < actId < string.Empty < isFirstShare;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EShareActivity, args);
		}
	}

	public static void ShareGacha(int gacha_id, int shareChannelId, MJSDKManager.ShareEnum shareEnum, string shareTitle, string shareDesc, string resourcePath, int isPlayerInfo)
	{
		if (shareChannelId != 0)
		{
			MJSDKManager.SdkShare(shareChannelId, shareEnum, shareTitle, shareDesc, resourcePath);
		}
		ReportShareGachaStatistic(gacha_id, shareChannelId, shareEnum, isPlayerInfo);
	}

	private static void ReportShareGachaStatistic(int gacha_id, int shareChannelId, MJSDKManager.ShareEnum shareEnum, int isPlayerInfo)
	{
		if (AzurWorld.Instance != null && AzurWorld.Instance.inGame)
		{
			_ = 1;
			int isFirstShare = GetIsFirstShare();
			VarList args = VarList.Get() < shareChannelId < isPlayerInfo < gacha_id < string.Empty < isFirstShare;
			AzurWorld.StatisticPointMgr.Dispatch(EStatisticPointEvent.EShareGacha, args);
		}
	}

	private static int GetIsFirstShare()
	{
		if (GameEventStore.GetStore().GetFirstShareRewardType() != 0)
		{
			return 0;
		}
		return 1;
	}
}
