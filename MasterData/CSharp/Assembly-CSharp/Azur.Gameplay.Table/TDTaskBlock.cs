using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDTaskBlock
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskBlockTable, TDTaskBlock, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> block_system => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTaskBlockTable, TDTaskBlock, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDTaskBlock left, TDTaskBlock right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskBlock left, TDTaskBlock right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskBlock? left, TDTaskBlock? right)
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

	public static bool operator !=(TDTaskBlock? left, TDTaskBlock? right)
	{
		return !(left == right);
	}
}
