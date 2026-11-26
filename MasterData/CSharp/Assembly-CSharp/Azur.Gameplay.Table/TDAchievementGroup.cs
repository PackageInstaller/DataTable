using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDAchievementGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString achiName => Singleton<TableMgr>.Instance.GetLangStr("achievement_group", TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public int achiType => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetInt(rowOffset, 2);

	public int achiOrder => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetInt(rowOffset, 3);

	public string[] achiRes => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 4));

	public int achiGroupId => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetInt(rowOffset, 5);

	public string[] achiPage => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 6));

	public string reward => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 7).value;

	public VString rewardVStr => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 7);

	public string[] achiPageWord => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 8));

	public string achiText => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 9).value;

	public VString achiTextVStr => TDBaseTable<TDAchievementGroupTable, TDAchievementGroup, int>.GetInstance().GetVString(rowOffset, 9);

	public static bool operator ==(TDAchievementGroup left, TDAchievementGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAchievementGroup left, TDAchievementGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAchievementGroup? left, TDAchievementGroup? right)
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

	public static bool operator !=(TDAchievementGroup? left, TDAchievementGroup? right)
	{
		return !(left == right);
	}
}
