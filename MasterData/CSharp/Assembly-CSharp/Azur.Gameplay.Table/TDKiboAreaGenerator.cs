using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboAreaGenerator
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboAreaGeneratorTable, TDKiboAreaGenerator, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> timelimit => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboAreaGeneratorTable, TDKiboAreaGenerator, int>.GetInstance().GetVString(rowOffset, 1));

	public List<List<int>> ruleIdSet => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboAreaGeneratorTable, TDKiboAreaGenerator, int>.GetInstance().GetVString(rowOffset, 2));

	public int selectedCount => TDBaseTable<TDKiboAreaGeneratorTable, TDKiboAreaGenerator, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDKiboAreaGenerator left, TDKiboAreaGenerator right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboAreaGenerator left, TDKiboAreaGenerator right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboAreaGenerator? left, TDKiboAreaGenerator? right)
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

	public static bool operator !=(TDKiboAreaGenerator? left, TDKiboAreaGenerator? right)
	{
		return !(left == right);
	}
}
