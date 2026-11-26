using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDRogueCarp
{
	public int rowOffset;

	public int costId => cost.SafeGetDataSlient(0, 0);

	public float costNum => cost.SafeGetDataSlient(1, 0);

	public int id => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 0);

	public int carpid => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 1);

	public int level => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 2);

	public int levelupID => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 3);

	public string _common => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 4).value;

	public VString _commonVStr => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 4);

	public LangString name => Singleton<TableMgr>.Instance.GetLangStr("rogue_carp", TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 5));

	public LangString simpleName => Singleton<TableMgr>.Instance.GetLangStr("rogue_carp", TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> cost => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 7));

	public int type => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 8);

	public int sect => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 9);

	public int quality => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 10);

	public LangString simpleDesc => Singleton<TableMgr>.Instance.GetLangStr("rogue_carp", TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 11));

	public LangString fullDesc => Singleton<TableMgr>.Instance.GetLangStr("rogue_carp", TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 12));

	public string[] littleicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 13));

	public string[] bigicon => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 14));

	public int buffid => TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetInt(rowOffset, 15);

	public List<int> monsterbuffid => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 16));

	public List<int> battleInfoId => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 17));

	public List<int> battleInfoValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 18));

	public List<int> battleInfoPercentValue => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDRogueCarpTable, TDRogueCarp, int>.GetInstance().GetVString(rowOffset, 19));

	public static bool operator ==(TDRogueCarp left, TDRogueCarp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDRogueCarp left, TDRogueCarp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDRogueCarp? left, TDRogueCarp? right)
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

	public static bool operator !=(TDRogueCarp? left, TDRogueCarp? right)
	{
		return !(left == right);
	}
}
