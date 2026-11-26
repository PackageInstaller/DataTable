using System.Collections.Generic;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;

namespace Azur.Gameplay.Table;

public struct TDBattleBehaviortree
{
	public int rowOffset;

	public int id => TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetInt(rowOffset, 0);

	public string[] kiboBehaviorTree => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 1));

	public string[] behaviorTree => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 2));

	public string[] kiboArenaBehaviorTree => Singleton<TableMgr>.Instance.GetStrArray(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 3));

	public Dictionary<int, int> subTrees => Singleton<TableMgr>.Instance.GetIntIntDict(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 4));

	public Dictionary<string, float> paramFloat => Singleton<TableMgr>.Instance.GetStrFloatDict(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 5));

	public Dictionary<string, string> paramStr => Singleton<TableMgr>.Instance.GetStrStrDict(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 6));

	public Dictionary<string, int> paramInt => Singleton<TableMgr>.Instance.GetStrIntDict(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 7));

	public Dictionary<string, bool> paramBool => Singleton<TableMgr>.Instance.GetStrBoolDict(TDBaseTable<TDBattleBehaviortreeTable, TDBattleBehaviortree, int>.GetInstance().GetVString(rowOffset, 8));

	public static bool operator ==(TDBattleBehaviortree left, TDBattleBehaviortree right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDBattleBehaviortree left, TDBattleBehaviortree right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDBattleBehaviortree? left, TDBattleBehaviortree? right)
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

	public static bool operator !=(TDBattleBehaviortree? left, TDBattleBehaviortree? right)
	{
		return !(left == right);
	}
}
