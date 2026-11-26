using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDHeropetInterimGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public int force => TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>.GetInstance().GetInt(rowOffset, 1);

	public Dictionary<int, int> hero_id => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<int, int> pet_id => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>.GetInstance().GetVString(rowOffset, 3));

	public int control => TDBaseTable<TDHeropetInterimGroupTable, TDHeropetInterimGroup, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDHeropetInterimGroup left, TDHeropetInterimGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDHeropetInterimGroup left, TDHeropetInterimGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDHeropetInterimGroup? left, TDHeropetInterimGroup? right)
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

	public static bool operator !=(TDHeropetInterimGroup? left, TDHeropetInterimGroup? right)
	{
		return !(left == right);
	}
}
