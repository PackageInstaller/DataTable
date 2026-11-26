using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelCompetitionSeason
{
	public int rowOffset;

	public int iD => TDBaseTable<TDKiboDuelCompetitionSeasonTable, TDKiboDuelCompetitionSeason, int>.GetInstance().GetInt(rowOffset, 0);

	public int timelimitId => TDBaseTable<TDKiboDuelCompetitionSeasonTable, TDKiboDuelCompetitionSeason, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> rewardGroup => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelCompetitionSeasonTable, TDKiboDuelCompetitionSeason, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDKiboDuelCompetitionSeason left, TDKiboDuelCompetitionSeason right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelCompetitionSeason left, TDKiboDuelCompetitionSeason right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelCompetitionSeason? left, TDKiboDuelCompetitionSeason? right)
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

	public static bool operator !=(TDKiboDuelCompetitionSeason? left, TDKiboDuelCompetitionSeason? right)
	{
		return !(left == right);
	}
}
