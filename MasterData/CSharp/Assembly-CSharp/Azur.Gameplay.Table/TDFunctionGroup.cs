using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFunctionGroup
{
	public int rowOffset;

	public int groupID => TDBaseTable<TDFunctionGroupTable, TDFunctionGroup, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> functionIds => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFunctionGroupTable, TDFunctionGroup, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFunctionGroup left, TDFunctionGroup right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFunctionGroup left, TDFunctionGroup right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFunctionGroup? left, TDFunctionGroup? right)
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

	public static bool operator !=(TDFunctionGroup? left, TDFunctionGroup? right)
	{
		return !(left == right);
	}
}
