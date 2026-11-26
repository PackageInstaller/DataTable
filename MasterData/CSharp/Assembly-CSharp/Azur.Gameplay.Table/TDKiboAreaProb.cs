using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboAreaProb
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> kiboAreaProbStep => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetInstance().GetVString(rowOffset, 1));

	public int kiboSpecialType => TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetInstance().GetInt(rowOffset, 2);

	public int kiboAreaProbStepType => TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> kiboAreaProbStepNum => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboAreaProbTable, TDKiboAreaProb, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDKiboAreaProb left, TDKiboAreaProb right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboAreaProb left, TDKiboAreaProb right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboAreaProb? left, TDKiboAreaProb? right)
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

	public static bool operator !=(TDKiboAreaProb? left, TDKiboAreaProb? right)
	{
		return !(left == right);
	}
}
