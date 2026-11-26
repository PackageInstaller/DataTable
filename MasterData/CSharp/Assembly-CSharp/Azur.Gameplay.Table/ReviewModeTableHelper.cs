using System.Collections.Generic;
using Azur.VersionCheck;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public static class ReviewModeTableHelper
{
	public static readonly List<int> EmptyIntList = new List<int>();

	public static readonly List<LangString> EmptyLangList = new List<LangString>();

	public static bool ShouldClearField(int rewardTypeId, string fieldName)
	{
		if (string.IsNullOrEmpty(fieldName))
		{
			return false;
		}
		if (VersionCheckHelper.GetGamePackageVersionType() != EVersionType.LineReview)
		{
			return false;
		}
		TDRewardType data = TDBaseTable<TDRewardTypeTable, TDRewardType, int>.GetData(rewardTypeId, showErrorTips: false);
		if (data.id == 0)
		{
			return false;
		}
		List<string> reviewModeClear_tishen = data.reviewModeClear_tishen;
		if (reviewModeClear_tishen == null || reviewModeClear_tishen.Count == 0)
		{
			return false;
		}
		foreach (string item in reviewModeClear_tishen)
		{
			if (string.IsNullOrEmpty(item))
			{
				continue;
			}
			string[] array = item.Split('|');
			for (int i = 0; i < array.Length; i++)
			{
				if (array[i] == fieldName)
				{
					return true;
				}
			}
		}
		return false;
	}

	public static List<int> GetIntList(int rewardTypeId, string fieldName, List<int> raw)
	{
		if (!ShouldClearField(rewardTypeId, fieldName))
		{
			return raw;
		}
		return EmptyIntList;
	}

	public static List<LangString> GetLangList(int rewardTypeId, string fieldName, List<LangString> raw)
	{
		if (!ShouldClearField(rewardTypeId, fieldName))
		{
			return raw;
		}
		return EmptyLangList;
	}

	public static int GetInt(int rewardTypeId, string fieldName, int raw)
	{
		if (!ShouldClearField(rewardTypeId, fieldName))
		{
			return raw;
		}
		return 0;
	}
}
