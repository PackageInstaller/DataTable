using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDChargeSatiety
{
	public int rowOffset;

	public int id => TDBaseTable<TDChargeSatietyTable, TDChargeSatiety, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> interval => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDChargeSatietyTable, TDChargeSatiety, int>.GetInstance().GetVString(rowOffset, 1));

	public int amplitude => TDBaseTable<TDChargeSatietyTable, TDChargeSatiety, int>.GetInstance().GetInt(rowOffset, 2);

	public int worldBuffId => TDBaseTable<TDChargeSatietyTable, TDChargeSatiety, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDChargeSatiety left, TDChargeSatiety right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDChargeSatiety left, TDChargeSatiety right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDChargeSatiety? left, TDChargeSatiety? right)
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

	public static bool operator !=(TDChargeSatiety? left, TDChargeSatiety? right)
	{
		return !(left == right);
	}
}
