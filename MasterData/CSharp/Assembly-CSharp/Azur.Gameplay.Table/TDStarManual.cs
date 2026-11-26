using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStarManual
{
	public int rowOffset;

	public int id => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 0);

	public int order => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 1);

	public int show => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 2);

	public int unlock => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 3);

	public int shopId => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 4);

	public int limitParam => TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetInt(rowOffset, 5);

	public List<LangString> desc => Singleton<TableMgr>.Instance.GetListLangStr("star_manual", TDBaseTable<TDStarManualTable, TDStarManual, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDStarManual left, TDStarManual right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStarManual left, TDStarManual right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStarManual? left, TDStarManual? right)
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

	public static bool operator !=(TDStarManual? left, TDStarManual? right)
	{
		return !(left == right);
	}
}
