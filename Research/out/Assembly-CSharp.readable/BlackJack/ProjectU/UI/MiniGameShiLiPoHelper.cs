using System.Collections.Generic;
using System.Linq;
using BlackJack.BJFramework.Runtime;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.PlayerContext;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class MiniGameShiLiPoHelper
{
	public static void UpdateXianJianShiLiPoChallengeRedPoint()
	{
		bool flag = IsNeedShowRedPointShiLipoChallenge();
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_SMALLGAME_CHALLENGE, flag ? 1 : 0);
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_GAOHUANGJUN_MINIGAME_CHALLENGE, flag ? 1 : 0);
	}

	public static bool IsNeedShowRedPointShiLipoChallenge()
	{
		bool result = false;
		foreach (ILBGamePlayerProcessingMissionBase item in (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024nyD(MissionType.MissionType_ShilipoGame).ToList())
		{
			if (item._0024ije())
			{
				result = true;
				break;
			}
		}
		return result;
	}

	public static void UpdateShiLiPoIconRedPoint()
	{
		bool flag = false;
		int num = (GameManager.Instance.PlayerContext as ProjectUPlayerContext).GamePlayer._0024dBe();
		flag = ConfigDataLoader.Instance.GetConfigDataConfigableConst(323).Value > num;
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_XIANJIAN_SMALLGAME_CANPLAY, flag ? 1 : 0);
	}

	public static List<ConfigDataXianJianGenerateBuff> GetGenerateBuffRulesByActivity(int p1)
	{
		List<ConfigDataXianJianGenerateBuff> list = new List<ConfigDataXianJianGenerateBuff>();
		foreach (ConfigDataXianJianGenerateBuff value in ConfigDataLoader.Instance.GetAllConfigDataXianJianGenerateBuff().Values)
		{
			if (value.Group == p1)
			{
				list.Add(value);
			}
		}
		return list;
	}

	public static Dictionary<int, ConfigDataXianJianGenerateEnemy> GetGenerateEnemyRule(int p1)
	{
		Dictionary<int, ConfigDataXianJianGenerateEnemy> dictionary = new Dictionary<int, ConfigDataXianJianGenerateEnemy>();
		foreach (ConfigDataXianJianGenerateEnemy value in ConfigDataLoader.Instance.GetAllConfigDataXianJianGenerateEnemy().Values)
		{
			if (value.Group == p1)
			{
				dictionary.Add(value.ID, value);
			}
		}
		return dictionary;
	}

	public static bool IsMiniGameOpen()
	{
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_ShiLiPoGame) || !UIUtility.CheckFunctionOpen(GameFunctionType.GameFunctionType_ShilipoMiniGame))
		{
			return false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_ShilipoGame);
		if (iLBOperationalActivityBase == null)
		{
			Debug.Log("game is null");
			return false;
		}
		if (iLBOperationalActivityBase._0024Kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			return !iLBOperationalActivityBase._0024jke(GameStaticVar.playerContext.GetCurrServerTime());
		}
		return false;
	}
}
