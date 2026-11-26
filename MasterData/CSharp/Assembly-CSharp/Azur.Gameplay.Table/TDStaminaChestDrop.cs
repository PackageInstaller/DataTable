using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDStaminaChestDrop
{
	public int rowOffset;

	public int id => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("stamina_chest_drop", TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 1));

	public int type => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 2);

	public string need => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 3).value;

	public VString needVStr => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 3);

	public List<int> rewardChance => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 4));

	public int multimes => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 5);

	public int firstclear => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 6);

	public int drop => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 7);

	public List<List<int>> rewardDisplay => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 8));

	public int dropUp => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 9);

	public List<List<int>> rewardDisplayUp => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 10));

	public int rewardChanceUp => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 11);

	public int time => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 12);

	public List<int> upDuration => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 13));

	public List<int> worldFilter => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetVString(rowOffset, 14));

	public int worldmapid => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 15);

	public int worldmapcityid => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 16);

	public int spawnerid => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 17);

	public int blueprint => TDBaseTable<TDStaminaChestDropTable, TDStaminaChestDrop, int>.GetInstance().GetInt(rowOffset, 18);

	public List<int> GetWorldFilter()
	{
		return worldFilter;
	}

	public static bool operator ==(TDStaminaChestDrop left, TDStaminaChestDrop right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDStaminaChestDrop left, TDStaminaChestDrop right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDStaminaChestDrop? left, TDStaminaChestDrop? right)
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

	public static bool operator !=(TDStaminaChestDrop? left, TDStaminaChestDrop? right)
	{
		return !(left == right);
	}
}
