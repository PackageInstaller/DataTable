using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BlackJack.BJFramework.Runtime.UI;
using BlackJack.ConfigData;
using BlackJack.ProjectU.Common;
using BlackJack.ProjectU.Common.Components.Base;
using BlackJack.ProjectU.Utility;

namespace BlackJack.ProjectU.UI;

public static class RelicBattleMainUtil
{
	public static bool IsFuncOpen(bool p1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024dVD(GameFunctionType.GameFunctionType_RelicBattle, out var _))
		{
			if (p1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_RelicBattle);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_RelicBattle, p1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024zZD(OperationalActivityType.OperationalActivityType_RelicBattle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024kke(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (p1)
			{
				TipWindowUITask.ShowTipWindow(StringTableId.StringTableId_UnchartedActivityEnded);
			}
			result = false;
		}
		if (GetCurEntryId() == 0)
		{
			result = false;
		}
		return result;
	}

	public static void InitHistoryInfo()
	{
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024hAD();
		if (enumerable != null && enumerable.Any())
		{
			new RelicBattleHisEntryGetRankNetTask(enumerable.ToList()).Send(null);
		}
	}

	public static void UpdateRedMark()
	{
		int curEntryId = GetCurEntryId();
		if (curEntryId == 0)
		{
			Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_RelicBattle, 0);
			return;
		}
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024nyD(MissionType.MissionType_RelicBattle))
		{
			if (item._0024ije())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024yPb(RedPointSystem.E_UIList.E_MAIN_RelicBattle_Mission, num);
		List<int> p = null;
		GameStaticVar.gamePlayer._0024DAD(GameFunctionType.GameFunctionType_RelicBattle, curEntryId, out p);
		if (p == null)
		{
			p = new List<int>();
		}
		foreach (int levelId in GetEntryIInfo(curEntryId).Config.LevelIds)
		{
			bool flag = IsLevelUnlock(curEntryId, levelId) && !p.Contains(levelId);
			string p2 = string.Format(Singleton<RedPointSystem>.Instance._0024zPb(RedPointSystem.E_UIList.E_MAIN_RelicBattle_Level_ID), levelId);
			Singleton<RedPointSystem>.Instance._0024WPb(p2, flag ? 1 : 0);
		}
	}

	public static void SetLevelRead()
	{
		int curEntryId = GetCurEntryId();
		if (curEntryId == 0)
		{
			return;
		}
		List<int> list = new List<int>();
		foreach (int levelId in GetEntryIInfo(curEntryId).Config.LevelIds)
		{
			if (IsLevelUnlock(curEntryId, levelId))
			{
				list.Add(levelId);
			}
		}
		GameStaticVar.gamePlayer._0024dAD(GameFunctionType.GameFunctionType_RelicBattle, curEntryId);
		GameStaticVar.gamePlayer._0024CAD(GameFunctionType.GameFunctionType_RelicBattle, curEntryId, list);
	}

	public static int GetCurEntryId()
	{
		return GameStaticVar.gamePlayer._0024Gee()?.ID ?? 0;
	}

	public static int GetDifficulty()
	{
		int curEntryId = GetCurEntryId();
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(curEntryId);
		if (configDataRelicBattleEntryInfo == null)
		{
			return 0;
		}
		KeyValuePair<int, int> relicBattleDifficulty = LocalUserConfig.Instance.Data.RelicBattleDifficulty;
		if (relicBattleDifficulty.Key != curEntryId || !configDataRelicBattleEntryInfo.Difficuties.Contains(relicBattleDifficulty.Value))
		{
			int num = 0;
			int num2 = GameStaticVar.gamePlayer._0024wjD();
			num = configDataRelicBattleEntryInfo.Difficuties.get_Item(0);
			foreach (int difficuty in configDataRelicBattleEntryInfo.Difficuties)
			{
				if (num2 >= difficuty)
				{
					num = difficuty;
				}
			}
			LocalUserConfig.Instance.Data.RelicBattleDifficulty = new KeyValuePair<int, int>(curEntryId, num);
			LocalUserConfig.Instance.Save();
			return num;
		}
		return relicBattleDifficulty.Value;
	}

	public static void SetDifficulty(int p1)
	{
		int curEntryId = GetCurEntryId();
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(curEntryId);
		if (configDataRelicBattleEntryInfo != null && configDataRelicBattleEntryInfo.Difficuties.Contains(p1))
		{
			LocalUserConfig.Instance.Data.RelicBattleDifficulty = new KeyValuePair<int, int>(curEntryId, p1);
			LocalUserConfig.Instance.Save();
		}
	}

	public static RelicBattleEntryInfo GetEntryIInfo(int p1)
	{
		return GameStaticVar.gamePlayer._0024gee(p1);
	}

	public static RelicBattleLevelInfo GetLevelInfo(int p1, int p2)
	{
		RelicBattleEntryInfo entryIInfo = GetEntryIInfo(p1);
		if (entryIInfo == null)
		{
			return null;
		}
		if (!entryIInfo.LevelInfos.ContainsKey(p2))
		{
			return new RelicBattleLevelInfo(p2);
		}
		return entryIInfo.LevelInfos.get_Item(p2);
	}

	public static bool IsLevelUnlock(int p1, int p2)
	{
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(p2);
		RelicBattleLevelInfo levelInfo = GetLevelInfo(p1, configDataRelicBattleLevelInfo.PreLevelId);
		if (configDataRelicBattleLevelInfo.PreLevelId != 0)
		{
			return levelInfo?.FirstPass ?? false;
		}
		return true;
	}

	public static int GetRelicIdByDifficulty(int p1, int p2)
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(p1);
		if (configDataRelicBattleEntryInfo == null)
		{
			return 0;
		}
		int p3 = configDataRelicBattleEntryInfo.Difficuties.IndexOf(p2);
		int valueSafely = configDataRelicBattleEntryInfo.RelicIds.GetValueSafely(p3, 0);
		return ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(valueSafely)?.ID ?? 0;
	}

	public static string GetNumWithUnit(int p1, bool p2 = false, bool p3 = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (p1 < 10000)
		{
			stringBuilder.Append(p1);
		}
		else if (p1 < 100000000)
		{
			if (p2)
			{
				double num = Math.Floor((float)p1 / 100f) / 100.0;
				string value = $"{num:0.##}";
				stringBuilder.Append(value);
			}
			else
			{
				double num2 = Math.Floor((float)p1 / 1000f) / 10.0;
				string value2 = $"{num2:0.#}";
				stringBuilder.Append(value2);
			}
			if (p3)
			{
				stringBuilder.Append("<size=36>");
				stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssDamageUnit), string.Empty);
				stringBuilder.Append("</size>");
			}
			else
			{
				stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssDamageUnit), string.Empty);
			}
		}
		else
		{
			if (p2)
			{
				double num3 = Math.Floor((float)p1 / 1000000f) / 100.0;
				string value3 = $"{num3:0.##}";
				stringBuilder.Append(value3);
			}
			else
			{
				double num4 = Math.Floor((float)p1 / 10000000f) / 10.0;
				string value4 = $"{num4:0.#}";
				stringBuilder.Append(value4);
			}
			if (p3)
			{
				stringBuilder.Append("<size=36>");
				stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssDamageUnit2), string.Empty);
				stringBuilder.Append("</size>");
			}
			else
			{
				stringBuilder.AppendFormat(ConfigDataUtils._0024thb(StringTableId.StringTableId_SoulAbyssDamageUnit2), string.Empty);
			}
		}
		return stringBuilder.ToString();
	}

	public static UIIntent GetBattleReturnIntent()
	{
		UITaskBase uITaskBase = UIManager.Instance.FindUITaskWithName(typeof(GDTribulationMainUITask).Name);
		if (uITaskBase != null && uITaskBase.CurrentIntent is UIIntentReturnable uIIntentReturnable)
		{
			return uIIntentReturnable.PrevTaskIntent;
		}
		return null;
	}
}
