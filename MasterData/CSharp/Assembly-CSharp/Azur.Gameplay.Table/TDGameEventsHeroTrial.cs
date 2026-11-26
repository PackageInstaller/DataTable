using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsHeroTrial
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> listId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> gachalist => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> reward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetVString(rowOffset, 3));

	public string prefab => TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString prefabVStr => TDBaseTable<TDGameEventsHeroTrialTable, TDGameEventsHeroTrial, int>.GetInstance().GetVString(rowOffset, 4);

	public static bool operator ==(TDGameEventsHeroTrial left, TDGameEventsHeroTrial right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsHeroTrial left, TDGameEventsHeroTrial right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsHeroTrial? left, TDGameEventsHeroTrial? right)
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

	public static bool operator !=(TDGameEventsHeroTrial? left, TDGameEventsHeroTrial? right)
	{
		return !(left == right);
	}
}
