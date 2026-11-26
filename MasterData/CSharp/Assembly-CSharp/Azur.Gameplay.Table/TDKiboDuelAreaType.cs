using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelAreaType
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("kibo_duel_area_type", TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetVString(rowOffset, 1));

	public int currencyId => TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetInt(rowOffset, 2);

	public string[] uiIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetVString(rowOffset, 3));

	public string[] mapIcon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetVString(rowOffset, 4));

	public List<float> kiboCenterCameraParam => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetVString(rowOffset, 5));

	public List<int> area => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelAreaTypeTable, TDKiboDuelAreaType, int>.GetInstance().GetVString(rowOffset, 6));

	public static bool operator ==(TDKiboDuelAreaType left, TDKiboDuelAreaType right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelAreaType left, TDKiboDuelAreaType right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelAreaType? left, TDKiboDuelAreaType? right)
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

	public static bool operator !=(TDKiboDuelAreaType? left, TDKiboDuelAreaType? right)
	{
		return !(left == right);
	}
}
