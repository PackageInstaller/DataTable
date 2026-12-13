using BlackJack.ConfigData;
using BlackJack.ProjectU.Battle;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class BotGameAssistUIUtil
{
	public static bool IsFuncOpen(bool _1 = false)
	{
		if (Singleton<BattleManager>.HasInstance && BattleStaticVar.IsReviewBattle)
		{
			return false;
		}
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_BotGameAssistance, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_BotGameAssistance);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_BotGameAssist, _1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_BotGameAssistance);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		return result;
	}

	public static ILBOperationalActivityBase GetActivityInfo()
	{
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_BotGameAssistance);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return null;
		}
		return iLBOperationalActivityBase;
	}

	public static bool UpdateRedPoint(bool _1 = false)
	{
		if (!IsFuncOpen())
		{
			return false;
		}
		if (_1)
		{
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BotGameAssist, 0);
			return false;
		}
		bool flag = true;
		int _2 = 0;
		GameStaticVar.gamePlayer._0024Zzd(GameFunctionType.GameFunctionType_BotGameAssistance, 0, out _2);
		ILBOperationalActivityBase activityInfo = GetActivityInfo();
		if (_2 == activityInfo._0024pIe())
		{
			flag = false;
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_BotGameAssist, flag ? 1 : 0);
		return flag;
	}
}
