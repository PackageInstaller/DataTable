using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDExploreLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int regionid => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int lv => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] exploreLevel => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetVString(rowOffset, 3));

	public int exp => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetInt(rowOffset, 4);

	public string reward => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString rewardVStr => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetVString(rowOffset, 5);

	public int ifFly => TDBaseTable<TDExploreLevelTable, TDExploreLevel, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDExploreLevel left, TDExploreLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExploreLevel left, TDExploreLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExploreLevel? left, TDExploreLevel? right)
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

	public static bool operator !=(TDExploreLevel? left, TDExploreLevel? right)
	{
		return !(left == right);
	}
}
