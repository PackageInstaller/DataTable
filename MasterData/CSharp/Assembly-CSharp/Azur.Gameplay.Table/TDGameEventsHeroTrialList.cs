using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsHeroTrialList
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetInstance().GetInt(rowOffset, 0);

	public int trainTaskId => TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetInstance().GetInt(rowOffset, 1);

	public string[] mainbg => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetInstance().GetVString(rowOffset, 2));

	public string color => TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString colorVStr => TDBaseTable<TDGameEventsHeroTrialListTable, TDGameEventsHeroTrialList, int>.GetInstance().GetVString(rowOffset, 3);

	public static bool operator ==(TDGameEventsHeroTrialList left, TDGameEventsHeroTrialList right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsHeroTrialList left, TDGameEventsHeroTrialList right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsHeroTrialList? left, TDGameEventsHeroTrialList? right)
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

	public static bool operator !=(TDGameEventsHeroTrialList? left, TDGameEventsHeroTrialList? right)
	{
		return !(left == right);
	}
}
