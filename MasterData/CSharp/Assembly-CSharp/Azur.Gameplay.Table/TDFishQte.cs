using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFishQte
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetInt(rowOffset, 0);

	public int teamId => TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetInt(rowOffset, 1);

	public int order => TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetInt(rowOffset, 2);

	public List<int> coordinate => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetVString(rowOffset, 3));

	public int disappear => TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetInt(rowOffset, 4);

	public int interval => TDBaseTable<TDFishQteTable, TDFishQte, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDFishQte left, TDFishQte right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishQte left, TDFishQte right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishQte? left, TDFishQte? right)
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

	public static bool operator !=(TDFishQte? left, TDFishQte? right)
	{
		return !(left == right);
	}
}
