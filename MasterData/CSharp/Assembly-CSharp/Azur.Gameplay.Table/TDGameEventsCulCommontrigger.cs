using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulCommontrigger
{
	public int rowOffset;

	public int triggertimingid => TDBaseTable<TDGameEventsCulCommontriggerTable, TDGameEventsCulCommontrigger, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulCommontriggerTable, TDGameEventsCulCommontrigger, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> triggertiming => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulCommontriggerTable, TDGameEventsCulCommontrigger, int>.GetInstance().GetVString(rowOffset, 2));

	public int triggerchance => TDBaseTable<TDGameEventsCulCommontriggerTable, TDGameEventsCulCommontrigger, int>.GetInstance().GetInt(rowOffset, 3);

	public static bool operator ==(TDGameEventsCulCommontrigger left, TDGameEventsCulCommontrigger right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulCommontrigger left, TDGameEventsCulCommontrigger right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulCommontrigger? left, TDGameEventsCulCommontrigger? right)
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

	public static bool operator !=(TDGameEventsCulCommontrigger? left, TDGameEventsCulCommontrigger? right)
	{
		return !(left == right);
	}
}
