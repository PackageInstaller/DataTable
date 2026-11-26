using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDReputationLevel
{
	public int rowOffset;

	public int id => TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetInt(rowOffset, 0);

	public int reputationId => TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetInt(rowOffset, 1);

	public int reputationlevel => TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetInt(rowOffset, 2);

	public int reputationNeed => TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> reputationRecipe => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetVString(rowOffset, 4));

	public List<int> reputationProducts => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDReputationLevelTable, TDReputationLevel, int>.GetInstance().GetVString(rowOffset, 5));

	public List<(int type, int id)> GetAllUnlockContent()
	{
		List<(int, int)> list = new List<(int, int)>();
		int num = 0;
		if (reputationRecipe != null && reputationRecipe.Count > 0)
		{
			num = reputationRecipe.Count;
			for (int i = 0; i < num; i++)
			{
				list.Add((5, reputationRecipe.get_Item(i)));
			}
		}
		if (reputationProducts != null && reputationProducts.Count > 0)
		{
			num = reputationProducts.Count;
			for (int j = 0; j < num; j++)
			{
				list.Add((2, reputationProducts.get_Item(j)));
			}
		}
		return list;
	}

	public static bool operator ==(TDReputationLevel left, TDReputationLevel right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDReputationLevel left, TDReputationLevel right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDReputationLevel? left, TDReputationLevel? right)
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

	public static bool operator !=(TDReputationLevel? left, TDReputationLevel? right)
	{
		return !(left == right);
	}
}
