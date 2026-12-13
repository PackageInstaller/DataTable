using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;

namespace BlackJack.ProjectU.UI;

public static class TianLuNaCaiHelper
{
	public static void UpdateTianLuNaCaiChallengeRedPoint()
	{
		bool flag = IsNeedShowRedPointTianLuNaCaiChallenge();
		Debug.Log("是否有任务奖励：" + flag);
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_TIANLUNACAI_ACHIEVEMENT, flag ? 1 : 0);
	}

	public static bool IsNeedShowRedPointTianLuNaCaiChallenge()
	{
		bool result = false;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_SpringFestivalMakeMoneyInfo).ToList())
		{
			if (item._0024tHe())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static bool IsNeedShowRedPointGameEntry()
	{
		if (!((GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_SpringFestivalMakeMoney) is ILBSpringFestivalMakeMoneyOperationalActivityBase iLBSpringFestivalMakeMoneyOperationalActivityBase))
		{
			return false;
		}
		ConfigDataSpringFestivalInfo configDataSpringFestivalInfo = ConfigDataLoader.Instance.GetConfigDataSpringFestivalInfo(iLBSpringFestivalMakeMoneyOperationalActivityBase._0024Nje());
		if (configDataSpringFestivalInfo == null)
		{
			return false;
		}
		int num = iLBSpringFestivalMakeMoneyOperationalActivityBase._0024pje();
		return configDataSpringFestivalInfo.PlayMakeMoneyCount > num;
	}

	public static bool IsNeedShowEntryRedPoint()
	{
		if (!IsNeedShowRedPointTianLuNaCaiChallenge())
		{
			return IsNeedShowRedPointGameEntry();
		}
		return true;
	}

	public static void UpdateTianLuNaCaiIconRedPoint()
	{
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_SPRINGFESTIVAL_TIANLUNACAI_CANPLAY, IsNeedShowRedPointGameEntry() ? 1 : 0);
	}
}
