using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDWorldMapEffect
{
	public int rowOffset;

	public int id => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetInt(rowOffset, 0);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("world_map_effect", TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 1));

	public List<float> position => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 2));

	public int worldId => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetInt(rowOffset, 3);

	public string openCondi => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString openCondiVStr => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 4);

	public string closeCondi => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString closeCondiVStr => TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 5);

	public string[] effect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 6));

	public string[] miniEffect => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDWorldMapEffectTable, TDWorldMapEffect, int>.GetInstance().GetVString(rowOffset, 7));

	public static bool operator ==(TDWorldMapEffect left, TDWorldMapEffect right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDWorldMapEffect left, TDWorldMapEffect right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDWorldMapEffect? left, TDWorldMapEffect? right)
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

	public static bool operator !=(TDWorldMapEffect? left, TDWorldMapEffect? right)
	{
		return !(left == right);
	}
}
