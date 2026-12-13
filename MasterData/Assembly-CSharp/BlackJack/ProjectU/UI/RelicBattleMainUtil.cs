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
	public static bool IsFuncOpen(bool _1 = false)
	{
		bool result = true;
		if (!GameStaticVar.gamePlayer._0024bUD(GameFunctionType.GameFunctionType_RelicBattle, out var _))
		{
			if (_1)
			{
				CommonUtility.ShoGameFunctionOpenMessage(GameFunctionType.GameFunctionType_RelicBattle);
			}
			result = false;
		}
		if (UIUtility.CheckFunctionGMTClose(ClientFuncEntry.ClientFuncEntry_RelicBattle, _1))
		{
			result = false;
		}
		ILBOperationalActivityBase iLBOperationalActivityBase = GameStaticVar.gamePlayer._0024xYD(OperationalActivityType.OperationalActivityType_RelicBattle);
		if (iLBOperationalActivityBase == null || !iLBOperationalActivityBase._0024vIe(GameStaticVar.playerContext.GetCurrServerTime()))
		{
			if (_1)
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
		IEnumerable<int> enumerable = GameStaticVar.gamePlayer._0024fZd();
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
			Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_RelicBattle, 0);
			return;
		}
		int num = 0;
		foreach (ILBGamePlayerProcessingMissionBase item in GameStaticVar.gamePlayer._0024lxD(MissionType.MissionType_RelicBattle))
		{
			if (item._0024tHe())
			{
				num++;
			}
		}
		Singleton<RedPointSystem>.Instance._0024Qpb(RedPointSystem.E_UIList.E_MAIN_RelicBattle_Mission, num);
		List<int>  = null;
		GameStaticVar.gamePlayer._0024BZd(GameFunctionType.GameFunctionType_RelicBattle, curEntryId, out );
		if ( == null)
		{
			 = new List<int>();
		}
		foreach (int levelId in GetEntryIInfo(curEntryId).Config.LevelIds)
		{
			bool flag = IsLevelUnlock(curEntryId, levelId) && !.Contains(levelId);
			string text = string.Format(Singleton<RedPointSystem>.Instance._0024Rpb(RedPointSystem.E_UIList.E_MAIN_RelicBattle_Level_ID), levelId);
			Singleton<RedPointSystem>.Instance._0024ppb(text, flag ? 1 : 0);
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
		GameStaticVar.gamePlayer._0024bZd(GameFunctionType.GameFunctionType_RelicBattle, curEntryId);
		GameStaticVar.gamePlayer._0024AZd(GameFunctionType.GameFunctionType_RelicBattle, curEntryId, list);
	}

	public static int GetCurEntryId()
	{
		return GameStaticVar.gamePlayer._0024yCe()?.ID ?? 0;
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
			int num2 = GameStaticVar.gamePlayer._0024uiD();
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

	public static void SetDifficulty(int _1)
	{
		int curEntryId = GetCurEntryId();
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(curEntryId);
		if (configDataRelicBattleEntryInfo != null && configDataRelicBattleEntryInfo.Difficuties.Contains(_1))
		{
			LocalUserConfig.Instance.Data.RelicBattleDifficulty = new KeyValuePair<int, int>(curEntryId, _1);
			LocalUserConfig.Instance.Save();
		}
	}

	public static RelicBattleEntryInfo GetEntryIInfo(int _1)
	{
		return GameStaticVar.gamePlayer._0024XCe(_1);
	}

	public static RelicBattleLevelInfo GetLevelInfo(int _1, int _1)
	{
		RelicBattleEntryInfo entryIInfo = GetEntryIInfo(_1);
		if (entryIInfo == null)
		{
			return null;
		}
		if (!entryIInfo.LevelInfos.ContainsKey(_1))
		{
			return new RelicBattleLevelInfo(_1);
		}
		return entryIInfo.LevelInfos.get_Item(_1);
	}

	public static bool IsLevelUnlock(int _1, int _1)
	{
		ConfigDataRelicBattleLevelInfo configDataRelicBattleLevelInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleLevelInfo(_1);
		RelicBattleLevelInfo levelInfo = GetLevelInfo(_1, configDataRelicBattleLevelInfo.PreLevelId);
		if (configDataRelicBattleLevelInfo.PreLevelId != 0)
		{
			return levelInfo?.FirstPass ?? false;
		}
		return true;
	}

	public static int GetRelicIdByDifficulty(int _1, int _1)
	{
		ConfigDataRelicBattleEntryInfo configDataRelicBattleEntryInfo = ConfigDataLoader.Instance.GetConfigDataRelicBattleEntryInfo(_1);
		if (configDataRelicBattleEntryInfo == null)
		{
			return 0;
		}
		int num = configDataRelicBattleEntryInfo.Difficuties.IndexOf(_1);
		int valueSafely = configDataRelicBattleEntryInfo.RelicIds.GetValueSafely(num, 0);
		return ConfigDataLoader.Instance.GetConfigDataRelicBattleRelicInfo(valueSafely)?.ID ?? 0;
	}

	public static string GetNumWithUnit(int _1, bool _1 = false, bool _1 = true)
	{
		StringBuilder stringBuilder = new StringBuilder();
		if (_1 < 10000)
		{
			stringBuilder.Append(_1);
		}
		else if (_1 < 100000000)
		{
			if (_1)
			{
				double num = Math.Floor((float)_1 / 100f) / 100.0;
				string value = $"{num:0.##}";
				stringBuilder.Append(value);
			}
			else
			{
				double num2 = Math.Floor((float)_1 / 1000f) / 10.0;
				string value2 = $"{num2:0.#}";
				stringBuilder.Append(value2);
			}
			if (_1)
			{
				stringBuilder.Append("<size=36>");
				stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulAbyssDamageUnit), string.Empty);
				stringBuilder.Append("</size>");
			}
			else
			{
				stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulAbyssDamageUnit), string.Empty);
			}
		}
		else
		{
			if (_1)
			{
				double num3 = Math.Floor((float)_1 / 1000000f) / 100.0;
				string value3 = $"{num3:0.##}";
				stringBuilder.Append(value3);
			}
			else
			{
				double num4 = Math.Floor((float)_1 / 10000000f) / 10.0;
				string value4 = $"{num4:0.#}";
				stringBuilder.Append(value4);
			}
			if (_1)
			{
				stringBuilder.Append("<size=36>");
				stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulAbyssDamageUnit2), string.Empty);
				stringBuilder.Append("</size>");
			}
			else
			{
				stringBuilder.AppendFormat(ConfigDataUtils._0024nGb(StringTableId.StringTableId_SoulAbyssDamageUnit2), string.Empty);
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
