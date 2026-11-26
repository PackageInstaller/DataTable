using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccessoryUpgrade
{
	public int rowOffset;

	public int id => TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().GetInt(rowOffset, 0);

	public int rarity => TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().GetInt(rowOffset, 1);

	public int grade => TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().GetInt(rowOffset, 2);

	public int count => TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().GetInt(rowOffset, 3);

	public List<List<int>> cost => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDAccessoryUpgradeTable, TDAccessoryUpgrade, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDAccessoryUpgrade left, TDAccessoryUpgrade right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryUpgrade left, TDAccessoryUpgrade right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryUpgrade? left, TDAccessoryUpgrade? right)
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

	public static bool operator !=(TDAccessoryUpgrade? left, TDAccessoryUpgrade? right)
	{
		return !(left == right);
	}
}
