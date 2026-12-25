using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class BotGameAssistUIUtil
{
	public static bool IsFuncOpen(bool p1 = false)
	{
		if (Singleton<BattleManager>.HasInstance && BattleStaticVar.IsReviewBattle)
		{
			return false;
		}
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_BotGameAssistance, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BotGameAssistance);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BotGameAssist, p1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BotGameAssistance);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_BotGameAssistance);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return null;
		}
		return iLBOperationalActivityBase;
	}

	public static bool UpdateRedPoint(bool p1 = false)
	{
		if (!IsFuncOpen())
		{
			return false;
		}
		if (p1)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BotGameAssist, 0);
			return false;
		}
		bool flag = true;
		int p2 = 0;
		GameStaticVar.gamePlayer._0024BAD(GameFunctionType.GameFunctionType_BotGameAssistance, 0, out p2);
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (p2 == activityInfo._0024eke())
		{
			flag = false;
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_BotGameAssist, flag ? 1 : 0);
		return flag;
	}
}
