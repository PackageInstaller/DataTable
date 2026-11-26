using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldDifficultyTactics
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>.GetInstance().GetInt(rowOffset, 0);

	public int groupId => TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>.GetInstance().GetInt(rowOffset, 1);

	public int type => TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>.GetInstance().GetInt(rowOffset, 2);

	public int difficultLv => TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> para => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldDifficultyTacticsTable, TDWorldDifficultyTactics, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDWorldDifficultyTactics left, TDWorldDifficultyTactics right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDifficultyTactics left, TDWorldDifficultyTactics right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDifficultyTactics? left, TDWorldDifficultyTactics? right)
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

	public static bool operator !=(TDWorldDifficultyTactics? left, TDWorldDifficultyTactics? right)
	{
		return !(left == right);
	}
}
