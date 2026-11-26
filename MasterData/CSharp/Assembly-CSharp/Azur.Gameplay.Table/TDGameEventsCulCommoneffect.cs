using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDGameEventsCulCommoneffect
{
	public int rowOffset;

	public int commoneventid => TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetInt(rowOffset, 0);

	public int systemId => TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> triggertimingid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetVString(rowOffset, 2));

	public int weight => TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetInt(rowOffset, 3);

	public int commoneventgroup => TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> triggereffect => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDGameEventsCulCommoneffectTable, TDGameEventsCulCommoneffect, int>.GetInstance().GetVString(rowOffset, 5));

	public static bool operator ==(TDGameEventsCulCommoneffect left, TDGameEventsCulCommoneffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGameEventsCulCommoneffect left, TDGameEventsCulCommoneffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGameEventsCulCommoneffect? left, TDGameEventsCulCommoneffect? right)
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

	public static bool operator !=(TDGameEventsCulCommoneffect? left, TDGameEventsCulCommoneffect? right)
	{
		return !(left == right);
	}
}
