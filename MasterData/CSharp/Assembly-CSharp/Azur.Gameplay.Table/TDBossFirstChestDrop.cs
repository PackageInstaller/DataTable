using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDBossFirstChestDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public int drop => TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().GetInt(rowOffset, 1);

	public List<List<int>> rewardDisplay => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().GetVString(rowOffset, 2));

	public List<int> worldFilter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().GetVString(rowOffset, 3));

	public int spawnerid => TDBaseTable<TDBossFirstChestDropTable, TDBossFirstChestDrop, int>.GetInstance().GetInt(rowOffset, 4);

	public static bool operator ==(TDBossFirstChestDrop left, TDBossFirstChestDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBossFirstChestDrop left, TDBossFirstChestDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBossFirstChestDrop? left, TDBossFirstChestDrop? right)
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

	public static bool operator !=(TDBossFirstChestDrop? left, TDBossFirstChestDrop? right)
	{
		return !(left == right);
	}
}
