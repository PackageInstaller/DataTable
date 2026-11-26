using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDFormationArrangement
{
	public int rowOffset;

	public int id => TDBaseTable<TDFormationArrangementTable, TDFormationArrangement, int>.GetInstance().GetInt(rowOffset, 0);

	public int formationType => TDBaseTable<TDFormationArrangementTable, TDFormationArrangement, int>.GetInstance().GetInt(rowOffset, 1);

	public Dictionary<string, int> formationParam => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDFormationArrangementTable, TDFormationArrangement, int>.GetInstance().GetVString(rowOffset, 2));

	public Dictionary<string, int> GetFormationParam()
	{
		return formationParam;
	}

	public static bool operator ==(TDFormationArrangement left, TDFormationArrangement right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFormationArrangement left, TDFormationArrangement right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFormationArrangement? left, TDFormationArrangement? right)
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

	public static bool operator !=(TDFormationArrangement? left, TDFormationArrangement? right)
	{
		return !(left == right);
	}
}
