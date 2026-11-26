using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAchievement
{
	public int rowOffset;

	public int id => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 1);

	public int achiLevel => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString achiName => Singleton<TableMgr>.Instance.GetLangStr("achievement", TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 3));

	public LangString achiDesc => Singleton<TableMgr>.Instance.GetLangStr("achievement", TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 4));

	public string finishCondition => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString finishConditionVStr => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 5);

	public int param => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 6);

	public int nextAchi => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 7);

	public int firstAchi => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 8);

	public string reward => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString rewardVStr => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetVString(rowOffset, 9);

	public int achPoint => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 10);

	public bool gcId => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetBool(rowOffset, 11);

	public int ps5Id => TDBaseTable<TDAchievementTable, TDAchievement, int>.GetInstance().GetInt(rowOffset, 12);

	public static bool operator ==(TDAchievement left, TDAchievement right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAchievement left, TDAchievement right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAchievement? left, TDAchievement? right)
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

	public static bool operator !=(TDAchievement? left, TDAchievement? right)
	{
		return !(left == right);
	}
}
