using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGameActivity
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameActivityTable, TDGameActivity, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("game_activity", TDBaseTable<TDGameActivityTable, TDGameActivity, int>.GetInstance().GetVString(rowOffset, 1));

	public LangString tutorialName => Singleton<TableMgr>.Instance.GetLangStr("game_activity", TDBaseTable<TDGameActivityTable, TDGameActivity, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] tutorialIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameActivityTable, TDGameActivity, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDGameActivity left, TDGameActivity right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameActivity left, TDGameActivity right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameActivity? left, TDGameActivity? right)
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

	public static bool operator !=(TDGameActivity? left, TDGameActivity? right)
	{
		return !(left == right);
	}
}
