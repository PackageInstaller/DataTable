using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDGachaType
{
	public int rowOffset;

	public int id => TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("gacha_type", TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetVString(rowOffset, 1));

	public int costItem => TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetInt(rowOffset, 2);

	public int order => TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString mark => Singleton<TableMgr>.Instance.GetLangStr("gacha_type", TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetVString(rowOffset, 4));

	public List<List<int>> resourceBar => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetVString(rowOffset, 5));

	public int showtime => TDBaseTable<TDGachaTypeTable, TDGachaType, int>.GetInstance().GetInt(rowOffset, 6);

	public static bool operator ==(TDGachaType left, TDGachaType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDGachaType left, TDGachaType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDGachaType? left, TDGachaType? right)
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

	public static bool operator !=(TDGachaType? left, TDGachaType? right)
	{
		return !(left == right);
	}
}
