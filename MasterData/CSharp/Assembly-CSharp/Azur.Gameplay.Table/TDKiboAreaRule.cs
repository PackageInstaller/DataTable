using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboAreaRule
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> kiboAreaId => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetVString(rowOffset, 1));

	public int mainKiboId => TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetInt(rowOffset, 2);

	public int mainKiboProbKey => TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetInt(rowOffset, 3);

	public int itemId => TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetInt(rowOffset, 4);

	public int duration => TDBaseTable<TDKiboAreaRuleTable, TDKiboAreaRule, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDKiboAreaRule left, TDKiboAreaRule right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboAreaRule left, TDKiboAreaRule right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboAreaRule? left, TDKiboAreaRule? right)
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

	public static bool operator !=(TDKiboAreaRule? left, TDKiboAreaRule? right)
	{
		return !(left == right);
	}
}
