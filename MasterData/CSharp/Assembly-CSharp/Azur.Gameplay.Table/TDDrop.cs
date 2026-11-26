using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public int dropId => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 1);

	public int dropGroupId => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 2);

	public int tacticsGroup => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 3);

	public int weight => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 4);

	public int tacticsWeight => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 5);

	public int type => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 6);

	public int itemId => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 7);

	public int minValue => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 8);

	public int maxValue => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 9);

	public int tacticsValue => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 10);

	public int allowanceValue => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 11);

	public List<int> param => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetVString(rowOffset, 12));

	public int splitNum => TDBaseTable<TDDropTable, TDDrop, int>.GetInstance().GetInt(rowOffset, 13);

	public static bool operator ==(TDDrop left, TDDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDDrop left, TDDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDDrop? left, TDDrop? right)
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

	public static bool operator !=(TDDrop? left, TDDrop? right)
	{
		return !(left == right);
	}
}
