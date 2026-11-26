using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDWorldDifficultyDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public int monsterType => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 1);

	public int lowLevel => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 2);

	public int topLevel => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 3);

	public int drop => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 4);

	public int worldStarlinkDna => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 5);

	public int holeStarlinkDna => TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetInt(rowOffset, 6);

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDWorldDifficultyDropTable, TDWorldDifficultyDrop, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDWorldDifficultyDrop left, TDWorldDifficultyDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldDifficultyDrop left, TDWorldDifficultyDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldDifficultyDrop? left, TDWorldDifficultyDrop? right)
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

	public static bool operator !=(TDWorldDifficultyDrop? left, TDWorldDifficultyDrop? right)
	{
		return !(left == right);
	}
}
