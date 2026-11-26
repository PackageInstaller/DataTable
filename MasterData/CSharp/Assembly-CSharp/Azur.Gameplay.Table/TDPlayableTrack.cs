using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPlayableTrack
{
	public int rowOffset;

	public int id => TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().GetInt(rowOffset, 0);

	public int playableType => TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> trackType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().GetVString(rowOffset, 2));

	public int markType => TDBaseTable<TDPlayableTrackTable, TDPlayableTrack, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDPlayableTrack left, TDPlayableTrack right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPlayableTrack left, TDPlayableTrack right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPlayableTrack? left, TDPlayableTrack? right)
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

	public static bool operator !=(TDPlayableTrack? left, TDPlayableTrack? right)
	{
		return !(left == right);
	}
}
