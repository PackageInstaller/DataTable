using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDEggPooltype
{
	public int rowOffset;

	public int id => TDBaseTable<TDEggPooltypeTable, TDEggPooltype, int>.GetInstance().GetInt(rowOffset, 0);

	public List<List<int>> poolTypeProb => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDEggPooltypeTable, TDEggPooltype, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDEggPooltype left, TDEggPooltype right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDEggPooltype left, TDEggPooltype right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDEggPooltype? left, TDEggPooltype? right)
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

	public static bool operator !=(TDEggPooltype? left, TDEggPooltype? right)
	{
		return !(left == right);
	}
}
