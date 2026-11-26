using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDAccessoryScore
{
	public int rowOffset;

	public int iD => TDBaseTable<TDAccessoryScoreTable, TDAccessoryScore, int>.GetInstance().GetInt(rowOffset, 0);

	public List<int> score => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDAccessoryScoreTable, TDAccessoryScore, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDAccessoryScoreTable, TDAccessoryScore, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDAccessoryScore left, TDAccessoryScore right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDAccessoryScore left, TDAccessoryScore right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDAccessoryScore? left, TDAccessoryScore? right)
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

	public static bool operator !=(TDAccessoryScore? left, TDAccessoryScore? right)
	{
		return !(left == right);
	}
}
