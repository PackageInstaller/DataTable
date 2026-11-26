using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFightLoseButtons
{
	public int rowOffset;

	public int id => TDBaseTable<TDFightLoseButtonsTable, TDFightLoseButtons, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> common_jump => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFightLoseButtonsTable, TDFightLoseButtons, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDFightLoseButtons left, TDFightLoseButtons right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFightLoseButtons left, TDFightLoseButtons right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFightLoseButtons? left, TDFightLoseButtons? right)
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

	public static bool operator !=(TDFightLoseButtons? left, TDFightLoseButtons? right)
	{
		return !(left == right);
	}
}
