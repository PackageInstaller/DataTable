using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldFilter
{
	public int rowOffset;

	public IReadOnlyList<int> ResizingShowList => resizingShow;

	public int id => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_filter", TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] icon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetVString(rowOffset, 2));

	public int showType => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 3);

	public int unlockShow => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 4);

	public List<int> resizingShow => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetVString(rowOffset, 5));

	public int sort => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 6);

	public int radarShow => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 7);

	public int screeningShow => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 8);

	public string[] screeningIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetVString(rowOffset, 9));

	public int ifDynamic => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetInt(rowOffset, 10);

	public float radarDisplayDistance => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetFloat(rowOffset, 11);

	public float guideDisposeDistance => TDBaseTable<TDWorldFilterTable, TDWorldFilter, int>.GetInstance().GetFloat(rowOffset, 12);

	public static bool operator ==(TDWorldFilter left, TDWorldFilter right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldFilter left, TDWorldFilter right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldFilter? left, TDWorldFilter? right)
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

	public static bool operator !=(TDWorldFilter? left, TDWorldFilter? right)
	{
		return !(left == right);
	}
}
