using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDFish
{
	public int rowOffset;

	public int id => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString fishName => Singleton<TableMgr>.Instance.GetLangStr("fish", TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 1));

	public int rarity => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetInt(rowOffset, 2);

	public LangString description => Singleton<TableMgr>.Instance.GetLangStr("fish", TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 3));

	public int strength => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetInt(rowOffset, 4);

	public int errors => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetInt(rowOffset, 5);

	public List<int> shape => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> baitTime => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> bait => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 8));

	public List<int> musicScore => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 9));

	public string fishIllustrationResource => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 10).value;

	public VString fishIllustrationResourceVStr => TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 10);

	public LangString lockDescription => Singleton<TableMgr>.Instance.GetLangStr("fish", TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 11));

	public Dictionary<int, int> technologyExp => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDFishTable, TDFish, int>.GetInstance().GetVString(rowOffset, 12));

	public static bool operator ==(TDFish left, TDFish right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDFish left, TDFish right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDFish? left, TDFish? right)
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

	public static bool operator !=(TDFish? left, TDFish? right)
	{
		return !(left == right);
	}
}
