using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDRegion
{
	public int rowOffset;

	public int id => TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetInt(rowOffset, 0);

	public string code => TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString codeVStr => TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetVString(rowOffset, 1);

	public List<int> language => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetVString(rowOffset, 2));

	public int initialLanguage => TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> voice => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetVString(rowOffset, 4));

	public int initialVoice => TDBaseTable<TDRegionTable, TDRegion, int>.GetInstance().GetInt(rowOffset, 5);

	public static bool operator ==(TDRegion left, TDRegion right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRegion left, TDRegion right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRegion? left, TDRegion? right)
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

	public static bool operator !=(TDRegion? left, TDRegion? right)
	{
		return !(left == right);
	}
}
