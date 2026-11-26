using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDExplore
{
	public int rowOffset;

	public int id => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 0);

	public int regionid => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 1);

	public int areaid => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 2);

	public int exploreType => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> kibo => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 4));

	public int category => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 5);

	public int filler => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 6);

	public List<int> fillerspawner => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 7));

	public int fillercount => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] exploreIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 9));

	public string[] exploreTexture => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 10));

	public LangString exploreName => Singleton<TableMgr>.Instance.GetLangStr("explore", TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString introducetext => Singleton<TableMgr>.Instance.GetLangStr("explore", TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 12));

	public LangString unlocktext => Singleton<TableMgr>.Instance.GetLangStr("explore", TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 13));

	public string condition => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 14).value;

	public VString conditionVStr => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetVString(rowOffset, 14);

	public int exploreexp => TDBaseTable<TDExploreTable, TDExplore, int>.GetInstance().GetInt(rowOffset, 15);

	public static bool operator ==(TDExplore left, TDExplore right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDExplore left, TDExplore right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDExplore? left, TDExplore? right)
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

	public static bool operator !=(TDExplore? left, TDExplore? right)
	{
		return !(left == right);
	}
}
