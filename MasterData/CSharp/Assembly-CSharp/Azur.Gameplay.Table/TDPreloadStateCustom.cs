using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDPreloadStateCustom
{
	public int rowOffset;

	public int id => TDBaseTable<TDPreloadStateCustomTable, TDPreloadStateCustom, int>.GetInstance().GetInt(rowOffset, 0);

	public List<string> animStates => Singleton<TableMgr>.Instance.GetListStr(TDBaseTable<TDPreloadStateCustomTable, TDPreloadStateCustom, int>.GetInstance().GetVString(rowOffset, 1));

	public static bool operator ==(TDPreloadStateCustom left, TDPreloadStateCustom right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDPreloadStateCustom left, TDPreloadStateCustom right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDPreloadStateCustom? left, TDPreloadStateCustom? right)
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

	public static bool operator !=(TDPreloadStateCustom? left, TDPreloadStateCustom? right)
	{
		return !(left == right);
	}
}
