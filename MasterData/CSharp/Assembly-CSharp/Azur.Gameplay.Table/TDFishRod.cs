using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFishRod
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString fishRodName => Singleton<TableMgr>.Instance.GetLangStr("fish_rod", TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("fish_rod", TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 3));

	public int strengthNum => TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetInt(rowOffset, 4);

	public List<List<int>> buff => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> buffInfo => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 6));

	public int weaponId => TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetInt(rowOffset, 7);

	public string[] fishRodMod => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 8));

	public string[] iconMain => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDFishRodTable, TDFishRod, int>.GetInstance().GetVString(rowOffset, 9));

	public static bool operator ==(TDFishRod left, TDFishRod right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFishRod left, TDFishRod right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFishRod? left, TDFishRod? right)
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

	public static bool operator !=(TDFishRod? left, TDFishRod? right)
	{
		return !(left == right);
	}
}
