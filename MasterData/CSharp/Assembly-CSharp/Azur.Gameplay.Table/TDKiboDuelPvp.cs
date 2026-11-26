using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelPvp
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 0);

	public int dungeonId => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 1);

	public int isLevel => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 2);

	public int level => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 3);

	public int soulLinkLevel => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 4);

	public int kiboNumber => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 5);

	public int art => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 6);

	public int blueprintId => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 7);

	public int minimumKibo => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 8);

	public List<int> skillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 9));

	public int skillNumber => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 10);

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 11));

	public string cost => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 12).value;

	public VString costVStr => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 12);

	public string costTime => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 13).value;

	public VString costTimeVStr => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 13);

	public Dictionary<int, int> buffTime => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 14));

	public float deadcost => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetFloat(rowOffset, 15);

	public int time => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 16);

	public int masterState => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 17);

	public List<int> summonType => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 18));

	public string[] fsm => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 19));

	public int defaultTime => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 20);

	public int timePassAvailable => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 21);

	public List<int> npc => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetVString(rowOffset, 22));

	public int matching_rules => TDBaseTable<TDKiboDuelPvpTable, TDKiboDuelPvp, int>.GetInstance().GetInt(rowOffset, 23);

	public Dictionary<int, float> GetCost()
	{
		return Singleton<TableMgr>.Instance.GetIntFloatDict(costVStr);
	}

	public List<List<float>> GetCostTime()
	{
		return Singleton<TableMgr>.Instance.GetListListFloat(costTimeVStr);
	}

	public static bool operator ==(TDKiboDuelPvp left, TDKiboDuelPvp right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelPvp left, TDKiboDuelPvp right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelPvp? left, TDKiboDuelPvp? right)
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

	public static bool operator !=(TDKiboDuelPvp? left, TDKiboDuelPvp? right)
	{
		return !(left == right);
	}
}
