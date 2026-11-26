using System.Collections.Generic;
using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDTaskCondition
{
	public int rowOffset;

	public int id => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetInt(rowOffset, 0);

	public string condition => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString conditionVStr => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 1);

	public int param => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetInt(rowOffset, 2);

	public int formulaId => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetInt(rowOffset, 3);

	public List<int> guideParam => Singleton<TableMgr>.Instance.GetListInt(TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 4));

	public string guideCondition => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 5).value;

	public VString guideConditionVStr => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 5);

	public List<LangString> guideDesc => Singleton<TableMgr>.Instance.GetListLangStr("task_condition", TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 6));

	public int commonJump => TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetInt(rowOffset, 7);

	public LangString jumpDesc => Singleton<TableMgr>.Instance.GetLangStr("task_condition", TDBaseTable<TDTaskConditionTable, TDTaskCondition, int>.GetInstance().GetVString(rowOffset, 8));

	public int GetMaxValueParam()
	{
		if (param <= 0)
		{
			return 1;
		}
		return param;
	}

	public IReadOnlyList<int> GetGuideParams()
	{
		return guideParam;
	}

	public List<List<int>> GetGuideConditions()
	{
		return Singleton<TableMgr>.Instance.GetListListInt(guideConditionVStr);
	}

	public List<int> GetConditions()
	{
		return Singleton<TableMgr>.Instance.GetListInt(conditionVStr);
	}

	public static bool operator ==(TDTaskCondition left, TDTaskCondition right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDTaskCondition left, TDTaskCondition right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDTaskCondition? left, TDTaskCondition? right)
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

	public static bool operator !=(TDTaskCondition? left, TDTaskCondition? right)
	{
		return !(left == right);
	}
}
