using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDIconographyType
{
	public int rowOffset;

	public int id => TDBaseTable<TDIconographyTypeTable, TDIconographyType, int>.GetInstance().GetInt(rowOffset, 0);

	public int rewardtype => TDBaseTable<TDIconographyTypeTable, TDIconographyType, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> rewardpet => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDIconographyTypeTable, TDIconographyType, int>.GetInstance().GetVString(rowOffset, 2));

	public List<List<int>> abilities => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDIconographyTypeTable, TDIconographyType, int>.GetInstance().GetVString(rowOffset, 3));

	public static bool operator ==(TDIconographyType left, TDIconographyType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDIconographyType left, TDIconographyType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDIconographyType? left, TDIconographyType? right)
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

	public static bool operator !=(TDIconographyType? left, TDIconographyType? right)
	{
		return !(left == right);
	}
}
