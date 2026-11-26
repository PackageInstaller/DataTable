using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDItemRewardForm
{
	public int rowOffset;

	public int id => TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>.GetInstance().GetInt(rowOffset, 0);

	public int type => TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> subtype => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>.GetInstance().GetVString(rowOffset, 2));

	public int form => TDBaseTable<TDItemRewardFormTable, TDItemRewardForm, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDItemRewardForm left, TDItemRewardForm right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDItemRewardForm left, TDItemRewardForm right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDItemRewardForm? left, TDItemRewardForm? right)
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

	public static bool operator !=(TDItemRewardForm? left, TDItemRewardForm? right)
	{
		return !(left == right);
	}
}
