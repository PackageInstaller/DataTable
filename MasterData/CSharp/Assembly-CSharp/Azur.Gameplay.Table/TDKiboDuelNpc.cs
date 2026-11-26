using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDKiboDuelNpc
{
	public int rowOffset;

	public int id => TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetInt(rowOffset, 0);

	public int heroId => TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetInt(rowOffset, 1);

	public string npcInfo => TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 2).value;

	public VString npcInfoVStr => TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 2);

	public List<float> npcPos => Singleton<TableMgr>.Instance.GetListFloat(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<int, int> lv1enemy => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<int, int> lv2enemy => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<int, int> lv3enemy => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 6));

	public List<int> skillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 7));

	public List<int> passiveSkillList => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 8));

	public int behaviortree => TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetInt(rowOffset, 9);

	public List<List<int>> param => Singleton<TableMgr>.Instance.GetListListInt(TDBaseTable<TDKiboDuelNpcTable, TDKiboDuelNpc, int>.GetInstance().GetVString(rowOffset, 10));

	public static bool operator ==(TDKiboDuelNpc left, TDKiboDuelNpc right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDKiboDuelNpc left, TDKiboDuelNpc right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDKiboDuelNpc? left, TDKiboDuelNpc? right)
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

	public static bool operator !=(TDKiboDuelNpc? left, TDKiboDuelNpc? right)
	{
		return !(left == right);
	}
}
