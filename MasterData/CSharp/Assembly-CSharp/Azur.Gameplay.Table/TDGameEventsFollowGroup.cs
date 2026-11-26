using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsFollowGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDGameEventsFollowGroupTable, TDGameEventsFollowGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> showType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsFollowGroupTable, TDGameEventsFollowGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public List<int> followReward => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsFollowGroupTable, TDGameEventsFollowGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDGameEventsFollowGroup left, TDGameEventsFollowGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsFollowGroup left, TDGameEventsFollowGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsFollowGroup? left, TDGameEventsFollowGroup? right)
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

	public static bool operator !=(TDGameEventsFollowGroup? left, TDGameEventsFollowGroup? right)
	{
		return !(left == right);
	}
}
