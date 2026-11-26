using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAbbysBuffGroup
{
	public int rowOffset;

	public int id => TDBaseTable<TDAbbysBuffGroupTable, TDAbbysBuffGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> buffList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAbbysBuffGroupTable, TDAbbysBuffGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDAbbysBuffGroup left, TDAbbysBuffGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAbbysBuffGroup left, TDAbbysBuffGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAbbysBuffGroup? left, TDAbbysBuffGroup? right)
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

	public static bool operator !=(TDAbbysBuffGroup? left, TDAbbysBuffGroup? right)
	{
		return !(left == right);
	}
}
