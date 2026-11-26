using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDNestcoopPoolTier
{
	public int rowOffset;

	public int id => TDBaseTable<TDNestcoopPoolTierTable, TDNestcoopPoolTier, int>.GetInstance().GetInt(rowOffset, 0);

	public int poolID => TDBaseTable<TDNestcoopPoolTierTable, TDNestcoopPoolTier, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> tierWeight => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDNestcoopPoolTierTable, TDNestcoopPoolTier, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDNestcoopPoolTier left, TDNestcoopPoolTier right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDNestcoopPoolTier left, TDNestcoopPoolTier right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDNestcoopPoolTier? left, TDNestcoopPoolTier? right)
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

	public static bool operator !=(TDNestcoopPoolTier? left, TDNestcoopPoolTier? right)
	{
		return !(left == right);
	}
}
