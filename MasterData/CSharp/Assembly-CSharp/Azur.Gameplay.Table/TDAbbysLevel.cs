using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAbbysLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("abbys_level", TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 1));

	public string condition => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString conditionVStr => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 2);

	public string[] uiperform => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 3));

	public int mode => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public int team => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> dungeonId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 6));

	public int star => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetInt(rowOffset, 7);

	public string levelReward => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 8).value;

	public VString levelRewardVStr => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 8);

	public List<int> boss => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 9));

	public List<List<string>> bossArtResource => Singleton<TableMgr>.Instance.GetListListStr(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 10));

	public List<int> offset => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 11));

	public List<List<int>> recommandAttr => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 12));

	public int buffId => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetInt(rowOffset, 13);

	public List<int> buffGroupid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 14));

	public string challenge => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 15).value;

	public VString challengeVStr => TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 15);

	public List<LangString> challengeDes => Singleton<TableMgr>.Instance.GetListLangStr("abbys_level", TDBaseTable<TDAbbysLevelTable, TDAbbysLevel, int>.GetInstance().GetVString(rowOffset, 16));

	public List<string> GetChallengeConditionList()
	{
		if (challenge == null)
		{
			return null;
		}
		if (!string.IsNullOrEmpty(challenge) && challenge.IndexOf('|') >= 0)
		{
			List<string> list = SplitChallengeConditions(challenge);
			if (list.Count > 0)
			{
				return list;
			}
		}
		return new List<string> { challenge };
	}

	private static List<string> SplitChallengeConditions(string value)
	{
		List<string> list = new List<string>();
		int num = 0;
		for (int i = 0; i < value.Length; i++)
		{
			if (value.get_Chars(i) == '|' && (i + 1 >= value.Length || value.get_Chars(i + 1) != '|') && (i <= 0 || value.get_Chars(i - 1) != '|'))
			{
				AddChallengeCondition(list, value.Substring(num, i - num));
				num = i + 1;
			}
		}
		AddChallengeCondition(list, value.Substring(num));
		return list;
	}

	private static void AddChallengeCondition(List<string> list, string condition)
	{
		string text = condition.Trim();
		if (text.Length > 0)
		{
			list.Add(text);
		}
	}

	public static bool operator ==(TDAbbysLevel left, TDAbbysLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysLevel left, TDAbbysLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysLevel? left, TDAbbysLevel? right)
	{
		if (left.HasValue ^ right.HasValue)
		{
			if (!left.HasValue)
			{
				return right.Value.rowOffset == 0;
			}
			return left.Value.rowOffset == 0;
		}
		return left.GetValueOrDefault() == right.GetValueOrDefault();
	}

	public static bool operator !=(TDAbbysLevel? left, TDAbbysLevel? right)
	{
		return !(left == right);
	}
}
