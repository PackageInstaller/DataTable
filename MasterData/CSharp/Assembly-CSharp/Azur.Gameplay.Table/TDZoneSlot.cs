using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDZoneSlot
{
	public int rowOffset;

	public int id => TDBaseTable<TDZoneSlotTable, TDZoneSlot, int>.GetInstance().GetInt(rowOffset, 0);

	public int mergeSlot => TDBaseTable<TDZoneSlotTable, TDZoneSlot, int>.GetInstance().GetInt(rowOffset, 1);

	public List<int> backUpSlot => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDZoneSlotTable, TDZoneSlot, int>.GetInstance().GetVString(rowOffset, 2));

	public static bool operator ==(TDZoneSlot left, TDZoneSlot right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDZoneSlot left, TDZoneSlot right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDZoneSlot? left, TDZoneSlot? right)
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

	public static bool operator !=(TDZoneSlot? left, TDZoneSlot? right)
	{
		return !(left == right);
	}
}
