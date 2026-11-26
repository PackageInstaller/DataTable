using Azur.Core.MMap;
using Azur.Gameplay.Core.Table;
using Lens.Framework.Core;
using Lens.Gameplay.Modules.BigWorld.Config;

namespace Azur.Gameplay.Table;

public struct TDCommonCondition
{
	public int rowOffset;

	public int id => TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetInt(rowOffset, 0);

	public string name => TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetVString(rowOffset, 1).value;

	public VString nameVStr => TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetVString(rowOffset, 1);

	public int type => TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetInt(rowOffset, 2);

	public int system_unlock => TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetInt(rowOffset, 3);

	public LangString descShow => Singleton<TableMgr>.Instance.GetLangStr("common_condition", TDBaseTable<TDCommonConditionTable, TDCommonCondition, int>.GetInstance().GetVString(rowOffset, 4));

	public static bool operator ==(TDCommonCondition left, TDCommonCondition right)
	{
		return left.rowOffset == right.rowOffset;
	}

	public static bool operator !=(TDCommonCondition left, TDCommonCondition right)
	{
		return !(left == right);
	}

	public static bool operator ==(TDCommonCondition? left, TDCommonCondition? right)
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

	public static bool operator !=(TDCommonCondition? left, TDCommonCondition? right)
	{
		return !(left == right);
	}
}
